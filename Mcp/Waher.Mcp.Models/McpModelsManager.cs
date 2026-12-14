using System;
using System.Collections.Generic;
using System.IO;
using Waher.Events;
using Waher.Mcp.Models.Model;
using Waher.Networking.HTTP;

namespace Waher.Mcp.Models
{
	/// <summary>
	/// Manages MCP Server modules defined in files.
	/// </summary>
	public class McpModelsManager : IDisposable
	{
		private readonly HttpServer server;
		private readonly string modelsFolder;
		private readonly Dictionary<string, McpServerModel> models =
			new Dictionary<string, McpServerModel>(StringComparer.CurrentCultureIgnoreCase);
		private FileSystemWatcher? watcher = null;
		private bool disposed = false;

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

			foreach (string FileName in Directory.GetFiles(this.modelsFolder, "*.mcp",
				SearchOption.TopDirectoryOnly))
			{
				try
				{
					lock (this.models)
					{
						McpServerModel Model = new McpServerModel(FileName);
						this.models[FileName] = Model;

						Log.Notice("Starting MCP server model.", FileName);
					}
				}
				catch (Exception ex)
				{
					Log.Error("Invalid MCP server model: " + ex.Message, FileName);
				}
			}

			this.watcher = new FileSystemWatcher(this.modelsFolder, "*.mcp")
			{
				IncludeSubdirectories = false,
				EnableRaisingEvents = true,
				InternalBufferSize = 65536,
				NotifyFilter =
					NotifyFilters.Attributes |
					NotifyFilters.CreationTime |
					NotifyFilters.DirectoryName |
					NotifyFilters.FileName |
					NotifyFilters.LastAccess |
					NotifyFilters.LastWrite |
					NotifyFilters.Security |
					NotifyFilters.Size
			};

			this.watcher.Created += this.FileCreated;
			this.watcher.Renamed += this.FileRenamed;
			this.watcher.Deleted += this.FileDeleted;
			this.watcher.Changed += this.FileUpdated;
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			lock (this.models)
			{
				if (this.disposed)
					return;

				this.disposed = true;

				this.watcher?.Dispose();
				this.watcher = null;

				foreach (McpServerModel Model in this.models.Values)
				{
					this.server.Unregister(Model);
					Model.Dispose();
				}

				this.models.Clear();
			}
		}

		private void FileCreated(object sender, FileSystemEventArgs e)
		{
			try
			{
				lock (this.models)
				{
					if (this.models.TryGetValue(e.FullPath, out McpServerModel Prev))
					{
						Log.Notice("Stopping MCP server model due to file change.", e.FullPath);

						this.models.Remove(e.FullPath);
						this.server.Unregister(Prev);
						Prev.Dispose();
					}

					McpServerModel Model = new McpServerModel(e.FullPath);
					this.models[Model.FileName] = Model;

					Log.Notice("Starting MCP server model.", e.FullPath);
				}
			}
			catch (Exception ex)
			{
				Log.Error("Invalid MCP server model: " + ex.Message, e.FullPath);
			}
		}

		private void FileDeleted(object sender, FileSystemEventArgs e)
		{
			try
			{
				lock (this.models)
				{
					if (this.models.TryGetValue(e.FullPath, out McpServerModel Prev))
					{
						Log.Notice("Stopping MCP server model due to file deletion.", e.FullPath);

						this.models.Remove(e.FullPath);
						this.server.Unregister(Prev);
						Prev.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("Unable to stop MCP server model: " + ex.Message, e.FullPath);
			}
		}

		private void FileRenamed(object sender, RenamedEventArgs e)
		{
			try
			{
				lock (this.models)
				{
					if (this.models.TryGetValue(e.OldFullPath, out McpServerModel Prev))
					{
						Log.Notice("Stopping MCP server model due to file being renamed.", e.OldFullPath);

						this.models.Remove(e.OldFullPath);
						this.server.Unregister(Prev);
						Prev.Dispose();
					}

					if (this.models.TryGetValue(e.FullPath, out Prev))
					{
						Log.Notice("Stopping MCP server model due to file conflict.", e.FullPath);

						this.models.Remove(e.FullPath);
						this.server.Unregister(Prev);
						Prev.Dispose();
					}

					McpServerModel Model = new McpServerModel(e.FullPath);
					this.models[Model.FileName] = Model;

					Log.Notice("Starting MCP server model.", e.FullPath);
				}
			}
			catch (Exception ex)
			{
				Log.Error("Unable to start MCP server model: " + ex.Message, e.FullPath);
			}
		}

		private void FileUpdated(object sender, FileSystemEventArgs e)
		{
			try
			{
				lock (this.models)
				{
					if (this.models.TryGetValue(e.FullPath, out McpServerModel Prev))
					{
						Log.Notice("Stopping MCP server model due to file update.", e.FullPath);

						this.models.Remove(e.FullPath);
						this.server.Unregister(Prev);
						Prev.Dispose();
					}

					McpServerModel Model = new McpServerModel(e.FullPath);
					this.models[Model.FileName] = Model;

					Log.Notice("Starting MCP server model.", e.FullPath);
				}
			}
			catch (Exception ex)
			{
				Log.Error("Invalid MCP server model: " + ex.Message, e.FullPath);
			}
		}

	}
}
