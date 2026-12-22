using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Mcp.Models.Model;
using Waher.Networking.HTTP;
using Waher.Networking.Sniffers;
using Waher.Runtime.Queue;

namespace Waher.Mcp.Models
{
	/// <summary>
	/// Manages MCP Server modules defined in files.
	/// </summary>
	public class McpModelsManager : IDisposableAsync
	{
		private readonly HttpServer server;
		private readonly string modelsFolder;
		private readonly ISnifferSet? snifferSet;
		private readonly Dictionary<string, McpServerModel> models =
			new Dictionary<string, McpServerModel>(StringComparer.CurrentCultureIgnoreCase);
		private FileSystemWatcher? watcher = null;
		private AsyncProcessor<WorkItem>? processor;
		private bool disposed = false;

		/// <summary>
		/// Manages MCP Server modules defined in files.
		/// </summary>
		/// <param name="Server">HTTP server on which MCP servers are registered.</param>
		/// <param name="ModelsFolder">Path to the folder containing MCP model files.</param>
		/// <param name="SnifferSet">Set of sniffers to use.</param>
		public static async Task<McpModelsManager> Create(HttpServer Server,
			string ModelsFolder, ISnifferSet? SnifferSet)
		{
			if (!Directory.Exists(ModelsFolder))
				Directory.CreateDirectory(ModelsFolder);

			McpModelsManager Result = new McpModelsManager(Server, ModelsFolder, SnifferSet);

			foreach (string FileName in Directory.GetFiles(ModelsFolder, "*.mcp",
				SearchOption.TopDirectoryOnly))
			{
				if (IsMcpFile(FileName))
					await Result.Load(FileName);
			}

			Result.StartWatcher();

			return Result;
		}

		private McpModelsManager(HttpServer Server, string ModelsFolder,
			ISnifferSet? SnifferSet)
		{
			this.server = Server;
			this.modelsFolder = ModelsFolder;
			this.snifferSet = SnifferSet;
			this.processor = new AsyncProcessor<WorkItem>(1, "MCP Models in " + ModelsFolder);
		}

		private void StartWatcher()
		{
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

		private static bool IsMcpFile(string FileName)
		{
			string s = Path.GetExtension(FileName);
			if (s.StartsWith('.'))
				s = s.Substring(1);

			return string.Compare(s, "mcp", true) == 0;
		}

		private async Task Load(string FileName)
		{
			try
			{
				McpServerModel Model = await McpServerModel.Create(FileName,
					this.server, this.snifferSet);

				lock (this.models)
				{
					this.models[FileName] = Model;

					Log.Notice("Starting MCP server model.", FileName);
				}
			}
			catch (Exception ex)
			{
				Log.Error("Invalid MCP server model: " + ex.Message, FileName);
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		[Obsolete("Use DisposeAsync instead.")]
		public void Dispose()
		{
			this.DisposeAsync().Wait();
		}

		/// <summary>
		/// Disposes of the object, asynchronously.
		/// </summary>
		public async Task DisposeAsync()
		{
			lock (this.models)
			{
				if (this.disposed)
					return;

				this.disposed = true;
			}

			if (!(this.processor is null))
			{
				await this.processor.DisposeAsync();
				this.processor = null;
			}

			this.watcher?.Dispose();
			this.watcher = null;

			foreach (McpServerModel Model in this.models.Values)
			{
				this.server.Unregister(Model);
				Model.Dispose();
			}

			this.models.Clear();
		}

		private void FileCreated(object sender, FileSystemEventArgs e)
		{
			if (IsMcpFile(e.FullPath))
				this.processor?.Queue(new FileCreatedRec(e.FullPath, this));
		}

		private class FileCreatedRec : WorkItem
		{
			private readonly McpModelsManager manager;
			private readonly string fileName;

			public FileCreatedRec(string FileName, McpModelsManager Manger)
			{
				this.manager = Manger;
				this.fileName = FileName;
			}

			public override async Task Execute(CancellationToken Cancel)
			{
				try
				{
					McpServerModel Model = await McpServerModel.Create(this.fileName,
						this.manager.server, this.manager.snifferSet);

					lock (this.manager.models)
					{
						if (this.manager.models.TryGetValue(this.fileName, 
							out McpServerModel Prev))
						{
							Log.Notice("Stopping MCP server model due to file change.", 
								this.fileName);

							this.manager.models.Remove(this.fileName);
							this.manager.server.Unregister(Prev);
							Prev.Dispose();
						}

						this.manager.models[Model.FileName] = Model;

						Log.Notice("Starting MCP server model.", this.fileName);
					}
				}
				catch (Exception ex)
				{
					Log.Error("Invalid MCP server model: " + ex.Message, this.fileName);
				}
			}
		}

		private void FileDeleted(object sender, FileSystemEventArgs e)
		{
			if (IsMcpFile(e.FullPath))
				this.processor?.Queue(new FileDeletedRec(e.FullPath, this));
		}

		private class FileDeletedRec : WorkItem
		{
			private readonly McpModelsManager manager;
			private readonly string fileName;

			public FileDeletedRec(string FileName, McpModelsManager Manger)
			{
				this.manager = Manger;
				this.fileName = FileName;
			}

			public override Task Execute(CancellationToken Cancel)
			{
				try
				{
					lock (this.manager.models)
					{
						if (this.manager.models.TryGetValue(this.fileName,
							out McpServerModel Prev))
						{
							Log.Notice("Stopping MCP server model due to file deletion.", 
								this.fileName);

							this.manager.models.Remove(this.fileName);
							this.manager.server.Unregister(Prev);
							Prev.Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					Log.Error("Unable to stop MCP server model: " + ex.Message, this.fileName);
				}

				return Task.CompletedTask;
			}
		}

		private void FileRenamed(object sender, RenamedEventArgs e)
		{
			if (IsMcpFile(e.OldFullPath))
			{
				if (IsMcpFile(e.FullPath))
					this.processor?.Queue(new FileRenamedRec(e.OldFullPath, e.FullPath, this));
				else
					this.processor?.Queue(new FileDeletedRec(e.OldFullPath, this));
			}
			else if (IsMcpFile(e.FullPath))
				this.processor?.Queue(new FileCreatedRec(e.FullPath, this));
		}

		private class FileRenamedRec : WorkItem
		{
			private readonly McpModelsManager manager;
			private readonly string fromFileName;
			private readonly string toFileName;

			public FileRenamedRec(string FromFileName, string ToFileName, 
				McpModelsManager Manger)
			{
				this.manager = Manger;
				this.fromFileName = FromFileName;
				this.toFileName = ToFileName;
			}

			public override async Task Execute(CancellationToken Cancel)
			{
				try
				{
					McpServerModel Model = await McpServerModel.Create(this.toFileName, 
						this.manager.server, this.manager.snifferSet);

					lock (this.manager.models)
					{
						if (this.manager.models.TryGetValue(this.fromFileName, out McpServerModel Prev))
						{
							Log.Notice("Stopping MCP server model due to file being renamed.", this.fromFileName);

							this.manager.models.Remove(this.fromFileName);
							this.manager.server.Unregister(Prev);
							Prev.Dispose();
						}

						if (this.manager.models.TryGetValue(this.toFileName, out Prev))
						{
							Log.Notice("Stopping MCP server model due to file conflict.", this.toFileName);

							this.manager.models.Remove(this.toFileName);
							this.manager.server.Unregister(Prev);
							Prev.Dispose();
						}

						this.manager.models[Model.FileName] = Model;

						Log.Notice("Starting MCP server model.", this.toFileName);
					}
				}
				catch (Exception ex)
				{
					Log.Error("Unable to start MCP server model: " + ex.Message, this.toFileName);
				}
			}
		}

		private void FileUpdated(object sender, FileSystemEventArgs e)
		{
			if (IsMcpFile(e.FullPath))
				this.processor?.Queue(new FileUpdatedRec(e.FullPath, this));
		}

		private class FileUpdatedRec : WorkItem
		{
			private readonly McpModelsManager manager;
			private readonly string fileName;

			public FileUpdatedRec(string FileName, McpModelsManager Manger)
			{
				this.manager = Manger;
				this.fileName = FileName;
			}

			public override async Task Execute(CancellationToken Cancel)
			{
				try
				{
					lock (this.manager.models)
					{
						if (this.manager.models.TryGetValue(this.fileName,
							out McpServerModel Prev))
						{
							Log.Notice("Stopping MCP server model due to file update.",
								this.fileName);

							this.manager.models.Remove(this.fileName);
							this.manager.server.Unregister(Prev);
							Prev.Dispose();
						}
					}

					McpServerModel Model = await McpServerModel.Create(this.fileName,
						this.manager.server, this.manager.snifferSet);

					lock (this.manager.models)
					{
						if (this.manager.models.ContainsKey(Model.FileName))
						{
							Model.Dispose();
							this.manager.server.Unregister(Model);
							Log.Error("MCP server model conflict.", this.fileName);
						}
						else
						{
							this.manager.models[Model.FileName] = Model;

							Log.Notice("Starting MCP server model.", this.fileName);
						}
					}
				}
				catch (Exception ex)
				{
					Log.Error("Invalid MCP server model: " + ex.Message, this.fileName);
				}
			}
		}

	}
}
