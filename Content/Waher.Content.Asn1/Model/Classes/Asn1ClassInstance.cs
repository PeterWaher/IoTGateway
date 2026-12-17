using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Exceptions;
using Waher.Content.Asn1.Model.Values;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model.Classes
{
	/// <summary>
	/// Instance of a class.
	/// </summary>
	public class Asn1ClassInstance : Asn1ClassInstanceElement, INamedNode
	{
		private Dictionary<string, Asn1Node> properties;
		private Func<Asn1ClassInstance> resolver;
		private Asn1ClassDefinition @class;
		private readonly string name;
		private string classReference = null;
		private bool template = false;
		private bool resolving = false;

		/// <summary>
		/// Instance of a class.
		/// </summary>
		/// <param name="Name">Class instance name.</param>
		/// <param name="Class">Class definition</param>
		/// <param name="Tags">How tags are encoded</param>
		/// <param name="Properties">Instance property values.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ClassInstance(string Name, Asn1ClassDefinition Class,
			Asn1Tags? Tags, Dictionary<string, Asn1Node> Properties, 
			Asn1Document Document)
			: base(Document)
		{
			this.name = Name;
			this.@class = Class;
			this.properties = Properties;
			this.resolver = null;
			this.Tags = Tags;
		}

		/// <summary>
		/// Instance of a class, defined by reference to another instance, that may not
		/// have been defined yet (forward references, or circular imports), or by
		/// instantiating a parameterized information object. The instance referenced
		/// is resolved when needed.
		/// </summary>
		/// <param name="Name">Class instance name.</param>
		/// <param name="Class">Class definition, if known.</param>
		/// <param name="Tags">How tags are encoded</param>
		/// <param name="Resolver">Method resolving the instance referenced, returning
		/// null, if not possible to resolve.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ClassInstance(string Name, Asn1ClassDefinition Class,
			Asn1Tags? Tags, Func<Asn1ClassInstance> Resolver,
			Asn1Document Document)
			: base(Document)
		{
			this.name = Name;
			this.@class = Class;
			this.properties = null;
			this.resolver = Resolver;
			this.Tags = Tags;
		}

		/// <summary>
		/// Class instance name
		/// </summary>
		public string Name => this.name;

		/// <summary>
		/// Class definition.
		/// </summary>
		public Asn1ClassDefinition Class
		{
			get
			{
				if (this.@class is null)
					this.Resolve();

				return this.@class;
			}
		}

		/// <summary>
		/// Class instance property values. If the instance is defined by reference to
		/// another instance that cannot be resolved, null is returned.
		/// </summary>
		public Dictionary<string, Asn1Node> Properties
		{
			get
			{
				if (this.properties is null)
					this.Resolve();

				return this.properties;
			}
		}

		/// <summary>
		/// Resolves the instance referenced, if the instance is defined by reference.
		/// </summary>
		private void Resolve()
		{
			if (this.resolver is null || this.resolving)
				return;

			Asn1ClassInstance Instance;

			this.resolving = true;
			try
			{
				Instance = this.resolver();
			}
			finally
			{
				this.resolving = false;
			}

			Dictionary<string, Asn1Node> Properties = Instance?.Properties;

			if (!(Properties is null))
			{
				this.properties = Properties;
				this.resolver = null;

				if (this.@class is null)
					this.@class = Instance.Class;
			}
		}

		/// <summary>
		/// If the information object is a parameterized information object (X.683),
		/// that is instantiated where it is referenced, using actual parameters. Such
		/// information objects are not exported.
		/// </summary>
		public bool Template
		{
			get => this.template;
			internal set => this.template = value;
		}

		/// <summary>
		/// Reference to the class used when defining the information object, if
		/// available. It may be an alias of the class (X.681, §9.1), naming a class of
		/// information objects of its own.
		/// </summary>
		public string ClassReference
		{
			get => this.classReference;
			internal set => this.classReference = value;
		}

		/// <inheritdoc/>
		public override string ToString() => this.Name + " : " + this.@class.ToString();

		/// <summary>
		/// If the named element must be qualified.
		/// </summary>
		public bool MustBeQualified => false;

		/// <summary>
		/// If the named node represents a type.
		/// </summary>
		public bool IsType => true;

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
		/// Gets a C# reference to the class generated for the information object.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <returns>C# reference.</returns>
		internal string ToCSharpReference(CSharpExportState State)
		{
			// Information objects defined inline in information object sets are not
			// named in their modules. Their classes are generated in the namespaces of
			// the modules defining them (or of references, if the modules are used as
			// references), using names that are only unique within each module. References
			// from other modules must therefore be qualified.

			if (!(State?.Document is null) &&
				!(this.Document?.Root is null) &&
				this.Document != State.Document &&
				!(this.Document.namedNodes.TryGetValue(this.name, out Asn1Node Node) && Node == this))
			{
				return State.Settings.Namespace(this.Document, this.Document.Root.Identifier) +
					"." + ToCSharp(this.name);
			}
			else
				return ToCSharp(State, this, this.name);
		}

		/// <summary>
		/// Tries to get a key identifying the information object, from the values of
		/// the fields of its class that are marked UNIQUE. Information objects defined
		/// in different places (for instance, inline in different information object
		/// sets) represent the same information object, if they have the same values
		/// for their UNIQUE fields.
		/// </summary>
		/// <param name="Key">Key, if available.</param>
		/// <returns>If a key could be computed.</returns>
		internal bool TryGetUniqueKey(out string Key)
		{
			Asn1ClassDefinition Class = this.Class;
			Dictionary<string, Asn1Node> Properties = this.Properties;
			StringBuilder sb = null;

			Key = null;

			if (Class?.Properties is null || Properties is null)
				return false;

			foreach (Asn1PropertyDefinition Property in Class.Properties)
			{
				if (!(Property.Type?.Unique ?? false))
					continue;

				if (!Properties.TryGetValue(Property.Name, out Asn1Node Node) ||
					!(Node is Asn1PropertyValue PropertyValue) ||
					!TryGetConstantKey(PropertyValue.Value, 0, out string s))
				{
					return false;
				}

				if (sb is null)
					sb = new StringBuilder();

				sb.Append(Property.Name);
				sb.Append('=');
				sb.Append(s);
				sb.Append(';');
			}

			if (sb is null)
				return false;

			Key = sb.ToString();
			return true;
		}

		private static bool TryGetConstantKey(Asn1Value Value, int Depth, out string Key)
		{
			Key = null;

			if (Depth > 16)
				return false;

			if (Value is Asn1IntegerValue Integer)
			{
				Key = "INTEGER:" + Integer.Value.ToString();
				return true;
			}
			else if (Value is Asn1Oid Oid)
			{
				ChunkedList<BigInteger> Arcs = new ChunkedList<BigInteger>();

				if (!Oid.TryGetArcs(Arcs, 0))
					return false;

				StringBuilder sb = new StringBuilder("OID:");
				bool First = true;

				foreach (BigInteger Arc in Arcs)
				{
					if (First)
						First = false;
					else
						sb.Append('.');

					sb.Append(Arc.ToString());
				}

				Key = sb.ToString();
				return true;
			}
			else if (Value is Asn1ValueReference Ref &&
				!(Ref is Asn1NamedValue) &&
				!(Ref is Asn1RestrictedValueReference) &&
				Ref.Document.TryGetNamedNode(Ref.Identifier, out Asn1FieldValueDefinition Definition))
			{
				return TryGetConstantKey(Definition.Value, Depth + 1, out Key);
			}
			else
				return false;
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
				return;

			Dictionary<string, Asn1Node> Properties = this.Properties ??
				throw new Asn1Exception("Information object referenced by " + this.name + " not found.");

			if (this.@class is null)
				throw new Asn1Exception("Class of information object " + this.name + " not found.");

			if (Pass == CSharpExportPass.Preprocess || Pass == CSharpExportPass.Variables)
			{
				// TODO: All properties in class definition also, if not available in the instance list

				foreach (Asn1Node PropertyValue in Properties.Values)
					await PropertyValue.ExportCSharp(Output, State, Indent, Pass);
			}
			else
			{
				if (Pass == CSharpExportPass.Implicit)
				{
					State.ClosePending(Output);

					foreach (Asn1Node PropertyValue in Properties.Values)
						await PropertyValue.ExportCSharp(Output, State, Indent, Pass);
				}

				if (Pass == CSharpExportPass.Implicit || Pass == CSharpExportPass.Explicit)
				{
					// Class definition

					Dictionary<string, bool> MemberNamesBak = State.AddMemberNames(this.Class.MemberNames);

					JSON.Indent(Output, Indent);
					Output.Append("public partial class ");
					Output.Append(ToCSharp(this.Name));
					Output.Append(" : ");
					Output.AppendLine(ToCSharp(State, this.@class, this.@class.Name));

					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					// Types defined by the instance (type field settings)

					foreach (Asn1Node PropertyValue in Properties.Values)
					{
						if (PropertyValue is Asn1PropertyTypeReference TypeSetting)
						{
							await PropertyValue.ExportCSharp(Output, State, Indent, CSharpExportPass.Implicit);

							// Value class for values of the type, if identified by the
							// Object Identifier of the instance, and no class identified by
							// it is generated for the type (as for SEQUENCE, SET and CHOICE
							// types).

							await State.Settings.IdentifiableTypes.ExportValueClass(Output, State,
								Indent, TypeSetting);
						}
					}

					// Constructor

					JSON.Indent(Output, Indent);
					Output.Append("public ");
					Output.Append(ToCSharp(this.Name));
					Output.AppendLine("()");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					foreach (Asn1Node PropertyValue in Properties.Values)
						await PropertyValue.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public static T Create(Reader)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.Append("public new static ");
					Output.Append(ToCSharp(State, this, this.Name));
					Output.AppendLine(" Create(Asn1F.AsnReader Reader)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					JSON.Indent(Output, Indent);
					Output.Append(ToCSharp(State, this, this.Name));
					Output.Append(" _Result = new ");
					Output.Append(ToCSharp(State, this, this.Name));
					Output.AppendLine("();");

					JSON.Indent(Output, Indent);
					Output.AppendLine("_Result.Read(Reader);");

					JSON.Indent(Output, Indent);
					Output.AppendLine("return _Result;");

					Indent--;
					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					// public static T TryCreate(Reader, out Result)

					Output.AppendLine();
					JSON.Indent(Output, Indent);
					Output.Append("public static bool TryCreate(Asn1F.AsnReader Reader, out ");
					Output.Append(ToCSharp(State, this, this.Name));
					Output.AppendLine(" _Result)");
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					JSON.Indent(Output, Indent);
					Output.AppendLine("if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))");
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
					Output.Append(ToCSharp(State, this, this.Name));
					Output.AppendLine("();");

					JSON.Indent(Output, Indent);
					Output.AppendLine("_Result.Read(Reader);");

					JSON.Indent(Output, Indent);
					Output.AppendLine("return true;");

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");
					Output.AppendLine();

					State.MemberNames = MemberNamesBak;

					// Class instances defined inside object set and object field settings.

					foreach (Asn1Node PropertyValue in Properties.Values)
					{
						if (PropertyValue is Asn1PropertyValue Value)
						{
							if (Value.Value is Asn1ClassSetValue SetValue)
							{
								foreach (Asn1ClassInstance Instance in SetValue.Instances)
									await Instance.ExportCSharp(Output, State, Indent, Pass);
							}
							else if (Value.Value is Asn1ClassInstanceValue InstanceValue)
								await InstanceValue.Instance.ExportCSharp(Output, State, Indent, Pass);
						}
					}
				}
			}
		}

	}
}
