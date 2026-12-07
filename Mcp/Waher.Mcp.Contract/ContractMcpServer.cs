using System;
using Waher.Mcp.Files;
using Waher.Mcp.Identity;
using Waher.Mcp.Xmpp;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.HTTP.OAuth;
using Waher.Networking.HTTP.OAuth.MetaData;
using Waher.Networking.Sniffers;

namespace Waher.Mcp.Contract
{
	/// <summary>
	/// MCP Server resource for building and uploading new smart contracts that are not 
	/// based on previous templates.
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

		private readonly FileStorageMcpServer filesMcpServer;
		private readonly IdentityMcpServer identityMcpServer;
		private readonly XmppMcpServer xmppMcpServer;


		/// <summary>
		/// MCP Server resource for building and uploading new smart contracts that are not 
		/// based on previous templates.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="FileStorageMcpServer">File storage MCP server used to manage account-specific files.</param>
		/// <param name="IdentityMcpServer">Identity MCP server used to manage legal identities.</param>
		/// <param name="XmppMcpServer">XMPP MCP server used to manage XMPP clients.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public ContractMcpServer(string ResourceName, 
			FileStorageMcpServer FileStorageMcpServer, IdentityMcpServer IdentityMcpServer, 
			XmppMcpServer XmppMcpServer, ISnifferSet? SnifferSet)
			: this(ResourceName, GetDefaultIcons(), null, FileStorageMcpServer, 
				  IdentityMcpServer, XmppMcpServer, SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for building and uploading new smart contracts that are not 
		/// based on previous templates.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="FileStorageMcpServer">File storage MCP server used to manage account-specific files.</param>
		/// <param name="IdentityMcpServer">Identity MCP server used to manage legal identities.</param>
		/// <param name="XmppMcpServer">XMPP MCP server used to manage XMPP clients.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public ContractMcpServer(string ResourceName, Icon[] Icons,
			Uri? WebSiteUri, FileStorageMcpServer FileStorageMcpServer,
			IdentityMcpServer IdentityMcpServer, XmppMcpServer XmppMcpServer,
			ISnifferSet? SnifferSet)
			: this(ResourceName,
				"IdentityMcpServer",      // Name
				"Identity MCP Server",    // Title
				typeof(IdentityMcpServer).Assembly.GetName().Version.ToString(),
				"A Model Context Protocol (MCP) server resource permitting MCP clients " +
				"to apply for, and manage digital legal identities.",
				Icons,
				WebSiteUri,
				"To be able to apply for a digital identity, the client first needs " +
				"an XMPP account. Before applying, check what identity properties are " +
				"expected. When applying, the user will be elicited to input " +
				"the necessary personal information required to create a digital " +
				"identity. A digital identity has a state, which can be Created, " +
				"Approved, Rejected, Obsoleted or Compromised. An Approved digital " +
				"identity can be used to authenticate the user, and sign digital " +
				"information. To create a Legal Identity, you first Apply for one " +
				"with the Trust Providing hosting the MCP Server. You then attach " +
				"photos, and then flags the application as ready to get approved. " +
				"To get it Approved the Trust Provider reviews the application, and " +
				"if it is valid, the Trust Provider will Approve it. If it is invalid, " +
				"the Trust Provider will Reject it. In both cases, the Trust Provider " +
				"will inform the applicant of the results.Once an application has been " +
				"Approved, it may be Obsoleted when it expires, and Compromised if the " +
				"identity is reported as compromised.",
				FileStorageMcpServer,
				IdentityMcpServer,
				XmppMcpServer,
				SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for managing digital identities.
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
		/// <param name="XmppMcpServer">XMPP MCP server used to manage XMPP clients.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public ContractMcpServer(string ResourceName, string Name,
			string Title, string Version, string Description, Icon[] Icons, Uri? WebSiteUri,
			string Instructions, FileStorageMcpServer FileStorageMcpServer, 
			IdentityMcpServer IdentityMcpServer, XmppMcpServer XmppMcpServer, 
			ISnifferSet? SnifferSet)
			: base(ResourceName, Name, Title, Version, Description, Icons, WebSiteUri,
				Instructions, SnifferSet)
		{
			this.filesMcpServer = FileStorageMcpServer;
			this.identityMcpServer = IdentityMcpServer;
			this.xmppMcpServer = XmppMcpServer;
		}

	}
}
