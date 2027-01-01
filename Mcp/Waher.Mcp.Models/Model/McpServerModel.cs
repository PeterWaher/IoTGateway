using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using Waher.Content;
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
		private static readonly XmlSchema modelSchema = XSL.LoadSchema(
			typeof(McpModelsManager).Namespace + ".Schema.McpServer.xsd", typeof(McpModelsManager).Assembly);

		// Characters allowed in OAuth scopes (RFC 6749, §3.3).
		private static readonly Regex scope = new Regex(@"^[\x21\x23-\x5B\x5D-\x7E]+\z",
			RegexOptions.CultureInvariant);

		private readonly string fileName;
		private readonly HttpServer server;
		private readonly DynamicTool[] tools;
		private readonly DynamicPrompt[] prompts;
		private readonly string commonScript;
		private readonly Variables commonVariables;
		private bool started = false;

		/// <summary>
		/// Loads an MCP server model, and starts the MCP server.
		/// </summary>
		/// <param name="FileName">Filename</param>
		/// <param name="Server">HTTP Server.</param>
		/// <param name="SnifferSet">Set of sniffers to use.</param>
		/// <returns>MCP server, available on the HTTP server.</returns>
		public static async Task<McpServerModel> Create(string FileName, HttpServer Server,
			ISnifferSet? SnifferSet)
		{
			McpServerModel Result = await Load(FileName, XML.LoadFromFile(FileName), Server, 
				SnifferSet);

			Result.Start();

			return Result;
		}

		/// <summary>
		/// Loads an MCP server model, without starting the MCP server.
		/// </summary>
		/// <param name="FileName">Filename</param>
		/// <param name="Xml">Contents of file.</param>
		/// <param name="Server">HTTP Server.</param>
		/// <param name="SnifferSet">Set of sniffers to use.</param>
		/// <returns>MCP server. It becomes available on the HTTP server when it is started.
		/// </returns>
		public static async Task<McpServerModel> Load(string FileName, XmlDocument Xml,
			HttpServer Server, ISnifferSet? SnifferSet)
		{
			string CommonScript = string.Empty;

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

			if (!ResourceName.StartsWith('/'))
				throw new Exception("Resource names must start with /. Resource name: " + ResourceName);

			if (!string.IsNullOrEmpty(ScopeRoot) && !scope.IsMatch(ScopeRoot))
				throw new Exception("Invalid scope root: " + ScopeRoot);

			foreach (XmlNode N in Xml.DocumentElement.ChildNodes)
			{
				if (N is XmlElement E)
				{
					switch (E.LocalName)
					{
						case "Name":
							Name = ModelXml.GetRow(E);
							break;

						case "Title":
							Title = ModelXml.GetRow(E);
							break;

						case "Version":
							Version = ModelXml.GetRow(E);
							break;

						case "Description":
							Description = ModelXml.GetText(E);
							break;

						case "Icon":
							Icons.Add(CreateIcon(ModelXml.GetUri(E)));
							break;

						case "WebSite":
							WebSiteUri = ModelXml.GetUri(E);
							break;

						case "Instructions":
							Instructions = ModelXml.GetText(E);
							break;

						case "Tool":
							DynamicTool Tool = new DynamicTool(E, FileName);

							foreach (DynamicTool Tool2 in Tools)
							{
								if (Tool2.Name == Tool.Name)
									throw new Exception("Tool defined more than once: " + Tool.Name);
							}

							Tools.Add(Tool);
							break;

						case "Prompt":
							DynamicPrompt Prompt = new DynamicPrompt(E, FileName);

							foreach (DynamicPrompt Prompt2 in Prompts)
							{
								if (Prompt2.Name == Prompt.Name)
									throw new Exception("Prompt defined more than once: " + Prompt.Name);
							}

							Prompts.Add(Prompt);
							break;

						case "Common":
							CommonScript = E.InnerText.Trim();
							break;

							// TODO: Resources
					}
				}
			}

			Variables CommonVariables = new Variables();

			if (!string.IsNullOrEmpty(CommonScript))
				await new Expression(CommonScript, FileName).EvaluateAsync(CommonVariables);

			return new McpServerModel(FileName, Server, CommonScript, CommonVariables, 
				ResourceName, Name, Title, Version, Description, Icons.ToArray(), WebSiteUri, 
				Instructions, SnifferSet, Tools.ToArray(), Prompts.ToArray(), 
				string.IsNullOrEmpty(ScopeRoot) ? Array.Empty<string>() : new string[] { ScopeRoot });
		}

		private McpServerModel(string FileName, HttpServer Server, string CommonScript,
			Variables CommonVariables, string ResourceName, string Name, string Title, 
			string Version, string Description, Icon[] Icons, Uri? WebSiteUri, 
			string Instructions, ISnifferSet? SnifferSet, DynamicTool[] Tools,
			DynamicPrompt[] Prompts, string[] ScopeRoots)
			: base(ResourceName, Name, Title, Version, Description, Icons, WebSiteUri,
				  Instructions, SnifferSet, ScopeRoots)
		{
			this.fileName = FileName;
			this.server = Server;
			this.commonScript = CommonScript;
			this.commonVariables = CommonVariables;
			this.tools = Tools;
			this.prompts = Prompts;

			foreach (DynamicTool Tool in this.tools)
				Tool.Register(this);

			foreach (DynamicPrompt Prompt in this.prompts)
				Prompt.Register(this);
		}

		private static Icon CreateIcon(Uri Uri)
		{
			string? ContentType = null;

			if (Uri.Scheme == "data")
			{
				// data:[<media type>][;base64],<data>

				string s = Uri.OriginalString.Substring(5);
				int i = s.IndexOfAny(new char[] { ';', ',' });

				if (i > 0)
					ContentType = s.Substring(0, i);
			}
			else if (InternetContent.TryGetContentType(Path.GetExtension(Uri.AbsolutePath), out string s))
				ContentType = s;

			return new Icon(Uri, ContentType ?? string.Empty);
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
		/// Common script
		/// </summary>
		public string CommonScript => this.commonScript;

		/// <summary>
		/// Makes the MCP server available on the HTTP server.
		/// </summary>
		public void Start()
		{
			if (!this.started)
			{
				this.server.Register(this);
				this.started = true;
			}
		}

		/// <summary>
		/// Removes the MCP server from the HTTP server. It can be started again.
		/// </summary>
		public void Stop()
		{
			if (this.started)
			{
				this.started = false;
				this.server.Unregister(this);
			}
		}

		/// <summary>
		/// Creates the variables used when a tool or prompt is executed.
		/// </summary>
		/// <param name="Input">Input of tool or prompt.</param>
		/// <param name="Parameters">Parameters of call.</param>
		/// <returns>Variables</returns>
		internal async Task<McpVariables> CreateVariables(Input Input, object?[]? Parameters)
		{
			McpVariables Result = new McpVariables(this.commonVariables, Parameters);

			Result.User = this.GetPrivilegedUser(Result.User);

			await Result.LoadSession(this);

			if (!(Parameters is null))
				Input.SetArguments(Result, Parameters);

			return Result;
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			this.Stop();
		}
	}
}
