using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Defines a prompt message
	/// </summary>
	public class PromptMessage
	{
		private readonly OnExecute? onExecute;
		private readonly Output? output;

		/// <summary>
		/// Defines a prompt message
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public PromptMessage(XmlElement Xml)
		{
			this.onExecute = null;
			this.output = null;

			this.Role = XML.Attribute(Xml, "role", Networking.HTTP.Mcp.Model.McpRole.User);

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				switch (E.LocalName)
				{
					case "OnExecute":
						this.onExecute = new OnExecute(E);
						break;

					case "Output":
						this.output = new Output(E);
						break;

					default:
						throw new Exception("Unrecognized element: " + E.LocalName);
				}
			}

			this.onExecute ??= new OnExecute();
			this.output ??= new Output();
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
			await this.onExecute!.EvaluateAsync(Variables);

			Dictionary<string, object?> Result = new Dictionary<string, object?>();
			this.output!.GetProperties(Variables, Result);

			Networking.HTTP.Mcp.Model.PromptMessage Message =
				new Networking.HTTP.Mcp.Model.PromptMessage(this.Role, Result);

			return Message;
		}
	}
}
