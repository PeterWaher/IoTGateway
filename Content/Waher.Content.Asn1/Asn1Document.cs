using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Exceptions;
using Waher.Content.Asn1.Model;
using Waher.Content.Asn1.Model.Classes;
using Waher.Content.Asn1.Model.Classes.Syntax;
using Waher.Content.Asn1.Model.Macro;
using Waher.Content.Asn1.Model.Predefined;
using Waher.Content.Asn1.Model.Restrictions;
using Waher.Content.Asn1.Model.Sets;
using Waher.Content.Asn1.Model.Types;
using Waher.Content.Asn1.Model.Values;
using Waher.Runtime.Collections;
using Waher.Runtime.IO;
using Waher.Security;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// Represents an ASN.1 document.
	/// 
	/// References:
	/// https://www.itu.int/ITU-T/studygroups/com17/languages/X.680-0207.pdf
	/// https://www.itu.int/ITU-T/studygroups/com17/languages/X.681-0207.pdf
	/// </summary>
	public class Asn1Document : Asn1Node
	{
		internal readonly Dictionary<string, Asn1Node> namedNodes = new Dictionary<string, Asn1Node>();
		internal readonly Dictionary<string, Asn1TypeDefinition> aliases = new Dictionary<string, Asn1TypeDefinition>();
		internal readonly Dictionary<string, Asn1FieldValueDefinition> values = new Dictionary<string, Asn1FieldValueDefinition>();
		internal int pos = 0;
		internal int row = 0;
		internal int rowPos = 0;
		private readonly string text;
		private readonly string location;
		private readonly string[] importFolders;
		private readonly Asn1ReferenceFolder[] referenceFolders;
		private readonly string referenceNamespace;
		private bool predefined = false;
		private readonly int len;
		private readonly int lenm1;
		private Asn1Definitions root;
		private string moduleName = null;
		private Asn1Document importedBy = null;
		private Dictionary<string, Asn1Document> documentsLoaded = null;
		private ChunkedList<KeyValuePair<Asn1Document, Asn1Import>> circularImports = null;
		private Dictionary<string, Asn1Document> pendingImports = null;
		private Dictionary<string, bool> classesParsedInAdvance = null;
		private Dictionary<string, bool> classesNotParsedInAdvance = null;
		private Dictionary<string, bool> classesBeingParsed = null;
		private int bodyPos = 0;
		private int bodyRow = 0;
		private int bodyRowPos = 0;
		private Asn1Tags? bodyDefaultTags = null;
		private Asn1ClassDefinition instanceClass = null;
		private Dictionary<string, Asn1ClassDefinition> predefinedClassesUsed = null;
		private Dictionary<string, Asn1TypeDefinition> predefinedTypesUsed = null;
		private bool extensibilityImplied = false;
		private Dictionary<string, ParameterizedType> parameterizedTypes = null;
		private Dictionary<string, ParameterArgument> arguments = null;
		private Dictionary<string, bool> dummyReferences = null;
		private bool dummyReferenced = false;
		private int instantiationDepth = 0;
		private int unnamedIndex = 0;

		private Asn1Document(string Text, string Location, string[] ImportFolders,
			Asn1ReferenceFolder[] ReferenceFolders, string ReferenceNamespace)
			: base(null)
		{
			this.text = Text;
			this.location = Location;
			this.importFolders = ImportFolders ?? Array.Empty<string>();
			this.referenceFolders = ReferenceFolders ?? Array.Empty<Asn1ReferenceFolder>();
			this.referenceNamespace = ReferenceNamespace;
			this.len = this.text.Length;
			this.lenm1 = this.len - 1;
			this.Document = this;

			this.namedNodes[TypeIdentifier.Identifier] = new TypeIdentifier(this);
			this.namedNodes[AbstractSyntax.Identifier] = new AbstractSyntax(this);
		}

		/// <summary>
		/// Represents an ASN.1 document.
		/// </summary>
		/// <param name="Text">ASN.1 text to parse.</param>
		/// <param name="Location">Location of file.</param>
		/// <param name="ImportFolders">Import Folders.</param>
		public static Task<Asn1Document> CreateAsync(string Text, string Location, string[] ImportFolders)
		{
			return CreateAsync(Text, Location, ImportFolders, null, null, null);
		}

		/// <summary>
		/// Represents an ASN.1 document.
		/// </summary>
		/// <param name="Text">ASN.1 text to parse.</param>
		/// <param name="Location">Location of file.</param>
		/// <param name="ImportFolders">Import Folders.</param>
		/// <param name="ReferenceFolders">Folders with ASN.1 definition files used as
		/// references: Modules defined in them can be imported, but no code is generated for
		/// them. Instead, code generated for them previously is referenced. (See
		/// <see cref="Asn1ReferenceFolder"/>.)</param>
		public static Task<Asn1Document> CreateAsync(string Text, string Location, string[] ImportFolders,
			Asn1ReferenceFolder[] ReferenceFolders)
		{
			return CreateAsync(Text, Location, ImportFolders, ReferenceFolders, null, null);
		}

		private static async Task<Asn1Document> CreateAsync(string Text, string Location,
			string[] ImportFolders, Asn1ReferenceFolder[] ReferenceFolders,
			string ReferenceNamespace, Asn1Document ImportedBy)
		{
			Asn1Document Result = new Asn1Document(Text, Location, ImportFolders,
				ReferenceFolders, ReferenceNamespace);
			Result.importedBy = ImportedBy;
			Result.root = await Result.ParseDefinitions();
			Result.root.SetParentNode(Result);
			Result.ResolveCircularImports();
			return Result;
		}

		/// <summary>
		/// Imports definitions into documents that imported the current document while it
		/// was being parsed (circular imports).
		/// </summary>
		private void ResolveCircularImports()
		{
			if (this.circularImports is null)
				return;

			foreach (KeyValuePair<Asn1Document, Asn1Import> P in this.circularImports)
				P.Key.ImportIdentifiers(P.Value, this, P.Key.root.Body.Imports);

			this.circularImports = null;
		}

		/// <summary>
		/// ASN.1 Root node
		/// </summary>
		public Asn1Definitions Root => this.root;

		/// <summary>
		/// Predefined classes (TYPE-IDENTIFIER, ABSTRACT-SYNTAX) used by the document.
		/// </summary>
		public Asn1ClassDefinition[] PredefinedClassesUsed
		{
			get
			{
				if (this.predefinedClassesUsed is null)
					return Array.Empty<Asn1ClassDefinition>();

				Asn1ClassDefinition[] Result = new Asn1ClassDefinition[this.predefinedClassesUsed.Count];
				this.predefinedClassesUsed.Values.CopyTo(Result, 0);

				return Result;
			}
		}

		/// <summary>
		/// If the module has been defined with EXTENSIBILITY IMPLIED, meaning all
		/// SEQUENCE, SET, CHOICE and ENUMERATED types are extensible (X.680, §13.4).
		/// </summary>
		public bool ExtensibilityImplied => this.extensibilityImplied;

		/// <summary>
		/// Predefined types (EXTERNAL, ObjectDescriptor) used by the document.
		/// </summary>
		public Asn1TypeDefinition[] PredefinedTypesUsed
		{
			get
			{
				if (this.predefinedTypesUsed is null)
					return Array.Empty<Asn1TypeDefinition>();

				Asn1TypeDefinition[] Result = new Asn1TypeDefinition[this.predefinedTypesUsed.Count];
				this.predefinedTypesUsed.Values.CopyTo(Result, 0);

				return Result;
			}
		}

		/// <summary>
		/// Definitions of predefined types that are not defined in any module, using the
		/// structure by which they are encoded. EXTERNAL is encoded using its definition
		/// in ITU-T X.208 (X.690, §8.18.1), ObjectDescriptor is defined in X.680, §44.1.
		/// </summary>
		private static readonly Dictionary<string, string> predefinedTypeDefinitions = new Dictionary<string, string>()
		{
			{
				"EXTERNAL",
				"EXTERNAL ::= [UNIVERSAL 8] IMPLICIT SEQUENCE {\r\n" +
				"\tdirect-reference OBJECT IDENTIFIER OPTIONAL,\r\n" +
				"\tindirect-reference INTEGER OPTIONAL,\r\n" +
				"\tdata-value-descriptor ObjectDescriptor OPTIONAL,\r\n" +
				"\tencoding CHOICE {\r\n" +
				"\t\tsingle-ASN1-type [0] ANY,\r\n" +
				"\t\toctet-aligned [1] IMPLICIT OCTET STRING,\r\n" +
				"\t\tarbitrary [2] IMPLICIT BIT STRING } }"
			},
			{
				"ObjectDescriptor",
				"ObjectDescriptor ::= [UNIVERSAL 7] IMPLICIT GraphicString"
			}
		};

		/// <summary>
		/// Gets a reference to a predefined type (EXTERNAL, ObjectDescriptor). Predefined
		/// types are not defined in any module, and are included in the code generated
		/// for the modules using them.
		/// </summary>
		/// <param name="Name">Name of predefined type.</param>
		/// <returns>Reference to predefined type.</returns>
		private Asn1Type GetPredefinedType(string Name)
		{
			if (this.predefinedTypesUsed is null)
				this.predefinedTypesUsed = new Dictionary<string, Asn1TypeDefinition>();

			if (!this.predefinedTypesUsed.ContainsKey(Name))
			{
				Asn1Document Doc = new Asn1Document(predefinedTypeDefinitions[Name],
					Name, this.importFolders, this.referenceFolders, null)
				{
					predefined = true
				};

				if (!(Doc.ParseStatement(Asn1Tags.Explicit, false, true) is Asn1TypeDefinition TypeDef))
					throw this.SyntaxError("Unable to define predefined type: " + Name);

				this.predefinedTypesUsed[Name] = TypeDef;

				if (!this.namedNodes.ContainsKey(Name))
					this.namedNodes[Name] = TypeDef;

				foreach (KeyValuePair<string, Asn1TypeDefinition> P in Doc.predefinedTypesUsed ??
					new Dictionary<string, Asn1TypeDefinition>())
				{
					if (!this.predefinedTypesUsed.ContainsKey(P.Key))
						this.predefinedTypesUsed[P.Key] = P.Value;

					if (!this.namedNodes.ContainsKey(P.Key))
						this.namedNodes[P.Key] = P.Value;
				}
			}

			return new Asn1TypeReference(Name, this);
		}

		/// <summary>
		/// Registers the use of a class, if it is a predefined class (TYPE-IDENTIFIER or
		/// ABSTRACT-SYNTAX). Predefined classes are not defined in any module, and are
		/// included in the code generated for the modules using them.
		/// </summary>
		/// <param name="Class">Class definition.</param>
		private void CheckPredefinedClass(Asn1ClassDefinition Class)
		{
			if (Class is TypeIdentifier || Class is AbstractSyntax)
			{
				if (this.predefinedClassesUsed is null)
					this.predefinedClassesUsed = new Dictionary<string, Asn1ClassDefinition>();

				this.predefinedClassesUsed[Class.Name] = Class;
			}
		}

		/// <summary>
		/// ASN.1 text
		/// </summary>
		public string Text => this.text;

		/// <summary>
		/// Location of document.
		/// </summary>
		public string Location => this.location;

		/// <summary>
		/// Import folders.
		/// </summary>
		public string[] ImportFolders => this.importFolders;

		/// <summary>
		/// Folders with ASN.1 definition files used as references: Modules defined in them
		/// can be imported, but no code is generated for them. Instead, code generated for
		/// them previously is referenced. (See <see cref="Asn1ReferenceFolder"/>.)
		/// </summary>
		public Asn1ReferenceFolder[] ReferenceFolders => this.referenceFolders;

		/// <summary>
		/// If the document is used as a reference, this property contains the base namespace
		/// of the code generated for it previously. No code is generated for documents used
		/// as references. If the document is not used as a reference, the property is null.
		/// </summary>
		public string ReferenceNamespace => this.referenceNamespace;

		/// <summary>
		/// If the document is used as a reference: No code is generated for it. Instead, code
		/// generated for it previously, in the namespace <see cref="ReferenceNamespace"/>, is
		/// referenced.
		/// </summary>
		public bool IsReference => !(this.referenceNamespace is null);

		/// <summary>
		/// If the document defines a predefined type (EXTERNAL, ObjectDescriptor), that is
		/// not defined in any module.
		/// </summary>
		internal bool IsPredefined => this.predefined;

		/// <summary>
		/// Read from file.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="ImportFolders">Import folders.</param>
		/// <returns>ASN.1 document</returns>
		public static Task<Asn1Document> FromFile(string FileName, string[] ImportFolders)
		{
			return FromFile(FileName, ImportFolders, null, null, null);
		}

		/// <summary>
		/// Read from file.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="ImportFolders">Import folders.</param>
		/// <param name="ReferenceFolders">Folders with ASN.1 definition files used as
		/// references: Modules defined in them can be imported, but no code is generated for
		/// them. Instead, code generated for them previously is referenced. (See
		/// <see cref="Asn1ReferenceFolder"/>.)</param>
		/// <returns>ASN.1 document</returns>
		public static Task<Asn1Document> FromFile(string FileName, string[] ImportFolders,
			Asn1ReferenceFolder[] ReferenceFolders)
		{
			return FromFile(FileName, ImportFolders, ReferenceFolders, null, null);
		}

		/// <summary>
		/// Read from file.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="ImportFolders">Import folders.</param>
		/// <param name="ReferenceFolders">Reference folders.</param>
		/// <param name="ReferenceNamespace">Base namespace of code generated for the
		/// document previously, if the document is used as a reference, or null, if code is
		/// to be generated for the document.</param>
		/// <param name="ImportedBy">Document importing the document.</param>
		/// <returns>ASN.1 document</returns>
		internal static async Task<Asn1Document> FromFile(string FileName,
			string[] ImportFolders, Asn1ReferenceFolder[] ReferenceFolders,
			string ReferenceNamespace, Asn1Document ImportedBy)
		{
			string Text = await Files.ReadAllTextAsync(FileName);
			return await CreateAsync(Text, FileName, ImportFolders, ReferenceFolders,
				ReferenceNamespace, ImportedBy);
		}

		/// <summary>
		/// Tries to get a document being parsed: The current document, or any of the
		/// documents importing it, directly or indirectly.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="Document">Document being parsed, if found.</param>
		/// <returns>If the file is being parsed.</returns>
		internal bool TryGetDocumentBeingParsed(string FileName, out Asn1Document Document)
		{
			if (this.TryGetLoadedDocument(FileName, out Document))
				return true;
			string FullName = Path.GetFullPath(FileName);
			Asn1Document Loop = this;

			while (!(Loop is null))
			{
				if (!string.IsNullOrEmpty(Loop.location) &&
					string.Compare(Path.GetFullPath(Loop.location), FullName,
					StringComparison.OrdinalIgnoreCase) == 0)
				{
					Document = Loop;
					return true;
				}

				Loop = Loop.importedBy;
			}

			Document = null;
			return false;
		}

		/// <summary>
		/// Tries to get a document defining a module, among the documents being parsed
		/// (the current document, or any of the documents importing it, directly or
		/// indirectly), and the documents that have already been loaded. This makes it
		/// possible to import modules defined in files not named after the modules, such
		/// as the module that initiated the parsing, when imported by a module it imports
		/// itself (circular imports).
		/// </summary>
		/// <param name="ModuleName">Name of module.</param>
		/// <param name="Document">Document defining the module, if found.</param>
		/// <returns>If a document defining the module was found.</returns>
		internal bool TryGetDocumentByModuleName(string ModuleName, out Asn1Document Document)
		{
			Asn1Document Loop = this;

			while (!(Loop is null))
			{
				if (Loop.moduleName == ModuleName)
				{
					Document = Loop;
					return true;
				}

				Loop = Loop.importedBy;
			}

			Dictionary<string, Asn1Document> Loaded = this.GetFirstDocument().documentsLoaded;

			if (!(Loaded is null))
			{
				foreach (Asn1Document Doc in Loaded.Values)
				{
					if (Doc.moduleName == ModuleName)
					{
						Document = Doc;
						return true;
					}
				}
			}

			Document = null;
			return false;
		}

		/// <summary>
		/// Tries to get a document that has already been loaded, when parsing the
		/// document that initiated the parsing, or any of the documents it imports,
		/// directly or indirectly. Modules imported by multiple modules are only parsed
		/// once.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="Document">Document, if found.</param>
		/// <returns>If the document has been loaded.</returns>
		private bool TryGetLoadedDocument(string FileName, out Asn1Document Document)
		{
			Dictionary<string, Asn1Document> Loaded = this.GetFirstDocument().documentsLoaded;

			if (Loaded is null)
			{
				Document = null;
				return false;
			}
			else
				return Loaded.TryGetValue(Path.GetFullPath(FileName), out Document);
		}

		/// <summary>
		/// Registers a document that has been loaded, as a result of parsing the document
		/// that initiated the parsing, or any of the documents it imports, directly or
		/// indirectly.
		/// </summary>
		/// <param name="Document">Document loaded.</param>
		internal void RegisterLoadedDocument(Asn1Document Document)
		{
			if (string.IsNullOrEmpty(Document.location))
				return;

			Asn1Document First = this.GetFirstDocument();

			if (First.documentsLoaded is null)
				First.documentsLoaded = new Dictionary<string, Asn1Document>(StringComparer.OrdinalIgnoreCase);

			First.documentsLoaded[Path.GetFullPath(Document.location)] = Document;
		}

		/// <summary>
		/// Gets the document that initiated the parsing of the current document.
		/// </summary>
		/// <returns>First document.</returns>
		private Asn1Document GetFirstDocument()
		{
			Asn1Document Loop = this;

			while (!(Loop.importedBy is null))
				Loop = Loop.importedBy;

			return Loop;
		}

		internal void SkipWhiteSpace()
		{
			char ch;

			while (this.pos < this.len)
			{
				ch = this.text[this.pos];

				if (ch <= ' ' || ch == (char)160)
				{
					this.pos++;

					if (ch == '\n')
					{
						if (this.pos < this.len && this.text[this.pos] == '\r')
							this.pos++;

						this.row++;
						this.rowPos = this.pos;
					}
					else if (ch == '\r')
					{
						if (this.pos < this.len && this.text[this.pos] == '\n')
							this.pos++;

						this.row++;
						this.rowPos = this.pos;
					}
				}
				else if (ch == '-' && this.pos < this.lenm1 && this.text[this.pos + 1] == '-')
				{
					this.pos += 2;

					while (this.pos < this.len)
					{
						ch = this.text[this.pos];
						if (ch == '\r' || ch == '\n')
							break;

						if (ch == '-' && this.pos < this.lenm1 && this.text[this.pos + 1] == '-')
						{
							this.pos += 2;
							break;
						}

						this.pos++;
					}
				}
				else if (ch == '/' && this.pos < this.lenm1 && this.text[this.pos + 1] == '*')
				{
					this.pos += 2;

					while (this.pos < this.len)
					{
						ch = this.text[this.pos++];

						if (ch == '*' && this.pos < this.len && this.text[this.pos] == '/')
						{
							this.pos++;
							break;
						}
						else if (ch == '\n')
						{
							if (this.pos < this.len && this.text[this.pos] == '\r')
								this.pos++;

							this.row++;
							this.rowPos = this.pos;
						}
						else if (ch == '\r')
						{
							if (this.pos < this.len && this.text[this.pos] == '\n')
								this.pos++;

							this.row++;
							this.rowPos = this.pos;
						}
					}
				}
				else
					break;
			}
		}

		internal void SkipWhiteSpace(out string Comment)
		{
			StringBuilder sb = null;
			char ch;

			while (this.pos < this.len)
			{
				ch = this.text[this.pos];

				if (ch <= ' ' || ch == (char)160)
				{
					this.pos++;

					if (ch == '\n')
					{
						if (this.pos < this.len && this.text[this.pos] == '\r')
							this.pos++;

						this.row++;
						this.rowPos = this.pos;
					}
					else if (ch == '\r')
					{
						if (this.pos < this.len && this.text[this.pos] == '\n')
							this.pos++;

						this.row++;
						this.rowPos = this.pos;
					}
				}
				else if (ch == '-' && this.pos < this.lenm1 && this.text[this.pos + 1] == '-')
				{
					this.pos += 2;

					if (sb is null)
						sb = new StringBuilder();

					while (this.pos < this.len)
					{
						ch = this.text[this.pos];
						if (ch == '\r' || ch == '\n')
							break;

						if (ch == '-' && this.pos < this.lenm1 && this.text[this.pos + 1] == '-')
						{
							this.pos += 2;
							break;
						}

						sb.Append(ch);
						this.pos++;
					}
				}
				else if (ch == '/' && this.pos < this.lenm1 && this.text[this.pos + 1] == '*')
				{
					this.pos += 2;

					if (sb is null)
						sb = new StringBuilder();

					while (this.pos < this.len)
					{
						ch = this.text[this.pos++];

						if (ch == '*' && this.pos < this.len && this.text[this.pos] == '/')
						{
							this.pos++;
							break;
						}
						else if (ch == '\n')
						{
							if (this.pos < this.len && this.text[this.pos] == '\r')
								this.pos++;

							this.row++;
							this.rowPos = this.pos;
						}
						else if (ch == '\r')
						{
							if (this.pos < this.len && this.text[this.pos] == '\n')
								this.pos++;

							this.row++;
							this.rowPos = this.pos;
						}

						sb.Append(ch);
					}
				}
				else
					break;
			}

			Comment = sb?.ToString() ?? string.Empty;
		}

		internal char PeekNextChar()
		{
			if (this.pos < this.len)
				return this.text[this.pos];
			else
				return (char)0;
		}

		internal string NextToken()
		{
			this.SkipWhiteSpace();

			if (this.pos >= this.len)
				return string.Empty;

			char ch = this.text[this.pos++];

			if (char.IsLetter(ch) || char.IsDigit(ch) || ch == '-' || ch == '_')
			{
				int Start = this.pos - 1;

				while (this.pos < this.len && (char.IsLetter(ch = this.text[this.pos]) || char.IsDigit(ch) || ch == '-' || ch == '_'))
				{
					if (ch == '-' && this.pos < this.lenm1 && this.text[this.pos + 1] == '-')
						break;   // Start of comment. Identifiers cannot contain two consecutive hyphens.

					this.pos++;
				}

				return this.text.Substring(Start, this.pos - Start);
			}
			else
			{
				switch (ch)
				{
					case ':':
						switch (this.PeekNextChar())
						{
							case ':':
								this.pos++;
								switch (this.PeekNextChar())
								{
									case '=':
										this.pos++;
										return "::=";

									default:
										return "::";
								}

							default:
								return new string(ch, 1);
						}

					case '.':
						if (this.PeekNextChar() == '.')
						{
							this.pos++;
							if (this.PeekNextChar() == '.')
							{
								this.pos++;
								return "...";
							}
							else
								return "..";
						}
						else
							return ".";

					case '[':
						if (this.PeekNextChar() == '[')
						{
							this.pos++;
							return "[[";
						}
						else
							return "[";

					case ']':
						if (this.PeekNextChar() == ']')
						{
							this.pos++;
							return "]]";
						}
						else
							return "]";

					default:
						return new string(ch, 1);
				}
			}
		}

		/// <summary>
		/// Gets the tokens of a portion of the document. Whitespace and comments are
		/// skipped. The current position is restored afterwards.
		/// </summary>
		/// <param name="Start">Start position.</param>
		/// <param name="End">End position.</param>
		/// <returns>Tokens.</returns>
		internal string[] GetTokens(int Start, int End)
		{
			ChunkedList<string> Tokens = new ChunkedList<string>();
			int PosBak = this.pos;
			int RowBak = this.row;
			int RowPosBak = this.rowPos;
			string s;

			try
			{
				this.pos = Start;

				while (true)
				{
					this.SkipWhiteSpace();

					if (this.pos >= End)
						break;

					s = this.NextToken();
					if (string.IsNullOrEmpty(s))
						break;

					Tokens.Add(s);
				}
			}
			finally
			{
				this.pos = PosBak;
				this.row = RowBak;
				this.rowPos = RowPosBak;
			}

			return Tokens.ToArray();
		}

		internal string PeekNextToken(int PosDelta)
		{
			int Bak = this.pos;
			this.pos += PosDelta;
			string Result = this.PeekNextToken();
			this.pos = Bak;

			return Result;
		}

		internal string PeekNextToken()
		{
			this.SkipWhiteSpace();

			int Bak = this.pos;
			string s = this.NextToken();
			this.pos = Bak;
			return s;
		}

		internal void AssertNextToken(string ExpectedToken)
		{
			string s = this.NextToken();
			if (s != ExpectedToken)
				throw this.SyntaxError(ExpectedToken + " expected.");
		}

		internal Asn1SyntaxException SyntaxError(string Message)
		{
			return new Asn1SyntaxException(Message, this.text, this.pos, this.row + 1,
				this.pos - this.rowPos + 1, Path.GetFileName(this.location));
		}

		private async Task<Asn1Definitions> ParseDefinitions()
		{
			string Identifier = this.ParseTypeNameIdentifier();
			string s = this.PeekNextToken();
			Asn1Oid Oid = null;

			while (true)
			{
				if (s == "{")
				{
					Oid = this.ParseOid();
					s = this.PeekNextToken();

					if (s == "DEFINITIONS")
						break;

					if (this.namedNodes.ContainsKey(Identifier))
						throw this.SyntaxError("Identifier already defined: " + Identifier);

					this.namedNodes[Identifier] = Oid;
					Identifier = s;
					this.pos += s.Length;
					s = this.PeekNextToken();
				}
				else if (s == "DEFINITIONS")
					break;
				else
					throw this.SyntaxError("DEFINITIONS expected.");
			}

			this.pos += 11;
			this.moduleName = Identifier;   // Known before imports are loaded.

			Asn1Tags? Tags = null;
			bool Abstract = false;

			while (true)
			{
				switch (s = this.NextToken())
				{
					case "AUTOMATIC":
						if (Tags.HasValue)
							throw this.SyntaxError("TAGS already specified.");

						Tags = Asn1Tags.Automatic;
						this.AssertNextToken("TAGS");
						break;

					case "IMPLICIT":
						if (Tags.HasValue)
							throw this.SyntaxError("TAGS already specified.");

						Tags = Asn1Tags.Implicit;
						this.AssertNextToken("TAGS");
						break;

					case "EXPLICIT":
						if (Tags.HasValue)
							throw this.SyntaxError("TAGS already specified.");

						Tags = Asn1Tags.Explicit;
						this.AssertNextToken("TAGS");
						break;

					case "ABSTRACT-SYNTAX":
						Abstract = true;
						break;

					case "EXTENSIBILITY":
						this.AssertNextToken("IMPLIED");
						this.extensibilityImplied = true;
						break;

					case "::=":
						s = null;
						break;

					default:
						throw this.SyntaxError("::= expected.");
				}

				if (s is null)
					break;
			}

			Asn1Module Body = await this.ParseModule(Tags);

			return new Asn1Definitions(Identifier, Oid, Tags, Abstract, Body, this);
		}

		private async Task<Asn1Module> ParseModule(Asn1Tags? DefaultTags)
		{
			string s;

			this.AssertNextToken("BEGIN");
			this.PeekNextToken();

			this.bodyPos = this.pos;
			this.bodyRow = this.row;
			this.bodyRowPos = this.rowPos;
			this.bodyDefaultTags = DefaultTags;

			this.FindParameterizedTypes(DefaultTags);

			ChunkedList<Asn1Import> Imports = null;
			ChunkedList<string> Exports = null;

			do
			{
				s = this.PeekNextToken();

				if (s == "IMPORTS")
				{
					this.pos += 7;

					if (Imports is null)
						Imports = new ChunkedList<Asn1Import>();

					ChunkedList<Asn1IdentifierReference> Identifiers = new ChunkedList<Asn1IdentifierReference>();

					do
					{
						string Identifier = this.ParseIdentifier();
						string ModuleRef;
						Asn1ClassReference ClassReference = null;

						s = this.PeekNextToken();

						if (s == "{")
						{
							this.pos++;
							s = this.PeekNextToken();

							if (s != "}")
								ClassReference = this.ParseClassReference();

							this.AssertNextToken("}");
							s = this.PeekNextToken();
						}

						if (s == "FROM")
						{
							this.pos += 4;
							Identifiers.Add(new Asn1IdentifierReference(Identifier,
								ClassReference, this));

							ModuleRef = this.ParseTypeNameIdentifier();

							Asn1Import Import = new Asn1Import(Identifiers.ToArray(),
								ModuleRef, this);

							Imports.Add(Import);
							Identifiers.Clear();

							s = this.PeekNextToken();

							if (s == "{")
								Import.Oid = this.ParseOid();
							else if (IsIdentifier(s))
							{
								int Bak = this.pos;
								this.pos += s.Length;

								string s2 = this.PeekNextToken();

								this.pos = Bak;

								if ((IsIdentifier(s2) && s2 != "FROM") || s2 == ";")
									Import.Oid = this.ParseValue();
							}

							if (!(Import.Oid is null))
							{
								if (this.TryGetNamedNode(ModuleRef, out Asn1Node PrevModuleDef))
								{
									if (!Import.Oid.Equals(PrevModuleDef))
										throw this.SyntaxError(ModuleRef + " already defined.");
								}
								else
								{
									if (this.namedNodes.ContainsKey(ModuleRef))
										throw this.SyntaxError("Identifier already defined: " + ModuleRef);

									this.namedNodes[ModuleRef] = Import;
								}

								s = this.PeekNextToken();
							}

							if (s == "WITH")
							{
								this.pos += 4;
								this.AssertNextToken("SUCCESSORS");
								Import.WithSuccessors = true;

								s = this.PeekNextToken();
							}

							if (s != ";")
								continue;
						}
						else if (s == ".")
						{
							this.pos++;
							ModuleRef = Identifier;
							Identifier = this.ParseIdentifier();
							ClassReference = null;

							s = this.PeekNextToken();

							if (s == "{")
							{
								this.pos++;
								s = this.PeekNextToken();

								if (s != "}")
									ClassReference = this.ParseClassReference();

								this.AssertNextToken("}");
							}

							Imports.Add(new Asn1Import(new Asn1IdentifierReference[]
								{
									new Asn1IdentifierReference(Identifier, ClassReference, this)
								}, ModuleRef, this));

							s = this.PeekNextToken();
						}
						else
						{
							Identifiers.Add(new Asn1IdentifierReference(Identifier,
								ClassReference, this));
						}

						if (s == ",")
						{
							this.pos++;
							continue;
						}
						else if (s == ";")
						{
							this.pos++;
							break;
						}
						else
							throw this.SyntaxError("Unexpected token.");
					}
					while (true);

					if (Identifiers.Count > 0)
						Imports.Add(new Asn1Import(Identifiers.ToArray(), string.Empty, this));

					foreach (Asn1Import Import in Imports)
					{
						if (this.Document.namedNodes.TryGetValue(Import.Module, out Asn1Node ModuleNode) &&
							ModuleNode != Import)
						{
							continue;   // Already imported
						}

						Asn1Document Doc = await Import.LoadDocument();

						if (Doc.root is null)
						{
							// Circular import: The imported document is being parsed. Its
							// definitions are imported when it has been parsed.

							if (Doc.circularImports is null)
								Doc.circularImports = new ChunkedList<KeyValuePair<Asn1Document, Asn1Import>>();

							Doc.circularImports.Add(new KeyValuePair<Asn1Document, Asn1Import>(this, Import));

							// Classes in the imported document may be required to parse
							// information objects. They can be parsed in advance.

							if (this.pendingImports is null)
								this.pendingImports = new Dictionary<string, Asn1Document>();

							foreach (Asn1IdentifierReference Identifier in Import.Identifiers)
								this.pendingImports[Identifier.Identifier] = Doc;
						}
						else
							this.ImportIdentifiers(Import, Doc, Imports);
					}
				}
				else if (s == "EXPORTS")
				{
					this.pos += 7;

					if (Exports is null)
						Exports = new ChunkedList<string>();

					do
					{
						string Identifier = this.ParseIdentifier();
						Exports.Add(Identifier);

						s = this.PeekNextToken();

						if (s == ",")
						{
							this.pos++;
							continue;
						}
						else if (s == ";")
						{
							this.pos++;
							break;
						}
						else
							throw this.SyntaxError("; expected");
					}
					while (true);
				}
				else
					break;
			}
			while (true);

			ChunkedList<Asn1Node> Items = new ChunkedList<Asn1Node>();

			while ((s = this.PeekNextToken()) != "END")
			{
				if (string.IsNullOrEmpty(s))
					throw this.SyntaxError("END expected.");

				Asn1Node Node = this.ParseStatement(DefaultTags, false, true);
				Items.Add(Node);

				Node.ForEach(Node2 =>
				{
					// Types defined inside other types are nested in the classes generated
					// for the enclosing types, and are therefore not registered by name.

					if (Node2 is INamedNode NamedNode &&
						!(Node2 is Asn1ComplexType ComplexType && !ComplexType.TypeDefinition))
					{
						if (this.TryGetNamedNode(NamedNode.Name, out Asn1Node Prev))
						{
							if (NamedNode is Asn1TypeDefinition TypeDef)
							{
								if (this.namedNodes.ContainsKey(NamedNode.Name))
									throw this.SyntaxError("Identifier already defined: " + NamedNode.Name);

								this.namedNodes[NamedNode.Name] = TypeDef;
							}
							else if (!(Prev is Asn1TypeDefinition) && !Prev.Equals(NamedNode))
								throw this.SyntaxError("Duplicate type: " + NamedNode.Name);
						}
						else
						{
							if (this.namedNodes.ContainsKey(NamedNode.Name))
								throw this.SyntaxError("Identifier already defined: " + NamedNode.Name);

							this.namedNodes[NamedNode.Name] = Node2;
						}
					}

					return true;
				});
			}

			this.pos += 3;

			return new Asn1Module(Imports?.ToArray(), Exports?.ToArray(), Items.ToArray(), this);
		}

		private Asn1ClassReference[] ParseClassReferences()
		{
			ChunkedList<Asn1ClassReference> ClassReferences = new ChunkedList<Asn1ClassReference>();

			this.AssertNextToken("{");

			while (this.PeekNextToken() != "}")
			{
				ClassReferences.Add(this.ParseClassReference());

				if (this.PeekNextToken() == ",")
					this.pos++;
				else
					break;
			}

			this.AssertNextToken("}");

			return ClassReferences.ToArray();
		}

		private Asn1ClassReference ParseClassReference()
		{
			string s = this.ParseGovernor();
			if (this.PeekNextToken() != ":")
				return new Asn1ClassReference(s);

			this.pos++;

			string s2 = this.ParseIdentifier();

			return new Asn1ClassReference(s, s2);
		}

		/// <summary>
		/// Parses an identifier, or the name of a built-in type consisting of two words
		/// (OBJECT IDENTIFIER, OCTET STRING, BIT STRING, CHARACTER STRING), as used to
		/// govern parameters of parameterized definitions.
		/// </summary>
		/// <returns>Identifier or name of type.</returns>
		private string ParseGovernor()
		{
			string s = this.ParseIdentifier();
			string s2 = this.PeekNextToken();

			if ((s == "OBJECT" && s2 == "IDENTIFIER") ||
				((s == "OCTET" || s == "BIT" || s == "CHARACTER") && s2 == "STRING"))
			{
				this.pos += s2.Length;
				s += " " + s2;
			}

			return s;
		}

		private Asn1Node ParseStatement(Asn1Tags? DefaultTags, bool ClassInstance,
			bool ModuleStatements)
		{
			string s = this.PeekNextToken();
			if (string.IsNullOrEmpty(s))
				throw this.SyntaxError("Unexpected end of file.");

			char ch = s[0];
			string s2;

			if (char.IsLetter(ch))
			{
				int PosBak = this.pos;

				this.pos += s.Length;
				s2 = this.PeekNextToken();

				Asn1ClassReference[] ClassReferences = null;
				Asn1ClassDefinition ClassDefinition = null;

				if (ModuleStatements && s2 == "{")
				{
					ClassReferences = this.ParseClassReferences();
					s2 = this.PeekNextToken();
				}

				if (s2 == "::=")
				{
					if (!char.IsUpper(ch))   // !Type = XML notation
						throw this.SyntaxError("XML notation not supported.");

					this.pos += 3;

					s2 = this.PeekNextToken();

					if (s2 == "CLASS")
					{
						if (!(ClassReferences is null))
						{
							// Parameterized class (X.683, §8.2): Instantiated where
							// referenced, using actual parameters.

							this.RegisterParameterizedDefinition(s, ClassReferences,
								DefinitionKind.Class, null, DefaultTags);
						}

						this.pos += 5;

						// Fields may refer to the class being defined. The class is not
						// parsed in advance in such cases.

						if (this.classesBeingParsed is null)
							this.classesBeingParsed = new Dictionary<string, bool>();

						Asn1TypeDeclaration[] Types;
						Asn1PropertyDefinition[] Properties;

						this.classesBeingParsed[s] = true;
						try
						{
							this.ParsePropertyDefinitions(DefaultTags, out Types, out Properties);
						}
						finally
						{
							this.classesBeingParsed.Remove(s);
						}

						Asn1ClassDefinition ClassDef = new Asn1ClassDefinition(s,
							Types, DefaultTags, Properties, this)
						{
							Template = !(ClassReferences is null)
						};

						if (!(this.classesParsedInAdvance is null) &&
							this.classesParsedInAdvance.Remove(s) &&
							this.namedNodes.TryGetValue(s, out Asn1Node Prev) &&
							Prev is Asn1ClassDefinition PrevClassDef)
						{
							// Class already parsed, as it was required by a module
							// importing it (circular import).

							if (this.PeekNextToken() == "WITH")
							{
								this.pos += 4;
								this.AssertNextToken("SYNTAX");
								this.ParseSyntaxElements("{", "}", true, ClassDef);
							}

							return PrevClassDef;
						}

						if (this.namedNodes.ContainsKey(s))
							throw this.SyntaxError("Identifier already defined: " + s);

						this.namedNodes[s] = ClassDef;

						s2 = this.PeekNextToken();
						if (s2 == "WITH")
						{
							this.pos += 4;
							this.AssertNextToken("SYNTAX");

							ClassDef.Syntax = this.ParseSyntaxElements("{", "}", true,
								ClassDef);
						}

						return ClassDef;
					}
					else if (IsObjectClassReference(s2) &&
						this.PeekNextToken(s2.Length) == "{" &&
						this.TryGetParameterizedType(s2, out ParameterizedType ParameterizedClass) &&
						ParameterizedClass.Kind == DefinitionKind.Class)
					{
						// Instantiation of parameterized class (X.683, §9).

						this.pos += s2.Length;

						if (!(this.classesParsedInAdvance is null) &&
							this.classesParsedInAdvance.Remove(s) &&
							this.namedNodes.TryGetValue(s, out Asn1Node Prev) &&
							Prev is Asn1ClassDefinition PrevClassDef)
						{
							// Class already instantiated, as it was required by a module
							// importing it (circular import).

							this.SkipBlock();
							return PrevClassDef;
						}

						if (this.namedNodes.ContainsKey(s))
							throw this.SyntaxError("Identifier already defined: " + s);

						Asn1ClassDefinition ClassDef = this.InstantiateClass(s,
							ParameterizedClass, DefaultTags);

						this.namedNodes[s] = ClassDef;

						return ClassDef;
					}
					else if (!(ClassReferences is null) &&
						ClassReferences.Length == 1 &&
						this.TryGetNamedNode(ClassReferences[0].ClassName,
						out Asn1ClassDefinition ClassRef))
					{
						ClassDefinition = ClassRef;
					}
				}
				else if (s == "COMPONENTS" && s2 == "OF")
				{
					this.pos += 2;
					s = this.ParseIdentifier();
					return new Asn1ComponentsOf(s, this);
				}
				else if (s2 == "MACRO")
				{
					this.pos += 5;
					this.AssertNextToken("::=");
					this.AssertNextToken("BEGIN");
					this.AssertNextToken("TYPE");
					this.AssertNextToken("NOTATION");
					this.AssertNextToken("::=");

					UserDefinedItem TypeNotation = this.ParseUserDefinedOptions("VALUE", DefaultTags);

					this.AssertNextToken("VALUE");
					this.AssertNextToken("NOTATION");
					this.AssertNextToken("::=");

					UserDefinedItem ValueNotation = this.ParseUserDefinedOptions("END", DefaultTags);
					ChunkedList<SupportingSyntax> SupportingSyntax = new ChunkedList<SupportingSyntax>();

					while (this.PeekNextToken() != "END")
					{
						string Name = this.ParseIdentifier();
						this.AssertNextToken("::=");
						SupportingSyntax.Add(new SupportingSyntax(Name, this.ParseUserDefinedOptions("END", DefaultTags)));
					}

					this.AssertNextToken("END");

					return new Asn1Macro(s, TypeNotation, ValueNotation, SupportingSyntax.ToArray(), this);
				}
				else if (this.TryGetNamedNode(s2, out Asn1Macro Macro))
				{
					this.pos += s2.Length;

					Asn1Value Value = Macro.ParseValue(this);
					Asn1FieldValueDefinition ValueDef = new Asn1FieldValueDefinition(s, Macro.GetValueType(), Value, this);

					this.values[s] = ValueDef;

					return ValueDef;
				}
				else if (this.PeekNextToken(s2.Length) == "::=" &&
					this.TryGetClass(s2, out Asn1ClassDefinition ClassDef))   // Classes may be defined later (forward references).
				{
					this.pos += s2.Length;

					this.AssertNextToken("::=");
					this.CheckPredefinedClass(ClassDef);

					bool IsSet = char.IsUpper(s[0]);

					if (!(ClassReferences is null))
					{
						// Parameterized information object or information object set
						// (X.683, §8.2): Parsed when instantiated, using actual
						// parameters, where referenced.

						this.PeekNextToken();   // Moves to the start of the definition.
						this.RegisterParameterizedDefinition(s, ClassReferences,
							IsSet ? DefinitionKind.ObjectSet : DefinitionKind.Object,
							s2, DefaultTags);

						this.SkipObjectDefinition();

						if (IsSet)
						{
							return new Asn1ClassSet(s, ClassDef,
								Array.Empty<Asn1ClassInstanceElement>(), true, this)
							{
								Template = true
							};
						}
						else
						{
							return new Asn1ClassInstance(s, ClassDef, DefaultTags,
								new Dictionary<string, Asn1Node>(), this)
							{
								Template = true
							};
						}
					}

					if (IsSet)
					{
						Asn1ClassInstanceElement[] Elements = this.ParseObjectSet(ClassDef,
							DefaultTags, out bool Extensible);

						return new Asn1ClassSet(s, ClassDef, Elements, Extensible, this)
						{
							ClassReference = s2
						};
					}
					else
					{
						Asn1ClassInstance Instance = this.ParseObjectDefinition(s, ClassDef,
							DefaultTags);

						Instance.ClassReference = s2;

						return Instance;
					}
				}
				else if (char.IsUpper(ch) && this.IsValueSetType(s2))
				{
					// Value set type assignment: Name Type ::= { ValueSet }

					Asn1Type Type = this.ParseType(s, true, DefaultTags, false);

					if (this.PeekNextToken() == "::=" && this.PeekNextToken(3) == "{")
					{
						this.pos += 3;
						return this.ParseValueSetTypeAssignment(s, Type);
					}

					throw this.SyntaxError("::= expected.");
				}
				else if (char.IsUpper(ch))   // Type or macro
				{
					this.pos += s2.Length;

					switch (this.PeekNextToken())
					{
						case "::=":
							this.pos += 3;

							this.AssertNextToken("{");
							this.AssertNextToken("...");
							this.AssertNextToken("}");

							return new Asn1ClassSet(s, s2,
								Array.Empty<Asn1ClassInstanceElement>(), true, this)
							{
								ClassReference = s2
							};

						default:
							this.pos = PosBak;
							s2 = s;
							s = "unnamed" + (++this.unnamedIndex).ToString();
							ch = 'u';
							break;
					}
				}

				TagClass? Class = null;
				int? TagValue = null;

				if (s2 == "[")
				{
					Class = TagClass.ContextSpecific;   // Default class when providing index.

					this.pos++;
					s2 = this.NextToken();

					if (s2 == "TAG")
					{
						this.AssertNextToken(":");
						s2 = this.NextToken();
					}

					switch (s2)
					{
						case "APPLICATION":
							Class = TagClass.Application;
							s2 = this.NextToken();
							break;

						case "PRIVATE":
							Class = TagClass.Private;
							s2 = this.NextToken();
							break;

						case "UNIVERSAL":
							Class = TagClass.Universal;
							s2 = this.NextToken();
							break;
					}

					if (!int.TryParse(s2, out int i))
						throw this.SyntaxError("Tag expected.");

					TagValue = i;

					this.AssertNextToken("]");

					s2 = this.PeekNextToken();
				}

				if (char.IsUpper(ch))   // Type
				{
					Asn1Type Definition;
					ParameterizedType Parameterized = null;

					if (!(ClassReferences is null))
					{
						// Parameterized type (X.683): Detect if type or value parameters
						// are referenced in the definition.

						if (this.parameterizedTypes is null)
							this.parameterizedTypes = new Dictionary<string, ParameterizedType>();

						if (!this.parameterizedTypes.TryGetValue(s, out Parameterized) ||
							Parameterized.Document != this)
						{
							Parameterized = new ParameterizedType()
							{
								Name = s,
								Document = this,
								DefaultTags = DefaultTags
							};

							this.parameterizedTypes[s] = Parameterized;
						}

						Parameterized.Parameters = ClassReferences;
						Parameterized.Pos = this.pos;
						Parameterized.Row = this.row;
						Parameterized.RowPos = this.rowPos;

						this.dummyReferences = new Dictionary<string, bool>();
						this.dummyReferenced = false;

						foreach (Asn1ClassReference Parameter in ClassReferences)
						{
							switch (this.GetParameterKind(Parameter))
							{
								case ParameterKind.Type:
									this.dummyReferences[Parameter.ClassName] = true;
									break;

								case ParameterKind.Value:
								case ParameterKind.Object:
									this.dummyReferences[Parameter.ClassSet ?? Parameter.ClassName] = true;
									break;
							}
						}
					}

					Func<string, bool, Asn1Type> Parser = null;

					try
					{
						if (this.TryGetNamedNode(s2, out Asn1Macro Macro))
						{
							this.pos += s2.Length;
							Definition = Macro.ParseType(s, this);
						}
						else
						{
							Parser = this.GetTypeParser(DefaultTags);
							Definition = this.ParseType(s, true, DefaultTags, false);
						}
					}
					finally
					{
						if (!(Parameterized is null))
						{
							Parameterized.Parsed = true;
							Parameterized.ParametersReferenced = this.dummyReferenced;

							this.dummyReferences = null;
							this.dummyReferenced = false;
						}
					}

					Asn1TypeDefinition TypeDef = new Asn1TypeDefinition(s,
						Class.HasValue && TagValue.HasValue ?
						new Asn1Tag(Class.Value, TagValue.Value) : (Asn1Tag?)null,
						Definition, ClassReferences, this);

					if (!(Parameterized is null) && Parameterized.Template)
						TypeDef.Template = true;
					else
						TypeDef.Parser = Parser;

					if (!Definition.ConstructedType)
						this.aliases[s] = TypeDef;

					if (!(ClassDefinition is null) && ClassDefinition.Serialization is null)
						ClassDefinition.Serialization = TypeDef;

					if (this.PeekNextToken() == "::=")
					{
						this.pos += 3;
						TypeDef.ValueSet = this.ParseValue();
					}

					return TypeDef;
				}
				else                    // name
				{
					if (!IsTypeIdentifier(s2) &&
						!(IsIdentifier(s2) && this.PeekNextToken(s2.Length) == "."))   // TypeFromObject: object.&Type
					{
						throw this.SyntaxError("Type name expected.");
					}

					Asn1Type Type = this.ParseType(s, false, DefaultTags, false);

					if (this.PeekNextToken() == "::=")
					{
						this.pos += 3;
						Asn1Value Value = this.ParseValue();
						Asn1FieldValueDefinition ValueDef = new Asn1FieldValueDefinition(s, Type, Value, this);

						this.values[s] = ValueDef;

						return ValueDef;
					}
					else
					{
						Asn1FieldDefinition FieldDef = new Asn1FieldDefinition(s,
							Class.HasValue && TagValue.HasValue ?
							new Asn1Tag(Class.Value, TagValue.Value) : (Asn1Tag?)null,
							Type, this);

						// Definitions of components are compared with the definitions of
						// components of types defined in other modules, when generating code
						// for types identified by the same Object Identifiers. Components of
						// types instantiated from parameterized types depend on the actual
						// parameters, and are not compared.

						if (this.arguments is null)
							FieldDef.SetDefinitionPosition(PosBak, this.pos);

						return FieldDef;
					}
				}
			}
			else if (s == "...")
			{
				this.pos += 3;
				return new Asn1Extension(this);
			}
			else if (s == "&")
			{
				this.pos++;

				string Name = this.ParseIdentifier();

				if (char.IsUpper(Name[0]))
				{
					Asn1Type Type;

					if (ClassInstance)
					{
						if (this.PeekNextToken() == "{")
						{
							Asn1PropertyDefinition Property = null;
							Asn1ClassDefinition Class = null;

							if (this.instanceClass is null ||
								!this.instanceClass.TryGetProperty(Name, out Property) ||
								Property.IsObjectSetField(out Class))
							{
								// Object set field setting

								return new Asn1PropertyValue(Name, this.ParseClassSetValue(Class), this);
							}
							else if (Property.IsValueSetField)
							{
								// Value set field setting

								return new Asn1PropertyValue(Name, this.ParseValueSet(), this);
							}
						}

						// Type field setting

						Func<string, bool, Asn1Type> Parser = this.GetTypeParser(DefaultTags);

						Type = this.ParseType(Name, false, DefaultTags, false);
						return new Model.Classes.Asn1PropertyTypeReference(Name, Type, this)
						{
							Parser = Parser
						};
					}

					s = this.PeekNextToken();
					if (s == "," || s == ")" || s == "}" || s == "OPTIONAL")
					{
						Type = new Asn1Any(this);
						Type.Tags = DefaultTags;

						if (s == "OPTIONAL")
						{
							this.pos += 8;
							Type.SetOptional(true);
						}
					}
					else
					{
						// Value set or object set field, containing a set of values or
						// class instances. Default values of such fields are sets
						// (X.681, §9.7 and §9.11).

						Type = this.ParseType(Name, false, DefaultTags, false, true);

						bool? Optional = Type.Optional;
						Asn1Node Default = Type.Default;
						Type.SetOptional(null);
						Type.Default = null;

						Type = new Asn1SequenceOf(Name, false, null, Type, this);
						Type.SetOptional(Optional);
						Type.Default = Default;
					}

					return new Asn1PropertyDefinition(Name, Type, this);
				}

				if (ClassInstance)
				{
					if (!(this.instanceClass is null) &&
						this.instanceClass.TryGetProperty(Name, out Asn1PropertyDefinition Property) &&
						Property.IsObjectField(out Asn1ClassDefinition FieldClass) &&
						this.IsObjectDefinitionNext())
					{
						// Object field setting, defined inline, or by instantiating a
						// parameterized information object.

						Asn1ClassInstance Instance = this.ParseObject(FieldClass, DefaultTags);
						return new Asn1PropertyValue(Name, new Asn1ClassInstanceValue(Instance, this), this);
					}

					Asn1Value Value = this.ParseValue();
					return new Asn1PropertyValue(Name, Value, this);
				}
				else
				{
					Asn1Type Type = this.ParseType(Name, false, DefaultTags, true);
					return new Asn1PropertyDefinition(Name, Type, this);
				}
			}
			else
				throw this.SyntaxError("Identifier expected.");
		}

		/// <summary>
		/// Tries to get a node, given its name and type.
		/// </summary>
		/// <typeparam name="T">Type of node to get.</typeparam>
		/// <param name="Name">Name of node.</param>
		/// <param name="Result">Node, if found.</param>
		/// <returns>If a node with the given name and type was found.</returns>
		public bool TryGetNamedNode<T>(string Name, out T Result)
			where T : class
		{
			if (this.namedNodes.TryGetValue(Name, out Asn1Node Node) &&
				Node.TryGetType(out Result))
			{
				return true;
			}

			if (this.aliases.TryGetValue(Name, out Asn1TypeDefinition TypeDef) &&
				TypeDef.TryGetType(out Result))
			{
				return true;
			}

			Result = null;
			return false;
		}

		private Asn1SyntaxNode[] ParseSyntaxElements(string StartToken, string EndToken,
			bool IncludeStartEndTokensAsElements, Asn1ClassDefinition ClassDef)
		{
			if (StartToken == "[" && this.PeekNextToken() == "[[")
				this.pos++;   // Nested optional groups: [[ ... ] ... ]
			else
				this.AssertNextToken(StartToken);

			ChunkedList<Asn1SyntaxNode> Syntax = new ChunkedList<Asn1SyntaxNode>();

			if (IncludeStartEndTokensAsElements)
				Syntax.Add(new Asn1ExpectedToken(StartToken, this));

			string s2 = this.PeekNextToken();
			while (s2 != EndToken)
			{
				if (string.IsNullOrEmpty(s2))
					throw this.SyntaxError(EndToken + " expected.");

				if (s2 == "]]" && EndToken == "]")
					break;   // Nested optional groups: [ ... [ ... ]]

				if (s2 == "&")
				{
					this.pos++;
					Syntax.Add(new Asn1PropertyReference(this.ParseIdentifier(), ClassDef,
						this));
				}
				else if (s2 == "[" || s2 == "[[")
				{
					Syntax.Add(new Asn1OptionalSyntaxGroup(
						this.ParseSyntaxElements("[", "]", false, ClassDef), this));
				}
				else
				{
					this.pos += s2.Length;
					Syntax.Add(new Asn1ExpectedToken(s2, this));

					if (s2 == "IDENTIFIED")
					{
						s2 = this.PeekNextToken();
						if (s2 == "BY" &&
							Syntax.Count >= 2 &&
							Syntax[Syntax.Count - 2] is
							Asn1PropertyReference Identified)
						{
							this.pos += s2.Length;
							Syntax.Add(new Asn1ExpectedToken(s2, this));

							s2 = this.PeekNextToken();
							if (s2 == "&")
							{
								this.pos++;
								Asn1PropertyReference Identifier =
									new Asn1PropertyReference(
										this.ParseIdentifier(), ClassDef, this);

								Syntax.Add(Identifier);

								ClassDef.AddIdentifier(Identified.Property,
									Identifier.Property);
							}
						}
					}
				}

				s2 = this.PeekNextToken();
			}

			if (IncludeStartEndTokensAsElements)
				Syntax.Add(new Asn1ExpectedToken("}", this));

			this.pos += EndToken.Length;   // If ]], the second ] closes the enclosing group.

			return Syntax.ToArray();
		}

		private UserDefinedItem ParseUserDefinedOptions(string EndKeyWord, Asn1Tags? DefaultTags)
		{
			UserDefinedItem Item = this.ParseUserDefinedOption(EndKeyWord, DefaultTags);
			ChunkedList<UserDefinedItem> Options = null;

			while (this.PeekNextToken() == "|")
			{
				this.pos++;

				if (Options is null)
					Options = new ChunkedList<UserDefinedItem>();

				Options.Add(Item);
				Item = this.ParseUserDefinedOption(EndKeyWord, DefaultTags);
			}

			if (Options is null)
				return Item;
			else
			{
				Options.Add(Item);
				return new UserDefinedOptions(Options.ToArray());
			}
		}

		private UserDefinedItem ParseUserDefinedOption(string EndKeyWord, Asn1Tags? DefaultTags)
		{
			UserDefinedItem Item = null;
			ChunkedList<UserDefinedItem> Items = new ChunkedList<UserDefinedItem>();
			string s;
			int PosBak = this.pos;

			while ((s = this.PeekNextToken()) != EndKeyWord && s != "::=" && s != "|")
			{
				if (!(Item is null))
				{
					if (Items is null)
						Items = new ChunkedList<UserDefinedItem>();

					Items.Add(Item);
				}

				PosBak = this.pos;
				Item = this.ParseUserDefinedItem(DefaultTags);
			}

			if (Item is null)
				throw this.SyntaxError("Items expected.");

			if (s == "::=")
			{
				if (Items is null)
					throw this.SyntaxError("Items expected.");

				this.pos = PosBak;
				if (Items.Count == 1)
					return Items[0];
			}
			else if (Items is null)
				return Item;
			else
				Items.Add(Item);

			return new UserDefinedOption(Items.ToArray());
		}

		private UserDefinedItem ParseUserDefinedItem(Asn1Tags? DefaultTags)
		{
			string s = this.PeekNextToken();

			if (s == "\"")
			{
				if (!(this.ParseValue() is Asn1StringValue Label))
					throw this.SyntaxError("String label expected.");

				return new UserDefinedLiteral(Label.Value);
			}

			if (!IsIdentifier(s))
				throw this.SyntaxError("Identifier or literal expected.");

			this.pos += s.Length;

			if (this.PeekNextToken() == "(")
			{
				this.pos++;

				string Name = this.ParseIdentifier();
				if (this.PeekNextToken() == ")")
				{
					this.pos++;
					return new UserDefinedSpecifiedPart(s, string.Empty, new Asn1TypeReference(Name, this));
				}
				else
				{
					Asn1Type Type = this.ParseType(Name, false, DefaultTags, false);

					this.AssertNextToken(")");

					return new UserDefinedSpecifiedPart(s, Name, Type);
				}
			}
			else
				return new UserDefinedPart(s);
		}

		/// <summary>
		/// Imports identifiers from an imported document.
		/// </summary>
		/// <param name="Import">Import instruction.</param>
		/// <param name="Doc">Imported document.</param>
		/// <param name="Imports">All import instructions of the module.</param>
		private void ImportIdentifiers(Asn1Import Import, Asn1Document Doc,
			IEnumerable<Asn1Import> Imports)
		{
			foreach (Asn1IdentifierReference Identifier in Import.Identifiers)
			{
				if (!Doc.TryGetNamedNode(Identifier.Identifier,
					out Asn1Node ImportedNode))
				{
					// Modules are located by name, so identifiers of imported modules are
					// not used. They may be missing in other versions of the modules
					// defining them.

					if (IsModuleIdentifier(Identifier.Identifier, Imports))
						continue;

					throw this.SyntaxError(Identifier + " not found in " + Import.Module);
				}

				if (this.namedNodes.ContainsKey(Identifier.Identifier))
				{
					// The same reference may be imported from different modules. Such
					// references are then qualified by module name (external references:
					// Module.reference). Unqualified references refer to the definition
					// imported first.

					continue;
				}

				this.namedNodes[Identifier.Identifier] = ImportedNode;

				if (Doc.aliases.TryGetValue(Identifier.Identifier,
					out Asn1TypeDefinition TypeDef))
				{
					this.aliases[Identifier.Identifier] = TypeDef;
				}

				if (Doc.values.TryGetValue(Identifier.Identifier,
					out Asn1FieldValueDefinition ValueDef))
				{
					this.values[Identifier.Identifier] = ValueDef;
				}

				if (!(Doc.parameterizedTypes is null) &&
					Doc.parameterizedTypes.TryGetValue(Identifier.Identifier,
					out ParameterizedType Parameterized))
				{
					if (this.parameterizedTypes is null)
						this.parameterizedTypes = new Dictionary<string, ParameterizedType>();

					this.parameterizedTypes[Identifier.Identifier] = Parameterized;
				}
			}
		}

		/// <summary>
		/// Checks if an identifier is used to identify an imported module.
		/// </summary>
		/// <param name="Identifier">Identifier</param>
		/// <param name="Imports">Import instructions.</param>
		/// <returns>If the identifier identifies an imported module.</returns>
		private static bool IsModuleIdentifier(string Identifier, IEnumerable<Asn1Import> Imports)
		{
			foreach (Asn1Import Import in Imports)
			{
				if (Import.Oid is Asn1ValueReference Reference &&
					Reference.Identifier == Identifier)
				{
					return true;
				}
			}

			return false;
		}

		private Asn1Restriction ParseRestriction()
		{
			this.AssertNextToken("(");
			Asn1Restriction Result = this.ParseExtensibleRestriction();
			this.AssertNextToken(")");

			return Result;
		}

		private Asn1Restriction ParseExtensibleRestriction()
		{
			Asn1Restriction Result = this.ParseOrs();

			if (this.PeekNextToken() == "," && this.PeekNextToken(1) == "...")
			{
				this.pos++;
				this.AssertNextToken("...");

				Asn1Restriction Additional = null;

				if (this.PeekNextToken() == ",")
				{
					this.pos++;
					Additional = this.ParseOrs();
				}

				Result = new Asn1ExtensibleRestriction(Result, Additional, this);
			}

			return Result;
		}

		private Asn1Restriction ParseOrs()
		{
			Asn1Restriction Result = this.ParseAnds();

			string s = this.PeekNextToken();

			while (s == "|")
			{
				this.pos++;
				Result = new Asn1Or(Result, this.ParseAnds(), this);
				s = this.PeekNextToken();
			}

			return Result;
		}

		private Asn1Restriction ParseAnds()
		{
			Asn1Restriction Result = this.ParseRestrictionRule();

			string s = this.PeekNextToken();

			while (s == "^")
			{
				this.pos++;
				Result = new Asn1And(Result, this.ParseRestrictionRule(), this);
				s = this.PeekNextToken();
			}

			return Result;
		}

		private Asn1Restriction ParseRestrictionRule()
		{
			string s = this.PeekNextToken();

			switch (s)
			{
				case "(":
					this.pos++;

					Asn1Restriction Result = this.ParseExtensibleRestriction();
					this.AssertNextToken(")");

					return Result;

				case "SIZE":
					this.pos += 4;
					return new Asn1Size(this.ParseSet(), this);

				case "PATTERN":
					this.pos += 7;
					return new Asn1Pattern(this.ParseValue(), this);

				case "FROM":
					this.pos += 4;
					return new Asn1From(this.ParseSet(), this);

				case "CONTAINING":
					this.pos += 10;

					Asn1Value Contained = this.ParseValue();
					Asn1Value EncodedBy = null;

					if (this.PeekNextToken() == "ENCODED")
					{
						this.pos += 7;
						this.AssertNextToken("BY");

						EncodedBy = this.ParseValue();
					}

					return new Asn1Containing(Contained, EncodedBy, this);

				case "ENCODED":
					this.pos += 7;
					this.AssertNextToken("BY");

					return new Asn1EncodedBy(this.ParseValue(), this);

				case "WITH":
					this.pos += 4;

					switch (this.NextToken())
					{
						case "COMPONENT":
							return new Asn1WithComponent(this.ParseRestriction(), this);

						case "COMPONENTS":
							return this.ParseWithComponents();

						default:
							throw this.SyntaxError("COMPONENT or COMPONENTS expected.");
					}

				case "CONSTRAINED":
					this.pos += 11;
					this.AssertNextToken("BY");
					this.AssertNextToken("{");

					this.SkipWhiteSpace(out string Comment);

					if (this.PeekNextToken() == "}")
						s = null;
					else
						s = this.ParseIdentifier();

					this.AssertNextToken("}");

					return new Asn1ConstrainedBy(Comment, s, this);

				default:
					return new Asn1InSet(this.ParseUnions(), this);
			}
		}

		/// <summary>
		/// Checks if an identifier, following a type reference in an assignment, refers
		/// to a type, in which case the assignment is a value set type assignment.
		/// </summary>
		/// <param name="Identifier">Identifier</param>
		/// <returns>If the identifier refers to a type.</returns>
		private bool IsValueSetType(string Identifier)
		{
			switch (Identifier)
			{
				case "BIT":
				case "BMPString":
				case "BOOLEAN":
				case "ENUMERATED":
				case "GeneralizedTime":
				case "GeneralString":
				case "GraphicString":
				case "IA5String":
				case "INTEGER":
				case "ISO646String":
				case "NumericString":
				case "OBJECT":
				case "OCTET":
				case "PrintableString":
				case "REAL":
				case "RELATIVE-OID":
				case "T61String":
				case "TeletexString":
				case "UniversalString":
				case "UTCTime":
				case "UTF8String":
				case "VideotexString":
				case "VisibleString":
					return true;

				default:
					return
						this.TryGetNamedNode(Identifier, out Asn1TypeDefinition TypeDef) &&
						!TypeDef.TryGetType(out Asn1ClassDefinition _) &&
						!(TypeDef.Definition is Asn1ClassSet);
			}
		}

		/// <summary>
		/// Parses a value set type assignment: Name Type ::= { ValueSet }
		/// (X.680, §16.6). The type defined is the type of the assignment, constrained
		/// to the values in the value set.
		/// </summary>
		/// <param name="Name">Name of type.</param>
		/// <param name="Type">Type of values in set.</param>
		/// <returns>Type definition.</returns>
		private Asn1TypeDefinition ParseValueSetTypeAssignment(string Name, Asn1Type Type)
		{
			this.AssertNextToken("{");

			if (this.PeekNextToken() == "...")
				this.pos += 3;      // Empty extensible value set: Any value permitted.
			else
			{
				Asn1Restriction ValueSet = new Asn1InSet(this.ParseUnions(), this);
				Asn1Restriction Restriction = Type.Restriction;

				if (Restriction is null)
					Type.Restriction = ValueSet;
				else
				{
					Type.Restriction = null;
					Type.Restriction = new Asn1And(Restriction, ValueSet, this);
				}
			}

			this.AssertNextToken("}");

			Asn1TypeDefinition TypeDef = new Asn1TypeDefinition(Name, null, Type, null, this);

			if (!Type.ConstructedType)
				this.aliases[Name] = TypeDef;

			return TypeDef;
		}

		/// <summary>
		/// Parses a WITH COMPONENTS constraint (X.680, §51.8).
		/// </summary>
		/// <returns>Constraint</returns>
		private Asn1WithComponents ParseWithComponents()
		{
			ChunkedList<Asn1NamedConstraint> Constraints = new ChunkedList<Asn1NamedConstraint>();
			bool Partial = false;

			this.AssertNextToken("{");

			if (this.PeekNextToken() == "...")
			{
				this.pos += 3;
				Partial = true;

				if (this.PeekNextToken() == ",")
					this.pos++;
			}

			while (this.PeekNextToken() != "}")
			{
				string Identifier = this.NextToken();
				if (!IsFieldIdentifier(Identifier))
					throw this.SyntaxError("Component identifier expected.");

				Asn1Restriction Restriction = null;
				Asn1Presence Presence = Asn1Presence.Unspecified;

				if (this.PeekNextToken() == "(")
					Restriction = this.ParseRestriction();

				switch (this.PeekNextToken())
				{
					case "PRESENT":
						this.pos += 7;
						Presence = Asn1Presence.Present;
						break;

					case "ABSENT":
						this.pos += 6;
						Presence = Asn1Presence.Absent;
						break;

					case "OPTIONAL":
						this.pos += 8;
						Presence = Asn1Presence.Optional;
						break;
				}

				Constraints.Add(new Asn1NamedConstraint(Identifier, Restriction, Presence, this));

				if (this.PeekNextToken() == ",")
					this.pos++;
				else if (this.PeekNextToken() != "}")
					throw this.SyntaxError(", or } expected.");
			}

			this.pos++;

			return new Asn1WithComponents(Constraints.ToArray(), Partial, this);
		}

		private Asn1SetOfValues ParseSet()
		{
			this.AssertNextToken("(");
			Asn1SetOfValues Result = this.ParseUnions();
			this.AssertNextToken(")");

			return Result;
		}

		private Asn1SetOfValues ParseUnions()
		{
			Asn1SetOfValues Result = this.ParseIntersections();

			string s = this.PeekNextToken();

			while (s == "|" || s == "UNION")
			{
				this.pos += s.Length;
				Result = new Asn1Union(Result, this.ParseIntersections(), this);
				s = this.PeekNextToken();
			}

			if (s == "," && this.PeekNextToken(1) == "...")
			{
				this.pos++;
				this.AssertNextToken("...");

				Asn1SetOfValues Additional = null;

				if (this.PeekNextToken() == ",")
				{
					this.pos++;
					Additional = this.ParseUnions();
				}

				Result = new Asn1ExtensibleSet(Result, Additional, this);
			}

			return Result;
		}

		private Asn1SetOfValues ParseIntersections()
		{
			Asn1SetOfValues Result = this.ParseExclusions();

			string s = this.PeekNextToken();

			while (s == "^" || s == "INTERSECTION")
			{
				this.pos += s.Length;
				Result = new Asn1Intersection(Result, this.ParseExclusions(), this);
				s = this.PeekNextToken();
			}

			return Result;
		}

		private Asn1SetOfValues ParseExclusions()
		{
			Asn1SetOfValues Result = this.ParseIntervals();

			if (this.PeekNextToken() == "EXCEPT")
			{
				this.pos += 6;
				Result = new Asn1Exclusion(Result, this.ParseIntervals(), this);
			}

			return Result;
		}

		private Asn1SetOfValues ParseIntervals()
		{
			string s = this.PeekNextToken();

			if (s == "(")
			{
				this.pos++;

				Asn1SetOfValues Result = this.ParseUnions();
				this.AssertNextToken(")");

				return Result;
			}
			else if (s == "ALL")
			{
				this.pos += 3;
				return new Asn1All(this);
			}
			else
			{
				Asn1Value Value = this.ParseValue();

				switch (this.PeekNextToken())
				{
					case "..":
						this.pos += 2;
						Asn1Value Value2 = this.ParseValue();

						return new Asn1Interval(Value, Value2, this);

					case ",":
						ChunkedList<Asn1Value> Values = new ChunkedList<Asn1Value>()
						{
							Value
						};
						bool Extensible = false;

						s = this.PeekNextToken();

						while (s == ",")
						{
							this.pos++;
							Value = this.ParseValue();

							if (Value is Asn1Extension)
								Extensible = true;
							else
								Values.Add(Value);

							s = this.PeekNextToken();
						}

						return new Asn1ExplicitSet(Values.ToArray(), Extensible, this);

					default:
						return new Asn1Element(Value, this);
				}
			}
		}

		internal string ParseIdentifier()
		{
			string s = this.NextToken();

			if (!IsIdentifier(s))
				throw this.SyntaxError("Identifier expected.");

			return s;
		}

		private string ParseTypeNameIdentifier()
		{
			string s = this.NextToken();

			if (!IsTypeIdentifier(s))
				throw this.SyntaxError("Type name identifier expected.");

			return s;
		}

		private static bool IsIdentifier(string s)
		{
			return !string.IsNullOrEmpty(s) && char.IsLetter(s[0]);
		}

		private static bool IsTypeIdentifier(string s)
		{
			char ch;

			return
				!string.IsNullOrEmpty(s) &&
				char.IsLetter(ch = s[0]) &&
				char.IsUpper(ch);
		}

		private static bool IsFieldIdentifier(string s)
		{
			char ch;
			return !string.IsNullOrEmpty(s) && char.IsLetter(ch = s[0]) && char.IsLower(ch);
		}

		#region Parameterized types (X.683)

		/// <summary>
		/// Kind of parameter of a parameterized type (X.683, §8.3).
		/// </summary>
		private enum ParameterKind
		{
			Type,
			Value,
			ValueSet,
			Object,
			ObjectSet
		}

		/// <summary>
		/// Kind of parameterized definition.
		/// </summary>
		private enum DefinitionKind
		{
			Type,
			Class,
			Object,
			ObjectSet
		}

		/// <summary>
		/// Information about a parameterized definition (X.683): A parameterized type,
		/// information object class, information object or information object set.
		/// </summary>
		private class ParameterizedType
		{
			public string Name;
			public Asn1ClassReference[] Parameters;
			public Asn1Document Document;
			public DefinitionKind Kind = DefinitionKind.Type;
			public string ClassName = null;
			public int Pos;
			public int Row;
			public int RowPos;
			public Asn1Tags? DefaultTags;
			public bool Parsed = false;
			public bool ParametersReferenced = false;

			/// <summary>
			/// If the parameterized definition has type, value or object parameters,
			/// requiring actual parameters to be parsed when referenced.
			/// </summary>
			public bool HasTypeOrValueParameters
			{
				get
				{
					if (this.Kind != DefinitionKind.Type)
						return true;

					foreach (Asn1ClassReference Parameter in this.Parameters)
					{
						switch (this.Document.GetParameterKind(Parameter))
						{
							case ParameterKind.Type:
							case ParameterKind.Value:
							case ParameterKind.Object:
								return true;
						}
					}

					return false;
				}
			}

			/// <summary>
			/// If the definition needs to be instantiated for each reference. This is
			/// the case if type, value or object parameters are referenced in the
			/// definition. Until the definition has been parsed, it is assumed they are.
			/// Parameterized classes, information objects and object sets are always
			/// instantiated.
			/// </summary>
			public bool Template => this.HasTypeOrValueParameters &&
				(this.Kind != DefinitionKind.Type || !this.Parsed || this.ParametersReferenced);
		}

		/// <summary>
		/// Actual parameter of a reference to a parameterized type (X.683, §9). It is
		/// parsed, from its position in the document where it was provided, each time
		/// it is referenced in an instantiation of the parameterized type.
		/// </summary>
		private class ParameterArgument
		{
			public Asn1Document Document;
			public int Pos;
			public int Row;
			public int RowPos;
			public Asn1Tags? DefaultTags;
			public Dictionary<string, ParameterArgument> Scope;
			public ParameterKind Kind;

			public Asn1Type ParseType(string Name, bool TypeDef)
			{
				return this.Document.ParseAt(this.Pos, this.Row, this.RowPos, this.Scope,
					() => this.Document.ParseType(Name, TypeDef, this.DefaultTags, false));
			}

			public Asn1Value ParseValue()
			{
				return this.Document.ParseAt(this.Pos, this.Row, this.RowPos, this.Scope,
					() => this.Document.ParseValue());
			}

			/// <summary>
			/// Class governing an information object or information object set parameter.
			/// </summary>
			public Asn1ClassDefinition Class;

			/// <summary>
			/// Tries to get the information object class provided as actual parameter, if
			/// the dummy reference is used as a class (X.683, §8.3), for instance in
			/// references to fields of the class.
			/// </summary>
			/// <param name="Class">Class definition, if found.</param>
			/// <returns>If an information object class was provided.</returns>
			public bool TryGetClass(out Asn1ClassDefinition Class)
			{
				if (this.Kind == ParameterKind.Type &&
					this.ParseType(string.Empty, false) is Asn1TypeReference Reference)
				{
					return Reference.Document.TryGetClass(Reference.Identifier, out Class);
				}

				Class = null;
				return false;
			}

			/// <summary>
			/// Gets the information object provided as actual parameter.
			/// </summary>
			/// <returns>Information object, or null if not found.</returns>
			public Asn1ClassInstance ResolveObject()
			{
				return this.Document.ParseAt(this.Pos, this.Row, this.RowPos, this.Scope,
					() => this.Document.ParseObject(this.Class, this.DefaultTags));
			}

			/// <summary>
			/// Gets the elements of the information object set provided as actual
			/// parameter.
			/// </summary>
			/// <param name="Extensible">If the object set is extensible.</param>
			/// <returns>Elements of information object set.</returns>
			public Asn1ClassInstanceElement[] ParseObjectSet(out bool Extensible)
			{
				bool Result = false;
				Asn1ClassInstanceElement[] Elements = this.Document.ParseAt(this.Pos,
					this.Row, this.RowPos, this.Scope, () =>
					{
						Asn1ClassInstanceElement[] Elements2 = this.Document.ParseObjectSet(
							this.Class, this.DefaultTags, out bool Extensible2);

						Result = Extensible2;
						return Elements2;
					});

				Extensible = Result;
				return Elements;
			}
		}

		/// <summary>
		/// Gets a method that parses the type starting at the current position again, in
		/// the same context. It is used to create new instances of the type, when it is
		/// referenced from other definitions (X.681, §15: TypeFromObject).
		/// </summary>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>Method parsing the type, given its name, and if it is defined by a
		/// type definition.</returns>
		internal Func<string, bool, Asn1Type> GetTypeParser(Asn1Tags? DefaultTags)
		{
			this.PeekNextToken();   // Moves to the start of the type.

			ParameterArgument Source = new ParameterArgument()
			{
				Document = this,
				Pos = this.pos,
				Row = this.row,
				RowPos = this.rowPos,
				DefaultTags = DefaultTags,
				Scope = this.arguments,
				Kind = ParameterKind.Type
			};

			return Source.ParseType;
		}

		/// <summary>
		/// Parses a portion of the document, at a given position, using a given set of
		/// actual parameters. The current position is restored afterwards.
		/// </summary>
		/// <typeparam name="T">Type of node parsed.</typeparam>
		/// <param name="Pos">Position to parse.</param>
		/// <param name="Row">Row of position.</param>
		/// <param name="RowPos">Position of row.</param>
		/// <param name="Arguments">Actual parameters to use when parsing.</param>
		/// <param name="Parse">Method parsing the node.</param>
		/// <returns>Parsed node.</returns>
		private T ParseAt<T>(int Pos, int Row, int RowPos,
			Dictionary<string, ParameterArgument> Arguments, Func<T> Parse)
		{
			int PosBak = this.pos;
			int RowBak = this.row;
			int RowPosBak = this.rowPos;
			Dictionary<string, ParameterArgument> ArgumentsBak = this.arguments;
			Dictionary<string, bool> DummyReferencesBak = this.dummyReferences;

			if (++this.instantiationDepth > 32)
			{
				this.instantiationDepth--;
				throw this.SyntaxError("Parameterized types nested too deeply, or defined recursively.");
			}

			this.pos = Pos;
			this.row = Row;
			this.rowPos = RowPos;
			this.arguments = Arguments;
			this.dummyReferences = null;

			try
			{
				return Parse();
			}
			finally
			{
				this.instantiationDepth--;
				this.pos = PosBak;
				this.row = RowBak;
				this.rowPos = RowPosBak;
				this.arguments = ArgumentsBak;
				this.dummyReferences = DummyReferencesBak;
			}
		}

		/// <summary>
		/// Gets the kind of a parameter of a parameterized type (X.683, §8.3).
		/// </summary>
		/// <param name="Parameter">Parameter</param>
		/// <returns>Kind of parameter.</returns>
		private ParameterKind GetParameterKind(Asn1ClassReference Parameter)
		{
			string Governor;
			string Dummy;

			if (string.IsNullOrEmpty(Parameter.ClassSet))
			{
				Governor = null;
				Dummy = Parameter.ClassName;
			}
			else
			{
				Governor = Parameter.ClassName;
				Dummy = Parameter.ClassSet;
			}

			bool UpperCase = char.IsUpper(Dummy[0]);

			if (Governor is null)
				return UpperCase ? ParameterKind.Type : ParameterKind.Value;

			bool GovernorIsClass;

			if (this.TryGetNamedNode(Governor, out Asn1ClassDefinition _))
				GovernorIsClass = true;
			else if (IsBuiltInTypeName(Governor) || this.TryGetNamedNode(Governor, out Asn1Type _))
				GovernorIsClass = false;
			else
			{
				// Object class references consist of upper-case letters, digits and
				// hyphens (X.681, §7.1).

				GovernorIsClass = true;

				foreach (char ch in Governor)
				{
					if (char.IsLower(ch))
					{
						GovernorIsClass = false;
						break;
					}
				}
			}

			if (GovernorIsClass)
				return UpperCase ? ParameterKind.ObjectSet : ParameterKind.Object;
			else
				return UpperCase ? ParameterKind.ValueSet : ParameterKind.Value;
		}

		/// <summary>
		/// Checks if a name is the name of a built-in type.
		/// </summary>
		/// <param name="Name">Name</param>
		/// <returns>If name is the name of a built-in type.</returns>
		private static bool IsBuiltInTypeName(string Name)
		{
			int i = Name.IndexOf(' ');
			if (i > 0)
				Name = Name.Substring(0, i);   // OBJECT IDENTIFIER, OCTET STRING, etc.

			switch (Name)
			{
				case "ANY":
				case "BIT":
				case "BMPString":
				case "BOOLEAN":
				case "CHARACTER":
				case "CHOICE":
				case "DATE":
				case "DATE-TIME":
				case "DURATION":
				case "EMBEDDED":
				case "ENUMERATED":
				case "EXTERNAL":
				case "GeneralizedTime":
				case "GeneralString":
				case "GraphicString":
				case "IA5String":
				case "INSTANCE":
				case "INTEGER":
				case "ISO646String":
				case "NULL":
				case "NumericString":
				case "OBJECT":
				case "ObjectDescriptor":
				case "OCTET":
				case "OID-IRI":
				case "PrintableString":
				case "REAL":
				case "RELATIVE-OID":
				case "SEQUENCE":
				case "SET":
				case "T61String":
				case "TeletexString":
				case "TIME":
				case "TIME-OF-DAY":
				case "UniversalString":
				case "UTCTime":
				case "UTF8String":
				case "VideotexString":
				case "VisibleString":
					return true;

				default:
					return false;
			}
		}

		/// <summary>
		/// Tries to get a class imported from a module that is being parsed (circular
		/// import). Such classes are parsed in advance, as they are required to parse
		/// information objects.
		/// </summary>
		/// <param name="Name">Name of class.</param>
		/// <param name="ClassDef">Class definition, if found.</param>
		/// <returns>If a class definition was found.</returns>
		private bool TryGetPendingClass(string Name, out Asn1ClassDefinition ClassDef)
		{
			if (this.pendingImports is null ||
				!this.pendingImports.TryGetValue(Name, out Asn1Document Doc) ||
				!IsTypeIdentifier(Name))
			{
				ClassDef = null;
				return false;
			}

			if (Doc.TryGetNamedNode(Name, out ClassDef))
				return true;

			return Doc.TryParseClassInAdvance(Name, out ClassDef);
		}

		/// <summary>
		/// Tries to parse a class definition in advance, as it is required by a module
		/// importing it, while the current module is being parsed (circular import).
		/// </summary>
		/// <param name="Name">Name of class.</param>
		/// <param name="ClassDef">Class definition, if found.</param>
		/// <returns>If a class definition was found.</returns>
		private bool TryParseClassInAdvance(string Name, out Asn1ClassDefinition ClassDef)
		{
			int PosBak = this.pos;
			int RowBak = this.row;
			int RowPosBak = this.rowPos;
			string s;

			ClassDef = null;

			if (this.bodyPos <= 0 ||
				(!(this.classesNotParsedInAdvance is null) &&
				this.classesNotParsedInAdvance.ContainsKey(Name)) ||
				(!(this.classesBeingParsed is null) &&
				this.classesBeingParsed.ContainsKey(Name)))
			{
				return false;
			}

			try
			{
				this.pos = this.bodyPos;
				this.row = this.bodyRow;
				this.rowPos = this.bodyRowPos;

				while (!string.IsNullOrEmpty(s = this.NextToken()))
				{
					int Pos = this.pos - s.Length;
					int Row = this.row;
					int RowPos = this.rowPos;

					if (s == Name &&
						this.PeekNextToken() == "::=" &&
						this.IsClassDefinitionNext(3))
					{
						Asn1Node Node = this.ParseAt(Pos, Row, RowPos, null,
							() => this.ParseStatement(this.bodyDefaultTags, false, true));

						if (Node is Asn1TypeDefinition Alias)
						{
							// Alias of another class, such as TYPE-IDENTIFIER (X.681, §9.1).
							// The alias is registered when parsed.

							return Alias.TryGetType(out ClassDef);
						}

						ClassDef = Node as Asn1ClassDefinition;
						if (ClassDef is null)
							return false;

						if (this.classesParsedInAdvance is null)
							this.classesParsedInAdvance = new Dictionary<string, bool>();

						this.classesParsedInAdvance[Name] = true;

						return true;
					}
				}

				if (this.classesNotParsedInAdvance is null)
					this.classesNotParsedInAdvance = new Dictionary<string, bool>();

				this.classesNotParsedInAdvance[Name] = true;

				return false;
			}
			finally
			{
				this.pos = PosBak;
				this.row = RowBak;
				this.rowPos = RowPosBak;
			}
		}

		/// <summary>
		/// Checks if the definition of a class follows, at a given offset from the
		/// current position: Either CLASS, an instantiation of a parameterized class, or
		/// a reference to another class (alias).
		/// </summary>
		/// <param name="Offset">Offset from current position.</param>
		/// <returns>If the definition of a class follows.</returns>
		private bool IsClassDefinitionNext(int Offset)
		{
			string s = this.PeekNextToken(Offset);

			if (s == "CLASS")
				return true;

			if (!IsObjectClassReference(s))
				return false;

			int PosBak = this.pos;
			int RowBak = this.row;
			int RowPosBak = this.rowPos;

			try
			{
				this.pos += Offset;
				this.PeekNextToken();
				this.pos += s.Length;

				if (this.PeekNextToken() == "{")
				{
					return this.TryGetParameterizedType(s, out ParameterizedType Parameterized) &&
						Parameterized.Kind == DefinitionKind.Class;
				}
				else
					return this.TryGetNamedNode(s, out Asn1ClassDefinition _);
			}
			finally
			{
				this.pos = PosBak;
				this.row = RowBak;
				this.rowPos = RowPosBak;
			}
		}

		/// <summary>
		/// Tries to get information about a parameterized type.
		/// </summary>
		/// <param name="Name">Name of type.</param>
		/// <param name="Parameterized">Information about parameterized type, if found.</param>
		/// <returns>If a parameterized type with the given name was found.</returns>
		private bool TryGetParameterizedType(string Name, out ParameterizedType Parameterized)
		{
			if (!(this.parameterizedTypes is null) &&
				this.parameterizedTypes.TryGetValue(Name, out Parameterized))
			{
				return true;
			}

			// Parameterized definitions in modules being parsed (circular imports) are
			// found before the modules are parsed.

			if (!(this.pendingImports is null) &&
				this.pendingImports.TryGetValue(Name, out Asn1Document Doc) &&
				!(Doc.parameterizedTypes is null) &&
				Doc.parameterizedTypes.TryGetValue(Name, out Parameterized))
			{
				return true;
			}

			Parameterized = null;
			return false;
		}

		/// <summary>
		/// Finds parameterized type definitions (X.683) in the module, before parsing it,
		/// so that they can be referenced before they are defined. Parameterized type
		/// definitions have the form: Name { Parameters } ::= Type
		/// </summary>
		/// <param name="DefaultTags">How tags are encoded by default in the module.</param>
		private void FindParameterizedTypes(Asn1Tags? DefaultTags)
		{
			int PosBak = this.pos;
			int RowBak = this.row;
			int RowPosBak = this.rowPos;
			string Prev = null;
			string s;

			try
			{
				while (!string.IsNullOrEmpty(s = this.NextToken()))
				{
					if (s == "\"" || s == "'")
					{
						// Skip strings.

						char Quote = s[0];
						char ch;

						while (this.pos < this.len && (ch = this.text[this.pos]) != Quote)
						{
							this.pos++;

							if (ch == '\n')
							{
								this.row++;
								this.rowPos = this.pos;
							}
						}

						this.pos++;
					}
					else if (IsIdentifier(s) &&
						(IsFieldIdentifier(s) || !IsFieldIdentifier(Prev)) &&   // Values of parameterized types: value Type {...} ::= ...
						this.PeekNextToken() == "{")
					{
						int Pos = this.pos;
						int Row = this.row;
						int RowPos = this.rowPos;

						this.pos++;

						string ClassName = null;

						if (this.TryParseParameterList(out Asn1ClassReference[] Parameters) &&
							(this.PeekNextToken() == "::=" ||
							(Prev != "::=" &&
							IsObjectClassReference(ClassName = this.PeekNextToken()) &&
							this.IsObjectDefinitionNext(ClassName.Length))))
						{
							if (!(ClassName is null))
								this.pos += ClassName.Length;

							this.AssertNextToken("::=");
							this.PeekNextToken();   // Moves to the start of the definition.

							if (this.parameterizedTypes is null)
								this.parameterizedTypes = new Dictionary<string, ParameterizedType>();

							this.parameterizedTypes[s] = new ParameterizedType()
							{
								Name = s,
								Parameters = Parameters,
								Document = this,
								Kind = !(ClassName is null) ?
									(char.IsUpper(s[0]) ? DefinitionKind.ObjectSet : DefinitionKind.Object) :
									(this.PeekNextToken() == "CLASS" ? DefinitionKind.Class : DefinitionKind.Type),
								ClassName = ClassName,
								Pos = this.pos,
								Row = this.row,
								RowPos = this.rowPos,
								DefaultTags = DefaultTags
							};

							s = "::=";
						}
						else
						{
							this.pos = Pos;
							this.row = Row;
							this.rowPos = RowPos;
						}
					}

					Prev = s;
				}
			}
			finally
			{
				this.pos = PosBak;
				this.row = RowBak;
				this.rowPos = RowPosBak;
			}
		}

		/// <summary>
		/// Checks if a name is a reference to an information object class: Object class
		/// references consist of upper-case letters, digits and hyphens (X.681, §7.1),
		/// and are not names of built-in types.
		/// </summary>
		/// <param name="Name">Name</param>
		/// <returns>If the name is a reference to an information object class.</returns>
		private static bool IsObjectClassReference(string Name)
		{
			if (string.IsNullOrEmpty(Name) || !char.IsUpper(Name[0]) || IsBuiltInTypeName(Name))
				return false;

			foreach (char ch in Name)
			{
				if (!char.IsUpper(ch) && !char.IsDigit(ch) && ch != '-')
					return false;
			}

			return true;
		}

		/// <summary>
		/// Checks if the definition of an information object or object set follows, at a
		/// given offset from the current position: ::= { ... } or ::= reference
		/// </summary>
		/// <param name="Offset">Offset from current position.</param>
		/// <returns>If the definition of an information object or object set follows.</returns>
		private bool IsObjectDefinitionNext(int Offset)
		{
			int PosBak = this.pos;
			int RowBak = this.row;
			int RowPosBak = this.rowPos;

			try
			{
				this.pos += Offset;

				if (this.NextToken() != "::=")
					return false;

				string s = this.NextToken();

				return s == "{" || IsFieldIdentifier(s);
			}
			finally
			{
				this.pos = PosBak;
				this.row = RowBak;
				this.rowPos = RowPosBak;
			}
		}

		/// <summary>
		/// Checks if a parameter list follows: Parameter, ..., Parameter }
		/// </summary>
		/// <param name="Parameters">Parameters, if found.</param>
		/// <returns>If a parameter list was found.</returns>
		private bool TryParseParameterList(out Asn1ClassReference[] Parameters)
		{
			ChunkedList<Asn1ClassReference> Result = new ChunkedList<Asn1ClassReference>();
			string s, s2;

			Parameters = null;

			while (true)
			{
				if (!IsIdentifier(s = this.NextToken()))
					return false;

				s2 = this.PeekNextToken();

				if ((s == "OBJECT" && s2 == "IDENTIFIER") ||
					((s == "OCTET" || s == "BIT" || s == "CHARACTER") && s2 == "STRING"))
				{
					this.pos += s2.Length;
					s += " " + s2;
				}

				if (this.PeekNextToken() == ":")
				{
					this.pos++;

					if (!IsIdentifier(s2 = this.NextToken()))
						return false;

					Result.Add(new Asn1ClassReference(s, s2));
				}
				else
					Result.Add(new Asn1ClassReference(s));

				switch (this.NextToken())
				{
					case ",":
						continue;

					case "}":
						Parameters = Result.ToArray();
						return true;

					default:
						return false;
				}
			}
		}

		/// <summary>
		/// Parses a reference to a parameterized type with type or value parameters,
		/// including its actual parameters (X.683, §9). If parameters are referenced in
		/// the definition of the parameterized type, it is instantiated using the actual
		/// parameters.
		/// </summary>
		/// <param name="Identifier">Name of parameterized type.</param>
		/// <param name="Parameterized">Parameterized type.</param>
		/// <param name="Name">Name of type being parsed.</param>
		/// <param name="TypeDef">If the type is defined by a type definition.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>Type</returns>
		private Asn1Type ParseParameterizedTypeReference(string Identifier,
			ParameterizedType Parameterized, string Name, bool TypeDef, Asn1Tags? DefaultTags)
		{
			Dictionary<string, ParameterArgument> Arguments = this.ParseActualParameters(
				Parameterized, DefaultTags);

			if (!Parameterized.Template)
				return new Asn1TypeReference(Identifier, this);

			Asn1Document Document = Parameterized.Document;

			return Document.ParseAt(Parameterized.Pos, Parameterized.Row,
				Parameterized.RowPos, Arguments, () => Document.ParseType(Name, TypeDef,
				Parameterized.DefaultTags, false));
		}

		/// <summary>
		/// Parses the actual parameters of a reference to a parameterized definition
		/// (X.683, §9): { ActualParameter, ..., ActualParameter }
		/// </summary>
		/// <param name="Parameterized">Parameterized definition.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>Actual parameters, by dummy reference.</returns>
		private Dictionary<string, ParameterArgument> ParseActualParameters(
			ParameterizedType Parameterized, Asn1Tags? DefaultTags)
		{
			Dictionary<string, ParameterArgument> Arguments = new Dictionary<string, ParameterArgument>();
			Asn1ClassReference[] Parameters = Parameterized.Parameters;
			int i, c = Parameters.Length;

			this.AssertNextToken("{");

			for (i = 0; i < c; i++)
			{
				if (i > 0)
					this.AssertNextToken(",");

				Asn1ClassReference Parameter = Parameters[i];
				ParameterKind Kind = Parameterized.Document.GetParameterKind(Parameter);

				this.PeekNextToken();   // Moves to the start of the actual parameter.

				ParameterArgument Argument = new ParameterArgument()
				{
					Document = this,
					Pos = this.pos,
					Row = this.row,
					RowPos = this.rowPos,
					DefaultTags = DefaultTags,
					Scope = this.arguments,
					Kind = Kind
				};

				switch (Kind)
				{
					case ParameterKind.Type:
						this.ParseType(string.Empty, false, DefaultTags, false);
						Arguments[Parameter.ClassName] = Argument;
						break;

					case ParameterKind.Value:
						this.ParseValue();
						Arguments[Parameter.ClassSet ?? Parameter.ClassName] = Argument;
						break;

					case ParameterKind.Object:
					case ParameterKind.ObjectSet:
						if (Parameterized.Document.TryGetClass(Parameter.ClassName,
							out Asn1ClassDefinition Class))
						{
							Argument.Class = Class;
						}

						this.SkipObjectDefinition();
						Arguments[Parameter.ClassSet ?? Parameter.ClassName] = Argument;
						break;

					default:
						this.SkipActualParameter();
						Arguments[Parameter.ClassSet ?? Parameter.ClassName] = Argument;
						break;
				}
			}

			this.AssertNextToken("}");

			return Arguments;
		}

		/// <summary>
		/// Skips an actual parameter that is not used when instantiating a parameterized
		/// type, such as value sets.
		/// </summary>
		private void SkipActualParameter()
		{
			if (this.PeekNextToken() == "{")
				this.SkipBlock();
			else
				this.ParseValue();
		}

		/// <summary>
		/// Skips a block delimited by braces { ... }, including nested blocks and strings.
		/// </summary>
		private void SkipBlock()
		{
			int Depth = 0;
			string s;

			do
			{
				s = this.NextToken();

				if (s == "{")
					Depth++;
				else if (s == "}")
					Depth--;
				else if (s == "\"" || s == "'")
					this.SkipString(s[0]);
				else if (string.IsNullOrEmpty(s))
					throw this.SyntaxError("} expected.");
			}
			while (Depth > 0);
		}

		/// <summary>
		/// Skips a block delimited by parenthesis ( ... ), including nested blocks and
		/// strings.
		/// </summary>
		private void SkipParenthesis()
		{
			int Depth = 0;
			string s;

			do
			{
				s = this.NextToken();

				if (s == "(" || s == "{")
					Depth++;
				else if (s == ")" || s == "}")
					Depth--;
				else if (s == "\"" || s == "'")
					this.SkipString(s[0]);
				else if (string.IsNullOrEmpty(s))
					throw this.SyntaxError(") expected.");
			}
			while (Depth > 0);
		}

		/// <summary>
		/// Skips the contents of a string, including the terminating quote character.
		/// </summary>
		/// <param name="Quote">Quote character.</param>
		private void SkipString(char Quote)
		{
			char ch;

			while (this.pos < this.len && (ch = this.text[this.pos]) != Quote)
			{
				this.pos++;

				if (ch == '\n')
				{
					this.row++;
					this.rowPos = this.pos;
				}
			}

			this.pos++;
		}

		/// <summary>
		/// Skips the definition of an information object or information object set, or
		/// an actual parameter referring to an information object or information object
		/// set: { ... }, reference, reference.&amp;field, or reference { ... }, possibly
		/// combined using set operators.
		/// </summary>
		private void SkipObjectDefinition()
		{
			string s;

			while (true)
			{
				s = this.PeekNextToken();

				if (s == "{")
					this.SkipBlock();
				else if (IsIdentifier(s))
				{
					this.pos += s.Length;

					while (this.PeekNextToken() == ".")
					{
						this.pos++;
						this.AssertNextToken("&");
						this.ParseIdentifier();
					}

					if (this.PeekNextToken() == "{")
						this.SkipBlock();
				}
				else
					throw this.SyntaxError("Information object or object set expected.");

				s = this.PeekNextToken();

				if (s == "|" || s == "^")
					this.pos++;
				else if (s == "UNION" || s == "EXCEPT" || s == "INTERSECTION")
					this.pos += s.Length;
				else
					break;
			}
		}

		/// <summary>
		/// Registers a parameterized information object or information object set
		/// (X.683, §8.2), so that it can be instantiated where referenced.
		/// </summary>
		/// <param name="Name">Name of definition.</param>
		/// <param name="Parameters">Parameters.</param>
		/// <param name="Kind">Kind of definition.</param>
		/// <param name="ClassName">Name of class of information object(s).</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		private void RegisterParameterizedDefinition(string Name,
			Asn1ClassReference[] Parameters, DefinitionKind Kind, string ClassName,
			Asn1Tags? DefaultTags)
		{
			if (this.parameterizedTypes is null)
				this.parameterizedTypes = new Dictionary<string, ParameterizedType>();

			if (!this.parameterizedTypes.TryGetValue(Name, out ParameterizedType Parameterized) ||
				Parameterized.Document != this)
			{
				Parameterized = new ParameterizedType()
				{
					Name = Name,
					Document = this,
					DefaultTags = DefaultTags
				};

				this.parameterizedTypes[Name] = Parameterized;
			}

			Parameterized.Parameters = Parameters;
			Parameterized.Kind = Kind;
			Parameterized.ClassName = ClassName;
			Parameterized.Pos = this.pos;
			Parameterized.Row = this.row;
			Parameterized.RowPos = this.rowPos;
			Parameterized.Parsed = true;
			Parameterized.ParametersReferenced = true;
		}

		/// <summary>
		/// Tries to get a class definition, including classes imported from modules
		/// being parsed (circular imports), and classes defined later in the module
		/// being parsed.
		/// </summary>
		/// <param name="Name">Name of class.</param>
		/// <param name="ClassDef">Class definition, if found.</param>
		/// <returns>If class definition was found.</returns>
		internal bool TryGetClass(string Name, out Asn1ClassDefinition ClassDef)
		{
			if (string.IsNullOrEmpty(Name))
			{
				ClassDef = null;
				return false;
			}

			if (this.TryGetNamedNode(Name, out ClassDef) ||
				this.TryGetPendingClass(Name, out ClassDef))
			{
				return true;
			}

			return this.root is null &&
				IsObjectClassReference(Name) &&
				this.TryParseClassInAdvance(Name, out ClassDef);
		}

		/// <summary>
		/// Parses the definition of an information object (X.681, §11): Either a
		/// definition using the syntax of the class, or a reference to another
		/// information object.
		/// </summary>
		/// <param name="Name">Name of information object.</param>
		/// <param name="ClassDef">Class of information object.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>Information object.</returns>
		private Asn1ClassInstance ParseObjectDefinition(string Name,
			Asn1ClassDefinition ClassDef, Asn1Tags? DefaultTags)
		{
			if (this.PeekNextToken() == "{")
				return this.ParseClassInstance(Name, ClassDef, DefaultTags);

			// Object defined by a reference to another object, an instantiation of a
			// parameterized object, or an object field of another object.

			// The objects referenced may not have been defined yet (forward references,
			// or objects defined in modules being parsed, due to circular imports). The
			// reference is resolved when needed.

			this.PeekNextToken();   // Moves to the start of the reference.

			int Pos = this.pos;
			int Row = this.row;
			int RowPos = this.rowPos;
			Dictionary<string, ParameterArgument> Arguments = this.arguments;

			this.SkipObjectDefinition();

			return new Asn1ClassInstance(Name, ClassDef, DefaultTags,
				() => this.ParseAt(Pos, Row, RowPos, Arguments,
				() => this.ParseObject(ClassDef, DefaultTags)), this);
		}

		/// <summary>
		/// Parses a reference to an information object, and returns the information
		/// object referenced (X.681, §11.3): Either a reference to an information
		/// object, an instantiation of a parameterized information object, or an
		/// information object defined using the syntax of its class.
		/// </summary>
		/// <param name="ClassDef">Class of information object, if known.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>Information object, or null if not found.</returns>
		internal Asn1ClassInstance ParseObject(Asn1ClassDefinition ClassDef, Asn1Tags? DefaultTags)
		{
			if (this.PeekNextToken() == "{")
			{
				if (ClassDef is null)
					throw this.SyntaxError("Class of information object not known.");

				return this.ParseClassInstance("unnamed" + (++this.unnamedIndex).ToString(),
					ClassDef, DefaultTags);
			}

			string s = this.ParseIdentifier();
			Asn1ClassInstance Instance = this.ResolveObjectReference(s, ClassDef, DefaultTags);

			Instance = this.ParseObjectFields(Instance, s, out string Field);

			if (!(Field is null))
				Instance = this.GetObjectField(Instance, Field);

			return Instance;
		}

		/// <summary>
		/// Checks if an information object defined inline, or by instantiating a
		/// parameterized information object, follows.
		/// </summary>
		/// <returns>If an information object definition follows.</returns>
		internal bool IsObjectDefinitionNext()
		{
			string s = this.PeekNextToken();

			if (s == "{")
				return true;

			if (!IsFieldIdentifier(s) || this.PeekNextToken(s.Length) != "{")
				return false;

			if (!(this.arguments is null) && this.arguments.ContainsKey(s))
				return false;

			return this.TryGetParameterizedType(s, out ParameterizedType Parameterized) &&
				Parameterized.Kind == DefinitionKind.Object;
		}

		/// <summary>
		/// Resolves a reference to an information object. The reference may be a dummy
		/// reference of a parameterized definition, or refer to a parameterized
		/// information object, in which case actual parameters follow.
		/// </summary>
		/// <param name="Identifier">Identifier of information object.</param>
		/// <param name="ClassDef">Class of information object, if known.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>Information object, or null if not found.</returns>
		private Asn1ClassInstance ResolveObjectReference(string Identifier,
			Asn1ClassDefinition ClassDef, Asn1Tags? DefaultTags)
		{
			if (!(this.arguments is null) &&
				this.arguments.TryGetValue(Identifier, out ParameterArgument Argument) &&
				Argument.Kind == ParameterKind.Object)
			{
				return Argument.ResolveObject();   // Actual parameter
			}

			if (!(this.dummyReferences is null) && this.dummyReferences.ContainsKey(Identifier))
			{
				this.dummyReferenced = true;
				return null;
			}

			if (this.PeekNextToken() == "{" &&
				this.TryGetParameterizedType(Identifier, out ParameterizedType Parameterized) &&
				Parameterized.Kind == DefinitionKind.Object)
			{
				return this.InstantiateObject("unnamed" + (++this.unnamedIndex).ToString(),
					Parameterized, ClassDef, DefaultTags);
			}

			return this.TryGetObject(Identifier);
		}

		/// <summary>
		/// Parses references to fields of information objects: object.&amp;field1.&amp;field2...
		/// All fields, except the last, must be information object fields.
		/// </summary>
		/// <param name="Instance">Information object, if found.</param>
		/// <param name="Identifier">Identifier of information object.</param>
		/// <param name="Field">Name of last field, or null if no field references
		/// are found.</param>
		/// <returns>Information object containing the last field.</returns>
		private Asn1ClassInstance ParseObjectFields(Asn1ClassInstance Instance,
			string Identifier, out string Field)
		{
			Field = null;

			while (this.PeekNextToken() == ".")
			{
				if (!(Field is null))
				{
					Instance = this.GetObjectField(Instance, Field);
					if (Instance is null && this.dummyReferences is null)
						throw this.SyntaxError("Information object not found: " + Identifier + ".&" + Field);
				}

				this.pos++;
				this.AssertNextToken("&");
				Field = this.ParseIdentifier();
			}

			return Instance;
		}

		/// <summary>
		/// Gets the information object of an object field of an information object,
		/// either referenced, or defined inline.
		/// </summary>
		/// <param name="Instance">Information object.</param>
		/// <param name="Field">Name of field.</param>
		/// <returns>Information object, or null if not found.</returns>
		private Asn1ClassInstance GetObjectField(Asn1ClassInstance Instance, string Field)
		{
			if (Instance?.Properties is null ||
				!Instance.Properties.TryGetValue(Field, out Asn1Node Node) ||
				!(Node is Asn1PropertyValue PropertyValue))
			{
				return null;
			}

			if (PropertyValue.Value is Asn1ValueReference Reference)
				return Reference.Document.TryGetObject(Reference.Identifier);
			else if (PropertyValue.Value is Asn1ClassInstanceValue InstanceValue)
				return InstanceValue.Instance;
			else
				return null;
		}

		/// <summary>
		/// Tries to get an information object, given its name. Information objects
		/// defined in modules being parsed (circular imports) are also considered.
		/// </summary>
		/// <param name="Name">Name of information object.</param>
		/// <returns>Information object, or null if not found.</returns>
		private Asn1ClassInstance TryGetObject(string Name)
		{
			if (this.TryGetNamedNode(Name, out Asn1ClassInstance Instance) && !Instance.Template)
				return Instance;

			if (!(this.pendingImports is null) &&
				this.pendingImports.TryGetValue(Name, out Asn1Document Doc) &&
				Doc.TryGetNamedNode(Name, out Instance) && !Instance.Template)
			{
				return Instance;
			}

			return null;
		}

		/// <summary>
		/// Instantiates a parameterized information object (X.683, §9), using the actual
		/// parameters that follow the reference.
		/// </summary>
		/// <param name="Name">Name of resulting information object.</param>
		/// <param name="Parameterized">Parameterized information object.</param>
		/// <param name="ClassDef">Class of information object, if known.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>Information object.</returns>
		private Asn1ClassInstance InstantiateObject(string Name, ParameterizedType Parameterized,
			Asn1ClassDefinition ClassDef, Asn1Tags? DefaultTags)
		{
			Dictionary<string, ParameterArgument> Arguments = this.ParseActualParameters(
				Parameterized, DefaultTags);
			Asn1Document Document = Parameterized.Document;

			if (Document.TryGetClass(Parameterized.ClassName, out Asn1ClassDefinition ClassDef2))
				ClassDef = ClassDef2;

			// Objects referenced by the actual parameters may not have been defined yet
			// (forward references, or objects defined in modules being parsed, due to
			// circular imports). The object is therefore instantiated when needed. The
			// information object is defined in the current document.

			return new Asn1ClassInstance(Name, ClassDef, DefaultTags,
				() => Document.ParseAt(Parameterized.Pos, Parameterized.Row,
				Parameterized.RowPos, Arguments, () => Document.ParseObjectDefinition(Name,
				ClassDef, Parameterized.DefaultTags)), this);
		}

		/// <summary>
		/// Instantiates a parameterized class (X.683, §9), using the actual parameters
		/// that follow the reference.
		/// </summary>
		/// <param name="Name">Name of resulting class.</param>
		/// <param name="Parameterized">Parameterized class.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>Class definition.</returns>
		private Asn1ClassDefinition InstantiateClass(string Name, ParameterizedType Parameterized,
			Asn1Tags? DefaultTags)
		{
			Dictionary<string, ParameterArgument> Arguments = this.ParseActualParameters(
				Parameterized, DefaultTags);
			Asn1Document Document = Parameterized.Document;

			return Document.ParseAt(Parameterized.Pos, Parameterized.Row,
				Parameterized.RowPos, Arguments, () => Document.ParseClassDefinition(Name,
				Parameterized.DefaultTags, this));
		}

		/// <summary>
		/// Parses the definition of an information object class (X.681, §9):
		/// CLASS { FieldSpec, ... } [WITH SYNTAX { ... }]
		/// </summary>
		/// <param name="Name">Name of class.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <param name="Document">Document in which the class is defined.</param>
		/// <returns>Class definition.</returns>
		private Asn1ClassDefinition ParseClassDefinition(string Name, Asn1Tags? DefaultTags,
			Asn1Document Document)
		{
			this.AssertNextToken("CLASS");

			this.ParsePropertyDefinitions(DefaultTags,
				out Asn1TypeDeclaration[] Types,
				out Asn1PropertyDefinition[] Properties);

			Asn1ClassDefinition ClassDef = new Asn1ClassDefinition(Name,
				Types, DefaultTags, Properties, Document);

			if (this.PeekNextToken() == "WITH")
			{
				this.pos += 4;
				this.AssertNextToken("SYNTAX");

				ClassDef.Syntax = this.ParseSyntaxElements("{", "}", true, ClassDef);
			}

			return ClassDef;
		}

		/// <summary>
		/// Instantiates a parameterized information object set (X.683, §9), using the
		/// actual parameters that follow the reference.
		/// </summary>
		/// <param name="Parameterized">Parameterized information object set.</param>
		/// <param name="ClassDef">Class of information objects, if known.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <param name="Extensible">If the information object set is extensible.</param>
		/// <returns>Elements of information object set.</returns>
		private Asn1ClassInstanceElement[] InstantiateObjectSet(ParameterizedType Parameterized,
			Asn1ClassDefinition ClassDef, Asn1Tags? DefaultTags, out bool Extensible)
		{
			Dictionary<string, ParameterArgument> Arguments = this.ParseActualParameters(
				Parameterized, DefaultTags);
			Asn1Document Document = Parameterized.Document;
			bool Result = false;

			if (Document.TryGetClass(Parameterized.ClassName, out Asn1ClassDefinition ClassDef2))
				ClassDef = ClassDef2;

			Asn1ClassInstanceElement[] Elements = Document.ParseAt(Parameterized.Pos,
				Parameterized.Row, Parameterized.RowPos, Arguments, () =>
				{
					Asn1ClassInstanceElement[] Elements2 = Document.ParseObjectSet(ClassDef,
						Parameterized.DefaultTags, out bool Extensible2);

					Result = Extensible2;
					return Elements2;
				});

			Extensible = Result;

			return this.ImportInstances(Elements);
		}

		/// <summary>
		/// Information objects defined inline in information object sets in other
		/// documents (when instantiating parameterized definitions) are defined in the
		/// current document, as they are exported with it.
		/// </summary>
		/// <param name="Elements">Elements of information object set.</param>
		/// <returns>Elements, defined in the current document.</returns>
		private Asn1ClassInstanceElement[] ImportInstances(Asn1ClassInstanceElement[] Elements)
		{
			int i, c = Elements.Length;

			for (i = 0; i < c; i++)
			{
				if (Elements[i] is Asn1ClassInstance Instance && Instance.Document != this)
				{
					Elements[i] = this.CopyInstance("unnamed" + (++this.unnamedIndex).ToString(),
						Instance.Class, Instance.Tags, Instance);
				}
			}

			return Elements;
		}

		/// <summary>
		/// Creates an information object in the current document, with the same field
		/// settings as another information object.
		/// </summary>
		/// <param name="Name">Name of new information object.</param>
		/// <param name="ClassDef">Class of information object.</param>
		/// <param name="Tags">How tags are encoded by default.</param>
		/// <param name="Instance">Information object whose field settings are used.</param>
		/// <returns>New information object.</returns>
		private Asn1ClassInstance CopyInstance(string Name, Asn1ClassDefinition ClassDef,
			Asn1Tags? Tags, Asn1ClassInstance Instance)
		{
			return new Asn1ClassInstance(Name, ClassDef, Tags, () => Instance, this);
		}

		/// <summary>
		/// Parses an information object set (X.681, §12): { ObjectSetSpec }, or a
		/// reference to an information object set.
		/// </summary>
		/// <param name="ClassDef">Class of information objects, if known.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <param name="Extensible">If the information object set is extensible.</param>
		/// <returns>Elements of information object set.</returns>
		private Asn1ClassInstanceElement[] ParseObjectSet(Asn1ClassDefinition ClassDef,
			Asn1Tags? DefaultTags, out bool Extensible)
		{
			if (this.PeekNextToken() == "{")
				return this.ParseClassInstanceSet(ClassDef, DefaultTags, out Extensible);

			ChunkedList<Asn1ClassInstanceElement> Items = new ChunkedList<Asn1ClassInstanceElement>();

			Extensible = false;
			this.ParseObjectSetElements(Items, ClassDef, DefaultTags, ref Extensible);

			return Items.ToArray();
		}

		/// <summary>
		/// Parses elements of an information object set (X.681, §12.10): An information
		/// object, a reference to an information object or information object set, an
		/// instantiation of a parameterized information object or information object
		/// set, or information objects or object sets referenced by fields in other
		/// information objects.
		/// </summary>
		/// <param name="Items">Elements found are added to this list.</param>
		/// <param name="ClassDef">Class of information objects, if known.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <param name="Extensible">If the information object set is extensible.</param>
		private void ParseObjectSetElements(ChunkedList<Asn1ClassInstanceElement> Items,
			Asn1ClassDefinition ClassDef, Asn1Tags? DefaultTags, ref bool Extensible)
		{
			string s = this.PeekNextToken();

			if (s == "{")
			{
				if (ClassDef is null)
					throw this.SyntaxError("Class instance reference expected.");

				string Name = "unnamed" + (++this.unnamedIndex).ToString();
				Items.Add(this.ParseClassInstance(Name, ClassDef, DefaultTags));
				return;
			}

			if (!IsIdentifier(s))
				throw this.SyntaxError("Expected identifier or class instance: " + s);

			this.pos += s.Length;

			if (!(this.arguments is null) &&
				this.arguments.TryGetValue(s, out ParameterArgument Argument) &&
				(Argument.Kind == ParameterKind.ObjectSet ||
				(Argument.Kind == ParameterKind.Object && this.PeekNextToken() != ".")))
			{
				if (Argument.Kind == ParameterKind.ObjectSet)
				{
					// Actual parameter

					Items.AddRange(this.ImportInstances(Argument.ParseObjectSet(
						out bool Extensible2)));

					if (Extensible2)
						Extensible = true;
				}
				else
				{
					Asn1ClassInstance Instance = Argument.ResolveObject() ??
						throw this.SyntaxError("Information object not found: " + s);

					if (Instance.Document.TryGetObject(Instance.Name) == Instance)
						Items.Add(new Asn1ClassInstanceReference(Instance.Name, Instance.Document));
					else
						Items.AddRange(this.ImportInstances(new Asn1ClassInstanceElement[] { Instance }));
				}

				return;
			}

			if (this.PeekNextToken() == "." &&
				this.PeekNextToken(1) != "&" &&
				this.TryGetDocumentByModuleName(s, out Asn1Document ModuleDocument))
			{
				// External reference to an information object set, or information object,
				// defined in another module: Module.reference

				this.pos++;
				Items.Add(new Asn1ClassInstanceReference(this.ParseIdentifier(), ModuleDocument));
				return;
			}

			if (this.PeekNextToken() == ".")
			{
				// ObjectSetFromObjects (X.681, §15): object.&field

				Asn1ClassInstance Instance = this.ResolveObjectReference(s, null, DefaultTags);
				Instance = this.ParseObjectFields(Instance, s, out string Field);

				if (Instance?.Properties is null)
				{
					if (!(this.dummyReferences is null))
						return;   // Definition of parameterized type.

					if (Instance is null && char.IsLower(Field[0]))
					{
						// Object field of an information object defined later in the
						// module (forward reference). The information object in the field
						// is resolved when needed.

						Items.Add(new Asn1ClassInstance("unnamed" + (++this.unnamedIndex).ToString(),
							ClassDef, DefaultTags, () => this.GetObjectField(this.TryGetObject(s), Field),
							this));
						return;
					}

					throw this.SyntaxError("Information object not found: " + s);
				}

				if (!Instance.Properties.TryGetValue(Field, out Asn1Node Node) ||
					!(Node is Asn1PropertyValue PropertyValue))
				{
					return;   // Optional field not set.
				}

				if (PropertyValue.Value is Asn1ClassInstanceValue InstanceValue)
				{
					// Information object defined inline, in an object field.

					Items.Add(this.CopyInstance("unnamed" + (++this.unnamedIndex).ToString(),
						InstanceValue.Instance.Class, InstanceValue.Instance.Tags,
						InstanceValue.Instance));
					return;
				}

				if (PropertyValue.Value is Asn1ClassSetValue SetValue)
				{
					foreach (Asn1ClassInstanceElement Element in SetValue.Elements)
					{
						if (Element is Asn1ClassInstance Instance2)
							Items.Add(new Asn1ClassInstanceReference(Instance2.Name, Instance2.Document));
						else
							Items.Add(Element);
					}

					if (SetValue.Extensible)
						Extensible = true;
				}
				else if (PropertyValue.Value is Asn1ValueReference Reference)
					Items.Add(new Asn1ClassInstanceReference(Reference.Identifier, Reference.Document));
				else
					throw this.SyntaxError("Information object field expected: " + Field);

				return;
			}

			if (this.PeekNextToken() == "{" &&
				this.TryGetParameterizedType(s, out ParameterizedType Parameterized))
			{
				if (Parameterized.Kind == DefinitionKind.ObjectSet)
				{
					Items.AddRange(this.InstantiateObjectSet(Parameterized, ClassDef,
						DefaultTags, out bool Extensible2));

					if (Extensible2)
						Extensible = true;

					return;
				}
				else if (Parameterized.Kind == DefinitionKind.Object)
				{
					Items.Add(this.InstantiateObject("unnamed" + (++this.unnamedIndex).ToString(),
						Parameterized, ClassDef, DefaultTags));

					return;
				}
			}

			if (!(this.dummyReferences is null) && this.dummyReferences.ContainsKey(s))
				this.dummyReferenced = true;

			Items.Add(new Asn1ClassInstanceReference(s, this));
		}

		/// <summary>
		/// Parses a type defined by a type field of an information object (X.681, §15):
		/// object.&amp;Field
		/// </summary>
		/// <param name="Identifier">Identifier of information object.</param>
		/// <param name="Name">Name of type being parsed.</param>
		/// <param name="TypeDef">If the type is defined by a type definition.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>Type</returns>
		private Asn1Type ParseTypeFromObject(string Identifier, string Name, bool TypeDef,
			Asn1Tags? DefaultTags)
		{
			Asn1ClassInstance Instance = this.ResolveObjectReference(Identifier, null, DefaultTags);
			Instance = this.ParseObjectFields(Instance, Identifier, out string Field);

			if (Instance?.Properties is null)
			{
				if (!(this.dummyReferences is null))
					return new Asn1Any(this);   // Definition of parameterized type.

				throw this.SyntaxError("Information object not found: " + Identifier);
			}

			if (!Instance.Properties.TryGetValue(Field, out Asn1Node Node) ||
				!(Node is Model.Classes.Asn1PropertyTypeReference TypeReference))
			{
				throw this.SyntaxError("Type field " + Field + " not set in information object " +
					Identifier + ".");
			}

			if (TypeReference.Parser is null)
				throw this.SyntaxError("Type field " + Field + " cannot be referenced.");

			return TypeReference.Parser(Name, TypeDef);
		}

		#endregion

		/// <summary>
		/// Parses an object identifier value, as used to identify modules.
		/// </summary>
		/// <returns>Object identifier.</returns>
		private Asn1Oid ParseOid()
		{
			ChunkedList<Asn1Node> Values = new ChunkedList<Asn1Node>();
			string s;

			this.AssertNextToken("{");

			while ((s = this.PeekNextToken()) != "}")
			{
				// Components are numbers, value references or named numbers. Other
				// tokens (such as WITH, or the next imported identifier) indicate a
				// missing }.

				if (string.IsNullOrEmpty(s) || !(char.IsDigit(s[0]) || char.IsLower(s[0])))
					throw this.SyntaxError("} expected.");

				Values.Add(this.ParseValue());
			}

			this.pos++;

			return new Asn1Oid(Values.ToArray(), this);
		}

		/// <summary>
		/// Parses a type.
		/// </summary>
		/// <param name="Name">Name of type.</param>
		/// <param name="TypeDef">If the type is defined by a type definition.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <param name="PermitUndefinedType">If undefined types are permitted.</param>
		/// <param name="ValueSetField">If the type is the type of a value set field of a
		/// class (X.681, §9.7), whose default value is a value set.</param>
		/// <returns>Parsed type.</returns>
		internal Asn1Type ParseType(string Name, bool TypeDef, Asn1Tags? DefaultTags,
			bool PermitUndefinedType, bool ValueSetField = false)
		{
			Asn1Tags? Tags = DefaultTags;

			switch (this.PeekNextToken())
			{
				case "IMPLICIT":
					this.pos += 8;
					Tags = Asn1Tags.Implicit;
					break;

				case "EXPLICIT":
					this.pos += 8;
					Tags = Asn1Tags.Explicit;
					break;

				case "AUTOMATIC":
					this.pos += 9;
					Tags = Asn1Tags.Automatic;
					break;
			}

			string s2;
			Asn1Type Result = this.ParseDataType(Name, TypeDef, DefaultTags, PermitUndefinedType);
			Result.Tags = Tags;

			while (true)
			{
				s2 = this.PeekNextToken();

				switch (s2)
				{
					case "(":
						Asn1Restriction Restriction = this.ParseRestriction();

						if (Result.Restriction is null)
							Result.Restriction = Restriction;
						else
						{
							// Serial application of constraints (X.680, §49.3).

							Result.Restriction = new Asn1And(Result.Restriction, Restriction, this);
						}
						break;

					case "{":
						this.pos++;

						if (this.PeekNextToken() == "{")
						{
							this.AssertNextToken("{");
							s2 = this.ParseIdentifier();
							this.AssertNextToken("}");
							this.AssertNextToken("}");

							Result.ClassSetReference = s2;
						}
						else
						{
							ChunkedList<Asn1NamedValue> NamedOptions = new ChunkedList<Asn1NamedValue>();

							while (true)
							{
								s2 = this.NextToken();
								if (!IsFieldIdentifier(s2))
									throw this.SyntaxError("Value name expected.");

								if (this.PeekNextToken() == "(")
								{
									this.pos++;

									Asn1Value Value = this.ParseValue();

									if (this.instantiationDepth == 0)   // Named numbers of instantiated parameterized types already registered.
									{
										if (this.namedNodes.ContainsKey(s2))
											throw this.SyntaxError("Identifier already defined: " + s2);

										this.namedNodes[s2] = Value;
									}

									NamedOptions.Add(new Asn1NamedValue(s2, Value, Result, this));

									if (this.NextToken() != ")")
										throw this.SyntaxError(") expected");
								}
								else
									NamedOptions.Add(new Asn1NamedValue(s2, null, Result, this));

								s2 = this.NextToken();

								if (s2 == ",")
									continue;
								else if (s2 == "}")
								{
									Result.NamedOptions = NamedOptions.ToArray();
									break;
								}
								else
									throw this.SyntaxError("Unexpected token.");
							}
						}
						break;

					case "OPTIONAL":
						this.pos += 8;
						Result.SetOptional(true);
						break;

					case "PRESENT":
						this.pos += 7;
						Result.Present = true;
						break;

					case "ABSENT":
						this.pos += 6;
						Result.Absent = true;
						break;

					case "DEFAULT":
						this.pos += 7;
						Result.SetOptional(true);

						if (ValueSetField)
							Result.Default = this.ParseValueSet();
						else
							Result.Default = this.ParseValue();
						break;

					case "UNIQUE":
						this.pos += 6;
						Result.Unique = true;
						break;

					default:
						return Result;
				}
			}
		}

		/// <summary>
		/// Parses an INSTANCE OF type (X.681, Annex C). It is represented by its
		/// associated SEQUENCE type:
		///
		/// SEQUENCE { type-id CLASS.&amp;id, value [0] CLASS.&amp;Type }
		///
		/// The type of the value is identified by the type-id component (X.681, §C.7).
		///
		/// Note: The [UNIVERSAL 8] tag of the INSTANCE OF type is not used. Untagged
		/// and explicitly tagged INSTANCE OF types are encoded using the SEQUENCE tag.
		/// </summary>
		/// <param name="Name">Name of type.</param>
		/// <param name="TypeDef">If the type is defined by a type definition.</param>
		/// <returns>Associated SEQUENCE type.</returns>
		private Asn1Type ParseInstanceOf(string Name, bool TypeDef)
		{
			string ClassName = this.ParseIdentifier();

			if (!IsTypeIdentifier(ClassName))
				throw this.SyntaxError("Class name expected.");

			Asn1Node[] Nodes = new Asn1Node[]
			{
				new Asn1FieldDefinition("type-id", null,
					new Model.Types.Asn1PropertyTypeReference(ClassName, null, "id", null, this),
					this),
				new Asn1FieldDefinition("value", new Asn1Tag(TagClass.ContextSpecific, 0),
					new Model.Types.Asn1PropertyTypeReference(ClassName, null, "Type", "type-id", this),
					this)
			};

			return new Asn1Sequence(Name, TypeDef, Nodes, this);
		}

		/// <summary>
		/// Parses constraints following the element type of a SEQUENCE OF or SET OF
		/// type. Such constraints apply to the element type. Constraints applying to
		/// the SEQUENCE OF or SET OF type itself are placed between the SEQUENCE or
		/// SET keyword and the OF keyword (X.680, §49.5).
		/// </summary>
		/// <param name="ElementType">Element type.</param>
		private void ParseElementConstraints(Asn1Type ElementType)
		{
			while (this.PeekNextToken() == "(")
			{
				Asn1Restriction Restriction = this.ParseRestriction();

				if (ElementType.Restriction is null)
					ElementType.Restriction = Restriction;
				else
				{
					// Serial application of constraints (X.680, §49.3).

					ElementType.Restriction = new Asn1And(ElementType.Restriction, Restriction, this);
				}
			}
		}

		/// <summary>
		/// Checks if named bits can be represented by flags in an enumeration. This
		/// requires bit numbers to be integers between 0 and 63.
		/// </summary>
		/// <param name="NamedBits">Named bits.</param>
		/// <returns>If named bits can be represented by flags in an enumeration.</returns>
		private static bool CanRepresentAsFlags(Asn1Node[] NamedBits)
		{
			foreach (Asn1Node Node in NamedBits)
			{
				if (Node is Asn1NamedValue NamedValue &&
					(!(NamedValue.Value is Asn1IntegerValue Bit) ||
					Bit.Value < 0 || Bit.Value > 63))
				{
					return false;
				}
			}

			return true;
		}

		private Asn1Type ParseDataType(string Name, bool TypeDef, Asn1Tags? DefaultTags,
			bool PermitUndefinedType)
		{
			string s = this.NextToken();
			if (string.IsNullOrEmpty(s))
			{
				if (PermitUndefinedType)
					return new Asn1Any(this);
				else
					throw this.SyntaxError("Unexpected end of file.");
			}

			switch (s)
			{
				case "ANY":
					s = this.PeekNextToken();
					if (s != "DEFINED")
						return new Asn1Any(this);

					this.pos += 7;
					s = this.NextToken();
					if (s != "BY")
						throw this.SyntaxError("BY expected.");

					s = this.ParseIdentifier();
					return new Asn1Any(s, this);

				case "BIT":
					this.AssertNextToken("STRING");

					s = this.PeekNextToken();

					if (s == "{")
					{
						Asn1Node[] Nodes = this.ParseValues(true);

						if (CanRepresentAsFlags(Nodes))
						{
							return new Asn1Enumeration(Name, TypeDef, true,
								new Asn1BitString(this), Nodes, this);
						}
						else
						{
							// Named bits that cannot be represented by flags in an
							// enumeration: Represented as a bit string. Trailing zero
							// bits are removed when encoding values.

							return new Asn1BitString(this)
							{
								NamedBits = true
							};
						}
					}
					else
						return new Asn1BitString(this);

				case "BMPString":
					return new Asn1BmpString(this);

				case "BOOLEAN":
					return new Asn1Boolean(this);

				case "CHARACTER":
					this.AssertNextToken("STRING");
					return new Asn1UnrestrictedCharacterString(this);

				case "CHOICE":
					s = this.PeekNextToken();

					if (s == "{")
					{
						Asn1Node[] Nodes = this.ParseList(DefaultTags, false);
						return new Asn1Choice(Name, TypeDef, Nodes, this);
					}
					else
						throw this.SyntaxError("{ expected.");

				case "DATE":
					return new Asn1Date(this);

				case "DATE-TIME":
					return new Asn1DateTime(this);

				case "DURATION":
					return new Asn1Duration(this);

				case "ENUMERATED":
					s = this.PeekNextToken();

					if (s == "{")
					{
						Asn1Node[] Nodes = this.ParseValues(true);
						return new Asn1Enumeration(Name, TypeDef, false, null, Nodes, this);
					}
					else
						throw this.SyntaxError("{ expected.");

				case "GeneralizedTime":
					return new Asn1GeneralizedTime(this);

				case "GeneralString":
					return new Asn1GeneralString(this);

				case "GraphicString":
					return new Asn1GraphicString(this);

				case "IA5String":
					return new Asn1Ia5String(this);

				case "INTEGER":
					s = this.PeekNextToken();

					if (s == "{")
					{
						Asn1Node[] Nodes = this.ParseValues(true);
						return new Asn1Enumeration(Name, TypeDef, false,
							new Asn1Integer(this), Nodes, this);
					}
					else
						return new Asn1Integer(this);

				case "ISO646String":
					return new Asn1Iso646String(this);

				case "NULL":
					return new Asn1Null(this);

				case "NumericString":
					return new Asn1NumericString(this);

				case "OBJECT":
					this.AssertNextToken("IDENTIFIER");
					return new Asn1ObjectIdentifier(false, this);

				case "OCTET":
					this.AssertNextToken("STRING");
					return new Asn1OctetString(this);

				case "PrintableString":
					return new Asn1PrintableString(this);

				case "REAL":
					return new Asn1Real(this);

				case "RELATIVE":
					this.AssertNextToken("OID");
					return new Asn1ObjectIdentifier(true, this);

				case "RELATIVE-OID":
					return new Asn1ObjectIdentifier(true, this);

				case "SET":
					s = this.PeekNextToken();

					if (s == "{")
					{
						Asn1Node[] Nodes = this.ParseList(DefaultTags, false);
						SetExtensionAdditionsOptional(Nodes);
						return new Asn1Set(Name, TypeDef, Nodes, this);
					}
					else
					{
						Asn1SetOfValues Size = this.ParseSizeOf(s);
						this.SkipElementName();
						Asn1Type Type = this.ParseDataType(Name, false, DefaultTags, false);   // As for SEQUENCE OF: The element type is not the defined type.
						this.ParseElementConstraints(Type);

						Asn1SetOf SetOf = new Asn1SetOf(Size, Type, this);
						if (!(Size is null))
							SetOf.Restriction = new Asn1Size(Size, this);   // Checks the number of elements.

						return SetOf;
					}

				case "SEQUENCE":
					s = this.PeekNextToken();

					if (s == "{")
					{
						Asn1Node[] Nodes = this.ParseList(DefaultTags, false);
						SetExtensionAdditionsOptional(Nodes);
						return new Asn1Sequence(Name, TypeDef, Nodes, this);
					}
					else
					{
						Asn1SetOfValues Size = this.ParseSizeOf(s);
						this.SkipElementName();
						Asn1Type Type = this.ParseDataType(Name, false, DefaultTags, false);
						this.ParseElementConstraints(Type);

						Asn1SequenceOf SequenceOf = new Asn1SequenceOf(Name, TypeDef, Size, Type, this);
						if (!(Size is null))
							SequenceOf.Restriction = new Asn1Size(Size, this);   // Checks the number of elements.

						return SequenceOf;
					}

				case "T61String":
					return new Asn1T61String(this);

				case "TeletexString":
					return new Asn1TeletexString(this);

				case "TIME-OF-DAY":
					return new Asn1TimeOfDay(this);

				case "UniversalString":
					return new Asn1UniversalString(this);

				case "UTCTime":
					return new Asn1UtcTime(this);

				case "UTF8String":
					return new Asn1Utf8String(this);

				case "VideotexString":
					return new Asn1VideotexString(this);

				case "VisibleString":
					return new Asn1VisibleString(this);

				case "&":
					s = this.ParseIdentifier();
					return new Asn1TypeDeclaration(s, this);

				case "COMPONENTS":
					this.AssertNextToken("OF");
					s = this.ParseIdentifier();
					return new Asn1ComponentsOf(s, this);

				case "INSTANCE":
					this.AssertNextToken("OF");
					return this.ParseInstanceOf(Name, TypeDef);

				case "ObjectDescriptor":
				case "EXTERNAL":
					return this.GetPredefinedType(s);

				case "EMBEDDED":
				case "OID-IRI":
					throw this.SyntaxError("Token not implemented: " + s);

				default:
					if (char.IsUpper(s[0]))
					{
						if (this.PeekNextToken() == ".")
						{
							// ObjectClassFieldType (X.681, §14): Class.&field1.&field2...

							string ClassName = s;

							this.pos++;
							this.AssertNextToken("&");

							string PropertyName = this.ParseIdentifier();
							string ClassSet = null;
							string LookupKey = null;
							Asn1ClassDefinition FieldClass = null;
							bool ClassKnown;

							if (!(this.arguments is null) &&
								this.arguments.TryGetValue(s, out ParameterArgument ClassArgument) &&
								ClassArgument.Kind == ParameterKind.Type)
							{
								// Class provided as actual parameter (X.683, §8.3).

								ClassKnown = ClassArgument.TryGetClass(out FieldClass);
								if (ClassKnown)
									ClassName = FieldClass.Name;
							}
							else
							{
								if (!(this.dummyReferences is null) && this.dummyReferences.ContainsKey(s))
									this.dummyReferenced = true;

								ClassKnown = this.TryGetClass(s, out FieldClass);
							}

							while (this.PeekNextToken() == ".")
							{
								// Field chain: All fields, except the last, are object
								// fields or object set fields (X.681, §9.14).

								if (ClassKnown &&
									FieldClass.TryGetProperty(PropertyName, out Asn1PropertyDefinition Property) &&
									((Property.Type is Asn1TypeReference TypeReference &&
									TypeReference.Document.TryGetClass(TypeReference.Identifier, out FieldClass)) ||
									(Property.IsObjectSetField(out FieldClass) && !(FieldClass is null))))
								{
									ClassName = FieldClass.Name;
								}
								else
								{
									ClassKnown = false;
									FieldClass = null;
								}

								this.pos++;
								this.AssertNextToken("&");
								PropertyName = this.ParseIdentifier();
							}

							if (this.PeekNextToken() == "(")
							{
								if (this.PeekNextToken(1) == "{")
								{
									// Table constraint (X.682, §10): ({ObjectSet}) or
									// ({ObjectSet}{@component})

									int PosBak = this.pos;
									int RowBak = this.row;
									int RowPosBak = this.rowPos;

									this.AssertNextToken("(");
									this.AssertNextToken("{");

									if (IsIdentifier(this.PeekNextToken()) &&
										this.PeekNextToken(this.PeekNextToken().Length) == "}")
									{
										ClassSet = this.ParseIdentifier();
										this.AssertNextToken("}");

										if (this.PeekNextToken() == "{")
										{
											this.AssertNextToken("{");
											this.AssertNextToken("@");

											if (this.PeekNextToken() == ".")
												this.pos++;

											LookupKey = this.ParseIdentifier();

											while (this.PeekNextToken() == ".")
											{
												this.pos++;
												LookupKey += "." + this.ParseIdentifier();
											}

											this.AssertNextToken("}");
										}

										this.AssertNextToken(")");
									}
									else
									{
										// Object set defined inline. The constraint does
										// not affect how values are encoded (open types
										// are encoded as-is).

										this.pos = PosBak;
										this.row = RowBak;
										this.rowPos = RowPosBak;
										this.SkipParenthesis();
									}
								}
								else if (char.IsUpper(PropertyName[0]))
								{
									// Type constraints on open types (X.680, §51.8) do
									// not affect how values are encoded.

									this.SkipParenthesis();
								}
							}

							return new Model.Types.Asn1PropertyTypeReference(ClassName,
								ClassSet, PropertyName, LookupKey, this)
							{
								Class = ClassKnown ? FieldClass : null
							};
						}
						else
						{
							if (!(this.arguments is null) &&
								this.arguments.TryGetValue(s, out ParameterArgument Argument) &&
								Argument.Kind == ParameterKind.Type)
							{
								// Actual parameter. Tags applied to dummy references are
								// explicit (X.680, §31.2.7).

								Asn1Type ActualType = Argument.ParseType(Name, TypeDef);
								ActualType.DummyReference = true;

								return ActualType;
							}

							if (!(this.dummyReferences is null) && this.dummyReferences.ContainsKey(s))
								this.dummyReferenced = true;

							if (this.PeekNextToken() == "{" &&
								this.TryGetParameterizedType(s, out ParameterizedType Parameterized) &&
								Parameterized.Kind == DefinitionKind.Type)
							{
								return this.ParseParameterizedTypeReference(s, Parameterized,
									Name, TypeDef, DefaultTags);
							}

							if (this.TryGetNamedNode(s, out Asn1ClassDefinition ClassDef))
								this.CheckPredefinedClass(ClassDef);

							return new Asn1TypeReference(s, this);
						}
					}
					else if (this.PeekNextToken() == "." && IsIdentifier(s))
						return this.ParseTypeFromObject(s, Name, TypeDef, DefaultTags);
					else if (PermitUndefinedType)
					{
						this.pos -= s.Length;
						return new Asn1Any(this);
					}
					else
						throw this.SyntaxError("Type name expected: " + s);
			}
		}

		/// <summary>
		/// Skips the identifier of the element type of a SEQUENCE OF or SET OF type, if
		/// present (X.680, §25.1 and §27.1: SEQUENCE OF NamedType). The identifier does
		/// not affect how values are encoded.
		/// </summary>
		private void SkipElementName()
		{
			string s = this.PeekNextToken();

			if (IsFieldIdentifier(s) && this.PeekNextToken(s.Length) != ".")
				this.pos += s.Length;
		}

		private Asn1SetOfValues ParseSizeOf(string s)
		{
			Asn1SetOfValues Size = null;
			bool InParenthesis;
			bool ParsingProperties = true;

			if (s == "(")
			{
				this.pos++;
				InParenthesis = true;
			}
			else
				InParenthesis = false;

			while (ParsingProperties)
			{
				s = this.PeekNextToken();

				switch (s)
				{
					case "SIZE":
						if (!(Size is null))
							throw this.SyntaxError("SIZE already specified.");

						this.pos += 4;
						Size = this.ParseSet();
						break;

					case ")":
						if (InParenthesis)
						{
							this.pos++;
							ParsingProperties = false;
						}
						else
							throw this.SyntaxError("Unexpected ).");

						break;

					case "OF":
						if (InParenthesis)
							throw this.SyntaxError(") expected.");
						else
							ParsingProperties = false;
						break;

					default:
						throw this.SyntaxError("Unexpected token.");
				}
			}

			this.AssertNextToken("OF");

			return Size;
		}

		private void ParsePropertyDefinitions(Asn1Tags? DefaultTags,
			out Asn1TypeDeclaration[] TypeDeclarations,
			out Asn1PropertyDefinition[] PropertyDeclarations)
		{
			Asn1Node[] Fields = this.ParseList(DefaultTags, false);
			ChunkedList<Asn1TypeDeclaration> Types = new ChunkedList<Asn1TypeDeclaration>();
			ChunkedList<Asn1PropertyDefinition> Properties = new ChunkedList<Asn1PropertyDefinition>();

			foreach (Asn1Node Field in Fields)
			{
				if (Field is Asn1TypeDeclaration TypeDef)
					Types.Add(TypeDef);
				else if (Field is Asn1PropertyDefinition PropertyDef)
					Properties.Add(PropertyDef);
				else
					throw this.SyntaxError("Expected field or type declaration.");
			}

			TypeDeclarations = Types.ToArray();
			PropertyDeclarations = Properties.ToArray();
		}

		private Dictionary<string, Asn1Node> ParsePropertyValues(Asn1Tags? DefaultTags)
		{
			Asn1Node[] Fields = this.ParseList(DefaultTags, true);
			int i, c = Fields.Length;
			Dictionary<string, Asn1Node> Properties = new Dictionary<string, Asn1Node>();

			for (i = 0; i < c; i++)
			{
				if (Fields[i] is Asn1PropertyValue PropertyValue)
					Properties[PropertyValue.Name] = PropertyValue;
				else if (Fields[i] is Model.Classes.Asn1PropertyTypeReference PropertyTypeReference)
					Properties[PropertyTypeReference.Name] = PropertyTypeReference;
				else
					throw this.SyntaxError("Invalid class instance property value.");
			}

			return Properties;
		}

		private Asn1ClassInstance ParseClassInstance(string Name,
			Asn1ClassDefinition ClassDef, Asn1Tags? DefaultTags)
		{
			Dictionary<string, Asn1Node> Properties;

			if (ClassDef.HasSyntax)
			{
				Properties = new Dictionary<string, Asn1Node>();

				foreach (Asn1SyntaxNode SyntaxNode in ClassDef.Syntax)
				{
					if (!SyntaxNode.MatchesNext(this, Properties, DefaultTags))
						throw SyntaxNode.GetException(this);
				}
			}
			else
			{
				Asn1ClassDefinition Bak = this.instanceClass;

				this.instanceClass = ClassDef;
				Properties = this.ParsePropertyValues(DefaultTags);
				this.instanceClass = Bak;
			}

			foreach (Asn1TypeDeclaration TypeDeclaration in ClassDef.TypeDeclarations)
			{
				if (Properties.TryGetValue(TypeDeclaration.Name, out Asn1Node Value) &&
					Value is Asn1PropertyValue Asn1PropertyValue &&
					Asn1PropertyValue.Value is Asn1TypeValue TypeValue)
				{
					Asn1PropertyValue.Type = TypeValue.Type;   // TODO: Clone & set Parent
				}
			}

			foreach (Asn1PropertyDefinition PropertyDefinition in ClassDef.Properties)
			{
				if (Properties.TryGetValue(PropertyDefinition.Name, out Asn1Node Value))
				{
					if (Value is Asn1PropertyValue Asn1PropertyValue)
						Asn1PropertyValue.Type = PropertyDefinition.Type;   // TODO: Clone & set Parent
					else if (Value is Asn1PropertyValueReference Asn1PropertyValueReference)
						Asn1PropertyValueReference.Type = PropertyDefinition.Type;   // TODO: Clone & set Parent
				}
			}

			foreach (Asn1Node Value in Properties.Values)
			{
				if (Value is Asn1PropertyValue PropertyValue)
				{
					if (PropertyValue.Type is null)
						throw this.SyntaxError("Property not defined: " + PropertyValue.Name);
				}
				else if (Value is Asn1PropertyValueReference PropertyValueReference)
				{
					if (PropertyValueReference.Type is null)
						throw this.SyntaxError("Property not defined: " + PropertyValueReference.Name);
				}
			}

			return new Asn1ClassInstance(Name, ClassDef, DefaultTags, Properties, this);
		}

		private Asn1ClassInstanceElement[] ParseClassInstanceSet(
			Asn1ClassDefinition ClassDef, Asn1Tags? DefaultTags, out bool Extensible)
		{
			this.AssertNextToken("{");

			ChunkedList<Asn1ClassInstanceElement> Items = new ChunkedList<Asn1ClassInstanceElement>();
			string s = this.PeekNextToken();

			Extensible = false;

			while (s != "}")
			{
				if (s == "...")
				{
					this.pos += 3;
					Extensible = true;
				}
				else
				{
					ChunkedList<Asn1ClassInstanceElement> Elements = new ChunkedList<Asn1ClassInstanceElement>();
					this.ParseObjectSetElements(Elements, ClassDef, DefaultTags, ref Extensible);

					if (this.PeekNextToken() == "EXCEPT")
					{
						// Exclusion (X.680, §50.4)

						ChunkedList<Asn1ClassInstanceElement> Excluded = new ChunkedList<Asn1ClassInstanceElement>();
						bool Extensible2 = false;

						this.pos += 6;
						this.ParseObjectSetElements(Excluded, ClassDef, DefaultTags, ref Extensible2);

						Items.Add(new Asn1ClassInstanceExclusion(Elements.ToArray(),
							Excluded.ToArray(), this));
					}
					else
						Items.AddRange(Elements);
				}

				s = this.PeekNextToken();
				if (s == "," || s == "|" || s == "UNION")
				{
					this.pos += s.Length;
					s = this.PeekNextToken();
					if (s == "}")
						throw this.SyntaxError("Expected identifier.");
				}
				else if (s != "}")
					throw this.SyntaxError(", or | or } expected.");
			}

			this.AssertNextToken("}");

			return Items.ToArray();
		}

		/// <summary>
		/// Parses the value of an object set field in a class instance: Either a set of
		/// class instances, or a reference to a set of class instances.
		/// </summary>
		/// <param name="Class">Class of instances in set, if known.</param>
		/// <returns>Set of class instances.</returns>
		internal Asn1ClassSetValue ParseClassSetValue(Asn1ClassDefinition Class)
		{
			Asn1ClassInstanceElement[] Elements;
			bool Extensible;

			Elements = this.ParseObjectSet(Class, Class?.Tags, out Extensible);

			return new Asn1ClassSetValue(Elements, Extensible, this);
		}

		/// <summary>
		/// Parses a set of values: { Value1 | Value2 | ... }
		/// </summary>
		/// <returns>Values in set.</returns>
		internal Asn1Array ParseValueSet()
		{
			this.AssertNextToken("{");

			ChunkedList<Asn1Value> Values = new ChunkedList<Asn1Value>();
			string s = this.PeekNextToken();

			while (s != "}")
			{
				if (s == "...")
					this.pos += 3;   // Extension marker
				else
				{
					Values.Add(this.ParseValue());

					if (this.PeekNextToken() == "..")
						throw this.SyntaxError("Value ranges in value sets not supported.");
				}

				s = this.PeekNextToken();

				if (s == "," || s == "|" || s == "UNION")
				{
					this.pos += s.Length;
					s = this.PeekNextToken();
				}
				else if (s != "}")
					throw this.SyntaxError(", or | or } expected.");
			}

			this.pos++;

			return new Asn1Array(Values.ToArray(), this);
		}

		private Asn1Node[] ParseList(Asn1Tags? DefaultTags, bool ClassInstance)
		{
			this.AssertNextToken("{");

			if (this.PeekNextToken() == "}")
			{
				this.pos++;
				return Array.Empty<Asn1Node>();
			}

			ChunkedList<Asn1Node> Items = new ChunkedList<Asn1Node>();

			while (true)
			{
				if (this.PeekNextToken() == "[[")
					this.ParseExtensionAdditionGroup(Items, DefaultTags, ClassInstance);
				else
					Items.Add(this.ParseStatement(DefaultTags, ClassInstance, false));

				switch (this.PeekNextToken())
				{
					case ",":
						this.pos++;
						continue;

					case "}":
						this.pos++;
						return Items.ToArray();

					default:
						throw this.SyntaxError(", or } expected.");
				}
			}
		}

		/// <summary>
		/// Parses an extension addition group: [[ [Version:] Components ]]. The components
		/// are added to the list of components of the enclosing type, as they are encoded
		/// as components of the enclosing type, when using BER, CER or DER.
		/// </summary>
		/// <param name="Items">Components of enclosing type.</param>
		/// <param name="DefaultTags">Default tags.</param>
		/// <param name="ClassInstance">If parsing a class instance.</param>
		private void ParseExtensionAdditionGroup(ChunkedList<Asn1Node> Items,
			Asn1Tags? DefaultTags, bool ClassInstance)
		{
			this.AssertNextToken("[[");

			string s = this.PeekNextToken();

			if (!string.IsNullOrEmpty(s) && char.IsDigit(s[0]) &&
				this.PeekNextToken(s.Length) == ":")
			{
				this.pos += s.Length;   // Version number
				this.AssertNextToken(":");
			}

			while (true)
			{
				Items.Add(this.ParseStatement(DefaultTags, ClassInstance, false));

				switch (this.NextToken())
				{
					case ",":
						continue;

					case "]]":
						return;

					default:
						throw this.SyntaxError(", or ]] expected.");
				}
			}
		}

		/// <summary>
		/// Extension additions are absent in values encoded using earlier versions of a
		/// type, and are therefore optional when decoding.
		/// </summary>
		/// <param name="Nodes">Components of SEQUENCE or SET type.</param>
		private static void SetExtensionAdditionsOptional(Asn1Node[] Nodes)
		{
			bool Addition = false;

			foreach (Asn1Node Node in Nodes)
			{
				if (Node is Asn1Extension)
					Addition = !Addition;   // A second extension marker ends the extension additions.
				else if (Addition &&
					Node is Asn1FieldDefinition Field &&
					!(Field.Type.Optional ?? false))
				{
					Field.Type.SetOptional(true);
				}
			}
		}

		private Asn1Node[] ParseValues(bool RequireDelimiters)
		{
			this.AssertNextToken("{");

			ChunkedList<Asn1Node> Items = new ChunkedList<Asn1Node>();

			while (true)
			{
				Items.Add(this.ParseValue());

				switch (this.PeekNextToken())
				{
					case ",":
						this.pos++;
						continue;

					case "}":
						this.pos++;
						return Items.ToArray();

					case "(":
						this.pos++;
						Asn1Value Value = this.ParseValue();
						this.AssertNextToken(")");

						int LastIndex = Items.Count - 1;

						if (Items[LastIndex] is Asn1ValueReference Ref)
							Items[LastIndex] = new Asn1NamedValue(Ref.Identifier, Value, null, this);
						else
							throw this.SyntaxError("Invalid value reference.");
						break;

					default:
						if (RequireDelimiters)
							throw this.SyntaxError(", or } expected.");
						break;
				}
			}
		}

		internal Asn1Value ParseValue()
		{
			return this.ParseValue(true);
		}

		private Asn1Value ParseValue(bool AllowNamed)
		{
			string s = this.PeekNextToken();
			if (string.IsNullOrEmpty(s))
				throw this.SyntaxError("Expected value.");

			switch (s)
			{
				case "FALSE":
					this.pos += 5;
					return new Asn1BooleanValue(false, this);

				case "MAX":
					this.pos += 3;
					return new Asn1Max(this);

				case "MIN":
					this.pos += 3;
					return new Asn1Min(this);

				case "TRUE":
					this.pos += 4;
					return new Asn1BooleanValue(true, this);

				case "INF":
					this.pos += 3;
					return new Asn1FloatingPointValue(double.PositiveInfinity, this);

				case "NaN":
					this.pos += 3;
					return new Asn1FloatingPointValue(double.NaN, this);

				case "...":
					this.pos += 3;
					return new Asn1Extension(this);

				case "\"":
					int Start = ++this.pos;
					char ch;

					while (this.pos < this.len && this.text[this.pos] != '"')
						this.pos++;

					if (this.pos >= this.len)
						throw this.SyntaxError("\" expected.");

					s = this.text.Substring(Start, this.pos - Start);
					this.pos++;

					return new Asn1StringValue(s, this);

				case "'":
					Start = ++this.pos;

					while (this.pos < this.len && this.text[this.pos] != '\'')
						this.pos++;

					if (this.pos >= this.len)
						throw this.SyntaxError("' expected.");

					s = this.text.Substring(Start, this.pos - Start);
					this.pos++;

					switch (this.NextToken())   // Moves past the suffix.
					{
						case "H":
						case "h":
							try
							{
								int NrBits = s.Length * 4;

								if ((s.Length & 1) != 0)
									s += "0";

								byte[] Bin = Hashes.StringToBinary(s);
								return new Asn1OctetStringValue(Bin, NrBits, this);
							}
							catch (Exception)
							{
								throw this.SyntaxError("Invalid hexadecimal string.");
							}

						case "D":
						case "d":
							BigInteger l;

							if (string.IsNullOrEmpty(s))
								return new Asn1OctetStringValue(Array.Empty<byte>(), this);
							else if (BigInteger.TryParse(s, out l))
								return new Asn1OctetStringValue(l.ToByteArray(), this);
							else
								throw this.SyntaxError("Invalid decimal string.");

						case "B":
						case "b":
							if (string.IsNullOrEmpty(s))
								return new Asn1OctetStringValue(Array.Empty<byte>(), 0, this);
							else if (TryParseBinary(s, out byte[] Bits))
								return new Asn1OctetStringValue(Bits, s.Length, this);
							else
								throw this.SyntaxError("Invalid binary string.");

						case "O":
						case "o":
							if (string.IsNullOrEmpty(s))
								return new Asn1OctetStringValue(Array.Empty<byte>(), this);
							else if (TryParseOctal(s, out l))
								return new Asn1OctetStringValue(l.ToByteArray(), this);
							else
								throw this.SyntaxError("Invalid octal string.");

						default:
							throw this.SyntaxError("Unexpected token.");
					}

				case "{":
					this.pos++;

					if (this.PeekNextToken() == "}")
					{
						this.pos++;
						return new Asn1Array(Array.Empty<Asn1Value>(), this);
					}

					ChunkedList<Asn1Value> Items = new ChunkedList<Asn1Value>();
					ChunkedList<Asn1NamedValue> Components = null;
					bool Oid = false;

					while (true)
					{
						Asn1Value Value = this.ParseValue();

						s = this.PeekNextToken();

						switch (s)
						{
							case ",":
							case "}":
								this.pos++;
								Items.Add(Value);

								if (Oid && (s == "," || !(Components is null)))
								{
									// SEQUENCE or SET value: { identifier value, ... }
									// (OBJECT IDENTIFIER values do not contain commas.)

									if (Components is null)
										Components = new ChunkedList<Asn1NamedValue>();

									Components.Add(this.ToNamedValue(Items));

									Items.Clear();
									Oid = false;
								}
								else if (!(Components is null))
									throw this.SyntaxError("Named value expected.");

								if (s == "}")
								{
									if (!(Components is null))
										return new Asn1SequenceValue(Components.ToArray(), this);
									else if (Oid)
										return new Asn1Oid(Items.ToArray(), this);
									else
										return new Asn1Array(Items.ToArray(), this);
								}
								break;

							default:
								if (Items.Count == 0)
									Oid = true;

								if (Oid)
									Items.Add(Value);
								else
									throw this.SyntaxError("Unexpected token.");
								break;
						}
					}

				default:
					if (char.IsLetter(s[0]))
					{
						int Bak = this.pos;

						this.pos += s.Length;

						switch (this.PeekNextToken())
						{
							case ":":
								if (char.IsUpper(s[0]))
								{
									this.pos = Bak;
									return this.ParseTypeOrOpenTypeValue();
								}

								if (!AllowNamed)
									throw this.SyntaxError("Value expected.");

								this.pos++;
								Asn1Value Value = this.ParseValue(true);   // Value can be a CHOICE value.
								return new Asn1NamedValue(s, Value, null, this);

							case "(":
								Asn1Restriction Restriction = this.ParseRestriction();

								if (Restriction is Asn1InSet Set && Set.Set is Asn1Element Element)
									return new Asn1NamedValue(s, Element.Element, null, this);
								else
									return new Asn1RestrictedValueReference(s, Restriction, this);

							default:
								if (!char.IsUpper(s[0]))
								{
									if (!(this.arguments is null) &&
										this.arguments.TryGetValue(s, out ParameterArgument Argument) &&
										(Argument.Kind == ParameterKind.Value ||
										Argument.Kind == ParameterKind.Object))
									{
										return Argument.ParseValue();     // Actual parameter
									}

									if (!(this.dummyReferences is null) && this.dummyReferences.ContainsKey(s))
										this.dummyReferenced = true;

									return new Asn1ValueReference(s, this);
								}
								else
								{
									this.pos = Bak;
									return this.ParseTypeOrOpenTypeValue();
								}
						}
					}
					else
					{
						Start = this.pos;

						bool Sign = s.StartsWith("-");
						if (Sign)
						{
							s = s.Substring(1);
							this.pos++;
						}

						if (BigInteger.TryParse(s, out BigInteger l))
						{
							this.pos += s.Length;

							ch = this.PeekNextChar();

							if ((ch == '.' && this.pos < this.lenm1 && this.text[this.pos + 1] != '.') ||
								ch == 'e' || ch == 'E')
							{
								int? DecPos = null;

								if (ch == '.')
								{
									DecPos = this.pos++;
									while (this.pos < this.len && char.IsDigit(ch = this.text[this.pos]))
										this.pos++;
								}

								if (ch == 'e' || ch == 'E')
								{
									this.pos++;

									if ((ch = this.PeekNextChar()) == '-' || ch == '+')
										this.pos++;

									while (this.pos < this.len && char.IsDigit(this.text[this.pos]))
										this.pos++;
								}

								s = this.text.Substring(Start, this.pos - Start);

								string s2 = NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator;
								if (DecPos.HasValue && s2 != ".")
									s = s.Replace(".", s2);

								if (!double.TryParse(s, out double d))
									throw this.SyntaxError("Invalid floating-point number.");

								return new Asn1FloatingPointValue(d, this);
							}

							return new Asn1IntegerValue(Sign ? -l : l, this);
						}
					}
					break;
			}

			throw this.SyntaxError("Value expected.");
		}

		/// <summary>
		/// Parses a type used as a value, or a value of an open type, using the
		/// notation Type : Value (X.681, §14.6).
		/// </summary>
		/// <returns>Parsed value.</returns>
		private Asn1Value ParseTypeOrOpenTypeValue()
		{
			Asn1Type Type = this.ParseDataType(string.Empty, true, null, false);

			if (this.PeekNextToken() != ":")
				return new Asn1TypeValue(Type, this);

			this.pos++;

			Asn1Value Value = this.ParseValue(true);

			return new Asn1OpenTypeValue(Type, Value, this);
		}

		private Asn1NamedValue ToNamedValue(ChunkedList<Asn1Value> Items)
		{
			if (Items.Count != 2 ||
				!(Items[0] is Asn1ValueReference Ref) ||
				Ref is Asn1NamedValue ||
				Ref is Asn1RestrictedValueReference)
			{
				throw this.SyntaxError("Named value expected.");
			}

			return new Asn1NamedValue(Ref.Identifier, Items[1], null, this);
		}

		/// <summary>
		/// Parses a binary string (bstring), as a sequence of bits. The first bit is the
		/// most significant bit of the first byte (X.680, §12.10).
		/// </summary>
		/// <param name="s">String of binary digits.</param>
		/// <param name="Bits">Bits, packed in bytes. Trailing unused bits are zero.</param>
		/// <returns>If the string could be parsed.</returns>
		private static bool TryParseBinary(string s, out byte[] Bits)
		{
			int i, c = s.Length;

			Bits = new byte[(c + 7) / 8];

			for (i = 0; i < c; i++)
			{
				switch (s[i])
				{
					case '0':
						break;

					case '1':
						Bits[i >> 3] |= (byte)(0x80 >> (i & 7));
						break;

					default:
						Bits = null;
						return false;
				}
			}

			return true;
		}

		private static bool TryParseBinary(string s, out BigInteger l)
		{
			l = 0;

			foreach (char ch in s)
			{
				if (ch < '0' || ch > '1')
					return false;

				l <<= 1;
				l += (byte)(ch - '0');
			}

			return true;
		}

		private static bool TryParseOctal(string s, out BigInteger l)
		{
			l = 0;

			foreach (char ch in s)
			{
				if (ch < '0' || ch > '7')
					return false;

				l <<= 3;
				l += (byte)(ch - '0');
			}

			return true;
		}

		/// <summary>
		/// Declares named types.
		/// </summary>
		/// <param name="Settings">C# export settings.</param>
		public void DeclareTypes(CSharpExportSettings Settings)
		{
			foreach (Asn1Node Node in this.namedNodes.Values)
			{
				if (Node is INamedNode NamedNode)
					Settings.DeclareType(Settings, Node, NamedNode.Name, NamedNode.MustBeQualified);
			}
		}

		/// <summary>
		/// Gets the fully qualified name of an identifier.
		/// </summary>
		/// <param name="Settings">C# export settings.</param>
		/// <param name="Identifier">Identifier</param>
		/// <returns>Fully qualified name of identifier, as segments.</returns>
		public string[] GetFullyQualifiedName(CSharpExportSettings Settings,
			string Identifier)
		{
			if (this.TryGetNamedNode(Identifier, out INamedNode Node))
			{
				ChunkedList<string> Fqn = new ChunkedList<string>();
				Node.GetFullyQualifiedName(Fqn);

				// Code for nodes defined in documents used as references has been generated
				// in the namespaces of the references. Predefined classes and types are
				// generated in the base namespace, unless they are available in the namespace
				// of a reference.

				Fqn.Add(Settings.GetBaseNamespace(Node as Asn1Node ?? this,
					Fqn.Count > 0 ? Fqn.LastItem : Identifier));

				Fqn.Reverse();

				return Fqn.ToArray();
			}
			else
				return new string[] { Identifier };
		}

		/// <summary>
		/// Checks if an identifier refers to the same node in the current document, as
		/// in another document. Nodes defined in one document can be exported as part of
		/// another document, for instance when parameterized types are instantiated.
		/// </summary>
		/// <param name="Identifier">Identifier.</param>
		/// <param name="Document">Document where the identifier is used.</param>
		/// <returns>If the identifier refers to the same node in both documents, or is not
		/// defined in the current document.</returns>
		internal bool RefersToSameNode(string Identifier, Asn1Document Document)
		{
			if (!this.namedNodes.TryGetValue(Identifier, out Asn1Node Node1))
				return true;

			return Document.namedNodes.TryGetValue(Identifier, out Asn1Node Node2) &&
				Node1 == Node2;
		}

		/// <summary>
		/// Gets the document defining an imported identifier. Identifiers imported from a
		/// module may in turn have been imported by that module from another module.
		/// </summary>
		/// <param name="Identifier">Identifier.</param>
		/// <returns>Document defining the identifier.</returns>
		internal Asn1Document GetDefiningDocument(string Identifier)
		{
			Asn1Document Document = this;
			int Depth = 0;

			while (Depth++ < 16 && !(Document.root?.Body?.Imports is null))
			{
				Asn1Document Next = null;

				foreach (Asn1Import Import in Document.root.Body.Imports)
				{
					if (string.IsNullOrEmpty(Import.Module) || Import.ImportedDocument is null)
						continue;

					foreach (Asn1IdentifierReference Reference in Import.Identifiers)
					{
						if (Reference.Identifier == Identifier)
						{
							Next = Import.ImportedDocument;
							break;
						}
					}

					if (!(Next is null))
						break;
				}

				if (Next is null || Next == Document)
					break;

				Document = Next;
			}

			return Document;
		}

		/// <summary>
		/// Exports ASN.1 schemas to C#
		/// </summary>
		/// <param name="Settings">C# export settings.</param>
		/// <returns>C# code</returns>
		public async Task<string> ExportCSharp(CSharpExportSettings Settings)
		{
			// Documents used as references, and the predefined classes and types they use,
			// are registered before types are declared, as they affect the namespaces of the
			// types.

			await Settings.Include(this);

			this.DeclareTypes(Settings);

			StringBuilder Output = new StringBuilder();
			await this.ExportCSharp(Output, Settings);
			return Output.ToString();
		}

		/// <summary>
		/// Exports ASN.1 schemas to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="Settings">C# export settings.</param>
		public async Task ExportCSharp(StringBuilder Output, CSharpExportSettings Settings)
		{
			CSharpExportState State = new CSharpExportState(Settings)
			{
				Document = this
			};

			CSharpExportState.Current = State;

			// Types identified by Object Identifiers in information objects defined in
			// any of the documents for which code is generated, and documents used as
			// references.

			await Settings.Include(this);

			if (this.IsReference)
			{
				throw new InvalidOperationException("Code is not generated for " +
					this.location + ", as it is used as a reference. Code generated for it " +
					"previously, in the namespace " + this.referenceNamespace +
					", is referenced instead.");
			}

			Output.AppendLine("using Asn1 = Waher.Content.Asn1;");
			Output.AppendLine("using Asn1F = System.Formats.Asn1;");

			if (!(this.root is null))
				await this.root.ExportCSharp(Output, State, 0, CSharpExportPass.Explicit);
		}
	}
}
