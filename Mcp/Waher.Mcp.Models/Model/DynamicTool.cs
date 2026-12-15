using System;
using System.Collections.Generic;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events.XMPP;
using Waher.Networking.HTTP.Mcp;
using Waher.Runtime.Collections;
using Waher.Script;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents an MCP server tool, defined in XML.
	/// </summary>
	public class DynamicTool
	{
		private readonly string script;
		private readonly Expression parsed;
		private readonly Input input;
		private readonly Output output;

		/// <summary>
		/// Represents an MCP server tool, defined in XML.
		/// </summary>
		/// <param name="Xml">XML definition.</param>
		public DynamicTool(XmlElement Xml)
		{
			ChunkedList<string> RequiredPrivileges = new ChunkedList<string>();
			ChunkedList<KeyValuePair<string, object>> MetaData = new ChunkedList<KeyValuePair<string, object>>();

			this.script = string.Empty;

			this.Name = XML.Attribute(Xml, "name");
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
			this.IconsMethod = XML.Attribute(Xml, "iconsMethod");
			this.CanModifyEnvironment = XML.Attribute(Xml, "canModifyEnvironment", false);
			this.CanDestroyEnvironment = XML.Attribute(Xml, "canDestroyEnvironment", false);
			this.Idempotent = XML.Attribute(Xml, "idempotent", false);
			this.OpenWorldAccess = XML.Attribute(Xml, "openWorldAccess", false);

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

					case "OnExecute":
						if (!string.IsNullOrEmpty(this.script))
							throw new ArgumentException("Script already defined.", nameof(Xml));

						this.script = E.InnerText.Trim();
						break;

					case "Output":
						this.output = new Output(E);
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

			if (string.IsNullOrEmpty(this.script))
				throw new ArgumentException("Script not defined.", nameof(Xml));

			this.parsed = new Expression(this.script);
			this.input ??= new Input();
			this.output ??= new Output();

			this.RequiredPrivileges = RequiredPrivileges.ToArray();
			this.MetaData = MetaData.ToArray();
		}

		/// <summary>
		/// Name of tool
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// A human-readable title for the tool.
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// A human-readable description for the tool.
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Name of method that returns an Icon?, an an Icon[]? or an Icons? resource 
		/// representing the prompt. If null or empty, the icon of the MCP server will 
		/// be used.
		/// </summary>
		public string IconsMethod { get; }

		/// <summary>
		/// If the tool can modify the environment. If false, the tool is expected to be 
		/// read-only and not cause any side effects.
		/// </summary>
		public bool CanModifyEnvironment { get; }

		/// <summary>
		/// If true, the tool may perform destructive updates to its environment.
		/// If false, the tool performs only additive updates.
		/// </summary>
		/// <remarks>
		/// This property is meaningful only when <see cref="CanModifyEnvironment"/> is true.
		/// </remarks>
		public bool CanDestroyEnvironment { get; }

		/// <summary>
		/// If true, calling the tool repeatedly with the same arguments
		/// will have no additional effect on its environment.
		/// </summary>
		/// <remarks>
		/// This property is meaningful only when <see cref="CanModifyEnvironment"/> is true.
		/// </remarks>
		public bool Idempotent { get; }

		/// <summary>
		/// If true, this tool may interact with an "open world" of external
		/// entities.If false, the tool's domain of interaction is closed.
		/// </summary>
		public bool OpenWorldAccess { get; }

		/// <summary>
		/// Meta-data associated with tool.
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
