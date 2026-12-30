namespace Waher.Runtime.Queue.Test
{
	[TestClass]
	public sealed class WorkItemTests
	{
		private static readonly TimeSpan maxWait = TimeSpan.FromSeconds(10);

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_01_Processed(bool Result)
		{
			TestWorkItem Item = new(() => { });
			Task<bool> Processed = Item.Wait();

			Assert.IsFalse(Processed.IsCompleted);

			Item.Processed(Result);
			Item.Processed(!Result);	// An item is only processed once.

			Assert.AreEqual(Result, await Processed.WaitAsync(maxWait));
			Assert.AreEqual(Result, await Item.Wait().WaitAsync(maxWait));
		}

		[TestMethod]
		public async Task Test_02_Wait_Cancelled()
		{
			using CancellationTokenSource Cancel = new();
			TestWorkItem Item = new(() => { });
			Task<bool> Processed = Item.Wait(Cancel.Token);

			Assert.IsFalse(Processed.IsCompleted);

			Cancel.Cancel();

			Assert.IsFalse(await Processed.WaitAsync(maxWait));
		}

		[TestMethod]
		public async Task Test_03_Execute()
		{
			using CancellationTokenSource Cancel = new();
			List<CancellationToken> Tokens = [];
			TestWorkItem Item = new(Token =>
			{
				Tokens.Add(Token);
				return Task.CompletedTask;
			});

			await Item.Execute().WaitAsync(maxWait);
			await Item.Execute(Cancel.Token).WaitAsync(maxWait);

			Assert.AreSequenceEqual([CancellationToken.None, Cancel.Token], Tokens);
		}

		/// <summary>
		/// Those who wait for an item continue on threads of their own. They must not hold up the processor.
		/// </summary>
		[TestMethod]
		public async Task Test_04_SlowWaiter()
		{
			await using AsyncProcessor<TestWorkItem> TestProcessor = new(1, nameof(Test_04_SlowWaiter));
			using ManualResetEventSlim Released = new(false);
			TestWorkItem First = new(() => { });
			TestWorkItem Second = new(() => { });

			async Task Wait()
			{
				await First.Wait();
				Released.Wait();	// Blocks the thread.
			}

			Task Waiter = Wait();

			try
			{
				await Task.Run(() =>
				{
					TestProcessor.Queue(First);
					TestProcessor.Queue(Second);
				}).WaitAsync(maxWait);

				Assert.IsTrue(await Second.Wait().WaitAsync(maxWait));
			}
			finally
			{
				Released.Set();
			}

			await Waiter.WaitAsync(maxWait);
		}
	}
}
