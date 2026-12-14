using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using Waher.Content.Xml;
using Waher.Content.Xsl;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Runtime.Collections;
using Waher.Script;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// MCP Server model
	/// </summary>
	public class McpServerModel : HttpMcpServerResource, IDisposable
	{
		private static readonly string rootLocalName = "McpServer";
		private static readonly string rootNamespace = "http://waher.se/Schema/McpServer.xsd";
		private static readonly XmlSchema modelSchema = XSL.LoadSchema(typeof(McpModelsManager).Namespace + ".Schema.McpServer.xsd");

		private readonly string fileName;
		private readonly DynamicTool[] tools;
		private readonly DynamicPrompt[] prompts;
		private readonly string commonScript;
		private readonly Expression? commonParsed;
		private bool disposed = false;

		/// <summary>
		/// MCP Server model
		/// </summary>
		/// <param name="FileName">Filename</param>
		public McpServerModel(string FileName)
			: base("", "", "", "", "", Array.Empty<Icon>(), null, "")
		{
			this.fileName = FileName;
			this.commonScript = string.Empty;

			string s = File.ReadAllText(FileName);

			XmlDocument Xml = XML.ParseXml(s, false);
			XSL.Validate(FileName, Xml, rootLocalName, rootNamespace, modelSchema);

			ChunkedList<DynamicTool> Tools = new ChunkedList<DynamicTool>();
			ChunkedList<DynamicPrompt> Prompts = new ChunkedList<DynamicPrompt>();

			foreach (XmlNode N in Xml.DocumentElement.ChildNodes)
			{
				if (N is XmlElement E)
				{
					switch (E.LocalName)
					{
						case "Tool":
							Tools.Add(new DynamicTool(E));
							break;

						case "Prompt":
							Prompts.Add(new DynamicPrompt(E));
							break;

						case "Common":
							if (!string.IsNullOrEmpty(this.commonScript))
								throw new ArgumentException("Common script already defined.", nameof(Xml));

							this.commonScript = E.InnerText.Trim();
							break;

						// TODO: Resources
					}
				}
			}

			if (string.IsNullOrEmpty(this.commonScript))
				this.commonParsed = null;
			else
				this.commonParsed = new Expression(this.commonScript);

			this.tools = Tools.ToArray();
			this.prompts = Prompts.ToArray();
		}

		/// <summary>
		/// Filename of model file.
		/// </summary>
		public string FileName => this.fileName;

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			if (!this.disposed)
			{
				this.disposed = true;
			}
		}
	}
}
