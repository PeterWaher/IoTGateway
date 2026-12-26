using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Mcp.Models.Model;
using Waher.Networking.HTTP;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.Sniffers;
using Waher.Runtime.Collections;
using Waher.Runtime.Queue;

namespace Waher.Mcp.Models
{
	/// <summary>
	/// Manages MCP Server modules defined in files. MCP servers are started, replaced and 
	/// stopped when files are added, changed and removed.
	/// </summary>
	public class McpModelsManager : IDisposableAsync
	{
		/// <summary>
		/// Time to wait, in milliseconds, before changes are processed. Programs often change
		/// files in several steps when saving them.
		/// </summary>
		private const int changeDelay = 250;

		/// <summary>
		/// Number of times to try to read a file that is used by another program.
		/// </summary>
		private const int maxReadAttempts = 40;

		private readonly HttpServer server;
		private readonly string modelsFolder;
		private readonly ISnifferSet? snifferSet;
		private readonly AsyncProcessor<WorkItem> processor;
		private readonly object synchObject = new object();

		// Model files are only accessed by the processor, which processes one work item at a time.
		private readonly SortedDictionary<string, ModelFile> files =
			new SortedDictionary<string, ModelFile>(Path.DirectorySeparatorChar == '\\' ?
				StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);

		private FileSystemWatcher? watcher = null;
		private bool updateScheduled = false;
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
			UpdateServersRec Update = new UpdateServersRec(Result);

			// Watcher is started first. Otherwise, files added while the folder is being read 
			// could be missed.

			Result.StartWatcher();
			Result.processor.Queue(Update);
			await Update.Wait();
			await Task.Yield();     // Leaves the thread of the processor.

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
			try
			{
				this.watcher = new FileSystemWatcher(this.modelsFolder, "*.mcp")
				{
					IncludeSubdirectories = false,
					InternalBufferSize = 65536,
					NotifyFilter =
						NotifyFilters.FileName |
						NotifyFilters.LastWrite |
						NotifyFilters.Size
				};

				this.watcher.Created += this.FolderChanged;
				this.watcher.Renamed += this.FolderChanged;
				this.watcher.Deleted += this.FolderChanged;
				this.watcher.Changed += this.FolderChanged;
				this.watcher.Error += this.WatcherError;
				this.watcher.EnableRaisingEvents = true;
			}
			catch (Exception ex)
			{
				Log.Error("Changes made to MCP server models will not be detected: " + ex.Message,
					this.modelsFolder);
			}
		}

		private void FolderChanged(object sender, FileSystemEventArgs e)
		{
			this.ScheduleUpdate();
		}

		private void WatcherError(object sender, ErrorEventArgs e)
		{
			// Events can have been lost.

			if (!(e.GetException() is InternalBufferOverflowException))
				Log.Exception(e.GetException(), this.modelsFolder);

			this.ScheduleUpdate();
		}

		private void ScheduleUpdate()
		{
			lock (this.synchObject)
			{
				if (this.disposed || this.updateScheduled)
					return;

				this.updateScheduled = true;
			}

			Task.Delay(changeDelay).ContinueWith((_) =>
			{
				lock (this.synchObject)
				{
					this.updateScheduled = false;
				}

				this.processor.Queue(new UpdateServersRec(this));
			});
		}

		private class UpdateServersRec : WorkItem
		{
			private readonly McpModelsManager manager;

			public UpdateServersRec(McpModelsManager Manager)
			{
				this.manager = Manager;
			}

			public override Task Execute(CancellationToken Cancel)
			{
				return this.manager.UpdateServers();
			}
		}

		private class ModelFile
		{
			public ModelFile(string FileName)
			{
				this.FileName = FileName;
			}

			public readonly string FileName;
			public DateTime LastWriteTime = DateTime.MinValue;
			public long Length = -1;
			public int NrReadAttempts = 0;
			public McpServerModel? Running = null;
			public McpServerModel? New = null;
			public bool StartFailed = false;
		}

		private string[] GetFileNames()
		{
			if (!Directory.Exists(this.modelsFolder))
				return Array.Empty<string>();

			ChunkedList<string> Result = new ChunkedList<string>();

			foreach (string FileName in Directory.GetFiles(this.modelsFolder, "*.mcp",
				SearchOption.TopDirectoryOnly))
			{
				// On Windows, file types that only begin with the letters are also returned.

				if (string.Equals(Path.GetExtension(FileName), ".mcp", StringComparison.OrdinalIgnoreCase))
					Result.Add(FileName);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Updates the MCP servers, so that they correspond to the files in the folder.
		/// </summary>
		private async Task UpdateServers()
		{
			ChunkedList<ModelFile> Removed = new ChunkedList<ModelFile>();
			ChunkedList<ModelFile> New = new ChunkedList<ModelFile>();
			HashSet<string> FileNames = new HashSet<string>(this.GetFileNames());

			foreach (ModelFile File in this.files.Values)
			{
				if (!FileNames.Contains(File.FileName))
					Removed.Add(File);
			}

			foreach (ModelFile File in Removed)
			{
				this.files.Remove(File.FileName);

				if (!(File.Running is null))
				{
					Log.Notice("Stopping MCP server model.", File.FileName);

					File.Running.Stop();
					await this.ServerReplaced(File.Running, null);
				}
			}

			foreach (string FileName in FileNames)
			{
				if (!this.files.ContainsKey(FileName))
					this.files[FileName] = new ModelFile(FileName);
			}

			foreach (ModelFile File in this.files.Values)
			{
				if (this.disposed)
					return;

				await this.Load(File);

				if (!(File.New is null))
					New.Add(File);
			}

			// All servers that are to be replaced are stopped, before the new ones are started.
			// A new server can use the resource name of any of them.

			foreach (ModelFile File in New)
				File.Running?.Stop();

			foreach (ModelFile File in New)
				await this.Start(File);
		}

		/// <summary>
		/// Loads a model file, if it has been changed. If it is not valid, the previous version 
		/// of the MCP server is kept.
		/// </summary>
		/// <param name="File">Model file.</param>
		private async Task Load(ModelFile File)
		{
			FileInfo Info = new FileInfo(File.FileName);

			if (!Info.Exists ||
				(Info.LastWriteTimeUtc == File.LastWriteTime && Info.Length == File.Length))
			{
				return;
			}

			DateTime LastWriteTime = Info.LastWriteTimeUtc;
			long Length = Info.Length;
			bool Read = false;

			try
			{
				XmlDocument Xml = XML.LoadFromFile(File.FileName);

				Read = true;
				File.StartFailed = false;
				File.New = null;
				File.New = await McpServerModel.Load(File.FileName, Xml, this.server, this.snifferSet);
			}
			catch (Exception ex)
			{
				if (!Read && (ex is IOException || ex is UnauthorizedAccessException) &&
					++File.NrReadAttempts < maxReadAttempts)
				{
					// The file is probably still being written.

					this.ScheduleUpdate();
					return;
				}

				string Message = "Invalid MCP server model: " + ex.Message;

				if (!(File.Running is null))
					Message += "\r\n\r\nThe previous version of the MCP server is kept.";

				Log.Error(Message, File.FileName);
			}

			File.LastWriteTime = LastWriteTime;
			File.Length = Length;
			File.NrReadAttempts = 0;
		}

		/// <summary>
		/// Starts the new version of an MCP server.
		/// </summary>
		/// <param name="File">Model file.</param>
		private async Task Start(ModelFile File)
		{
			McpServerModel? Previous = File.Running;

			try
			{
				File.New!.Start();
			}
			catch (Exception ex)
			{
				// The server is started later, if the resource name becomes available.

				if (!File.StartFailed)
				{
					File.StartFailed = true;
					Log.Error("Unable to start MCP server model: " + ex.Message, File.FileName);
				}

				try
				{
					Previous?.Start();
				}
				catch (Exception)
				{
					File.Running = null;
					await this.ServerReplaced(Previous, null);
				}

				return;
			}

			File.Running = File.New;
			File.New = null;

			if (Previous is null)
				Log.Notice("Starting MCP server model.", File.FileName);
			else
				Log.Notice("Restarting MCP server model, due to file change.", File.FileName);

			await this.ServerReplaced(Previous, File.Running);
		}

		/// <summary>
		/// Informs connected clients, and servers joining MCP servers together, about a change.
		/// </summary>
		/// <param name="Previous">MCP server that has been stopped, if any.</param>
		/// <param name="New">MCP server that has been started, if any.</param>
		private async Task ServerReplaced(McpServerModel? Previous, McpServerModel? New)
		{
			try
			{
				if (!(Previous is null) && !(New is null))
				{
					Previous.MoveEventSubscriptions(New);

					await New.ToolsUpdated();
					await New.PromptsUpdated();
				}

				foreach (StdioMcpServer Joined in this.server.GetRegisteredResources<StdioMcpServer>())
					await Joined.Replace(Previous, New);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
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
			lock (this.synchObject)
			{
				if (this.disposed)
					return;

				this.disposed = true;
			}

			this.watcher?.Dispose();
			this.watcher = null;

			await this.processor.DisposeAsync();

			foreach (ModelFile File in this.files.Values)
				File.Running?.Dispose();

			this.files.Clear();
		}
	}
}
