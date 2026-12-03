using System.Collections.Generic;
using System.Text;
using Waher.Content.Asn1.Model;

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
		/// base namespace.
		/// </summary>
		/// <param name="Identifier">Identifier of predefined class.</param>
		/// <returns>If code for the predefined class has not been generated before.</returns>
		internal bool RegisterPredefinedClass(string Identifier)
		{
			if (this.predefinedExported.ContainsKey(Identifier))
				return false;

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
