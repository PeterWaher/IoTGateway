using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using Waher.Content.Xml;
using Waher.Content.Xsl;
using Waher.Networking.HTTP;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Networking.Sniffers;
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
		private readonly HttpServer server;
		private readonly DynamicTool[] tools;
		private readonly DynamicPrompt[] prompts;
		private readonly string commonScript;
		private readonly Expression? commonParsed;
		private readonly Variables commonVariables;
		private bool disposed = false;

		/// <summary>
		/// MCP Server model
		/// </summary>
		/// <param name="FileName">Filename</param>
		/// <param name="Server">HTTP Server.</param>
		/// <param name="SnifferSet">Set of sniffers to use.</param>
		public static async Task<McpServerModel> Create(string FileName, HttpServer Server,
			ISnifferSet? SnifferSet)
		{
			string CommonScript = string.Empty;

			string s = await File.ReadAllTextAsync(FileName);

			XmlDocument Xml = XML.ParseXml(s, false);
			XSL.Validate(FileName, Xml, rootLocalName, rootNamespace, modelSchema);

			ChunkedList<DynamicTool> Tools = new ChunkedList<DynamicTool>();
			ChunkedList<DynamicPrompt> Prompts = new ChunkedList<DynamicPrompt>();
			ChunkedList<Icon> Icons = new ChunkedList<Icon>();

			string ResourceName = XML.Attribute(Xml.DocumentElement, "resourceName");
			string ScopeRoot = XML.Attribute(Xml.DocumentElement, "scopeRoot");

			string Name = string.Empty;
			string Title = string.Empty;
			string Version = string.Empty;
			string Description = string.Empty;
			string Instructions = string.Empty;
			Uri? WebSiteUri = null;
			Expression? CommonParsed;

			foreach (XmlNode N in Xml.DocumentElement.ChildNodes)
			{
				if (N is XmlElement E)
				{
					switch (E.LocalName)
					{
						case "Name":
							Name = E.InnerText;
							break;

						case "Title":
							Title = E.InnerText;
							break;

						case "Version":
							Version = E.InnerText;
							break;

						case "Description":
							Description = E.InnerText;
							break;

						case "Icon":
							Icons.Add(new Icon());
							break;

						case "WebSite":
							WebSiteUri = new Uri(E.InnerText);
							break;

						case "Instructions":
							Instructions = E.InnerText;
							break;

						case "Tool":
							Tools.Add(new DynamicTool(E, FileName));
							break;

						case "Prompt":
							Prompts.Add(new DynamicPrompt(E, FileName));
							break;

						case "Common":
							if (!string.IsNullOrEmpty(CommonScript))
								throw new ArgumentException("Common script already defined.", nameof(Xml));

							CommonScript = E.InnerText.Trim();
							break;

							// TODO: Resources
					}
				}
			}

			Variables CommonVariables = new Variables();

			if (string.IsNullOrEmpty(CommonScript))
				CommonParsed = null;
			else
			{
				CommonParsed = new Expression(CommonScript);
				await CommonParsed.EvaluateAsync(CommonVariables);
			}

			return new McpServerModel(FileName, Server, CommonScript, CommonParsed,
				CommonVariables, ResourceName, Name, Title, Version, Description, 
				Icons.ToArray(), WebSiteUri, Instructions, SnifferSet, Tools.ToArray(),
				Prompts.ToArray(), ScopeRoot);
		}

		private McpServerModel(string FileName, HttpServer Server, string CommonScript,
			Expression? CommonParsed, Variables CommonVariabes, string ResourceName, 
			string Name, string Title, string Version, string Description, Icon[] Icons,
			Uri? WebSiteUri, string Instructions, ISnifferSet? SnifferSet, DynamicTool[] Tools,
			DynamicPrompt[] Prompts, string RootScope)
			: base(ResourceName, Name, Title, Version, Description, Icons, WebSiteUri,
				  Instructions, SnifferSet, new string[] { RootScope })
		{
			this.fileName = FileName;
			this.server = Server;
			this.commonScript = CommonScript;
			this.commonParsed = CommonParsed;
			this.commonVariables = CommonVariabes;
			this.tools = Tools;
			this.prompts = Prompts;

			foreach (DynamicTool Tool in this.tools)
				Tool.Register(this);

			foreach (DynamicPrompt Prompt in this.prompts)
				Prompt.Register(this);

			this.server.Register(this);
		}

		/// <summary>
		/// Filename of model file.
		/// </summary>
		public string FileName => this.fileName;

		/// <summary>
		/// Common variables.
		/// </summary>
		public Variables CommonVariables => this.commonVariables;

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			if (!this.disposed)
			{
				this.disposed = true;
				this.server.Unregister(this);
			}
		}
	}
}
