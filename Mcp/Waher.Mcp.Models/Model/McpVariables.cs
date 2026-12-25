using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Networking.HTTP;
using Waher.Networking.HTTP.JsonRpc.Methods;
using Waher.Networking.HTTP.JsonRpc.Transports;
using Waher.Networking.HTTP.Mcp.Model.Server;
using Waher.Script;
using Waher.Security;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// MCP variables used in dynamic resources.
	/// </summary>
	public class McpVariables : Variables
	{
		/// <summary>
		/// Number of special arguments recognized.
		/// </summary>
		internal const int NrSpecialArguments = 5;

		/// <summary>
		/// MCP variables used in dynamic resources.
		/// </summary>
		/// <param name="CommonVariables">Common variables.</param>
		/// <param name="Arguments">Arguments</param>
		public McpVariables(Variables CommonVariables, object?[]? Arguments)
			: base()
		{
			this.ContextVariables = CommonVariables;

			int c = Arguments?.Length ?? 0;

			if (c > 0 && Arguments![0] is IJsonRpcCall Call)
				this.Call = Call;

			if (c > 1 && Arguments![1] is HttpRequest Request)
				this.Request = Request;

			if (c > 2 && Arguments![2] is HttpResponse Response)
				this.Response = Response;

			if (c > 3 && !(Arguments![3] is null))
				this.Id = Arguments[3]!.ToString();     // IDs can be strings or numbers.

			if (c > 4 && Arguments![4] is Dictionary<string, object?> MetaData)
				this.MetaData = MetaData;
		}

		/// <summary>
		/// JSON-RPC Call object
		/// </summary>
		public IJsonRpcCall? Call { get; }

		/// <summary>
		/// HTTP Request object
		/// </summary>
		public HttpRequest? Request { get; }

		/// <summary>
		/// HTTP Response object
		/// </summary>
		public HttpResponse? Response { get; }

		/// <summary>
		/// JSON-RPC Id of request, if any.
		/// </summary>
		public string? Id { get; }

		/// <summary>
		/// MCP Session, if any.
		/// </summary>
		public Session? Session { get; internal set; }

		/// <summary>
		/// Authenticated user, if any.
		/// </summary>
		public IUser? User { get; internal set; }

		/// <summary>
		/// JSON-RPC Meta-Data of request, if any.
		/// </summary>
		public Dictionary<string, object?>? MetaData { get; }

		/// <summary>
		/// Sets parameter information for special arguments. These are provided by the server when the tool or prompt is called. They
		/// are neither shown to clients, nor can they be provided by clients.
		/// </summary>
		/// <param name="Parameters">Parameter information</param>
		internal static void SetSpecialArguments(IProtectedParameterInfo[] Parameters)
		{
			Parameters[0] = new SpecialParameterInfo(typeof(IJsonRpcCall), "JsonRpcCall", 0);
			Parameters[1] = new SpecialParameterInfo(typeof(HttpRequest), "HttpRequest", 1);
			Parameters[2] = new SpecialParameterInfo(typeof(HttpResponse), "HttpResponse", 2);
			Parameters[3] = new SpecialParameterInfo(typeof(object), "JsonRpcId", 3, false, true);
			Parameters[4] = new SpecialParameterInfo(typeof(Dictionary<string, object?>), "JsonRpcMetaData", 4, true, false);
		}

		/// <summary>
		/// Checks authenticated user, if any, based on the current call and session.
		/// </summary>
		/// <param name="McpServer">MCP Server</param>
		internal async Task CheckAuthenticatedUser(McpServerModel McpServer)
		{
			if (!(this.Call is null))
			{
				this.Session = await McpServer.TryGetMcpSession(this.Call);

				if (!(this.Session is null))
					this.User = await McpServer.GetAuthenticatedUser(this.Call, this.Session);
			}
		}
	}
}
