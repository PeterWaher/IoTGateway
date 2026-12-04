using System;
using System.IO;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Networking.HTTP.OAuth;
using Waher.Networking.Sniffers;

namespace Waher.Mcp.Publish
{
	/// <summary>
	/// MCP Server resource for publishing web content.
	/// </summary>
	public class PublishMcpServer : HttpMcpServerResource, IDisposable
	{
		internal const string ScriptExecutionPrivilege = "Admin.Lab.Script";
		internal const string BasePrivilege = OAuthResource.OAuthScopePrivilegePrefix + "MCP.Publish";
		internal const string ToolsPrivilege = BasePrivilege + ".Tools";
		internal const string ResourcesPrivilege = BasePrivilege + ".Resources";
		internal const string ListPrivilege = ResourcesPrivilege + ".List";
		internal const string ReadPrivilege = ResourcesPrivilege + ".Read";
		internal const string UploadPrivilege = ToolsPrivilege + ".Upload";

		private readonly string rootFolder;
		private bool disposed = false;

		/// <summary>
		/// MCP Server resource for publishing web content.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="RootFolder">Root folder of published content.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public PublishMcpServer(string ResourceName, string RootFolder,
			ISnifferSet? SnifferSet)
			: this(ResourceName, RootFolder, GetDefaultIcons(), null, SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for publishing web content.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="RootFolder">Root folder of published content.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public PublishMcpServer(string ResourceName, string RootFolder, Icon[] Icons,
			Uri? WebSiteUri, ISnifferSet? SnifferSet)
			: this(ResourceName, RootFolder,
				  "Publish",   // Name
				  "Publish",  // Title
				  typeof(PublishMcpServer).Assembly.GetName().Version.ToString(),
				  "A Model Context Protocol (MCP) server resource permitting MCP clients " +
				  "to publish file-based web content.",
				  Icons,
				  WebSiteUri,
				  "Use the resource list to get access to existing published files. " +
				  "By reading a resource, you download its contents. Files are organized " +
				  "in folders. Tools are available to upload new files or overwrite " +
				  "existing files. User privileges control which files and what types " +
				  "of files a user has access to and can manage. Use the Upload tool to " +
				  "upload content. The content being uploaded must be secure. Uploaded " +
				  "script-based web services must authenticate users and authorize access " +
				  "to it. All authorization must be done using named privileges defined " +
				  "by the host. Privileges are added automatically if referenced in web " +
				  "content. Before uploading script-based content, the client must ensure " +
				  "the script is valid and can be parsed, and that it has appropriate " +
				  "authentication and authorization mechanisms implemented.",
				  SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for publishing web content.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="RootFolder">Root folder of published content.</param>
		/// <param name="Name">Name of server.</param>
		/// <param name="Title">Title of server.</param>
		/// <param name="Version">Version of server.</param>
		/// <param name="Description">Description of server.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="Instructions">Instructions for server.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public PublishMcpServer(string ResourceName, string RootFolder, string Name,
			string Title, string Version, string Description, Icon[] Icons, Uri? WebSiteUri,
			string Instructions, ISnifferSet? SnifferSet)
			: base(ResourceName, Name, Title, Version, Description, Icons, WebSiteUri,
				Instructions, SnifferSet)
		{
			this.rootFolder = RootFolder;

			if (!Directory.Exists(this.rootFolder))
				Directory.CreateDirectory(this.rootFolder);
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			if (!this.disposed)
			{
				this.disposed = true;
			}
		}

	}
}
