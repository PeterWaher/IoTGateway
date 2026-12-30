namespace Waher.Runtime.Console.Test
{
	/// <summary>
	/// Base class for tests of the console. The console is replaced while a test runs, and restored afterwards.
	/// </summary>
	[DoNotParallelize]
	public abstract class ConsoleTestsBase
	{
		protected static readonly TimeSpan maxWait = TimeSpan.FromSeconds(10);

		private readonly TestWriter output = new();
		private readonly TestWriter error = new();
		private TextWriter originalOutput = TextWriter.Null;
		private TextWriter originalError = TextWriter.Null;
		private TextReader originalInput = TextReader.Null;

		/// <summary>
		/// Receives what is written to the standard output of the console during the test.
		/// </summary>
		internal TestWriter Output => this.output;

		/// <summary>
		/// Receives what is written to the standard error of the console during the test.
		/// </summary>
		internal TestWriter Error => this.error;

		[TestInitialize]
		public void TestInitialize()
		{
			this.originalOutput = System.Console.Out;
			this.originalError = System.Console.Error;
			this.originalInput = System.Console.In;

			System.Console.SetOut(this.output);
			System.Console.SetError(this.error);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.output.Restore();
			this.error.Restore();

			try
			{
				ConsoleOut.WriteLine();		// After a failure, others are not logged until something has been written.
				await FlushAsync();			// Nothing from this test must be written during the next one.
			}
			finally
			{
				System.Console.SetOut(this.originalOutput);
				System.Console.SetError(this.originalError);
				System.Console.SetIn(this.originalInput);
			}
		}

		/// <summary>
		/// Waits until everything has been written.
		/// </summary>
		protected static Task FlushAsync()
		{
			return Task.Run(ConsoleOut.FlushAsync).WaitAsync(maxWait);
		}

		/// <summary>
		/// Writes rows from several threads at the same time.
		/// </summary>
		/// <param name="NrThreads">Number of threads.</param>
		/// <param name="NrRows">Number of rows each thread writes.</param>
		protected static Task WriteRowsAsync(int NrThreads, int NrRows)
		{
			Task[] Threads = new Task[NrThreads];

			for (int i = 0; i < NrThreads; i++)
			{
				int Index = i;

				Threads[i] = Task.Run(() =>
				{
					for (int j = 0; j < NrRows; j++)
						ConsoleOut.WriteLine(Index + ":" + j);
				});
			}

			return Task.WhenAll(Threads).WaitAsync(maxWait);
		}

		/// <summary>
		/// Checks that all rows from <see cref="WriteRowsAsync(int, int)"/> have been written, and that the rows of each thread are in
		/// the order in which it wrote them.
		/// </summary>
		/// <param name="NrThreads">Number of threads.</param>
		/// <param name="NrRows">Number of rows each thread writes.</param>
		protected void AssertRows(int NrThreads, int NrRows)
		{
			string[] Rows = this.output.Rows;

			Assert.HasCount(NrThreads * NrRows, Rows);

			for (int i = 0; i < NrThreads; i++)
			{
				string Prefix = i + ":";

				Assert.AreSequenceEqual(
					Enumerable.Range(0, NrRows).Select(j => Prefix + j),
					Rows.Where(Row => Row.StartsWith(Prefix)));
			}
		}

		/// <summary>
		/// Writes values of different types.
		/// </summary>
		/// <param name="Writer">Where to write the values.</param>
		protected static void WriteValues(TextWriter Writer)
		{
			char[] Characters = ['a', 'b', 'c', 'd'];

			Writer.Write("Text");
			Writer.Write((string?)null);
			Writer.Write(-1);
			Writer.Write(2U);
			Writer.Write(-3L);
			Writer.Write(4UL);
			Writer.Write(5.5F);
			Writer.Write(6.5);
			Writer.Write(7.5M);
			Writer.Write(true);
			Writer.Write('x');
			Writer.Write(Characters);
			Writer.Write(Characters, 1, 2);
			Writer.Write((object)ConsoleColor.Red);
			Writer.Write((object?)null);
			Writer.Write("{0}", 1);
			Writer.Write("{0},{1}", 1, 2);
			Writer.Write("{0},{1},{2}", 1, 2, 3);
			Writer.Write("{0},{1},{2},{3}", 1, 2, 3, 4);
			Writer.WriteLine();
			Writer.WriteLine("Text");
			Writer.WriteLine((string?)null);
			Writer.WriteLine(-1);
			Writer.WriteLine(2U);
			Writer.WriteLine(-3L);
			Writer.WriteLine(4UL);
			Writer.WriteLine(5.5F);
			Writer.WriteLine(6.5);
			Writer.WriteLine(7.5M);
			Writer.WriteLine(true);
			Writer.WriteLine('x');
			Writer.WriteLine(Characters);
			Writer.WriteLine(Characters, 1, 2);
			Writer.WriteLine((object)ConsoleColor.Red);
			Writer.WriteLine((object?)null);
			Writer.WriteLine("{0}", 1);
			Writer.WriteLine("{0},{1}", 1, 2);
			Writer.WriteLine("{0},{1},{2}", 1, 2, 3);
			Writer.WriteLine("{0},{1},{2},{3}", 1, 2, 3, 4);
		}

		/// <summary>
		/// Writes values of different types asynchronously.
		/// </summary>
		/// <param name="Writer">Where to write the values.</param>
		protected static async Task WriteValuesAsync(TextWriter Writer)
		{
			char[] Characters = ['a', 'b', 'c', 'd'];

			await Writer.WriteAsync("Text");
			await Writer.WriteAsync((string?)null);
			await Writer.WriteAsync('x');
			await Writer.WriteAsync(Characters);
			await Writer.WriteAsync(Characters, 1, 2);
			await Writer.WriteLineAsync();
			await Writer.WriteLineAsync("Text");
			await Writer.WriteLineAsync((string?)null);
			await Writer.WriteLineAsync('x');
			await Writer.WriteLineAsync(Characters);
			await Writer.WriteLineAsync(Characters, 1, 2);
			await Writer.FlushAsync();
		}
	}
}
