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
		internal const int NrSpecialArguments = 3;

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
			{
				this.Call = Call;
				this.User = Call.User;

				if (Call is HttpJsonRpcCall HttpCall)
				{
					this.Request = HttpCall.Request;
					this.Response = HttpCall.Response;
				}
			}

			if (c > 1)
				this.Id = Arguments![1];

			if (c > 2 && Arguments![2] is Dictionary<string, object?> MetaData)
				this.MetaData = MetaData;
		}

		/// <summary>
		/// JSON-RPC Call object
		/// </summary>
		public IJsonRpcCall? Call { get; }

		/// <summary>
		/// HTTP Request object, if the call has been made over HTTP.
		/// </summary>
		public HttpRequest? Request { get; }

		/// <summary>
		/// HTTP Response object, if the call has been made over HTTP.
		/// </summary>
		public HttpResponse? Response { get; }

		/// <summary>
		/// JSON-RPC Id of request, if any. It can be a string or a number.
		/// </summary>
		public object? Id { get; }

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
		/// Sets parameter information for special arguments.
		/// </summary>
		/// <param name="Parameters">Parameter information</param>
		internal static void SetSpecialArguments(IProtectedParameterInfo[] Parameters)
		{
			Parameters[0] = new SpecialParameterInfo(typeof(IJsonRpcCall), "JsonRpcCall", 0, false, false);
			Parameters[1] = new SpecialParameterInfo(typeof(object), "JsonRpcId", 1, true, false);
			Parameters[2] = new SpecialParameterInfo(typeof(Dictionary<string, object?>), "JsonRpcMetaData", 2, false, true);
		}

		/// <summary>
		/// Gets the MCP session of the call.
		/// </summary>
		/// <param name="McpServer">MCP Server</param>
		internal async Task LoadSession(McpServerModel McpServer)
		{
			if (!(this.Call is null))
				this.Session = await McpServer.TryGetMcpSession(this.Call);
		}
	}
}
