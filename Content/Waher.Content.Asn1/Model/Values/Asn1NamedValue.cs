using System;
using System.Formats.Asn1;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Values
{
	/// <summary>
	/// Represents a named value.
	/// </summary>
	public class Asn1NamedValue : Asn1ValueReference
	{
		private readonly Asn1Value value;
		private readonly Asn1Type typeDefinition;
		private bool enumeratedValue = false;

		/// <summary>
		/// Represents a named value.
		/// </summary>
		/// <param name="Identifier">Identifier</param>
		/// <param name="Value">Optional Value</param>
		/// <param name="TypeDefinition">Type definition.</param>
		/// <param name="Document">ASN.1 Document containing the reference</param>
		public Asn1NamedValue(string Identifier, Asn1Value Value,
			Asn1Type TypeDefinition, Asn1Document Document)
			: base(Identifier, Document)
		{
			this.value = Value;
			this.typeDefinition = TypeDefinition;

			this.SetAsChild(this.value);
			this.SetAsChild(this.typeDefinition);
		}

		/// <summary>
		/// Optional Value
		/// </summary>
		public Asn1Value Value => this.value;

		/// <summary>
		/// Type definition.
		/// </summary>
		public Asn1Type TypeDefinition => this.typeDefinition;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => this.typeDefinition.AcceptedTags;

		/// <summary>
		/// Makes the value 2^value, for use with <see cref="FlagsAttribute"/>
		/// enumerations.
		/// </summary>
		public override void TwosPower()
		{
			if (!this.PowerOfTwo)
			{
				this.PowerOfTwo = true;
				this.value.TwosPower();
			}
		}

		/// <inheritdoc/>
		public override string ToString() => this.Identifier + " (" + this.value.ToString() + ")";

		/// <summary>
		/// If the named value is part of an enumerated value definition.
		/// </summary>
		public bool EnumeratedValue
		{
			get => this.enumeratedValue;
			internal set => this.enumeratedValue = value;
		}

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
			if (Pass == CSharpExportPass.Implicit)
			{
				if (!this.enumeratedValue &&
					!(this.value is null) &&
					!(this.typeDefinition is null))
				{
					JSON.Indent(Output, State.ExportingValuesIndent);
					Output.Append("public static readonly ");

					await this.typeDefinition.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);

					Output.Append(' ');
					await base.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);
					Output.Append(" = ");
					await this.value.ExportCSharp(Output, State, Indent, Pass);
					Output.AppendLine(";");
				}
			}
			else if (Pass == CSharpExportPass.Explicit)
			{
				if (this.enumeratedValue)
				{
					await base.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);
					Output.Append(" = ");
				}

				await this.value.ExportCSharp(Output, State, Indent, Pass);

				if (!this.enumeratedValue)
				{
					Output.Append(" /* ");
					await base.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);
					Output.Append(" */");
				}
			}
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
			if (GetDefinition(Type) is Asn1Choice Choice &&
				TryGetAlternative(Choice, this.Identifier, out Asn1FieldDefinition Alternative))
			{
				// CHOICE value: identifier : value

				string TypeName = await GetCSharpTypeName(Type, State, Indent);
				string Name = ToCSharp(this.Identifier);

				Output.Append("new ");
				Output.Append(TypeName);
				Output.Append("() { _choice = ");
				Output.Append(TypeName);
				Output.Append("._Options.");
				Output.Append(Name);
				Output.Append(", ");
				Output.Append(Name);
				Output.Append(" = ");
				await this.value.ExportValueCSharp(Output, State, Indent, Alternative.Type);
				Output.Append(" }");
			}
			else
				await this.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);
		}

		private static bool TryGetAlternative(Asn1Choice Choice, string Identifier,
			out Asn1FieldDefinition Alternative)
		{
			foreach (Asn1Node Node in Choice.Nodes)
			{
				if (Node is Asn1FieldDefinition Field && Field.Name == Identifier)
				{
					Alternative = Field;
					return true;
				}
			}

			Alternative = null;
			return false;
		}
	}
}
