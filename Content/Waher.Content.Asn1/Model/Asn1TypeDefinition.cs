using System;
using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Classes;
using Waher.Content.Asn1.Model.Macro;
using Waher.Content.Asn1.Model.Types;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Represents an ASN.1 Type definition.
	/// </summary>
	public class Asn1TypeDefinition : Asn1Type, INamedNode
	{
		private readonly Asn1ClassReference[] classReferences;
		private readonly Asn1Type definition;
		private readonly Asn1Tag? tag;
		private readonly string typeName;
		private readonly bool hasClassReferences;
		private Asn1Value valueSet;
		private bool template = false;
		private Func<string, bool, Asn1Type> parser = null;

		/// <summary>
		/// Represents an ASN.1 Type definition.
		/// </summary>
		/// <param name="TypeName">Type name.</param>
		/// <param name="Tag">Tag</param>
		/// <param name="Definition">Definition</param>
		/// <param name="ClassReferences">Optional class references.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1TypeDefinition(string TypeName, Asn1Tag? Tag, Asn1Type Definition,
			Asn1ClassReference[] ClassReferences, Asn1Document Document)
			: base(Document)
		{
			this.typeName = TypeName;
			this.definition = Definition;
			this.tag = Tag;
			this.classReferences = ClassReferences ?? Array.Empty<Asn1ClassReference>();
			this.hasClassReferences = this.classReferences.Length > 0;

			this.SetAsChild(this.definition);
		}

		/// <summary>
		/// Type Name
		/// </summary>
		public string Name => this.typeName;

		/// <summary>
		/// If the named node represents a type.
		/// </summary>
		public bool IsType => true;

		/// <summary>
		/// Class references, if any.
		/// </summary>
		public Asn1ClassReference[] ClassReferences => this.classReferences;

		/// <summary>
		/// If type definition has class references.
		/// </summary>
		public bool HasClassReferences => this.hasClassReferences;

		/// <summary>
		/// Gets the fully qualified name, in reverse order.
		/// </summary>
		public void GetFullyQualifiedName(ChunkedList<string> Fqn)
		{
			if (Fqn.Count == 0 || Fqn[Fqn.Count - 1] != this.Name)
				Fqn.Add(this.Name);

			if (this.TryGetAncestor(out INamedNode Container))
				Container.GetFullyQualifiedName(Fqn);
		}

		/// <summary>
		/// If the named element must be qualified.
		/// </summary>
		public bool MustBeQualified => false;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags
		{
			get
			{
				if (this.tag.HasValue)
				{
					return ApplyTag(this.definition.AcceptedTags,
						Construct.ToIndex(this.tag.Value), this.TagMode);
				}
				else
					return this.definition.AcceptedTags;
			}
		}

		/// <summary>
		/// Tag of the type definition, if tagged.
		/// </summary>
		public Asn1Tag? Tag => this.tag;

		/// <summary>
		/// How the tag of the type definition is encoded.
		/// </summary>
		public Asn1Tags TagMode
		{
			get
			{
				if (this.definition.UntaggedChoiceOrOpenType || this.definition.DummyReference)
					return Asn1Tags.Explicit;   // Untagged CHOICE and open types, and dummy references, are always explicitly tagged.

				switch (this.definition.Tags)
				{
					case Asn1Tags.Implicit:
					case Asn1Tags.Automatic:
						return Asn1Tags.Implicit;

					default:
						return Asn1Tags.Explicit;
				}
			}
		}

		/// <summary>
		/// If the node represents an untagged CHOICE type or an untagged open type. Tags
		/// applied to such types are always explicit.
		/// </summary>
		public override bool UntaggedChoiceOrOpenType =>
			!this.tag.HasValue && this.definition.UntaggedChoiceOrOpenType;

		/// <summary>
		/// If a class encoding the tag of the type definition is generated for the type.
		/// This is the case for SEQUENCE, SET and CHOICE types.
		/// </summary>
		private bool EncodesTag =>
			this.definition.ConstructedType && !(this.definition is Asn1TypeReference);

		/// <summary>
		/// If the type is passed by reference.
		/// </summary>
		public override bool ByReference => this.definition.ByReference;

		/// <summary>
		/// If the type is a constructed type.
		/// </summary>
		public override bool ConstructedType => this.definition.ConstructedType;

		/// <summary>
		/// Type definition
		/// </summary>
		public Asn1Type Definition => this.definition;

		/// <summary>
		/// If the node is optional
		/// </summary>
		public override bool? Optional => base.Optional ?? this.definition.Optional;

		/// <summary>
		/// Optional defined value set.
		/// </summary>
		public Asn1Value ValueSet
		{
			get => this.valueSet;
			internal set => this.valueSet = value;
		}

		/// <summary>
		/// If the type definition is a parameterized type, with type or value parameters
		/// used in the definition (X.683). Such definitions are templates, that are
		/// instantiated where they are referenced, and are not exported themselves.
		/// </summary>
		public bool Template
		{
			get => this.template;
			internal set => this.template = value;
		}

		/// <summary>
		/// Method that parses the definition again, in the context where it was defined,
		/// given a name for the type, and if it is defined by a type definition. Used to
		/// create new instances of the components of the type, when included in other
		/// types (COMPONENTS OF).
		/// </summary>
		internal Func<string, bool, Asn1Type> Parser
		{
			get => this.parser;
			set => this.parser = value;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(this.typeName);

			if (this.tag.HasValue)
			{
				int TagNr = this.tag.Value.TagValue;

				switch (this.tag.Value.TagClass)
				{
					case TagClass.Universal:
						sb.Append(' ');
						sb.Append((UniversalTagNumber)TagNr);
						break;

					case TagClass.Application:
						sb.Append(" [APPLICATION ");
						sb.Append(TagNr.ToString());
						sb.Append(']');
						break;

					case TagClass.Private:
						sb.Append(" [PRIVATE ");
						sb.Append(TagNr.ToString());
						sb.Append(']');
						break;

					case TagClass.ContextSpecific:
						sb.Append(" [CONTEXT SPECIFIC ");
						sb.Append(TagNr.ToString());
						sb.Append(']');
						break;

				}
			}

			return sb.ToString();
		}

		/// <summary>
		/// Parses the portion of the document at the current position, according to the type.
		/// </summary>
		/// <param name="Document">ASN.1 document being parsed.</param>
		/// <param name="Macro">Macro performing parsing.</param>
		/// <returns>Parsed ASN.1 node.</returns>
		public override Asn1Node Parse(Asn1Document Document, Asn1Macro Macro)
		{
			return this.definition.Parse(Document, Macro);
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType
		{
			get
			{
				if (this.definition is Asn1TypeReference TypeRef)
					return TypeRef.CSharpType;
				else if (this.definition.ConstructedType)
					return this.ToQualifiedCSharp(this.Name);
				else
					return this.definition.CSharpType;
			}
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
			if (this.template)
				return;     // Instantiated where referenced.

			if (this.definition is Asn1TypeReference &&
				!this.tag.HasValue &&
				this.TryGetType(out Asn1ClassDefinition _))
			{
				// Class alias (X.681, §9.1): Interfaces and abstract base classes of types
				// identified by Object Identifiers, in type fields of information objects
				// defined using the alias.

				if (Pass == CSharpExportPass.Explicit)
					State.Settings.IdentifiableTypes.ExportInterfaces(Output, State, Indent, this);

				return;
			}

			if (!this.definition.ConstructedType && !(this.definition is Asn1Enumeration))
			{
				// Types defined inside SEQUENCE OF and SET OF type definitions are
				// exported as types of their own.

				Asn1Type ElementType;

				if (this.definition is Asn1SequenceOf SequenceOf)
					ElementType = SequenceOf.ElementType;
				else if (this.definition is Asn1SetOf SetOf)
					ElementType = SetOf.Type;
				else
					ElementType = null;

				if (ElementType is Asn1List)
				{
					if (Pass == CSharpExportPass.Preprocess || Pass == CSharpExportPass.Variables)
						await ElementType.ExportCSharp(Output, State, Indent, Pass);
					else if (Pass == CSharpExportPass.Explicit)
						await ElementType.ExportCSharp(Output, State, Indent, CSharpExportPass.Implicit);
				}
			}
			else if (Pass == CSharpExportPass.Preprocess || Pass == CSharpExportPass.Variables)
				await this.definition.ExportCSharp(Output, State, Indent, Pass);
			else if (Pass == CSharpExportPass.Explicit)
				await this.definition.ExportCSharp(Output, State, Indent, CSharpExportPass.Implicit);

			// Value class for values of the type, if identified by Object Identifiers, and
			// no class identified by them is generated for the type (as for SEQUENCE, SET
			// and CHOICE types).

			if (Pass == CSharpExportPass.Explicit)
				await State.Settings.IdentifiableTypes.ExportValueClass(Output, State, Indent, this);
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
			if (!this.tag.HasValue || this.EncodesTag)
			{
				await this.definition.ExportReadCSharp(Output, State, Indent, MemberOf,
					Index, Tags);
			}
			else if (Tags == Asn1Tags.Explicit)
			{
				Output.Append("ReadExplicit(");
				Output.Append(State.Reader);
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));

				State.BeginLambda();

				Output.Append(", (Asn1F.AsnReader ");
				Output.Append(State.Reader);
				Output.Append(") => ");

				await this.definition.ExportReadCSharp(Output, State, Indent, MemberOf,
					Construct.ToIndex(this.tag.Value), this.TagMode);

				State.EndLambda();

				Output.Append(')');
			}
			else
			{
				await this.definition.ExportReadCSharp(Output, State, Indent, MemberOf,
					Tags.HasValue ? Index : Construct.ToIndex(this.tag.Value), this.TagMode);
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
		public override async Task ExportTryReadCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, string DefaultName, 
			string ItemName, int Index, Asn1Tags? Tags)
		{
			if (!this.tag.HasValue || this.EncodesTag)
			{
				await this.definition.ExportTryReadCSharp(Output, State, Indent, MemberOf,
					DefaultName, ItemName, Index, Tags);
			}
			else if (Tags == Asn1Tags.Explicit)
			{
				Output.Append("TryReadExplicit(");
				Output.Append(State.Reader);
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));

				State.BeginLambda();

				Output.Append(", (Asn1F.AsnReader ");
				Output.Append(State.Reader);
				Output.Append(") => ");

				await this.definition.ExportReadCSharp(Output, State, Indent, MemberOf,
					Construct.ToIndex(this.tag.Value), this.TagMode);

				State.EndLambda();

				if (string.IsNullOrEmpty(ItemName))
					Output.Append(", default, out var _Item) ? _Item : default");
				else
				{
					Output.Append(", ");
					Output.Append(DefaultName ?? "default");
					Output.Append(", out ");
					Output.Append(ItemName);
					Output.Append(')');
				}
			}
			else
			{
				await this.definition.ExportTryReadCSharp(Output, State, Indent, MemberOf,
					DefaultName, ItemName, Tags.HasValue ? Index : Construct.ToIndex(this.tag.Value),
					this.TagMode);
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
		public override Task ExportRestrictionCSharp(StringBuilder Output, 
			CSharpExportState State, int Indent, string VariableName, CSharpExportPass Pass)
		{
			return this.definition.ExportRestrictionCSharp(Output, State, Indent, 
				VariableName, Pass);
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="VariableName">Name of variable to check.</param>
		public override Task ExportRestrictionCheck(StringBuilder Output,
			CSharpExportState State, int Indent, string VariableName)
		{
			return this.definition.ExportRestrictionCheck(Output, State, Indent, 
				VariableName);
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
			if (!this.tag.HasValue || this.EncodesTag)
			{
				await this.definition.ExportWriteCSharp(Output, State, Indent, MemberOf,
					Index, Tags);
			}
			else if (Tags == Asn1Tags.Explicit)
			{
				Output.Append("WriteExplicit(");
				Output.Append(State.Writer);
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));

				State.BeginLambda();

				Output.Append(", (Asn1F.AsnWriter ");
				Output.Append(State.Writer);
				Output.Append(") => ");

				await this.definition.ExportWriteCSharp(Output, State, Indent, MemberOf,
					Construct.ToIndex(this.tag.Value), this.TagMode);

				State.EndLambda();

				Output.Append(')');
			}
			else
			{
				await this.definition.ExportWriteCSharp(Output, State, Indent, MemberOf,
					Tags.HasValue ? Index : Construct.ToIndex(this.tag.Value), this.TagMode);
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
			if (base.TryGetType(out Result))
				return true;
			else if (!this.tag.HasValue && this.definition.TryGetType(out Result))
				return true;
			else
				return false;
		}
	}
}
