using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Runtime.Collections;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Script.Persistence.SQL.Groups;
using Waher.Script.Persistence.SQL.Sources;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Searches for rows in a joined source.
	///
	/// The sources are searched one inside the other: For every object found in one source, the next source is searched for
	/// objects that match it. Every condition is evaluated as soon as the objects it refers to have been found. If possible,
	/// it is also used when searching the object database, so that indices can be used.
	/// </summary>
	internal class JoinedSearch
	{
		private const int MaxSources = 63;

		private readonly ChunkedList<JoinLeaf> sources = new ChunkedList<JoinLeaf>();
		private readonly bool generic;
		private readonly Variables variables;
		private readonly ScriptNode node;
		private JoinRow row = null;

		private JoinedSearch(bool Generic, Variables Variables, ScriptNode Node)
		{
			this.generic = Generic;
			this.variables = Variables;
			this.node = Node;
		}

		/// <summary>
		/// Searches for rows in a joined source.
		/// </summary>
		/// <param name="Source">Joined source.</param>
		/// <param name="Processor">Receives the rows.</param>
		/// <param name="Offset">Number of rows to skip.</param>
		/// <param name="Top">Maximum number of rows to report.</param>
		/// <param name="Generic">If objects of type <see cref="Waher.Persistence.Serialization.GenericObject"/> should be returned.</param>
		/// <param name="Where">Conditions the rows have to fulfill. Can be null.</param>
		/// <param name="Variables">Current set of variables.</param>
		/// <param name="Order">Order of rows. Can be null.</param>
		/// <param name="Node">Script node performing the search.</param>
		/// <returns>If the search was completed (true) or cancelled by the receiver of the rows (false).</returns>
		public static async Task<bool> Process(JoinedSource Source, IProcessor<object> Processor, int Offset, int Top,
			bool Generic, ScriptNode Where, Variables Variables, KeyValuePair<VariableReference, bool>[] Order, ScriptNode Node)
		{
			JoinedSearch Search = new JoinedSearch(Generic, Variables, Node);
			JoinPair Root = Search.CreatePair(Source);
			JoinLeaf[] Sources = Search.sources.ToArray();
			JoinScope Scope = new JoinScope(Root, Sources, Variables);
			JoinCondition[] Conditions = await ConditionBuilder.Build(Where, Scope);

			await Search.CreateConditions(Root, Sources);

			Search.row = new JoinRow(Sources.Length, Variables);

			await Search.Simplify(Root, Conditions);

			long Optional = JoinPair.GetOptional(Root);

			SetOptional(Conditions, Optional);
			SetOptional(Root);

			Dictionary<string, bool> Names = Search.GetDefinedNames();

			if (Names.Count > 0)
			{
				foreach (JoinLeaf Leaf in Sources)
				{
					// Objects of a type have all columns. Other objects can lack columns that objects in the same source have.

					if (Generic || !(Leaf.Source is TypeSource) || (Leaf.Mask & Optional) != 0)
						await Leaf.FindColumns(Names.Keys);
				}
			}

			KeyValuePair<VariableReference, bool>[] SourceOrder = null;

			if (!(Order is null) && Order.Length > 0 && await CanSort(GetFirst(Root), Order, Scope))
			{
				SourceOrder = Order;
				Order = null;
			}

			OutputStep Output = new OutputStep(Search.row, Root, Processor, Offset, Top, Order);

			if (Top > 0)
			{
				JoinStep First = Search.AddFilter(Select(Conditions, Root.Mask, false), Output);

				First = Search.Compile(Root, Select(Conditions, Root.Mask, true), 0, SourceOrder, First);
				await First.Execute();
			}

			return await Output.Close();
		}

		/// <summary>
		/// Gets the names used in the script node performing the search, that are also the names of variables or constants. If a
		/// column has such a name, and a value is missing in a row, the variable or constant must not take its place.
		/// </summary>
		private Dictionary<string, bool> GetDefinedNames()
		{
			Dictionary<string, bool> Result = new Dictionary<string, bool>();

			bool Check(ScriptNode Child, out ScriptNode NewNode, object State)
			{
				NewNode = null;

				if (Child is VariableReference Reference)
				{
					string Name = Reference.VariableName;

					if (this.variables.TryGetVariable(Name, out Variable _) ||
						Expression.TryGetConstant(Name, this.variables, out IElement _))
					{
						Result[Name] = true;
					}
				}
				else if (Child is GroupIteratorValue Value && Value.Iterator is UnaryIterativeEvaluator Evaluator)
				{
					// What is aggregated is not among the child nodes.

					Check(Evaluator.Node, out ScriptNode _, null);
					Evaluator.Node.ForAllChildNodes(Check, null, SearchMethod.TreeOrder);
				}

				return true;
			}

			this.node?.ForAllChildNodes(Check, null, SearchMethod.TreeOrder);

			return Result;
		}

		#region Parts

		private JoinPart CreatePart(IDataSource Source)
		{
			Type Type = Source.GetType();

			if (Type == typeof(InnerJoinedSource) ||
				Type == typeof(LeftOuterJoinedSource) ||
				Type == typeof(RightOuterJoinedSource) ||
				Type == typeof(FullOuterJoinedSource))
			{
				return this.CreatePair((JoinedSource)Source);
			}

			if (this.sources.Count >= MaxSources)
				throw new ScriptRuntimeException("Too many sources.", this.node);

			JoinLeaf Leaf = new JoinLeaf(Source, this.sources.Count);
			this.sources.Add(Leaf);

			return Leaf;
		}

		private JoinPair CreatePair(JoinedSource Source)
		{
			JoinPart First;
			JoinPart Second;

			// Sources are numbered in the order they are written.

			if (Source.IsFlipped)
			{
				Second = this.CreatePart(Source.Right);
				First = this.CreatePart(Source.Left);
			}
			else
			{
				First = this.CreatePart(Source.Left);
				Second = this.CreatePart(Source.Right);
			}

			return new JoinPair(First, Second, Source.IsFlipped, Source.KeepsLeft, Source.KeepsRight, Source.Conditions);
		}

		private async Task CreateConditions(JoinPart Part, JoinLeaf[] Sources)
		{
			if (Part is JoinPair Pair)
			{
				await this.CreateConditions(Pair.First, Sources);
				await this.CreateConditions(Pair.Second, Sources);

				Pair.Conditions = await ConditionBuilder.Build(Pair.On, new JoinScope(Pair, Sources, this.variables));
			}
		}

		private static void SetOptional(JoinPart Part)
		{
			if (Part is JoinPair Pair)
			{
				SetOptional(Pair.First);
				SetOptional(Pair.Second);
				SetOptional(Pair.Conditions, JoinPair.GetOptional(Pair.First) | JoinPair.GetOptional(Pair.Second));
			}
		}

		private static void SetOptional(JoinCondition[] Conditions, long Optional)
		{
			foreach (JoinCondition Condition in Conditions)
				Condition.SetOptional(Optional);
		}

		/// <summary>
		/// Rows that lack objects from a part are not searched for, if the conditions exclude them. It makes it possible to use
		/// the conditions when searching that part.
		/// </summary>
		private async Task Simplify(JoinPart Part, JoinCondition[] Conditions)
		{
			if (!(Part is JoinPair Pair))
				return;

			if (Pair.KeepFirst || Pair.KeepSecond)
			{
				bool KeepFirst = Pair.KeepFirst && await this.CanBeMissing(Pair.Second, Conditions);
				bool KeepSecond = Pair.KeepSecond && await this.CanBeMissing(Pair.First, Conditions);

				Pair.SetKept(KeepFirst, KeepSecond);

				if (KeepFirst && KeepSecond)
					return;     // To know what objects lack matching objects, all objects are needed.
			}

			if (Pair.KeepFirst)
			{
				await this.Simplify(Pair.First, Conditions);
				await this.Simplify(Pair.Second, Pair.Conditions);
			}
			else
			{
				JoinCondition[] All = Combine(Conditions, Pair.Conditions);

				await this.Simplify(Pair.First, All);
				await this.Simplify(Pair.Second, All);
			}
		}

		private async Task<bool> CanBeMissing(JoinPart Part, JoinCondition[] Conditions)
		{
			this.row.BindMissing(Part.Mask);
			try
			{
				return await JoinCondition.AreFulfilled(Select(Conditions, Part.Mask, true, Part.Mask), this.row);
			}
			finally
			{
				this.row.Unbind(Part.Mask);
			}
		}

		#endregion

		#region Conditions

		/// <summary>
		/// Selects the conditions that refer to at least one of a set of sources, or that refer to none of them.
		/// </summary>
		private static JoinCondition[] Select(JoinCondition[] Conditions, long Mask, bool Refers)
		{
			return Select(Conditions, Mask, Refers, -1L);
		}

		/// <summary>
		/// Selects the conditions that refer to at least one of a set of sources, or that refer to none of them, and that can be
		/// evaluated when another set of sources have been searched.
		/// </summary>
		private static JoinCondition[] Select(JoinCondition[] Conditions, long Mask, bool Refers, long Bound)
		{
			ChunkedList<JoinCondition> Result = new ChunkedList<JoinCondition>();

			foreach (JoinCondition Condition in Conditions)
			{
				if (((Condition.References & Mask) != 0) == Refers && (Condition.References & ~Bound) == 0)
					Result.Add(Condition);
			}

			return Result.ToArray();
		}

		private static JoinCondition[] Combine(JoinCondition[] Conditions1, JoinCondition[] Conditions2)
		{
			if (Conditions1.Length == 0)
				return Conditions2;
			else if (Conditions2.Length == 0)
				return Conditions1;

			JoinCondition[] Result = new JoinCondition[Conditions1.Length + Conditions2.Length];

			Conditions1.CopyTo(Result, 0);
			Conditions2.CopyTo(Result, Conditions1.Length);

			return Result;
		}

		#endregion

		#region Steps

		/// <summary>
		/// Creates the steps that search for rows of a part of the joined source.
		/// </summary>
		/// <param name="Part">Part</param>
		/// <param name="Conditions">Conditions the rows have to fulfill. Conditions that also refer to sources that have not been
		/// searched when the part has been, are only used to limit the search.</param>
		/// <param name="Bound">Sources that have already been searched, one bit per source.</param>
		/// <param name="Order">Order in which the first source is to be searched. Can be null.</param>
		/// <param name="Next">Step to execute for every row found.</param>
		/// <returns>First step</returns>
		private JoinStep Compile(JoinPart Part, JoinCondition[] Conditions, long Bound,
			KeyValuePair<VariableReference, bool>[] Order, JoinStep Next)
		{
			if (Part is JoinLeaf Leaf)
			{
				return new SearchStep(this.row, Leaf, Select(Conditions, Leaf.Mask, true), Bound, this.generic, this.variables,
					Order, this.node, Next);
			}

			JoinPair Pair = (JoinPair)Part;
			long First = Pair.First.Mask;
			long Second = Pair.Second.Mask;

			if (Pair.KeepFirst)
			{
				if (Pair.KeepSecond)
					return this.CompileFullOuter(Pair, Conditions, Bound, Next);

				Next = this.AddFilter(Select(Conditions, Second, true, Bound | First | Second), Next);
				Next = this.CompileOuter(Pair, Bound, Next, null);
			}
			else
			{
				Next = this.AddFilter(Select(Pair.Conditions, First | Second, false), Next);
				Conditions = Combine(Conditions, Select(Pair.Conditions, First | Second, true));
				Next = this.Compile(Pair.Second, Conditions, Bound | First, null, Next);
			}

			return this.Compile(Pair.First, Conditions, Bound, Order, Next);
		}

		private JoinStep CompileOuter(JoinPair Pair, long Bound, JoinStep Next, MatchedObjects MatchedObjects)
		{
			OuterStep Result = new OuterStep(this.row, Pair.Second, Select(Pair.Conditions, Pair.Second.Mask, false), Next,
				MatchedObjects);

			Result.Search = this.Compile(Pair.Second, Select(Pair.Conditions, Pair.Second.Mask, true), Bound | Pair.First.Mask,
				null, Result.Match);

			return Result;
		}

		private JoinStep CompileFullOuter(JoinPair Pair, JoinCondition[] Conditions, long Bound, JoinStep Next)
		{
			long First = Pair.First.Mask;
			long Second = Pair.Second.Mask;
			JoinCondition[] After = Select(Conditions, First | Second, true, Bound | First | Second);
			MatchedObjects MatchedObjects = new MatchedObjects(Pair.Second);

			// To know what objects in the second part lack matching objects, all objects in the first part have to be searched.

			JoinStep SearchFirst = this.CompileOuter(Pair, Bound, this.AddFilter(After, Next), MatchedObjects);
			SearchFirst = this.Compile(Pair.First, Array.Empty<JoinCondition>(), Bound, null, SearchFirst);

			ExistsStep Exists = new ExistsStep();
			JoinStep SearchMatch = this.Compile(Pair.First, Select(Pair.Conditions, First, true), Bound | Second, null, Exists);
			SearchMatch = this.AddFilter(Select(Pair.Conditions, First, false), SearchMatch);

			JoinStep SearchSecond = new UnmatchedStep(this.row, Pair.First, MatchedObjects, SearchMatch, Exists, Next);
			SearchSecond = this.Compile(Pair.Second, Select(Conditions, Second, true), Bound | First, null, SearchSecond);

			return new FullOuterStep(this.row, Pair.First, SearchFirst, SearchSecond, Select(After, Second, false), MatchedObjects);
		}

		private JoinStep AddFilter(JoinCondition[] Conditions, JoinStep Next)
		{
			return Conditions.Length == 0 ? Next : new FilterStep(this.row, Conditions, Next);
		}

		#endregion

		#region Order

		/// <summary>
		/// Gets the first source to be searched, if the rows are found in the order its objects are.
		/// </summary>
		private static JoinLeaf GetFirst(JoinPart Part)
		{
			while (Part is JoinPair Pair)
			{
				if (Pair.KeepSecond)
					return null;

				Part = Pair.First;
			}

			return (JoinLeaf)Part;
		}

		/// <summary>
		/// If sorting the objects in a source, sorts the rows.
		/// </summary>
		private static async Task<bool> CanSort(JoinLeaf Source, KeyValuePair<VariableReference, bool>[] Order, JoinScope Scope)
		{
			if (Source is null || !Source.IsDatabase)
				return false;

			foreach (KeyValuePair<VariableReference, bool> P in Order)
			{
				string Name = P.Key.VariableName;

				if (!Source.IsStored(Name) || Source.IsObjectId(Name))
					return false;

				JoinLeaf[] Columns = await Scope.FindColumn(Name);

				if (Columns.Length == 0 || Columns[0] != Source)
					return false;
			}

			return true;
		}

		#endregion
	}
}
