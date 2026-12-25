using System;
using System.Text;
using Waher.Persistence;
using Waher.Script.Persistence.SQL.Joins;

namespace Waher.Script.Persistence.SQL.Sources
{
	/// <summary>
	/// Represents a joined object.
	/// </summary>
	public class JoinedObject : INamedValues
	{
		private readonly object left;
		private readonly object right;
		private readonly string leftName;
		private readonly string rightName;
		private readonly bool hasLeftName;
		private readonly bool hasRightName;
		private readonly bool hasLeftAlias;
		private readonly bool hasRightAlias;
		private readonly JoinLeaf leftSource = null;
		private readonly JoinLeaf rightSource = null;
		private readonly bool leftMissing = false;
		private readonly bool rightMissing = false;
		private string objectId = null;

		/// <summary>
		/// Represents a joined object.
		/// </summary>
		/// <param name="Left">Left object</param>
		/// <param name="LeftName">Name of left object.</param>
		/// <param name="Right">Right object.</param>
		/// <param name="RightName">Name of right object.</param>
		public JoinedObject(object Left, string LeftName, object Right, string RightName)
		{
			this.left = Left;
			this.leftName = LeftName;
			this.hasLeftName = !string.IsNullOrEmpty(LeftName);
			this.hasLeftAlias = false;
			this.right = Right;
			this.rightName = RightName;
			this.hasRightName = !string.IsNullOrEmpty(RightName);
			this.hasRightAlias = false;
		}

		/// <summary>
		/// Represents a joined object.
		/// </summary>
		/// <param name="Left">Left object</param>
		/// <param name="LeftSource">Source of left object, or null if it is a joined object also.</param>
		/// <param name="LeftMissing">If the left source has no matching object. The left object is empty.</param>
		/// <param name="Right">Right object.</param>
		/// <param name="RightSource">Source of right object, or null if it is a joined object also.</param>
		/// <param name="RightMissing">If the right source has no matching object. The right object is empty.</param>
		internal JoinedObject(object Left, JoinLeaf LeftSource, bool LeftMissing, object Right, JoinLeaf RightSource, bool RightMissing)
			: this(Left, LeftSource?.Source.Name, Right, RightSource?.Source.Name)
		{
			this.leftSource = LeftSource;
			this.leftMissing = LeftMissing;
			this.hasLeftAlias = LeftSource?.HasAlias ?? false;
			this.rightSource = RightSource;
			this.rightMissing = RightMissing;
			this.hasRightAlias = RightSource?.HasAlias ?? false;
		}

		/// <summary>
		/// Gets property of field values from the joined object.
		/// </summary>
		/// <param name="Index">Property or field name.</param>
		/// <returns>Property or field value, if exists; null otherwise.</returns>
		public object this[string Index] => this.TryGetValue(Index, out object Value) ? Value : null;

		/// <summary>
		/// Tries to get a named value: The object from a source, or the value of a column. If several objects have the column,
		/// the value is taken from the first one, in the order the sources are written.
		/// </summary>
		/// <param name="Name">Name of source or column.</param>
		/// <param name="Value">Value, if found.</param>
		/// <returns>If a value was found.</returns>
		internal bool TryGetValue(string Name, out object Value)
		{
			if (this.TryGetSource(Name, true, out Value))
				return true;

			if (this.TryGetSource(Name, false, out object Source))
			{
				// The source has not been given a name in the search. Its own name can be the name of a column also.

				if (!TryGetField(this, Name, out Value))
					Value = Source;

				return true;
			}

			return
				this.TryGetColumn(Name, out Value) ||
				(!this.leftMissing && ObjectMembers.TryGetValue(this.left, Name, out Value)) ||
				(!this.rightMissing && ObjectMembers.TryGetValue(this.right, Name, out Value));
		}

		/// <inheritdoc/>
		bool INamedValues.TryGetValue(string Name, out object Value)
		{
			return this.TryGetValue(Name, out Value);
		}

		/// <summary>
		/// Tries to get the value of a column. If several objects have the column, the value is taken from the first one, in the
		/// order the sources are written.
		/// </summary>
		/// <param name="Name">Name of column.</param>
		/// <param name="Value">Value, if found.</param>
		/// <returns>If a value was found.</returns>
		internal bool TryGetColumn(string Name, out object Value)
		{
			return
				this.TryGetExistingColumn(Name, out Value) ||
				this.IsMissingColumn(Name);
		}

		private bool TryGetExistingColumn(string Name, out object Value)
		{
			Value = null;

			return
				(!this.leftMissing && TryGetExistingColumn(this.left, Name, out Value)) ||
				(!this.rightMissing && TryGetExistingColumn(this.right, Name, out Value));
		}

		private static bool TryGetExistingColumn(object Object, string Name, out object Value)
		{
			if (Object is JoinedObject Joined)
				return Joined.TryGetExistingColumn(Name, out Value);
			else
				return ObjectMembers.TryGetColumn(Object, Name, out Value);
		}

		/// <summary>
		/// If at least one of the sources has a column with a given name, that is missing in this row: The source has no matching
		/// object, or the object lacks a value that other objects in the source have.
		/// </summary>
		private bool IsMissingColumn(string Name)
		{
			return
				(this.leftSource?.HasColumn(Name) ?? false) ||
				(this.rightSource?.HasColumn(Name) ?? false) ||
				(this.left is JoinedObject Left && Left.IsMissingColumn(Name)) ||
				(this.right is JoinedObject Right && Right.IsMissingColumn(Name));
		}

		/// <summary>
		/// If at least one of the sources has no matching object.
		/// </summary>
		internal bool IsMissingObjects
		{
			get
			{
				return
					this.leftMissing ||
					this.rightMissing ||
					(this.left is JoinedObject Left && Left.IsMissingObjects) ||
					(this.right is JoinedObject Right && Right.IsMissingObjects);
			}
		}

		private static bool TryGetField(object Object, string Name, out object Value)
		{
			if (Object is JoinedObject Joined)
				return TryGetField(Joined.left, Name, out Value) || TryGetField(Joined.right, Name, out Value);
			else if (ObjectMembers.DefinesColumns(Object))
				return ObjectMembers.TryGetColumn(Object, Name, out Value);
			else
			{
				Value = null;
				return false;
			}
		}

		private bool TryGetSource(string Name, bool HasAlias, out object Value)
		{
			return
				this.TryGetSource(Name, HasAlias, StringComparison.Ordinal, out Value) ||
				this.TryGetSource(Name, HasAlias, StringComparison.OrdinalIgnoreCase, out Value);
		}

		private bool TryGetSource(string Name, bool HasAlias, StringComparison Comparison, out object Value)
		{
			if (this.left is JoinedObject Left)
			{
				if (Left.TryGetSource(Name, HasAlias, Comparison, out Value))
					return true;
			}
			else if (this.hasLeftName && this.hasLeftAlias == HasAlias && string.Equals(Name, this.leftName, Comparison))
			{
				Value = this.left;
				return true;
			}

			if (this.right is JoinedObject Right)
			{
				if (Right.TryGetSource(Name, HasAlias, Comparison, out Value))
					return true;
			}
			else if (this.hasRightName && this.hasRightAlias == HasAlias && string.Equals(Name, this.rightName, Comparison))
			{
				Value = this.right;
				return true;
			}

			Value = null;
			return false;
		}

		/// <summary>
		/// Joined Object ID
		/// </summary>
		public string ObjectId
		{
			get
			{
				if (this.objectId is null)
				{
					StringBuilder sb = new StringBuilder();
					object Id;

					if (!(this.left is null))
					{
						Id = Database.TryGetObjectId(this.left).Result;
						if (!(Id is null))
							sb.Append(Id.ToString());
					}

					sb.Append(':');

					if (!(this.right is null))
					{
						Id = Database.TryGetObjectId(this.right).Result;
						if (!(Id is null))
							sb.Append(Id.ToString());
					}

					this.objectId = sb.ToString();
				}

				return this.objectId;
			}
		}

		/// <inheritdoc/>
		public override bool Equals(object obj)
		{
			return obj is JoinedObject Obj &&
				AreEqual(this.left, Obj.left) &&
				AreEqual(this.right, Obj.right);
		}

		private static bool AreEqual(object Object1, object Object2)
		{
			if (ReferenceEquals(Object1, Object2))
				return true;
			else if (Object1 is null || Object2 is null)
				return false;
			else if (Object1 is JoinedObject)
				return Object1.Equals(Object2);

			object Id1 = GetId(Object1);
			object Id2 = GetId(Object2);

			if (Id1 is null && Id2 is null)
				return Object1.Equals(Object2);     // Objects that are not stored in the database.
			else
				return !(Id1 is null) && !(Id2 is null) && Id1.Equals(Id2);
		}

		private static object GetId(object Object)
		{
			if (Object is null)
				return null;

			object Id = Database.TryGetObjectId(Object).Result;

			return Id is Guid Guid && Guid == Guid.Empty ? null : Id;
		}

		/// <inheritdoc/>
		public override int GetHashCode()
		{
			return GetHashCode(this.left) * 397 ^ GetHashCode(this.right);
		}

		private static int GetHashCode(object Object)
		{
			if (Object is JoinedObject)
				return Object.GetHashCode();
			else
				return GetId(Object)?.GetHashCode() ?? 0;
		}
	}
}
