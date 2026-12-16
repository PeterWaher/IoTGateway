using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Represents a ASN.1 SEQUENCE construct.
	/// </summary>
	public class Asn1Sequence : Asn1List, INamedNode
	{
		/// <summary>
		/// Represents a ASN.1 SEQUENCE construct.
		/// </summary>
		/// <param name="Name">Optional field or type name.</param>
		/// <param name="TypeDef">If construct is part of a type definition.</param>
		/// <param name="Nodes">Nodes</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Sequence(string Name, bool TypeDef, Asn1Node[] Nodes, 
			Asn1Document Document)
			: base(Name, TypeDef, Nodes, Document)
		{
		}

		/// <summary>
		/// If the type is a constructed type.
		/// </summary>
		public override bool ConstructedType => true;

		/// <summary>
		/// If the named node represents a type.
		/// </summary>
		public bool IsType => true;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => acceptedTags;

		private static readonly Asn1Tag[] acceptedTags = new Asn1Tag[]
		{
			new Asn1Tag(UniversalTagNumber.Sequence, true)
		};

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
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType
		{
			get
			{
				if (this.TypeDefinition)
					return this.ToQualifiedCSharp(this.Name);
				else
					return ToCSharp(this.Name) + "Seq";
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
			if (Pass == CSharpExportPass.Preprocess || Pass == CSharpExportPass.Variables)
			{
				foreach (Asn1Node Node in this.Nodes)
					await Node.ExportCSharp(Output, State, Indent, Pass);
			}
			else if (Pass == CSharpExportPass.Explicit && !this.TypeDefinition)
			{
				Output.Append(this.ToCSharpTypeName(State, "Seq"));
			}
			else
			{
				if (Pass == CSharpExportPass.Implicit)
					State.ClosePending(Output);

				if (Pass == CSharpExportPass.Implicit || Pass == CSharpExportPass.Explicit)
				{
					// Class definition

					JSON.Indent(Output, Indent);
					Output.Append("public partial class ");
					Output.Append(ToCSharp(this.Name));
					if (!this.TypeDefinition)
						Output.Append("Seq");
					Output.Append(" : ");
					Output.AppendLine(State.Settings.IdentifiableTypes.GetBaseTypes(this, State));

					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					// Properties

					Indent++;

					foreach (Asn1Node Node in this.Nodes)
						await Node.ExportCSharp(Output, State, Indent, CSharpExportPass.Implicit);

					foreach (Asn1Node Node in this.Nodes)
						await Node.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);

					// public static T Create(Reader)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.Append("public static ");
					Output.Append(this.ToCSharpTypeName(State, "Seq"));
					Output.AppendLine(" Create(Asn1F.AsnReader Reader)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					JSON.Indent(Output, Indent);
					Output.Append(this.ToCSharpTypeName(State, "Seq"));
					Output.Append(" _Result = new ");
					Output.Append(this.ToCSharpTypeName(State, "Seq"));
					Output.AppendLine("();");

					JSON.Indent(Output, Indent);
					Output.AppendLine("_Result.Read(Reader);");

					JSON.Indent(Output, Indent);
					Output.AppendLine("return _Result;");

					Indent--;
					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public void Read(Reader)

					bool Tagged = this.TryGetTypeDefinitionTag(out Asn1Tag Tag,
						out Asn1Tags TagMode);
					bool ExplicitTag = Tagged && TagMode == Asn1Tags.Explicit;

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.AppendLine("public override void Read(Asn1F.AsnReader Reader0)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					JSON.Indent(Output, Indent + 1);
					Output.Append("this.Read(Reader0, ");

					if (Tagged && !ExplicitTag)
						Output.Append(TagToCSharp(new Asn1Tag(Tag.TagClass, Tag.TagValue, true)));
					else
						Output.Append("null");

					Output.AppendLine(");");

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public void Read(Reader, Tag)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.AppendLine("public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					if (ExplicitTag)
					{
						JSON.Indent(Output, Indent);
						Output.Append("Asn1F.AsnReader Reader1 = Reader0.ReadSequence(Tag ?? ");
						Output.Append(TagToCSharp(new Asn1Tag(Tag.TagClass, Tag.TagValue, true)));
						Output.AppendLine(");");

						JSON.Indent(Output, Indent);
						Output.AppendLine("Asn1F.AsnReader Reader = Reader1.ReadSequence();");

						JSON.Indent(Output, Indent);
						Output.AppendLine("Reader1.ThrowIfNotEmpty();");
					}
					else
					{
						JSON.Indent(Output, Indent);
						Output.AppendLine("Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);");
					}

					bool Automatic = this.AutomaticTags;
					int Index = 0;

					foreach (Asn1Node Node in this.Nodes)
					{
						await Node.ExportReadCSharp(Output, State, Indent, "this", Index,
							Automatic ? Asn1Tags.Automatic : (Asn1Tags?)null);
						await Node.ExportRestrictionCheck(Output, State, Indent, "this");

						if (Node is Asn1FieldDefinition)
							Index++;
					}

					if (!this.Extensible)
					{
						Output.AppendLine();
						JSON.Indent(Output, Indent);
						Output.AppendLine("Reader.ThrowIfNotEmpty();");
					}

					// Values identified by Object Identifiers in other components.

					State.Settings.IdentifiableTypes.ExportDecodeCSharp(Output, State, Indent, this);

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public static T TryCreate(Reader, out Result)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.Append("public static bool TryCreate(Asn1F.AsnReader Reader, out ");
					Output.Append(this.ToCSharpTypeName(State, "Seq"));
					Output.AppendLine(" _Result)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					JSON.Indent(Output, Indent);
					Output.Append("if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(");

					if (Tagged)
						Output.Append(TagToCSharp(Tag));
					else
						Output.Append("Asn1F.Asn1Tag.Sequence");

					Output.AppendLine("))");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");
					JSON.Indent(Output, Indent + 1);
					Output.AppendLine("_Result = null;");
					JSON.Indent(Output, Indent + 1);
					Output.AppendLine("return false;");
					JSON.Indent(Output, Indent);
					Output.AppendLine("}");
					Output.AppendLine();

					JSON.Indent(Output, Indent);
					Output.Append("_Result = new ");
					Output.Append(this.ToCSharpTypeName(State, "Seq"));
					Output.AppendLine("();");

					JSON.Indent(Output, Indent);
					Output.AppendLine("_Result.Read(Reader);");

					JSON.Indent(Output, Indent);
					Output.AppendLine("return true;");

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public void Write(Writer)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.AppendLine("public override void Write(Asn1F.AsnWriter Writer)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					JSON.Indent(Output, Indent + 1);
					Output.Append("this.Write(Writer, ");

					if (Tagged && !ExplicitTag)
						Output.Append(TagToCSharp(new Asn1Tag(Tag.TagClass, Tag.TagValue, true)));
					else
						Output.Append("null");

					Output.AppendLine(");");

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public void Write(Writer, Tag)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.AppendLine("public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					if (ExplicitTag)
					{
						JSON.Indent(Output, Indent);
						Output.Append("using (Writer.PushSequence(Tag ?? ");
						Output.Append(TagToCSharp(new Asn1Tag(Tag.TagClass, Tag.TagValue, true)));
						Output.AppendLine("))");
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");

						Indent++;

						JSON.Indent(Output, Indent);
						Output.AppendLine("using (Writer.PushSequence())");
					}
					else
					{
						JSON.Indent(Output, Indent);
						Output.AppendLine("using (Writer.PushSequence(Tag))");
					}

					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					Index = 0;

					foreach (Asn1Node Node in this.Nodes)
					{
						await Node.ExportRestrictionCheck(Output, State, Indent, "this");
						await Node.ExportWriteCSharp(Output, State, Indent, "this", Index,
							Automatic ? Asn1Tags.Automatic : (Asn1Tags?)null);

						if (Node is Asn1FieldDefinition)
							Index++;
					}

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					if (ExplicitTag)
					{
						Indent--;

						JSON.Indent(Output, Indent);
						Output.AppendLine("}");
					}

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public bool Equals(object)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.AppendLine("public override bool Equals(object Object)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					JSON.Indent(Output, Indent);
					Output.Append("if (!(Object is ");
					Output.Append(ToCSharp(this.Name));
					if (!this.TypeDefinition)
						Output.Append("Seq");
					Output.AppendLine(" _Typed)) return false;");

					foreach (Asn1Node Node in this.Nodes)
					{
						if (!(Node is Asn1FieldDefinition FieldDef))
							continue;

						JSON.Indent(Output, Indent);

						if (State.Settings.IdentifiableTypes.TryGetIdentifiedContent(FieldDef,
							out IdentifiedContent Content))
						{
							Output.Append("if (!");
							Output.Append(Content.GetEqualsExpression("this", "_Typed"));
							Output.AppendLine(") return false;");
						}
						else
						{
							Output.Append("if (!AreEqual(this.");
							Output.Append(ToCSharp(FieldDef.Name));
							Output.Append(", _Typed.");
							Output.Append(ToCSharp(FieldDef.Name));
							Output.AppendLine(")) return false;");
						}
					}

					JSON.Indent(Output, Indent);
					Output.AppendLine("return true;");

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public int GetHashCode()

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.AppendLine("public override int GetHashCode()");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					JSON.Indent(Output, Indent);
					Output.AppendLine("int _Result = 0;");

					foreach (Asn1Node Node in this.Nodes)
					{
						// Values identified by Object Identifiers are equal if their decoded
						// values or encodings are equal. They are not included in hash codes.

						if (!(Node is Asn1FieldDefinition FieldDef) ||
							State.Settings.IdentifiableTypes.TryGetIdentifiedContent(FieldDef, out _))
						{
							continue;
						}

						JSON.Indent(Output, Indent);
						Output.Append("_Result ^= _Result << 5 ^ CalcHashCode(this.");
						Output.Append(ToCSharp(FieldDef.Name));
						Output.AppendLine(");");
					}

					JSON.Indent(Output, Indent);
					Output.AppendLine("return _Result;");

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// Types identified by Object Identifiers (IIdentifiableType)

					State.Settings.IdentifiableTypes.ExportMembers(Output, State, Indent, this);

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");
					Output.AppendLine();
				}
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
		public override Task ExportReadCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			string TypeName = this.ToCSharpTypeName(State, "Seq");

			ExportConstructReadCSharp(Output, State, TypeName, Index, Tags);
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
			string TypeName = this.ToCSharpTypeName(State, "Seq");

			ExportConstructTryReadCSharp(Output, State, TypeName, DefaultName, ItemName, Index, Tags);
			return Task.CompletedTask;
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
			return base.ExportRestrictionCheck(Output, State, Indent, VariableName);  // WITH COMPONENTS constraints.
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
			ExportConstructWriteCSharp(Output, State, MemberOf, Index, Tags);
			return Task.CompletedTask;
		}

	}
}
