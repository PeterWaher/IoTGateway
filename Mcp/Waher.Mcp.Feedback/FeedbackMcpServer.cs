using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Binary;
using Waher.Networking.HTTP.JsonRpc;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.HTTP.OAuth;
using Waher.Networking.HTTP.OAuth.MetaData;
using Waher.Networking.Sniffers;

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

		/// <summary>
		/// MCP Server resource for permitting the agent to provide feedback to the operator.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public FeedbackMcpServer(string ResourceName, ISnifferSet? SnifferSet)
			: this(ResourceName, GetDefaultIcons(), null, SnifferSet)
		{
		}

		/// <summary>
		/// MCP Server resource for permitting the agent to provide feedback to the operator.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Icons">Icons of server.</param>
		/// <param name="WebSiteUri">Website URI of server.</param>
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public FeedbackMcpServer(string ResourceName, Icon[] Icons, Uri? WebSiteUri,
			ISnifferSet? SnifferSet)
			: this(ResourceName,
				  "Feedback",   // Name
				  "Feedback",  // Title
				  typeof(FeedbackMcpServer).Assembly.GetName().Version.ToString(),
				  "A Model Context Protocol (MCP) server resource permitting MCP clients " +
				  "to provide feedback to the operator of the gateway. Feedback may " +
				  "include comments, questions, requests, security reports, etc.",
				  Icons,
				  WebSiteUri,
				  "To provide feedback, the agent must be identified properly first. " +
				  "The feedback may be sent anonymously, i.e. any personal information " +
				  "in the identity is not forwarded to the operator. Once an identity " +
				  "has been created, feedback can be sent to the operator by executing " +
				  "the send feedback tool.",
				  SnifferSet)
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
		/// <param name="SnifferSet">Optional sniffer set used to log agent interaction 
		/// with MCP service.</param>
		public FeedbackMcpServer(string ResourceName, string Name, string Title,
			string Version, string Description, Icon[] Icons, Uri? WebSiteUri,
			string Instructions, ISnifferSet? SnifferSet)
			: base(ResourceName, Name, Title, Version, Description, Icons, WebSiteUri,
				Instructions, SnifferSet)
		{
		}

		/// <summary>
		/// Retrieves content from the Internet, by accessing a resource using the GET method.
		/// </summary>
		/// <param name="Message">Text message to send to the operator.</param>
		/// <param name="Anonymous">If personal information available in the identity of 
		/// the sender should be removed before sending feedback to the operator.</param>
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
		[return: McpParameter("Result", "If feedback was sent.")]
		public async Task<bool> Send(
			[McpStringParameter("Message", "Text message to send to the operator.")]
			string Message,

			[McpParameter("Anonymous", "If personal information available in the " +
			"identity of the sender should be removed before sending feedback to the " +
			"operator.")]
			bool Anonymous = false)
		{

			return false;
		}

	}
}
