using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Runtime.Collections;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Functions.Vectors;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Persistence.SQL.Groups;
using Waher.Script.Persistence.SQL.Joins;

namespace Waher.Script.Persistence.SQL.Processors
{
	/// <summary>
	/// Processor that groups items into groups, and processes aggregated elements.
	/// </summary>
	public class GroupProcessor : IProcessor<object>
	{
		private readonly ScriptNode[] groupBy;
		private readonly ScriptNode[] groupNames;
		private readonly bool[] groupByAsynchronous;
		private readonly RowExceptions groupByExceptions;
		private readonly bool[] groupByIgnoreCase;
		private readonly IIterativeEvaluator[] iterators;
		private readonly bool[] iteratorUsesElement;
		private readonly bool[] iteratorAsynchronous;
		private readonly bool[] iteratorSkipsMissing;
		private readonly bool[] iteratorIsEmpty;
		private readonly Variables variables;
		private readonly int iteratorCount;
		private readonly int count;
		private readonly bool isAsynchronous;
		private IProcessor<object> processor;
		private ObjectProperties objectVariables = null;
		private object[] last = null;
		private object[] current = null;

		/// <summary>
		/// Processor that groups items into groups, and processes aggregated elements.
		/// </summary>
		/// <param name="Variables">Current set of variables</param>
		/// <param name="GroupBy">Group by</param>
		/// <param name="GroupNames">Names given to grouped values</param>
		/// <param name="Columns">Columns to select</param>
		/// <param name="Having">Optional having clause</param>
		public GroupProcessor(Variables Variables,
			ScriptNode[] GroupBy, ScriptNode[] GroupNames, ScriptNode[] Columns,
			ref ScriptNode Having)
			: this(Variables, GroupBy, GroupNames, Columns, ref Having, null)
		{
		}

		/// <summary>
		/// Processor that groups items into groups, and processes aggregated elements.
		/// </summary>
		/// <param name="Variables">Current set of variables</param>
		/// <param name="GroupBy">Group by</param>
		/// <param name="GroupNames">Names given to grouped values</param>
		/// <param name="Columns">Columns to select</param>
		/// <param name="Having">Optional having clause</param>
		/// <param name="OrderBy">Optional order of groups</param>
		public GroupProcessor(Variables Variables,
			ScriptNode[] GroupBy, ScriptNode[] GroupNames, ScriptNode[] Columns,
			ref ScriptNode Having, KeyValuePair<ScriptNode, bool>[] OrderBy)
		{
			this.variables = Variables;
			this.groupBy = GroupBy;
			this.groupNames = GroupNames;
			this.isAsynchronous = false;

			int i, c = GroupBy.Length;
			bool b;

			this.groupByAsynchronous = new bool[c];
			this.groupByExceptions = new RowExceptions(GroupBy);
			this.groupByIgnoreCase = new bool[c];
			this.count = c;

			for (i = 0; i < c; i++)
			{
				b = this.groupByAsynchronous[i] = GroupBy[i].IsAsynchronous;
				this.isAsynchronous |= b;
			}

			if (!this.isAsynchronous && !(GroupNames is null))
			{
				for (i = 0, c = GroupNames.Length; i < c; i++)
				{
					if (GroupNames[i]?.IsAsynchronous ?? false)
					{
						this.isAsynchronous = true;
						break;
					}
				}
			}

			if (!this.isAsynchronous && !(Columns is null))
			{
				for (i = 0, c = Columns.Length; i < c; i++)
				{
					if (Columns[i].IsAsynchronous)
					{
						this.isAsynchronous = true;
						break;
					}
				}
			}

			if (!this.isAsynchronous && !(Having is null))
				this.isAsynchronous |= Having.IsAsynchronous;

			ChunkedList<IIterativeEvaluator> Iterators = new ChunkedList<IIterativeEvaluator>();

			if (!(Columns is null))
			{
				for (i = 0, c = Columns.Length; i < c; i++)
					FindIterators(ref Columns[i], Iterators);
			}

			FindIterators(ref Having, Iterators);

			if (!(OrderBy is null))
			{
				for (i = 0, c = OrderBy.Length; i < c; i++)
				{
					ScriptNode Node = OrderBy[i].Key;
					FindIterators(ref Node, Iterators);
					this.FindGroupValues(ref Node);
					OrderBy[i] = new KeyValuePair<ScriptNode, bool>(Node, OrderBy[i].Value);
				}
			}

			// Elements that are aggregated belong to the rows, not to the group. They have been replaced above.

			if (!(Columns is null))
			{
				for (i = 0, c = Columns.Length; i < c; i++)
					this.FindGroupValues(ref Columns[i]);
			}

			this.FindGroupValues(ref Having);

			this.iterators = Iterators.ToArray();
			this.iteratorCount = this.iterators.Length;

			this.iteratorUsesElement = new bool[this.iteratorCount];
			this.iteratorAsynchronous = new bool[this.iteratorCount];
			this.iteratorSkipsMissing = new bool[this.iteratorCount];
			this.iteratorIsEmpty = new bool[this.iteratorCount];

			for (i = 0; i < this.iteratorCount; i++)
			{
				this.iteratorUsesElement[i] = this.iterators[i].UsesElement;
				this.iteratorAsynchronous[i] = b = this.iterators[i].IsAsynchronous;
				this.isAsynchronous |= b;
				this.iteratorSkipsMissing[i] = SkipsMissing(this.iterators[i]);
				this.iteratorIsEmpty[i] = true;
			}
		}

		/// <summary>
		/// Missing values (null) can be counted and listed, but not used in calculations.
		/// </summary>
		private static bool SkipsMissing(IIterativeEvaluator Iterator)
		{
			return
				Iterator is SumEvaluator ||
				Iterator is AverageEvaluator ||
				Iterator is MinEvaluator ||
				Iterator is MaxEvaluator ||
				Iterator is ProductEvaluator ||
				Iterator is StandardDeviationEvaluator ||
				Iterator is VarianceEvaluator ||
				Iterator is MedianEvaluator ||
				Iterator is AndEvaluator ||
				Iterator is OrEvaluator ||
				Iterator is XorEvaluator;
		}

		/// <summary>
		/// Sets the inner processor.
		/// </summary>
		/// <param name="Processor">Inner processor.</param>
		public void SetInnerProcessor(IProcessor<object> Processor)
		{
			this.processor = Processor;
		}

		internal static void FindIterators(ref ScriptNode Node, ChunkedList<IIterativeEvaluator> Iterators)
		{
			if (Node is IIterativeEvaluation IterativeEvaluation2)
			{
				int IteratorIndex = Iterators.Count;
				IIterativeEvaluator Evaluator = CreateEvaluator(IterativeEvaluation2);
				Iterators.Add(Evaluator);

				ScriptNode Node0 = Node;

				Node = new GroupIteratorValue(Evaluator, IteratorIndex,
					Node.Start, Node.Length, Node.Expression);

				Node.SetParent(Node0.Parent);
			}
			else if (Node is GroupIteratorValue GroupIteratorValue2)
				Iterators.Add(GroupIteratorValue2.Iterator);
			else
				Node?.ForAllChildNodes(FindIterators, Iterators, SearchMethod.TreeOrder);
		}

		internal static bool FindIterators(ScriptNode Node, out ScriptNode NewNode, object State)
		{
			NewNode = null;

			if (Node is IIterativeEvaluation IterativeEvaluation)
			{
				ChunkedList<IIterativeEvaluator> Iterators = (ChunkedList<IIterativeEvaluator>)State;
				int IteratorIndex = Iterators.Count;
				IIterativeEvaluator Evaluator = CreateEvaluator(IterativeEvaluation);
				Iterators.Add(Evaluator);

				NewNode = new GroupIteratorValue(Evaluator, IteratorIndex,
					Node.Start, Node.Length, Node.Expression);
			}
			else if (Node is GroupIteratorValue GroupIteratorValue)
			{
				ChunkedList<IIterativeEvaluator> Iterators = (ChunkedList<IIterativeEvaluator>)State;
				Iterators.Add(GroupIteratorValue.Iterator);
			}

			return true;
		}

		private static IIterativeEvaluator CreateEvaluator(IIterativeEvaluation Evaluation)
		{
			if (Evaluation is Median Median)
				return new MedianEvaluator(Median);
			else
				return Evaluation.CreateEvaluator();
		}

		/// <summary>
		/// Finds script that calculates something the rows are grouped by. For a group, it returns the value the rows have in
		/// common.
		/// </summary>
		private void FindGroupValues(ref ScriptNode Node)
		{
			if (Node is null)
				return;

			if (this.TryGetGroupValue(Node, out ScriptNode Value))
			{
				Value.SetParent(Node.Parent);
				Node = Value;
				return;
			}

			Dictionary<ScriptNode, bool> InSearch = null;

			bool FindInSearch(ScriptNode Child, out ScriptNode NewNode, object State)
			{
				NewNode = null;

				if (!(Child is null))
					InSearch[Child] = true;

				return true;
			}

			bool Find(ScriptNode Child, out ScriptNode NewNode, object State)
			{
				NewNode = null;

				if (Child is null || (InSearch?.ContainsKey(Child) ?? false))
					return true;    // Names in a search inside the script have a meaning of their own.

				if (Child is IEvaluateAsync)
				{
					if (InSearch is null)
						InSearch = new Dictionary<ScriptNode, bool>(NodeComparer.Instance);

					Child.ForAllChildNodes(FindInSearch, null, SearchMethod.TreeOrder);
				}
				else if (this.TryGetGroupValue(Child, out ScriptNode Value2))
					NewNode = Value2;

				return true;
			}

			Node.ForAllChildNodes(Find, null, SearchMethod.TreeOrder);
		}

		private bool TryGetGroupValue(ScriptNode Node, out ScriptNode Value)
		{
			if (Node.Length > 0 && !(Node is GroupValue) && !(Node is GroupIteratorValue))
			{
				for (int i = 0; i < this.count; i++)
				{
					ScriptNode Group = this.groupBy[i];
					bool Same;

					if (Group.GetType() != Node.GetType())
						continue;
					else if (Group is VariableReference GroupReference)
					{
						// Is found by name, if the group has the same name.

						Same = ((VariableReference)Node).VariableName == GroupReference.VariableName &&
							this.groupNames[i] is VariableReference GroupName &&
							GroupName.VariableName != GroupReference.VariableName;
					}
					else
						Same = GetScript(Group) == GetScript(Node);

					if (Same)
					{
						Value = new GroupValue(Node, i);
						return true;
					}
				}
			}

			Value = null;
			return false;
		}

		private static string GetScript(ScriptNode Node)
		{
			string s = Node.SubExpression.Trim();

			while (s.Length > 2 && s[0] == '(' && s[s.Length - 1] == ')')
			{
				int Level = 0;
				int i, c = s.Length - 1;

				for (i = 0; i < c; i++)
				{
					if (s[i] == '(')
						Level++;
					else if (s[i] == ')' && --Level == 0)
						return s;       // The parentheses do not belong together.
				}

				s = s.Substring(1, c - 1).Trim();
			}

			return s;
		}

		/// <summary>
		/// If the processor operates asynchronously.
		/// </summary>
		public bool IsAsynchronous => this.isAsynchronous;

		/// <summary>
		/// Processes an object synchronously.
		/// </summary>
		/// <param name="Object">Object to process.</param>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public bool Process(object Object)
		{
			IIterativeEvaluator Iterator;
			IElement E;
			object o1, o2;
			int i, j;

			if (this.objectVariables is null)
				this.objectVariables = new ObjectProperties(Object, this.variables);
			else
				this.objectVariables.Object = Object;

			if (this.last is null)
			{
				this.last = new object[this.count];

				for (i = 0; i < this.count; i++)
					this.last[i] = this.GetGroupByValue(i);

				if (this.iteratorCount > 0)
				{
					for (j = 0; j < this.iteratorCount; j++)
						this.iterators[j].RestartEvaluator();
				}
			}
			else
			{
				if (this.current is null)
					this.current = new object[this.count];

				bool Same = true;

				for (i = 0; i < this.count; i++)
				{
					o1 = this.last[i];
					o2 = this.current[i] = this.GetGroupByValue(i);

					if (!this.IsSameGroup(i, o1, o2))
						Same = false;
				}

				if (!Same)
				{
					if (this.processor is null)
						return false;

					GroupObject Obj = this.GetGroupObject();
					this.last = null;

					if (!this.processor.Process(Obj))
						return false;

					this.last = this.current;
					this.current = null;
				}
			}

			if (this.iteratorCount > 0)
			{
				for (j = 0; j < this.iteratorCount; j++)
				{
					Iterator = this.iterators[j];

					if (this.iteratorUsesElement[j])
					{
						try
						{
							E = Iterator.Evaluate(this.objectVariables);
						}
						catch (Exception ex) when (this.IsMissing(j, ex))
						{
							continue;
						}

						this.Aggregate(j, E);
					}
					else
						Iterator.AggregateElement(ObjectValue.Null);
				}
			}

			return true;
		}

		private bool IsSameGroup(int Index, object Value1, object Value2)
		{
			if (Value1 is null || Value2 is null)
				return Value1 is null && Value2 is null;
			else if (this.groupByIgnoreCase[Index] && Value1 is string s1 && Value2 is string s2)
				return string.Compare(s1, s2, true) == 0;
			else
				return Value1.Equals(Value2);
		}

		private object GetGroupByValue(int Index, IElement Value)
		{
			this.groupByExceptions.Evaluated(Index);

			if (!this.groupByIgnoreCase[Index] &&
				JoinValues.KeepCaseInsensitive(this.groupBy[Index], this.objectVariables.Object, Value) is StringValue Text)
			{
				this.groupByIgnoreCase[Index] = Text.CaseInsensitive;
			}

			return Value.AssociatedObjectValue;
		}

		private object GetGroupByValue(int Index)
		{
			try
			{
				return this.GetGroupByValue(Index, this.groupBy[Index].Evaluate(this.objectVariables));
			}
			catch (Exception ex)
			{
				this.groupByExceptions.NotEvaluated(Index, this.objectVariables, ex);
				return null;
			}
		}

		private async Task<object> GetGroupByValueAsync(int Index)
		{
			try
			{
				return this.GetGroupByValue(Index, await this.groupBy[Index].EvaluateAsync(this.objectVariables));
			}
			catch (Exception ex)
			{
				this.groupByExceptions.NotEvaluated(Index, this.objectVariables, ex);
				return null;
			}
		}

		/// <summary>
		/// If a value cannot be calculated, because the row lacks an object from one of the sources.
		/// </summary>
		private bool IsMissing(int Index, Exception Exception)
		{
			return this.iteratorSkipsMissing[Index] && RowExceptions.IsMissing(this.objectVariables.Object, Exception);
		}

		private void Aggregate(int Index, IElement Element)
		{
			if (!this.iteratorSkipsMissing[Index] || !(Element.AssociatedObjectValue is null))
			{
				this.iterators[Index].AggregateElement(Element);
				this.iteratorIsEmpty[Index] = false;
			}
		}

		private GroupObject GetGroupObject()
		{
			IElement[] Aggregates = new IElement[this.iteratorCount];
			IIterativeEvaluator Iterator;
			int i;

			for (i = 0; i < this.iteratorCount; i++)
			{
				Iterator = this.iterators[i];

				if (this.iteratorSkipsMissing[i] && this.iteratorIsEmpty[i])
					Aggregates[i] = ObjectValue.Null;
				else
					Aggregates[i] = Iterator.GetAggregatedResult();

				Iterator.RestartEvaluator();
				this.iteratorIsEmpty[i] = true;
			}

			return new GroupObject(this.last, Aggregates, this.groupNames, this.variables);
		}

		/// <summary>
		/// Processes an object asynchronously.
		/// </summary>
		/// <param name="Object">Object to process.</param>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public async Task<bool> ProcessAsync(object Object)
		{
			IIterativeEvaluator Iterator;
			IElement E;
			object o1, o2;
			int i, j;

			if (this.objectVariables is null)
				this.objectVariables = new ObjectProperties(Object, this.variables);
			else
				this.objectVariables.Object = Object;

			if (this.last is null)
			{
				this.last = new object[this.count];

				for (i = 0; i < this.count; i++)
					this.last[i] = this.groupByAsynchronous[i] ? await this.GetGroupByValueAsync(i) : this.GetGroupByValue(i);

				if (this.iteratorCount > 0)
				{
					for (j = 0; j < this.iteratorCount; j++)
						this.iterators[j].RestartEvaluator();
				}
			}
			else
			{
				if (this.current is null)
					this.current = new object[this.count];

				bool Same = true;

				for (i = 0; i < this.count; i++)
				{
					o1 = this.last[i];
					o2 = this.current[i] = this.groupByAsynchronous[i] ? await this.GetGroupByValueAsync(i) : this.GetGroupByValue(i);

					if (!this.IsSameGroup(i, o1, o2))
						Same = false;
				}

				if (!Same)
				{
					if (this.processor is null)
						return false;

					GroupObject Obj = this.GetGroupObject();
					this.last = null;

					if (!await this.processor.ProcessAsync(Obj))
						return false;

					this.last = this.current;
					this.current = null;
				}
			}

			if (this.iteratorCount > 0)
			{
				for (j = 0; j < this.iteratorCount; j++)
				{
					Iterator = this.iterators[j];

					if (this.iteratorUsesElement[j])
					{
						try
						{
							if (this.iteratorAsynchronous[j])
								E = await Iterator.EvaluateAsync(this.objectVariables);
							else
								E = Iterator.Evaluate(this.objectVariables);
						}
						catch (Exception ex) when (this.IsMissing(j, ex))
						{
							continue;
						}

						this.Aggregate(j, E);
					}
					else
						Iterator.AggregateElement(ObjectValue.Null);
				}
			}

			return true;
		}

		/// <summary>
		/// Called at the end of processing, to allow for flushing of buffers, etc.
		/// </summary>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public bool Flush()
		{
			this.groupByExceptions.Check();

			if (!(this.last is null))
			{
				GroupObject Obj = this.GetGroupObject();
				this.last = null;
			
				if (!this.processor.Process(Obj))
					return false;
			}

			return this.processor.Flush();
		}

		/// <summary>
		/// Called at the end of processing, to allow for flushing of buffers, etc.
		/// </summary>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public async Task<bool> FlushAsync()
		{
			this.groupByExceptions.Check();

			if (!(this.last is null))
			{
				GroupObject Obj = this.GetGroupObject();
				this.last = null;

				if (!await this.processor.ProcessAsync(Obj))
					return false;
			}

			return await this.processor.FlushAsync();
		}
	}
}
