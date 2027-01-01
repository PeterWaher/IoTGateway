using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Mcp.Script.Responses;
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
using Waher.Runtime.Cache;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Script;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Security;
using Waher.Security.JWT;

namespace Waher.Mcp.Script
{
	/// <summary>
	/// MCP Server resource for working with script.
	/// </summary>
	[OAuthResourceName("MCP Server for validating, authorizing and executing script.")]
	[McpScopeRoot("MCP:Script")]
	public class ScriptMcpServer : HttpMcpServerResource, IDisposable
	{
		internal const string ScriptExecutionPrivilege = "Admin.Lab.Script";
		internal const string BasePrivilege = OAuthResource.OAuthScopePrivilegePrefix + "MCP.Script";
		internal const string ToolsPrivilege = BasePrivilege + ".Tools";
		internal const string ResourcesPrivilege = BasePrivilege + ".Resources";
		internal const string ListPrivilege = ResourcesPrivilege + ".List";
		internal const string ReadPrivilege = ResourcesPrivilege + ".Read";
		internal const string ParsePrivilege = ToolsPrivilege + ".Parse";
		internal const string AuthorizePrivilege = ToolsPrivilege + ".Authorize";
		internal const string ExecutePrivilege = ToolsPrivilege + ".Execute";
		internal const string FindPrivilege = ToolsPrivilege + ".Find";
		internal const string OverloadsPrivilege = ToolsPrivilege + ".Overloads";
		internal const string ClearPrivilege = ToolsPrivilege + ".Clear";

		private static readonly Cache<string, Variables> variables = CreateCache();
		private bool disposed = false;

		private static Cache<string, Variables> CreateCache()
		{
			Cache<string, Variables> Result = new Cache<string, Variables>(int.MaxValue,
				TimeSpan.MaxValue, TimeSpan.FromHours(1));
			Result.Removed += Variables_Removed;

			return Result;
		}

		private static Task Variables_Removed(object Sender,
			CacheItemEventArgs<string, Variables> e)
		{
			e.Value.Clear();
			return Task.CompletedTask;
		}

		/// <summary>
		/// MCP Server resource for working with script.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public ScriptMcpServer(string ResourceName, ISnifferSet? SnifferSet)
			: this(ResourceName, GetDefaultIcons(), null, SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for working with script.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public ScriptMcpServer(string ResourceName, Icon[] Icons, Uri? WebSiteUri, 
			ISnifferSet? SnifferSet)
			: this(ResourceName, 
				  "Script",   // Name
				  "Script",  // Title
				  typeof(ScriptMcpServer).Assembly.GetName().Version.ToString(),
				  "A Model Context Protocol (MCP) server resource permitting MCP clients " +
				  "to parse, authorize and execute script.",
				  Icons,
				  WebSiteUri,
				  "Use the Parse tool to ensure script syntax is correct. Use the Authorize " +
				  "tool to ensure you are allowed to execute the script. The Execute tool " +
				  "can be used to execute the script. Available functions can be " +
				  "searched for using the Find tool. Any overloads a function may have " +
				  "can be retrieved using the Overloads tool. The Clear tool clears any " +
				  "variables the user has in memory. Variables created during execution " +
				  "of script are maintained in-memory and are automatically cleared when " +
				  "not used for one hour, or when server restarts. Script documentation is " +
				  "available via a resource link. Markdown can be used to present content " +
				  "on the web. Markdown documents may embed script. Markdown documentation " +
				  "is available via a resource link also.",
				  SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for working with script.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Name">Name of server.</param>
		/// <param name="Title">Title of server.</param>
		/// <param name="Version">Version of server.</param>
		/// <param name="Description">Description of server.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="Instructions">Instructions for server.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public ScriptMcpServer(string ResourceName, string Name, string Title, 
			string Version, string Description, Icon[] Icons, Uri? WebSiteUri,
			string Instructions, ISnifferSet? SnifferSet)
			: base(ResourceName, Name, Title, Version, Description, Icons, WebSiteUri,
				Instructions, SnifferSet)
		{
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			if (!this.disposed)
			{
				variables.Clear();
				this.disposed = true;
			}
		}

		/// <summary>
		/// If resources published by the MCP Server require authentication. If true, 
		/// the client must authenticate before resources can be listed or read.
		/// </summary>
		public override bool ResourcesRequireAuthentication => false;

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
		/// MCP server resource documentation, as an array of key-value pairs.
		/// The Key represents Markdown (true) or plain text (false), and the Value
		/// represents the documentation text. Each entry in the array represents a
		/// paragraph.
		/// </summary>
		public override KeyValuePair<bool, string>[] ResourceDocumentation
		{
			get
			{
				StringBuilder sb = new StringBuilder();

				sb.Append("For a reference documentation of the script syntax supported, ");
				sb.Append("see the [Script Syntax page](");
				sb.Append(this.GetScriptDocumentationUri());
				sb.Append("). For a reference documentation of the markdown syntax ");
				sb.Append("supported, see the [Markdown Syntax page](");
				sb.Append(this.GetMarkdownDocumentationUri());
				sb.Append(')');

				return new KeyValuePair<bool, string>[]
				{
					new KeyValuePair<bool, string>(true, sb.ToString())
				};
			}
		}

		/// <summary>
		/// Gets a URI pointing to the script reference documentation.
		/// </summary>
		/// <returns>URI</returns>
		public Uri GetScriptDocumentationUri()
		{
			return this.GetDocumentationUri("Script.md");
		}

		/// <summary>
		/// Gets a URI pointing to the script reference documentation.
		/// </summary>
		/// <returns>URI</returns>
		public Uri GetMarkdownDocumentationUri()
		{
			return this.GetDocumentationUri("Markdown.md");
		}

		/// <summary>
		/// Gets a URI pointing to a documentation resource.
		/// </summary>
		/// <returns>URI</returns>
		public Uri GetDocumentationUri(string LocalFile)
		{
			StringBuilder sb = new StringBuilder();
			UriKind Kind = UriKind.Relative;

			if (Types.TryGetModuleParameter("Domain", out string Domain))
			{
				Kind = UriKind.Absolute;

				if (this.FirstServer.OpenHttpsPorts.Length > 0)
				{
					sb.Append("https://");
					sb.Append(Domain);

					if (Array.IndexOf(this.FirstServer.OpenHttpsPorts, 443) < 0)
					{
						sb.Append(':');
						sb.Append(this.FirstServer.OpenHttpsPorts[0]);
					}
				}
				else
				{
					sb.Append("http://");
					sb.Append(Domain);

					if (Array.IndexOf(this.FirstServer.OpenHttpPorts, 80) < 0 &&
						this.FirstServer.OpenHttpPorts.Length > 0)
					{
						sb.Append(':');
						sb.Append(this.FirstServer.OpenHttpPorts[0]);
					}
				}
			}

			sb.Append('/');
			sb.Append(LocalFile);

			if (Uri.TryCreate(sb.ToString(), Kind, out Uri Result))
				return Result;
			else
				return new Uri("https://waher.se/" + LocalFile);
		}

		/// <summary>
		/// Gets available resources.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="User">MCP Client user requesting resources.</param>
		/// <param name="Session">MCP Session, if available.</param>
		/// <returns>Array of resources.</returns>
		public override Task<Resource[]> GetResources(IJsonRpcCall Call, IUser? User, Session? Session)
		{
			ChunkedList<Resource> Result = new ChunkedList<Resource>();

			if (this.FirstServer.TryGetFileName("/Script.md", out string FileName))
			{
				Result.Add(new FileResource("Script.md", "Script documentation",
					"Markdown document containing the script reference documentation.",
					this.GetScriptDocumentationUri(), FileName));
			}

			if (this.FirstServer.TryGetFileName("/Markdown.md", out FileName))
			{
				Result.Add(new FileResource("Markdown.md", "Markdown documentation",
					"Markdown document containing the markdown reference documentation.",
					this.GetMarkdownDocumentationUri(), FileName));
			}

			return Task.FromResult(Result.ToArray());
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
			if (Uri == this.GetScriptDocumentationUri())
			{
				return Task.FromResult<Resource?>(new FileResource("Script.md",
					"Script documentation",
					"Markdown document containing the script reference documentation.",
					Uri, "Script.md"));
			}
			else if (Uri == this.GetMarkdownDocumentationUri())
			{
				return Task.FromResult<Resource?>(new FileResource("Markdown.md",
					"Markdown documentation",
					"Markdown document containing the markdown reference documentation.",
					Uri, "Markdown.md"));
			}
			else
				return Task.FromResult<Resource?>(null);
		}

		/// <summary>
		/// Attempts to parse script.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="Script">Script to parse, in text form.</param>
		/// <returns>If the script could be successfully parsed.</returns>
		[McpServerTool(
			"Parse",  // Title
			"Attempts to parse script.",   // Description
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ParsePrivilege)]
		[return: McpParameter("Result", "If the script could be successfully parsed.")]
		public SyntaxResponse Parse(
			IJsonRpcCall Call,

			[McpStringParameter("Script", "Script to parse, in text form.")]
			string Script)
		{
			string? UserName = Call.User?.UserName;
			if (string.IsNullOrEmpty(UserName))
				throw new ForbiddenException("User not authenticated.");

			try
			{
				new Expression(Script, nameof(ScriptMcpServer) + "/" + UserName);
				return new SyntaxResponse(true, "Script successfully parsed.");
			}
			catch (ScriptRuntimeException ex)
			{
				return new SyntaxResponse(ex);
			}
			catch (ScriptException ex)
			{
				return new SyntaxResponse(ex);
			}
			catch (Exception ex)
			{
				return new SyntaxResponse(false, "Unable to parse script. " +
					"The following error was reported: " + ex.Message);
			}
		}

		/// <summary>
		/// Checks if the user is authorized to execute a script.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="Script">Script to check, in text form.</param>
		/// <returns>If the user is authorized to execute the script.</returns>
		[McpServerTool(
			"Authorize",  // Title
			"Checks if the user is authorized to execute a script.",   // Description
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(AuthorizePrivilege)]
		[return: McpParameter("Result", "If the user is authorized to execute the script.")]
		public SyntaxResponse Authorize(
			IJsonRpcCall Call,

			[McpStringParameter("Script", "Script to check, in text form.")]
			string Script)
		{
			string? UserName = Call.User?.UserName;
			if (string.IsNullOrEmpty(UserName))
				throw new ForbiddenException("User not authenticated.");

			try
			{
				Expression Parsed = new Expression(Script,
					nameof(ScriptMcpServer) + "/" + UserName);

				if (IsAuthorized(Parsed, Call.User, out ScriptNode? Forbidden))
					return new SyntaxResponse(true, "Authorized to execute script.");
				else
					return new SyntaxResponse(Forbidden, "Not authorized to execute script.");
			}
			catch (ScriptRuntimeException ex)
			{
				return new SyntaxResponse(ex);
			}
			catch (ScriptException ex)
			{
				return new SyntaxResponse(ex);
			}
			catch (Exception ex)
			{
				return new SyntaxResponse(false, "Unable to parse script. " +
					"The following error was reported: " + ex.Message);
			}
		}

		/// <summary>
		/// Checks if a user is authorized to execute a script expression.
		/// </summary>
		/// <param name="Expression">Script expression.</param>
		/// <param name="User">User</param>
		/// <param name="Forbidden">First script node that user is not allowed to execute.</param>
		/// <returns>If user is authorized to execute the script.</returns>
		public static bool IsAuthorized(Expression Expression, IUser? User,
			out ScriptNode? Forbidden)
		{
			// The scopes of the token have been checked, when access was given to the tool. What
			// script can be executed depends on the privileges of the user itself.

			User = ScopedUser.GetUser(User);

			if (!(User?.HasPrivilege(ExecutePrivilege) ?? false) ||
				!(User?.HasPrivilege(ScriptExecutionPrivilege) ?? false))
			{
				Forbidden = null;
				return false;
			}

			ScriptNode? FirstFail = null;

			bool Result = Expression.ForAll((ScriptNode Node, out ScriptNode? NewNode, object State) =>
			{
				NewNode = null;

				if (User?.HasPrivilege("Script." + Node.GetType().FullName) ?? false)
					return true;
				else
				{
					FirstFail = Node;
					return false;
				}
			}, null, SearchMethod.TreeOrder);

			Forbidden = FirstFail;
			return Result;
		}

		/// <summary>
		/// Executes a script.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <param name="Script">Script to execute, in text form.</param>
		/// <param name="TimeoutMilliseconds">Timeout, in milliseconds.</param>
		/// <returns>Response returned from the execution.</returns>
		[McpServerTool(
			"Execute",  // Title
			"Executes a script.",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			false,  // Idempotent
			true)]  // OpenWorldAccess
		[RequiredPrivilege(ExecutePrivilege)]
		[RequiredPrivilege(ScriptExecutionPrivilege)]
		[return: McpParameter("Result", "Response returned from the execution.")]
		public async Task<ExecutionResponse> Execute(
			IJsonRpcCall Call,

			[McpStringParameter("Script", "Script to check, in text form.")]
			string Script,

			[McpIntegerParameter("Timeout (ms)", "Timeout, in milliseconds.", 0, 1000 * 60 * 60)]
			int TimeoutMilliseconds)
		{
			if (TimeoutMilliseconds <= 0 || TimeoutMilliseconds > 1000 * 60 * 60)
				throw new BadRequestException("Invalid timeout.");

			string? UserName = Call.User?.UserName;
			if (string.IsNullOrEmpty(UserName))
				throw new ForbiddenException("User not authenticated.");

			try
			{
				Expression Parsed = new Expression(Script,
					nameof(ScriptMcpServer) + "/" + UserName);

				if (!IsAuthorized(Parsed, Call.User, out ScriptNode? Forbidden))
					return new ExecutionResponse(Forbidden, "Not authorized to execute script.");

				if (!variables.TryGetValue(UserName, out Variables Variables))
				{
					Variables = new Variables();
					variables[UserName] = Variables;
				}

				bool Aborted = false;
				bool Completed = false;

				try
				{
					_ = Task.Delay(TimeoutMilliseconds).ContinueWith(_ =>
					{
						if (!Completed)
						{
							Aborted = true;
							Variables.Abort();
						}
					});

					object Result = await Parsed.EvaluateAsync(Variables);
					return new ExecutionResponse(Result);
				}
				finally
				{
					Completed = true;
					if (Aborted)
						Variables.CancelAbort();
				}
			}
			catch (ScriptRuntimeException ex)
			{
				return new ExecutionResponse(ex);
			}
			catch (ScriptException ex)
			{
				return new ExecutionResponse(ex);
			}
			catch (Exception ex)
			{
				return new ExecutionResponse(false, "Unable to parse script. " +
					"The following error was reported: " + ex.Message);
			}
		}

		/// <summary>
		/// Finds script functions, constants or keywords
		/// </summary>
		/// <param name="SearchFor">Searches for script functions, constants or keywords
		/// containing this value in their names. The empty string will return all names. 
		/// Search is case-insensitive</param>
		/// <returns>Script functions, constants or keywords containing the search string.</returns>
		[McpServerTool(
			"Find",  // Title
			"Finds script functions, constants or keywords.",   // Description
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(FindPrivilege)]
		[return: McpParameter("Result", "Script functions, constants or keywords containing the search string.")]
		public FindResponse Find(
			[McpStringParameter("Search For", "Searches for script functions, constants " +
			"or keywords containing this value in their names. The empty string will " +
			"return all names. Search is case-insensitive.")]
			string SearchFor)
		{
			return new FindResponse(
				Expression.SearchFunctionNames(SearchFor),
				Expression.SearchConstantNames(SearchFor),
				Expression.SearchKeywordNames(SearchFor));
		}

		/// <summary>
		/// Finds script function overloads
		/// </summary>
		/// <param name="FunctionName">Name of function whose overloads (different function 
		/// arguments) are to be returned. Name is case-insensitive.</param>
		/// <returns>Script function overloads.</returns>
		[McpServerTool(
			"Find",  // Title
			"Finds script functions.",   // Description
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(OverloadsPrivilege)]
		[return: McpParameter("Result", "Script function overloads.")]
		public OverloadsResponse Overloads(
			[McpStringParameter("FunctionName", "Name of function whose overloads " +
			"(different function arguments) are to be returned. Name is case-insensitive.")]
			string FunctionName)
		{
			string[]? Overloads = Expression.GetOverloads(FunctionName);

			if (Overloads is null)
				return new OverloadsResponse(false, "Function not found.");
			else
				return new OverloadsResponse(Overloads);
		}

		/// <summary>
		/// Clears the variables collection for the user.
		/// </summary>
		/// <param name="Call">JSON-RPC Call object.</param>
		/// <returns>Response indicating success or failure.</returns>
		[McpServerTool(
			"Clear",  // Title
			"Clears the variables collection for the user.",   // Description
			"",     // IconsMethod, use default icons
			true,   // CanModifyEnvironment
			true,   // CanDestroyEnvironment
			true,   // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(ClearPrivilege)]
		[return: McpParameter("Result", "Response indicating success or failure.")]
		public GenericResponse Clear(
			IJsonRpcCall Call)
		{
			string? UserName = Call.User?.UserName;
			if (string.IsNullOrEmpty(UserName))
				throw new ForbiddenException("User not authenticated.");

			if (!variables.TryGetValue(UserName, out Variables Variables))
				return new GenericResponse(false, "No variables available to clear.");
			else
			{
				Variables.Clear();
				return new GenericResponse(true, "Variables cleared.");
			}
		}

	}
}
