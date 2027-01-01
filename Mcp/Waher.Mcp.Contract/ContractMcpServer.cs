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
using Waher.Content.Html;
using Waher.Content.Markdown;
using Waher.Content.Markdown.Contracts;
using Waher.Content.Xml;
using Waher.Content.Xml.Text;
using Waher.Events;
using Waher.Mcp.Contract.Responses;
using Waher.Mcp.Contract.UserInput;
using Waher.Mcp.Files;
using Waher.Mcp.Identity;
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
using Waher.Networking.XMPP.Contracts.HumanReadable.BlockElements;
using Waher.Runtime.Collections;
using Waher.Runtime.Geo;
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

		#region Constructors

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
				"multiple languages. All must convey the same underlying meaning. The " +
				"human-readable content can be edited as a whole, or section-wise. Once " +
				"all items have been added to the contract, it can be uploaded to the " +
				"broker, and when approved, can be used as a smart contract, or a smart " +
				"contract template. Before uploading the contract, the entirety of the " +
				"constract should be analyzed to ensure the integrity of the content, " +
				"including machine-readable and human-readable content, role and " +
				"parameter descriptions and labels, validation rules, including script " +
				"validation rules, guide texts, valid ranges, etc., and that it fits " +
				"within the legal context of the contract, has appropriate and required " +
				"roles for the use of the contract. These checks should be performed " +
				"for every localized language supported. Feedback from the user should " +
				"also be sought before approving the contract for upload to the broker. " +
				"Tools exist to display the contents of the contract to the user for " +
				"review. All contract models being built are stored as XML files " +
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

		#endregion

		#region Creating Contract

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

		#endregion

		#region Deleting Contract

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

		#endregion

		#region Contract Header

		/// <summary>
		/// MCP Server Tool to set the visibility of an existing contract model, and if 
		/// the contract can act as a template or not.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Visibility">Visibility of contract.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template for other contracts.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Set Visibility",
			"Sets the visibility of an existing contract model, and if the contract can " +
			"act as a template or not.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> SetVisibility(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpParameter("Visibility", "Visibility of contract.")]
			[McpEnumValue(ContractVisibility.CreatorAndParts, "Only the creator and its parties can see the contract.")]
			[McpEnumValue(ContractVisibility.DomainAndParts, "Only users connected to the same domain as the contract, and the parties of the contract, can see the contract.")]
			[McpEnumValue(ContractVisibility.Public, "Everyone can see the contract, if they have the identifier. The contract is not searchable.")]
			[McpEnumValue(ContractVisibility.PublicSearchable, "Everyone can see the contract, and the contract is searchable.")]
			ContractVisibility Visibility,

			[McpParameter("Can act as Template", "If the contract can act as a template for other contracts.")]
			bool CanActAsTemplate)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new XmlResponse(Info.Error);

			Info.Contract!.Visibility = Visibility;
			Info.Contract.CanActAsTemplate = CanActAsTemplate;

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Contract visibility successfully set.");
		}

		/// <summary>
		/// MCP Server Tool to set the life cycle of an existing contract model.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Duration">Duration of the contract, counted from the time it gets 
		/// signed and legally binding.</param>
		/// <param name="ArchiveRequired">The time the contract is archived, once its 
		/// duration elapses.</param>
		/// <param name="ArchiveOptional">Any additional time the contract is archived, 
		/// once its required archiving time elapses. During this time, the contract can 
		/// be deleted.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Set Life Cycle",
			"Sets the life cycle of an existing contract model.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> SetLifeCycle(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpParameter("Duration", "Duration of the contract, counted from the time it gets signed and legally binding. ISO 8601 format, for example P1Y6M for one year and six months, or P30D for 30 days.")]
			Duration Duration,

			[McpParameter("Required Archiving Time", "The time the contract is archived, once its duration elapses. ISO 8601 format, for example P2Y for two years, or PT0S for no time.")]
			Duration ArchiveRequired,

			[McpParameter("Optional Archiving Time", "Any additional time the contract is archived, once its required archiving time elapses. During this time, the contract can be deleted. ISO 8601 format, for example P1Y for one year, or PT0S for no time.")]
			Duration ArchiveOptional)
		{
			if (Duration <= Duration.Zero)
				return new GenericResponse(false, "Duration must be positive.");

			if (ArchiveRequired < Duration.Zero)
				return new GenericResponse(false, "Required archiving time must be zero or positive.");

			if (ArchiveOptional < Duration.Zero)
				return new GenericResponse(false, "Optional archiving time must be zero or positive.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new XmlResponse(Info.Error);

			Info.Contract!.Duration = Duration;
			Info.Contract.ArchiveRequired = ArchiveRequired;
			Info.Contract.ArchiveOptional = ArchiveOptional;

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Contract life cycle successfully set.");
		}

		/// <summary>
		/// MCP Server Tool to set the times when the contract may receive signatures.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="SignAfter">Signatures may only be received after this point in 
		/// time (in UTC), if defined.</param>
		/// <param name="SignBefore">Signatures may only be received until this point in
		/// time (in UTC), if defined.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Set Signature Times",
			"Sets the times when the contract may receive signatures.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> SetSignatureTimes(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpParameter("Sign After", "Signatures may only be received after this point in time (in UTC), if defined.")]
			DateTime? SignAfter,

			[McpParameter("Sign Before", "Signatures may only be received until this point in time (in UTC), if defined.")]
			DateTime? SignBefore)
		{
			DateTime NowUtc = DateTime.UtcNow;

			if (SignAfter.HasValue)
			{
				SignAfter = SignAfter.Value.ToUniversalTime();
				if (SignAfter.Value < NowUtc)
					return new GenericResponse(false, "Signature time stamps must be set in the future, or be omitted.");
			}

			if (SignBefore.HasValue)
			{
				SignBefore = SignBefore.Value.ToUniversalTime();
				if (SignBefore.Value < NowUtc)
					return new GenericResponse(false, "Signature time stamps must be set in the future, or be omitted.");

				if (SignAfter.HasValue && SignBefore.Value <= SignAfter.Value)
					return new GenericResponse(false, "Signature time stamps cannot be set in the reverse time order.");
			}

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new XmlResponse(Info.Error);

			Info.Contract!.SignAfter = SignAfter;
			Info.Contract!.SignBefore = SignBefore;

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Contract signature times successfully set.");
		}

		/// <summary>
		/// MCP Server Tool to get all information in the header of a contract being constructed.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Get Contract Header",
			"Gets all information in the header of a contract being constructed.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<ContractHeaderResponse> GetContractHeader(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new ContractHeaderResponse(Info.Error);

			return new ContractHeaderResponse(Info.Contract!,
				"Contract header successfully retrieved.");
		}

		#endregion

		#region Content Formats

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
				return new XmlResponse("User not authenticated.");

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
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new MarkdownResponse(Info.Error);

			Markdown = await ReduceMarkdown(Markdown, Info.Contract!);

			return new MarkdownResponse(Markdown, "Markdown successfully reduced.");
		}

		private async Task<ContractInfo> TryGetContract(IJsonRpcCall Call, string ModelName)
		{
			Session? Session = await this.TryGetMcpSession(Call);
			if (Session is null)
				return new ContractInfo("No MCP session.");

			if (!this.TryGetFilePath(Call, ModelName, out string? FilePath,
				out GenericResponse? Error))
			{
				return new ContractInfo(Error.Message);
			}

			if (!File.Exists(FilePath))
				return new ContractInfo("A file with that name does not exist.");

			string Xml = await Runtime.IO.Files.ReadAllTextAsync(FilePath);
			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};
			Doc.LoadXml(Xml);
			XML.AssertNestingDepth(Doc);

			ContractsClient? Client = await this.identityMcpServer.GetClient(Call,
				Call.User, Session, true);

			if (Client is null)
				return new ContractInfo("Unable to get access to Contracts Client.");

			ParsedContract Parsed = await Networking.XMPP.Contracts.Contract.Parse(Doc, Client);

			if (Parsed.Contract is null)
				return new ContractInfo("Model name does not represent a Contract XML file.");

			return new ContractInfo(Parsed.Contract, Client, Session, Xml, FilePath);
		}

		private class ContractInfo
		{
			public Networking.XMPP.Contracts.Contract? Contract;
			public ContractsClient? Client;
			public Session? Session;
			public bool HasError;
			public string Error;
			public string Xml;
			public string FilePath;

			public ContractInfo(Networking.XMPP.Contracts.Contract? Contract,
				ContractsClient? Client, Session? Session, string Xml, string FilePath)
			{
				this.Contract = Contract;
				this.Client = Client;
				this.Session = Session;
				this.Xml = Xml;
				this.FilePath = FilePath;
				this.HasError = false;
				this.Error = string.Empty;
			}

			public ContractInfo(string Error)
			{
				this.Contract = null;
				this.Client = null;
				this.Session = null;
				this.HasError = true;
				this.Error = Error;
				this.Xml = string.Empty;
				this.FilePath = string.Empty;
			}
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

		#endregion

		#region Getting Contract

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
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<XmlResponse> GetContractXml(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new XmlResponse(Info.Error);

			return new XmlResponse(Info.Xml, "Contract XML successfully retrieved.");
		}

		#endregion

		#region Uploading Contract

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
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<ContractResponse> UploadContract(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new ContractResponse(Info.Error);

			Networking.XMPP.Contracts.Contract Contract = await Info.Client!.CreateContractAsync(
				Info.Contract!.ForMachines,
				Info.Contract.ForHumans,
				Info.Contract.Roles,
				Info.Contract.Parts,
				Info.Contract.Parameters,
				Info.Contract.Visibility,
				Info.Contract.PartsMode,
				Info.Contract.Duration,
				Info.Contract.ArchiveRequired,
				Info.Contract.ArchiveOptional,
				Info.Contract.SignAfter,
				Info.Contract.SignBefore,
				Info.Contract.CanActAsTemplate);

			return new ContractResponse(Contract, "Contract successfully uploaded.");
		}

		#endregion

		#region Machine Instructions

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
		[RequiredPrivilege(CreatePrivilege)]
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

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};

			try
			{
				Doc.LoadXml(Xml);
				XML.AssertNestingDepth(Doc);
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

			Info.Contract!.ForMachines = Doc.DocumentElement;

			await this.Save(Info.Contract, Info.FilePath);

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
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<XmlResponse> GetMachineInstructions(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new XmlResponse(Info.Error);

			return new XmlResponse(Info.Contract!.ForMachines.OuterXml, "Machine instructions successfully retrieved.");
		}

		#endregion

		#region Human instructions

		/// <summary>
		/// MCP Server Tool to set human-readable instructions on a contract model being built. Parts of the human-readable text can be set, by providing section, subsection, subsubsection and subsubsubsection indices into the existing human-readable instructions to identify the section to set.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Text">Human-readable instructions to set in the contract for the
		/// specific language. The instructions must be either Markdown or XML. If the
		/// instructions are markdown, it is reduced before being set.</param>
		/// <param name="Language">ISO 639-1 language code.</param>
		/// <param name="TextType">If text is Markdown or XML.</param>
		/// <param name="Section">1-based section index (first section=1, second section=2,
		/// etc.), if only that section is to be set.</param>
		/// <param name="SubSection">1-based subsection index (first subsection=1, second 
		/// subsection=2, etc.), if only that subsection is to be set. Requires the section 
		/// index to be defined.</param>
		/// <param name="SubSubSection">1-based subsubsection index (first subsubsection=1,
		/// second subsubsection=2, etc.), if only that subsubsection is to be set. 
		/// Requires the section and subsection indices to be defined.</param>
		/// <param name="SubSubSubSection">1-based subsubsubsection index (first 
		/// subsubsubsection=1, second subsubsubsection=2, etc.), if only that 
		/// subsubsubsection is to be set. Requires the section, subsection and 
		/// subsubsection indices to be defined.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Set Human Instructions",
			"Sets the human-readable instructions on a contract model being built. Parts of the human-readable text can be set, by providing section, subsection, subsubsection and subsubsubsection indices into the existing human-readable instructions to identify the section to set.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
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
			TextType TextType,

			[McpIntegerParameter("Section", "1-based section index (first section=1, second section=2, etc.), if only that section is to be set.", 1, null)]
			int? Section,

			[McpIntegerParameter("Subsection", "1-based subsection index (first subsection=1, second subsection=2, etc.), if only that subsection is to be set. Requires the section index to be defined.", 1, null)]
			int? SubSection,

			[McpIntegerParameter("Subsubsection", "1-based subsubsection index (first subsubsection=1, second subsubsection=2, etc.), if only that subsubsection is to be set. Requires the section and subsection indices to be defined.", 1, null)]
			int? SubSubSection,

			[McpIntegerParameter("Subsubsubsection", "1-based subsubsubsection index (first subsubsubsection=1, second subsubsubsection=2, etc.), if only that subsubsubsection is to be set. Requires the section, subsection and subsubsection indices to be defined.", 1, null)]
			int? SubSubSubSection)
		{
			if ((SubSubSubSection.HasValue && !SubSubSection.HasValue) ||
				(SubSubSection.HasValue && !SubSection.HasValue) ||
				(SubSection.HasValue && !Section.HasValue))
			{
				return new GenericResponse(false, "Inconsistent use of sub*section indices.");
			}

			if ((SubSubSubSection.HasValue && SubSubSubSection.Value <= 0) ||
				(SubSubSection.HasValue && SubSubSection.Value <= 0) ||
				(SubSection.HasValue && SubSection.Value <= 0) ||
				(Section.HasValue && Section.Value <= 0))
			{
				return new GenericResponse(false, "Section indices must be positive.");
			}

			if (TextType == TextType.Xml &&
				!XML.IsValidXml(Text, true, true, false, false, false, false))
			{
				return new GenericResponse(false, "Invalid XML.");
			}

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			if (TextType == TextType.Markdown)
			{
				Text = await MarkdownToXml(Text);
				TextType = TextType.Xml;
			}

			if (TextType != TextType.Xml)
				return new GenericResponse(false, "Unrecognized text type: " + TextType.ToString());

			HumanReadableText ParsedText;

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};

			try
			{
				Doc.LoadXml(Text);
				XML.AssertNestingDepth(Doc);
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

			if (Section.HasValue)
			{
				HumanReadableText? SelectedLanguage = null;

				foreach (HumanReadableText PrevText in Info.Contract!.ForHumans)
				{
					if (PrevText.Language == Language)
					{
						SelectedLanguage = PrevText;
						break;
					}
				}

				if (SelectedLanguage is null)
				{
					return new GenericResponse(false, "Human-readable instructions for " +
						"language `" + Language + "` not found. Start by setting a " +
						"basic outline or disposition of the text, and then edit the " +
						"individual sections.");
				}

				Section? SelectedSection = FindSection(SelectedLanguage.Body, Section.Value);
				if (SelectedSection is null)
					return new GenericResponse(false, "Section not found.");

				if (SubSection.HasValue)
				{
					SelectedSection = FindSection(SelectedSection.Body, SubSection.Value);
					if (SelectedSection is null)
						return new GenericResponse(false, "Subsection not found.");
				}

				if (SubSubSection.HasValue)
				{
					SelectedSection = FindSection(SelectedSection.Body, SubSubSection.Value);
					if (SelectedSection is null)
						return new GenericResponse(false, "Subsubsection not found.");
				}

				if (SubSubSubSection.HasValue)
				{
					SelectedSection = FindSection(SelectedSection.Body, SubSubSubSection.Value);
					if (SelectedSection is null)
						return new GenericResponse(false, "Subsubsubsection not found.");
				}

				SelectedSection.Body = ParsedText.Body;
			}
			else
			{
				ChunkedList<HumanReadableText> Texts = new ChunkedList<HumanReadableText>();
				bool Added = false;

				foreach (HumanReadableText PrevText in Info.Contract!.ForHumans)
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

				Info.Contract.ForHumans = Texts.ToArray();
			}

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Human-readable instructions successfully " +
				"set in Contract Model for language '" + Language + "'.");
		}

		private static Section? FindSection(BlockElement[] Body, int Index)
		{
			foreach (BlockElement Element in Body)
			{
				if (Element is Section Section && (--Index) == 0)
					return Section;
			}

			return null;
		}

		/// <summary>
		/// MCP Server Tool to adds a section to the human-readable instructions in a 
		/// contract model being built. Subsections can be added, by providing section, 
		/// subsection or subsubsection indices into the existing human-readable 
		/// instructions to identify the section to set.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Text">Human-readable instructions to set in the contract for the
		/// specific language. The instructions must be either Markdown or XML. If the
		/// instructions are markdown, it is reduced before being set.</param>
		/// <param name="Language">ISO 639-1 language code.</param>
		/// <param name="TextType">If text is Markdown or XML.</param>
		/// <param name="Section">1-based section index (first section=1, second section=2,
		/// etc.), if a subsection to that section is to be added.</param>
		/// <param name="SubSection">1-based subsection index (first subsection=1, second 
		/// subsection=2, etc.), if a subsubsection to that subsection is to be added. 
		/// Requires the section index to be defined.</param>
		/// <param name="SubSubSection">1-based subsubsection index (first subsubsection=1,
		/// second subsubsection=2, etc.), if a subsubsubsection to that subsubsection is 
		/// to be added. Requires the section and subsection indices to be defined.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Human-readable Section",
			"Adds a section to the human-readable instructions in a contract model being " +
			"built. Subsections can be added, by providing section, subsection or " +
			"subsubsection indices into the existing human-readable instructions to " +
			"identify the section to set.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddHumanReadableSection(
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
			TextType TextType,

			[McpIntegerParameter("Section", "1-based section index (first section=1, second section=2, etc.), if a subsection to that section is to be added.", 1, null)]
			int? Section,

			[McpIntegerParameter("Subsection", "1-based subsection index (first subsection=1, second subsection=2, etc.), if a subsubsection to that subsection is to be added. Requires the section index to be defined.", 1, null)]
			int? SubSection,

			[McpIntegerParameter("Subsubsection", "1-based subsubsection index (first subsubsection=1, second subsubsection=2, etc.), if a subsubsubsection to that subsubsection is to be added. Requires the section and subsection indices to be defined.", 1, null)]
			int? SubSubSection)
		{
			if ((SubSubSection.HasValue && !SubSection.HasValue) ||
				(SubSection.HasValue && !Section.HasValue))
			{
				return new GenericResponse(false, "Inconsistent use of sub*section indices.");
			}

			if ((SubSubSection.HasValue && SubSubSection.Value <= 0) ||
				(SubSection.HasValue && SubSection.Value <= 0) ||
				(Section.HasValue && Section.Value <= 0))
			{
				return new GenericResponse(false, "Section indices must be positive.");
			}

			if (TextType == TextType.Xml &&
				!XML.IsValidXml(Text, true, true, false, false, false, false))
			{
				return new GenericResponse(false, "Invalid XML.");
			}

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			if (TextType == TextType.Markdown)
			{
				Text = await MarkdownToXml(Text);
				TextType = TextType.Xml;
			}

			if (TextType != TextType.Xml)
				return new GenericResponse(false, "Unrecognized text type: " + TextType.ToString());

			Section? ParsedSection;

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};

			try
			{
				Doc.LoadXml(Text);
				XML.AssertNestingDepth(Doc);
			}
			catch (Exception ex)
			{
				return new GenericResponse(false, "Invalid human-readable XML: " + ex.Message);
			}

			try
			{
				HumanReadableText ParsedText = HumanReadableText.Parse(Doc.DocumentElement);

				if (ParsedText.Body.Length != 1 ||
					(ParsedSection = ParsedText.Body[0] as Section) is null)
				{
					if (TextType == TextType.Markdown)
					{
						return new GenericResponse(false, "Text does not represent a section. " +
							"In Markdown, a section contains a level-1 header, followed by an " +
							"empty row, followed by a body.");
					}
					else
						return new GenericResponse(false, "Text does not represent a section.");
				}
			}
			catch (Exception ex)
			{
				return new GenericResponse(false, "Invalid human-readable XML: " + ex.Message);
			}

			if (Section.HasValue)
			{
				HumanReadableText? SelectedLanguage = null;

				foreach (HumanReadableText PrevText in Info.Contract!.ForHumans)
				{
					if (PrevText.Language == Language)
					{
						SelectedLanguage = PrevText;
						break;
					}
				}

				if (SelectedLanguage is null)
				{
					return new GenericResponse(false, "Human-readable instructions for " +
						"language `" + Language + "` not found. Start by setting a " +
						"basic outline or disposition of the text, and then edit the " +
						"individual sections.");
				}

				Section? SelectedSection = FindSection(SelectedLanguage.Body, Section.Value);
				if (SelectedSection is null)
					return new GenericResponse(false, "Section not found.");

				if (SubSection.HasValue)
				{
					SelectedSection = FindSection(SelectedSection.Body, SubSection.Value);
					if (SelectedSection is null)
						return new GenericResponse(false, "Subsection not found.");
				}

				if (SubSubSection.HasValue)
				{
					SelectedSection = FindSection(SelectedSection.Body, SubSubSection.Value);
					if (SelectedSection is null)
						return new GenericResponse(false, "Subsubsection not found.");
				}

				SelectedSection.Body = SelectedSection.Body.Join(ParsedSection);
			}
			else
			{
				ChunkedList<HumanReadableText> Texts = new ChunkedList<HumanReadableText>();
				bool Added = false;

				foreach (HumanReadableText PrevText in Info.Contract!.ForHumans)
				{
					Texts.Add(PrevText);

					if (PrevText.Language == Language)
					{
						PrevText.Body = PrevText.Body.Join(ParsedSection);
						Added = true;
					}
				}

				if (!Added)
				{
					Texts.Add(new HumanReadableText()
					{
						Language = Language,
						Body = new BlockElement[] { ParsedSection }
					});
				}

				Info.Contract.ForHumans = Texts.ToArray();
			}

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Section successfully added to " +
				"human-readable instructions for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to delete a section from the human-readable instructions in a 
		/// contract model being built. The section to delete is identified by providing 
		/// section, subsection, subsubsection, or subsubsubsection indices into the 
		/// existing human-readable instructions.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Language">ISO 639-1 language code.</param>
		/// <param name="Section">1-based section index (first section=1, second section=2, etc.), identifying a section where the deletion is to occur.</param>
		/// <param name="SubSection">1-based subsection index (first subsection=1, second subsection=2, etc.), identifying a subsection where the deletion is to occur.</param>
		/// <param name="SubSubSection">1-based subsubsection index (first subsubsection=1, second subsubsection=2, etc.), identifying a subsubsection where the deletion is to occur. Requires the subsection index to be defined.</param>
		/// <param name="SubSubSubSection">1-based subsubsubsection index (first subsubsubsection=1, second subsubsubsection=2, etc.), identifying a subsubsubsection where the deletion is to occur. Requires the subsubsection and subsection indices to be defined.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Delete Human-readable Section",
			"Deletes a section from the human-readable instructions in a contract model " +
			"being built. The section to delete is identified by providing section, " +
			"subsection, subsubsection, or subsubsubsection indices into the existing " +
			"human-readable instructions.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> DeleteHumanReadableSection(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Language", "ISO 639-1 language code of the human-readable text. The text only replaces the existing version (if any) for that language.")]
			string Language,

			[McpIntegerParameter("Section", "1-based section index (first section=1, second section=2, etc.), identifying a section where the deletion is to occur.", 1, null)]
			int Section,

			[McpIntegerParameter("Subsection", "1-based subsection index (first subsection=1, second subsection=2, etc.), identifying a subsection where the deletion is to occur.", 1, null)]
			int? SubSection,

			[McpIntegerParameter("Subsubsection", "1-based subsubsection index (first subsubsection=1, second subsubsection=2, etc.), identifying a subsubsection where the deletion is to occur. Requires the subsection index to be defined.", 1, null)]
			int? SubSubSection,

			[McpIntegerParameter("Subsubsubsection", "1-based subsubsubsection index (first subsubsubsection=1, second subsubsubsection=2, etc.), identifying a subsubsubsection where the deletion is to occur. Requires the subsubsection and subsection indices to be defined.", 1, null)]
			int? SubSubSubSection)
		{
			if ((SubSubSubSection.HasValue && !SubSubSection.HasValue) ||
				(SubSubSection.HasValue && !SubSection.HasValue))
			{
				return new GenericResponse(false, "Inconsistent use of sub*section indices.");
			}

			if ((SubSubSubSection.HasValue && SubSubSubSection.Value <= 0) ||
				(SubSubSection.HasValue && SubSubSection.Value <= 0) ||
				(SubSection.HasValue && SubSection.Value <= 0) ||
				Section <= 0)
			{
				return new GenericResponse(false, "Section indices must be positive.");
			}

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			Blocks? Parent = null;
			HumanReadableText? SelectedLanguage = null;

			foreach (HumanReadableText PrevText in Info.Contract!.ForHumans)
			{
				if (PrevText.Language == Language)
				{
					Parent = SelectedLanguage = PrevText;
					break;
				}
			}

			if (SelectedLanguage is null)
			{
				return new GenericResponse(false, "Human-readable instructions for " +
					"language `" + Language + "` not found.");
			}

			Section? SelectedSection = FindSection(SelectedLanguage.Body, Section);
			if (SelectedSection is null)
				return new GenericResponse(false, "Section not found.");

			if (SubSection.HasValue)
			{
				Parent = SelectedSection;
				SelectedSection = FindSection(SelectedSection.Body, SubSection.Value);
				if (SelectedSection is null)
					return new GenericResponse(false, "Subsection not found.");
			}

			if (SubSubSection.HasValue)
			{
				Parent = SelectedSection;
				SelectedSection = FindSection(SelectedSection.Body, SubSubSection.Value);
				if (SelectedSection is null)
					return new GenericResponse(false, "Subsubsection not found.");
			}

			if (SubSubSubSection.HasValue)
			{
				Parent = SelectedSection;
				SelectedSection = FindSection(SelectedSection.Body, SubSubSubSection.Value);
				if (SelectedSection is null)
					return new GenericResponse(false, "Subsubsubsection not found.");
			}

			ChunkedList<BlockElement> Remaining = new ChunkedList<BlockElement>();

			foreach (BlockElement Element in Parent!.Body)
			{
				if (Element != SelectedSection)
					Remaining.Add(Element);
			}

			Parent.Body = Remaining.ToArray();

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Section successfully deleted from " +
				"human-readable instructions for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to get human-readable instructions in a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Language">ISO 639-1 language code of the text to get.</param>
		/// <param name="TextType">If text should be returned as Markdown or XML.</param>
		/// <param name="OnlySectionHeaders">If set to true, only section headers are 
		/// returned.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Get Human Instructions",
			"Gets the human-readable instructions on a contract model being built.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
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
			TextType TextType,

			[McpParameter("Only Section Headers", "If set to true, only section headers are returned.")]
			bool OnlySectionHeaders = false)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new TextResponse(Info.Error);

			foreach (HumanReadableText Text in Info.Contract!.ForHumans)
			{
				if (Text.Language == Language)
				{
					if (OnlySectionHeaders)
						StripNonHeaders(Text);

					string? Result = await Transform(Text, TextType, Info.Contract);
					if (Result is null)
						return new TextResponse("Unrecognized text type: " + TextType.ToString());

					return new TextResponse(Result);
				}
			}

			return new TextResponse("No text for language '" + Language +
				"' defined in the contract model.");
		}

		private static void StripNonHeaders(Blocks Text)
		{
			ChunkedList<BlockElement> Elements = new ChunkedList<BlockElement>();

			foreach (BlockElement Element in Text.Body)
			{
				if (Element is Section Section)
				{
					Elements.Add(Section);
					StripNonHeaders(Section);
				}
			}

			Text.Body = Elements.ToArray();
		}

		private static async Task<string?> Transform(HumanReadableText Text,
			TextType TextType, Networking.XMPP.Contracts.Contract Contract)
		{
			switch (TextType)
			{
				case TextType.Markdown:
					return await Text.GenerateMarkdown(Contract);

				case TextType.Xml:
					StringBuilder sb = new StringBuilder();
					Text.Serialize(sb);
					return sb.ToString();

				default:
					return null;
			}
		}

		#endregion

		#region Roles

		/// <summary>
		/// MCP Server Tool to add a role to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="RoleName">Name of the role to add.</param>
		/// <param name="MinCount">Minimum number of signatures required for this role for 
		/// the contract to be legally binding.</param>
		/// <param name="MaxCount">Maximum number of signatures required for this role for 
		/// the contract to be legally binding. Must be larger or equal to the minimum count.</param>
		/// <param name="CanRevoke">If parties signing under this role are allowed to 
		/// revoke their signatures once the contract has been signed.</param>
		/// <param name="Description">Human-readable description for the role, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Role",
			"Adds a role to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddRole(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Role Name", "Name of the role to add.", 1, 256)]
			string RoleName,

			[McpIntegerParameter("Minimum Count", "Minimum number of signatures required for this role for the contract to be legally binding.", 1, null)]
			int MinCount,

			[McpIntegerParameter("Maximum Count", "Maximum number of signatures required for this role for the contract to be legally binding. Must be larger or equal to the minimum count.", 1, null)]
			int MaxCount,

			[McpParameter("Can Revoke", "If parties signing under this role are allowed to revoke their signatures once the contract has been signed.")]
			bool CanRevoke,

			[McpStringParameter("Description", "Human-readable description for the role, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(RoleName))
				return new GenericResponse(false, "Empty role name.");

			if (RoleName != RoleName.Trim())
				return new GenericResponse(false, "Role name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Role Role in Info.Contract!.Roles)
			{
				if (string.Compare(Role.Name, RoleName, true) == 0)
					return new GenericResponse(false, "Role with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Roles = Info.Contract.Roles.Join(
				new Role()
				{
					Name = RoleName,
					MinCount = MinCount,
					MaxCount = MaxCount,
					CanRevoke = CanRevoke,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Role successfully added for language '" + Language + "'.");
		}

		private static async Task<DescriptionInfo> PrepareDescription(string Description,
			string Language, TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(Description))
				return new DescriptionInfo("Empty description.");

			if (TextType == TextType.Markdown)
			{
				Description = await MarkdownToXml(Description);
				TextType = TextType.Xml;
			}

			if (TextType != TextType.Xml)
				return new DescriptionInfo("Unrecognized text type: " + TextType.ToString());

			HumanReadableText ParsedText;

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};

			try
			{
				Doc.LoadXml(Description);
				XML.AssertNestingDepth(Doc);
			}
			catch (Exception ex)
			{
				return new DescriptionInfo("Invalid human-readable XML: " + ex.Message);
			}

			try
			{
				ParsedText = HumanReadableText.Parse(Doc.DocumentElement);
				ParsedText.Language = Language;
			}
			catch (Exception ex)
			{
				return new DescriptionInfo("Invalid human-readable XML: " + ex.Message);
			}

			return new DescriptionInfo(ParsedText);
		}

		private class DescriptionInfo
		{
			public HumanReadableText? ParsedText;
			public bool HasError;
			public string Error;

			public DescriptionInfo(HumanReadableText ParsedText)
			{
				this.ParsedText = ParsedText;
				this.HasError = false;
				this.Error = string.Empty;
			}

			public DescriptionInfo(string Error)
			{
				this.ParsedText = null;
				this.HasError = true;
				this.Error = Error;
			}
		}

		/// <summary>
		/// MCP Server Tool to set or add a role description using for a specific language
		/// in a contract model being built. If the language is not defined for the role,
		/// the description is added. If the language is defined, the new description
		/// replaces the old.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="RoleName">Name of the role to add.</param>
		/// <param name="Description">Human-readable description for the role, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Set Role Description",
			"Sets or adds a role description using for a specific language in a " +
			"contract model being built. If the language is not defined for the role, " +
			"the description is added. If the language is defined, the new description " +
			"replaces the old.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> SetRoleDescription(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Role Name", "Name of the role to add.", 1, 256)]
			string RoleName,

			[McpStringParameter("Description", "Human-readable description for the role, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			if (TextType == TextType.Markdown)
			{
				Description = await MarkdownToXml(Description);
				TextType = TextType.Xml;
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			foreach (Role Role in Info.Contract!.Roles)
			{
				if (string.Compare(Role.Name, RoleName, true) == 0)
				{
					ChunkedList<HumanReadableText> Texts = new ChunkedList<HumanReadableText>();
					bool Added = false;

					foreach (HumanReadableText PrevText in Role.Descriptions)
					{
						if (PrevText.Language == Language)
						{
							Texts.Add(Info2.ParsedText!);
							Added = true;
						}
						else
							Texts.Add(PrevText);
					}

					if (!Added)
						Texts.Add(Info2.ParsedText!);

					Role.Descriptions = Texts.ToArray();

					await this.Save(Info.Contract, Info.FilePath);

					return new GenericResponse(true, "Description successfully added for role in language '" + Language + "'.");
				}
			}

			return new GenericResponse(false, "Role not found in contract.");
		}

		/// <summary>
		/// MCP Server Tool to delete a role from a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="RoleName">Name of the role to add.</param>
		[McpServerTool(
			"Delete Role",
			"Deletes a role from a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> DeleteRole(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Role Name", "Name of the role to add.", 1, 256)]
			string RoleName)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			ChunkedList<Role> Roles = new ChunkedList<Role>();
			bool Found = false;

			foreach (Role Role in Info.Contract!.Roles)
			{
				if (string.Compare(Role.Name, RoleName, true) == 0)
					Found = true;
				else
					Roles.Add(Role);
			}

			if (!Found)
				return new GenericResponse(false, "Role not found in contract.");

			Info.Contract.Roles = Roles.ToArray();

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Role successfully deleted.");
		}

		/// <summary>
		/// MCP Server Tool to get a role from a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="RoleName">Name of the role to add.</param>
		/// <param name="TextType">If text should be returned as Markdown or XML.</param>
		[McpServerTool(
			"Get Role",
			"Gets a role from a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<RoleResponse> GetRole(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Role Name", "Name of the role to add.", 1, 256)]
			string RoleName,

			[McpParameter("Text Type", "If text should be returned as Markdown or XML.")]
			[McpEnumValue(TextType.Markdown, "Text should be returned in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text should be returned in XML format")]
			TextType TextType)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new RoleResponse(Info.Error);

			foreach (Role Role in Info.Contract!.Roles)
			{
				if (string.Compare(Role.Name, RoleName, true) == 0)
				{
					ChunkedList<string> Descriptions = new ChunkedList<string>();

					foreach (HumanReadableText Text in Role.Descriptions)
					{
						string? Result = await Transform(Text, TextType, Info.Contract);
						if (Result is null)
							return new RoleResponse("Unrecognized text type: " + TextType.ToString());

						Descriptions.Add(Result);
					}

					return new RoleResponse(Role.Name, Role.MinCount, Role.MaxCount,
						Role.CanRevoke, Descriptions.ToArray(), TextType,
						"Role successfully retrieved.");
				}
			}

			return new RoleResponse("Role not found.");
		}

		/// <summary>
		/// MCP Server Tool to get a list of role names defined in a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		[McpServerTool(
			"Get Roles",
			"Gets a list of role names defined in a contract model being built.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<RolesResponse> GetRoles(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new RolesResponse(Info.Error);

			ChunkedList<string> Roles = new ChunkedList<string>();

			foreach (Role Role in Info.Contract!.Roles)
				Roles.Add(Role.Name);

			return new RolesResponse(Roles.ToArray(), "Roles successfully retrieved.");
		}

		#endregion

		#region Parties

		/// <summary>
		/// MCP Server Tool to set the mode in which parties in a contract are defined.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="PartiesMode">How parties in the contract are defined.</param>
		[McpServerTool(
			"Set Parties Mode",
			"Sets the mode in which parties in a contract are defined.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> SetPartiesMode(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parts Mode", "How parties in the contract are defined.", 1, 256)]
			[McpEnumValue(ContractParts.Open, "Contract is open. Anyone can sign.")]
			[McpEnumValue(ContractParts.TemplateOnly, "Contract is only a template. No-one can sign.")]
			[McpEnumValue(ContractParts.ExplicitlyDefined, "Only explicitly defined parties can sign.")]
			ContractParts PartiesMode)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			if (Info.Contract!.PartsMode == PartiesMode)
			{
				return new GenericResponse(true, "Contract already in parties mode `" +
					PartiesMode.ToString() + "`. No change necessary.");
			}

			Info.Contract.PartsMode = PartiesMode;

			switch (PartiesMode)
			{
				case ContractParts.Open:
				case ContractParts.TemplateOnly:
					Info.Contract.Parts = null;
					break;

				case ContractParts.ExplicitlyDefined:
					Info.Contract.Parts ??= Array.Empty<Part>();
					break;
			}

			await this.Save(Info.Contract, Info.FilePath);

			if ((Info.Contract.Parts?.Length ?? -1) == 0)
			{
				return new GenericResponse(true, "Parties Mode successfully changed. " +
					"Explicitly defined parties must now be added.");
			}
			else
				return new GenericResponse(true, "Parties Mode successfully changed.");
		}

		/// <summary>
		/// MCP Server Tool to add a party to a contract being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Role">Role of the party to add.</param>
		/// <param name="LegalId">Legal Identifier of the party to add. The identifier 
		/// may be prefixed with the iotid URI scheme, but is not required to.</param>
		[McpServerTool(
			"Add Party",
			"Adds a party to a contract being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddParty(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Role", "Role of the party to add.")]
			string Role,

			[McpStringParameter("Legal ID", "Legal Identifier of the party to add. The " +
			"identifier may be prefixed with the iotid URI scheme, but is not required " +
			"to.")]
			string LegalId)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			if (LegalId.StartsWith("iotid:"))
				LegalId = LegalId[6..];

			if (!(Info.Contract!.Parts is null))
			{
				foreach (Part Part in Info.Contract.Parts)
				{
					if (string.Compare(Part.Role, Role, true) == 0 &&
						string.Compare(Part.LegalId, LegalId, true) == 0)
					{
						return new GenericResponse(false, "Party already defined.");
					}
				}
			}

			bool ModeSwitched = Info.Contract.PartsMode != ContractParts.ExplicitlyDefined;

			if (ModeSwitched)
			{
				Info.Contract.PartsMode = ContractParts.ExplicitlyDefined;
				Info.Contract.Parts ??= Array.Empty<Part>();
			}

			Info.Contract.Parts = Info.Contract.Parts.Join(new Part()
			{
				Role = Role,
				LegalId = LegalId
			});

			await this.Save(Info.Contract, Info.FilePath);

			if (ModeSwitched)
			{
				return new GenericResponse(true, "Party successfully added. " +
					"Parties mode set to explicitly defined.");
			}
			else
				return new GenericResponse(true, "Party successfully added.");
		}

		/// <summary>
		/// MCP Server Tool to delete a party from a contract being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Role">Role of the party to delete.</param>
		/// <param name="LegalId">Legal Identifier of the party to delete. The identifier 
		/// may be prefixed with the iotid URI scheme, but is not required to.</param>
		[McpServerTool(
			"Delete Party",
			"Deletes a party to a contract being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> DeleteParty(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Role", "Role of the party to delete.")]
			string Role,

			[McpStringParameter("Legal ID", "Legal Identifier of the party to delete. " +
			"The identifier may be prefixed with the iotid URI scheme, but is not " +
			"required to.")]
			string LegalId)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			if (LegalId.StartsWith("iotid:"))
				LegalId = LegalId[6..];

			if (Info.Contract!.Parts is null)
				return new GenericResponse(false, "Parties not explicitly defined.");

			ChunkedList<Part> Parties = new ChunkedList<Part>();
			bool Deleted = false;

			foreach (Part Part in Info.Contract.Parts)
			{
				if (string.Compare(Part.Role, Role, true) == 0 &&
					string.Compare(Part.LegalId, LegalId, true) == 0)
				{
					Deleted = true;
				}
				else
					Parties.Add(Part);
			}

			if (!Deleted)
				return new GenericResponse(false, "Party not found in contract.");

			Info.Contract.Parts = Parties.ToArray();

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Party successfully deleted.");
		}

		/// <summary>
		/// MCP Server Tool to get a list of explicit party definitions in a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		[McpServerTool(
			"Get Parties",
			"Gets a list of explicit party definitions in a contract model being built.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<PartiesResponse> GetParties(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new PartiesResponse(Info.Error);

			ChunkedList<Party> Parties = new ChunkedList<Party>();

			foreach (Part Part in Info.Contract!.Parts)
				Parties.Add(new Party(Part.Role, Part.LegalId));

			return new PartiesResponse(Parties.ToArray(), "Parties successfully retrieved.");
		}

		#endregion

		#region Parameters

		/// <summary>
		/// MCP Server Tool to add a string-valued parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Value">Optional predefined value of the parameter.</param>
		/// <param name="RegEx">Optional regular expression used to validate the value of
		/// the parameter.</param>
		/// <param name="Min">Optional minimum value of the parameter.</param>
		/// <param name="MinIncluded">If the optional minimum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Max">Optional maximum value of the parameter.</param>
		/// <param name="MaxIncluded">If the optional maximum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="MinLength">Optional minimum length of the value of the parameter.</param>
		/// <param name="MaxLength">Optional maximum length of the value of the parameter.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add String Parameter",
			"Adds a string-valued parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddStringParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpStringParameter("Value", "Optional predefined value of the parameter.")]
			string? Value,

			[McpStringParameter("RegEx", "Optional regular expression used to validate the value of the parameter.")]
			string? RegEx,

			[McpStringParameter("Minimum Value", "Optional minimum value of the parameter.")]
			string? Min,

			[McpParameter("Minimum Value Included", "If the optional minimum value of the parameter is included in the valid range.")]
			bool MinIncluded,

			[McpStringParameter("Maximum Value", "Optional maximum value of the parameter.")]
			string? Max,

			[McpParameter("Maximum Value", "If the optional maximum value of the parameter is included in the valid range.")]
			bool MaxIncluded,

			[McpIntegerParameter("Minimum Length", "Optional minimum length of the value of the parameter.")]
			int? MinLength,

			[McpIntegerParameter("Maximum Length", "Optional maximum length of the value of the parameter.")]
			int? MaxLength,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new StringParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Value = Value,
					RegEx = RegEx,
					Min = Min,
					Max = Max,
					MinIncluded = MinIncluded,
					MaxIncluded = MaxIncluded,
					MinLength = MinLength,
					MaxLength = MaxLength,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "String Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a numerical parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Value">Optional predefined value of the parameter.</param>
		/// <param name="Min">Optional minimum value of the parameter.</param>
		/// <param name="MinIncluded">If the optional minimum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Max">Optional maximum value of the parameter.</param>
		/// <param name="MaxIncluded">If the optional maximum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Numerical Parameter",
			"Adds a numerical parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddNumericalParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpFloatingPointParameter("Value", "Optional predefined value of the parameter.")]
			decimal? Value,

			[McpFloatingPointParameter("Minimum Value", "Optional minimum value of the parameter.")]
			decimal? Min,

			[McpParameter("Minimum Value Included", "If the optional minimum value of the parameter is included in the valid range.")]
			bool MinIncluded,

			[McpFloatingPointParameter("Maximum Value", "Optional maximum value of the parameter.")]
			decimal? Max,

			[McpParameter("Maximum Value", "If the optional maximum value of the parameter is included in the valid range.")]
			bool MaxIncluded,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new NumericalParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Value = Value,
					Min = Min,
					Max = Max,
					MinIncluded = MinIncluded,
					MaxIncluded = MaxIncluded,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Numerical Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a Boolean-valued parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Value">Optional predefined value of the parameter.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Boolean Parameter",
			"Adds a Boolean-valued parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddBooleanParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpFloatingPointParameter("Value", "Optional predefined value of the parameter.")]
			bool? Value,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new BooleanParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Value = Value,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Boolean Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a date parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Value">Optional predefined value of the parameter.</param>
		/// <param name="Min">Optional minimum value of the parameter.</param>
		/// <param name="MinIncluded">If the optional minimum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Max">Optional maximum value of the parameter.</param>
		/// <param name="MaxIncluded">If the optional maximum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Date Parameter",
			"Adds a date parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddDateParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpFloatingPointParameter("Value", "Optional predefined value of the parameter.")]
			DateTime? Value,

			[McpFloatingPointParameter("Minimum Value", "Optional minimum value of the parameter.")]
			DateTime? Min,

			[McpParameter("Minimum Value Included", "If the optional minimum value of the parameter is included in the valid range.")]
			bool MinIncluded,

			[McpFloatingPointParameter("Maximum Value", "Optional maximum value of the parameter.")]
			DateTime? Max,

			[McpParameter("Maximum Value", "If the optional maximum value of the parameter is included in the valid range.")]
			bool MaxIncluded,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			if (Value.HasValue && Value.Value.TimeOfDay != TimeSpan.Zero)
				return new GenericResponse(false, "Date value must not contain a time component.");

			if (Min.HasValue && Min.Value.TimeOfDay != TimeSpan.Zero)
				return new GenericResponse(false, "Date minimum value must not contain a time component.");

			if (Max.HasValue && Max.Value.TimeOfDay != TimeSpan.Zero)
				return new GenericResponse(false, "Date maximum value must not contain a time component.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new DateParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Value = Value,
					Min = Min,
					Max = Max,
					MinIncluded = MinIncluded,
					MaxIncluded = MaxIncluded,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Date Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a date and time parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Value">Optional predefined value of the parameter.</param>
		/// <param name="Min">Optional minimum value of the parameter.</param>
		/// <param name="MinIncluded">If the optional minimum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Max">Optional maximum value of the parameter.</param>
		/// <param name="MaxIncluded">If the optional maximum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Date and Time Parameter",
			"Adds a date and time parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddDateTimeParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpFloatingPointParameter("Value", "Optional predefined value of the parameter.")]
			DateTime? Value,

			[McpFloatingPointParameter("Minimum Value", "Optional minimum value of the parameter.")]
			DateTime? Min,

			[McpParameter("Minimum Value Included", "If the optional minimum value of the parameter is included in the valid range.")]
			bool MinIncluded,

			[McpFloatingPointParameter("Maximum Value", "Optional maximum value of the parameter.")]
			DateTime? Max,

			[McpParameter("Maximum Value", "If the optional maximum value of the parameter is included in the valid range.")]
			bool MaxIncluded,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new DateTimeParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Value = Value,
					Min = Min,
					Max = Max,
					MinIncluded = MinIncluded,
					MaxIncluded = MaxIncluded,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "DateTime Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a time parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Value">Optional predefined value of the parameter.</param>
		/// <param name="Min">Optional minimum value of the parameter.</param>
		/// <param name="MinIncluded">If the optional minimum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Max">Optional maximum value of the parameter.</param>
		/// <param name="MaxIncluded">If the optional maximum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Time Parameter",
			"Adds a time parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddTimeParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpParameter("Value", "Optional predefined value of the parameter, in the format hh:mm:ss, for example 08:30:00.")]
			TimeSpan? Value,

			[McpParameter("Minimum Value", "Optional minimum value of the parameter, in the format hh:mm:ss, for example 08:30:00.")]
			TimeSpan? Min,

			[McpParameter("Minimum Value Included", "If the optional minimum value of the parameter is included in the valid range.")]
			bool MinIncluded,

			[McpParameter("Maximum Value", "Optional maximum value of the parameter, in the format hh:mm:ss, for example 08:30:00.")]
			TimeSpan? Max,

			[McpParameter("Maximum Value", "If the optional maximum value of the parameter is included in the valid range.")]
			bool MaxIncluded,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new TimeParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Value = Value,
					Min = Min,
					Max = Max,
					MinIncluded = MinIncluded,
					MaxIncluded = MaxIncluded,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Time Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a duration parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Value">Optional predefined value of the parameter.</param>
		/// <param name="Min">Optional minimum value of the parameter.</param>
		/// <param name="MinIncluded">If the optional minimum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Max">Optional maximum value of the parameter.</param>
		/// <param name="MaxIncluded">If the optional maximum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Duration Parameter",
			"Adds a duration parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddDurationParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpParameter("Value", "Optional predefined value of the parameter, in ISO 8601 format, for example P1Y6M.")]
			Duration? Value,

			[McpParameter("Minimum Value", "Optional minimum value of the parameter, in ISO 8601 format, for example P1Y6M.")]
			Duration? Min,

			[McpParameter("Minimum Value Included", "If the optional minimum value of the parameter is included in the valid range.")]
			bool MinIncluded,

			[McpParameter("Maximum Value", "Optional maximum value of the parameter, in ISO 8601 format, for example P1Y6M.")]
			Duration? Max,

			[McpParameter("Maximum Value", "If the optional maximum value of the parameter is included in the valid range.")]
			bool MaxIncluded,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new DurationParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Value = Value,
					Min = Min,
					Max = Max,
					MinIncluded = MinIncluded,
					MaxIncluded = MaxIncluded,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Duration Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a geo-spatial parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Latitude">Optional predefined latitude of the parameter. If 
		/// defined, the Longitude value must also be defined.</param>
		/// <param name="Longitude">Optional predefined longitude of the parameter. If 
		/// defined, the Latitude value must also be defined.</param>
		/// <param name="Altitude">Optional predefined altitude of the parameter. If 
		/// defined, the Latitude and Longitude values must also be defined.</param>
		/// <param name="MinLatitude">Optional minimum latitude of the parameter. If 
		/// defined, the Minimum Longitude value must also be defined.</param>
		/// <param name="MinLongitude">Optional minimum longitude of the parameter. If 
		/// defined, the Minimum Latitude value must also be defined.</param>
		/// <param name="MinAltitude">Optional minimum altitude of the parameter. If 
		/// defined, the Minimum Latitude and Longitude values must also be defined.</param>
		/// <param name="MinIncluded">If the optional minimum geo-spatial value of the 
		/// parameter is included in the valid range.</param>
		/// <param name="MaxLatitude">Optional maximum latitude of the parameter. If 
		/// defined, the Maximum Longitude value must also be defined.</param>
		/// <param name="MaxLongitude">Optional maximum longitude of the parameter. If
		/// defined, the Maximum Latitude value must also be defined.</param>
		/// <param name="MaxAltitude">Optional maximum altitude of the parameter. If 
		/// defined, the Maximum Latitude and Longitude values must also be defined.</param>
		/// <param name="MaxIncluded">If the optional maximum value of the parameter is
		/// included in the valid range.</param>
		/// <param name="AltitudeUse">How altitude is processed by the parameter.</param>
		/// <param name="ContractLocation">If the parameter represents the geo-spatial 
		/// position of the contract itself.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Geo-Spatial Parameter",
			"Adds a geo-spatial parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddGeoSpatialParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpFloatingPointParameter("Latitude", "Optional predefined latitude of the parameter. If defined, the Longitude value must also be defined.")]
			double? Latitude,

			[McpFloatingPointParameter("Longitude", "Optional predefined longitude of the parameter. If defined, the Latitude value must also be defined.")]
			double? Longitude,

			[McpFloatingPointParameter("Altitude", "Optional predefined altitude of the parameter. If defined, the Latitude and Longitude values must also be defined.")]
			double? Altitude,

			[McpFloatingPointParameter("Minimum Latitude", "Optional minimum latitude of the parameter. If defined, the Minimum Longitude value must also be defined.")]
			double? MinLatitude,

			[McpFloatingPointParameter("Minimum Longitude", "Optional minimum longitude of the parameter. If defined, the Minimum Latitude value must also be defined.")]
			double? MinLongitude,

			[McpFloatingPointParameter("Minimum Altitude", "Optional minimum altitude of the parameter. If defined, the Minimum Latitude and Longitude values must also be defined.")]
			double? MinAltitude,

			[McpParameter("Minimum Value Included", "If the optional minimum geo-spatial value of the parameter is included in the valid range.")]
			bool MinIncluded,

			[McpFloatingPointParameter("Maximum Latitude", "Optional maximum latitude of the parameter. If defined, the Maximum Longitude value must also be defined.")]
			double? MaxLatitude,

			[McpFloatingPointParameter("Maximum Longitude", "Optional maximum longitude of the parameter. If defined, the Maximum Latitude value must also be defined.")]
			double? MaxLongitude,

			[McpFloatingPointParameter("Maximum Altitude", "Optional maximum altitude of the parameter. If defined, the Maximum Latitude and Longitude values must also be defined.")]
			double? MaxAltitude,

			[McpParameter("Maximum Value", "If the optional maximum geo-spatial value of the parameter is included in the valid range.")]
			bool MaxIncluded,

			[McpParameter("Altitude Use", "How altitude is processed by the parameter.")]
			[McpEnumValue(AltitudeUse.Required, "Altitude values are required for the parameter.")]
			[McpEnumValue(AltitudeUse.Optional, "Altitude values are optional for the parameter.")]
			[McpEnumValue(AltitudeUse.Prohibited, "Altitude values are prohibited for the parameter.")]
			AltitudeUse AltitudeUse,

			[McpParameter("Contract Location", "If the parameter represents the geo-spatial position of the contract itself.")]
			bool ContractLocation,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			GeoPosition? Value;
			GeoPosition? Min;
			GeoPosition? Max;

			if (Latitude.HasValue && Longitude.HasValue)
			{
				if (Altitude.HasValue)
				{
					if (AltitudeUse == AltitudeUse.Prohibited)
						return new GenericResponse(false, "Altitudes are set to prohibited, and cannot be provided.");

					Value = new GeoPosition(Latitude.Value, Longitude.Value, Altitude.Value);
				}
				else
					Value = new GeoPosition(Latitude.Value, Longitude.Value);
			}
			else if (Latitude.HasValue || Longitude.HasValue || Altitude.HasValue)
				return new GenericResponse(false, "Inconsistent use of Latitude, Longitude and Altitude when specifying geo-spatial value.");
			else
				Value = null;

			if (MinLatitude.HasValue && MinLongitude.HasValue)
			{
				if (MinAltitude.HasValue)
				{
					if (AltitudeUse == AltitudeUse.Prohibited)
						return new GenericResponse(false, "Altitudes are set to prohibited, and cannot be provided.");

					Min = new GeoPosition(MinLatitude.Value, MinLongitude.Value, MinAltitude.Value);
				}
				else
					Min = new GeoPosition(MinLatitude.Value, MinLongitude.Value);
			}
			else if (MinLatitude.HasValue || MinLongitude.HasValue || MinAltitude.HasValue)
				return new GenericResponse(false, "Inconsistent use of Latitude, Longitude and Altitude when specifying minimum geo-spatial value.");
			else
				Min = null;

			if (MaxLatitude.HasValue && MaxLongitude.HasValue)
			{
				if (MaxAltitude.HasValue)
				{
					if (AltitudeUse == AltitudeUse.Prohibited)
						return new GenericResponse(false, "Altitudes are set to prohibited, and cannot be provided.");

					Max = new GeoPosition(MaxLatitude.Value, MaxLongitude.Value, MaxAltitude.Value);
				}
				else
					Max = new GeoPosition(MaxLatitude.Value, MaxLongitude.Value);
			}
			else if (MaxLatitude.HasValue || MaxLongitude.HasValue || MaxAltitude.HasValue)
				return new GenericResponse(false, "Inconsistent use of Latitude, Longitude and Altitude when specifying maximum geo-spatial value.");
			else
				Max = null;

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new GeoParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Value = Value,
					Min = Min,
					Max = Max,
					MinIncluded = MinIncluded,
					MaxIncluded = MaxIncluded,
					ContractLocation = ContractLocation,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Geo-Spatial Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a calculation parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Script expression to use to calculate the value of the 
		/// parameter. Script use common operators and constant syntax, and can reference
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Calculation Parameter",
			"Adds a calculation parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddCalculationParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Script expression to use to calculate the value of the parameter. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new CalcParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Calculation Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a role reference parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Role">Name of role the parameter references.</param>
		/// <param name="Index">1-based Role index. 1=First signatory having the role, 
		/// 2=second, etc.</param>
		/// <param name="Property">Name of property of signatory having the corresponding 
		/// role.</param>
		/// <param name="Required">If parameter must have a value for contract to be valid.</param>
		/// <param name="ContentType">Internet Content-Type (may include wildcards), if 
		/// parameter refers to an identity attachment.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Role Reference Parameter",
			"Adds a role reference parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddRoleReferenceParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpStringParameter("Role", "Name of role the parameter references.")]
			string Role,

			[McpIntegerParameter("Index", "1-based Role index. 1=First signatory having the role, 2=second, etc.", 1, null)]
			int Index,

			[McpStringParameter("Property", "Name of property of signatory having the corresponding role.")]
			string Property,

			[McpParameter("Required", "If parameter must have a value for contract to be valid.")]
			bool Required,

			[McpParameter("ContentType", "Internet Content-Type (may include wildcards), if parameter refers to an identity attachment.")]
			string? ContentType,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new RoleParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Role = Role,
					Index = Index,
					Property = Property,
					Required = Required,
					ContentType = ContentType,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "RoleReference Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to add a contract reference parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="LocalName">Restriction on the local name of the machine-readable
		/// part of the referenced contract.</param>
		/// <param name="Namespace">Restriction on the namespace of the machine-readable 
		/// part of the referenced contract.</param>
		/// <param name="TemplateId">Restriction on the Template ID of the referenced 
		/// contract.</param>
		/// <param name="Provider">Restriction on the provider of the referenced contract.</param>
		/// <param name="CreatorRole">Restriction on the role the creator must have in the
		/// referenced contract.</param>
		/// <param name="Required">If parameter must have a value for contract to be valid.</param>
		/// <param name="Label">Human-readable label to be shown in stead of a reference, 
		/// in contract text, in one specific language. Only inline elements permitted.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Contract Reference Parameter",
			"Adds a contract reference parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddContractReferenceParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpStringParameter("Local Name", "Restriction on the local name of the machine-readable part of the referenced contract.")]
			string? LocalName,

			[McpStringParameter("Namespace", "Restriction on the namespace of the machine-readable part of the referenced contract.")]
			string? Namespace,

			[McpStringParameter("Template ID", "Restriction on the Template ID of the referenced contract.")]
			string? TemplateId,

			[McpStringParameter("Provider", "Restriction on the provider of the referenced contract.")]
			string? Provider,

			[McpStringParameter("Creator Role", "Restriction on the role the creator must have in the referenced contract.")]
			string? CreatorRole,

			[McpParameter("Required", "If parameter must have a value for contract to be valid.")]
			bool Required,

			[McpStringParameter("Label", "Human-readable label to be shown in stead of a reference, in contract text, in one specific language. Only inline elements permitted.")]
			string Label,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description and label is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Description and label is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Description and label is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			LabelInfo Info3 = await PrepareLabel(Label, Language, TextType);
			if (Info3.HasError)
				return new GenericResponse(false, Info3.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new ContractReferenceParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					LocalName = LocalName,
					Namespace = Namespace,
					TemplateId = TemplateId,
					Provider = Provider,
					CreatorRole = CreatorRole,
					Required = Required,
					Labels = new Label[] { Info3.ParsedText! },
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "ContractReference Parameter successfully added for language '" + Language + "'.");
		}

		private static async Task<LabelInfo> PrepareLabel(string Label, string Language,
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(Label))
				return new LabelInfo("Empty label.");

			if (TextType == TextType.Markdown)
			{
				Label = await MarkdownToXml(Label);
				TextType = TextType.Xml;
			}

			if (TextType != TextType.Xml)
				return new LabelInfo("Unrecognized text type: " + TextType.ToString());

			Label ParsedText;

			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = true
			};

			try
			{
				Doc.LoadXml(Label);
				XML.AssertNestingDepth(Doc);
			}
			catch (Exception ex)
			{
				return new LabelInfo("Invalid human-readable XML: " + ex.Message);
			}

			try
			{
				ParsedText = Networking.XMPP.Contracts.HumanReadable.Label.Parse(Doc.DocumentElement);
				ParsedText.Language = Language;
			}
			catch (Exception ex)
			{
				return new LabelInfo("Invalid human-readable XML: " + ex.Message);
			}

			return new LabelInfo(ParsedText);
		}

		private class LabelInfo
		{
			public Label? ParsedText;
			public bool HasError;
			public string Error;

			public LabelInfo(Label ParsedText)
			{
				this.ParsedText = ParsedText;
				this.HasError = false;
				this.Error = string.Empty;
			}

			public LabelInfo(string Error)
			{
				this.ParsedText = null;
				this.HasError = true;
				this.Error = Error;
			}
		}

		/// <summary>
		/// MCP Server Tool to add a attachment reference parameter to a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can reference 
		/// other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Value">Optional predefined value of the parameter.</param>
		/// <param name="Required">If attachment must exist for contract to be valid.</param>
		/// <param name="ContentType">Optional Internet Content-Type of attachment.</param>
		/// <param name="MinSize">Optional minimum size of attachment, in bytes.</param>
		/// <param name="MaxSize">Optional maximum size of attachment, in bytes.</param>
		/// <param name="MinWidth">Optional minimum width of attachment, in pixels, if relevant.</param>
		/// <param name="MaxWidth">Optional maximum width of attachment, in pixels, if relevant.</param>
		/// <param name="MinHeight">Optional minimum height of attachment, in pixels, if relevant.</param>
		/// <param name="MaxHeight">Optional maximum height of attachment, in pixels, if relevant.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Add Attachment Reference Parameter",
			"Adds a attachment reference parameter to a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> AddAttachmentReferenceParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
			string Guide,

			[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
			string? Expression,

			[McpStringParameter("Protection", "Protection level of parameter.")]
			[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
			[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
			[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
			ProtectionLevel Protection,

			[McpStringParameter("Value", "Optional predefined value of the parameter.")]
			string Value,

			[McpParameter("Required", "If attachment must exist for contract to be valid.")]
			bool Required,

			[McpParameter("ContentType", "Optional Internet Content-Type of attachment.")]
			string? ContentType,

			[McpIntegerParameter("Minimum Size", "Optional minimum size of attachment, in bytes.")]
			int? MinSize,

			[McpIntegerParameter("Maximum Size", "Optional maximum size of attachment, in bytes.")]
			int? MaxSize,

			[McpIntegerParameter("Minimum Width", "Optional minimum width of attachment, in pixels, if relevant.")]
			int? MinWidth,

			[McpIntegerParameter("Maximum Width", "Optional maximum width of attachment, in pixels, if relevant.")]
			int? MaxWidth,

			[McpIntegerParameter("Minimum Height", "Optional minimum height of attachment, in pixels, if relevant.")]
			int? MinHeight,

			[McpIntegerParameter("Maximum Width", "Optional maximum height of attachment, in pixels, if relevant.")]
			int? MaxHeight,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			if (string.IsNullOrWhiteSpace(ParameterName))
				return new GenericResponse(false, "Empty parameter name.");

			if (ParameterName != ParameterName.Trim())
				return new GenericResponse(false, "Parameter name cannot start or end using white-space.");

			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					return new GenericResponse(false, "Parameter with the same name already defined in the contract.");
			}

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			Info.Contract.Parameters = Info.Contract.Parameters.Join(
				new AttachmentParameter()
				{
					Name = ParameterName,
					Guide = Guide,
					Expression = Expression,
					Protection = Protection,
					Value = Value,
					Required = Required,
					ContentType = ContentType,
					MinSize = MinSize,
					MaxSize = MaxSize,
					MinWidth = MinWidth,
					MaxWidth = MaxWidth,
					MinHeight = MinHeight,
					MaxHeight = MaxHeight,
					Descriptions = new HumanReadableText[] { Info2.ParsedText! }
				});

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "AttachmentReference Parameter successfully added for language '" + Language + "'.");
		}

		/// <summary>
		/// MCP Server Tool to set or add a parameter description using for a specific language
		/// in a contract model being built. If the language is not defined for the parameter,
		/// the description is added. If the language is defined, the new description
		/// replaces the old.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Description">Human-readable description for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the description.</param>
		/// <param name="TextType">If the description is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Set Parameter Description",
			"Sets or adds a parameter description using for a specific language in a " +
			"contract model being built. If the language is not defined for the parameter, " +
			"the description is added. If the language is defined, the new description " +
			"replaces the old.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> SetParameterDescription(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Description", "Human-readable description for the parameter, in one specific language.")]
			string Description,

			[McpStringParameter("Language", "ISO 639-1 language code of the description.")]
			string Language,

			[McpParameter("Text Type", "If the description is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			DescriptionInfo Info2 = await PrepareDescription(Description, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
				{
					ChunkedList<HumanReadableText> Texts = new ChunkedList<HumanReadableText>();
					bool Added = false;

					foreach (HumanReadableText PrevText in Parameter.Descriptions)
					{
						if (PrevText.Language == Language)
						{
							Texts.Add(Info2.ParsedText!);
							Added = true;
						}
						else
							Texts.Add(PrevText);
					}

					if (!Added)
						Texts.Add(Info2.ParsedText!);

					Parameter.Descriptions = Texts.ToArray();

					await this.Save(Info.Contract, Info.FilePath);

					return new GenericResponse(true, "Description successfully added for parameter in language '" + Language + "'.");
				}
			}

			return new GenericResponse(false, "Parameter not found in contract.");
		}

		/// <summary>
		/// MCP Server Tool to set or add a parameter label using for a specific language
		/// in a contract model being built. If the language is not defined for the parameter,
		/// the label is added. If the language is defined, the new label
		/// replaces the old.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="Label">Human-readable label for the parameter, in one
		/// specific language.</param>
		/// <param name="Language">ISO 639-1 language code of the label.</param>
		/// <param name="TextType">If the label is Markdown, or XML.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Set Parameter Label",
			"Sets or adds a parameter label using for a specific language in a " +
			"contract model being built. If the language is not defined for the parameter, " +
			"the label is added. If the language is defined, the new label " +
			"replaces the old.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> SetParameterLabel(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpStringParameter("Label", "Human-readable label for the parameter, in one specific language.")]
			string Label,

			[McpStringParameter("Language", "ISO 639-1 language code of the label.")]
			string Language,

			[McpParameter("Text Type", "If the label is Markdown, or XML.")]
			[McpEnumValue(TextType.Markdown, "Text is in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text is in XML format")]
			TextType TextType)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			LabelInfo Info2 = await PrepareLabel(Label, Language, TextType);
			if (Info2.HasError)
				return new GenericResponse(false, Info2.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
				{
					if (!(Parameter is ContractReferenceParameter ContractReferenceParameter))
						return new GenericResponse(false, "Parameter does not have labels.");

					ChunkedList<Label> Texts = new ChunkedList<Label>();
					bool Added = false;

					foreach (Label PrevText in ContractReferenceParameter.Labels)
					{
						if (PrevText.Language == Language)
						{
							Texts.Add(Info2.ParsedText!);
							Added = true;
						}
						else
							Texts.Add(PrevText);
					}

					if (!Added)
						Texts.Add(Info2.ParsedText!);

					ContractReferenceParameter.Labels = Texts.ToArray();

					await this.Save(Info.Contract, Info.FilePath);

					return new GenericResponse(true, "Label successfully added for parameter in language '" + Language + "'.");
				}
			}

			return new GenericResponse(false, "Parameter not found in contract.");
		}

		/// <summary>
		/// MCP Server Tool to delete a parameter from a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		[McpServerTool(
			"Delete Parameter",
			"Deletes a parameter from a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> DeleteParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new GenericResponse(false, Info.Error);

			ChunkedList<Parameter> Parameters = new ChunkedList<Parameter>();
			bool Found = false;

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
					Found = true;
				else
					Parameters.Add(Parameter);
			}

			if (!Found)
				return new GenericResponse(false, "Parameter not found in contract.");

			Info.Contract.Parameters = Parameters.ToArray();

			await this.Save(Info.Contract, Info.FilePath);

			return new GenericResponse(true, "Parameter successfully deleted.");
		}

		/// <summary>
		/// MCP Server Tool to get a parameter from a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="ParameterName">Name of the parameter to add.</param>
		/// <param name="TextType">If text should be returned as Markdown or XML.</param>
		[McpServerTool(
			"Get Parameter",
			"Gets a parameter from a contract model being built.",
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<ParameterResponse> GetParameter(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Parameter Name", "Name of the parameter to add.", 1, 256)]
			string ParameterName,

			[McpParameter("Text Type", "If text should be returned as Markdown or XML.")]
			[McpEnumValue(TextType.Markdown, "Text should be returned in Markdown format")]
			[McpEnumValue(TextType.Xml, "Text should be returned in XML format")]
			TextType TextType)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new ParameterResponse(Info.Error);

			foreach (Parameter Parameter in Info.Contract!.Parameters)
			{
				if (string.Compare(Parameter.Name, ParameterName, true) == 0)
				{
					ChunkedList<string> Descriptions = new ChunkedList<string>();

					foreach (HumanReadableText Text in Parameter.Descriptions)
					{
						string? Result = await Transform(Text, TextType, Info.Contract);
						if (Result is null)
							return new ParameterResponse("Unrecognized text type: " + TextType.ToString());

						Descriptions.Add(Result);
					}

					ParameterResponse Response = new ParameterResponse(Parameter.Name,
						Parameter.Guide, Parameter.Expression, Parameter.Protection,
						Descriptions.ToArray(), TextType,
						"Parameter successfully retrieved.");

					if (Parameter is StringParameter StringParameter)
					{
						Response.Value = StringParameter.Value;
						Response.RegEx = StringParameter.RegEx;
						Response.Min = StringParameter.Min;
						Response.Max = StringParameter.Max;
						Response.MinIncluded = StringParameter.MinIncluded;
						Response.MaxIncluded = StringParameter.MaxIncluded;
						Response.MinLength = StringParameter.MinLength;
						Response.MaxLength = StringParameter.MaxLength;
					}

					return Response;
				}
			}

			return new ParameterResponse("Parameter not found.");
		}

		/// <summary>
		/// MCP Server Tool to get a list of parameter names defined in a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		[McpServerTool(
			"Get Parameters",
			"Gets a list of parameter names defined in a contract model being built.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<ParametersResponse> GetParameters(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new ParametersResponse(Info.Error);

			ChunkedList<string> Parameters = new ChunkedList<string>();

			foreach (Parameter Parameter in Info.Contract!.Parameters)
				Parameters.Add(Parameter.Name);

			return new ParametersResponse(Parameters.ToArray(), "Parameters successfully retrieved.");
		}

		#endregion

		#region Review & Feedback

		/// <summary>
		/// MCP Server Tool to get the XML of a contract model being built.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Language">ISO 639-1 language code of rendered output.</param>
		/// <param name="Format">Format to render the contract to.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Get Contract XML",
			"Gets the XML of a contract model being built.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<RenderResponse> RenderContract(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Language", "ISO 639-1 language code of rendered output.")]
			string Language,

			[McpParameter("Format", "Format to render the contract to.")]
			[McpEnumValue(RenderFormat.Html, "Render to HTML")]
			[McpEnumValue(RenderFormat.Markdown, "Render to Markdown")]
			[McpEnumValue(RenderFormat.PlainText, "Render to plain text")]
			RenderFormat Format)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new RenderResponse(Info.Error);

			string RenderOutput;

			switch (Format)
			{
				case RenderFormat.Html:
					RenderOutput = await Info.Contract!.ToHTML(Language);
					break;

				case RenderFormat.Markdown:
					RenderOutput = await Info.Contract!.ToMarkdown(Language,
						MarkdownType.ForRendering);
					break;

				case RenderFormat.PlainText:
					RenderOutput = await Info.Contract!.ToPlainText(Language);
					break;

				default:
					return new RenderResponse("Unrecognized rendering format: " +
						Format.ToString());
			}

			return new RenderResponse(RenderOutput, Format,
				"Contract rendered successfully.");
		}

		/// <summary>
		/// MCP Server Tool to request the user to review the contract, allowing the 
		/// user to submit feedback.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="ModelName">Name of an existing Contract Model.</param>
		/// <param name="Language">ISO 639-1 language code language to review.</param>
		/// <param name="Message">Message to send to user with information about what to 
		/// review.</param>
		/// <returns>Results of operation.</returns>
		[McpServerTool(
			"Get User Review",
			"Requests the user to review the contract, allowing the user to submit feedback.",
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<ReviewResponse> GetUserReview(
			IJsonRpcCall Call,

			[McpStringParameter("Model Name", "Name of an existing Contract Model.", 1, 256)]
			string ModelName,

			[McpStringParameter("Language", "ISO 639-1 language code language to review.")]
			string Language,

			[McpStringParameter("Message", "Message to send to user with information about what to review.")]
			string Message)
		{
			ContractInfo Info = await this.TryGetContract(Call, ModelName);
			if (Info.HasError)
				return new ReviewResponse(Info.Error);

			string Html = await Info.Contract!.ToHTML(Language);
			ContractReviewInput UserInput = new ContractReviewInput(new HtmlDocument(Html));

			bool? Result = await this.ElicitUserInput(Call, Message, UserInput, true,
				Info.Session!, 60 * 60 * 1000);

			if (!Result.HasValue)
				throw new Exception("User feedback expected.");

			if (!Result.Value)
				throw new Exception("User declined to provide review feedback.");

			return new ReviewResponse(UserInput.Feedback, UserInput.Approve,
				"User review feedback successfully received.");
		}

		#endregion

		// TODO: Recordsets
	}
}
