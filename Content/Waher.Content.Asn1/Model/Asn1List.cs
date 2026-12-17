using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Types;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Abstract base class for list constructs.
	/// </summary>
	public abstract class Asn1List : Asn1ComplexType
	{
		private readonly Asn1Node[] nodes;
		private Asn1Node[] nodesIncludingComponents;

		/// <summary>
		/// Abstract base class for list constructs.
		/// </summary>
		/// <param name="Name">Optional field or type name.</param>
		/// <param name="TypeDef">If construct is part of a type definition.</param>
		/// <param name="Nodes">Nodes</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1List(string Name, bool TypeDef, Asn1Node[] Nodes, Asn1Document Document)
			: base(Name, TypeDef, Document)
		{
			this.nodes = Nodes;
			this.SetAsChild(this.nodes);
		}

		/// <summary>
		/// Nodes
		/// </summary>
		public Asn1Node[] Nodes
		{
			get
			{
				if (this.nodesIncludingComponents is null)
				{
					ChunkedList<Asn1Node> Nodes = new ChunkedList<Asn1Node>();

					foreach (Asn1Node Node in this.nodes)
					{
						if (Node is Asn1ComponentsOf ComponentsOf)
							Nodes.AddRange(ComponentsOf.GetComponents());
						else
							Nodes.Add(Node);
					}

					this.nodesIncludingComponents = Nodes.ToArray();
				}

				return this.nodesIncludingComponents;
			}
		}

		/// <summary>
		/// Gets the components associated with the node, as included by COMPONENTS OF:
		/// Components of the extension root, including components included by
		/// COMPONENTS OF, excluding extension markers and extension additions
		/// (X.680, §25.5).
		/// </summary>
		/// <returns>Array of components.</returns>
		public override Asn1Node[] GetComponents()
		{
			ChunkedList<Asn1Node> Result = new ChunkedList<Asn1Node>();
			int NrExtensionMarkers = 0;

			foreach (Asn1Node Node in this.Nodes)
			{
				if (Node is Asn1Extension)
					NrExtensionMarkers++;
				else if (NrExtensionMarkers != 1)
					Result.Add(Node);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// If the type is extensible, i.e. has an extension marker, or is defined in a
		/// module with EXTENSIBILITY IMPLIED.
		/// </summary>
		public bool Extensible
		{
			get
			{
				if (this.Document.ExtensibilityImplied)
					return true;

				foreach (Asn1Node Node in this.nodes)
				{
					if (Node is Asn1Extension)
						return true;
				}

				return false;
			}
		}

		/// <summary>
		/// If automatic tagging is applied to the components. This is the case if the
		/// module uses AUTOMATIC TAGS, and none of the components are tagged.
		/// </summary>
		public bool AutomaticTags
		{
			get
			{
				if (this.Document.Root?.Tags != Asn1Tags.Automatic)
					return false;

				foreach (Asn1Node Node in this.nodes)
				{
					if (Node is Asn1FieldDefinition FieldDef && FieldDef.Tag.HasValue)
						return false;
				}

				return true;
			}
		}

		/// <summary>
		/// Tries to get the tag of the type definition defining the construct.
		/// </summary>
		/// <param name="Tag">Tag of type definition, if found.</param>
		/// <param name="Tags">How the tag is encoded.</param>
		/// <returns>If the construct is defined by a tagged type definition.</returns>
		internal bool TryGetTypeDefinitionTag(out Asn1Tag Tag, out Asn1Tags Tags)
		{
			if (this.TypeDefinition &&
				this.Parent is Asn1TypeDefinition TypeDef &&
				TypeDef.Tag.HasValue)
			{
				Tag = TypeDef.Tag.Value;
				Tags = TypeDef.TagMode;
				return true;
			}
			else
			{
				Tag = default;
				Tags = default;
				return false;
			}
		}

		/// <summary>
		/// Exports the type check of the Equals method of the class generated for a SEQUENCE,
		/// SET or CHOICE type.
		///
		/// Instances of classes derived from the class, such as classes of newer types
		/// extending the type (see <see cref="Derivation"/>), are compared by the derived
		/// classes, as they know about the components they add. Classes of newer types
		/// compare themselves with instances of the classes they derive from, using the
		/// classes they derive from, if no values are set for the components added.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="TypeName">C# name of the class.</param>
		/// <param name="Derivation">Derivation of the type from an older type, or null if
		/// not derived. (CHOICE types are not derived.)</param>
		internal async Task ExportEqualsTypeCheck(StringBuilder Output, CSharpExportState State,
			int Indent, string TypeName, Derivation Derivation)
		{
			JSON.Indent(Output, Indent);
			Output.Append("if (!(Object is ");
			Output.Append(TypeName);

			if (Derivation is null)
				Output.AppendLine(" _Typed)) return false;");
			else
			{
				Output.AppendLine(" _Typed))");
				JSON.Indent(Output, Indent);
				Output.AppendLine("{");

				foreach (Asn1Node Node in this.Nodes)
				{
					if (Node is Asn1FieldDefinition FieldDef && !Derivation.Inherits(FieldDef))
					{
						JSON.Indent(Output, Indent + 1);
						Output.Append("if (");
						await FieldDef.ExportPresentCSharp(Output, State, Indent + 1, "this");
						Output.AppendLine(") return false;");
					}
				}

				JSON.Indent(Output, Indent + 1);
				Output.AppendLine("return base.Equals(Object);");
				JSON.Indent(Output, Indent);
				Output.AppendLine("}");
				Output.AppendLine();
			}

			ExportEqualsDelegationCSharp(Output, Indent, TypeName);
		}

		/// <summary>
		/// Exports the calculation of hash codes, in the GetHashCode method of the class
		/// generated for a SEQUENCE or SET type. Hash codes of instances of classes of newer
		/// types, without values for the components added, are equal to the hash codes of
		/// the corresponding instances of the classes they derive from.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Derivation">Derivation of the type from an older type, or null if
		/// not derived.</param>
		internal async Task ExportHashCodeCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, Derivation Derivation)
		{
			JSON.Indent(Output, Indent);
			Output.AppendLine(Derivation is null ? "int _Result = 0;" : "int _Result = base.GetHashCode();");

			foreach (Asn1Node Node in this.Nodes)
			{
				// Values identified by Object Identifiers are equal if their decoded
				// values or encodings are equal. They are not included in hash codes.

				if (!(Node is Asn1FieldDefinition FieldDef) ||
					(Derivation?.Inherits(FieldDef) ?? false) ||
					State.Settings.IdentifiableTypes.TryGetIdentifiedContent(FieldDef, out _))
				{
					continue;
				}

				JSON.Indent(Output, Indent);

				if (!(Derivation is null))
				{
					Output.Append("if (");
					await FieldDef.ExportPresentCSharp(Output, State, Indent, "this");
					Output.AppendLine(")");
					JSON.Indent(Output, Indent + 1);
				}

				Output.Append("_Result ^= _Result << 5 ^ CalcHashCode(this.");
				Output.Append(ToCSharp(FieldDef.Name));
				Output.AppendLine(");");
			}
		}
	}
}
