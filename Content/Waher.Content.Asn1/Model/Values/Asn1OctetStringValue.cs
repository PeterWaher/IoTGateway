using System;
using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Values
{
	/// <summary>
	/// Octet String value
	/// </summary>
	public class Asn1OctetStringValue : Asn1Value
	{
		private readonly byte[] value;
		private readonly int? nrBits;

		/// <summary>
		/// Octet String value
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1OctetStringValue(byte[] Value, Asn1Document Document) 
			: base(Document)
		{
			this.value = Value;
			this.nrBits = null;
		}

		/// <summary>
		/// Octet string value, defined by a binary (bstring) or hexadecimal (hstring)
		/// string, that can also be used as a value of a BIT STRING type.
		/// </summary>
		/// <param name="Value">Value, with the first bit as the most significant bit of
		/// the first byte.</param>
		/// <param name="NrBits">Number of bits in the string.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1OctetStringValue(byte[] Value, int NrBits, Asn1Document Document)
			: base(Document)
		{
			this.value = Value;
			this.nrBits = NrBits;
		}

		/// <summary>
		/// Number of bits in the string, if defined by a binary or hexadecimal string.
		/// </summary>
		public int? NrBits => this.nrBits;

		/// <summary>
		/// Value
		/// </summary>
		public byte[] Value => this.value;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => acceptedTags;

		private static readonly Asn1Tag[] acceptedTags = new Asn1Tag[]
		{
			new Asn1Tag(UniversalTagNumber.OctetString),
			new Asn1Tag(UniversalTagNumber.BitString)
		};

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
			{
				bool First = true;

				Output.Append("new byte[] { ");

				foreach (byte b in this.value)
				{
					if (First)
						First = false;
					else
						Output.Append(", ");

					Output.Append(b.ToString());
				}

				Output.Append(" }");
			}
		
			return Task.CompletedTask;
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		/// <summary>
		/// Exports the value to C#, as a value of a given type.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Type">Type of value.</param>
		public override async Task ExportValueCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, Asn1Type Type)
		{
			if (this.nrBits.HasValue &&
				GetDefinition(Type) is Asn1Enumeration Enumeration &&
				Enumeration.Flags)
			{
				// Named bit list: Bit n (counting from the first bit) represents the
				// flag 2^n.

				ulong Flags = 0;
				int i, c = Math.Min(this.nrBits.Value, 64);

				for (i = 0; i < c; i++)
				{
					if ((this.value[i >> 3] & (0x80 >> (i & 7))) != 0)
						Flags |= 1UL << i;
				}

				Output.Append('(');
				Output.Append(await GetCSharpTypeName(Type, State, Indent));
				Output.Append(')');
				Output.Append(Flags.ToString());
			}
			else
				await base.ExportValueCSharp(Output, State, Indent, Type);
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType => "byte[]";

		/// <inheritdoc/>
		public override string ToString() => Convert.ToBase64String(this.value);
	}
}
