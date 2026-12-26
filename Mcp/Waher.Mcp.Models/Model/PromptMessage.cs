using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Defines a prompt message
	/// </summary>
	public class PromptMessage
	{
		private readonly OnExecute onExecute;
		private readonly Output output;

		/// <summary>
		/// Defines a prompt message
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Source">Source of script, used in error messages.</param>
		public PromptMessage(XmlElement Xml, string Source)
		{
			this.onExecute = new OnExecute();
			this.output = new Output();

			this.Role = XML.Attribute(Xml, "role", Networking.HTTP.Mcp.Model.McpRole.User);

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				switch (E.LocalName)
				{
					case "OnExecute":
						this.onExecute = new OnExecute(E, Source);
						break;

					case "Output":
						this.output = new Output(E);
						break;

					default:
						throw new Exception("Unrecognized element: " + E.LocalName);
				}
			}

			if (this.output.IsVoid)
				throw new Exception("Messages of prompts must have at least one output property: " + Source);
		}

		/// <summary>
		/// Role of message
		/// </summary>
		public Networking.HTTP.Mcp.Model.McpRole Role { get; }

		/// <summary>
		/// Gets an MCP Prompt message, based on the definition in the dynamic prompt message.
		/// </summary>
		/// <param name="Variables">Current set of variables.</param>
		/// <returns>MCP Prompt message.</returns>
		public async Task<Networking.HTTP.Mcp.Model.PromptMessage> GetMessage(
			McpVariables Variables)
		{
			await this.onExecute.EvaluateAsync(Variables);

			Dictionary<string, object?> Properties = new Dictionary<string, object?>();
			this.output.GetProperties(Variables, Properties);

			return new Networking.HTTP.Mcp.Model.PromptMessage(this.Role, GetContent(Properties));
		}

		/// <summary>
		/// Gets the content of the message. The output properties can define an MCP content 
		/// block. If there is only one property, its value is the content. Otherwise, the 
		/// properties are returned as JSON, in a text.
		/// </summary>
		/// <param name="Properties">Output properties.</param>
		/// <returns>MCP content block.</returns>
		private static Dictionary<string, object?> GetContent(Dictionary<string, object?> Properties)
		{
			if (IsContentBlock(Properties))
				return Properties;

			object? Content = Properties;

			if (Properties.Count == 1)
			{
				foreach (object? Value in Properties.Values)
					Content = Value;

				if (Content is Dictionary<string, object?> Block && IsContentBlock(Block))
					return Block;
			}

			return new Dictionary<string, object?>()
			{
				{ "type", "text" },
				{ "text", OutputValue.ToText(Content) }
			};
		}

		private static bool IsContentBlock(Dictionary<string, object?> Object)
		{
			if (!Object.TryGetValue("type", out object? Type))
				return false;

			switch (Type as string)
			{
				case "text":
					return Object.TryGetValue("text", out object? Text) && Text is string;

				case "image":
				case "audio":
					return Object.ContainsKey("data") && Object.ContainsKey("mimeType");

				case "resource":
					return Object.ContainsKey("resource");

				case "resource_link":
					return Object.ContainsKey("uri") && Object.ContainsKey("name");

				default:
					return false;
			}
		}
	}
}
