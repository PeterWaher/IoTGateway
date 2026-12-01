using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Types;

namespace Waher.Content.Asn1.Model.Values
{
	/// <summary>
	/// Represents a value of an open type, using the notation Type : Value
	/// (X.681, §14.6).
	/// </summary>
	public class Asn1OpenTypeValue : Asn1Value
	{
		private readonly Asn1Type type;
		private readonly Asn1Value value;

		/// <summary>
		/// Represents a value of an open type, using the notation Type : Value
		/// (X.681, §14.6).
		/// </summary>
		/// <param name="Type">Type of value.</param>
		/// <param name="Value">Value</param>
		/// <param name="Document">ASN.1 Document containing the value.</param>
		public Asn1OpenTypeValue(Asn1Type Type, Asn1Value Value, Asn1Document Document)
			: base(Document)
		{
			this.type = Type;
			this.value = Value;

			this.SetAsChild(this.type);
			this.SetAsChild(this.value);
		}

		/// <summary>
		/// Type of value.
		/// </summary>
		public Asn1Type Type => this.type;

		/// <summary>
		/// Value
		/// </summary>
		public Asn1Value Value => this.value;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => this.type.AcceptedTags;

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType => "object";

		/// <inheritdoc/>
		public override string ToString() => this.type.ToString() + " : " + this.value.ToString();

		/// <summary>
		/// Exports to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		public override Task ExportCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, CSharpExportPass Pass)
		{
			if (Pass == CSharpExportPass.Explicit)
				return this.ExportValueCSharp(Output, State, Indent, this.type);
			else
				return Task.CompletedTask;
		}

		/// <summary>
		/// Exports the value to C#, given the type of the value. The type of the
		/// value is given by the value notation, not by the open type.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Type">Type of value (the open type).</param>
		public override async Task ExportValueCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, Asn1Type Type)
		{
			if (GetDefinition(this.type) is Asn1Null)
			{
				// A NULL value in an open type is represented by DBNull.Value, as null
				// is used to represent absent values.

				Output.Append("System.DBNull.Value");
			}
			else if (this.type.ByReference)
				await this.value.ExportValueCSharp(Output, State, Indent, this.type);
			else
			{
				// Values of value types are boxed, as values of the corresponding
				// C# types.

				Output.Append('(');
				Output.Append(await GetCSharpTypeName(this.type, State, Indent));
				Output.Append(")(");
				await this.value.ExportValueCSharp(Output, State, Indent, this.type);
				Output.Append(')');
			}
		}
	}
}
