using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using Waher.Content.Xml;
using Waher.Content.Xsl;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;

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
		private bool disposed = false;

		/// <summary>
		/// MCP Server model
		/// </summary>
		/// <param name="FileName">Filename</param>
		public McpServerModel(string FileName)
			: base("", "", "", "", "", Array.Empty<Icon>(), null, "")
		{
			this.fileName = FileName;

			string s = File.ReadAllText(FileName);

			XmlDocument Xml = XML.ParseXml(s, false);
			XSL.Validate(FileName, Xml, rootLocalName, rootNamespace, modelSchema);

			foreach (XmlNode N in Xml.DocumentElement.ChildNodes)
			{
				if (N is XmlElement E)
				{
					switch (E.LocalName)
					{
						case "Tool":
							break;

						case "Prompt":
							break;

						// TODO: Resources
					}
				}
			}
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
