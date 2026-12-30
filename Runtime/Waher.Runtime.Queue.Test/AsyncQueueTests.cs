using System.Collections.Concurrent;

namespace Waher.Runtime.Queue.Test
{
	[TestClass]
	public sealed class AsyncQueueTests
	{
		private static readonly TimeSpan maxWait = TimeSpan.FromSeconds(10);

		[TestMethod]
		public async Task Test_01_FirstInFirstOut()
		{
			using AsyncQueue<string> TestQueue = new();

			Assert.IsTrue(TestQueue.Empty);
			Assert.AreEqual(0, TestQueue.CountItems);

			TestQueue.Queue("A");
			TestQueue.Queue("B");
			TestQueue.QueueLast("C");

			Assert.IsFalse(TestQueue.Empty);
			Assert.AreEqual(3, TestQueue.CountItems);

			Assert.AreEqual("A", await TestQueue.Wait().WaitAsync(maxWait));
			Assert.AreEqual("B", await TestQueue.Wait().WaitAsync(maxWait));
			Assert.AreEqual("C", await TestQueue.Wait().WaitAsync(maxWait));

			Assert.IsTrue(TestQueue.Empty);
			Assert.AreEqual(0, TestQueue.CountItems);
		}

		[TestMethod]
		public async Task Test_02_QueueFirst()
		{
			using AsyncQueue<string> TestQueue = new();

			TestQueue.Queue("C");
			TestQueue.Queue("D", false);
			TestQueue.QueueFirst("B");
			TestQueue.Queue("A", true);

			Assert.AreEqual("A", await TestQueue.Wait().WaitAsync(maxWait));
			Assert.AreEqual("B", await TestQueue.Wait().WaitAsync(maxWait));
			Assert.AreEqual("C", await TestQueue.Wait().WaitAsync(maxWait));
			Assert.AreEqual("D", await TestQueue.Wait().WaitAsync(maxWait));
		}

		[TestMethod]
		public async Task Test_03_Subscribers()
		{
			using AsyncQueue<string> TestQueue = new();

			Assert.IsFalse(TestQueue.Waiting);
			Assert.AreEqual(0, TestQueue.CountSubscribers);

			Task<string> First = TestQueue.Wait();
			Task<string> Second = TestQueue.Wait();

			Assert.IsTrue(TestQueue.Waiting);
			Assert.AreEqual(2, TestQueue.CountSubscribers);

			TestQueue.Queue("A");

			Assert.AreEqual("A", await First.WaitAsync(maxWait));	// The one who has waited the longest.
			Assert.IsFalse(Second.IsCompleted);
			Assert.IsTrue(TestQueue.Waiting);
			Assert.AreEqual(1, TestQueue.CountSubscribers);

			TestQueue.Queue("B");

			Assert.AreEqual("B", await Second.WaitAsync(maxWait));
			Assert.IsFalse(TestQueue.Waiting);
			Assert.AreEqual(0, TestQueue.CountSubscribers);
			Assert.IsTrue(TestQueue.Empty);
		}

		[TestMethod]
		public async Task Test_04_Forward_ToSubscriber()
		{
			using AsyncQueue<string> TestQueue = new();
			Task<string> Subscriber = TestQueue.Wait();

			Assert.IsTrue(await TestQueue.Forward("A").WaitAsync(maxWait));
			Assert.AreEqual("A", await Subscriber.WaitAsync(maxWait));
			Assert.IsTrue(TestQueue.Empty);
		}

		[TestMethod]
		public async Task Test_05_Forward_ToQueue()
		{
			using AsyncQueue<string> TestQueue = new();

			Task<bool> Second = TestQueue.Forward("B");
			Task<bool> Third = TestQueue.ForwardLast("C");
			Task<bool> First = TestQueue.ForwardFirst("A");

			Assert.AreEqual(3, TestQueue.CountItems);
			Assert.IsFalse(First.IsCompleted);

			Assert.AreEqual("A", await TestQueue.Wait().WaitAsync(maxWait));
			Assert.IsTrue(await First.WaitAsync(maxWait));
			Assert.IsFalse(Second.IsCompleted);

			Assert.IsTrue(TestQueue.TryGetItem(out string Item));
			Assert.AreEqual("B", Item);
			Assert.IsTrue(await Second.WaitAsync(maxWait));
			Assert.IsFalse(Third.IsCompleted);

			Assert.IsTrue(TestQueue.TryPeekItem(out Item));
			Assert.AreEqual("C", Item);
			Assert.IsFalse(Third.IsCompleted);	// The item is still in the queue.
		}

		[TestMethod]
		public void Test_06_TryGetItem()
		{
			using AsyncQueue<string> TestQueue = new();

			Assert.IsFalse(TestQueue.TryPeekItem(out string Item));
			Assert.IsNull(Item);
			Assert.IsFalse(TestQueue.TryGetItem(out Item));
			Assert.IsNull(Item);

			TestQueue.Queue("A");
			TestQueue.Queue("B");

			Assert.IsTrue(TestQueue.TryPeekItem(out Item));
			Assert.AreEqual("A", Item);
			Assert.AreEqual(2, TestQueue.CountItems);

			Assert.IsTrue(TestQueue.TryGetItem(out Item));
			Assert.AreEqual("A", Item);
			Assert.AreEqual(1, TestQueue.CountItems);

			Assert.IsTrue(TestQueue.TryGetItem(out Item));
			Assert.AreEqual("B", Item);
			Assert.IsTrue(TestQueue.Empty);

			Assert.IsFalse(TestQueue.TryGetItem(out Item));
			Assert.IsNull(Item);
		}

		/// <summary>
		/// Items must not be given to someone who no longer waits for them, or they are lost.
		/// </summary>
		[TestMethod]
		public async Task Test_07_Wait_Timeout()
		{
			using AsyncQueue<string> TestQueue = new();

			Assert.IsNull(await TestQueue.Wait(50).WaitAsync(maxWait));
			Assert.IsFalse(TestQueue.Waiting);
			Assert.AreEqual(0, TestQueue.CountSubscribers);

			TestQueue.Queue("A");

			Assert.AreEqual(1, TestQueue.CountItems);
			Assert.AreEqual("A", await TestQueue.Wait(50).WaitAsync(maxWait));
		}

		[TestMethod]
		[DataRow(0)]
		[DataRow(-1)]
		public void Test_08_Wait_InvalidTimeout(int Timeout)
		{
			using AsyncQueue<string> TestQueue = new();

			Assert.Throws<ArgumentException>(() => TestQueue.Wait(Timeout));
		}

		/// <summary>
		/// Items must not be given to someone who no longer waits for them, or they are lost.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_09_Wait_Cancelled(bool Forward)
		{
			using AsyncQueue<string> TestQueue = new();
			using CancellationTokenSource Cancel = new();

			Task<string> Subscriber = TestQueue.Wait(Cancel.Token);
			Cancel.Cancel();

			Assert.IsNull(await Subscriber.WaitAsync(maxWait));
			Assert.IsFalse(TestQueue.Waiting);
			Assert.AreEqual(0, TestQueue.CountSubscribers);

			if (Forward)
			{
				Task<bool> Forwarded = TestQueue.Forward("A");

				Assert.IsFalse(Forwarded.IsCompleted);
				Assert.AreEqual("A", await TestQueue.Wait().WaitAsync(maxWait));
				Assert.IsTrue(await Forwarded.WaitAsync(maxWait));
			}
			else
			{
				TestQueue.Queue("A");
				Assert.AreEqual("A", await TestQueue.Wait().WaitAsync(maxWait));
			}
		}

		[TestMethod]
		public async Task Test_10_Wait_OneOfSeveralCancelled()
		{
			using AsyncQueue<string> TestQueue = new();
			using CancellationTokenSource Cancel = new();

			Task<string> First = TestQueue.Wait();
			Task<string> Second = TestQueue.Wait(Cancel.Token);
			Task<string> Third = TestQueue.Wait(Cancel.Token, (int)maxWait.TotalMilliseconds);
			Task<string> Fourth = TestQueue.Wait((int)maxWait.TotalMilliseconds);

			Cancel.Cancel();

			Assert.IsNull(await Second.WaitAsync(maxWait));
			Assert.IsNull(await Third.WaitAsync(maxWait));
			Assert.AreEqual(2, TestQueue.CountSubscribers);
			Assert.IsTrue(TestQueue.Waiting);

			TestQueue.Queue("A");
			TestQueue.Queue("B");

			Assert.AreEqual("A", await First.WaitAsync(maxWait));
			Assert.AreEqual("B", await Fourth.WaitAsync(maxWait));
		}

		[TestMethod]
		public async Task Test_11_Wait_AlreadyCancelled()
		{
			using AsyncQueue<string> TestQueue = new();
			using CancellationTokenSource Cancel = new();

			Cancel.Cancel();

			Assert.IsNull(await TestQueue.Wait(Cancel.Token).WaitAsync(maxWait));
			Assert.AreEqual(0, TestQueue.CountSubscribers);

			TestQueue.Queue("A");

			Assert.AreEqual("A", await TestQueue.Wait(Cancel.Token).WaitAsync(maxWait));	// There is no need to wait.
		}

		[TestMethod]
		public async Task Test_12_Wait_CancelledTooLate()
		{
			using AsyncQueue<string> TestQueue = new();
			using CancellationTokenSource Cancel = new();

			Task<string> Subscriber = TestQueue.Wait(Cancel.Token);
			TestQueue.Queue("A");
			Cancel.Cancel();

			Assert.AreEqual("A", await Subscriber.WaitAsync(maxWait));
			Assert.AreEqual(0, TestQueue.CountSubscribers);

			TestQueue.Queue("B");

			Assert.AreEqual("B", await TestQueue.Wait().WaitAsync(maxWait));
		}

		/// <summary>
		/// A subscriber continues on a thread of its own. It must not hold up the one who adds the item, or others who use the queue.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_13_SlowSubscriber(bool Forward)
		{
			using AsyncQueue<string> TestQueue = new();
			using ManualResetEventSlim Released = new(false);
			TaskCompletionSource<string> Received = new(TaskCreationOptions.RunContinuationsAsynchronously);

			async Task Subscribe()
			{
				Received.TrySetResult(await TestQueue.Wait());
				Released.Wait();	// Blocks the thread.
			}

			void Add(string Item)
			{
				if (Forward)
					TestQueue.Forward(Item);
				else
					TestQueue.Queue(Item);
			}

			Task Subscriber = Subscribe();

			try
			{
				await Task.Run(() => Add("A")).WaitAsync(maxWait);
				Assert.AreEqual("A", await Received.Task.WaitAsync(maxWait));

				await Task.Run(() => Add("B")).WaitAsync(maxWait);
				Assert.AreEqual("B", await Task.Run(() => TestQueue.Wait()).WaitAsync(maxWait));
			}
			finally
			{
				Released.Set();
			}

			await Subscriber.WaitAsync(maxWait);
		}

		/// <summary>
		/// Someone who waits until an item has been forwarded continues on a thread of its own. It must not hold up the subscriber who
		/// receives the item.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_14_SlowWriter(bool UseTryGetItem)
		{
			using AsyncQueue<string> TestQueue = new();
			using ManualResetEventSlim Released = new(false);
			TaskCompletionSource<bool> Forwarded = new(TaskCreationOptions.RunContinuationsAsynchronously);

			async Task Write()
			{
				Forwarded.TrySetResult(await TestQueue.Forward("A"));
				Released.Wait();	// Blocks the thread.
			}

			async Task<string?> Read()
			{
				if (UseTryGetItem)
					return TestQueue.TryGetItem(out string Item) ? Item : null;
				else
					return await TestQueue.Wait();
			}

			Task Writer = Write();

			try
			{
				Assert.AreEqual("A", await Task.Run(Read).WaitAsync(maxWait));
				Assert.IsTrue(await Forwarded.Task.WaitAsync(maxWait));
			}
			finally
			{
				Released.Set();
			}

			await Writer.WaitAsync(maxWait);
		}

		[TestMethod]
		public async Task Test_15_Terminate_Empty()
		{
			using AsyncQueue<string> TestQueue = new();
			Task<string> Subscriber = TestQueue.Wait();

			await TestQueue.Terminate().WaitAsync(maxWait);

			Assert.IsNull(await Subscriber.WaitAsync(maxWait));
			Assert.IsNull(await TestQueue.Wait().WaitAsync(maxWait));
			Assert.IsFalse(await TestQueue.Forward("A").WaitAsync(maxWait));

			TestQueue.Queue("B");

			Assert.AreEqual(0, TestQueue.CountItems);
			Assert.IsFalse(TestQueue.TryGetItem(out _));
		}

		/// <summary>
		/// Items in the queue can still be fetched after the queue has been terminated. New items are discarded.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_16_Terminate_ItemsLeft(bool UseTryGetItem)
		{
			using AsyncQueue<string> TestQueue = new();
			string[] Items = ["A", "B", "C"];
			Task<bool>[] Forwarded = [.. Items.Select(TestQueue.Forward)];
			Task Terminated = TestQueue.Terminate();

			Assert.IsFalse(await TestQueue.Forward("D").WaitAsync(maxWait));

			foreach (string Expected in Items)
			{
				Assert.IsFalse(Terminated.IsCompleted);

				if (UseTryGetItem)
				{
					Assert.IsTrue(TestQueue.TryGetItem(out string Item));
					Assert.AreEqual(Expected, Item);
				}
				else
					Assert.AreEqual(Expected, await TestQueue.Wait().WaitAsync(maxWait));
			}

			await Terminated.WaitAsync(maxWait);

			foreach (Task<bool> Item in Forwarded)
				Assert.IsTrue(await Item.WaitAsync(maxWait));

			Assert.IsNull(await TestQueue.Wait().WaitAsync(maxWait));
			Assert.IsFalse(TestQueue.TryGetItem(out _));
		}

		[TestMethod]
		public async Task Test_17_Dispose_Subscribers()
		{
			AsyncQueue<string> TestQueue = new();
			Task<string> First = TestQueue.Wait();
			Task<string> Second = TestQueue.Wait();

			TestQueue.Dispose();
			TestQueue.Dispose();

			Assert.IsNull(await First.WaitAsync(maxWait));
			Assert.IsNull(await Second.WaitAsync(maxWait));
			Assert.IsNull(await TestQueue.Wait().WaitAsync(maxWait));
			Assert.AreEqual(0, TestQueue.CountSubscribers);
		}

		[TestMethod]
		public async Task Test_18_Dispose_ItemsLeft()
		{
			AsyncQueue<string> TestQueue = new();
			Task<bool> Forwarded = TestQueue.Forward("A");

			TestQueue.Dispose();

			Assert.IsFalse(await Forwarded.WaitAsync(maxWait));	// The item was discarded.
			Assert.AreEqual(0, TestQueue.CountItems);
			Assert.IsFalse(TestQueue.TryGetItem(out _));
			Assert.IsNull(await TestQueue.Wait().WaitAsync(maxWait));
			Assert.IsFalse(await TestQueue.Forward("B").WaitAsync(maxWait));
		}

		[TestMethod]
		public void Test_19_Events()
		{
			using AsyncQueue<string> TestQueue = new();
			using CancellationTokenSource Cancel = new();
			List<string> Events = [];

			TestQueue.OnNotEmpty += (Sender, e) => Events.Add("NotEmpty");
			TestQueue.OnEmpty += (Sender, e) => Events.Add("Empty");
			TestQueue.OnWaiting += (Sender, e) => Events.Add("Waiting");
			TestQueue.OnNotWaiting += (Sender, e) => Events.Add("NotWaiting");
			TestQueue.Disposed += (Sender, e) => Events.Add("Disposed");

			TestQueue.Queue("A");
			TestQueue.Queue("B");
			TestQueue.TryGetItem(out _);
			Assert.AreEqual("NotEmpty", string.Join(", ", Events));

			TestQueue.TryGetItem(out _);
			Assert.AreEqual("NotEmpty, Empty", string.Join(", ", Events));

			Events.Clear();
			TestQueue.Wait();
			TestQueue.Wait();
			TestQueue.Queue("C");
			Assert.AreEqual("Waiting", string.Join(", ", Events));

			TestQueue.Queue("D");
			Assert.AreEqual("Waiting, NotWaiting", string.Join(", ", Events));

			Events.Clear();
			TestQueue.Wait(Cancel.Token);
			Cancel.Cancel();
			Assert.AreEqual("Waiting, NotWaiting", string.Join(", ", Events));

			Events.Clear();
			TestQueue.Dispose();
			TestQueue.Dispose();
			Assert.AreEqual("Disposed", string.Join(", ", Events));
		}

		[TestMethod]
		[DataRow(1)]
		[DataRow(4)]
		public async Task Test_20_ManyWritersAndReaders(int NrReaders)
		{
			const int NrWriters = 4;
			const int NrItems = 5000;

			using AsyncQueue<string> TestQueue = new();
			ConcurrentQueue<string> Received = new();
			int NrDisposed = 0;

			TestQueue.Disposed += (Sender, e) => Interlocked.Increment(ref NrDisposed);

			async Task Read()
			{
				while (await TestQueue.Wait() is string Item)
					Received.Enqueue(Item);
			}

			void Write(int Writer)
			{
				for (int i = 0; i < NrItems; i++)
					TestQueue.Queue(Writer + ":" + i);
			}

			Task Readers = Task.WhenAll(Enumerable.Range(0, NrReaders).Select(i => Task.Run(Read)));
			Task Writers = Task.WhenAll(Enumerable.Range(0, NrWriters).Select(i => Task.Run(() => Write(i))));

			await Writers.WaitAsync(maxWait);
			await TestQueue.Terminate().WaitAsync(maxWait);
			await Readers.WaitAsync(maxWait);

			Assert.HasCount(NrWriters * NrItems, Received);
			Assert.AreEqual(1, NrDisposed);

			for (int Writer = 0; Writer < NrWriters; Writer++)
			{
				string Prefix = Writer + ":";

				Assert.AreSequenceEqual(
					Enumerable.Range(0, NrItems).Select(i => Prefix + i),
					Received.Where(Item => Item.StartsWith(Prefix)),
					NrReaders == 1 ? SequenceOrder.InOrder : SequenceOrder.InAnyOrder);
			}
		}

		/// <summary>
		/// Items must not get lost, if waits are cancelled at the same time as items are added.
		/// </summary>
		[TestMethod]
		public async Task Test_21_CancelWhileAddingItems()
		{
			const int NrItems = 20000;

			using AsyncQueue<string> TestQueue = new();
			List<string> Received = [];

			Task Writer = Task.Run(() =>
			{
				for (int i = 0; i < NrItems; i++)
				{
					while (TestQueue.CountItems > 0)	// The reader only waits if the queue is empty.
						Thread.SpinWait(1);

					TestQueue.Queue(i.ToString());
				}
			});

			async Task Read()
			{
				while (!Writer.IsCompleted || !TestQueue.Empty)
				{
					using CancellationTokenSource Cancel = new();
					Task<string> Subscriber = TestQueue.Wait(Cancel.Token);
					Cancel.Cancel();

					if (await Subscriber is string Item)
						Received.Add(Item);
				}
			}

			await Task.WhenAll(Writer, Task.Run(Read)).WaitAsync(maxWait);

			Assert.AreSequenceEqual(Enumerable.Range(0, NrItems).Select(i => i.ToString()), Received);
		}

		[TestMethod]
		[DataRow(false, false)]
		[DataRow(false, true)]
		[DataRow(true, false)]
		[DataRow(true, true)]
		public async Task Test_22_Disposed_OnlyOnce(bool TerminateFirst, bool TerminateAgain)
		{
			AsyncQueue<string> TestQueue = new();
			int NrDisposed = 0;

			TestQueue.Disposed += (Sender, e) => NrDisposed++;

			Task Close(bool Terminate)
			{
				if (Terminate)
					return TestQueue.Terminate();

				TestQueue.Dispose();
				return Task.CompletedTask;
			}

			await Close(TerminateFirst).WaitAsync(maxWait);
			Assert.AreEqual(1, NrDisposed);

			await Close(TerminateAgain).WaitAsync(maxWait);
			Assert.AreEqual(1, NrDisposed);
		}

		/// <summary>
		/// If there are items left when the queue is terminated, it is disposed when the last one has been removed from it.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_23_Disposed_ItemsLeft(bool UseTryGetItem)
		{
			using AsyncQueue<string> TestQueue = new();
			List<string> Events = [];

			TestQueue.OnEmpty += (Sender, e) => Events.Add("Empty");
			TestQueue.Disposed += (Sender, e) => Events.Add("Disposed");

			TestQueue.Queue("A");
			TestQueue.Queue("B");

			Task Terminated = TestQueue.Terminate();

			async Task<string?> Read()
			{
				if (UseTryGetItem)
					return TestQueue.TryGetItem(out string Item) ? Item : null;
				else
					return await TestQueue.Wait().WaitAsync(maxWait);
			}

			Assert.AreEqual("A", await Read());
			Assert.IsTrue(TestQueue.TryPeekItem(out _));
			Assert.IsEmpty(Events);

			Assert.AreEqual("B", await Read());
			Assert.AreEqual("Empty, Disposed", string.Join(", ", Events));

			await Terminated.WaitAsync(maxWait);
			await TestQueue.Terminate().WaitAsync(maxWait);
			TestQueue.Dispose();
			Assert.AreEqual("Empty, Disposed", string.Join(", ", Events));
		}

		/// <summary>
		/// Items left when the queue was terminated are discarded, if it is disposed before they have been removed from it.
		/// </summary>
		[TestMethod]
		public async Task Test_24_Disposed_ItemsDiscarded()
		{
			AsyncQueue<string> TestQueue = new();
			int NrDisposed = 0;

			TestQueue.Disposed += (Sender, e) => NrDisposed++;

			Task<bool> Forwarded = TestQueue.Forward("A");
			Task Terminated = TestQueue.Terminate();

			Assert.AreEqual(0, NrDisposed);
			Assert.IsFalse(Terminated.IsCompleted);

			TestQueue.Dispose();

			await Terminated.WaitAsync(maxWait);
			Assert.IsFalse(await Forwarded.WaitAsync(maxWait));
			Assert.AreEqual(1, NrDisposed);
		}
	}
}
