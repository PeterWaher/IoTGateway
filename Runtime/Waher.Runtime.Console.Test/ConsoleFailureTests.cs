using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using Waher.Events;
using Waher.Runtime.Console.Worker;

namespace Waher.Runtime.Console.Test
{
	/// <summary>
	/// A program must be able to continue, also if its console fails, or stands still.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public sealed class ConsoleFailureTests : ConsoleTestsBase
	{
		private readonly ConsoleSink sink = new();

		[TestInitialize]
		public void RegisterSink()
		{
			Log.Register(this.sink);
		}

		[TestCleanup]
		public void UnregisterSink()
		{
			Log.Unregister(this.sink);
		}

		/// <summary>
		/// Failures are logged, and events are shown in the console. If this fails too, it must not be logged again, or it never ends.
		/// </summary>
		[TestMethod]
		public async Task Test_01_FailingConsole()
		{
			this.Output.Failing = true;

			await WriteRowsAsync(4, 100);
			await FlushAsync();
			await FlushAsync();		// Also waits for the event, which is shown after the first failure.

			Assert.HasCount(1, this.sink.Messages);
		}

		/// <summary>
		/// If the console has worked again in the meantime, the next failure is logged.
		/// </summary>
		[TestMethod]
		public async Task Test_02_FailingConsole_Restored()
		{
			for (int i = 1; i <= 3; i++)
			{
				this.Output.Failing = true;

				ConsoleOut.WriteLine("Lost");
				ConsoleOut.Write(Writer => Writer.WriteLine("Lost"));
				await FlushAsync();
				await FlushAsync();

				Assert.HasCount(i, this.sink.Messages);

				this.Output.Failing = false;

				ConsoleOut.WriteLine("Row " + i);
				await FlushAsync();
			}

			Assert.HasCount(3, this.sink.Messages);
			Assert.AreSequenceEqual(["Row 1", "Row 2", "Row 3"], this.Output.Rows);
		}

		/// <summary>
		/// Those who wait until their text has been written must not wait forever, if it fails.
		/// </summary>
		[TestMethod]
		public async Task Test_03_FailingConsole_WriteAsync()
		{
			this.Output.Failing = true;
			this.Error.Failing = true;

			await ConsoleOut.WriteAsync("A").WaitAsync(maxWait);
			await ConsoleOut.WriteLineAsync("B").WaitAsync(maxWait);
			await ConsoleOut.WriteAsync(Writer => Writer.WriteAsync("C")).WaitAsync(maxWait);
			await ConsoleError.WriteAsync("D").WaitAsync(maxWait);
			await ConsoleError.WriteLineAsync("E").WaitAsync(maxWait);
			await ConsoleError.WriteAsync(Writer => Writer.WriteAsync("F")).WaitAsync(maxWait);

			Assert.HasCount(1, this.sink.Messages);
		}

		[TestMethod]
		public async Task Test_04_FailingFlush()
		{
			this.Output.FailingFlush = true;

			ConsoleOut.WriteLine("A");
			await ConsoleOut.FlushAsync().WaitAsync(maxWait);
			await Task.Run(ConsoleOut.Flush).WaitAsync(maxWait);

			Assert.IsNotEmpty(this.sink.Messages);
			Assert.AreEqual("A", this.Output.Rows[0]);
		}

		/// <summary>
		/// Errors in methods that write to the console are logged. Others can still use the console.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_05_FailingCustomWriter(bool Asynchronous)
		{
			if (Asynchronous)
				await ConsoleOut.WriteAsync(Writer => throw new InvalidOperationException("Error")).WaitAsync(maxWait);
			else
				ConsoleOut.Write(Writer => throw new InvalidOperationException("Error"));

			await FlushAsync();
			ConsoleOut.WriteLine("A");
			await FlushAsync();

			Assert.AreSequenceEqual(["Error"], this.sink.Messages);
			Assert.AreSequenceEqual(["Error", "A"], this.Output.Rows);	// The event is shown too.
		}

		[TestMethod]
		public async Task Test_06_LockedConsole()
		{
			this.Output.Locked = true;

			await WriteRowsAsync(4, 100);
			Assert.AreEqual(string.Empty, this.Output.Text);

			this.Output.Locked = false;

			await FlushAsync();
			this.AssertRows(4, 100);
		}

		/// <summary>
		/// If more than 1000 rows wait to be written, those who add more are slowed down, to limit the use of memory. They are not
		/// blocked.
		/// </summary>
		[TestMethod]
		public async Task Test_07_LockedConsole_ManyRows()
		{
			Stopwatch Watch = Stopwatch.StartNew();

			this.Output.Locked = true;

			await WriteRowsAsync(1, 1020);
			Assert.IsGreaterThan(100, Watch.ElapsedMilliseconds);

			this.Output.Locked = false;

			await FlushAsync();
			this.AssertRows(1, 1020);
		}

		/// <summary>
		/// If a program ends without flushing the console, the last rows must not get lost.
		/// </summary>
		[TestMethod]
		public async Task Test_08_EndOfProgram()
		{
			this.Output.Locked = true;
			await WriteRowsAsync(1, 100);

			Task Ended = Task.Run(EndProgram);

			await Task.Delay(50);
			Assert.IsFalse(Ended.IsCompleted);

			this.Output.Locked = false;

			await Ended.WaitAsync(maxWait);
			this.AssertRows(1, 100);
		}

		/// <summary>
		/// A program must be able to end, although its console stands still.
		/// </summary>
		[TestMethod]
		public async Task Test_09_EndOfProgram_LockedConsole()
		{
			this.Output.Locked = true;
			await WriteRowsAsync(1, 100);

			await Task.Run(EndProgram).WaitAsync(maxWait);
			Assert.AreEqual(string.Empty, this.Output.Text);
		}

		/// <summary>
		/// Calls the method that the console calls when the program ends.
		/// </summary>
		private static void EndProgram()
		{
			MethodInfo? Method = typeof(ConsoleWorker).GetMethod("WaitUntilWritten", BindingFlags.NonPublic | BindingFlags.Static);

			Assert.IsNotNull(Method);
			Method.Invoke(null, null);
		}

		/// <summary>
		/// Collects the messages of logged events, and shows them in the console.
		/// </summary>
		private sealed class ConsoleSink()
			: EventSink("Console Event Sink")
		{
			public ConcurrentQueue<string> Messages { get; } = new();

			public override Task Queue(Event Event)
			{
				this.Messages.Enqueue(Event.Message);

				if (this.Messages.Count <= 100)		// Ends a loop, if there is one.
					ConsoleOut.WriteLine(Event.Message);

				return Task.CompletedTask;
			}
		}
	}
}
