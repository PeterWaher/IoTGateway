using System;
using System.Formats.Asn1;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Values
{
	/// <summary>
	/// Integer value
	/// </summary>
	public class Asn1IntegerValue : Asn1Value
	{
		private BigInteger value;

		/// <summary>
		/// Integer value
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1IntegerValue(BigInteger Value, Asn1Document Document)
			: base(Document)
		{
			this.value = Value;
		}

		/// <summary>
		/// Value
		/// </summary>
		public BigInteger Value => this.value;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => acceptedTags;

		private static readonly Asn1Tag[] acceptedTags = new Asn1Tag[]
		{
			new Asn1Tag(UniversalTagNumber.Integer)
		};

		/// <summary>
		/// Makes the value 2^value, for use with <see cref="FlagsAttribute"/>
		/// enumerations.
		/// </summary>
		public override void TwosPower()
		{
			if (!this.PowerOfTwo)
			{
				this.PowerOfTwo = true;

				if (this.value < 0 || this.value >= 63)
					base.TwosPower();
				else if (this.value >= 0 && this.value <= int.MaxValue)
					this.value = BigInteger.Pow(2, (int)this.value);
				else
					throw new AsnContentException("Invalid power of two.");
			}
		}

		/// <inheritdoc/>
		public override string ToString() => this.value.ToString();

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
				Output.Append(this.value.ToString());

			return Task.CompletedTask;
		}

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
			if (GetDefinition(Type) is Asn1Enumeration)
			{
				// INTEGER types with named numbers are exported as enumerations.

				Output.Append('(');
				Output.Append(await GetCSharpTypeName(Type, State, Indent));
				Output.Append(')');

				if (this.value.Sign < 0)
				{
					Output.Append('(');
					Output.Append(this.value.ToString());
					Output.Append(')');
				}
				else
					Output.Append(this.value.ToString());
			}
			else
				await base.ExportValueCSharp(Output, State, Indent, Type);
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType => "System.Numerics.BigInteger";
	}
}
