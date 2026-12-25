using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Persistence.Serialization;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Objects.Matrices;
using Waher.Script.Objects.VectorSpaces;
using Waher.Script.Persistence.Functions;
using Waher.Script.Persistence.SQL.Enumerators;
using Waher.Script.Persistence.SQL.Joins;

namespace Waher.Script.Persistence.SQL.Sources
{
	/// <summary>
	/// Data Source defined by a vector.
	/// </summary>
	public class VectorSource : IDataSource
	{
		private readonly Dictionary<Type, bool> types = new Dictionary<Type, bool>();
		private readonly Dictionary<string, bool> isLabel = new Dictionary<string, bool>();
		private readonly IVector vector;
		private readonly ScriptNode node;
		private readonly string name;
		private readonly string alias;

		/// <summary>
		/// Data Source defined by a vector.
		/// </summary>
		/// <param name="Name">Name of source.</param>
		/// <param name="Alias">Alias for source.</param>
		/// <param name="Vector">Vector</param>
		/// <param name="Node">Node defining the vector.</param>
		public VectorSource(string Name, string Alias, IVector Vector, ScriptNode Node)
		{
			this.vector = Vector;
			this.node = Node;
			this.name = Name;
			this.alias = Alias;

			Type LastType = null;
			Type T;

			foreach (IElement E in Vector.ChildElements)
			{
				T = E.AssociatedObjectValue?.GetType();
				if (T is null || T == LastType)
					continue;

				LastType = T;
				this.types[T] = true;
			}
		}

		/// <summary>
		/// Vector
		/// </summary>
		public IVector Vector => this.vector;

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
		public Task<IResultSetEnumerator> Find(int Offset, int Top, bool Generic, ScriptNode Where, Variables Variables,
			KeyValuePair<VariableReference, bool>[] Order, ScriptNode Node)
		{
			return Find(this.vector, Offset, Top, Generic, Where, Variables, Order, Node);
		}

		/// <summary>
		/// Finds elements in a vector.
		/// </summary>
		/// <param name="Vector">Vector</param>
		/// <param name="Offset">Offset into vector where to begin search.</param>
		/// <param name="Top">Do not return more elements than this number.</param>
		/// <param name="Generic">If generic objects is to be returned.</param>
		/// <param name="Where">Optional filter.</param>
		/// <param name="Variables">Current variables collection.</param>
		/// <param name="Order">Optional order in which to return elements.</param>
		/// <param name="Node">Script node making the call.</param>
		/// <returns>Result set enumerator.</returns>
		public static async Task<IResultSetEnumerator> Find(IVector Vector, int Offset, 
			int Top, bool Generic, ScriptNode Where, Variables Variables,
			KeyValuePair<VariableReference, bool>[] Order, ScriptNode Node)
		{
			IResultSetEnumerator e = new SynchEnumerator(Vector.VectorElements.GetEnumerator());
			int i, c;

			if (!(Where is null))
				e = new ConditionalEnumerator(e, Variables, Where);

			if ((c = Order?.Length ?? 0) > 0)
			{
				ScriptNode[] Columns = new ScriptNode[c];
				bool[] Ascending = new bool[c];

				for (i = 0; i < c; i++)
				{
					Columns[i] = Order[i].Key;
					Ascending[i] = Order[i].Value;
				}

				RowSorter Sorter = new RowSorter(Columns, Ascending);

				while (await e.MoveNextAsync())
				{
					if (!(e.Current is IElement E))
						E = Expression.Encapsulate(e.Current);

					if (Generic)
						E = await Generalize.EvaluateAsync(E);

					IElement[] Keys = new IElement[c];

					for (i = 0; i < c; i++)
					{
						if (ObjectMembers.TryGetValue(E.AssociatedObjectValue, Order[i].Key.VariableName, out object Value))
							Keys[i] = Expression.Encapsulate(Value);
					}

					Sorter.Add(E, Keys);
				}

				e = new SynchEnumerator(Sorter.Sort().GetEnumerator());
			}

			if (Offset > 0)
				e = new OffsetEnumerator(e, Offset);

			if (Top != int.MaxValue)
				e = new MaxCountEnumerator(e, Top);

			return e;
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
		public Task<bool> Process(IProcessor<object> Processor, int Offset, int Top, bool Generic,
			ScriptNode Where, Variables Variables, KeyValuePair<VariableReference, bool>[] Order,
			ScriptNode Node)
		{
			return Process(Processor, this.vector, Offset, Top, Generic, Where, Variables, Order, Node);
		}

		internal static async Task<bool> Process(IProcessor<object> Processor, IVector Vector,
			int Offset, int Top, bool Generic, ScriptNode Where, Variables Variables,
			KeyValuePair<VariableReference, bool>[] Order, ScriptNode Node)
		{
			IResultSetEnumerator e = await Find(Vector, Offset, Top, Generic, Where, Variables, Order, Node);
			bool IsAsynchronous = Processor.IsAsynchronous;

			while (await e.MoveNextAsync())
			{
				if (IsAsynchronous)
				{
					if (!await Processor.ProcessAsync(e.Current))
						return false;
				}
				else
				{
					if (!Processor.Process(e.Current))
						return false;
				}
			}

			if (IsAsynchronous)
				return await Processor.FlushAsync();
			else
				return Processor.Flush();
		}

		/// <summary>
		/// Updates a set of objects.
		/// </summary>
		/// <param name="Lazy">If operation can be completed at next opportune time.</param>
		/// <param name="Objects">Objects to update</param>
		public Task Update(bool Lazy, IEnumerable<object> Objects)
		{
			return Task.CompletedTask;  // Do nothing.
		}

		private Exception InvalidOperation()
		{
			return new ScriptRuntimeException("Operation not permitted on joined sources.", this.node);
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
			throw this.InvalidOperation();
		}

		/// <summary>
		/// Inserts an object.
		/// </summary>
		/// <param name="Lazy">If operation can be completed at next opportune time.</param>
		/// <param name="Object">Object to insert.</param>
		public Task Insert(bool Lazy, object Object)
		{
			throw this.InvalidOperation();
		}

		/// <summary>
		/// Name of corresponding collection.
		/// </summary>
		public string CollectionName
		{
			get { throw new ScriptRuntimeException("Collection not defined.", this.node); }
		}

		/// <summary>
		/// Name of corresponding type.
		/// </summary>
		public string TypeName
		{
			get { throw new ScriptRuntimeException("Type not defined.", this.node); }
		}

		/// <summary>
		/// Collection name or alias.
		/// </summary>
		public string Name
		{
			get => string.IsNullOrEmpty(this.alias) ? this.name : this.alias;
		}

		/// <summary>
		/// If the source has been given a name of its own in the search.
		/// </summary>
		internal bool HasAlias => !string.IsNullOrEmpty(this.alias) && string.Compare(this.alias, this.name, true) != 0;

		/// <summary>
		/// Checks if the name refers to the source.
		/// </summary>
		/// <param name="Name">Name to check.</param>
		/// <returns>If the name refers to the source.</returns>
		public bool IsSource(string Name)
		{
			return
				string.Compare(this.name, Name, true) == 0 ||
				string.Compare(this.alias, Name, true) == 0;
		}

		/// <summary>
		/// Checks if the label is a label in the source.
		/// </summary>
		/// <param name="Label">Label</param>
		/// <returns>If the label is a label in the source.</returns>
		public Task<bool> IsLabel(string Label)
		{
			lock (this.isLabel)
			{
				if (!this.isLabel.TryGetValue(Label, out bool Result))
				{
					Result = this.HasLabel(Label);
					this.isLabel[Label] = Result;
				}

				return Task.FromResult<bool>(Result);
			}
		}

		private bool HasLabel(string Label)
		{
			bool CheckObjects = false;

			foreach (Type T in this.types.Keys)
			{
				if (ObjectMembers.DefinesColumns(T))
					CheckObjects = true;
				else if (ObjectMembers.HasColumn(T, Label))
					return true;
			}

			if (CheckObjects)
			{
				foreach (IElement E in this.vector.ChildElements)
				{
					object Object = E.AssociatedObjectValue;

					if (ObjectMembers.DefinesColumns(Object) && ObjectMembers.TryGetColumn(Object, Label, out object _))
						return true;
				}
			}

			return false;
		}

		/// <summary>
		/// Creates an index in the source.
		/// </summary>
		/// <param name="Name">Name of index.</param>
		/// <param name="Fields">Field names. Prefix with hyphen (-) to define descending order.</param>
		public Task CreateIndex(string Name, string[] Fields)
		{
			throw this.InvalidOperation();
		}

		/// <summary>
		/// Drops an index from the source.
		/// </summary>
		/// <param name="Name">Name of index.</param>
		/// <returns>If an index was found and dropped.</returns>
		public Task<bool> DropIndex(string Name)
		{
			throw this.InvalidOperation();
		}

		/// <summary>
		/// Drops the collection specified by the source.
		/// </summary>
		public Task DropCollection()
		{
			throw this.InvalidOperation();
		}

		/// <summary>
		/// Converts an object matrix, with named columns, to a vector of
		/// objects ex nihilo.
		/// </summary>
		/// <param name="ResultSet">Result set</param>
		/// <returns>Object vector.</returns>
		public static ObjectVector ToGenericObjectVector(ObjectMatrix ResultSet)
		{
			if (!ResultSet.HasColumnNames)
				throw new ArgumentException("Result Set lacks named columns.", nameof(ResultSet));

			int Rows = ResultSet.Rows;
			int Columns = ResultSet.Columns;
			string[] Names = ResultSet.ColumnNames;
			IElement[] Objects = new IElement[Rows];
			Dictionary<string, object> Object;
			int x, y;

			for (y = 0; y < Rows; y++)
			{
				Object = new Dictionary<string, object>();
				Objects[y] = new ObjectValue(Object);

				for (x = 0; x < Columns; x++)
					Object[Names[x]] = ResultSet.GetElement(x, y).AssociatedObjectValue;
			}

			return new ObjectVector(Objects);
		}

	}
}
