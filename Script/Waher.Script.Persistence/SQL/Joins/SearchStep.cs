using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Step that searches for objects in a source, and continues with each one of them.
	/// </summary>
	internal class SearchStep : JoinStep, IProcessor<object>
	{
		private readonly JoinRow row;
		private readonly JoinLeaf source;
		private readonly JoinCondition[] conditions;
		private readonly bool[] canCheck;
		private readonly bool[] check;
		private readonly bool generic;
		private readonly Variables variables;
		private readonly KeyValuePair<VariableReference, bool>[] order;
		private readonly ScriptNode node;
		private readonly JoinStep next;
		private ExceptionDispatchInfo exception;
		private long position;
		private bool stopped;

		/// <summary>
		/// Step that searches for objects in a source, and continues with each one of them.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="Source">Source to search.</param>
		/// <param name="Conditions">Conditions that refer to the source.</param>
		/// <param name="Bound">Sources that have already been searched, one bit per source. Conditions that refer to other sources
		/// than these can only be used to limit the search.</param>
		/// <param name="Generic">If objects of type <see cref="Waher.Persistence.Serialization.GenericObject"/> should be returned.</param>
		/// <param name="Variables">Variables available outside of the search.</param>
		/// <param name="Order">Order of objects. Can be null.</param>
		/// <param name="Node">Script node performing the search.</param>
		/// <param name="Next">Next step</param>
		public SearchStep(JoinRow Row, JoinLeaf Source, JoinCondition[] Conditions, long Bound, bool Generic,
			Variables Variables, KeyValuePair<VariableReference, bool>[] Order, ScriptNode Node, JoinStep Next)
		{
			int i, c = Conditions.Length;

			this.row = Row;
			this.source = Source;
			this.conditions = Conditions;
			this.canCheck = new bool[c];
			this.check = new bool[c];
			this.generic = Generic;
			this.variables = Variables;
			this.order = Order;
			this.node = Node;
			this.next = Next;

			Bound |= Source.Mask;

			for (i = 0; i < c; i++)
				this.canCheck[i] = (Conditions[i].References & ~Bound) == 0;
		}

		/// <inheritdoc/>
		public override async Task<bool> Execute()
		{
			Preselection Selection = Preselection.All;
			int i, c = this.conditions.Length;

			for (i = 0; i < c; i++)
			{
				Preselection P = await this.conditions[i].Preselect(this.row, this.source, false);

				if (P == Preselection.None)
					return true;

				this.check[i] = this.canCheck[i] && !P.IsExact;
				Selection = Preselection.And(Selection, P);
			}

			if (Selection.IsObjectId)
			{
				// The other conditions are not part of the filter.

				for (i = 0; i < c; i++)
					this.check[i] = this.canCheck[i];
			}

			this.exception = null;
			this.position = 0;
			this.stopped = false;

			try
			{
				await this.source.Source.Process(this, 0, int.MaxValue, this.generic, Selection.Filter, this.variables,
					this.order, this.node);
			}
			finally
			{
				this.row.Unbind(this.source.Mask);
			}

			this.exception?.Throw();

			return !this.stopped;
		}

		/// <summary>
		/// If the processor operates asynchronously.
		/// </summary>
		public bool IsAsynchronous => true;

		/// <summary>
		/// Processes an object.
		/// </summary>
		/// <param name="Object">Object found in the source.</param>
		/// <returns>If processing should continue.</returns>
		public bool Process(object Object) => this.ProcessAsync(Object).Result;

		/// <summary>
		/// Processes an object.
		/// </summary>
		/// <param name="Object">Object found in the source.</param>
		/// <returns>If processing should continue.</returns>
		public async Task<bool> ProcessAsync(object Object)
		{
			try
			{
				if (Object is IElement Element)
					Object = Element.AssociatedObjectValue;

				this.row.Bind(this.source, Object, this.position++);

				int i, c = this.conditions.Length;

				for (i = 0; i < c; i++)
				{
					if (this.check[i])
					{
						bool? Result = await this.conditions[i].Evaluate(this.row);

						if (!Result.HasValue || !Result.Value)
							return true;
					}
				}

				if (await this.next.Execute())
					return true;
			}
			catch (Exception ex)
			{
				// The exception has nothing to do with the source being searched. It is reported when the search has been
				// closed.

				this.exception = ExceptionDispatchInfo.Capture(ex);
			}

			this.stopped = true;
			return false;
		}

		/// <summary>
		/// Called when all objects have been processed.
		/// </summary>
		/// <returns>If processing should continue.</returns>
		public bool Flush() => true;

		/// <summary>
		/// Called when all objects have been processed.
		/// </summary>
		/// <returns>If processing should continue.</returns>
		public Task<bool> FlushAsync() => Task.FromResult(true);
	}
}
