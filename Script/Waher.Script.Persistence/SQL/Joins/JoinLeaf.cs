using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Persistence.Serialization;
using Waher.Script.Persistence.SQL.Sources;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// A single source in a joined source.
	/// </summary>
	internal class JoinLeaf : JoinPart
	{
		private readonly IDataSource source;
		private readonly int index;
		private readonly bool isDatabase;
		private readonly bool hasAlias;
		private object missing = null;
		private Dictionary<string, bool> columns = null;

		/// <summary>
		/// A single source in a joined source.
		/// </summary>
		/// <param name="Source">Source</param>
		/// <param name="Index">Index of source, in the order the sources are written.</param>
		public JoinLeaf(IDataSource Source, int Index)
			: base(1L << Index)
		{
			this.source = Source;
			this.index = Index;
			this.isDatabase = Source is TypeSource || Source is CollectionSource;

			if (Source is TypeSource TypeSource)
				this.hasAlias = TypeSource.HasAlias;
			else if (Source is CollectionSource CollectionSource)
				this.hasAlias = CollectionSource.HasAlias;
			else if (Source is VectorSource VectorSource)
				this.hasAlias = VectorSource.HasAlias;
			else
				this.hasAlias = Source is XmlSource XmlSource && XmlSource.HasAlias;
		}

		/// <summary>
		/// Source
		/// </summary>
		public IDataSource Source => this.source;

		/// <summary>
		/// Index of source, in the order the sources are written.
		/// </summary>
		public int Index => this.index;

		/// <summary>
		/// If the source is a collection in the object database.
		/// </summary>
		public bool IsDatabase => this.isDatabase;

		/// <summary>
		/// If the source has been given a name of its own.
		/// </summary>
		public bool HasAlias => this.hasAlias;

		/// <summary>
		/// If the objects of the source are identified by their position in the source.
		/// </summary>
		public bool HasPositions => this.source is VectorSource || this.source is XmlSource;

		/// <summary>
		/// If a column can be used in searches in the object database.
		/// </summary>
		/// <param name="Name">Name of column.</param>
		/// <returns>If the column can be used in searches.</returns>
		public bool IsStored(string Name)
		{
			if (this.source is TypeSource TypeSource)
				return ObjectMembers.IsStored(TypeSource.Type, Name);
			else
			{
				return this.source is CollectionSource &&
					(Name == nameof(GenericObject.ObjectId) || !ObjectMembers.HasColumn(typeof(GenericObject), Name));
			}
		}

		/// <summary>
		/// If a column contains the ID of the object, in the object database.
		/// </summary>
		/// <param name="Name">Name of column.</param>
		/// <returns>If the column contains the object ID.</returns>
		public bool IsObjectId(string Name)
		{
			if (this.source is TypeSource TypeSource)
				return ObjectMembers.IsObjectId(TypeSource.Type, Name);
			else
				return this.source is CollectionSource && Name == nameof(GenericObject.ObjectId);
		}

		/// <summary>
		/// Gets the type of the enumeration values in a column.
		/// </summary>
		/// <param name="Name">Name of column.</param>
		/// <returns>Type of enumeration, or null if the column is not known to contain enumeration values.</returns>
		public Type GetEnumeration(string Name)
		{
			return this.source is TypeSource TypeSource ? ObjectMembers.GetEnumeration(TypeSource.Type, Name) : null;
		}

		/// <summary>
		/// Finds out which of a set of names are columns of the source. This is needed if rows can lack an object from the source, or
		/// if objects can lack columns, to know that a name refers to a missing value, and not to a variable or a constant.
		/// </summary>
		/// <param name="Names">Names used in the search.</param>
		public async Task FindColumns(IEnumerable<string> Names)
		{
			Dictionary<string, bool> Result = new Dictionary<string, bool>();

			foreach (string Name in Names)
			{
				if (this.IsObjectId(Name) || await this.source.IsLabel(Name))
					Result[Name] = true;
			}

			this.columns = Result;
		}

		/// <summary>
		/// If a name that is also the name of a variable or a constant, is a column of the source.
		/// </summary>
		/// <param name="Name">Name.</param>
		/// <returns>If the name is a column. Requires a previous call to <see cref="FindColumns"/>.</returns>
		public bool HasColumn(string Name)
		{
			return this.columns?.ContainsKey(Name) ?? false;
		}

		/// <inheritdoc/>
		public override object CreateObject(JoinRow Row)
		{
			return Row.GetObject(this) ?? this.GetMissing();
		}

		private object GetMissing()
		{
			if (this.missing is null)
			{
				this.missing = new GenericObject(this.isDatabase ? this.source.CollectionName : string.Empty,
					typeof(GenericObject).FullName, Guid.Empty, Array.Empty<KeyValuePair<string, object>>());
			}

			return this.missing;
		}
	}
}
