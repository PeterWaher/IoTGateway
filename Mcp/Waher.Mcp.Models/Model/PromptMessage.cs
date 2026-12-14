using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Role of prompt message.
	/// </summary>
	public enum Role
	{
		/// <summary>
		/// Message for assistant
		/// </summary>
		Assistant,

		/// <summary>
		/// Message for user
		/// </summary>
		User
	}

	/// <summary>
	/// Defines a prompt message
	/// </summary>
	public class PromptMessage
	{
		private readonly string script;
		private readonly Expression parsed;

		/// <summary>
		/// Defines a prompt message
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public PromptMessage(XmlElement Xml)
		{
			this.Role = XML.Attribute(Xml, "role", Role.User);
			this.SessionVariable = XML.Attribute(Xml, "sessionVariable");
			this.UserVariable = XML.Attribute(Xml, "userVariable");
			this.CallVariable = XML.Attribute(Xml, "callVariable");
			this.RequestVariable = XML.Attribute(Xml, "requestVariable");
			this.ResponseVariable = XML.Attribute(Xml, "responseVariable");

			this.script = Xml.InnerText;
			this.parsed = new Expression(this.script);
		}

		/// <summary>
		/// Variable to store the MCP session in.
		/// </summary>
		public string SessionVariable { get; }

		/// <summary>
		/// Variable to store the authenticated user object.
		/// </summary>
		public string UserVariable { get; }

		/// <summary>
		/// Variable to store the JSON-RPC call reference.
		/// </summary>
		public string CallVariable { get; }

		/// <summary>
		/// Variable to store the HTTP Request object
		/// </summary>
		public string RequestVariable { get; }

		/// <summary>
		/// Variable to store the HTTP Response object
		/// </summary>
		public string ResponseVariable { get; }

		/// <summary>
		/// Role of message
		/// </summary>
		public Role Role { get; }
	}
}
