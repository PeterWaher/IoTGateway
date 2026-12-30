using System.Collections.Concurrent;
using Waher.Events;

namespace Waher.Runtime.Queue.Test
{
	[TestClass]
	public sealed class AsyncProcessorTests
	{
		private static readonly TimeSpan maxWait = TimeSpan.FromSeconds(10);

		[TestMethod]
		public async Task Test_01_ProcessInOrder()
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_01_ProcessInOrder));
			List<int> Processed = [];

			Assert.AreEqual(nameof(Test_01_ProcessInOrder), TestProcessor.Name);
			Assert.IsFalse(TestProcessor.Terminating);
			Assert.IsFalse(TestProcessor.Terminated);

			for (int i = 0; i < 100; i++)
			{
				int Index = i;
				TestProcessor.Queue(new TestWorkItem(() => Processed.Add(Index)));
			}

			await TestProcessor.WaitUntilIdle().WaitAsync(maxWait);

			Assert.AreSequenceEqual(Enumerable.Range(0, 100), Processed);
			Assert.AreEqual(0, TestProcessor.QueueSize);
		}

		[TestMethod]
		public async Task Test_02_Forward()
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_02_Forward));
			TaskCompletionSource<bool> Released = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TestWorkItem First = new(Cancel => Released.Task);
			TestWorkItem Second = new(() => { });

			Assert.IsTrue(await TestProcessor.Forward(First).WaitAsync(maxWait));

			Task<bool> Forwarded = TestProcessor.Forward(Second);

			Assert.IsFalse(Forwarded.IsCompleted);	// The only processor is busy.
			Assert.IsFalse(First.Wait().IsCompleted);
			Assert.AreEqual(1, TestProcessor.QueueSize);

			Released.TrySetResult(true);

			Assert.IsTrue(await First.Wait().WaitAsync(maxWait));
			Assert.IsTrue(await Forwarded.WaitAsync(maxWait));
			Assert.IsTrue(await Second.Wait().WaitAsync(maxWait));
		}

		[TestMethod]
		[DataRow(1)]
		[DataRow(3)]
		public async Task Test_03_ParallelProcessing(int NrProcessors)
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(NrProcessors, nameof(Test_03_ParallelProcessing));
			using SemaphoreSlim Started = new(0);
			TaskCompletionSource<bool> Released = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TestWorkItem[] Items = new TestWorkItem[2 * NrProcessors];
			int i;

			for (i = 0; i < Items.Length; i++)
			{
				Items[i] = new TestWorkItem(Cancel =>
				{
					Started.Release();
					return Released.Task;
				});

				TestProcessor.Queue(Items[i]);
			}

			for (i = 0; i < NrProcessors; i++)
				Assert.IsTrue(await Started.WaitAsync(maxWait));

			Assert.IsFalse(await Started.WaitAsync(50));	// All processors are busy.
			Assert.AreEqual(NrProcessors, TestProcessor.QueueSize);
			Assert.IsFalse(TestProcessor.Idle);

			Released.TrySetResult(true);

			foreach (TestWorkItem Item in Items)
				Assert.IsTrue(await Item.Wait().WaitAsync(maxWait));
		}

		/// <summary>
		/// Items that fail must not stop the processor.
		/// </summary>
		[TestMethod]
		public async Task Test_04_Exception()
		{
			await using CollectingProcessor TestProcessor = new(nameof(Test_04_Exception));
			InvalidOperationException Synchronous = new();
			InvalidOperationException Asynchronous = new();
			TestWorkItem First = new(() => throw Synchronous);
			TestWorkItem Second = new(async Cancel =>
			{
				await Task.Yield();
				throw Asynchronous;
			});
			TestWorkItem Third = new(() => { });

			TestProcessor.Queue(First);
			TestProcessor.Queue(Second);
			TestProcessor.Queue(Third);

			Assert.IsFalse(await First.Wait().WaitAsync(maxWait));
			Assert.IsFalse(await Second.Wait().WaitAsync(maxWait));
			Assert.IsTrue(await Third.Wait().WaitAsync(maxWait));

			Assert.HasCount(2, TestProcessor.Failures);
			Assert.AreSame(First, TestProcessor.Failures[0].Key);
			Assert.AreSame(Synchronous, TestProcessor.Failures[0].Value);
			Assert.AreSame(Second, TestProcessor.Failures[1].Key);
			Assert.AreSame(Asynchronous, TestProcessor.Failures[1].Value);
		}

		[TestMethod]
		public async Task Test_05_Exception_Logged()
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_05_Exception_Logged));
			CollectingSink Sink = new();
			string Message = Guid.NewGuid().ToString();

			Log.Register(Sink);
			try
			{
				TestProcessor.Queue(new TestWorkItem(() => throw new InvalidOperationException(Message)));
				await TestProcessor.WaitUntilIdle().WaitAsync(maxWait);
			}
			finally
			{
				Log.Unregister(Sink);
			}

			Assert.ContainsSingle(s => s == Message, Sink.Messages);
		}

		/// <summary>
		/// Items in the queue are processed before the processor ends. New items are discarded.
		/// </summary>
		[TestMethod]
		public async Task Test_06_Close()
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_06_Close));
			TaskCompletionSource<bool> Released = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TestWorkItem First = new(Cancel => Released.Task);
			TestWorkItem Second = new(() => { });
			TestWorkItem Third = new(() => { });

			TestProcessor.Queue(First);
			TestProcessor.Queue(Second);

			Task Closed = TestProcessor.CloseForTermination(true);

			Assert.IsTrue(TestProcessor.Terminating);
			Assert.IsFalse(TestProcessor.Terminated);
			Assert.IsFalse(await TestProcessor.Forward(Third).WaitAsync(maxWait));

			Released.TrySetResult(true);
			await Closed.WaitAsync(maxWait);

			Assert.IsTrue(TestProcessor.Terminated);
			Assert.IsTrue(await First.Wait().WaitAsync(maxWait));
			Assert.IsTrue(await Second.Wait().WaitAsync(maxWait));
			Assert.IsFalse(Third.Wait().IsCompleted);
		}

		/// <summary>
		/// Items that are still being processed when the time is up, are cancelled.
		/// </summary>
		[TestMethod]
		public async Task Test_07_Close_Timeout()
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_07_Close_Timeout));
			TaskCompletionSource<bool> Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TestWorkItem Item = new(Cancel => WaitUntilCancelled(Started, Cancel));

			TestProcessor.Queue(Item);
			await Started.Task.WaitAsync(maxWait);

			await TestProcessor.CloseForTermination(true, 50).WaitAsync(maxWait);

			Assert.IsTrue(TestProcessor.Terminated);
			Assert.IsFalse(await Item.Wait().WaitAsync(maxWait));
		}

		[TestMethod]
		public async Task Test_08_Dispose()
		{
			AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_08_Dispose));
			TaskCompletionSource<bool> Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TestWorkItem First = new(Cancel => WaitUntilCancelled(Started, Cancel));

			TestProcessor.Queue(First);
			await Started.Task.WaitAsync(maxWait);

			Task<bool> Forwarded = TestProcessor.Forward(new TestWorkItem(() => { }));

			await TestProcessor.DisposeAsync().WaitAsync(maxWait);
			await TestProcessor.DisposeAsync().WaitAsync(maxWait);

			Assert.IsTrue(TestProcessor.Terminated);
			Assert.IsFalse(await First.Wait().WaitAsync(maxWait));
			await Forwarded.WaitAsync(maxWait);		// Its sender must not wait forever.

			Assert.AreEqual(0, TestProcessor.QueueSize);
			Assert.IsFalse(await TestProcessor.Forward(new TestWorkItem(() => { })).WaitAsync(maxWait));
		}

		private static async Task WaitUntilCancelled(TaskCompletionSource<bool> Started, CancellationToken Cancel)
		{
			TaskCompletionSource<bool> Cancelled = new(TaskCreationOptions.RunContinuationsAsynchronously);

			using CancellationTokenRegistration Registration = Cancel.Register(() => Cancelled.TrySetResult(true));

			Started.TrySetResult(true);
			await Cancelled.Task;
		}

		[TestMethod]
		public async Task Test_09_WaitUntilIdle()
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(2, nameof(Test_09_WaitUntilIdle));
			TaskCompletionSource<bool> Released = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Assert.IsTrue(TestProcessor.Idle);
			await TestProcessor.WaitUntilIdle().WaitAsync(maxWait);

			TestProcessor.Queue(new TestWorkItem(Cancel => Released.Task));
			Assert.IsFalse(TestProcessor.Idle);

			Task Idle = TestProcessor.WaitUntilIdle();
			Assert.IsFalse(Idle.IsCompleted);

			Released.TrySetResult(true);
			await Idle.WaitAsync(maxWait);

			Assert.IsTrue(TestProcessor.Idle);
		}

		/// <summary>
		/// Those who wait until the processor is idle must not wait forever, if it is closed or disposed in the meantime.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_10_WaitUntilIdle_Closed(bool Dispose)
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_10_WaitUntilIdle_Closed));
			TaskCompletionSource<bool> Released = new(TaskCreationOptions.RunContinuationsAsynchronously);

			TestProcessor.Queue(new TestWorkItem(Cancel => Released.Task));

			Task Idle = TestProcessor.WaitUntilIdle();
			Task Closed = Dispose ? TestProcessor.DisposeAsync() : TestProcessor.CloseForTermination(true);

			Assert.IsFalse(Idle.IsCompleted);
			Released.TrySetResult(true);

			await Closed.WaitAsync(maxWait);
			await Idle.WaitAsync(maxWait);
			await TestProcessor.WaitUntilIdle().WaitAsync(maxWait);

			Assert.IsTrue(TestProcessor.Idle);
		}

		/// <summary>
		/// All items must have been processed when the processor is idle, also if they are added while the processor becomes idle.
		/// </summary>
		[TestMethod]
		[DataRow(1)]
		[DataRow(3)]
		public async Task Test_11_WaitUntilIdle_WhileAddingItems(int NrProcessors)
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(NrProcessors, nameof(Test_11_WaitUntilIdle_WhileAddingItems));
			int NrAdded = 0;
			int NrProcessed = 0;

			async Task Process(CancellationToken Cancel)
			{
				await Task.Yield();
				Interlocked.Increment(ref NrProcessed);
			}

			for (int i = 0; i < 20000; i++)
			{
				TestProcessor.Queue(new TestWorkItem(Process));
				Thread.SpinWait(7 * i % 400);	// The first item can have been processed when the second item is added.
				TestProcessor.Queue(new TestWorkItem(Process));
				NrAdded += 2;

				await TestProcessor.WaitUntilIdle().WaitAsync(maxWait);

				Assert.AreEqual(NrAdded, Volatile.Read(ref NrProcessed));
			}
		}

		[TestMethod]
		public async Task Test_12_OnIdle()
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_12_OnIdle));
			TaskCompletionSource<ProcessorEventArgs> Idle = new(TaskCreationOptions.RunContinuationsAsynchronously);
			object? RaisedBy = null;
			bool Processed = false;
			bool ProcessedWhenIdle = false;

			TestProcessor.OnIdle += (Sender, e) =>
			{
				RaisedBy = Sender;
				ProcessedWhenIdle = Processed;
				Idle.TrySetResult(e);
				return Task.CompletedTask;
			};

			TestProcessor.Queue(new TestWorkItem(() => Processed = true));

			ProcessorEventArgs e = await Idle.Task.WaitAsync(maxWait);

			Assert.AreEqual(0, e.ProcessorIndex);
			Assert.AreSame(TestProcessor, RaisedBy);
			Assert.IsTrue(ProcessedWhenIdle);
		}

		/// <summary>
		/// Items in the queue must be processed, also if several processors end at the same time.
		/// </summary>
		[TestMethod]
		public async Task Test_13_Close_ItemsLeft()
		{
			const int NrItems = 100;

			for (int i = 0; i < 1000; i++)
			{
				await using AsyncProcessor<TestWorkItem> TestProcessor = new(4, nameof(Test_13_Close_ItemsLeft));
				int NrProcessed = 0;

				for (int j = 0; j < NrItems; j++)
				{
					TestProcessor.Queue(new TestWorkItem(async Cancel =>
					{
						await Task.Yield();
						Interlocked.Increment(ref NrProcessed);
					}));
				}

				await TestProcessor.CloseForTermination(true).WaitAsync(maxWait);

				Assert.AreEqual(NrItems, NrProcessed);
			}
		}

		/// <summary>
		/// Items that arrive while the processor is being closed are processed, or reported as discarded. Their senders must not wait
		/// forever.
		/// </summary>
		[TestMethod]
		public async Task Test_14_Close_WhileAddingItems()
		{
			for (int i = 0; i < 1000; i++)
			{
				await using AsyncProcessor<TestWorkItem> TestProcessor = new(2, nameof(Test_14_Close_WhileAddingItems));
				List<Task<bool>> Forwarded = [];
				int NrProcessed = 0;

				Task Writer = Task.Run(() =>
				{
					for (int j = 0; j < 100; j++)
					{
						Forwarded.Add(TestProcessor.Forward(new TestWorkItem(async Cancel =>
						{
							await Task.Yield();
							Interlocked.Increment(ref NrProcessed);
						})));
					}
				});

				if (i % 2 == 0)
					Thread.SpinWait(10 * i);

				await TestProcessor.CloseForTermination(true).WaitAsync(maxWait);
				await Writer.WaitAsync(maxWait);

				bool[] Results = await Task.WhenAll(Forwarded).WaitAsync(maxWait);

				Assert.AreEqual(Results.Count(Result => Result), NrProcessed);
			}
		}

		[TestMethod]
		[DataRow(0)]
		[DataRow(-1)]
		public void Test_15_InvalidNrProcessors(int NrProcessors)
		{
			Assert.Throws<ArgumentException>(() => new AsyncProcessor<TestWorkItem>(NrProcessors, nameof(Test_15_InvalidNrProcessors)));
		}

		[TestMethod]
		public async Task Test_16_ActiveProcessors()
		{
			AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_16_ActiveProcessors));

			Assert.IsTrue(AsyncProcessors.HasActiveProcessors);
			Assert.Contains<IAsyncProcessor>(TestProcessor, AsyncProcessors.GetActiveProcessors());

			await TestProcessor.DisposeAsync().WaitAsync(maxWait);

			Assert.DoesNotContain<IAsyncProcessor>(TestProcessor, AsyncProcessors.GetActiveProcessors());
		}

		/// <summary>
		/// Closes all processors in the process, so it cannot run at the same time as other tests.
		/// </summary>
		[TestMethod]
		[DoNotParallelize]
		public async Task Test_17_CloseAllProcessors()
		{
			await using AsyncProcessor<TestWorkItem> First = new(1, nameof(Test_17_CloseAllProcessors) + ".1");
			await using AsyncProcessor<TestWorkItem> Second = new(2, nameof(Test_17_CloseAllProcessors) + ".2");
			TestWorkItem FirstItem = new(() => { });
			TestWorkItem SecondItem = new(() => { });

			First.Queue(FirstItem);
			Second.Queue(SecondItem);

			await AsyncProcessors.CloseAllProcessorsForTermination(true).WaitAsync(maxWait);

			Assert.IsTrue(First.Terminated);
			Assert.IsTrue(Second.Terminated);
			Assert.IsTrue(await FirstItem.Wait().WaitAsync(maxWait));
			Assert.IsTrue(await SecondItem.Wait().WaitAsync(maxWait));
		}

		/// <summary>
		/// Collects exceptions, instead of logging them.
		/// </summary>
		/// <param name="Name">Name of processor.</param>
		private sealed class CollectingProcessor(string Name)
			: AsyncProcessor<TestWorkItem>(1, Name)
		{
			public List<KeyValuePair<TestWorkItem, Exception>> Failures { get; } = [];

			protected override void LogException(TestWorkItem Item, Exception Exception)
			{
				this.Failures.Add(new KeyValuePair<TestWorkItem, Exception>(Item, Exception));
			}
		}

		/// <summary>
		/// Collects the messages of logged events.
		/// </summary>
		private sealed class CollectingSink()
			: EventSink("Collecting Event Sink")
		{
			public ConcurrentQueue<string> Messages { get; } = new();

			public override Task Queue(Event Event)
			{
				this.Messages.Enqueue(Event.Message);
				return Task.CompletedTask;
			}
		}
	}
}
