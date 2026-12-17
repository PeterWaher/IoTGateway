using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Classes;
using Waher.Content.Asn1.Model.Values;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// How ASN.1 tags are managed.
	/// </summary>
	public enum Asn1Tags
	{
		/// <summary>
		/// Automatically
		/// </summary>
		Automatic,

		/// <summary>
		/// Implicitly
		/// </summary>
		Implicit,

		/// <summary>
		/// Explicitly
		/// </summary>
		Explicit
	}

	/// <summary>
	/// Represents a collection of ASN.1 definitions.
	/// </summary>
	public class Asn1Definitions : Asn1Node, INamedNode
	{
		private readonly string identifier;
		private readonly Asn1Oid oid;
		private readonly Asn1Tags? tags;
		private readonly bool _abstract;
		private readonly Asn1Module body;
		private Dictionary<string, Asn1Document> imported;

		/// <summary>
		/// Represents a collection of ASN.1 definitions.
		/// </summary>
		/// <param name="Identifier">Identifier</param>
		/// <param name="Oid">Optional Object ID</param>
		/// <param name="Tags">How tags are handled.</param>
		/// <param name="Abstract">If abstract syntax is used.</param>
		/// <param name="Body">Definition body.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Definitions(string Identifier, Asn1Oid Oid, 
			Asn1Tags? Tags, bool Abstract, Asn1Module Body, Asn1Document Document)
			: base(Document)
		{
			this.identifier = Identifier;
			this.oid = Oid;
			this.tags = Tags;
			this._abstract = Abstract;
			this.body = Body;

			this.SetAsChild(this.oid);
			this.SetAsChild(this.body);
		}

		/// <summary>
		/// Identifier
		/// </summary>
		public string Identifier => this.identifier;

		/// <summary>
		/// Optional Object ID
		/// </summary>
		public Asn1Oid Oid => this.oid;

		/// <summary>
		/// How tags are handled.
		/// </summary>
		public Asn1Tags? Tags => this.tags;

		/// <summary>
		/// If abstract syntax is used.
		/// </summary>
		public bool Abstract => this._abstract;

		/// <summary>
		/// Definition body.
		/// </summary>
		public Asn1Module Body => this.body;

		/// <summary>
		/// Name of node.
		/// </summary>
		public string Name => this.identifier;

		/// <summary>
		/// Gets the fully qualified name, in reverse order.
		/// </summary>
		public void GetFullyQualifiedName(ChunkedList<string> Fqn)
		{
			Fqn.Add(this.identifier);
		}

		/// <summary>
		/// If the named element must be qualified.
		/// </summary>
		public bool MustBeQualified => false;

		/// <summary>
		/// If the named node represents a type.
		/// </summary>
		public bool IsType => false;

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
			if (Pass == CSharpExportPass.Explicit && !(this.body is null))
			{
				// Modules being exported are registered, to avoid exporting modules
				// importing each other (circular imports) repeatedly.

				State.Settings.SetExporting(this.identifier, true);

				Dictionary<string, bool> Namespaces = new Dictionary<string, bool>();

				if (!(this.body.Imports is null))
				{
					if (this.imported is null)
					{
						this.imported = new Dictionary<string, Asn1Document>();

						foreach (Asn1Import Import in this.body.Imports)
						{
							if (string.IsNullOrEmpty(Import.Module))
								continue;

							Asn1Document ImportedDocument;

							if (State.Settings.ContainsCode(Import.Module))
								ImportedDocument = State.Settings.GetDocument(Import.Module);
							else
								ImportedDocument = await Import.LoadDocument();

							this.imported[Import.Module] = ImportedDocument;

							ImportedDocument.DeclareTypes(State.Settings);
						}
					}

					foreach (KeyValuePair<string, Asn1Document> P in this.imported)
					{
						// Code is not generated for modules used as references. Code
						// generated for them previously, is referenced instead.

						if (!P.Value.IsReference &&
							!State.Settings.ContainsCode(P.Key) &&
							!State.Settings.IsExporting(P.Key))
						{
							string CSharp = await P.Value.ExportCSharp(State.Settings);
							State.Settings.AddCode(P.Key, CSharp, P.Value);
						}

						// The namespace of a module is defined by the identifier of the
						// module, which may differ from the name used when importing it.
						// Code for modules used as references has been generated in the
						// namespaces of the references.

						string Namespace = State.Settings.Namespace(P.Value,
							P.Value.Root?.Identifier ?? P.Key);

						if (!Namespaces.ContainsKey(Namespace))
						{
							Namespaces[Namespace] = true;

							Output.Append("using ");
							Output.Append(Namespace);
							Output.AppendLine(";");
						}
					}

					// Identifiers may be imported from modules that in turn have imported
					// them from other modules. The namespaces of the modules defining
					// them are also included.

					foreach (Asn1Import Import in this.body.Imports)
					{
						if (string.IsNullOrEmpty(Import.Module) ||
							!this.imported.TryGetValue(Import.Module, out Asn1Document ImportedDocument))
						{
							continue;
						}

						foreach (Asn1IdentifierReference Reference in Import.Identifiers)
						{
							Asn1Document Defining = ImportedDocument.GetDefiningDocument(Reference.Identifier);
							if (Defining == ImportedDocument || Defining.Root is null)
								continue;

							string Namespace = State.Settings.Namespace(Defining,
								Defining.Root.Identifier);

							if (!Namespaces.ContainsKey(Namespace))
							{
								Namespaces[Namespace] = true;

								Output.Append("using ");
								Output.Append(Namespace);
								Output.AppendLine(";");
							}
						}
					}
				}

				// Predefined classes (TYPE-IDENTIFIER, ABSTRACT-SYNTAX) and types (EXTERNAL,
				// ObjectDescriptor) used by modules used as references, have been generated
				// in the namespaces of the references, and are not generated again.

				foreach (string Namespace in State.Settings.GetPredefinedReferenceNamespaces(this.Document))
				{
					if (!Namespaces.ContainsKey(Namespace))
					{
						Namespaces[Namespace] = true;

						Output.Append("using ");
						Output.Append(Namespace);
						Output.AppendLine(";");
					}
				}

				Output.AppendLine();

				JSON.Indent(Output, Indent);
				Output.Append('/');
				Output.AppendLine(new string('*', 80));
				JSON.Indent(Output, Indent);
				Output.AppendLine(" *");
				JSON.Indent(Output, Indent);
				Output.AppendLine(" * NOTE: This code has been automatically generated from ASN.1 file:");
				JSON.Indent(Output, Indent);
				Output.Append(" * ");
				Output.AppendLine(this.Document.Location);
				JSON.Indent(Output, Indent);
				Output.AppendLine(" *");
				JSON.Indent(Output, Indent);
				Output.Append(' ');
				Output.Append(new string('*', 80));
				Output.AppendLine("/");
				Output.AppendLine();

				Output.AppendLine("#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member");
				Output.AppendLine();

				JSON.Indent(Output, Indent);
				Output.Append("namespace ");
				Output.Append(ToCSharp(State.Settings.BaseNamespace));
				Output.Append('.');
				Output.AppendLine(ToCSharp(this.identifier));
				JSON.Indent(Output, Indent);
				Output.AppendLine("{");
				Indent++;

				if (!(this.body.Imports is null))
				{
					foreach (Asn1Import Import in this.body.Imports)
					{
						if (string.IsNullOrEmpty(Import.Module))
							continue;

						Asn1Document ImportedDocument = this.imported[Import.Module];
						Asn1Node[] Nodes = ImportedDocument.Root?.Body?.Items;

						if (!(Nodes is null))
						{
							foreach (Asn1Node Node in Nodes)
							{
								if (Node is Asn1TypeDefinition TypeDef &&
									!TypeDef.ConstructedType &&
									Array.IndexOf(Import.Identifiers, TypeDef.Name) >= 0)
								{
									await TypeDef.ExportCSharp(Output, State, Indent, CSharpExportPass.Preprocess);
								}
							}
						}
					}
				}

				await this.body.ExportCSharp(Output, State, Indent, CSharpExportPass.Preprocess);
				await this.body.ExportCSharp(Output, State, Indent, CSharpExportPass.Variables);
				State.ClosePending(Output);

				await this.body.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);
				State.ClosePending(Output);

				// Types defined in modules used as references, identified by Object
				// Identifiers of information objects defined in this module.

				await State.Settings.IdentifiableTypes.ExportReferencedTypes(Output, State, Indent);
				State.ClosePending(Output);

				Indent--;
				JSON.Indent(Output, Indent);
				Output.AppendLine("}");
				Output.AppendLine();

				// Predefined classes (TYPE-IDENTIFIER, ABSTRACT-SYNTAX) are not defined in
				// any module. They are generated once, in the base namespace, unless they are
				// available in the namespace of a reference.

				foreach (Asn1ClassDefinition Class in this.Document.PredefinedClassesUsed)
				{
					if (!State.Settings.RegisterPredefinedClass(Class.Name))
						continue;

					JSON.Indent(Output, Indent);
					Output.Append("namespace ");
					Output.AppendLine(ToCSharp(State.Settings.BaseNamespace));
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					await Class.ExportCSharp(Output, State, Indent + 1, CSharpExportPass.Explicit);

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");
					Output.AppendLine();
				}

				// Predefined types (EXTERNAL, ObjectDescriptor) are not defined in any
				// module. They are generated once, in the base namespace, unless they are
				// available in the namespace of a reference.

				foreach (Asn1TypeDefinition TypeDef in this.Document.PredefinedTypesUsed)
				{
					if (!State.Settings.RegisterPredefinedClass(TypeDef.Name))
						continue;

					JSON.Indent(Output, Indent);
					Output.Append("namespace ");
					Output.AppendLine(ToCSharp(State.Settings.BaseNamespace));
					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					await TypeDef.ExportCSharp(Output, State, Indent + 1, CSharpExportPass.Preprocess);
					await TypeDef.ExportCSharp(Output, State, Indent + 1, CSharpExportPass.Variables);
					State.ClosePending(Output);

					await TypeDef.ExportCSharp(Output, State, Indent + 1, CSharpExportPass.Explicit);
					State.ClosePending(Output);

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");
					Output.AppendLine();
				}

				Output.AppendLine("#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member");

				State.Settings.SetExporting(this.identifier, false);

			}
		}
	}
}
