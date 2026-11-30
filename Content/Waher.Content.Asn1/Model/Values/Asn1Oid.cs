using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Values
{
	/// <summary>
	/// Represents an ASN.1 Object ID
	/// </summary>
	public class Asn1Oid : Asn1Value
	{
		private readonly Asn1Node[] values;

		/// <summary>
		/// Represents an ASN.1 Object ID
		/// </summary>
		/// <param name="Values">OID values.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Oid(Asn1Node[] Values, Asn1Document Document) 
			: base(Document)
		{
			this.values = Values;
			this.SetAsChild(this.values);
		}

		/// <summary>
		/// OID values.
		/// </summary>
		public Asn1Node[] Values => this.values;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => acceptedTags;

		private static readonly Asn1Tag[] acceptedTags = new Asn1Tag[]
		{
			new Asn1Tag(UniversalTagNumber.ObjectIdentifier)
		};

		/// <summary>
		/// Exports to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		public override async Task ExportCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, CSharpExportPass Pass)
		{
			if (Pass == CSharpExportPass.Explicit)
			{
				bool First = true;

				Output.Append("new Asn1.ObjectId(");

				foreach (Asn1Node Node in this.values)
				{
					if (First)
						First = false;
					else
						Output.Append(", ");

					await Node.ExportCSharp(Output, State, Indent, Pass);
				}

				Output.Append(')');
			}
		}

		/// <summary>
		/// Exports the value to C#, as a value of a given type.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Type">Type of value.</param>
		public override Task ExportValueCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, Asn1Type Type)
		{
			// A SEQUENCE or SET value with one component, { identifier value }, has the
			// same syntax as an OBJECT IDENTIFIER value with two components.

			if (this.values.Length == 2 &&
				this.values[0] is Asn1ValueReference Ref &&
				!(Ref is Asn1NamedValue) &&
				!(Ref is Asn1RestrictedValueReference) &&
				this.values[1] is Asn1Value Value &&
				Asn1SequenceValue.TryGetList(Type, out _))
			{
				return Asn1SequenceValue.ExportValueCSharp(Output, State, Indent, Type,
					new string[] { Ref.Identifier }, new Asn1Value[] { Value });
			}
			else
				return base.ExportValueCSharp(Output, State, Indent, Type);
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType => "Asn1.ObjectId";

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			bool First = true;

			foreach (Asn1Node Value in this.values)
			{
				if (First)
					First = false;
				else
					sb.Append('.');

				sb.Append(Value.ToString());
			}

			return sb.ToString();
		}
	}
}
