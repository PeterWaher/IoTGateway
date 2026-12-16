using System;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Macro;

namespace Waher.Content.Asn1.Model.Types
{
	/// <summary>
	/// ANY
	/// </summary>
	public class Asn1Any : Asn1Type
	{
		private readonly string definedBy;

		/// <summary>
		/// ANY
		/// </summary>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Any(Asn1Document Document)
			: this(null, Document)
		{
		}

		/// <summary>
		/// ANY
		/// </summary>
		/// <param name="DefinedBy">Defined by reference.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Any(string DefinedBy, Asn1Document Document)
			: base(Document)
		{
			this.definedBy = DefinedBy;
		}

		/// <summary>
		/// Defined-by reference
		/// </summary>
		public string DefinedBy => this.definedBy;

		/// <summary>
		/// Parses the portion of the document at the current position, according to the type.
		/// </summary>
		/// <param name="Document">ASN.1 document being parsed.</param>
		/// <param name="Macro">Macro performing parsing.</param>
		/// <returns>Parsed ASN.1 node.</returns>
		public override Asn1Node Parse(Asn1Document Document, Asn1Macro Macro)
		{
			return Document.ParseValue();
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType
		{
			get
			{
				if (CSharpExportState.Current?.EncodedOpenTypes ?? false)
					return "byte[]";    // Encoded value, decoded separately.
				else
					return "object";
			}
		}

		/// <summary>
		/// If the node represents an untagged CHOICE type or an untagged open type. Tags
		/// applied to such types are always explicit.
		/// </summary>
		public override bool UntaggedChoiceOrOpenType => true;

		/// <summary>
		/// Exports to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		public override Task ExportCSharp(StringBuilder Output, CSharpExportState State, int Indent, CSharpExportPass Pass)
		{
			if (Pass == CSharpExportPass.Explicit)
				Output.Append("object");

			return Task.CompletedTask;
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override Task ExportReadCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			if (Tags.HasValue)
				Tags = Asn1Tags.Explicit;   // Tagged open types are always explicitly tagged.

			Output.Append(State.EncodedOpenTypes ? "ReadEncoded" : "ReadAny");

			if (Tags.HasValue)
				Output.Append(Tags.Value.ToString());

			Output.Append('(');
			Output.Append(State.Reader);

			if (Tags.HasValue)
			{
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
			}

			Output.Append(')');

			return Task.CompletedTask;
		}

		/// <summary>
		/// Exports optional read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="DefaultName">Name of default value.</param>
		/// <param name="ItemName">Name of item variable.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override Task ExportTryReadCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, string DefaultName, 
			string ItemName, int Index, Asn1Tags? Tags)
		{
			if (Tags.HasValue)
				Tags = Asn1Tags.Explicit;   // Tagged open types are always explicitly tagged.

			Output.Append(State.EncodedOpenTypes ? "TryReadEncoded" : "TryReadAny");

			if (Tags.HasValue)
				Output.Append(Tags.Value.ToString());

			Output.Append('(');
			Output.Append(State.Reader);

			if (Tags.HasValue)
			{
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
			}

			if (string.IsNullOrEmpty(ItemName))
				Output.Append(", default, out var _Item) ? _Item : null");
			else
			{
				Output.Append(", ");
				Output.Append(DefaultName ?? "default");
				Output.Append(", out ");
				Output.Append(ItemName);
				Output.Append(')');
			}

			return Task.CompletedTask;
		}

		/// <summary>
		/// Exports write logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override Task ExportWriteCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			Output.Append(State.EncodedOpenTypes ? "WriteEncoded" : "WriteAny");

			if (Tags.HasValue)
				Tags = Asn1Tags.Explicit;   // Tagged open types are always explicitly tagged.

			if (Tags.HasValue)
				Output.Append(Tags.Value.ToString());

			Output.Append('(');
			Output.Append(State.Writer);

			if (Tags.HasValue)
			{
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
			}

			Output.Append(", ");
			Output.Append(MemberOf);

			Output.Append(')');

			return Task.CompletedTask;
		}

	}
}
