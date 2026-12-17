using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model;
using Waher.Content.Asn1.Model.Classes;
using Waher.Content.Asn1.Model.Predefined;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// C# export settings
	/// </summary>
	public class CSharpExportSettings
	{
		private readonly Dictionary<string, KeyValuePair<Asn1Document, string>> imported =
			new Dictionary<string, KeyValuePair<Asn1Document, string>>();
		private readonly Dictionary<string, Dictionary<string, bool>> fullyQualifiedNames = new Dictionary<string, Dictionary<string, bool>>();
		private readonly Dictionary<string, bool> exporting = new Dictionary<string, bool>();
		private readonly Dictionary<string, bool> predefinedExported = new Dictionary<string, bool>();
		private readonly Dictionary<string, string> predefinedReferenced = new Dictionary<string, string>();
		private readonly Dictionary<Asn1Document, bool> documentsRegistered = new Dictionary<Asn1Document, bool>();
		private readonly CSharpIdentifiableTypes identifiableTypes = new CSharpIdentifiableTypes();
		private readonly string baseNamespace;

		/// <summary>
		/// What encoders and decoders to include in the generation of C# code.
		/// </summary>
		/// <param name="BaseNamespace">Base namespace of generated code.</param>
		public CSharpExportSettings(string BaseNamespace)
		{
			this.baseNamespace = BaseNamespace;
		}

		/// <summary>
		/// Base Namespace
		/// </summary>
		public string BaseNamespace => this.baseNamespace;

		/// <summary>
		/// Types identified by Object Identifiers, in the documents for which code is
		/// generated.
		/// </summary>
		internal CSharpIdentifiableTypes IdentifiableTypes => this.identifiableTypes;

		/// <summary>
		/// Namespace for a given identifier.
		/// </summary>
		/// <param name="Identifier">Identifier.</param>
		/// <returns>Namespace</returns>
		public string Namespace(string Identifier)
		{
			return this.baseNamespace + "." + Asn1Node.ToCSharp(Identifier);
		}

		/// <summary>
		/// Namespace of the code generated for a module. Code for modules used as
		/// references has been generated previously, in the namespaces of the references.
		/// Code for other modules is generated in the base namespace.
		/// </summary>
		/// <param name="Document">Document defining the module.</param>
		/// <param name="Identifier">Identifier of module.</param>
		/// <returns>Namespace</returns>
		public string Namespace(Asn1Document Document, string Identifier)
		{
			return (Document?.ReferenceNamespace ?? this.baseNamespace) + "." +
				Asn1Node.ToCSharp(Identifier);
		}

		/// <summary>
		/// Gets the base namespace of the code generated for a node. Code for nodes defined
		/// in documents used as references has been generated previously, in the namespaces
		/// of the references. Predefined classes (TYPE-IDENTIFIER, ABSTRACT-SYNTAX) and types
		/// (EXTERNAL, ObjectDescriptor) are generated in the base namespace, unless they are
		/// available in the namespace of a reference.
		/// </summary>
		/// <param name="Node">Node.</param>
		/// <param name="Name">Name of the outermost definition containing the node.</param>
		/// <returns>Base namespace.</returns>
		internal string GetBaseNamespace(Asn1Node Node, string Name)
		{
			if (Node is TypeIdentifier || Node is AbstractSyntax ||
				(Node?.Document?.IsPredefined ?? false))
			{
				return this.GetPredefinedNamespace(Name);
			}
			else
				return Node?.Document?.ReferenceNamespace ?? this.baseNamespace;
		}

		/// <summary>
		/// Includes a document, and the documents it imports, directly or indirectly, when
		/// generating code: Types identified by Object Identifiers in information objects
		/// defined in the documents are registered, as are the predefined classes and types
		/// available in the namespaces of documents used as references.
		/// </summary>
		/// <param name="Document">Document.</param>
		internal async Task Include(Asn1Document Document)
		{
			await this.identifiableTypes.Include(Document);

			foreach (Asn1Document Doc in this.identifiableTypes.Documents)
			{
				if (this.documentsRegistered.ContainsKey(Doc))
					continue;

				this.documentsRegistered[Doc] = true;

				if (!Doc.IsReference)
					continue;

				// Predefined classes and types used by documents used as references have
				// been generated previously, in the namespaces of the references.

				foreach (Asn1ClassDefinition Class in Doc.PredefinedClassesUsed)
				{
					if (!this.predefinedReferenced.ContainsKey(Class.Name))
						this.predefinedReferenced[Class.Name] = Doc.ReferenceNamespace;
				}

				foreach (Asn1TypeDefinition TypeDef in Doc.PredefinedTypesUsed)
				{
					if (!this.predefinedReferenced.ContainsKey(TypeDef.Name))
						this.predefinedReferenced[TypeDef.Name] = Doc.ReferenceNamespace;
				}
			}
		}

		/// <summary>
		/// Gets the namespace of a predefined class (TYPE-IDENTIFIER, ABSTRACT-SYNTAX) or
		/// type (EXTERNAL, ObjectDescriptor). Predefined classes and types are generated in
		/// the base namespace, unless they are available in the namespace of a reference.
		/// </summary>
		/// <param name="Name">Name of predefined class or type.</param>
		/// <returns>Namespace.</returns>
		internal string GetPredefinedNamespace(string Name)
		{
			if (this.predefinedReferenced.TryGetValue(Name, out string Namespace))
				return Namespace;
			else
				return this.baseNamespace;
		}

		/// <summary>
		/// Gets the namespaces of references, in which predefined classes and types used by
		/// a document are available. Code generated for the document needs to include them.
		/// </summary>
		/// <param name="Document">Document.</param>
		/// <returns>Namespaces of references.</returns>
		internal string[] GetPredefinedReferenceNamespaces(Asn1Document Document)
		{
			SortedDictionary<string, bool> Namespaces = new SortedDictionary<string, bool>();

			foreach (Asn1ClassDefinition Class in Document.PredefinedClassesUsed)
			{
				if (this.predefinedReferenced.TryGetValue(Class.Name, out string Namespace))
					Namespaces[Namespace] = true;
			}

			foreach (Asn1TypeDefinition TypeDef in Document.PredefinedTypesUsed)
			{
				if (this.predefinedReferenced.TryGetValue(TypeDef.Name, out string Namespace))
					Namespaces[Namespace] = true;
			}

			string[] Result = new string[Namespaces.Count];
			Namespaces.Keys.CopyTo(Result, 0);

			return Result;
		}

		/// <summary>
		/// If C# code is available for a given identifier.
		/// </summary>
		/// <param name="Identifier">Identifier.</param>
		/// <returns>If C# code exists.</returns>
		public bool ContainsCode(string Identifier)
		{
			return this.imported.ContainsKey(Identifier);
		}

		/// <summary>
		/// If C# code is being generated for a given identifier.
		/// </summary>
		/// <param name="Identifier">Identifier.</param>
		/// <returns>If C# code is being generated.</returns>
		public bool IsExporting(string Identifier)
		{
			return this.exporting.ContainsKey(Identifier);
		}

		/// <summary>
		/// Registers if C# code is being generated for a given identifier.
		/// </summary>
		/// <param name="Identifier">Identifier.</param>
		/// <param name="Exporting">If C# code is being generated.</param>
		internal void SetExporting(string Identifier, bool Exporting)
		{
			if (Exporting)
				this.exporting[Identifier] = true;
			else
				this.exporting.Remove(Identifier);
		}

		/// <summary>
		/// Registers that C# code is generated for a predefined class (TYPE-IDENTIFIER,
		/// ABSTRACT-SYNTAX). Code for predefined classes is only generated once, in the
		/// base namespace, and only if it is not available in the namespace of a reference.
		/// </summary>
		/// <param name="Identifier">Identifier of predefined class.</param>
		/// <returns>If code for the predefined class has not been generated before, and is
		/// not available in the namespace of a reference.</returns>
		internal bool RegisterPredefinedClass(string Identifier)
		{
			if (this.predefinedExported.ContainsKey(Identifier) ||
				this.predefinedReferenced.ContainsKey(Identifier))
			{
				return false;
			}

			this.predefinedExported[Identifier] = true;
			return true;
		}

		/// <summary>
		/// Adds C# code for a given identifier.
		/// </summary>
		/// <param name="Identifier">Identifier.</param>
		/// <param name="Code">C# Code</param>
		/// <param name="Document">Document</param>
		public void AddCode(string Identifier, string Code, Asn1Document Document)
		{
			this.imported[Identifier] = new KeyValuePair<Asn1Document, string>(Document, Code);
		}

		/// <summary>
		/// Gets C# code for a given identifier.
		/// </summary>
		/// <param name="Identifier">Identifier.</param>
		/// <returns>C# code</returns>
		public string GetCode(string Identifier)
		{
			return this.imported[Identifier].Value;
		}

		/// <summary>
		/// Gets C# code for a given identifier.
		/// </summary>
		/// <param name="Identifier">Identifier.</param>
		/// <returns>ASN.1 document.</returns>
		public Asn1Document GetDocument(string Identifier)
		{
			return this.imported[Identifier].Key;
		}

		/// <summary>
		/// Declares a type.
		/// </summary>
		/// <param name="Settings">C# export settings.</param>
		/// <param name="Node">Node defining the type and identifier.</param>
		/// <param name="Identifier">Name of type.</param>
		/// <param name="MustBeQualified">If the identifier requires qualified access.</param>
		public void DeclareType(CSharpExportSettings Settings, Asn1Node Node, 
			string Identifier, bool MustBeQualified)
		{
			if (!this.fullyQualifiedNames.TryGetValue(Identifier, 
				out Dictionary<string, bool> Namespaces))
			{
				Namespaces = new Dictionary<string, bool>();
				this.fullyQualifiedNames[Identifier] = Namespaces;
			}

			StringBuilder sb = new StringBuilder();
			string[] Fqn = Node.Document.GetFullyQualifiedName(Settings, Identifier);
			int i, c = Fqn.Length;

			for (i = 0; i < c; i++)
			{
				if (i > 0)
					sb.Append('.');

				sb.Append(Fqn[i]);
			}

			Namespaces[sb.ToString()] = MustBeQualified;
		}

		/// <summary>
		/// Checks if a type is declared multiple times.
		/// </summary>
		/// <param name="Identifier">Name of type.</param>
		/// <returns>If the type has been declared multiple times.</returns>
		public bool ContainsMultipleDefinitions(string Identifier)
		{
			if (!this.fullyQualifiedNames.TryGetValue(Identifier,
				out Dictionary<string, bool> Namespaces))
			{
				return false;
			}

			if (Namespaces.Count > 1)
				return true;

			foreach (KeyValuePair<string, bool> P in Namespaces)
				return P.Value;

			return false;
		}

		/// <summary>
		/// Modules exported.
		/// </summary>
		public string[] Modules
		{
			get
			{
				string[] Result = new string[this.imported.Count];
				this.imported.Keys.CopyTo(Result, 0);
				return Result;
			}
		}
	}
}
