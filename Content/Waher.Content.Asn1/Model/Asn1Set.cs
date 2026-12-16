using System.Collections.Generic;
using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Represents a ASN.1 SET construct.
	/// </summary>
	public class Asn1Set : Asn1List, INamedNode
	{
		/// <summary>
		/// Represents a ASN.1 SET construct.
		/// </summary>
		/// <param name="Name">Optional field or type name.</param>
		/// <param name="TypeDef">If construct is part of a type definition.</param>
		/// <param name="Nodes">Nodes</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Set(string Name, bool TypeDef, Asn1Node[] Nodes, Asn1Document Document)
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
			new Asn1Tag(UniversalTagNumber.Set, true)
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
					return ToCSharp(this.Name) + "Set";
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
				Output.Append(this.ToCSharpTypeName(State, "Set"));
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
						Output.Append("Set");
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
					Output.Append(this.ToCSharpTypeName(State, "Set"));
					Output.AppendLine(" Create(Asn1F.AsnReader Reader)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					JSON.Indent(Output, Indent);
					Output.Append(this.ToCSharpTypeName(State, "Set"));
					Output.Append(" _Result = new ");
					Output.Append(this.ToCSharpTypeName(State, "Set"));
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
						Output.AppendLine("Asn1F.AsnReader Reader = OrderSetComponents(Reader1.ReadSetOf(true), _ComponentIndex);");

						JSON.Indent(Output, Indent);
						Output.AppendLine("Reader1.ThrowIfNotEmpty();");
					}
					else
					{
						JSON.Indent(Output, Indent);
						Output.AppendLine("Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);");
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

					// private static int _ComponentIndex(Tag)

					this.ExportComponentIndexCSharp(Output, Indent, Automatic);

					// public static T TryCreate(Reader, out Result)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.Append("public static bool TryCreate(Asn1F.AsnReader Reader, out ");
					Output.Append(this.ToCSharpTypeName(State, "Set"));
					Output.AppendLine(" _Result)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					JSON.Indent(Output, Indent);
					Output.Append("if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(");

					if (Tagged)
						Output.Append(TagToCSharp(Tag));
					else
						Output.Append("Asn1F.Asn1Tag.SetOf");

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
					Output.Append(this.ToCSharpTypeName(State, "Set"));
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
					Output.AppendLine("public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					// Components are written to a separate writer, and then written in
					// canonical order by WriteSet (X.690, §9.3 and §10.3).

					JSON.Indent(Output, Indent);
					Output.AppendLine("Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);");

					Index = 0;

					foreach (Asn1Node Node in this.Nodes)
					{
						await Node.ExportRestrictionCheck(Output, State, Indent, "this");
						await Node.ExportWriteCSharp(Output, State, Indent, "this", Index,
							Automatic ? Asn1Tags.Automatic : (Asn1Tags?)null);

						if (Node is Asn1FieldDefinition)
							Index++;
					}

					Output.AppendLine();

					if (ExplicitTag)
					{
						JSON.Indent(Output, Indent);
						Output.Append("using (Writer0.PushSequence(Tag ?? ");
						Output.Append(TagToCSharp(new Asn1Tag(Tag.TagClass, Tag.TagValue, true)));
						Output.AppendLine("))");
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");

						JSON.Indent(Output, Indent + 1);
						Output.AppendLine("WriteSet(Writer0, null, Writer);");

						JSON.Indent(Output, Indent);
						Output.AppendLine("}");
					}
					else
					{
						JSON.Indent(Output, Indent);
						Output.AppendLine("WriteSet(Writer0, Tag, Writer);");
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
						Output.Append("Set");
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
		/// Exports a method returning the index of the component accepting a given tag.
		/// The method is used to order the components of SET values before they are
		/// read, as components can be encoded in any order (X.690, §8.11.3).
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Automatic">If automatic tagging is applied.</param>
		private void ExportComponentIndexCSharp(StringBuilder Output, int Indent, bool Automatic)
		{
			Dictionary<int, int> IndexByTag = new Dictionary<int, int>();
			int? DefaultIndex = null;
			int NrUntagged = 0;
			int Index = 0;

			foreach (Asn1Node Node in this.Nodes)
			{
				if (!(Node is Asn1FieldDefinition FieldDef))
					continue;

				Asn1Tag[] AcceptedTags = FieldDef.GetAcceptedTags(Automatic ? Index : (int?)null);

				if (AcceptedTags.Length == 0)
				{
					NrUntagged++;
					DefaultIndex = Index;
				}
				else
				{
					foreach (Asn1Tag Tag in AcceptedTags)
					{
						int Code = Construct.ToInt32(Tag);

						if (!IndexByTag.ContainsKey(Code))
							IndexByTag[Code] = Index;
					}
				}

				Index++;
			}

			if (NrUntagged != 1)
				DefaultIndex = null;   // Components without known tags cannot be identified.

			Output.AppendLine();
			JSON.Indent(Output, Indent);
			Output.AppendLine("private static int _ComponentIndex(Asn1F.Asn1Tag Tag)");
			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			Indent++;

			JSON.Indent(Output, Indent);
			Output.AppendLine("switch (ToInt32(Tag))");
			JSON.Indent(Output, Indent);
			Output.AppendLine("{");

			Indent++;

			SortedDictionary<int, ChunkedList<int>> CodesByIndex = new SortedDictionary<int, ChunkedList<int>>();

			foreach (KeyValuePair<int, int> P in IndexByTag)
			{
				if (!CodesByIndex.TryGetValue(P.Value, out ChunkedList<int> Codes))
				{
					Codes = new ChunkedList<int>();
					CodesByIndex[P.Value] = Codes;
				}

				Codes.Add(P.Key);
			}

			foreach (KeyValuePair<int, ChunkedList<int>> P in CodesByIndex)
			{
				foreach (int Code in P.Value)
				{
					JSON.Indent(Output, Indent);
					Output.Append("case ");
					Output.Append(Code.ToString());
					Output.AppendLine(":");
				}

				JSON.Indent(Output, Indent + 1);
				Output.Append("return ");
				Output.Append(P.Key.ToString());
				Output.AppendLine(";");
				Output.AppendLine();
			}

			JSON.Indent(Output, Indent);
			Output.AppendLine("default:");
			JSON.Indent(Output, Indent + 1);
			Output.Append("return ");
			Output.Append(DefaultIndex.HasValue ? DefaultIndex.Value.ToString() : "-1");
			Output.AppendLine(";");

			Indent--;

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");

			Indent--;

			JSON.Indent(Output, Indent);
			Output.AppendLine("}");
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
			string TypeName = this.ToCSharpTypeName(State, "Set");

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
			string TypeName = this.ToCSharpTypeName(State, "Set");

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
