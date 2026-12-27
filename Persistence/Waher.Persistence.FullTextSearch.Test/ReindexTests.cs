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

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(60);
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
		/// The module is started without waiting for collections to be reindexed. They are reindexed again the next time the module is started,
		/// if it is stopped before all collections have been reindexed.
		/// </summary>
		/// <param name="LastIndex">If the module is stopped while the last index is being processed.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_04_Stop_WhileReindexing(bool LastIndex)
		{
			FullTextSearchModule Module = GetModule();

			if (LastIndex)
				await Database.Clear("FullTextSearchFiles");    // Files are processed last.

			await SetVersion("1.0.0.0");
			await Module.Stop();

			using ReindexPause Pause = new();
			try
			{
				await Module.Start().WaitAsync(timeout);
				await Pause.Paused;
				await Module.Stop();

				Pause.Resume();
				await WaitUntilReindexed();

				Assert.AreEqual("1.0.0.0", await RuntimeSettings.GetAsync(key, string.Empty));
			}
			finally
			{
				Pause.Dispose();
				await Module.Start();
			}

			await WaitUntilReindexed();
			await AssertFound(NrObjects, LastIndex ? 0 : NrFilesWithKilroy);
			Assert.AreEqual(version.ToString(), await RuntimeSettings.GetAsync(key, string.Empty));
		}

		/// <summary>
		/// Others can see that a reindexation is underway, as soon as the module has been started, and are informed when it ends.
		/// </summary>
		/// <param name="Stopped">If the module is stopped while the collections are being reindexed.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_05_ReindexationOngoing(bool Stopped)
		{
			FullTextSearchModule Module = GetModule();

			await SetVersion("1.0.0.0");
			await Module.Stop();
			Assert.IsFalse(Search.ReindexationOngoing);

			using OngoingEvents Events = new();
			using ReindexPause Pause = new();
			try
			{
				await Module.Start();
				Assert.IsTrue(Search.ReindexationOngoing);

				await Pause.Paused;
				Assert.IsTrue(Search.ReindexationOngoing);
				await Events.AssertEqual("Started");

				if (Stopped)
					await Module.Stop();

				Pause.Resume();
				await Events.AssertEqual("Started", Stopped ? "Interrupted" : "Completed");
				Assert.IsFalse(Search.ReindexationOngoing);
			}
			finally
			{
				Pause.Dispose();

				if (Stopped)
					await Module.Start();
			}

			await WaitUntilReindexed();
			await AssertObjectsFound();
		}

		/// <summary>
		/// Reindexations requested while another one is underway are made afterwards. Others are only informed once.
		/// </summary>
		[TestMethod]
		public async Task Test_06_SeveralReindexations()
		{
			using OngoingEvents Events = new();
			using ReindexPause Pause = new();

			Task<long> Reindexation1 = Search.ReindexCollection(ObjectIndex);
			await Pause.Paused;

			Task<long> Reindexation2 = Search.ReindexCollections();
			Task<long> Reindexation3 = Search.ReindexCollection(ObjectIndex);

			await Task.Delay(100);
			Assert.IsFalse(Reindexation2.IsCompleted);
			Assert.IsFalse(Reindexation3.IsCompleted);

			Pause.Resume();

			Assert.AreEqual(NrObjects, await Reindexation1.WaitAsync(timeout));
			Assert.IsTrue(await Reindexation2.WaitAsync(timeout) >= NrObjects);
			Assert.AreEqual(NrObjects, await Reindexation3.WaitAsync(timeout));

			await Events.AssertEqual("Started", "Completed");
			await AssertObjectsFound();
			Assert.AreEqual(version.ToString(), await RuntimeSettings.GetAsync(key, string.Empty));
		}

		/// <summary>
		/// If a requested reindexation is interrupted, all collections are reindexed the next time the module is started.
		/// </summary>
		/// <param name="AllIndices">If reindexation of all indices is requested.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_07_Interrupted(bool AllIndices)
		{
			FullTextSearchModule Module = GetModule();

			using ReindexPause Pause = new();
			try
			{
				Task<long> Reindexation = AllIndices ? Search.ReindexCollections() : Search.ReindexCollection(ObjectIndex);

				await Pause.Paused;
				await Module.Stop();

				Pause.Resume();
				await Assert.ThrowsExactlyAsync<ObjectDisposedException>(() => Reindexation.WaitAsync(timeout));

				Assert.AreEqual(string.Empty, await RuntimeSettings.GetAsync(key, "Not found"));
			}
			finally
			{
				Pause.Dispose();
				await Module.Start();
			}

			await WaitUntilReindexed();
			await AssertObjectsFound();
			Assert.AreEqual(version.ToString(), await RuntimeSettings.GetAsync(key, string.Empty));
		}

		/// <summary>
		/// If another version of the library is waiting for all collections to be reindexed, this is not forgotten when one index is reindexed.
		/// </summary>
		[TestMethod]
		public async Task Test_08_OneIndexIsNotEnough()
		{
			await SetVersion("1.0.0.0");
			try
			{
				Assert.AreEqual(NrObjects, await Search.ReindexCollection(ObjectIndex));
				Assert.AreEqual("1.0.0.0", await RuntimeSettings.GetAsync(key, string.Empty));
			}
			finally
			{
				await SetVersion(version.ToString());
			}
		}

		/// <summary>
		/// If the module is stopped when a reindexation has been completed, but another one is waiting, all collections are reindexed the next
		/// time the module is started.
		/// </summary>
		/// <param name="Stopped">If the module is stopped before the last reindexation.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_09_StoppedBetweenReindexations(bool Stopped)
		{
			FullTextSearchModule Module = GetModule();
			TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);

			async Task OngoingChanged(object Sender, ReindexationEventArgs e)
			{
				if (e.Ongoing)
				{
					Started.TrySetResult();
					await Continue.Task;
				}
			}

			Search.ReindexationOngoingChanged += OngoingChanged;
			try
			{
				// The first reindexation has to wait while others are being informed. The second does not.

				Task<long> Waiting = Search.ReindexCollection(ObjectIndex);
				await Started.Task.WaitAsync(timeout);

				Assert.AreEqual(NrObjects, await Search.ReindexCollection(ObjectIndex).WaitAsync(timeout));
				Assert.AreEqual(string.Empty, await RuntimeSettings.GetAsync(key, "Not found"));
				Assert.IsTrue(Search.ReindexationOngoing);
				Assert.IsFalse(Waiting.IsCompleted);

				if (Stopped)
					await Module.Stop();

				Continue.TrySetResult();

				if (Stopped)
				{
					await Assert.ThrowsExactlyAsync<ObjectDisposedException>(() => Waiting.WaitAsync(timeout));
					Assert.AreEqual(string.Empty, await RuntimeSettings.GetAsync(key, "Not found"));
				}
				else
				{
					Assert.AreEqual(NrObjects, await Waiting.WaitAsync(timeout));
					Assert.AreEqual(version.ToString(), await RuntimeSettings.GetAsync(key, string.Empty));
				}
			}
			finally
			{
				Continue.TrySetResult();
				Search.ReindexationOngoingChanged -= OngoingChanged;

				if (Stopped)
					await Module.Start();
			}

			await WaitUntilReindexed();
			await AssertObjectsFound();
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

		private static async Task AssertObjectsFound()
		{
			Assert.AreEqual(NrObjects, (await Find<ReindexTestClass>(ObjectIndex, "reindexed")).Length);
		}

		private static async Task WaitUntilReindexed()
		{
			DateTime Limit = DateTime.UtcNow.Add(timeout);

			while (Search.ReindexationOngoing)
			{
				Assert.IsTrue(DateTime.UtcNow < Limit, "Reindexation has not ended.");
				await Task.Delay(10);
			}
		}

		private static Task<T[]> Find<T>(string Index, string Query)
			where T : class
		{
			Query += " search" + (++nrSearches).ToString();     // An optional word not found avoids cached results.

			return Search.FullTextSearch<T>(Index, 0, int.MaxValue, FullTextSearchOrder.Relevance, Search.ParseKeywords(Query));
		}

		/// <summary>
		/// Receives events raised when a reindexation starts or ends.
		/// </summary>
		private class OngoingEvents : IDisposable
		{
			private readonly List<string> events = [];

			public OngoingEvents()
			{
				Search.ReindexationOngoingChanged += this.OngoingChanged;
			}

			public void Dispose()
			{
				Search.ReindexationOngoingChanged -= this.OngoingChanged;
			}

			private async Task OngoingChanged(object Sender, ReindexationEventArgs e)
			{
				await Task.Yield();

				lock (this.events)
				{
					this.events.Add(e.Ongoing ? "Started" : e.Completed ? "Completed" : "Interrupted");
				}
			}

			public async Task AssertEqual(params string[] Expected)
			{
				DateTime Limit = DateTime.UtcNow.Add(timeout);

				while (this.ToArray().Length < Expected.Length && DateTime.UtcNow < Limit)
					await Task.Delay(10);

				CollectionAssert.AreEqual(Expected, this.ToArray());
			}

			private string[] ToArray()
			{
				lock (this.events)
				{
					return [.. this.events];
				}
			}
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
