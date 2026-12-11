using System;
using System.Collections.Generic;
using System.IO;
using Waher.Networking.HTTP;
using Waher.Networking.HTTP.Mcp;

namespace Waher.Mcp.Models
{
	/// <summary>
	/// Manages MCP Server modules defined in files.
	/// </summary>
	public class McpModelsManager : IDisposable
	{
		private readonly HttpServer server;
		private readonly string modelsFolder;
		private readonly LinkedList<HttpMcpServerResource> models = new LinkedList<HttpMcpServerResource>();

		/// <summary>
		/// Manages MCP Server modules defined in files.
		/// </summary>
		/// <param name="Server">HTTP server on which MCP servers are registered.</param>
		/// <param name="ModelsFolder">Path to the folder containing MCP model files.</param>
		public McpModelsManager(HttpServer Server, string ModelsFolder)
		{
			this.server = Server;
			this.modelsFolder = ModelsFolder;

			if (!Directory.Exists(this.modelsFolder))
				Directory.CreateDirectory(this.modelsFolder);


		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			lock (this.models)
			{
				foreach (HttpMcpServerResource Resource in this.models)
				{
					this.server.Unregister(Resource);
				
					if (Resource is IDisposable Disposable)
						Disposable.Dispose();
				}

				this.models.Clear();
			}
		}
	}
}
