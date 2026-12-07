using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using Waher.Content;
using Waher.Content.Markdown;
using Waher.Content.Markdown.Contracts;
using Waher.Content.Xml;
using Waher.Content.Xml.Text;
using Waher.Mcp.Files;
using Waher.Mcp.Identity;
using Waher.Mcp.Publish.Contract;
using Waher.Networking.HTTP.JsonRpc;
using Waher.Networking.HTTP.JsonRpc.Transports;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.HTTP.Mcp.Model.Server;
using Waher.Networking.HTTP.OAuth;
using Waher.Networking.HTTP.OAuth.MetaData;
using Waher.Networking.Sniffers;
using Waher.Networking.XMPP.Contracts;
using Waher.Networking.XMPP.Contracts.HumanReadable;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;

namespace Waher.Mcp.Contract
{
	/// <summary>
	/// MCP Server resource for building and uploading new smart contracts that are not 
	/// based on previous contract templates.
	/// </summary>
	[OAuthResourceName("MCP Server for building and uploading new smart contracts.")]
	[McpScopeRoot("MCP:Contract")]
	public class ContractMcpServer : HttpMcpServerResource
	{
		internal const string BasePrivilege = OAuthResource.OAuthScopePrivilegePrefix + "MCP.Contract";
		internal const string ToolsPrivilege = BasePrivilege + ".Tools";
		internal const string PromptsPrivilege = BasePrivilege + ".Prompts";
		internal const string ResourcesPrivilege = BasePrivilege + ".Resources";
		internal const string ListPrivilege = ResourcesPrivilege + ".List";
		internal const string ReadPrivilege = ResourcesPrivilege + ".Read";
		internal const string CreatePrivilege = ToolsPrivilege + ".Create";
		internal const string DeletePrivilege = ToolsPrivilege + ".Delete";
		internal const string ConvertPrivilege = ToolsPrivilege + ".Convert";

		private readonly FileStorageMcpServer filesMcpServer;
		private readonly IdentityMcpServer identityMcpServer;

		/// <summary>
		/// MCP Server resource for building and uploading new smart contracts that are not 
		/// based on previous contract templates.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="FileStorageMcpServer">File storage MCP server used to manage account-specific files.</param>
		/// <param name="IdentityMcpServer">Identity MCP server used to manage legal identities.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public ContractMcpServer(string ResourceName,
			FileStorageMcpServer FileStorageMcpServer, IdentityMcpServer IdentityMcpServer,
			ISnifferSet? SnifferSet)
			: this(ResourceName, GetDefaultIcons(), null, FileStorageMcpServer,
				  IdentityMcpServer, SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for building and uploading new smart contracts that are not 
		/// based on previous contract templates.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="FileStorageMcpServer">File storage MCP server used to manage account-specific files.</param>
		/// <param name="IdentityMcpServer">Identity MCP server used to manage legal identities.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public ContractMcpServer(string ResourceName, Icon[] Icons,
			Uri? WebSiteUri, FileStorageMcpServer FileStorageMcpServer,
			IdentityMcpServer IdentityMcpServer, ISnifferSet? SnifferSet)
			: this(ResourceName,
				"ContractMcpServer",      // Name
				"Contract MCP Server",    // Title
				typeof(IdentityMcpServer).Assembly.GetName().Version.ToString(),
				"A Model Context Protocol (MCP) server resource permitting MCP clients " +
				"to build and upload new smart contracts that are not based on previous " +
				"contract templates.",
				Icons,
				WebSiteUri,
				"A Smart Contract consists of multple items that must be created. The " +
				"header of the contract lists an identifying name, a visibility, a " +
				"duration, a required archiving time and an optional archiving time. " +
				"It also contains an optional range when parties can sign the contract. " +
				"The contract then contains a machine-readable XML document, that must " +
				"validate using schemas that can be downloaded from their namespace " +
				"URIs. If creating a custom machine-readable part, a corresponding custom " +
				"XML schema must be created. This XML schema must be uploaded, and be " +
				"accessible using a URL that is the same as the namespace used in the " +
				"schema. Any parameter values (see later) should be referenced by using " +
				"parameter references in the XML. Parameter values should only be encoded " +
				"into the parameter values. This makes the XML reusable in templates. " +
				"Next, the contract contains a sequence of Role definitions. Each " +
				"Role can have one or more parties signing for that role. Certain roles " +
				"can be defined as revokable, enabling parties signing for that role to " +
				"revoke their signatures if they want to. This enables the construction " +
				"of contracts modelling user consent. Each role also has a human-readable " +
				"description that can be provided in multiple languages. After the Roles " +
				"come the definitions of parties. Three options exist: The contract can " +
				"be a template only, meaning no parties can sign it, it can be an open " +
				"contract, meaning any party can sign it using any of the defines roles, " +
				"as long as the signature counts permit, or parties can be explicitly " +
				"defined, as a sequence of Legal Identifier and Role Identifier pairs. " +
				"Following Role definitions comes Parameter definitions. There exists " +
				"different types of parameters. Simple-types parameters are parameters " +
				"that take a specific type of value. These include string, numerical, " +
				"Boolean, date, time, date and time, and duration parameters. " +
				"Geo-spatial parameters permit encoding of latitude and longitude " +
				"values together with an optional altitude. Calculation parameters " +
				"permit the contract to make calculations and include the results in " +
				"contract text and validations. Role reference parameters are parameters " +
				"whose values are given automatically when a party with a given role " +
				"signs the contract. Contract reference parameters permit referencing " +
				"contracts, and accessing parameter values in the referenced contract " +
				"using object notation. Attachment reference parameters can be used " +
				"to reference attachments added to the contract before signing it. " +
				"Recordsets can be used to create arrays of groups parameters. After " +
				"the parameters, comes the formatted human-readable text of the contract. " +
				"The human-readable text must correspond to the machine-readable content, " +
				"as well as present the relevant parameter values used to specify the " +
				"rules of the contract. The human-readable part may be defined using " +
				"multiple languages. All must convey the same underlying meaning. Once " +
				"all items have been added to the contract, it can be uploaded to the " +
				"broker, and when approved, can be used as a smart contract, or a smart " +
				"contract template. All models being built are stored as XML files " +
				"in account-specific storage, using the same name as provided to the " +
				"model, with file extension `.xml`. You can access these services using " +
				"the MCP server for that purpose. All formatted human-readable texts " +
				"are encoded using XML. To simplify the procedure, human-readable texts " +
				"can be defined using Markdown, using a reduced set of syntax features. " +
				"Normal inline formatting is supported, as are headers in different " +
				"levels, creating sections and subsections. Images can be included, if " +
				"the data URI scheme is used. Tables also. Tools exist to test and " +
				"reduce Markdown to reduced Markdown, and also to convert the Markdown " +
				"to XML to encode into the contract. To work with and upload new " +
				"Contracts, a valid Legal Identity is required.",
				FileStorageMcpServer,
				IdentityMcpServer,
				SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for building and uploading new smart contracts that are not 
		/// based on previous contract templates.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Name">Name of server.</param>
		/// <param name="Title">Title of server.</param>
		/// <param name="Version">Version of server.</param>
		/// <param name="Description">Description of server.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="Instructions">Instructions for server.</param>
		/// <param name="FileStorageMcpServer">File storage MCP server used to manage account-specific files.</param>
		/// <param name="IdentityMcpServer">Identity MCP server used to manage legal identities.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public ContractMcpServer(string ResourceName, string Name,
			string Title, string Version, string Description, Icon[] Icons, Uri? WebSiteUri,
			string Instructions, FileStorageMcpServer FileStorageMcpServer,
			IdentityMcpServer IdentityMcpServer, ISnifferSet? SnifferSet)
			: base(ResourceName, Name, Title, Version, Description, Icons, WebSiteUri,
				Instructions, SnifferSet)
		{
			this.filesMcpServer = FileStorageMcpServer;
			this.identityMcpServer = IdentityMcpServer;
		}

		/// <summary>
		/// MCP Server Tool to create a new empty contract model.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of the new Contract Model.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Create Contract Model",
			"Creates a new empty contract model. The new model will be saved in " +
			"account-specific file storage using the same name, with the added " +
			"extension `.xml`.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> CreateContractModel(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of the new Contract Model.", 1, 256)]
			string ModelName)
		{
			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return Error!;
			}

			if (File.Exists(FilePath))
				return new GenericResponse(false, "A file with that name already exists.");

			XmlDocument Doc = new XmlDocument();
			Doc.LoadXml("<Nop xmlns=\"https://paiwise.tagroot.io/Schema/PaymentInstructions.xsd\" />");

			DateTime Now = DateTime.UtcNow;
			Networking.XMPP.Contracts.Contract Contract = new Networking.XMPP.Contracts.Contract()
			{
				ContractId = ModelName,
				State = ContractState.Proposed,
				Created = Now,
				Updated = Now,
				From = DateTime.MinValue,
				To = DateTime.MaxValue,
				SignAfter = null,
				SignBefore = null,
				Visibility = ContractVisibility.CreatorAndParts,
				Duration = Duration.FromMonths(1),
				ArchiveRequired = Duration.FromMonths(1),
				ArchiveOptional = Duration.FromMonths(1),
				CanActAsTemplate = true,
				ForMachines = Doc.DocumentElement,
				Roles = Array.Empty<Role>(),
				PartsMode = ContractParts.TemplateOnly,
				Parts = null,
				Parameters = Array.Empty<Parameter>(),
				ForHumans = Array.Empty<HumanReadableText>()
			};

			await this.Save(Contract, FilePath);

			return new GenericResponse(true, "New empty Contract Model created.");
		}

		private bool TryGetFilePath(IJsonRpcCall Call, string ModelName,
			[NotNullWhen(true)] out string? FilePath,
			[NotNullWhen(false)] out GenericResponse? Error)
		{
			if (Call.User is null)
			{
				Error = new GenericResponse(false, "User not authenticated.");
				FilePath = null;
				return false;
			}

			if (string.IsNullOrEmpty(ModelName))
			{
				Error = new GenericResponse(false, "Empty model name.");
				FilePath = null;
				return false;
			}

			if (ModelName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
			{
				Error = new GenericResponse(false, "Invalid characters in file name.");
				FilePath = null;
				return false;
			}

			FilePath = Path.Combine(this.filesMcpServer.GetUserFolder(Call.User),
				ModelName + ".xml");
			Error = null;

			return true;
		}

		private async Task Save(Networking.XMPP.Contracts.Contract Contract, string Path)
		{
			StringBuilder Xml = new StringBuilder();
			Contract.Serialize(Xml, true, true, false, false, false, false, false);

			await Runtime.IO.Files.WriteAllTextAsync(Path, Xml.ToString());
		}

		/// <summary>
		/// MCP Server Tool to delete an existing contract model.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Delete Contract Model",
			"Deletes an existing contract model. The model will be deleted in the " +
			"account-specific file storage, where the model exists using the same name, " +
			"with the added extension `.xml`.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(DeletePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public GenericResponse DeleteContractModel(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return Error!;
			}

			if (!File.Exists(FilePath))
				return new GenericResponse(false, "A file with that name does not exist.");

			File.Delete(FilePath);

			return new GenericResponse(true, "Contract Model deleted.");
		}

		/// <summary>
		/// MCP Server Tool to convert Markdown to Contract XML.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="Markdown">Markdown to convert to XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Markdown to XML",
			"Converts Markdown to XML for use in contracts.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ConvertPrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<XmlResponse> MarkdownToXml(
			IJsonRpcCall Call,

			[McpStringParameter("Markdown", "Markdown to convert to XML.")]
			string Markdown)
		{
			if (Call.User is null)
				return new XmlResponse(false, "User not authenticated.");

			string Xml = await MarkdownToXml(Markdown);

			return new XmlResponse(Xml, "Markdown successfully converted.");
		}

		/// <summary>
		/// MCP Server Tool to reduce Markdown to supported constructs.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Markdown">Markdown to reduce.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Reduce Markdown",
			"Reduces Markdown to to supported constructs, for use in contracts.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ConvertPrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<MarkdownResponse> ReduceMarkdown(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Markdown", "Markdown to reduce.")]
			string Markdown)
		{
			Session? Session = await this.TryGetMcpSession(Call);
			if (Session is null)
				return new MarkdownResponse(false, "No MCP session.");

			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return new MarkdownResponse(false, Error.Message);
			}

			if (!File.Exists(FilePath))
				return new MarkdownResponse(false, "A file with that name does not exist.");

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};
			Doc.Load(FilePath);

			ContractsClient? Client = await this.identityMcpServer.GetClient(Call,
				Call.User, Session, true);

			if (Client is null)
				return new MarkdownResponse(false, "Unable to get access to Contracts Client.");

			ParsedContract Parsed = await Networking.XMPP.Contracts.Contract.Parse(Doc, Client);

			if (Parsed.Contract is null)
				return new MarkdownResponse(false, "Model name does not represent a Contract XML file.");

			Markdown = await ReduceMarkdown(Markdown, Parsed.Contract);

			return new MarkdownResponse(Markdown, "Markdown successfully reduced.");
		}

		/// <summary>
		/// Reduces Markdown to use only supported constructs.
		/// </summary>
		/// <param name="Markdown">Markdown</param>
		/// <param name="Contract">Contract</param>
		/// <returns>Reduced markdown.</returns>
		public static async Task<string> ReduceMarkdown(string Markdown,
			Networking.XMPP.Contracts.Contract Contract)
		{
			if (string.IsNullOrEmpty(Markdown))
				return string.Empty;

			string Xml = await MarkdownToXml(Markdown);
			XmlDocument ParsedXml = new XmlDocument()
			{
				PreserveWhitespace = true
			};
			ParsedXml.LoadXml(Xml);

			HumanReadableText Text = HumanReadableText.Parse(ParsedXml.DocumentElement);

			Markdown = await Text.GenerateMarkdown(Contract);

			return Markdown;
		}

		/// <summary>
		/// Converts Markdown to Contract XML
		/// </summary>
		/// <param name="Markdown">Markdown</param>
		/// <returns>Contract XML</returns>
		public static async Task<string> MarkdownToXml(string Markdown)
		{
			if (string.IsNullOrEmpty(Markdown))
				return string.Empty;

			MarkdownDocument ParsedMarkdown = await MarkdownDocument.CreateAsync(Markdown);
			using ContractsRenderer Renderer = new ContractsRenderer(XML.WriterSettings(false, true), "Root", ContractsClient.NamespaceSmartContractsCurrent);

			await ParsedMarkdown.RenderDocument(Renderer);

			return Renderer.ToString();
		}

		/// <summary>
		/// MCP Server Tool to get the XML of a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Get Contract XML",
			"Gets the XML of a contract model being built.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ConvertPrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<XmlResponse> GetContractXml(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			Session? Session = await this.TryGetMcpSession(Call);
			if (Session is null)
				return new XmlResponse(false, "No MCP session.");

			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return new XmlResponse(false, Error.Message);
			}

			if (!File.Exists(FilePath))
				return new XmlResponse(false, "A file with that name does not exist.");

			string Xml = await Runtime.IO.Files.ReadAllTextAsync(FilePath);

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};
			Doc.LoadXml(Xml);

			ContractsClient? Client = await this.identityMcpServer.GetClient(Call,
				Call.User, Session, true);

			if (Client is null)
				return new XmlResponse(false, "Unable to get access to Contracts Client.");

			ParsedContract Parsed = await Networking.XMPP.Contracts.Contract.Parse(Doc, Client);

			if (Parsed.Contract is null)
				return new XmlResponse(false, "Model name does not represent a Contract XML file.");

			return new XmlResponse(Xml, "Contract XML successfully retrieved.");
		}

		/// <summary>
		/// MCP Server Tool to upload a contract model being built to the broker.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Upload Contract",
			"Uploads a contract model being built to the broker.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ConvertPrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<ContractResponse> UploadContract(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			Session? Session = await this.TryGetMcpSession(Call);
			if (Session is null)
				return new ContractResponse(false, "No MCP session.");

			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return new ContractResponse(false, Error.Message);
			}

			if (!File.Exists(FilePath))
				return new ContractResponse(false, "A file with that name does not exist.");

			string Xml = await Runtime.IO.Files.ReadAllTextAsync(FilePath);

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};
			Doc.LoadXml(Xml);

			ContractsClient? Client = await this.identityMcpServer.GetClient(Call,
				Call.User, Session, true);

			if (Client is null)
				return new ContractResponse(false, "Unable to get access to Contracts Client.");

			ParsedContract Parsed = await Networking.XMPP.Contracts.Contract.Parse(Doc, Client);

			if (Parsed.Contract is null)
				return new ContractResponse(false, "Model name does not represent a Contract XML file.");

			Networking.XMPP.Contracts.Contract Contract = await Client.CreateContractAsync(
				Parsed.Contract.ForMachines,
				Parsed.Contract.ForHumans,
				Parsed.Contract.Roles,
				Parsed.Contract.Parts,
				Parsed.Contract.Parameters,
				Parsed.Contract.Visibility,
				Parsed.Contract.PartsMode,
				Parsed.Contract.Duration,
				Parsed.Contract.ArchiveRequired,
				Parsed.Contract.ArchiveOptional,
				Parsed.Contract.SignAfter,
				Parsed.Contract.SignBefore,
				Parsed.Contract.CanActAsTemplate);

			return new ContractResponse(Contract, "Contract successfully uploaded.");
		}

		/// <summary>
		/// MCP Server Tool to set the machine instructions on a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Xml">XML machine instructions to set in the contract. The XML 
		/// must be valid, and validate using XML Schemas downloadable from the 
		/// corresponding namespace URIs used.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Set Machine Instructions",
			"Sets the machine instructions on a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ConvertPrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> SetMachineInstructions(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Xml", "XML machine instructions to set in the contract. The XML must be valid, and validate using XML Schemas downloadable from the corresponding namespace URIs used.")]
			string Xml)
		{
			if (!XML.IsValidXml(Xml, true, true, false, false, false, false))
				return new GenericResponse(false, "Invalid XML.");

			Session? Session = await this.TryGetMcpSession(Call);
			if (Session is null)
				return new GenericResponse(false, "No MCP session.");

			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return new GenericResponse(false, Error.Message);
			}

			if (!File.Exists(FilePath))
				return new GenericResponse(false, "A file with that name does not exist.");

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};
			Doc.LoadXml(await Runtime.IO.Files.ReadAllTextAsync(FilePath));

			ContractsClient? Client = await this.identityMcpServer.GetClient(Call,
				Call.User, Session, true);

			if (Client is null)
				return new GenericResponse(false, "Unable to get access to Contracts Client.");

			ParsedContract Parsed = await Networking.XMPP.Contracts.Contract.Parse(Doc, Client);

			if (Parsed.Contract is null)
				return new GenericResponse(false, "Model name does not represent a Contract XML file.");

			Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};

			try
			{
				Doc.LoadXml(Xml);
			}
			catch (Exception ex)
			{
				return new GenericResponse(false, "Invalid XML: " + ex.Message);
			}

			try
			{
				string? ErrorMsg = await this.ValidateContent(Doc);
				if (!string.IsNullOrEmpty(ErrorMsg))
					return new GenericResponse(false, ErrorMsg);
			}
			catch (Exception ex)
			{
				return new GenericResponse(false, "Unable to validate XML: " + ex.Message);
			}

			Parsed.Contract.ForMachines = Doc.DocumentElement;

			await this.Save(Parsed.Contract, FilePath);

			return new GenericResponse(true, "Machine instructions XML successfully set in Contract Model.");
		}

		internal async Task<string?> ValidateContent(XmlDocument Doc)
		{
			Dictionary<string, XmlSchema?> Schemas = new Dictionary<string, XmlSchema?>();
			ChunkedList<XmlElement> ToCheck = new ChunkedList<XmlElement>
			{
				Doc.DocumentElement
			};
			XmlElement E;
			string? LastNamespace = null;
			string Namespace;

			while (ToCheck.HasFirstItem)
			{
				E = ToCheck.RemoveFirst();
				Namespace = E.NamespaceURI;
				if (!string.IsNullOrEmpty(Namespace) && Namespace != LastNamespace)
				{
					Schemas[Namespace] = null;
					LastNamespace = Namespace;
				}

				if (E.HasAttributes)
				{
					foreach (XmlAttribute Attr in E.Attributes)
					{
						Namespace = Attr.NamespaceURI;

						if (!string.IsNullOrEmpty(Namespace) &&
							Namespace != LastNamespace &&
							Namespace != "http://www.w3.org/XML/1998/namespace" &&
							Namespace != "http://www.w3.org/2000/xmlns/")
						{
							Schemas[Namespace] = null;  // Only change LastNamespace when element namespaces change.
						}
					}
				}

				foreach (XmlNode N in E.ChildNodes)
				{
					if (N is XmlElement E2)
						ToCheck.Add(E2);
				}
			}

			int NrSchemas = Schemas.Count;
			XmlSchema? Schema;
			string? ErrorMsg;
			Dictionary<string, bool> Loaded = new Dictionary<string, bool>();
			string[] Namespaces;
			bool Added;

			do
			{
				Added = false;

				Namespaces = new string[NrSchemas];
				Schemas.Keys.CopyTo(Namespaces, 0);

				foreach (string Namespace2 in Namespaces)
				{
					if (Loaded.ContainsKey(Namespace2))
						continue;

					(Schema, ErrorMsg) = await this.LoadSchema(Namespace2);
					if (!string.IsNullOrEmpty(ErrorMsg))
						return ErrorMsg;

					Loaded[Namespace2] = true;
					Schemas[Namespace2] = Schema;

					string[] Imports = GetImports(Schema);

					foreach (string Import in Imports)
					{
						if (!Schemas.ContainsKey(Import))
						{
							Schemas[Import] = null;
							NrSchemas++;
							Added = true;
						}
					}
				}
			}
			while (Added);

			return this.ValidateXml(Schemas.Values, Doc);
		}

		private static string[] GetImports(XmlSchema? Schema)
		{
			if (Schema is null)
				return Array.Empty<string>();

			Dictionary<string, bool>? Result = null;
			ChunkedList<XmlSchemaObject> ToCheck = new ChunkedList<XmlSchemaObject>();

			foreach (XmlSchemaObject Obj in Schema.Includes)
				ToCheck.Add(Obj);

			while (ToCheck.HasFirstItem)
			{
				XmlSchemaObject Obj = ToCheck.RemoveFirst();

				if (Obj is XmlSchemaExternal External)
				{
					if (!(External.Schema is null))
					{
						foreach (XmlSchemaObject Obj2 in External.Schema.Includes)
							ToCheck.Add(Obj2);
					}

					if (Obj is XmlSchemaImport Import)
					{
						Result ??= new Dictionary<string, bool>();
						Result[Import.Namespace] = true;
					}
				}
			}

			if (Result is null)
				return Array.Empty<string>();

			string[] Result2 = new string[Result.Count];
			Result.Keys.CopyTo(Result2, 0);

			return Result2;
		}

		private async Task<(XmlSchema?, string?)> LoadSchema(string Namespace)
		{
			Stream File;
			string ContentType;

			switch (Namespace)
			{
				case "http://www.w3.org/XML/1998/namespace":
					Type T = typeof(ContractsClient);
					Assembly A = T.Assembly;
					File = A.GetManifestResourceStream(T.Namespace + ".Schema.Xml.xsd");
					ContentType = XmlCodec.SchemaContentType;
					break;

				case "http://www.w3.org/2000/xmlns/":
					T = typeof(ContractsClient);
					A = T.Assembly;
					File = A.GetManifestResourceStream(T.Namespace + ".Schema.Xmlns.xsd");
					ContentType = XmlCodec.SchemaContentType;
					break;

				default:
					Uri Uri = new Uri(Namespace);

					if (!InternetContent.CanGet(Uri, out Grade _, out IContentGetter Getter))
						return (null, "Schema not downloadable: " + Namespace);

					try
					{
						ContentStreamResponse P = await Getter.GetTempStreamAsync(Uri, null, null, 10000,
							new KeyValuePair<string, string>("Accept", "application/xml, text/xml"),
							new KeyValuePair<string, string>("Accept-Charset", "utf-8"));

						if (P.HasError)
							return (null, "Unable to get schema file " + Namespace + ". The following error was reported: " + P.Error.Message);

						File = P.Encoded;
						ContentType = P.ContentType;
					}
					catch (Exception ex)
					{
						return (null, "Unable to get schema file " + Namespace + ". The following error was reported: " + ex.Message);
					}
					break;
			}

			try
			{
				if (File.Length > int.MaxValue)
					throw new OutOfMemoryException("Schema file too large.");

				File.Position = 0;

				byte[] Bin = await File.ReadAllAsync();

				using MemoryStream ms = new MemoryStream(Bin);
				using XmlReader r = XmlReader.Create(ms);
				XmlSchema Schema = XmlSchema.Read(r, null);

				return (Schema, null);
			}
			finally
			{
				File.Dispose();
			}
		}

		private string? ValidateXml(IEnumerable<XmlSchema?> Schemas, XmlDocument Xml)
		{
			StringBuilder? Errors = null;
			StringBuilder? Warnings = null;

			try
			{
				if (Xml.Schemas.Count > 0)
				{
					LinkedList<XmlSchema> ToRemove = new LinkedList<XmlSchema>();

					foreach (XmlSchema Schema in Xml.Schemas.Schemas())
						ToRemove.AddLast(Schema);

					foreach (XmlSchema Schema in ToRemove)
						Xml.Schemas.Remove(Schema);
				}

				foreach (XmlSchema? Schema in Schemas)
				{
					if (!(Schema is null))
						Xml.Schemas.Add(Schema);
				}

				Xml.Validate((sender2, e2) =>
				{
					switch (e2.Severity)
					{
						case XmlSeverityType.Error:
							Errors ??= new StringBuilder();
							Errors.AppendLine(e2.Message);
							break;

						case XmlSeverityType.Warning:
							Warnings ??= new StringBuilder();
							Warnings.AppendLine(e2.Message);
							break;
					}
				});
			}
			catch (Exception ex)
			{
				Errors ??= new StringBuilder();
				Errors.AppendLine(ex.Message);
			}

			if (!(Errors is null) || !(Warnings is null))
			{
				StringBuilder Report = new StringBuilder();

				if (!(Errors is null))
				{
					Report.AppendLine("Errors found during validation:");
					Report.AppendLine(new string('-', 40));
					Report.Append(Errors.ToString());

					if (!(Warnings is null))
						Report.AppendLine();
				}

				if (!(Warnings is null))
				{
					Report.AppendLine("Warnings found during validation:");
					Report.AppendLine(new string('-', 40));
					Report.Append(Warnings.ToString());
				}

				return Report.ToString();
			}

			return null;
		}

		/// <summary>
		/// MCP Server Tool to get the machine instructions in a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Get Machine Instructions",
			"Gets the machine instructions in a contract model being built.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ConvertPrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<XmlResponse> GetMachineInstructions(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			Session? Session = await this.TryGetMcpSession(Call);
			if (Session is null)
				return new XmlResponse(false, "No MCP session.");

			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return new XmlResponse(false, Error.Message);
			}

			if (!File.Exists(FilePath))
				return new XmlResponse(false, "A file with that name does not exist.");

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};
			Doc.LoadXml(await Runtime.IO.Files.ReadAllTextAsync(FilePath));

			ContractsClient? Client = await this.identityMcpServer.GetClient(Call,
				Call.User, Session, true);

			if (Client is null)
				return new XmlResponse(false, "Unable to get access to Contracts Client.");

			ParsedContract Parsed = await Networking.XMPP.Contracts.Contract.Parse(Doc, Client);

			if (Parsed.Contract is null)
				return new XmlResponse(false, "Model name does not represent a Contract XML file.");

			return new XmlResponse(Parsed.Contract.ForMachines.OuterXml, "Machine instructions successfully retrieved.");
		}

		/// <summary>
		/// MCP Server Tool to set human-readable instructions on a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Text">Human-readable instructions to set in the contract for the
		/// specific language. The instructions must be either Markdown or XML. If the
		/// instructions are markdown, it is reduced before being set.</param>
		/// <param name="Language">ISO 639-1 language code.</param>
		/// <param name="TextType">If text is Markdown or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Set Human Instructions",
			"Sets the human-readable instructions on a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ConvertPrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> SetHumanReadableInstructions(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Text", "Human-readable instructions to set in the contract for the specific language. The instructions must be either Markdown or XML. If the instructions are markdown, it is reduced before being set.")]
			string Text,

			[McpStringParameter("Language", "ISO 639-1 language code of the human-readable text. The text only replaces the existing version (if any) for that language.")]
			string Language,

			[McpParameter("Text Type", "If the text is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (TextType == TextType.Xml &&
				!XML.IsValidXml(Text, true, true, false, false, false, false))
			{
				return new GenericResponse(false, "Invalid XML.");
			}

			Session? Session = await this.TryGetMcpSession(Call);
			if (Session is null)
				return new GenericResponse(false, "No MCP session.");

			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return new GenericResponse(false, Error.Message);
			}

			if (!File.Exists(FilePath))
				return new GenericResponse(false, "A file with that name does not exist.");

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};
			Doc.LoadXml(await Runtime.IO.Files.ReadAllTextAsync(FilePath));

			ContractsClient? Client = await this.identityMcpServer.GetClient(Call,
				Call.User, Session, true);

			if (Client is null)
				return new GenericResponse(false, "Unable to get access to Contracts Client.");

			ParsedContract Parsed = await Networking.XMPP.Contracts.Contract.Parse(Doc, Client);

			if (Parsed.Contract is null)
				return new GenericResponse(false, "Model name does not represent a Contract XML file.");

			if (TextType == TextType.Markdown)
			{
				Text = await MarkdownToXml(Text);
				TextType = TextType.Xml;
			}

			if (TextType != TextType.Xml)
				return new GenericResponse(false, "Unrecognized text type: " + TextType.ToString());

			HumanReadableText ParsedText;

			Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};

			try
			{
				Doc.LoadXml(Text);
			}
			catch (Exception ex)
			{
				return new GenericResponse(false, "Invalid human-readable XML: " + ex.Message);
			}

			try
			{
				ParsedText = HumanReadableText.Parse(Doc.DocumentElement);
				ParsedText.Language = Language;
			}
			catch (Exception ex)
			{
				return new GenericResponse(false, "Invalid human-readable XML: " + ex.Message);
			}

			ChunkedList<HumanReadableText> Texts = new ChunkedList<HumanReadableText>();
			bool Added = false;

			foreach (HumanReadableText PrevText in Parsed.Contract.ForHumans)
			{
				if (PrevText.Language == Language)
				{
					Texts.Add(ParsedText);
					Added = true;
				}
				else
					Texts.Add(PrevText);
			}

			if (!Added)
				Texts.Add(ParsedText);

			Parsed.Contract.ForHumans = Texts.ToArray();

			await this.Save(Parsed.Contract, FilePath);

			return new GenericResponse(true, "Human-readable instructions successfully " +
				"set in Contract Model for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to get human-readable instructions in a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Language">ISO 639-1 language code of the text to get.</param>
		/// <param name="TextType">If text should be returned as Markdown or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Get Human Instructions",
			"Gets the human-readable instructions on a contract model being built.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ConvertPrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<TextResponse> GetHumanReadableInstructions(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Language", "ISO 639-1 language code of the text to get.")]
			string Language,

			[McpParameter("Text Type", "If text should be returned as Markdown or XML.")]
			[McpEnumValue(TextType.Markdown, "Text should be returned in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text should be returned in XML format")]
			TextType TextType)
		{
			Session? Session = await this.TryGetMcpSession(Call);
			if (Session is null)
				return new TextResponse(false, "No MCP session.");

			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return new TextResponse(false, Error.Message);
			}

			if (!File.Exists(FilePath))
				return new TextResponse(false, "A file with that name does not exist.");

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};
			Doc.LoadXml(await Runtime.IO.Files.ReadAllTextAsync(FilePath));

			ContractsClient? Client = await this.identityMcpServer.GetClient(Call,
				Call.User, Session, true);

			if (Client is null)
				return new TextResponse(false, "Unable to get access to Contracts Client.");

			ParsedContract Parsed = await Networking.XMPP.Contracts.Contract.Parse(Doc, Client);

			if (Parsed.Contract is null)
				return new TextResponse(false, "Model name does not represent a Contract XML file.");

			HumanReadableText? SelectedText = null;

			foreach (HumanReadableText Text in Parsed.Contract.ForHumans)
			{
				if (Text.Language == Language)
				{
					SelectedText = Text;
					break;
				}
			}

			if (SelectedText is null)
			{
				return new TextResponse(false, "No text for language '" + Language +
					"' defined in the contract model.");
			}

			string Result;

			switch (TextType)
			{
				case TextType.Markdown:
					Result = await SelectedText.GenerateMarkdown(Parsed.Contract);
					break;

				case TextType.Xml:
					StringBuilder sb = new StringBuilder();
					SelectedText.Serialize(sb);
					Result = sb.ToString();
					break;

				default:
					return new TextResponse(false, "Unrecognized text type: " + TextType.ToString());
			}

			return new TextResponse(true, Result);
		}


	}
}
