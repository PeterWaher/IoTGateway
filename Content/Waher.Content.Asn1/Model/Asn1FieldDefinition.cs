using System;
using System.Formats.Asn1;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Types;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Represents an ASN.1 field definition.
	/// </summary>
	public class Asn1FieldDefinition : Asn1Node
	{
		private readonly string fieldName;
		private readonly string fieldNameCSharp;
		private Asn1Type type;
		private Asn1Tag? tag;
		private string[] definitionTokens = null;
		private int definitionStart = -1;
		private int definitionEnd = -1;

		/// <summary>
		/// Represents an ASN.1 field definition.
		/// </summary>
		/// <param name="FieldName">Field name.</param>
		/// <param name="Tag">Tag</param>
		/// <param name="Type">Type.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1FieldDefinition(string FieldName, Asn1Tag? Tag, Asn1Type Type,
			Asn1Document Document)
			: base(Document)
		{
			this.fieldName = FieldName;
			this.fieldNameCSharp = ToCSharp(FieldName);
			this.type = Type;
			this.tag = Tag;

			this.SetAsChild(this.type);
		}

		/// <summary>
		/// Field Name
		/// </summary>
		public string Name => this.fieldName;

		/// <summary>
		/// If the named node represents a type.
		/// </summary>
		public bool IsType => false;

		/// <summary>
		/// ASN.1 type reference.
		/// </summary>
		public Asn1Type Type
		{
			get => this.type;
			internal set => this.type = value;
		}

		/// <summary>
		/// Gets the fully qualified name, in reverse order.
		/// </summary>
		public void GetFullyQualifiedName(ChunkedList<string> Fqn)
		{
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
		public override Asn1Tag[] AcceptedTags => this.GetAcceptedTags(null);

		/// <summary>
		/// Gets the accepted ASN.1 tags.
		/// </summary>
		/// <param name="AutomaticIndex">Tag number assigned by automatic tagging, or null
		/// if automatic tagging is not applied.</param>
		/// <returns>Accepted ASN.1 tags.</returns>
		public Asn1Tag[] GetAcceptedTags(int? AutomaticIndex)
		{
			Asn1Tags? Tags = this.GetTags(AutomaticIndex, out int Index);

			if (Tags.HasValue)
			{
				// Explicit tags are constructed, regardless of the tags accepted by the
				// type. (Recursive types, such as CHOICE types containing tagged
				// alternatives of the same type, are always explicitly tagged.)

				if (Tags.Value == Asn1Tags.Explicit)
					return ApplyTag(Array.Empty<Asn1Tag>(), Index, Tags.Value);
				else
					return ApplyTag(this.type.AcceptedTags, Index, Tags.Value);
			}
			else
				return this.type.AcceptedTags;
		}

		/// <summary>
		/// Tag of the field, if tagged.
		/// </summary>
		public Asn1Tag? Tag => this.tag;

		/// <summary>
		/// Gets how the field is tagged.
		/// </summary>
		/// <param name="AutomaticIndex">Tag number assigned by automatic tagging, or null
		/// if automatic tagging is not applied.</param>
		/// <param name="Index">Tag index, if tagged.</param>
		/// <returns>How the field is tagged, or null if not tagged.</returns>
		public Asn1Tags? GetTags(int? AutomaticIndex, out int Index)
		{
			if (this.tag.HasValue)
			{
				Index = Construct.ToIndex(this.tag.Value);

				if (this.type.UntaggedChoiceOrOpenType || this.type.DummyReference)
					return Asn1Tags.Explicit;   // Untagged CHOICE and open types, and dummy references, are always explicitly tagged.

				switch (this.type.Tags)
				{
					case Asn1Tags.Implicit:
					case Asn1Tags.Automatic:
						return Asn1Tags.Implicit;

					default:
						return Asn1Tags.Explicit;
				}
			}
			else if (AutomaticIndex.HasValue)
			{
				Index = AutomaticIndex.Value;

				if (this.type.UntaggedChoiceOrOpenType || this.type.DummyReference)
					return Asn1Tags.Explicit;   // Untagged CHOICE and open types, and dummy references, are always explicitly tagged.
				else
					return Asn1Tags.Implicit;
			}
			else
			{
				Index = 0;
				return null;
			}
		}

		internal void SetTag(Asn1Tag? Tag)
		{
			this.tag = Tag;
		}

		/// <summary>
		/// Sets the position of the definition of the field, in the text of the document
		/// defining it.
		/// </summary>
		/// <param name="Start">Start position.</param>
		/// <param name="End">End position.</param>
		internal void SetDefinitionPosition(int Start, int End)
		{
			this.definitionStart = Start;
			this.definitionEnd = End;
			this.definitionTokens = null;
		}

		/// <summary>
		/// Tokens of the definition of the field (name, tag, type, constraints and
		/// default value), as written in the document defining it, or null, if not
		/// available. Fields of types instantiated from parameterized types, and fields
		/// created by the parser, have no tokens.
		/// </summary>
		internal string[] DefinitionTokens
		{
			get
			{
				if (this.definitionTokens is null && this.definitionStart >= 0)
				{
					this.definitionTokens = this.Document.GetTokens(this.definitionStart,
						this.definitionEnd);
				}

				return this.definitionTokens;
			}
		}

		/// <summary>
		/// If the node is optional
		/// </summary>
		public override bool? Optional => base.Optional ?? this.type.Optional;

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(this.fieldName);
			sb.Append(" : ");
			sb.Append(this.type.ToString());

			if (this.tag.HasValue)
			{
				sb.Append(" [");
				sb.Append(this.tag.Value.ToString());
				sb.Append(']');
			}

			return sb.ToString();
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
			if (Pass == CSharpExportPass.Explicit)
			{
				if (State.Settings.IdentifiableTypes.TryGetIdentifiedContent(this,
					out IdentifiedContent Content))
				{
					// Content identified by an Object Identifier: Decoded value, and
					// encoded value (used if no decoded value is available).

					JSON.Indent(Output, Indent);
					Output.Append("public ");
					Output.Append(Content.GetTypedType(State));
					Output.Append(' ');
					Output.Append(Content.TypedName);
					Output.AppendLine(";");

					JSON.Indent(Output, Indent);
					Output.Append("public ");
					Output.Append(Content.RawType);
					Output.Append(' ');
					Output.Append(Content.RawName);
					Output.AppendLine(";");

					return;
				}

				JSON.Indent(Output, Indent);
				Output.Append("public ");

				if (this.type is Asn1TypeReference TypeRef)
					Output.Append(await TypeRef.GetCSharpIdentifier(State));
				else
					Output.Append(this.type.CSharpType);
				
				if (!this.type.ByReference &&
					(this.Optional ?? false) &&
					!(this.type.Optional ?? false))
				{
					Output.Append('?');
				}

				Output.Append(' ');
				Output.Append(this.fieldNameCSharp);

				if (!(this.type.Default is null))
				{
					Output.Append(" = ");

					if (this.type.Default is Asn1Value Value)
						await Value.ExportValueCSharp(Output, State, Indent, this.type);
					else
						await this.type.Default.ExportCSharp(Output, State, Indent, Pass);
				}

				Output.AppendLine(";");
			}
			else
			{
				if (Pass == CSharpExportPass.Preprocess || Pass == CSharpExportPass.Variables)
				{
					await this.type.ExportRestrictionCSharp(Output, State, Indent,
						this.fieldNameCSharp, Pass);
				}

				await this.type.ExportCSharp(Output, State, Indent, Pass);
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
		/// <param name="Tags">How to encode tags. Only <see cref="Asn1Tags.Automatic"/>
		/// is used, to tell the field automatic tagging is applied.</param>
		public override async Task ExportReadCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			if (State.Settings.IdentifiableTypes.TryGetIdentifiedContent(this,
				out IdentifiedContent Content))
			{
				// Content identified by an Object Identifier is read as an encoded value,
				// and decoded when all components have been read.

				bool EncodedBak = State.EncodedOpenTypes;
				State.EncodedOpenTypes = Content.EncodedOpenTypes;

				try
				{
					await this.ExportFieldReadCSharp(Output, State, Indent,
						MemberOf + "." + Content.RawName, Index, Tags);
				}
				finally
				{
					State.EncodedOpenTypes = EncodedBak;
				}
			}
			else
			{
				await this.ExportFieldReadCSharp(Output, State, Indent,
					MemberOf + "." + this.fieldNameCSharp, Index, Tags);
			}
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Name">C# reference to the field being read.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags. Only <see cref="Asn1Tags.Automatic"/>
		/// is used, to tell the field automatic tagging is applied.</param>
		private async Task ExportFieldReadCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string Name, int Index, Asn1Tags? Tags)
		{
			if (this.type.Optional ?? false)
			{
				await this.ExportTryReadCSharp(Output, State, Indent, string.Empty,
					Name, Name, Index, Tags);
			}
			else
			{
				Tags = this.GetTags(Tags == Asn1Tags.Automatic ? Index : (int?)null, out Index);

				JSON.Indent(Output, Indent);
				Output.Append(Name);
				Output.Append(" = ");

				await this.type.ExportReadCSharp(Output, State, Indent + 1, string.Empty,
					Index, Tags);

				Output.AppendLine(";");
			}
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
			StringBuilder Temp = new StringBuilder();
			string Name = VariableName + "." + this.fieldNameCSharp;
			bool Identified = State.Settings.IdentifiableTypes.TryGetIdentifiedContent(this,
				out IdentifiedContent Content);
			bool Conditional = Identified || (this.type.Optional ?? false);

			if (Conditional)
				await this.type.ExportRestrictionCheck(Temp, State, Indent + 1, Name);
			else
				await this.type.ExportRestrictionCheck(Temp, State, Indent, Name);

			string Check = Temp.ToString();

			if (Identified)
			{
				// Constraints of content identified by an Object Identifier are checked
				// on the encoded value, if available. (Names of variables defining the
				// constraints are derived from the name of the field.) Values only
				// available in decoded form are not checked.

				string RawName = VariableName + "." + Content.RawName;

				Check = Regex.Replace(Check, @"(?<![\w.@])" + Regex.Escape(Name) + @"(?![\w])",
					RawName.Replace("$", "$$"));
				Name = RawName;
			}

			if (!string.IsNullOrWhiteSpace(Check))
			{
				if (Conditional)
				{
					JSON.Indent(Output, Indent);
					Output.Append("if (!(");
					Output.Append(Name);
					Output.AppendLine(" is null))");

					if (Check.IndexOfAny(CommonTypes.CRLF) >= 0)
					{
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");

						Output.Append(Check);

						JSON.Indent(Output, Indent);
						Output.AppendLine("}");
					}
					else
						Output.Append(Check);
				}
				else
					Output.Append(Check);
			}
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="DefaultName">Name of default value.</param>
		/// <param name="ItemName">Name of item variable.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags. Only <see cref="Asn1Tags.Automatic"/>
		/// is used, to tell the field automatic tagging is applied.</param>
		public override async Task ExportTryReadCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, string DefaultName,
			string ItemName, int Index, Asn1Tags? Tags)
		{
			Tags = this.GetTags(Tags == Asn1Tags.Automatic ? Index : (int?)null, out Index);

			JSON.Indent(Output, Indent);

			if (string.IsNullOrEmpty(ItemName))
			{
				await this.type.ExportTryReadCSharp(Output, State, Indent, string.Empty,
					null, MemberOf + "." + this.fieldNameCSharp, Index, Tags);
			}
			else
			{
				await this.type.ExportTryReadCSharp(Output, State, Indent, string.Empty,
					DefaultName, ItemName, Index, Tags);

				if (!string.IsNullOrEmpty(MemberOf))
				{
					Output.AppendLine(";");

					JSON.Indent(Output, Indent);
					Output.Append(MemberOf);
					Output.Append('.');
					Output.Append(this.fieldNameCSharp);
					Output.Append(" = ");
					Output.Append(ItemName);
				}
			}

			Output.AppendLine(";");
		}

		/// <summary>
		/// Exports write logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags. Only <see cref="Asn1Tags.Automatic"/>
		/// is used, to tell the field automatic tagging is applied.</param>
		public override async Task ExportWriteCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, int Index, 
			Asn1Tags? Tags)
		{
			string Name = MemberOf + "." + this.fieldNameCSharp;

			Tags = this.GetTags(Tags == Asn1Tags.Automatic ? Index : (int?)null, out Index);

			if (State.Settings.IdentifiableTypes.TryGetIdentifiedContent(this,
				out IdentifiedContent Content))
			{
				// Content identified by an Object Identifier: The decoded value is encoded,
				// if available. Otherwise, the encoded value is written.

				bool EncodedBak = State.EncodedOpenTypes;

				JSON.Indent(Output, Indent);

				if (this.Optional ?? this.type.Optional ?? false)
				{
					Output.Append("if (");
					await this.ExportPresentCSharp(Output, State, Indent, MemberOf);
					Output.AppendLine(")");

					Indent++;
					JSON.Indent(Output, Indent);
				}

				State.EncodedOpenTypes = Content.EncodedOpenTypes;

				try
				{
					await this.type.ExportWriteCSharp(Output, State, Indent,
						Content.GetEncodeExpression(MemberOf, State.Writer + ".RuleSet"), Index, Tags);
				}
				finally
				{
					State.EncodedOpenTypes = EncodedBak;
				}

				Output.AppendLine(";");
				return;
			}

			// Selected NULL alternatives of CHOICE types are written regardless of the
			// value of the member, as NULL values carry no information.

			bool NullAlternative = this.Parent is Asn1Choice &&
				Asn1Value.GetDefinition(this.type) is Asn1Null;

			JSON.Indent(Output, Indent);

			if ((this.Optional ?? this.type.Optional ?? false) && !NullAlternative)
			{
				Output.Append("if (");
				await this.ExportPresentCSharp(Output, State, Indent, MemberOf);
				Output.AppendLine(")");

				JSON.Indent(Output, Indent + 1);

				if (this.type.ByReference)
				{
					await this.type.ExportWriteCSharp(Output, State, Indent + 1,
						Name, Index, Tags);
				}
				else
				{
					await this.type.ExportWriteCSharp(Output, State, Indent + 1,
						Name + ".Value", Index, Tags);
				}
			}
			else
				await this.type.ExportWriteCSharp(Output, State, Indent, Name, Index, Tags);

			Output.AppendLine(";");
		}

		/// <summary>
		/// Exports a C# condition checking if an optional field has a value that is encoded.
		/// Values equal to the default value are not encoded (X.690, clause 11.5).
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		internal async Task ExportPresentCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf)
		{
			string Name = MemberOf + "." + this.fieldNameCSharp;

			if (State.Settings.IdentifiableTypes.TryGetIdentifiedContent(this,
				out IdentifiedContent Content))
			{
				// Decoded value, or encoded value.

				Output.Append("!(");
				Output.Append(Name);
				Output.Append(" is null) || !(");
				Output.Append(MemberOf);
				Output.Append('.');
				Output.Append(Content.RawName);
				Output.Append(" is null)");
				return;
			}

			if (this.type.ByReference)
			{
				Output.Append("!(");
				Output.Append(ToCSharp(Name));
				Output.Append(" is null)");
			}
			else
			{
				Output.Append(ToCSharp(Name));
				Output.Append(".HasValue");
			}

			if (this.type.Default is Asn1Value Default)
			{
				if (this.type.ByReference)
				{
					Output.Append(" && !AreEqual(");
					Output.Append(ToCSharp(Name));
					Output.Append(", ");
				}
				else
				{
					Output.Append(" && !");
					Output.Append(ToCSharp(Name));
					Output.Append(".Value.Equals(");
				}

				await Default.ExportValueCSharp(Output, State, Indent, this.type);
				Output.Append(')');
			}
		}
	}
}
