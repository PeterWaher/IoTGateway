using System.Formats.Asn1;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Represents a ASN.1 SEQUENCE OF construct.
	/// </summary>
	public class Asn1SequenceOf : Asn1ComplexType
	{
		private readonly Asn1SetOfValues size;
		private readonly Asn1Type elementType;

		/// <summary>
		/// Represents a ASN.1 SEQUENCE OF construct.
		/// </summary>
		/// <param name="Name">Optional field or type name.</param>
		/// <param name="TypeDef">If construct is part of a type definition.</param>
		/// <param name="Size">Optional SIZE</param>
		/// <param name="ElementType">Element type.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1SequenceOf(string Name, bool TypeDef, Asn1SetOfValues Size, 
			Asn1Type ElementType, Asn1Document Document)
			: base(Name, TypeDef, Document)
		{
			this.size = Size;
			this.elementType = ElementType;
	
			this.SetAsChild(this.size);
			this.SetAsChild(this.elementType);
		}

		/// <summary>
		/// Optional SIZE
		/// </summary>
		public Asn1SetOfValues Size => this.size;

		/// <summary>
		/// Element Type
		/// </summary>
		public Asn1Type ElementType => this.elementType;

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType
		{
			get
			{
				return this.elementType.CSharpType + "[]";
			}
		}

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => acceptedTags;

		private static readonly Asn1Tag[] acceptedTags = new Asn1Tag[]
		{
			new Asn1Tag(UniversalTagNumber.SequenceOf, true)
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
			if (Pass == CSharpExportPass.Implicit ||
				Pass == CSharpExportPass.Preprocess ||
				Pass == CSharpExportPass.Variables)
			{
				// Element types defined inside the type may contain restrictions,
				// requiring variables to be defined.

				await this.elementType.ExportCSharp(Output, State, Indent, Pass);
			}
			else if (Pass == CSharpExportPass.Explicit)
			{
				await this.elementType.ExportCSharp(Output, State, Indent, Pass);
				Output.Append("[]");
			}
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
		public override async Task ExportReadCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			if (Tags.HasValue)
			{
				Output.Append("ReadArray");
				Output.Append(Tags.Value.ToString());
			}
			else
				Output.Append("ReadSequenceOf");   // Only accepts the SEQUENCE tag.

			Output.Append('<');
			Output.Append(this.elementType.CSharpType);
			Output.Append(">(");
			Output.Append(State.Reader);
			Output.Append(", ");

			if (Tags.HasValue)
			{
				Output.Append(TagIndexToCSharp(Index));
				Output.Append(", ");
			}

			await this.ExportTryReadItemCSharp(Output, State, Indent);
			Output.Append(")");
		}

		/// <summary>
		/// Exports a lambda expression reading an item of the sequence to C#.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		private async Task ExportTryReadItemCSharp(StringBuilder Output, CSharpExportState State,
			int Indent)
		{
			string ItemName = State.BeginLambda();

			Output.Append("(Asn1F.AsnReader ");
			Output.Append(State.Reader);
			Output.Append(", out ");
			Output.Append(this.elementType.CSharpType);
			if (!this.elementType.ByReference)
				Output.Append('?');
			Output.Append(' ');
			Output.Append(ItemName);
			Output.Append(") => ");

			await this.elementType.ExportTryReadCSharp(Output, State, Indent + 1,
				string.Empty, null, ItemName, 0, null);

			State.EndLambda();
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
		public override async Task ExportTryReadCSharp(StringBuilder Output, 
			CSharpExportState State, int Indent, string MemberOf, string DefaultName, 
			string ItemName, int Index, Asn1Tags? Tags)
		{
			if (Tags.HasValue)
			{
				Output.Append("TryReadArray");
				Output.Append(Tags.Value.ToString());
			}
			else
				Output.Append("TryReadSequenceOf");   // Only accepts the SEQUENCE tag.

			Output.Append('<');
			Output.Append(this.elementType.CSharpType);
			Output.Append(">(");
			Output.Append(State.Reader);
			Output.Append(", ");

			if (Tags.HasValue)
			{
				Output.Append(TagIndexToCSharp(Index));
				Output.Append(", ");
			}

			await this.ExportTryReadItemCSharp(Output, State, Indent);

			if (string.IsNullOrEmpty(ItemName))
				Output.Append(", default, out var _Items) ? _Items : default");
			else
			{
				Output.Append(", ");
				Output.Append(DefaultName ?? "default");
				Output.Append(", out ");
				Output.Append(ItemName);
				Output.Append(')');
			}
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
		public override async Task ExportWriteCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			Output.Append("WriteArray");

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

			string ItemName = State.BeginLambda();

			Output.Append(", (Asn1F.AsnWriter ");
			Output.Append(State.Writer);
			Output.Append(", ");
			Output.Append(this.elementType.CSharpType);
			Output.Append(' ');
			Output.Append(ItemName);
			Output.Append(") => ");

			await this.elementType.ExportWriteCSharp(Output, State, Indent + 1,
				ItemName, 0, null);

			State.EndLambda();

			Output.Append(')');
		}

		/// <summary>
		/// Gets the components associated with the node.
		/// </summary>
		/// <returns>Array of components.</returns>
		public override Asn1Node[] GetComponents()
		{
			return new Asn1Node[] { this.elementType };
		}

	}
}
