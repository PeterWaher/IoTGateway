using System;
using System.Threading.Tasks;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// A column of a source.
	/// </summary>
	internal class ColumnOperand : JoinOperand
	{
		private readonly JoinLeaf source;
		private readonly string name;
		private readonly bool isLabel;

		/// <summary>
		/// A column of a source.
		/// </summary>
		/// <param name="Source">Source</param>
		/// <param name="Name">Name of column.</param>
		/// <param name="IsLabel">If the column is known to exist in the source.</param>
		public ColumnOperand(JoinLeaf Source, string Name, bool IsLabel)
		{
			this.source = Source;
			this.name = Name;
			this.isLabel = IsLabel;
		}

		/// <summary>
		/// Source
		/// </summary>
		public JoinLeaf Source => this.source;

		/// <summary>
		/// Name of column.
		/// </summary>
		public string Name => this.name;

		/// <summary>
		/// If the column can be used in searches in the object database.
		/// </summary>
		public bool IsStored => this.source.IsDatabase && this.source.IsStored(this.name);

		/// <summary>
		/// If the column contains the ID of the object, in the object database.
		/// </summary>
		public bool IsObjectId => this.source.IsObjectId(this.name);

		/// <summary>
		/// Type of the enumeration values in the column. Is null, if the column is not known to contain enumeration values.
		/// </summary>
		public Type Enumeration => this.source.GetEnumeration(this.name);

		/// <inheritdoc/>
		public override long References => this.source.Mask;

		/// <summary>
		/// Tries to get the value of the column.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="Value">Value, null if missing.</param>
		/// <returns>If the column could be read.</returns>
		public bool TryGetValue(JoinRow Row, out object Value)
		{
			object Object = Row.GetObject(this.source);

			try
			{
				return ObjectMembers.TryGetValue(Object, this.name, out Value) ||
					Object is null || this.isLabel || ObjectMembers.DefinesColumns(Object);
			}
			catch (ScriptAbortedException)
			{
				throw;
			}
			catch (Exception)
			{
				Value = null;
				return false;
			}
		}

		/// <inheritdoc/>
		public override Task<IElement> Evaluate(JoinRow Row)
		{
			if (!this.TryGetValue(Row, out object Value))
				return Unknown;
			else if (Value is null)
				return Missing;
			else
				return Task.FromResult(Expression.Encapsulate(Value));
		}
	}
}
