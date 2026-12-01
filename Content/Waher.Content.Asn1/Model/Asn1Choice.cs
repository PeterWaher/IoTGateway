using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Macro;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Represents a ASN.1 CHOICE construct.
	/// </summary>
	public class Asn1Choice : Asn1List, INamedNode
	{
		/// <summary>
		/// Represents a ASN.1 CHOICE construct.
		/// </summary>
		/// <param name="Name">Optional field or type name.</param>
		/// <param name="TypeDef">If construct is part of a type definition.</param>
		/// <param name="Nodes">Nodes</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Choice(string Name, bool TypeDef, Asn1Node[] Nodes, Asn1Document Document)
			: base(Name, TypeDef, Nodes, Document)
		{
			foreach (Asn1Node Node in Nodes)
				Node.SetOptional(true);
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
		/// If the node represents an untagged CHOICE type or an untagged open type. Tags
		/// applied to such types are always explicit.
		/// </summary>
		public override bool UntaggedChoiceOrOpenType => true;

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
					return ToCSharp(this.Name) + "Choice";
			}
		}

		/// <summary>
		/// Parses the portion of the document at the current position, according to the type.
		/// </summary>
		/// <param name="Document">ASN.1 document being parsed.</param>
		/// <param name="Macro">Macro performing parsing.</param>
		/// <returns>Parsed ASN.1 node.</returns>
		public override Asn1Node Parse(Asn1Document Document, Asn1Macro Macro)
		{
			int Bak = Document.pos;

			foreach (Asn1Node Choice in this.Nodes)
			{
				if (Choice is Asn1Type Type)
				{
					try
					{
						Document.pos = Bak;
						return Type.Parse(Document, Macro);
					}
					catch (Exception)
					{
						// Ignore
					}
				}
			}

			throw Document.SyntaxError("Unable to parse choices.");
		}

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags
		{
			get
			{
				SortedDictionary<int, Asn1Tag> Tags = new SortedDictionary<int, Asn1Tag>();
				bool Automatic = this.AutomaticTags;
				int Index = 0;

				foreach (Asn1Node Node in this.Nodes)
				{
					if (Node is Asn1FieldDefinition FieldDef)
					{
						foreach (Asn1Tag Tag in FieldDef.GetAcceptedTags(Automatic ? Index : (int?)null))
							Tags[Construct.ToInt32(Tag)] = Tag;

						Index++;
					}
					else
					{
						foreach (Asn1Tag Tag in Node.AcceptedTags)
							Tags[Construct.ToInt32(Tag)] = Tag;
					}
				}

				Asn1Tag[] Result = new Asn1Tag[Tags.Count];
				Tags.Values.CopyTo(Result, 0);
				return Result;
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
				Output.Append(ToCSharp(State, this, this.Name));
				Output.Append("Choice");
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
						Output.Append("Choice");
					Output.AppendLine(" : Asn1.Construct");

					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					// Properties

					Indent++;

					foreach (Asn1Node Node in this.Nodes)
						await Node.ExportCSharp(Output, State, Indent, CSharpExportPass.Implicit);

					JSON.Indent(Output, Indent);
					Output.AppendLine("public enum _Options");
					JSON.Indent(Output, Indent);
					Output.Append("{");

					Indent++;

					bool First = true;

					foreach (Asn1Node Node in this.Nodes)
					{
						if (Node is Asn1FieldDefinition Field)
						{
							if (First)
								First = false;
							else
								Output.Append(',');

							Output.AppendLine();
							JSON.Indent(Output, Indent);
							Output.Append(ToCSharp(Field.Name));
						}
					}

					Indent--;

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.AppendLine("}");
					Output.AppendLine();

					JSON.Indent(Output, Indent);
					Output.AppendLine("public _Options _choice;");

					foreach (Asn1Node Node in this.Nodes)
						await Node.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);

					// public static T Create(Reader)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.Append("public static ");
					Output.Append(ToCSharp(State, this, this.Name));
					if (!this.TypeDefinition)
						Output.Append("Choice");
					Output.AppendLine(" Create(Asn1F.AsnReader Reader)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					JSON.Indent(Output, Indent);
					Output.Append(ToCSharp(State, this, this.Name));
					if (!this.TypeDefinition)
						Output.Append("Choice");
					Output.Append(" _Result = new ");
					Output.Append(ToCSharp(State, this, this.Name));
					if (!this.TypeDefinition)
						Output.Append("Choice");
					Output.AppendLine("();");

					JSON.Indent(Output, Indent);
					Output.AppendLine("_Result.Read(Reader);");

					JSON.Indent(Output, Indent);
					Output.AppendLine("return _Result;");

					Indent--;
					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public void Read(Reader)

					bool Tagged = this.TryGetTypeDefinitionTag(out Asn1Tag ChoiceTag, out _);

					Output.AppendLine();
					JSON.Indent(Output, Indent);

					if (Tagged)
					{
						Output.AppendLine("public override void Read(Asn1F.AsnReader Reader0)");
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");
						JSON.Indent(Output, Indent + 1);
						Output.AppendLine("this.Read(Reader0, null);");
						JSON.Indent(Output, Indent);
						Output.AppendLine("}");

						// public void Read(Reader, Tag)

						Output.AppendLine();
						JSON.Indent(Output, Indent);
						Output.AppendLine("public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? ExplicitTag)");
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");

						Indent++;

						JSON.Indent(Output, Indent);
						Output.Append("Asn1F.AsnReader Reader = Reader0.ReadSequence(ExplicitTag ?? ");
						Output.Append(TagToCSharp(new Asn1Tag(ChoiceTag.TagClass, ChoiceTag.TagValue, true)));
						Output.AppendLine(");");
					}
					else
					{
						Output.AppendLine("public override void Read(Asn1F.AsnReader Reader)");
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");

						Indent++;
					}

					JSON.Indent(Output, Indent);
					Output.AppendLine("Asn1F.Asn1Tag Tag = Reader.PeekTag();");
					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.AppendLine("switch (ToInt32(Tag))");

					JSON.Indent(Output, Indent);
					Output.AppendLine("{");
					Indent++;

					Asn1Tag[] AcceptedTags;
					bool Automatic = this.AutomaticTags;
					bool Default = false;
					int Index = 0;

					foreach (Asn1Node Node in this.Nodes)
					{
						if (Node is Asn1Extension)
							continue;

						if (!(Node is Asn1FieldDefinition FieldDef))
							throw new AsnContentException("Expected ASN.1 field definitions inside CHOICE.");

						AcceptedTags = FieldDef.GetAcceptedTags(Automatic ? Index : (int?)null);

						if (AcceptedTags.Length == 0)
						{
							if (Default)    // Alternative cannot be selected.
							{
								Index++;
								continue;
							}

							Default = true;

							JSON.Indent(Output, Indent);
							Output.AppendLine("default:");
						}

						foreach (Asn1Tag Tag in AcceptedTags)
						{
							JSON.Indent(Output, Indent);
							Output.Append("case ");
							Output.Append(Construct.ToInt32(Tag));
							Output.Append(": // ");

							switch (Tag.TagClass)
							{
								case TagClass.Universal:
									Output.Append(((UniversalTagNumber)Tag.TagValue).ToString());
									break;

								case TagClass.Application:
									Output.Append("APPLICATION [");
									Output.Append(Tag.TagValue);
									Output.Append(']');
									break;

								case TagClass.ContextSpecific:
									Output.Append("CONTEXT SPECIFIC [");
									Output.Append(Tag.TagValue);
									Output.Append(']');
									break;

								case TagClass.Private:
									Output.Append("PRIVATE [");
									Output.Append(Tag.TagValue);
									Output.Append(']');
									break;
							}

							if (Tag.IsConstructed)
								Output.Append(", constructed");

							Output.AppendLine();
						}

						Indent++;

						await Node.ExportReadCSharp(Output, State, Indent, "this", Index++,
							Automatic ? Asn1Tags.Automatic : (Asn1Tags?)null);
						await Node.ExportRestrictionCheck(Output, State, Indent, "this");

						JSON.Indent(Output, Indent);
						Output.Append("this._choice = _Options.");
						Output.Append(ToCSharp(FieldDef.Name));
						Output.AppendLine(";");

						JSON.Indent(Output, Indent);
						Output.AppendLine("break;");
						Output.AppendLine();

						Indent--;
					}

					if (!Default)
					{
						JSON.Indent(Output, Indent);
						Output.AppendLine("default:");
						JSON.Indent(Output, Indent + 1);
						Output.Append("throw new Asn1F.AsnContentException(\"Unexpected tag: \" + ");
						Output.Append("Tag.TagClass.ToString() + \", \" + ");
						Output.AppendLine("Tag.TagValue.ToString() + \".\");");
					}

					Indent--;
					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					if (Tagged)
					{
						Output.AppendLine();
						JSON.Indent(Output, Indent);
						Output.AppendLine("Reader.ThrowIfNotEmpty();");
					}

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public static T TryCreate(Reader, out Result)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.Append("public static bool TryCreate(Asn1F.AsnReader Reader, out ");
					Output.Append(ToCSharp(State, this, this.Name));
					if (!this.TypeDefinition)
						Output.Append("Choice");
					Output.AppendLine(" _Result)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					// The value is read, if the tag of the next value is accepted by the
					// CHOICE type. Errors in the value are then reported, and not
					// interpreted as an absent value.

					JSON.Indent(Output, Indent);
					Output.AppendLine("if (!Reader.HasData)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");
					JSON.Indent(Output, Indent + 1);
					Output.AppendLine("_Result = null;");
					JSON.Indent(Output, Indent + 1);
					Output.AppendLine("return false;");
					JSON.Indent(Output, Indent);
					Output.AppendLine("}");
					Output.AppendLine();

					if (Tagged)
					{
						JSON.Indent(Output, Indent);
						Output.Append("if (!Reader.PeekTag().HasSameClassAndValue(");
						Output.Append(TagToCSharp(ChoiceTag));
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
					}
					else if (!Default)
					{
						JSON.Indent(Output, Indent);
						Output.AppendLine("switch (ToInt32(Reader.PeekTag()))");
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");

						Indent++;

						foreach (Asn1Tag Tag in this.AcceptedTags)
						{
							JSON.Indent(Output, Indent);
							Output.Append("case ");
							Output.Append(Construct.ToInt32(Tag));
							Output.AppendLine(":");
						}

						JSON.Indent(Output, Indent + 1);
						Output.AppendLine("break;");
						Output.AppendLine();

						JSON.Indent(Output, Indent);
						Output.AppendLine("default:");
						JSON.Indent(Output, Indent + 1);
						Output.AppendLine("_Result = null;");
						JSON.Indent(Output, Indent + 1);
						Output.AppendLine("return false;");

						Indent--;

						JSON.Indent(Output, Indent);
						Output.AppendLine("}");
						Output.AppendLine();
					}

					JSON.Indent(Output, Indent);
					Output.Append("_Result = new ");
					Output.Append(ToCSharp(State, this, this.Name));
					if (!this.TypeDefinition)
						Output.Append("Choice");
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

					if (Tagged)
					{
						JSON.Indent(Output, Indent + 1);
						Output.AppendLine("this.Write(Writer, null);");
						JSON.Indent(Output, Indent);
						Output.AppendLine("}");

						// public void Write(Writer, Tag)

						Output.AppendLine();
						JSON.Indent(Output, Indent);
						Output.AppendLine("public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? ExplicitTag)");
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");

						Indent++;

						JSON.Indent(Output, Indent);
						Output.Append("using (Writer.PushSequence(ExplicitTag ?? ");
						Output.Append(TagToCSharp(new Asn1Tag(ChoiceTag.TagClass, ChoiceTag.TagValue, true)));
						Output.AppendLine("))");
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");
					}

					Indent++;

					JSON.Indent(Output, Indent);
					Output.AppendLine("switch (this._choice)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;
					Index = 0;

					foreach (Asn1Node Node in this.Nodes)
					{
						if (Node is Asn1Extension)
							continue;

						if (!(Node is Asn1FieldDefinition FieldDef))
							throw new AsnContentException("Expected ASN.1 field definitions inside CHOICE.");

						JSON.Indent(Output, Indent);
						Output.Append("case _Options.");
						Output.Append(ToCSharp(FieldDef.Name));
						Output.AppendLine(":");

						Indent++;

						await Node.ExportRestrictionCheck(Output, State, Indent, "this");
						await Node.ExportWriteCSharp(Output, State, Indent, "this", Index++,
							Automatic ? Asn1Tags.Automatic : (Asn1Tags?)null);

						JSON.Indent(Output, Indent);
						Output.AppendLine("break;");
						Output.AppendLine();

						Indent--;
					}

					JSON.Indent(Output, Indent);
					Output.AppendLine("default:");
					JSON.Indent(Output, Indent + 1);
					Output.AppendLine("throw new Asn1F.AsnContentException(\"No option selected.\");");

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					if (Tagged)
					{
						Indent--;

						JSON.Indent(Output, Indent);
						Output.AppendLine("}");
					}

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
						Output.Append("Choice");
					Output.AppendLine(" _Typed)) return false;");

					foreach (Asn1Node Node in this.Nodes)
					{
						if (!(Node is Asn1FieldDefinition FieldDef))
							continue;

						JSON.Indent(Output, Indent);
						Output.Append("if (!AreEqual(this.");
						Output.Append(ToCSharp(FieldDef.Name));
						Output.Append(", _Typed.");
						Output.Append(ToCSharp(FieldDef.Name));
						Output.AppendLine(")) return false;");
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
						if (!(Node is Asn1FieldDefinition FieldDef))
							continue;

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
			string TypeName = ToCSharp(State, this, this.Name);
			if (!this.TypeDefinition)
				TypeName += "Choice";

			ExportConstructReadCSharp(Output, TypeName, Index, this.GetTags(Tags));
			return Task.CompletedTask;
		}

		/// <summary>
		/// Untagged CHOICE types are always explicitly tagged. If the type definition
		/// defining the CHOICE type is tagged, an implicit tag replaces the explicit tag
		/// of the type definition.
		/// </summary>
		/// <param name="Tags">How tags are requested to be encoded.</param>
		/// <returns>How tags are encoded.</returns>
		private Asn1Tags? GetTags(Asn1Tags? Tags)
		{
			if (Tags == Asn1Tags.Implicit && !this.TryGetTypeDefinitionTag(out _, out _))
				return Asn1Tags.Explicit;
			else
				return Tags;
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
			string TypeName = ToCSharp(State, this, this.Name);
			if (!this.TypeDefinition)
				TypeName += "Choice";

			ExportConstructTryReadCSharp(Output, TypeName, DefaultName, ItemName, Index,
				this.GetTags(Tags));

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
		public override Task ExportWriteCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, int Index,
			Asn1Tags? Tags)
		{
			ExportConstructWriteCSharp(Output, MemberOf, Index, this.GetTags(Tags));
			return Task.CompletedTask;
		}

	}
}
