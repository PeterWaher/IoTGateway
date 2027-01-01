using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Waher.Content;
using Waher.Events;
using Waher.Mcp.Publish.Responses;
using Waher.Mcp.Publish.Validation;
using Waher.Mcp.Script;
using Waher.Networking.HTTP;
using Waher.Networking.HTTP.JsonRpc;
using Waher.Networking.HTTP.JsonRpc.Transports;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.HTTP.Mcp.Model.Resources;
using Waher.Networking.HTTP.Mcp.Model.Server;
using Waher.Networking.HTTP.OAuth;
using Waher.Networking.HTTP.OAuth.MetaData;
using Waher.Networking.Sniffers;
using Waher.Runtime.Collections;
using Waher.Runtime.IO;
using Waher.Script;
using Waher.Script.Model;
using Waher.Security;
using Waher.Security.JWT;

namespace Waher.Mcp.Publish
{
	/// <summary>
	/// MCP Server resource for publishing web content.
	/// </summary>
	[OAuthResourceName("MCP Server for publishing web content")]
	[McpScopeRoot("MCP:Publish")]
	public class PublishMcpServer : HttpMcpServerResource, IDisposable
	{
		internal const string ScriptExecutionPrivilege = "Admin.Lab.Script";
		internal const string BasePrivilege = OAuthResource.OAuthScopePrivilegePrefix + "MCP.Publish";
		internal const string ToolsPrivilege = BasePrivilege + ".Tools";
		internal const string ResourcesPrivilege = BasePrivilege + ".Resources";
		internal const string ListPrivilege = ResourcesPrivilege + ".List";
		internal const string ReadPrivilege = ResourcesPrivilege + ".Read";
		internal const string FilesPrivilege = ResourcesPrivilege + ".Files";
		internal const string TypesPrivilege = ResourcesPrivilege + ".Types";
		internal const string CreatePrivilege = ToolsPrivilege + ".Create";
		internal const string AppendPrivilege = ToolsPrivilege + ".Append";
		internal const string UpdatePrivilege = ToolsPrivilege + ".Update";
		internal const string DeletePrivilege = ToolsPrivilege + ".Delete";
		internal const string SearchPrivilege = ToolsPrivilege + ".Search";
		internal const string EditPrivilege = ToolsPrivilege + ".Edit";

		private readonly string rootFolder;
		private readonly FileSystemWatcher watcher;
		private readonly IUser anonymousUser = new AnonymousUser();
		private bool disposed = false;

		private class AnonymousUser : IUser
		{
			public AnonymousUser()
			{
			}

			public string UserName => " " + this.FriendlyName + " ";
			public string FederatedUserName => this.UserName;
			public string FriendlyName => "Anonymous";
			public string PasswordHash => string.Empty;
			public string PasswordHashType => string.Empty;
			public bool HasPrivilege(string Privilege) => false;
		}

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
				  "in folders. Files in the root folder are published on the main domain " +
				  "of the host. If you want to publish files to one of the alternative " +
				  "domains, they must be published to a subfolder to the root folder " +
				  "having the same name as the alternative domain. Tools are available " +
				  "to publish new files update or edit existing published files, or " +
				  "deleting published files. User privileges control which files and " +
				  "what types of files a user has access to and can manage. The content " +
				  "being managed must be secure. Script-based web services or Markdown " +
				  "files must authenticate users and authorize access to it. " +
				  "Authentication and Authorization can be done using script functions. " +
				  "For Markdown files, authentication and authorization can also be done " +
				  "using the `UserVariable` and `Privilege` headers. Script in double curly " +
				  "braces is evaluated before these headers are checked, so Markdown files " +
				  "with such script must authenticate users and authorize access in the " +
				  "first script. All authorization must be done " +
				  "using named privileges defined by the host. Privileges are added " +
				  "automatically if referenced in web content. Content that can run script " +
				  "that is not known when it is published, such as Markdown files with script " +
				  "in double curly braces, which can generate other script, requires the " +
				  "privilege to use the script function `Evaluate`. Before uploading " +
				  "script-based content, the client must ensure the script is valid " +
				  "and can be parsed, and that it has appropriate authentication and " +
				  "authorization mechanisms implemented. If publishing web content, " +
				  "prefer the use of Markdown content over other formats, if a specific " +
				  "format is not required. Prefer script-based web services for backend " +
				  "logic. Documentation for Markdown and script syntax is available via " +
				  "Script MCP server, for that purpose. CSS with embedded script can be " +
				  "published using the `.cssx` extension, Javascript with embedded script " +
				  "can be published using the `.jsx` extension, and HTML with embedded " +
				  "script can be published using the `.htmlx` extension. Such embedded " +
				  "script is evaluated on the web server before the corresponding HTML, " +
				  "CSS, or JavaScript is sent to a client.",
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

			// NotifyFilters.LastAccess must not be included. On Linux, reading a file or
			// listing a folder would then be reported as a change. Clients that list the
			// resources again when they have changed, would do so in an endless loop.

			this.watcher = new FileSystemWatcher(this.rootFolder, "*.*")
			{
				IncludeSubdirectories = true,
				EnableRaisingEvents = true,
				InternalBufferSize = 65536,
				NotifyFilter =
					NotifyFilters.Attributes |
					NotifyFilters.CreationTime |
					NotifyFilters.DirectoryName |
					NotifyFilters.FileName |
					NotifyFilters.LastWrite |
					NotifyFilters.Security |
					NotifyFilters.Size
			};
			this.watcher.Created += this.FileCreated;
			this.watcher.Renamed += this.FileRenamed;
			this.watcher.Deleted += this.FileDeleted;
			this.watcher.Changed += this.FileUpdated;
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

		/// <summary>
		/// If resources published by the MCP Server require authentication. If true, 
		/// the client must authenticate before resources can be listed or read.
		/// </summary>
		public override bool ResourcesRequireAuthentication => true;

		/// <summary>
		/// If the MCP server has resource capabilities.
		/// </summary>
		public override bool HasResources => true;

		/// <summary>
		/// MCP server resource documentation, as an array of key-value pairs.
		/// The Key represents Markdown (true) or plain text (false), and the Value
		/// represents the documentation text. Each entry in the array represents a
		/// paragraph.
		/// </summary>
		public override KeyValuePair<bool, string>[] ResourceDocumentation
		{
			get
			{
				return new KeyValuePair<bool, string>[]
				{
					new KeyValuePair<bool, string>(true,
						"Each resource represents a file in the account-specific file " +
						"storage. As files are created, modified, renamed or deleted, " +
						"resource events are propagated to clients that receive " +
						"notifications (new, renamed or deleted files) or have resource " +
						"subscriptions active (modifed files)."),
					new KeyValuePair<bool, string>(true,
						"**Note**: Files are account-specific. This means that other " +
						"clients have different sets of files. This means that URIs " +
						"cannot be meaningfully shared, as they point to different " +
						"files in each account-specific storage. The purpose of the " +
						"account-specific storage is to store information for later " +
						"processing or reference.")
				};
			}
		}

		/// <summary>
		/// Lists available MCP server resources.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="Cursor">Cursor for pagination.</param>
		/// <returns>Dictionary containing the list of resources.</returns>
		[RequiredPrivilege(ListPrivilege)]
		protected override Task<Dictionary<string, object?>?> Resources_List(
			IJsonRpcCall Call, string? Cursor = null)
		{
			return base.Resources_List(Call, Cursor);
		}

		/// <summary>
		/// Reads an MCP server resource.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="Uri">URI of the resource to read.</param>
		/// <param name="_Meta">Associated meta-data, if available.</param>
		/// <returns>Dictionary containing the result of the tool call.</returns>
		[RequiredPrivilege(ReadPrivilege)]
		protected override async Task<Dictionary<string, object?>?> Resources_Read(
			IJsonRpcCall Call, Uri Uri,
			[JsonRpcMetaDataArgument] object? _Meta = null)
		{
			return await base.Resources_Read(Call, Uri, _Meta);
		}

		/// <summary>
		/// Subscribes to an MCP server resource.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="Uri">URI of the resource to subscribe to.</param>
		[RequiredPrivilege(ListPrivilege)]
		protected override Task Resources_Subscribe(
			IJsonRpcCall Call, Uri Uri)
		{
			return base.Resources_Subscribe(Call, Uri);
		}

		/// <summary>
		/// Unsubscribes from an MCP server resource.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="Uri">URI of the resource to unsubscribe from.</param>
		[RequiredPrivilege(ListPrivilege)]
		protected override async Task Resources_Unsubscribe(
			IJsonRpcCall Call, Uri Uri)
		{
			await base.Resources_Unsubscribe(Call, Uri);
		}

		/// <summary>
		/// Gets available resources.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="User">MCP Client user requesting resources.</param>
		/// <param name="Session">MCP Session, if available.</param>
		/// <returns>Array of resources.</returns>
		public override Task<Resource[]> GetResources(IJsonRpcCall Call, IUser? User,
			Session? Session)
		{
			return Task.FromResult<Resource[]>(this.GetResources(Call, User, "*.*"));
		}

		private FileResource[] GetResources(IJsonRpcCall Call, IUser? User, string Pattern)
		{
			if (User is null)
				return Array.Empty<FileResource>();

			string[] Files = Directory.GetFiles(this.rootFolder, Pattern, SearchOption.AllDirectories);
			int i, c = Files.Length;
			ChunkedList<FileResource> Resources = new ChunkedList<FileResource>();

			string? BaseUri = StripResource(Call.GetBaseUrl());

			for (i = 0; i < c; i++)
			{
				string FullFileName = Files[i];
				string FileName = Path.GetRelativePath(this.rootFolder, FullFileName);

				if (!CanAccess(FileName, User))
					continue;

				string Uri = CreateFileUrl(BaseUri, FileName);
				FileInfo FileInfo = new FileInfo(FullFileName);

				Resources.Add(new FileResource(FileName, string.Empty, string.Empty,
					new Uri(Uri), FullFileName, null, FileInfo.Length));
			}

			return Resources.ToArray();
		}

		private static bool CanAccess(string FileName, IUser User)
		{
			return CanAccess(FileName, User, out _);
		}

		private static bool CanAccess(string FileName, IUser User, out string? Privilege)
		{
			// The scopes of the token are checked before access is given to tools and resources.
			// What files can be accessed depends on the privileges of the user itself.

			User = ScopedUser.GetUser(User);

			Privilege = FilesPrivilege + "." +
				FileName.Replace(Path.DirectorySeparatorChar, '.');

			if (!User.HasPrivilege(Privilege))
				return false;

			Privilege = TypesPrivilege + Path.GetExtension(FileName);
			if (!User.HasPrivilege(Privilege))
				return false;

			Privilege = null;
			return true;
		}

		/// <summary>
		/// Tries to get a resource, given its URI.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="User">MCP Client user requesting resources.</param>
		/// <param name="Uri">URI of resource.</param>
		/// <param name="Session">MCP Session, if available.</param>
		/// <returns>Resource, if found (and user has access rights to it), null otherwise.</returns>
		public override Task<Resource?> TryGetResource(IJsonRpcCall Call, IUser? User,
			Uri Uri, Session? Session)
		{
			if (User is null)
				return Task.FromResult<Resource?>(null);

			string FileName = Uri.OriginalString;
			string? BareUri = StripResource(Call.GetBaseUrl());

			if (string.IsNullOrEmpty(BareUri))
				return Task.FromResult<Resource?>(null);

			if (!FileName.StartsWith(BareUri))
				return Task.FromResult<Resource?>(null);

			int c = BareUri.Length;
			if (!BareUri.EndsWith('/'))
				c++;

			FileName = HttpUtility.UrlDecode(FileName[c..]);

			if (!Files.TryGetPath(this.rootFolder, FileName.Split('/'), out string FullFileName) ||
				!CanAccess(FileName.Replace('/', Path.DirectorySeparatorChar), User) ||
				!File.Exists(FullFileName))
			{
				return Task.FromResult<Resource?>(null);
			}

			FileInfo FileInfo = new FileInfo(FullFileName);

			return Task.FromResult<Resource?>(new FileResource(FullFileName, string.Empty,
				string.Empty, Uri, FullFileName, null, FileInfo.Length));
		}

		private void FileCreated(object sender, FileSystemEventArgs e)
		{
			this.ResourcesUpdated(this.anonymousUser);  // TODO: Send to all
		}

		private void FileDeleted(object sender, FileSystemEventArgs e)
		{
			this.ResourcesUpdated(this.anonymousUser);  // TODO: Send to all
		}

		private static string? StripResource(string? BaseUrl)
		{
			if (!string.IsNullOrEmpty(BaseUrl))
			{
				int i = BaseUrl.IndexOf("://");
				i = BaseUrl.IndexOf('/', i + 3);

				if (i >= 0)
					return BaseUrl[..i];
			}

			return BaseUrl;
		}

		private static string CreateFileUrl(string? BaseUrl, string LocalFileName)
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(BaseUrl);

			LocalFileName = LocalFileName.Replace(Path.DirectorySeparatorChar, '/');

			foreach (string Part in LocalFileName.Split('/'))
			{
				sb.Append('/');
				sb.Append(HttpUtility.UrlEncode(Part));
			}

			return sb.ToString();
		}

		private void FileRenamed(object sender, RenamedEventArgs e)
		{
			this.ResourcesUpdated(this.anonymousUser);  // TODO: Send to all
		}

		private void FileUpdated(object sender, FileSystemEventArgs e)
		{
			this.ResourcesUpdated(this.anonymousUser);  // TODO: Send to all
		}

		private void AssertLocalFileNameOk(string LocalFileName)
		{
			AssertFileNameOk("Local file name", LocalFileName, false);

			// Privileges, and whether content has to be checked for script, depend on the
			// name. It must not be a name that the file system interprets as another name.

			if (!Files.TryGetPath(this.rootFolder, LocalFileName, out _))
				throw new BadRequestException("Local file name is not the proper name of a file.");
		}

		private static void AssertPatternOk(string Pattern)
		{
			if (Pattern.Contains('/') ||
				Pattern.Contains('\\') ||
				Pattern.Contains(Path.DirectorySeparatorChar))
			{
				throw new BadRequestException("Pattern cannot contain path characters.");
			}

			AssertFileNameOk("Pattern", Pattern, true);
		}

		private static void AssertFileNameOk(string Name, string FileName, bool Pattern)
		{
			if (string.IsNullOrEmpty(FileName))
				throw new BadRequestException(Name + " cannot be empty.");

			if (FileName.StartsWith('/') ||
				FileName.StartsWith('\\') ||
				FileName.StartsWith(Path.DirectorySeparatorChar))
			{
				throw new BadRequestException(Name + " cannot start with a path character.");
			}

			if (FileName.Contains(".."))
				throw new BadRequestException(Name + " cannot contain double period characters.");

			char[] Invalid = Pattern ? GetInvalidPatternChars() : Path.GetInvalidFileNameChars();

			if (FileName.IndexOfAny(Invalid) >= 0)
				throw new BadRequestException(Name + " contains invalid characters.");

			if (string.IsNullOrEmpty(Path.GetExtension(FileName)))
				throw new BadRequestException(Name + " must have a file extension.");
		}

		private static char[] GetInvalidPatternChars()
		{
			char[] Invalid = Path.GetInvalidFileNameChars();
			ChunkedList<char> List = new ChunkedList<char>(Invalid.Length);
			List.AddRange(Invalid);
			List.Remove('*');
			List.Remove('?');
			return List.ToArray();
		}

		/// <summary>
		/// Publishes a text file on the web.
		/// If a file with the same name exists, it is replaced.
		/// Text contents is stored UTF-8 encoded, with a Byte-Order-Mark (BOM).
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="LocalFileName">Local file name. Must not contain double period 
		/// characters or begin with a path character, to attempt to escape file 
		/// storage area. File extension must match Internet Content-Type of file 
		/// contents.</param>
		/// <param name="Content">Text content of file to publish. The contents must not 
		/// be harmful or contain illegal information.</param>
		/// <param name="AppendCrLf">If true, a carriage-return/line-feed (CRLF) is
		/// appended to the text content before publishing the file.</param>
		/// <returns>URI of published file resource.</returns>
		[McpServerTool(
			"Publish Text File",  // Title
			"Publishes a text file on the web. If a file with the " +
			"same name exists, it is replaced. Text contents is stored UTF-8 encoded, " +
			"with a Byte-Order-Mark (BOM).",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "URI of published file resource.")]
		public async Task<string> PublishTextFile(
			IJsonRpcCall Call,

			[McpStringParameter("Local File Name", "Local file name. Must not contain " +
			"double period characters or begin with a path character, to attempt to " +
			"escape file storage area. File extension must match Internet Content-Type " +
			"of file contents.", 3, 256)]
			string LocalFileName,

			[McpStringParameter("Content", "Text content of file to publish. The " +
			"contents must not be harmful or contain illegal information.")]
			string Content,

			[McpParameter("Append CRLF", "If true, a carriage-return/line-feed " +
			"(CRLF) is appended to the text content before publishing the file.")]
			bool AppendCrLf)
		{
			if (Call.User is null)
				throw new ForbiddenException("User not authenticated.");

			AssertLocalFileNameOk(LocalFileName);

			string FullFileName = Path.Combine(this.rootFolder, LocalFileName);

			if (!CanAccess(LocalFileName, Call.User, out string? Privilege))
			{
				throw ForbiddenException.AccessDenied(FullFileName, Call.User.UserName,
					Privilege);
			}

			string? BaseUri = StripResource(Call.GetBaseUrl());
			string Uri = CreateFileUrl(BaseUri, LocalFileName);

			if (AppendCrLf)
				Content += "\r\n";

			await AssertSecure(FullFileName, false, Content, Call.User);

			await Files.WriteAllTextAsync(FullFileName, Content, Strings.Utf8WithBom);

			return Uri;
		}

		/// <summary>
		/// Publishes a binary file on the web. If a file with the same name exists, it 
		/// is replaced.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="LocalFileName">Local file name. Must not contain double period 
		/// characters or begin with a path character, to attempt to escape file 
		/// storage area. File extension must match Internet Content-Type of file 
		/// contents.</param>
		/// <param name="Content">BASE64 encoded binary content of file to publish. The 
		/// contents must not be harmful, be executable, or contain illegal information.</param>
		/// <returns>URI of published file resource.</returns>
		[McpServerTool(
			"Publish Binary File",  // Title
			"Publishes a binary file on the web. If a file with the same name exists, " +
			"it is replaced.",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(CreatePrivilege)]
		[return: McpParameter("Result", "URI of published file resource.")]
		public async Task<string> PublishBinaryFile(
			IJsonRpcCall Call,

			[McpStringParameter("Local File Name", "Local file name. Must not contain " +
			"double period characters or begin with a path character, to attempt to " +
			"escape file storage area. File extension must match Internet Content-Type " +
			"of file contents.", 3, 256)]
			string LocalFileName,

			[McpStringParameter("Content", "BASE64 encoded binary content of file to " +
			"publish. The contents must not be harmful, be executable, or contain " +
			"illegal information.")]
			string Content)
		{
			if (Call.User is null)
				throw new ForbiddenException("User not authenticated.");

			AssertLocalFileNameOk(LocalFileName);

			string FullFileName = Path.Combine(this.rootFolder, LocalFileName);

			if (!CanAccess(LocalFileName, Call.User, out string? Privilege))
			{
				throw ForbiddenException.AccessDenied(FullFileName, Call.User.UserName,
					Privilege);
			}

			string? BaseUri = StripResource(Call.GetBaseUrl());
			string Uri = CreateFileUrl(BaseUri, LocalFileName);
			byte[] Bin = Convert.FromBase64String(Content);

			await AssertSecure(FullFileName, false, Bin, Call.User);

			await Files.WriteAllBytesAsync(FullFileName, Bin);

			return Uri;
		}

		/// <summary>
		/// Appends text to a published text file on the web.
		/// If the file does not exist, one is created.
		/// Text contents is stored UTF-8 encoded (with a Byte-Order-Mark (BOM) if the 
		/// file is created).
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="LocalFileName">Local file name. Must not contain double period 
		/// characters or begin with a path character, to attempt to escape file 
		/// storage area. File extension must match Internet Content-Type of file 
		/// contents.</param>
		/// <param name="Content">Text content of file to append. The contents must not 
		/// be harmful or contain illegal information.</param>
		/// <param name="AppendCrLf">If true, a carriage-return/line-feed (CRLF) is 
		/// appended to the text content before appending it to the file.</param>
		/// <returns>URI of appended (or created) published file resource.</returns>
		[McpServerTool(
			"Append Published Text File",  // Title
			"Appends text to a published text file on the web. If the file does not " +
			"exist, one is created. Text contents is stored UTF-8 encoded (with a " +
			"Byte-Order-Mark (BOM) if the file is created).",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(AppendPrivilege)]
		[return: McpParameter("Result", "URI of appended (or created) published file resource.")]
		public async Task<string> AppendPublishedTextFile(
			IJsonRpcCall Call,

			[McpStringParameter("Local File Name", "Local file name. Must not contain " +
			"double period characters or begin with a path character, to attempt to " +
			"escape file storage area. File extension must match Internet Content-Type " +
			"of file contents.", 3, 256)]
			string LocalFileName,

			[McpStringParameter("Content", "Text content of published file to append. The " +
			"contents must not be harmful or contain illegal information.")]
			string Content,

			[McpParameter("Append CRLF", "If true, a carriage-return/line-feed " +
			"(CRLF) is appended to the text content before appending it to the file.")]
			bool AppendCrLf)
		{
			if (Call.User is null)
				throw new ForbiddenException("User not authenticated.");

			AssertLocalFileNameOk(LocalFileName);

			string FullFileName = Path.Combine(this.rootFolder, LocalFileName);

			if (!CanAccess(LocalFileName, Call.User, out string? Privilege))
			{
				throw ForbiddenException.AccessDenied(FullFileName, Call.User.UserName,
					Privilege);
			}

			string? BaseUri = StripResource(Call.GetBaseUrl());
			string Uri = CreateFileUrl(BaseUri, LocalFileName);

			if (AppendCrLf)
				Content += "\r\n";

			await AssertSecure(FullFileName, true, Content, Call.User);

			if (File.Exists(FullFileName))
			{
				byte[] Bin = Encoding.UTF8.GetBytes(Content);
				await Files.AppendAllBytesAsync(FullFileName, Bin);
			}
			else
				await Files.WriteAllTextAsync(FullFileName, Content, Strings.Utf8WithBom);

			return Uri;
		}

		/// <summary>
		/// Appends data to a published binary file on the web. If the file does not 
		/// exist, one is created.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="LocalFileName">Local file name. Must not contain double period 
		/// characters or begin with a path character, to attempt to escape file 
		/// storage area. File extension must match Internet Content-Type of file 
		/// contents.</param>
		/// <param name="Content">BASE64 encoded binary content of file to append. The 
		/// contents must not be harmful, be executable, or contain illegal information.</param>
		/// <returns>URI of appended (or created) published file resource.</returns>
		[McpServerTool(
			"Append Published Binary File",  // Title
			"Appends data to a published binary file on the web. If the file does " +
			"not exist, one is created.",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(AppendPrivilege)]
		[return: McpParameter("Result", "URI of appended (or created) published file resource.")]
		public async Task<string> AppendPublishedBinaryFile(
			IJsonRpcCall Call,

			[McpStringParameter("Local File Name", "Local file name. Must not contain " +
			"double period characters or begin with a path character, to attempt to " +
			"escape file storage area. File extension must match Internet Content-Type " +
			"of file contents.", 3, 256)]
			string LocalFileName,

			[McpStringParameter("Content", "BASE64 encoded binary content of file to " +
			"append. The contents must not be harmful, be executable, or contain illegal " +
			"information.")]
			string Content)
		{
			if (Call.User is null)
				throw new ForbiddenException("User not authenticated.");

			AssertLocalFileNameOk(LocalFileName);

			string FullFileName = Path.Combine(this.rootFolder, LocalFileName);

			if (!CanAccess(LocalFileName, Call.User, out string? Privilege))
			{
				throw ForbiddenException.AccessDenied(FullFileName, Call.User.UserName,
					Privilege);
			}

			string? BaseUri = StripResource(Call.GetBaseUrl());
			string Uri = CreateFileUrl(BaseUri, LocalFileName);
			byte[] Bin = Convert.FromBase64String(Content);

			await AssertSecure(FullFileName, true, Bin, Call.User);

			await Files.AppendAllBytesAsync(FullFileName, Bin);

			return Uri;
		}

		/// <summary>
		/// Updates a published text file on the web, replacing its previous 
		/// content with new content. The file must exist. Text contents is stored UTF-8 
		/// encoded, with a Byte-Order-Mark (BOM).
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="LocalFileName">Local file name. Must not contain double period 
		/// characters or begin with a path character, to attempt to escape file 
		/// storage area. File extension must match Internet Content-Type of file 
		/// contents.</param>
		/// <param name="Content">Text content of file to update. The contents must not 
		/// be harmful or contain illegal information.</param>
		/// <param name="AppendCrLf">If true, a carriage-return/line-feed (CRLF) is 
		/// appended to the text content before updating the file.</param>
		/// <returns>URI of updated published file resource.</returns>
		[McpServerTool(
			"Update Published Text File",  // Title
			"Updates a published text file on the web, replacing its " +
			"previous content with new content. The file must exist. Text contents is " +
			"stored UTF-8 encoded, with a Byte-Order-Mark (BOM).",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(UpdatePrivilege)]
		[return: McpParameter("Result", "URI of updated published file resource.")]
		public async Task<string> UpdatePublishedTextFile(
			IJsonRpcCall Call,

			[McpStringParameter("Local File Name", "Local file name. Must not contain " +
			"double period characters or begin with a path character, to attempt to " +
			"escape file storage area. File extension must match Internet Content-Type " +
			"of file contents.", 3, 256)]
			string LocalFileName,

			[McpStringParameter("Content", "Text content of file to update. The " +
			"contents must not be harmful or contain illegal information.")]
			string Content,

			[McpParameter("Append CRLF", "If true, a carriage-return/line-feed " +
			"(CRLF) is appended to the text content before updating the file.")]
			bool AppendCrLf)
		{
			if (Call.User is null)
				throw new ForbiddenException("User not authenticated.");

			AssertLocalFileNameOk(LocalFileName);

			string FullFileName = Path.Combine(this.rootFolder, LocalFileName);

			if (!CanAccess(LocalFileName, Call.User, out string? Privilege))
			{
				throw ForbiddenException.AccessDenied(FullFileName, Call.User.UserName,
					Privilege);
			}

			if (!File.Exists(FullFileName))
				throw new NotFoundException("File not found.");

			string? BaseUri = StripResource(Call.GetBaseUrl());
			string Uri = CreateFileUrl(BaseUri, LocalFileName);

			if (AppendCrLf)
				Content += "\r\n";

			await AssertSecure(FullFileName, false, Content, Call.User);

			await Files.WriteAllTextAsync(FullFileName, Content, Strings.Utf8WithBom);

			return Uri;
		}

		/// <summary>
		/// Updates a published binary file in account-specific file storage. The file 
		/// must exist.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="LocalFileName">Local file name. Must not contain double period 
		/// characters or begin with a path character, to attempt to escape file 
		/// storage area. File extension must match Internet Content-Type of file 
		/// contents.</param>
		/// <param name="Content">BASE64 encoded binary content of file to update. The 
		/// contents must not be harmful, be executable, or contain illegal information.</param>
		/// <returns>URI of updated published file resource.</returns>
		[McpServerTool(
			"Update Published Binary File",  // Title
			"Updates a published binary file on the web. The file must exist.",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(UpdatePrivilege)]
		[return: McpParameter("Result", "URI of updated published file resource.")]
		public async Task<string> UpdatePublishedBinaryFile(
			IJsonRpcCall Call,

			[McpStringParameter("Local File Name", "Local file name. Must not contain " +
			"double period characters or begin with a path character, to attempt to " +
			"escape file storage area. File extension must match Internet Content-Type " +
			"of file contents.", 3, 256)]
			string LocalFileName,

			[McpStringParameter("Content", "BASE64 encoded binary content of file to " +
			"update. The contents must not be harmful, be executable, or contain illegal " +
			"information.")]
			string Content)
		{
			if (Call.User is null)
				throw new ForbiddenException("User not authenticated.");

			AssertLocalFileNameOk(LocalFileName);

			string FullFileName = Path.Combine(this.rootFolder, LocalFileName);

			if (!CanAccess(LocalFileName, Call.User, out string? Privilege))
			{
				throw ForbiddenException.AccessDenied(FullFileName, Call.User.UserName,
					Privilege);
			}

			if (!File.Exists(FullFileName))
				throw new NotFoundException("File not found.");

			string? BaseUri = StripResource(Call.GetBaseUrl());
			string Uri = CreateFileUrl(BaseUri, LocalFileName);
			byte[] Bin = Convert.FromBase64String(Content);

			await AssertSecure(FullFileName, false, Bin, Call.User);

			await Files.WriteAllBytesAsync(FullFileName, Bin);

			return Uri;
		}

		/// <summary>
		/// Deletes a published file on the web, regardless of type. The file must exist.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="LocalFileName">Local file name. Must not contain double period 
		/// characters or begin with a path character, to attempt to escape file 
		/// storage area. File extension must match Internet Content-Type of file 
		/// contents.</param>
		/// <returns>URI of deleted published file resource.</returns>
		[McpServerTool(
			"Delete Published File",  // Title
			"Deletes a publishjed file on the web, regardless of type. The file must exist.",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(DeletePrivilege)]
		[return: McpParameter("Result", "URI of deleted published file resource.")]
		public string DeletePublishedFile(
			IJsonRpcCall Call,

			[McpStringParameter("Local File Name", "Local file name. Must not contain " +
			"double period characters or begin with a path character, to attempt to " +
			"escape file storage area. File extension must match Internet Content-Type " +
			"of file contents.", 3, 256)]
			string LocalFileName)
		{
			if (Call.User is null)
				throw new ForbiddenException("User not authenticated.");

			AssertLocalFileNameOk(LocalFileName);

			string FullFileName = Path.Combine(this.rootFolder, LocalFileName);

			if (!CanAccess(LocalFileName, Call.User, out string? Privilege))
			{
				throw ForbiddenException.AccessDenied(FullFileName, Call.User.UserName,
					Privilege);
			}

			if (!File.Exists(FullFileName))
				throw new NotFoundException("File not found.");

			string? BaseUri = StripResource(Call.GetBaseUrl());
			string Uri = CreateFileUrl(BaseUri, LocalFileName);

			File.Delete(FullFileName);

			return Uri;
		}

		/// <summary>
		/// Searches for published files on the web that have file names matching a given 
		/// search pattern.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="Pattern">File name search pattern. Must not contain double period 
		/// characters or path characters, to attempt to escape file storage area. Use 
		/// asterisk (*) as wildcard, or questionmark (?) as a character wildcard.</param>
		/// <returns>Search result of published files on the web.</returns>
		[McpServerTool(
			"Search Published",  // Title
			"Searches for published files on the web that have file names matching a " +
			"given search pattern.",   // Description
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(SearchPrivilege)]
		[return: McpParameter("Result", "Search result of published files on the web.")]
		public SearchResult SearchPublishedFiles(
			IJsonRpcCall Call,

			[McpStringParameter("Search Pattern", "File name search pattern. Must not " +
			"contain double period characters or path characters, to attempt to " +
			"escape file storage area. Use asterisk (*) as wildcard, or questionmark (?) "+
			"as a character wildcard.", 3, 256)]
			string Pattern = "*.*")
		{
			if (Call.User is null)
				throw new ForbiddenException("User not authenticated.");

			AssertPatternOk(Pattern);

			FileResource[] AllResources = this.GetResources(Call, Call.User, "*.*");
			FileResource[] Resources = Pattern == "*.*" ? AllResources :
				this.GetResources(Call, Call.User, Pattern);

			int i, c = Resources.Length;
			string[] Files = new string[c];
			string[] ResourceUris = new string[c];
			string? BaseUrl = StripResource(Call.GetBaseUrl());

			for (i = 0; i < c; i++)
			{
				FileResource Resource = Resources[i];

				Files[i] = Path.GetRelativePath(this.rootFolder, Resource.FileName);
				ResourceUris[i] = CreateFileUrl(BaseUrl, Files[i]);
			}

			return new SearchResult(c, AllResources.Length, Pattern, Files, ResourceUris);
		}

		/// <summary>
		/// Edits a published file on the web.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="LocalFileName">Local file name. Must not contain double period 
		/// characters or begin with a path character, to attempt to escape file 
		/// storage area. File extension must match Internet Content-Type of file 
		/// contents.</param>
		/// <param name="Sensitive">If the contents of the file are sensitive, set this to
		/// true. Sensitive information will be edited in a separate protected window and
		/// not inline.</param>
		/// <returns>URI of updated published file resource.</returns>
		[McpServerTool(
			"Edit Published",  // Title
			"Edits a published file on the web.",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(EditPrivilege)]
		[return: McpParameter("Result", "URI of updated published file resource.")]
		public async Task<string> EditPublishedFile(IJsonRpcCall Call,

			[McpStringParameter("Local File Name", "Local file name. Must not contain " +
			"double period characters or begin with a path character, to attempt to " +
			"escape file storage area. File extension must match Internet Content-Type " +
			"of file contents.", 3, 256)]
			string LocalFileName,

			[McpParameter("Sensitive", "If the contents of the file are sensitive, set " +
			"this to true. Sensitive information will be edited in a separate protected " +
			"window and not inline.")]
			bool Sensitive)
		{
			if (Call.User is null)
				throw new ForbiddenException("User not authenticated.");

			AssertLocalFileNameOk(LocalFileName);

			string FullFileName = Path.Combine(this.rootFolder, LocalFileName);

			if (!CanAccess(LocalFileName, Call.User, out string? Privilege))
			{
				throw ForbiddenException.AccessDenied(FullFileName, Call.User.UserName,
					Privilege);
			}

			if (!File.Exists(FullFileName))
				throw new NotFoundException("File not found.");

			string? BaseUri = StripResource(Call.GetBaseUrl());
			string Uri = CreateFileUrl(BaseUri, LocalFileName);

			Session? Session = await this.TryGetMcpSession(Call)
				?? throw new ForbiddenException("No MCP session active.");

			InternetContent.TryGetContentType(Path.GetExtension(LocalFileName), out string? ContentType);

			if (FileResource.IsTextFile(ContentType))
			{
				TextContents Contents = new TextContents()
				{
					FileContents = await Files.ReadAllTextAsync(FullFileName)
				};

				bool? Result = await this.ElicitUserInput(Call,
					"Edit the contents of the following published text file.",
					Contents, Sensitive, Session, 5 * 60 * 1000);

				if (!Result.HasValue)
					throw new Exception("User input expected.");

				if (!Result.Value)
					throw new Exception("User declined to provide input.");

				await AssertSecure(FullFileName, false, Contents.FileContents, Call.User);

				await Files.WriteAllTextAsync(FullFileName, Contents.FileContents,
					Strings.Utf8WithBom);
			}
			else
			{
				BinaryContents Contents = new BinaryContents()
				{
					FileContents = Convert.ToBase64String(
						await Files.ReadAllBytesAsync(FullFileName))
				};

				bool? Result = await this.ElicitUserInput(Call,
					"Edit the BASE64-encoded contents of the following published binary file.",
					Contents, Sensitive, Session, 5 * 60 * 1000);

				if (!Result.HasValue)
					throw new Exception("User input expected.");

				if (!Result.Value)
					throw new Exception("User declined to provide input.");

				byte[] Bin = Convert.FromBase64String(Contents.FileContents);

				await AssertSecure(FullFileName, false, Bin, Call.User);

				await Files.WriteAllBytesAsync(FullFileName, Bin);
			}

			return Uri;
		}

		private class TextContents
		{
			[McpStringParameter("Text", "Text contents of the published file being edited.")]
			public string? FileContents;
		}

		private class BinaryContents
		{
			[McpStringParameter("Binary", "BASE64-encoded Binary contents of the published file being edited.")]
			public string? FileContents;
		}

		private static async Task AssertSecure(string FullFileName, bool Append, string Contents,
			IUser User)
		{
			if (ScriptInfo(FullFileName, out bool EntireFile, out Delimiters? Delimiters,
				out ScriptAuthenticator? Authenticator))
			{
				await AssertSecure(FullFileName, Append, Contents, User, EntireFile,
					Delimiters, Authenticator);
			}
		}

		private static async Task AssertSecure(string FullFileName, bool Append, byte[] Contents,
			IUser User)
		{
			if (ScriptInfo(FullFileName, out bool EntireFile, out Delimiters? Delimiters,
				out ScriptAuthenticator? Authenticator))
			{
				await AssertSecure(FullFileName, Append, Contents, User, EntireFile,
					Delimiters, Authenticator);
			}
		}

		private static bool ScriptInfo(string FullFileName, out bool EntireFile,
			out Delimiters? Delimiters, out ScriptAuthenticator? Authenticator)
		{
			string Extension = Path.GetExtension(FullFileName);
			if (Extension.StartsWith("."))
				Extension = Extension[1..];

			switch (Extension.ToLowerInvariant())
			{
				case "script":
				case "ws":
					EntireFile = true;
					Delimiters = null;
					Authenticator = new WebScriptAuthenticator();
					return true;

				case "md":
				case "markdown":
					EntireFile = false;
					Delimiters = new Delimiters("{{", "}}");
					Authenticator = new MarkdownAuthenticator();
					return true;

				case "cssx":
					EntireFile = false;
					Delimiters = new Delimiters("¤", "¤");
					Authenticator = null;
					return true;

				case "htmlx":
				case "jsx":
					EntireFile = false;
					Delimiters = new Delimiters("{{", "}}");
					Authenticator = null;
					return true;

				case "xml":
				case "xsd":
					EntireFile = false;
					Delimiters = null;
					Authenticator = new XmlAuthenticator();
					return true;

				default:
					EntireFile = false;
					Delimiters = null;
					Authenticator = null;
					return false;
			}
		}

		private static async Task AssertSecure(string FullFileName, bool Append, byte[] Contents,
			IUser User, bool EntireFile, Delimiters? Delimiters, ScriptAuthenticator? Authenticator)
		{
			if (Append)
			{
				byte[] Prev = await Files.ReadAllBytesAsync(FullFileName);
				int c = Prev.Length;
				int d = Contents.Length;
				byte[] Appended = new byte[c + d];

				Buffer.BlockCopy(Prev, 0, Appended, 0, c);
				Buffer.BlockCopy(Contents, 0, Appended, c, d);

				Contents = Appended;
			}

			string s = Strings.GetString(Contents, Encoding.UTF8);

			await AssertSecure(FullFileName, false, s, User, EntireFile, Delimiters, Authenticator);
		}

		private static async Task AssertSecure(string FullFileName, bool Append, string Contents,
			IUser User, bool EntireFile, Delimiters? Delimiters, ScriptAuthenticator? Authenticator)
		{
			bool HasScript = false;

			if (Append)
			{
				string Prev = await Files.ReadAllTextAsync(FullFileName);
				Contents = Prev + Contents;
			}

			if (EntireFile)
				AssertSecure(FullFileName, Contents, User, Authenticator);
			else if (!(Delimiters is null))
			{
				Contents = AssertSecure(FullFileName, Contents, Delimiters, User, Authenticator,
					out HasScript);
			}

			if (!(Authenticator is null))
			{
				foreach (Expression Script in await Authenticator.AnalyzeContents(Contents, HasScript))
					AssertSecure(FullFileName, Script, User, Authenticator);

				if (!(Authenticator.UnknownScript is null) &&
					!ScriptMcpServer.IsAuthorized(new Expression("Evaluate(Script)"), User, out _))
				{
					string Msg = "The file contains " + Authenticator.UnknownScript +
						". It can run script that cannot be checked when the file is published. " +
						"This requires the privilege to use the script function Evaluate.";

					Log.Warning(Msg, FullFileName, User.UserName);

					throw new UnauthorizedAccessException(Msg);
				}

				if (!Authenticator.Valid)
				{
					string Msg = Authenticator.Message ?? "Attempt to publish unauthorized script.";

					Log.Warning(Msg, FullFileName, User.UserName);

					throw new UnauthorizedAccessException(Msg);
				}
			}
		}

		private static void AssertSecure(string FullFileName, string Script, IUser User,
			ScriptAuthenticator? Authenticator)
		{
			AssertSecure(FullFileName, new Expression(Script, nameof(PublishMcpServer) + "/" + User.UserName),
				User, Authenticator);
		}

		private static void AssertSecure(string FullFileName, Expression Parsed, IUser User,
			ScriptAuthenticator? Authenticator)
		{
			if (!ScriptMcpServer.IsAuthorized(Parsed, User, out ScriptNode? Node))
			{
				Log.Warning("Attempt to publish unauthorized script.",
					FullFileName, User.UserName,
					new KeyValuePair<string, object>("Subscript", Node?.SubExpression ?? string.Empty));

				throw new UnauthorizedAccessException("Attempt to publish unauthorized script.");
			}

			if (!(Authenticator is null))
			{
				if (!Parsed.ForAll(Authenticator.Process, null, SearchMethod.TreeOrder) ||
					!Authenticator.Valid)
				{
					string Msg = Authenticator.Message ?? "Attempt to publish unauthorized script.";

					Log.Warning(Msg, FullFileName, User.UserName);

					throw new UnauthorizedAccessException(Msg);
				}
			}
		}

		/// <summary>
		/// Checks script between delimiters, without evaluating it. Evaluating it would have side
		/// effects, and script using the web request, or information about the user, would fail.
		/// </summary>
		/// <param name="FullFileName">Name of file being published.</param>
		/// <param name="WebContent">Contents of file.</param>
		/// <param name="Delimiters">Script delimiters.</param>
		/// <param name="User">User publishing the file.</param>
		/// <param name="Authenticator">Optional script authenticator.</param>
		/// <param name="HasScript">If script was found.</param>
		/// <returns>Contents, without the script.</returns>
		private static string AssertSecure(string FullFileName, string WebContent,
			Delimiters Delimiters, IUser User, ScriptAuthenticator? Authenticator, out bool HasScript)
		{
			StringBuilder Result = new StringBuilder();
			int i = 0;
			int c = WebContent.Length;
			int j, k;

			HasScript = false;

			while (i < c)
			{
				// Same type of search as when the script is evaluated.

				j = WebContent.IndexOf(Delimiters.Left, i);
				if (j < 0)
					break;

				k = WebContent.IndexOf(Delimiters.Right, j + Delimiters.Left.Length);
				if (k < 0)
					break;

				Result.Append(WebContent[i..j]);

				AssertSecure(FullFileName, WebContent[(j + Delimiters.Left.Length)..k], User, Authenticator);
				HasScript = true;

				i = k + Delimiters.Right.Length;
			}

			if (i < c)
				Result.Append(WebContent[i..]);

			return Result.ToString();
		}
	}
}
