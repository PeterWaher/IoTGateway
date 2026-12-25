using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Persistence.Serialization;
using Waher.Script.Model;
using Waher.Script.Persistence.SQL.Enumerators;
using Waher.Script.Persistence.SQL.Joins;

namespace Waher.Script.Persistence.SQL.Sources
{
    /// <summary>
    /// Abstract base classes of joined sources.
    /// </summary>
    public abstract class JoinedSource : IDataSource
	{
		private readonly IDataSource left;
		private readonly IDataSource right;
		private readonly ScriptNode conditions;

		/// <summary>
		/// Abstract base classes of joined sources.
		/// </summary>
		/// <param name="Left">Left source</param>
		/// <param name="Right">Right source</param>
		/// <param name="Conditions">Conditions for join.</param>
		public JoinedSource(IDataSource Left, IDataSource Right, ScriptNode Conditions)
		{
			this.left = Left;
			this.right = Right;
			this.conditions = Conditions;
		}

		/// <summary>
		/// Left source
		/// </summary>
		public IDataSource Left => this.left;

		/// <summary>
		/// Right source
		/// </summary>
		public IDataSource Right => this.right;

		/// <summary>
		/// Conditions for join.
		/// </summary>
		public ScriptNode Conditions => this.conditions;

		/// <summary>
		/// If objects in the left source are kept, when there are no matching objects in the right source.
		/// </summary>
		internal virtual bool KeepsLeft => false;

		/// <summary>
		/// If objects in the right source are kept, when there are no matching objects in the left source.
		/// </summary>
		internal virtual bool KeepsRight => false;

		/// <summary>
		/// If the left source is written to the right of the right source.
		/// </summary>
		internal virtual bool IsFlipped => false;

		/// <summary>
		/// Finds objects matching filter conditions in <paramref name="Where"/>.
		/// </summary>
		/// <param name="Offset">Offset at which to return elements.</param>
		/// <param name="Top">Maximum number of elements to return.</param>
		/// <param name="Generic">If objects of type <see cref="GenericObject"/> should be returned.</param>
		/// <param name="Where">Filter conditions.</param>
		/// <param name="Variables">Current set of variables.</param>
		/// <param name="Order">Order at which to order the result set.</param>
		/// <param name="Node">Script node performing the evaluation.</param>
		/// <returns>Enumerator.</returns>
		public virtual async Task<IResultSetEnumerator> Find(int Offset, int Top, bool Generic, ScriptNode Where, Variables Variables,
			KeyValuePair<VariableReference, bool>[] Order, ScriptNode Node)
		{
			ListProcessor Rows = new ListProcessor();

			await this.Process(Rows, Offset, Top, Generic, Where, Variables, Order, Node);

			return new SynchEnumerator(Rows.Objects.GetEnumerator());
		}

		/// <summary>
		/// Processes objects matching filter conditions in <paramref name="Where"/>.
		/// </summary>
		/// <param name="Processor">Processor to call for every object, unless the
		/// processor returns false, in which the process is cancelled.</param>
		/// <param name="Offset">Offset at which to return elements.</param>
		/// <param name="Top">Maximum number of elements to process.</param>
		/// <param name="Generic">If objects of type <see cref="GenericObject"/> should be processed.</param>
		/// <param name="Where">Filter conditions.</param>
		/// <param name="Variables">Current set of variables.</param>
		/// <param name="Order">Order at which to order the result set.</param>
		/// <param name="Node">Script node performing the evaluation.</param>
		/// <returns>If process was completed (true) or cancelled (false).</returns>
		public virtual Task<bool> Process(IProcessor<object> Processor, int Offset, int Top, bool Generic,
			ScriptNode Where, Variables Variables, KeyValuePair<VariableReference, bool>[] Order,
			ScriptNode Node)
		{
			return JoinedSearch.Process(this, Processor, Offset, Top, Generic, Where, Variables, Order, Node);
		}

		/// <summary>
		/// Updates a set of objects.
		/// </summary>
		/// <param name="Lazy">If operation can be completed at next opportune time.</param>
		/// <param name="Objects">Objects to update</param>
		public Task Update(bool Lazy, IEnumerable<object> Objects)
		{
			throw InvalidOperation();
		}

		private static Exception InvalidOperation()
		{
			return new InvalidOperationException("Operation not permitted on joined sources.");
		}

		/// <summary>
		/// Deletes a set of objects.
		/// </summary>
		/// <param name="Lazy">If operation can be completed at next opportune time.</param>
		/// <param name="Offset">Offset at which to return elements.</param>
		/// <param name="Top">Maximum number of elements to return.</param>
		/// <param name="Where">Filter conditions.</param>
		/// <param name="Variables">Current set of variables.</param>
		/// <param name="Order">Order at which to order the result set.</param>
		/// <param name="Node">Script node performing the evaluation.</param>
		/// <returns>Number of objects deleted, if known.</returns>
		public Task<int?> Delete(bool Lazy, int Offset, int Top, ScriptNode Where, Variables Variables,
			KeyValuePair<VariableReference, bool>[] Order, ScriptNode Node)
		{
			throw InvalidOperation();
		}

		/// <summary>
		/// Inserts an object.
		/// </summary>
		/// <param name="Lazy">If operation can be completed at next opportune time.</param>
		/// <param name="Object">Object to insert.</param>
		public Task Insert(bool Lazy, object Object)
		{
			throw InvalidOperation();
		}

		/// <summary>
		/// Name of corresponding collection.
		/// </summary>
		public string CollectionName
		{
			get => throw InvalidOperation();
		}

		/// <summary>
		/// Name of corresponding type.
		/// </summary>
		public string TypeName
		{
			get => throw InvalidOperation();
		}

		/// <summary>
		/// Collection name or alias.
		/// </summary>
		public string Name => string.Empty;

		/// <summary>
		/// Checks if the name refers to the source.
		/// </summary>
		/// <param name="Name">Name to check.</param>
		/// <returns>If the name refers to the source.</returns>
		public bool IsSource(string Name)
		{
			return this.left.IsSource(Name) || this.right.IsSource(Name);
		}

		/// <summary>
		/// Checks if the label is a label in the source.
		/// </summary>
		/// <param name="Label">Label</param>
		/// <returns>If the label is a label in the source.</returns>
		public async Task<bool> IsLabel(string Label)
		{
			return
				await this.left.IsLabel(Label) ||
				await this.right.IsLabel(Label);
		}

		/// <summary>
		/// Creates an index in the source.
		/// </summary>
		/// <param name="Name">Name of index.</param>
		/// <param name="Fields">Field names. Prefix with hyphen (-) to define descending order.</param>
		public Task CreateIndex(string Name, string[] Fields)
		{
			throw InvalidOperation();
		}

		/// <summary>
		/// Drops an index from the source.
		/// </summary>
		/// <param name="Name">Name of index.</param>
		/// <returns>If an index was found and dropped.</returns>
		public Task<bool> DropIndex(string Name)
		{
			throw InvalidOperation();
		}

		/// <summary>
		/// Drops the collection specified by the source.
		/// </summary>
		public Task DropCollection()
		{
			throw InvalidOperation();
		}

	}
}
