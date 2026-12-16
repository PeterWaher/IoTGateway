using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Macro;

namespace Waher.Content.Asn1.Model.Types
{
	/// <summary>
	/// Represents an ASN.1 type reference.
	/// </summary>
	public class Asn1TypeReference : Asn1Type
	{
		private readonly string identifier;

		/// <summary>
		/// Represents an ASN.1 type reference.
		/// </summary>
		/// <param name="Identifier">Identifier</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1TypeReference(string Identifier, Asn1Document Document)
			: base(Document)
		{
			this.identifier = Identifier;
		}

		/// <summary>
		/// Identifier
		/// </summary>
		public string Identifier => this.identifier;

		/// <inheritdoc/>
		public override string ToString()
		{
			return "Reference: " + this.identifier;
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType
		{
			get
			{
				if (this.Document.aliases.TryGetValue(this.identifier, out Asn1TypeDefinition TypeDef))
				{
					string s = TypeDef.CSharpType;

					if (!TypeDef.ByReference &&
						(this.Optional ?? false) &&
						!(TypeDef.Optional ?? false))
					{
						s += "?";
					}

					return s;
				}
				else if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
					return Node.CSharpType;
				else
					return ToCSharp(this.identifier);
			}
		}

		/// <summary>
		/// If the type is passed by reference.
		/// </summary>
		public override bool ByReference
		{
			get
			{
				if (this.Document.TryGetNamedNode(this.identifier, out Asn1Type Type))
					return Type.ByReference;
				else
					return true;
			}
		}

		/// <summary>
		/// If the type is a constructed type.
		/// </summary>
		public override bool ConstructedType
		{
			get
			{
				if (this.Document.TryGetNamedNode(this.identifier, out Asn1Type Type))
					return Type.ConstructedType;
				else
					return true;
			}
		}

		/// <summary>
		/// If the node represents an untagged CHOICE type or an untagged open type. Tags
		/// applied to such types are always explicit.
		/// </summary>
		public override bool UntaggedChoiceOrOpenType
		{
			get
			{
				if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
					return Node.UntaggedChoiceOrOpenType;
				else
					return false;
			}
		}

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags
		{
			get
			{
				if (this.Document.aliases.TryGetValue(this.identifier, out Asn1TypeDefinition TypeDef))
					return TypeDef.AcceptedTags;
				else if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
					return Node.AcceptedTags;
				else
					return base.AcceptedTags;
			}
		}

		/// <summary>
		/// If the node is optional
		/// </summary>
		public override bool? Optional
		{
			get
			{
				if (base.Optional.HasValue)
					return base.Optional;
				else if (this.Document.aliases.TryGetValue(this.identifier, out Asn1TypeDefinition TypeDef))
					return TypeDef.Optional;
				else if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
					return Node.Optional;
				else
					return base.Optional;
			}
		}

		/// <summary>
		/// Exports to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		public override async Task ExportCSharp(StringBuilder Output, CSharpExportState State, int Indent, CSharpExportPass Pass)
		{
			if (Pass == CSharpExportPass.Explicit)
			{
				if (this.Document.aliases.TryGetValue(this.identifier, out Asn1TypeDefinition TypeDef))
				{
					if (TypeDef.Definition is Asn1Enumeration)
						Output.Append(ToCSharp(State, TypeDef.Definition, TypeDef.Name));   // Enumerations are generated using the name of the type definition.
					else
						await TypeDef.Definition.ExportCSharp(Output, State, Indent, Pass);
				}
				else if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
					Output.Append(ToCSharp(State, this, Node.CSharpType));
				else
					Output.Append(ToCSharp(State, this, this.identifier));
			}
		}

		/// <summary>
		/// Gets a C# identifier reference for the referenced type.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <returns>C# identifier.</returns>
		public async Task<string> GetCSharpIdentifier(CSharpExportState State)
		{
			if (this.Document.aliases.TryGetValue(this.identifier, out Asn1TypeDefinition TypeDef))
				return await this.GetCSharpIdentifier(State, TypeDef);
			else if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
			{
				if (Node is Asn1TypeDefinition TypeDef2)
					return await this.GetCSharpIdentifier(State, TypeDef2);
				else if (Node is INamedNode NamedNode && !string.IsNullOrEmpty(NamedNode.Name))
					return ToCSharp(State, Node, NamedNode.Name);
				else
					return ToCSharp(State, Node, this.identifier);
			}
			else
				return ToCSharp(State, this, this.identifier);
		}

		/// <summary>
		/// Gets a C# identifier reference for the referenced type.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <param name="TypeDef">Type definition</param>
		/// <returns>C# identifier.</returns>
		public async Task<string> GetCSharpIdentifier(CSharpExportState State,
			Asn1TypeDefinition TypeDef)
		{
			string s;

			if ((TypeDef.ConstructedType && !(TypeDef.Definition is Asn1TypeReference)) ||
				TypeDef.Definition is Asn1Enumeration)
			{
				s = ToCSharp(State, TypeDef.Definition, this.identifier);
			}
			else if (TypeDef.Definition is Asn1SequenceOf || TypeDef.Definition is Asn1SetOf)
			{
				// Element types defined inside SEQUENCE OF and SET OF types are generated
				// separately, and must not be generated again.

				s = await Asn1Value.GetCSharpTypeName(TypeDef.Definition, State, 0);
			}
			else
			{
				StringBuilder sb = new StringBuilder();
				await TypeDef.Definition.ExportCSharp(sb, State, 0, CSharpExportPass.Explicit);
				s = sb.ToString();
			}

			if (!TypeDef.ByReference &&
				(this.Optional ?? false) &&
				!(TypeDef.Optional ?? false))
			{
				s += "?";
			}

			return s;
		}

		/// <summary>
		/// Parses the portion of the document at the current position, according to the type.
		/// </summary>
		/// <param name="Document">ASN.1 document being parsed.</param>
		/// <param name="Macro">Macro performing parsing.</param>
		/// <returns>Parsed ASN.1 node.</returns>
		public override Asn1Node Parse(Asn1Document Document, Asn1Macro Macro)
		{
			if (!Macro.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
				throw Document.SyntaxError("Type named " + this.identifier + " not found.");

			if (Node is Asn1Type Type)
				return Type.Parse(Document, Macro);
			else if (Node is Asn1FieldDefinition FieldDef)
				return FieldDef.Type.Parse(Document, Macro);

			throw Document.SyntaxError("Type expected.");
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
			if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
				return Node.ExportReadCSharp(Output, State, Indent, MemberOf, Index, Tags);
			else
			{
				ExportConstructReadCSharp(Output, State, ToCSharp(State, this, this.identifier),
					Index, Tags);

				return Task.CompletedTask;
			}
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
			if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
			{
				return Node.ExportTryReadCSharp(Output, State, Indent, MemberOf,
					DefaultName, ItemName, Index, Tags);
			}
			else
			{
				ExportConstructTryReadCSharp(Output, State, ToCSharp(State, this, this.identifier),
					DefaultName, ItemName, Index, Tags);

				return Task.CompletedTask;
			}
		}

		/// <summary>
		/// Exports any restriction to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="VariableName">Name of variable to check.</param>
		/// <param name="Pass">Export pass</param>
		public override async Task ExportRestrictionCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string VariableName,
			CSharpExportPass Pass)
		{
			if (!(this.Restriction is null))   // Constraint on the referenced type.
				await base.ExportRestrictionCSharp(Output, State, Indent, VariableName, Pass);

			if (this.Document.TryGetNamedNode(this.identifier, out Asn1Type Type))
				await Type.ExportRestrictionCSharp(Output, State, Indent, VariableName, Pass);
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="VariableName">Name of variable to check.</param>
		public override async Task ExportRestrictionCheck(StringBuilder Output,
			CSharpExportState State, int Indent, string VariableName)
		{
			if (!(this.Restriction is null))   // Constraint on the referenced type.
				await base.ExportRestrictionCheck(Output, State, Indent, VariableName);

			if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
				await Node.ExportRestrictionCheck(Output, State, Indent, VariableName);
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
		public override Task ExportWriteCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, int Index,
			Asn1Tags? Tags)
		{
			if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
				return Node.ExportWriteCSharp(Output, State, Indent, MemberOf, Index, Tags);
			else
			{
				ExportConstructWriteCSharp(Output, State, MemberOf, Index, Tags);
				return Task.CompletedTask;
			}
		}

		/// <summary>
		/// Tries to get a typed node from the node.
		/// </summary>
		/// <typeparam name="T">Type of node to get.</typeparam>
		/// <param name="Result">Typed result, if successful.</param>
		/// <returns>If a typed node of the specific type could be retrieved.</returns>
		public override bool TryGetType<T>(out T Result)
		{
			if (this.Document.TryGetNamedNode(this.identifier,out Result))
				return true;
			else
				return base.TryGetType(out Result);
		}

	}
}
