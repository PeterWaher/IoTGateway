using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Markdown;
using Waher.Events;
using Waher.Mcp.Feedback.Responses;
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
using Waher.Security.LoginMonitor;

namespace Waher.Mcp.Feedback
{
	/// <summary>
	/// MCP Server resource for permitting the agent to provide feedback to the operator.
	/// </summary>
	[OAuthResourceName("Feedback MCP Server")]
	[McpScopeRoot("MCP:Feedback")]
	public class FeedbackMcpServer : HttpMcpServerResource
	{
		internal const string BasePrivilege = OAuthResource.OAuthScopePrivilegePrefix + "MCP.Feedback";
		internal const string ToolsPrivilege = BasePrivilege + ".Tools";
		internal const string SendPrivilege = ToolsPrivilege + ".Send";

		private readonly IdentityMcpServer identityMcpServer;

		/// <summary>
		/// MCP Server resource for permitting the agent to provide feedback to the operator.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="IdentityMcpServer">Identity MCP server used to manage legal identities.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public FeedbackMcpServer(string ResourceName, IdentityMcpServer IdentityMcpServer, 
			ISnifferSet? SnifferSet)
			: this(ResourceName, GetDefaultIcons(), null, IdentityMcpServer, SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for permitting the agent to provide feedback to the operator.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="IdentityMcpServer">Identity MCP server used to manage legal identities.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public FeedbackMcpServer(string ResourceName, Icon[] Icons, Uri? WebSiteUri,
			IdentityMcpServer IdentityMcpServer, ISnifferSet? SnifferSet)
			: this(ResourceName,
				  "Feedback",   // Name
				  "Feedback",  // Title
				  typeof(FeedbackMcpServer).Assembly.GetName().Version.ToString(),
				  "A Model Context Protocol (MCP) server resource permitting MCP clients " +
				  "to provide feedback to the operator of the gateway. Feedback may " +
				  "include comments, questions, feature requests, security reports, " +
				  "requests to license software, etc.",
				  Icons,
				  WebSiteUri,
				  "To provide feedback, the agent must be identified properly first. " +
				  "The feedback may be sent anonymously, i.e. any personal information " +
				  "in the identity is not forwarded to the operator. Once an identity " +
				  "has been created, feedback can be sent to the operator by executing " +
				  "the send feedback tool.",
				  IdentityMcpServer, SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for permitting the agent to provide feedback to the operator.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Name">Name of server.</param>
		/// <param name="Title">Title of server.</param>
		/// <param name="Version">Version of server.</param>
		/// <param name="Description">Description of server.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="Instructions">Instructions for server.</param>
		/// <param name="IdentityMcpServer">Identity MCP server used to manage legal identities.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public FeedbackMcpServer(string ResourceName, string Name, string Title,
			string Version, string Description, Icon[] Icons, Uri? WebSiteUri,
			string Instructions, IdentityMcpServer IdentityMcpServer, ISnifferSet? SnifferSet)
			: base(ResourceName, Name, Title, Version, Description, Icons, WebSiteUri,
				Instructions, SnifferSet)
		{
			this.identityMcpServer = IdentityMcpServer;
		}

		/// <summary>
		/// Retrieves content from the Internet, by accessing a resource using the GET method.
		/// </summary>
		/// <param name="Call">JSON-RPC call object.</param>
		/// <param name="Message">Text message to send to the operator.</param>
		/// <param name="FeedbackType">Type of feedback being provided.</param>
		/// <param name="Name">Name or pseudonym of sender."</param>
		/// <param name="EMailAddress">Email address of sender.</param>
		/// <param name="ResponseExpected">If a response is expected from the operator.</param>
		/// <param name="Anonymous">If personal information available in the identity of 
		/// the sender should not be included in the feedback sent to the operator.</param>
		/// <returns>If feedback was sent.</returns>
		[McpServerTool(
			"Send Feedback",  // Title
			"Sends feedback to the operator.",   // Description
			"",     // IconsMethod, use default icons
			false,  // CanModifyEnvironment
			false,  // CanDestroyEnvironment
			false,  // Idempotent
			false)] // OpenWorldAccess
		[RequiredPrivilege(SendPrivilege)]
		[return: McpParameter("Result", "Result of operation.")]
		public async Task<GenericResponse> Send(
			IJsonRpcCall Call,

			[McpStringParameter("Message", "Text message to send to the operator.")]
			string Message,

			[McpParameter("Feedback Type", "Type of feedback being provided.")]
			[McpEnumValue(FeedbackType.Comment, "Comment")]
			[McpEnumValue(FeedbackType.Question, "Question")]
			[McpEnumValue(FeedbackType.FeatureRequest, "Feature Request")]
			[McpEnumValue(FeedbackType.SecurityReport, "Security Report")]
			[McpEnumValue(FeedbackType.LicenseSoftware, "Licensing of Software")]
			[McpEnumValue(FeedbackType.Other, "Other")]
			FeedbackType FeedbackType,

			[McpParameter("Name", "Name or pseudonym of sender.")]
			string Name,

			[McpParameter("EMail Address", "Email address of sender.")]
			string EMailAddress,

			[McpParameter("Response Expected", "If a response is expected from the operator.")]
			bool ResponseExpected,

			[McpParameter("Anonymous", "If personal information available in the " +
			"identity of the sender should not be included in the feedback sent to the " +
			"operator.")]
			bool Anonymous = false)
		{
			Session? Session = await this.TryGetMcpSession(Call);
			if (Session is null)
				return new GenericResponse(false, "No MCP session.");

			ContractsClient? Client = await this.identityMcpServer.GetClient(Call,
				Call.User, Session, true);

			if (Client is null)
				return new GenericResponse(false, "Unable to get access to Contracts Client.");

			string LegalId = await Client.GetLatestApprovedLegalId();
			if (string.IsNullOrEmpty(LegalId))
				return new GenericResponse(false, "No approved Legal Identity available.");

			KeyValuePair<string, object>[] Tags = await LoginAuditor.Annotate(Call.RemoteEndPoint,
				new KeyValuePair<string, object>("Name", Name),
				new KeyValuePair<string, object>("EMail", EMailAddress),
				new KeyValuePair<string, object>("Reason", FeedbackType.ToString()),
				new KeyValuePair<string, object>("Text", Message),
				new KeyValuePair<string, object>("ResponseDesired", ResponseExpected),
				new KeyValuePair<string, object>("RemoteEndPoint", Call.RemoteEndPoint),
				new KeyValuePair<string, object>("Anonymous", Anonymous));

			if (!Anonymous)
			{
				LegalIdentity Identity = await Client.GetLegalIdentityAsync(LegalId);
				if (Identity is null)
					return new GenericResponse(false, "Unable to get Legal Identity: " + LegalId);

				Tags = Tags.Join(Identity.GetTags());
			}

			StringBuilder Markdown = new StringBuilder();
			DateTime Now = DateTime.Now;

			Markdown.AppendLine("Feedback received.");
			Markdown.AppendLine();

			Markdown.AppendLine("| Feedback ||");
			Markdown.AppendLine("|:------|:-------|");

			Markdown.Append("| Name: | ");
			Markdown.Append(MarkdownDocument.Encode(Name));
			Markdown.AppendLine(" |");

			Markdown.Append("| e-Mail: | <a href=\"mailto:");
			Markdown.Append(EMailAddress.Replace("\"", "&quot;"));
			Markdown.Append("\" target=\"_blank\">");
			Markdown.Append(MarkdownDocument.Encode(EMailAddress));
			Markdown.AppendLine("</a> |");

			Markdown.Append("| Reason: | ");
			Markdown.Append(MarkdownDocument.Encode(FeedbackType.ToString()));
			Markdown.AppendLine(" |");

			Markdown.Append("| Response desired: | ");
			if (ResponseExpected)
				Markdown.Append(":white_check_mark:");
			else
				Markdown.Append(":negative_squared_cross_mark:");
			Markdown.AppendLine(" |");

			Markdown.Append("| Remote Endpoint: | ");
			Markdown.Append(Call.RemoteEndPoint);
			Markdown.AppendLine(" |");

			foreach (KeyValuePair<string, object> P in Tags)
			{
				Markdown.Append("| ");
				Markdown.Append(MarkdownDocument.Encode(P.Key));
				Markdown.Append(" | ");
				Markdown.Append(MarkdownDocument.Encode(P.Value?.ToString() ?? string.Empty));
				Markdown.AppendLine(" |");
			}

			Markdown.Append("| Date | ");
			Markdown.Append(MarkdownDocument.Encode(Now.ToShortDateString()));
			Markdown.AppendLine(" |");
			Markdown.Append("| Time | ");
			Markdown.Append(MarkdownDocument.Encode(Now.ToLongTimeString()));
			Markdown.AppendLine(" |");

			Markdown.AppendLine();
			Markdown.AppendLine();
			Markdown.AppendLine("```");
			Markdown.AppendLine(Message.Replace("```", " ` ` ` "));
			Markdown.AppendLine("```");

			await LoginAuditor.AppendWhoIsInfo(Markdown, Call.RemoteEndPoint);

			FeedbackEventArgs e = new FeedbackEventArgs(Markdown.ToString(), Tags);
			await this.FeedbackReceived.Raise(this, e);

			if (e.Handled)
				return new GenericResponse(true, "Feedback received successfully.");
			else
				return new GenericResponse(false, "Feedback not received.");
		}

		/// <summary>
		/// Event raised when feedback has been received.
		/// </summary>
		public event EventHandlerAsync<FeedbackEventArgs>? FeedbackReceived = null;

	}
}
