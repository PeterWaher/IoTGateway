namespace Waher.Runtime.Cache.Test
{
	[TestClass]
	public sealed class CacheTests
	{
		private static readonly TimeSpan OneHour = TimeSpan.FromHours(1);
		private static readonly TimeSpan EventTimeout = TimeSpan.FromSeconds(10);

		private static Cache<string, int> CreateCache(int MaxItems)
		{
			return CreateCache(MaxItems, OneHour, OneHour);
		}

		private static Cache<string, int> CreateCache(int MaxItems, TimeSpan MaxTimeUsed,
			TimeSpan MaxTimeUnused)
		{
			return new Cache<string, int>(MaxItems, MaxTimeUsed, MaxTimeUnused, true);
		}

		private static TaskCompletionSource<CacheItemEventArgs<string, int>> CaptureRemoved(
			Cache<string, int> TestCache)
		{
			TaskCompletionSource<CacheItemEventArgs<string, int>> Result =
				new(TaskCreationOptions.RunContinuationsAsynchronously);

			TestCache.Removed += (Sender, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;
			};

			return Result;
		}

		private static async Task<CacheItemEventArgs<string, int>> WaitForRemoved(
			TaskCompletionSource<CacheItemEventArgs<string, int>> Removed)
		{
			return await Removed.Task.WaitAsync(EventTimeout);
		}

		[TestMethod]
		public void Test_01_AddAndGet()
		{
			using Cache<string, int> TestCache = CreateCache(10);

			TestCache.Add("A", 1);
			TestCache.Add("B", 2);

			Assert.AreEqual(2, TestCache.Count);
			Assert.IsTrue(TestCache.TryGetValue("A", out int Value));
			Assert.AreEqual(1, Value);
			Assert.AreEqual(2, TestCache["B"]);
			Assert.IsTrue(TestCache.ContainsKey("B"));
		}

		[TestMethod]
		public void Test_02_GetMissing()
		{
			using Cache<string, int> TestCache = CreateCache(10);

			Assert.IsFalse(TestCache.TryGetValue("A", out int Value));
			Assert.AreEqual(0, Value);
			Assert.IsFalse(TestCache.ContainsKey("A"));
			Assert.Throws<ArgumentException>(() => TestCache["A"]);
		}

		[TestMethod]
		public void Test_03_Indexer_Set()
		{
			using Cache<string, int> TestCache = CreateCache(10);

			TestCache["A"] = 1;
			TestCache["A"] = 2;

			Assert.AreEqual(1, TestCache.Count);
			Assert.AreEqual(2, TestCache["A"]);
		}

		[TestMethod]
		public async Task Test_04_Replace()
		{
			using Cache<string, int> TestCache = CreateCache(10);
			TaskCompletionSource<CacheItemEventArgs<string, int>> Removed = CaptureRemoved(TestCache);

			TestCache.Add("A", 1);
			TestCache.Add("A", 2);

			CacheItemEventArgs<string, int> e = await WaitForRemoved(Removed);

			Assert.AreEqual("A", e.Key);
			Assert.AreEqual(1, e.Value);
			Assert.AreEqual(RemovedReason.Replaced, e.Reason);
			Assert.AreEqual(2, TestCache["A"]);
		}

		[TestMethod]
		public async Task Test_05_Remove()
		{
			using Cache<string, int> TestCache = CreateCache(10);
			TaskCompletionSource<CacheItemEventArgs<string, int>> Removed = CaptureRemoved(TestCache);

			TestCache.Add("A", 1);
			TestCache.Add("B", 2);

			Assert.IsTrue(await TestCache.RemoveAsync("A"));
			Assert.IsFalse(await TestCache.RemoveAsync("A"));

			CacheItemEventArgs<string, int> e = await WaitForRemoved(Removed);

			Assert.AreEqual("A", e.Key);
			Assert.AreEqual(1, e.Value);
			Assert.AreEqual(RemovedReason.Manual, e.Reason);
			Assert.AreEqual(1, TestCache.Count);
			Assert.IsFalse(TestCache.ContainsKey("A"));
		}

		[TestMethod]
		public void Test_06_RemoveKeyValuePair()
		{
			using Cache<string, int> TestCache = CreateCache(10);

			TestCache.Add("A", 1);

			Assert.IsTrue(TestCache.Contains(new KeyValuePair<string, int>("A", 1)));
			Assert.IsFalse(TestCache.Contains(new KeyValuePair<string, int>("A", 2)));
			Assert.IsFalse(TestCache.Remove(new KeyValuePair<string, int>("A", 2)));
			Assert.IsTrue(TestCache.Remove(new KeyValuePair<string, int>("A", 1)));
			Assert.AreEqual(0, TestCache.Count);
		}

		[TestMethod]
		public async Task Test_07_Clear()
		{
			using Cache<string, int> TestCache = CreateCache(10);
			TaskCompletionSource<CacheItemEventArgs<string, int>> Removed = CaptureRemoved(TestCache);

			TestCache.Add("A", 1);
			TestCache.Add("B", 2);
			TestCache.Clear();

			CacheItemEventArgs<string, int> e = await WaitForRemoved(Removed);

			Assert.AreEqual(RemovedReason.Manual, e.Reason);
			Assert.AreEqual(0, TestCache.Count);
			Assert.IsFalse(TestCache.ContainsKey("A"));
			Assert.IsFalse(TestCache.ContainsKey("B"));
		}

		[TestMethod]
		public void Test_08_Enumerate()
		{
			using Cache<string, int> TestCache = CreateCache(10);

			TestCache.Add("A", 1);
			TestCache.Add("B", 2);
			TestCache.Add("C", 3);

			Dictionary<string, int> Items = [];

			foreach (KeyValuePair<string, int> P in TestCache)
				Items[P.Key] = P.Value;

			Assert.HasCount(3, Items);
			Assert.AreEqual(1, Items["A"]);
			Assert.AreEqual(2, Items["B"]);
			Assert.AreEqual(3, Items["C"]);

			Assert.HasCount(3, TestCache.ToArray());
			Assert.HasCount(3, TestCache.Keys);
			Assert.HasCount(3, TestCache.Values);
			Assert.AreEqual(6, TestCache.Values.Sum());

			KeyValuePair<string, int>[] Destination = new KeyValuePair<string, int>[4];
			TestCache.CopyTo(Destination, 1);
			Assert.AreEqual(6, Destination.Sum(P => P.Value));
		}

		[TestMethod]
		public async Task Test_09_MaxItems_EvictsLeastRecentlyUsed()
		{
			using Cache<string, int> TestCache = CreateCache(3);
			TaskCompletionSource<CacheItemEventArgs<string, int>> Removed = CaptureRemoved(TestCache);

			TestCache.Add("A", 1);
			await Task.Delay(10);
			TestCache.Add("B", 2);
			await Task.Delay(10);
			TestCache.Add("C", 3);
			await Task.Delay(10);

			Assert.IsTrue(TestCache.TryGetValue("A", out _));	// A is now used more recently than B.
			await Task.Delay(10);

			TestCache.Add("D", 4);

			CacheItemEventArgs<string, int> e = await WaitForRemoved(Removed);

			Assert.AreEqual("B", e.Key);
			Assert.AreEqual(2, e.Value);
			Assert.AreEqual(RemovedReason.Space, e.Reason);
			Assert.AreEqual(3, TestCache.Count);
			Assert.IsTrue(TestCache.ContainsKey("A"));
			Assert.IsFalse(TestCache.ContainsKey("B"));
			Assert.IsTrue(TestCache.ContainsKey("C"));
			Assert.IsTrue(TestCache.ContainsKey("D"));
		}

		[TestMethod]
		public async Task Test_10_DisablePruning()
		{
			using Cache<string, int> TestCache = CreateCache(2);

			TestCache.DisablePruning();
			TestCache.DisablePruning();

			TestCache.Add("A", 1);
			await Task.Delay(10);
			TestCache.Add("B", 2);
			await Task.Delay(10);
			TestCache.Add("C", 3);
			await Task.Delay(10);
			TestCache.Add("D", 4);

			Assert.AreEqual(4, TestCache.Count);

			TestCache.EnablePruning();
			Assert.AreEqual(4, TestCache.Count);	// Calls must be balanced before pruning resumes.

			TestCache.EnablePruning();
			Assert.AreEqual(2, TestCache.Count);
			Assert.IsTrue(TestCache.ContainsKey("C"));
			Assert.IsTrue(TestCache.ContainsKey("D"));
		}

		[TestMethod]
		public async Task Test_11_Prune()
		{
			using Cache<string, int> TestCache = CreateCache(10);

			TestCache.Add("A", 1);
			await Task.Delay(10);
			TestCache.Add("B", 2);
			await Task.Delay(10);
			TestCache.Add("C", 3);

			Assert.AreEqual(0, TestCache.Prune(5));
			Assert.AreEqual(2, TestCache.Prune(1));
			Assert.AreEqual(1, TestCache.Count);
			Assert.IsTrue(TestCache.ContainsKey("C"));
		}

		[TestMethod]
		public async Task Test_12_ExplicitExpiry_NotReturnedAfterExpiry()
		{
			using Cache<string, int> TestCache = CreateCache(10);
			TestCache.MaxTimerIntervalMs = 60000;	// Timer does not remove the item during the test.

			TestCache.Add("A", 1, TimeSpan.FromMilliseconds(200));
			Assert.IsTrue(TestCache.TryGetValue("A", out int Value));
			Assert.AreEqual(1, Value);

			await Task.Delay(400);

			Assert.IsFalse(TestCache.TryGetValue("A", out _));
			Assert.IsFalse(TestCache.ContainsKey("A"));
			Assert.IsFalse(TestCache.Ping("A"));
			Assert.Throws<ArgumentException>(() => TestCache["A"]);
		}

		[TestMethod]
		public async Task Test_13_ExplicitExpiry_AbsoluteTime()
		{
			using Cache<string, int> TestCache = CreateCache(10);
			TestCache.MaxTimerIntervalMs = 60000;

			TestCache.Add("A", 1, DateTime.Now.AddMilliseconds(200));	// Local time is converted to UTC.
			Assert.IsTrue(TestCache.ContainsKey("A"));

			await Task.Delay(400);

			Assert.IsFalse(TestCache.ContainsKey("A"));
		}

		[TestMethod]
		public async Task Test_14_ExplicitExpiry_RemovedByTimer()
		{
			using Cache<string, int> TestCache = CreateCache(10);
			TestCache.MaxTimerIntervalMs = 100;
			TaskCompletionSource<CacheItemEventArgs<string, int>> Removed = CaptureRemoved(TestCache);

			TestCache.Add("A", 1, TimeSpan.FromMilliseconds(200));

			CacheItemEventArgs<string, int> e = await WaitForRemoved(Removed);

			Assert.AreEqual("A", e.Key);
			Assert.AreEqual(1, e.Value);
			Assert.AreEqual(RemovedReason.Old, e.Reason);
			Assert.AreEqual(0, TestCache.Count);
		}

		[TestMethod]
		public async Task Test_15_ExplicitExpiry_ReplaceExpiredItem()
		{
			using Cache<string, int> TestCache = CreateCache(10);
			TestCache.MaxTimerIntervalMs = 60000;
			TaskCompletionSource<CacheItemEventArgs<string, int>> Removed = CaptureRemoved(TestCache);

			TestCache.Add("A", 1, TimeSpan.FromMilliseconds(200));
			await Task.Delay(400);

			TestCache.Add("A", 2, TimeSpan.FromMilliseconds(200));

			CacheItemEventArgs<string, int> e = await WaitForRemoved(Removed);

			Assert.AreEqual(1, e.Value);
			Assert.AreEqual(RemovedReason.Old, e.Reason);
			Assert.IsTrue(TestCache.TryGetValue("A", out int Value));
			Assert.AreEqual(2, Value);
		}

		[TestMethod]
		public void Test_16_ExplicitExpiry_NotExpired()
		{
			using Cache<string, int> TestCache = CreateCache(10);

			TestCache.Add("A", 1, OneHour);
			TestCache.Add("B", 2, DateTime.UtcNow.Add(OneHour));

			Assert.AreEqual(1, TestCache["A"]);
			Assert.AreEqual(2, TestCache["B"]);
		}

		[TestMethod]
		public async Task Test_17_MaxTimeUnused()
		{
			using Cache<string, int> TestCache = CreateCache(10, OneHour, TimeSpan.FromMilliseconds(200));
			TaskCompletionSource<CacheItemEventArgs<string, int>> Removed = CaptureRemoved(TestCache);

			TestCache.Add("A", 1);

			CacheItemEventArgs<string, int> e = await WaitForRemoved(Removed);

			Assert.AreEqual("A", e.Key);
			Assert.AreEqual(RemovedReason.NotUsed, e.Reason);
			Assert.AreEqual(0, TestCache.Count);
		}

		[TestMethod]
		public async Task Test_18_MaxTimeUsed()
		{
			using Cache<string, int> TestCache = CreateCache(10, TimeSpan.FromMilliseconds(500), OneHour);
			TestCache.MaxTimerIntervalMs = 100;
			TaskCompletionSource<CacheItemEventArgs<string, int>> Removed = CaptureRemoved(TestCache);

			TestCache.Add("A", 1);

			while (!Removed.Task.IsCompleted)
			{
				TestCache.Ping("A");	// Being used does not keep an item past its maximum age.
				await Task.Delay(50);
			}

			CacheItemEventArgs<string, int> e = await WaitForRemoved(Removed);

			Assert.AreEqual("A", e.Key);
			Assert.AreEqual(RemovedReason.Old, e.Reason);
		}

		[TestMethod]
		public void Test_19_Caches_Registry()
		{
			Cache<string, int> Standalone = CreateCache(10);
			Cache<string, int> Shared = new(10, OneHour, OneHour);

			try
			{
				Assert.IsTrue(Standalone.Standalone);
				Assert.IsFalse(Shared.Standalone);

				Assert.Contains((ICache)Standalone,	(IEnumerable<ICache>)Caches.GetCaches(false));
				Assert.Contains((ICache)Shared, (IEnumerable<ICache>)Caches.GetCaches(false));
				Assert.DoesNotContain((ICache)Standalone, (IEnumerable<ICache>)Caches.GetCaches());	// Standalone caches are excluded by default.
				Assert.Contains((ICache)Shared, (IEnumerable<ICache>)Caches.GetCaches());
			}
			finally
			{
				Standalone.Dispose();
				Shared.Dispose();
			}

			Assert.DoesNotContain((ICache)Standalone, (IEnumerable<ICache>)Caches.GetCaches(false));
			Assert.DoesNotContain((ICache)Shared, (IEnumerable<ICache>)Caches.GetCaches(false));
		}
	}
}
