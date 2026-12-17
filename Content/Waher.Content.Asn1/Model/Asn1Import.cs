using System.IO;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Represents one import instruction.
	/// </summary>
	public class Asn1Import : Asn1Node
	{
		private readonly Asn1IdentifierReference[] identifiers;
		private readonly string module;
		private Asn1Value oid;
		private Asn1Document importedDocument;
		private bool withSuccessors = false;

		/// <summary>
		/// Represents one import instruction.
		/// </summary>
		/// <param name="Identifiers">Identifiers to import.</param>
		/// <param name="Module">Module reference.</param>
		/// <param name="Document">ASN.1 Document</param>
		public Asn1Import(Asn1IdentifierReference[] Identifiers, string Module, Asn1Document Document)
			: base(Document)
		{
			this.identifiers = Identifiers;
			this.module = Module;
			this.importedDocument = null;
		}

		/// <summary>
		/// Identifiers to import.
		/// </summary>
		public Asn1IdentifierReference[] Identifiers => this.identifiers;

		/// <summary>
		/// Module reference.
		/// </summary>
		public string Module => this.module;

		/// <summary>
		/// Object Identifier of module.
		/// </summary>
		public Asn1Value Oid
		{
			get => this.oid;
			internal set => this.oid = value;
		}

		/// <summary>
		/// If a successor module is acceptable.
		/// </summary>
		public bool WithSuccessors
		{
			get => this.withSuccessors;
			internal set => this.withSuccessors = value;
		}

		/// <inheritdoc/>
		public override string ToString() => this.module;

		/// <summary>
		/// Imported document, if loaded.
		/// </summary>
		internal Asn1Document ImportedDocument => this.importedDocument;

		/// <summary>
		/// Loads the ASN.1 document to import.
		/// </summary>
		/// <exception cref="FileNotFoundException">If the import file is not found.</exception>
		public async Task<Asn1Document> LoadDocument()
		{
			if (!(this.importedDocument is null))
				return this.importedDocument;

			// The module may be defined by a document that is being parsed, or has already
			// been parsed, even if its file is not named after the module.

			if (this.Document.TryGetDocumentByModuleName(this.module, out Asn1Document Doc))
			{
				this.importedDocument = Doc;
				return Doc;
			}

			string Folder = Path.GetDirectoryName(this.Document.Location);
			string Extension = Path.GetExtension(this.Document.Location);
			string ReferenceNamespace = null;
			string FileName = null;

			// Modules defined in reference folders are used as references: No code is
			// generated for them. Instead, code generated for them previously is referenced.
			// Reference folders are searched first, to avoid generating duplicates of code
			// already available.

			foreach (Asn1ReferenceFolder ReferenceFolder in this.Document.ReferenceFolders)
			{
				FileName = Path.Combine(ReferenceFolder.Folder, this.module) + Extension;
				if (File.Exists(FileName))
				{
					ReferenceNamespace = ReferenceFolder.Namespace;
					break;
				}
				else
					FileName = null;
			}

			if (FileName is null)
			{
				FileName = Path.Combine(Folder, this.module) + Extension;

				if (!File.Exists(FileName))
				{
					FileName = null;

					foreach (string ImportFolder in this.Document.ImportFolders)
					{
						FileName = Path.Combine(ImportFolder, this.module) + Extension;
						if (File.Exists(FileName))
							break;
						else
							FileName = null;
					}

					if (FileName is null)
					{
						throw new FileNotFoundException("Unable to find import file for module " +
							this.module + ", imported by " + this.Document.Location + ".");
					}
				}

				// Code for modules imported by modules used as references has been generated
				// together with the code of the modules importing them, in the same
				// namespace.

				ReferenceNamespace = this.Document.ReferenceNamespace;
			}

			// Circular imports: If the document to import is being parsed, it imports the
			// current document, directly or indirectly. Its definitions are imported
			// when it has been parsed. If it has already been parsed, the parsed document
			// is used.

			if (this.Document.TryGetDocumentBeingParsed(FileName, out Doc))
				this.importedDocument = Doc;
			else
			{
				this.importedDocument = await Asn1Document.FromFile(FileName,
					this.Document.ImportFolders, this.Document.ReferenceFolders,
					ReferenceNamespace, this.Document);

				// Modules imported by multiple modules are only parsed once.

				this.Document.RegisterLoadedDocument(this.importedDocument);
			}

			return this.importedDocument;
		}

	}
}
