using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Runtime.Cache;
using Waher.Runtime.Inventory;
using Waher.Runtime.Threading;
using Waher.Script;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Script.Objects;

namespace Waher.Persistence.Files.Functions
{
	/// <summary>
	/// Create or retrieves an existing Files Database provider object, for a given 
	/// repository.
	/// </summary>
	public class FilesDB : FunctionMultiVariate
	{
		private static readonly Cache<string, FilesProvider> providers;

		static FilesDB()
		{
			providers = new Cache<string, FilesProvider>(int.MaxValue, TimeSpan.MaxValue, TimeSpan.FromHours(1));
			providers.Removed += Providers_Removed;

			Log.Terminating += Log_Terminating;
		}

		private static Task Log_Terminating(object Sender, EventArgs e)
		{
			providers.Clear();
			return Task.CompletedTask;
		}

		private static async Task Providers_Removed(object Sender, CacheItemEventArgs<string, FilesProvider> e)
		{
			await e.Value.Flush();
			await e.Value.Stop();
		}

		/// <summary>
		/// Create or retrieves an existing Files Database provider object, for a given 
		/// repository.
		/// </summary>
		/// <param name="Name">Name of database.</param>
		/// <param name="Start">Start position in script expression.</param>
		/// <param name="Length">Length of expression covered by node.</param>
		/// <param name="Expression">Expression.</param>
		public FilesDB(ScriptNode Name, int Start, int Length, Expression Expression)
			: base(new ScriptNode[] { Name }, argumentTypes1Scalar,
				Start, Length, Expression)
		{
		}

		/// <summary>
		/// Name of the function
		/// </summary>
		public override string FunctionName => nameof(FilesDB);

		/// <summary>
		/// Default Argument names
		/// </summary>
		public override string[] DefaultArgumentNames => new string[] { "Name" };

		/// <summary>
		/// If the node (or its decendants) include asynchronous evaluation. Asynchronous nodes should be evaluated using
		/// <see cref="ScriptNode.EvaluateAsync(Variables)"/>.
		/// </summary>
		public override bool IsAsynchronous => true;

		/// <summary>
		/// Evaluates the function.
		/// </summary>
		/// <param name="Arguments">Function arguments.</param>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Function result.</returns>
		public override IElement Evaluate(IElement[] Arguments, Variables Variables)
		{
			return this.EvaluateAsync(Arguments, Variables).Result;
		}

		/// <summary>
		/// Evaluates the function.
		/// </summary>
		/// <param name="Arguments">Function arguments.</param>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Function result.</returns>
		public override async Task<IElement> EvaluateAsync(IElement[] Arguments, Variables Variables)
		{
			CustomKeyHandler KeyHandler = null;
			string Folder;
			string XsltPath = string.Empty;
			string DefaultCollectionName = "Default";
			int BlockSize = 8192;
			int BlocksInCache = 10000;
			int BlobBlockSize = 8192;
			int TimeoutMilliseconds = 10000;
			bool Encrypted = true;
#if COMPILED
			bool Compiled = true;
#endif
			string Name = Arguments[0].AssociatedObjectValue?.ToString();
			if (string.IsNullOrEmpty(Name))
				throw new ScriptRuntimeException("Missing separation name.", this);

			if (Name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
				throw new ScriptRuntimeException("Invalid characters in name.", this);

			if (Name.Trim() != Name)
				throw new ScriptRuntimeException("Invalid whitespace in name.", this);

			using (Semaphore Lock = await Semaphores.BeginWrite("filesdb:" + Name))
			{
				if (providers.TryGetValue(Name, out FilesProvider Result))
					return new ObjectValue(Result);

				if (Database.Provider is FilesProvider FilesProvider)
				{
					Folder = Path.Combine(FilesProvider.Folder, Name);
					DefaultCollectionName = FilesProvider.DefaultCollectionName;
					BlockSize = FilesProvider.BlockSize;
					BlobBlockSize = FilesProvider.BlobBlockSize;
					TimeoutMilliseconds = FilesProvider.TimeoutMilliseconds;
					Encrypted = FilesProvider.Encrypted;
					KeyHandler = FilesProvider.CustomKeyMethod;
					XsltPath = FilesProvider.XsltPath;
#if COMPILED
					Compiled = FilesProvider.Compiled;
#endif
				}
				else if (Types.TryGetModuleParameter("Data", out string DataFolder))
				{
					Folder = Path.Combine(DataFolder, Name);
				}
				else if (Types.TryGetModuleParameter("AppData", out string AppDataFolder))
				{
					Folder = Path.Combine(AppDataFolder, "Data", Name);
				}
				else
					throw new ScriptRuntimeException("Application data folder not defined.", this);

				if (KeyHandler is null)
				{
					Result = await FilesProvider.CreateAsync(Folder, DefaultCollectionName,
						BlockSize, BlocksInCache, BlobBlockSize, Encoding.UTF8,
#if COMPILED
						TimeoutMilliseconds, Encrypted, Compiled);
#else
						TimeoutMilliseconds);
#endif
				}
				else if (!Encrypted)
				{
					Result = await FilesProvider.CreateAsync(Folder, DefaultCollectionName,
						BlockSize, BlocksInCache, BlobBlockSize, Encoding.UTF8,
#if COMPILED
						TimeoutMilliseconds, false, Compiled);
#else
						TimeoutMilliseconds);
#endif
				}
				else
				{
					Result = await FilesProvider.CreateAsync(Folder, DefaultCollectionName,
						BlockSize, BlocksInCache, BlobBlockSize, Encoding.UTF8,
#if COMPILED
						TimeoutMilliseconds, KeyHandler, Compiled);
#else
						TimeoutMilliseconds, KeyHandler);
#endif
				}

				providers.Add(Name, Result);

				await Result.RepairIfInproperShutdown(XsltPath);
				await Result.Start();

				return new ObjectValue(Result);
			}
		}
	}
}
