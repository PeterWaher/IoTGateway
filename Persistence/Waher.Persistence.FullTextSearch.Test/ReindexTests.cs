using Waher.Events;
using Waher.Persistence.FullTextSearch.Files;
using Waher.Persistence.FullTextSearch.Test.Classes;
using Waher.Runtime.Inventory;
using Waher.Runtime.Settings;

namespace Waher.Persistence.FullTextSearch.Test
{
	/// <summary>
	/// Tests reindexing of all collections, both when requested, and when the module is started with a new major or minor version of the library.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class ReindexTests
	{
		private const string ObjectIndex = "Versions";
		private const string FileIndex = "VersionFiles";
		private const int NrObjects = 3;
		private const int NrFiles = 25;
		private const int NrFilesWithKilroy = 10;

		private static readonly string key = typeof(FullTextSearchModule).FullName!;
		private static readonly Version version = typeof(FullTextSearchModule).Assembly.GetName().Version!;
		private static int nrSearches = 0;

		[ClassInitialize]
		public static async Task ClassInitialize(TestContext _)
		{
			await Database.Clear(ObjectIndex);
			await Database.Clear("FullTextSearchFiles");
			await Database.Clear("FullTextSearchObjects");
			await ClearIndices();

			TaskCompletionSource Indexed = new(TaskCreationOptions.RunContinuationsAsynchronously);
			int NrIndexed = 0;

			Task ObjectIndexed(object Sender, ObjectReferenceEventArgs e)
			{
				if (Interlocked.Increment(ref NrIndexed) == NrObjects + NrFiles)
					Indexed.TrySetResult();

				return Task.CompletedTask;
			}

			Search.ObjectAddedToIndex += ObjectIndexed;
			try
			{
				for (int i = 0; i < NrObjects; i++)
					await Database.Insert(new ReindexTestClass() { Text = "Reindexed object" });

				await Search.IndexFolder(FileIndex, "Files", true);
				await Indexed.Task.WaitAsync(TimeSpan.FromSeconds(60));
			}
			finally
			{
				Search.ObjectAddedToIndex -= ObjectIndexed;
			}
		}

		/// <summary>
		/// Files belong to an index of their own, that is not mentioned in the configuration of collections.
		/// </summary>
		[TestMethod]
		public async Task Test_01_ReindexCollections()
		{
			await ClearIndices();
			await AssertFound(0, 0);

			Assert.IsTrue(await Search.ReindexCollections() >= NrObjects + NrFiles);
			await AssertFound(NrObjects, NrFilesWithKilroy);
		}

		/// <summary>
		/// Previous versions causing collections to be reindexed. Null means there is no previous version.
		/// </summary>
		private static IEnumerable<string?[]> OtherVersions =>
		[
			[null],
			["Unknown"],
			[new Version(version.Major + 1, version.Minor, version.Build, version.Revision).ToString()],
			[new Version(version.Major, version.Minor + 1, version.Build, version.Revision).ToString()]
		];

		/// <summary>
		/// Previous versions not causing collections to be reindexed.
		/// </summary>
		private static IEnumerable<string[]> SameVersions =>
		[
			[version.ToString()],
			[new Version(version.Major, version.Minor, version.Build + 1, version.Revision).ToString()],
			[new Version(version.Major, version.Minor, version.Build, version.Revision + 1).ToString()]
		];

		/// <summary>
		/// All collections are reindexed the first time a new major or minor version of the library is started.
		/// </summary>
		/// <param name="PreviousVersion">Previous version, or null if none.</param>
		[TestMethod]
		[DynamicData(nameof(OtherVersions))]
		public async Task Test_02_Start_NewVersion(string? PreviousVersion)
		{
			await SetVersion(PreviousVersion);
			await ClearIndices();

			ReindexedEvents Events = new();
			Dictionary<string, object> Tags;

			Log.Register(Events);
			try
			{
				await GetModule().Stop();
				await GetModule().Start();

				Tags = new((await Events.First.WaitAsync(TimeSpan.FromSeconds(60))).Tags);
			}
			finally
			{
				Log.Unregister(Events);
			}

			await AssertFound(NrObjects, NrFilesWithKilroy);
			Assert.AreEqual(version.ToString(), await RuntimeSettings.GetAsync(key, string.Empty));

			Assert.AreEqual(version.ToString(), Tags["Version"]);
			Assert.AreEqual(PreviousVersion ?? string.Empty, Tags["PreviousVersion"]);
			Assert.IsTrue((long)Tags["NrObjects"] >= NrObjects + NrFiles);
		}

		/// <summary>
		/// Collections are not reindexed when the same version of the library is started again, or if only the release number has changed.
		/// The setting still contains the version that reindexed the collections.
		/// </summary>
		/// <param name="PreviousVersion">Previous version.</param>
		[TestMethod]
		[DynamicData(nameof(SameVersions))]
		public async Task Test_03_Start_SameVersion(string PreviousVersion)
		{
			await SetVersion(PreviousVersion);
			await ClearIndices();

			await GetModule().Stop();
			await GetModule().Start();

			await AssertFound(0, 0);
			Assert.AreEqual(PreviousVersion, await RuntimeSettings.GetAsync(key, string.Empty));
		}

		/// <summary>
		/// Collections are reindexed again the next time the module is started, if it is stopped before all collections have been reindexed.
		/// </summary>
		/// <param name="LastIndex">If the module is stopped while the last index is being processed.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_04_Stop_WhileReindexing(bool LastIndex)
		{
			FullTextSearchModule Module = GetModule();
			TaskCompletionSource Reindexing = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Stopped = new(TaskCreationOptions.RunContinuationsAsynchronously);

			if (LastIndex)
				await Database.Clear("FullTextSearchFiles");    // Files are processed last.

			await SetVersion("1.0.0.0");
			await Module.Stop();

			ReindexTokenizer.BeforeTokenize = (_) =>
			{
				Reindexing.TrySetResult();
				return Stopped.Task;
			};

			try
			{
				Task Start = Module.Start();

				await Reindexing.Task.WaitAsync(TimeSpan.FromSeconds(60));
				await Module.Stop();
				Stopped.SetResult();
				await Start.WaitAsync(TimeSpan.FromSeconds(60));

				Assert.AreEqual("1.0.0.0", await RuntimeSettings.GetAsync(key, string.Empty));
			}
			finally
			{
				ReindexTokenizer.BeforeTokenize = null;
				Stopped.TrySetResult();
				await Module.Start();
			}

			await AssertFound(NrObjects, LastIndex ? 0 : NrFilesWithKilroy);
			Assert.AreEqual(version.ToString(), await RuntimeSettings.GetAsync(key, string.Empty));
		}

		private static FullTextSearchModule GetModule()
		{
			return Types.Modules.OfType<FullTextSearchModule>().Single();
		}

		private static async Task SetVersion(string? Version)
		{
			if (Version is null)
				await RuntimeSettings.DeleteAsync(key);
			else
				await RuntimeSettings.SetAsync(key, Version);
		}

		private static async Task ClearIndices()
		{
			await (await Database.GetDictionary(ObjectIndex)).ClearAsync();
			await (await Database.GetDictionary(FileIndex)).ClearAsync();
		}

		private static async Task AssertFound(int ExpectedObjects, int ExpectedFiles)
		{
			Assert.AreEqual(ExpectedObjects, (await Find<ReindexTestClass>(ObjectIndex, "reindexed")).Length);
			Assert.AreEqual(ExpectedFiles, (await Find<FileReference>(FileIndex, "Kilroy")).Length);
		}

		private static Task<T[]> Find<T>(string Index, string Query)
			where T : class
		{
			Query += " search" + (++nrSearches).ToString();     // An optional word not found avoids cached results.

			return Search.FullTextSearch<T>(Index, 0, int.MaxValue, FullTextSearchOrder.Relevance, Search.ParseKeywords(Query));
		}

		/// <summary>
		/// Receives events about reindexed collections.
		/// </summary>
		private class ReindexedEvents : EventSink
		{
			private readonly TaskCompletionSource<Event> first = new(TaskCreationOptions.RunContinuationsAsynchronously);

			public ReindexedEvents()
				: base("Reindexed events")
			{
			}

			public Task<Event> First => this.first.Task;

			public override Task Queue(Event Event)
			{
				if (Event.Object == key && Event.Type == EventType.Notice)
					this.first.TrySetResult(Event);

				return Task.CompletedTask;
			}
		}
	}
}
