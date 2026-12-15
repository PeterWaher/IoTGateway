using System;
using System.Collections.Generic;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events.XMPP;
using Waher.Networking.HTTP.Mcp;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents an MCP server prompt, defined in XML.
	/// </summary>
	public class DynamicPrompt
	{
		private readonly Input input;
		private readonly PromptMessage[] messages;

		/// <summary>
		/// Represents an MCP server prompt, defined in XML.
		/// </summary>
		/// <param name="Xml">XML definition.</param>
		public DynamicPrompt(XmlElement Xml)
		{
			ChunkedList<string> RequiredPrivileges = new ChunkedList<string>();
			ChunkedList<PromptMessage> PromptMessages = new ChunkedList<PromptMessage>();
			ChunkedList<KeyValuePair<string, object>> MetaData = new ChunkedList<KeyValuePair<string, object>>();

			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
			this.IconsMethod = XML.Attribute(Xml, "iconsMethod");

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				switch (E.LocalName)
				{
					case "RequiredPrivilege":
						RequiredPrivileges.Add(E.InnerText.Trim());
						break;

					case "Input":
						this.input = new Input(E);
						break;

					case "PromptMessage":
						PromptMessages.Add(new PromptMessage(E));
						break;

					case "MetaData":
						string Name = XML.Attribute(E, "name");
						string Value = XML.Attribute(E, "value");
						string Type = XML.Attribute(E, "type");

						if (!string.IsNullOrEmpty(Type) &&
							XmppEventReceptor.TryParse(Value, Type, out object ParsedValue))
						{
							MetaData.Add(new KeyValuePair<string, object>(Name, ParsedValue));
						}
						else
							MetaData.Add(new KeyValuePair<string, object>(Name, Value));

						break;

					default:
						throw new Exception("Unrecognized element: " + E.LocalName);
				}
			}

			this.input ??= new Input();

			this.RequiredPrivileges = RequiredPrivileges.ToArray();
			this.messages = PromptMessages.ToArray();
			this.MetaData = MetaData.ToArray();
		}

		/// <summary>
		/// A human-readable title for the prompt.
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// A human-readable description for the prompt.
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Name of method that returns an Icon?, an an Icon[]? or an Icons? resource 
		/// representing the prompt. If null or empty, the icon of the MCP server will 
		/// be used.
		/// </summary>
		public string IconsMethod { get; }

		/// <summary>
		/// Meta-data associated with prompt.
		/// </summary>
		public KeyValuePair<string, object>[] MetaData { get; }

		/// <summary>
		/// Required privileges.
		/// </summary>
		public string[] RequiredPrivileges { get; }

		/// <summary>
		/// Registers the tool on the MCP Server.
		/// </summary>
		/// <param name="McpServer">MCP Server.</param>
		public void Register(HttpMcpServerResource McpServer)
		{
			// TODO
		}
	}
}
