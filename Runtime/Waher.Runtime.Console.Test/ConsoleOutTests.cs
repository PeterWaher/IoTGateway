namespace Waher.Runtime.Console.Test
{
	[TestClass]
	[DoNotParallelize]
	public sealed class ConsoleOutTests : ConsoleTestsBase
	{
		[TestMethod]
		public async Task Test_01_Write()
		{
			ConsoleOut.Write("A");
			ConsoleOut.Write(string.Empty);
			ConsoleOut.WriteLine("B");
			ConsoleOut.WriteLine();
			ConsoleOut.Write("C");
			await FlushAsync();

			Assert.AreEqual("AB" + Environment.NewLine + Environment.NewLine + "C", this.Output.Text);
			Assert.AreEqual(string.Empty, this.Error.Text);
		}

		/// <summary>
		/// Text is written in the same way as by other text writers.
		/// </summary>
		[TestMethod]
		public async Task Test_02_Writer()
		{
			using StringWriter Expected = new();

			WriteValues(Expected);
			WriteValues(ConsoleOut.Writer);
			await FlushAsync();

			Assert.AreEqual(Expected.ToString(), this.Output.Text);
		}

		/// <summary>
		/// Asynchronous methods return when the text has been written.
		/// </summary>
		[TestMethod]
		public async Task Test_03_WriteAsync()
		{
			await ConsoleOut.WriteAsync("A").WaitAsync(maxWait);
			Assert.AreEqual("A", this.Output.Text);

			await ConsoleOut.WriteLineAsync("B").WaitAsync(maxWait);
			Assert.AreEqual("AB" + Environment.NewLine, this.Output.Text);
		}

		[TestMethod]
		public async Task Test_04_WriterAsync()
		{
			using StringWriter Expected = new();

			await WriteValuesAsync(Expected);
			await WriteValuesAsync(ConsoleOut.Writer).WaitAsync(maxWait);

			Assert.AreEqual(Expected.ToString(), this.Output.Text);
		}

		/// <summary>
		/// Text from others is not written until a custom writer is done.
		/// </summary>
		[TestMethod]
		public async Task Test_05_CustomWriter()
		{
			ConsoleOut.WriteLine("A");
			ConsoleOut.Write(Writer =>
			{
				Writer.Write("B");
				ConsoleOut.WriteLine("D");
				Writer.WriteLine("C");
			});
			await FlushAsync();

			ConsoleOut.Write(Writer => Writer.WriteLine("E"), ConsoleColor.White, null);
			await FlushAsync();

			Assert.AreSequenceEqual(["A", "BC", "D", "E"], this.Output.Rows);
		}

		[TestMethod]
		public async Task Test_06_CustomAsyncWriter()
		{
			Task Written = ConsoleOut.WriteAsync(async Writer =>
			{
				await Writer.WriteAsync("A");
				await Task.Delay(50);
				await Writer.WriteLineAsync("B");
			});

			ConsoleOut.WriteLine("C");
			await Written.WaitAsync(maxWait);

			Assert.StartsWith("AB", this.Output.Text);

			await ConsoleOut.WriteAsync(Writer => Writer.WriteLineAsync("D"), ConsoleColor.White, null).WaitAsync(maxWait);

			Assert.AreSequenceEqual(["AB", "C", "D"], this.Output.Rows);
		}

		[TestMethod]
		public async Task Test_07_ManyThreads()
		{
			await WriteRowsAsync(8, 2500);
			await FlushAsync();

			this.AssertRows(8, 2500);
		}

		[TestMethod]
		public async Task Test_08_Flush()
		{
			ConsoleOut.WriteLine("A");
			await Task.Run(ConsoleOut.Flush).WaitAsync(maxWait);

			Assert.AreEqual("A" + Environment.NewLine, this.Output.Text);
			Assert.AreEqual(1, this.Output.NrFlushes);

			await ConsoleOut.FlushAsync().WaitAsync(maxWait);
			Assert.AreEqual(2, this.Output.NrFlushes);
		}

		/// <summary>
		/// Those who wait for the console continue on threads of their own. They can wait for the console again.
		/// </summary>
		[TestMethod]
		public async Task Test_09_FlushAfterWriteAsync()
		{
			await Task.Run(async () =>
			{
				await ConsoleOut.WriteAsync("A");
				ConsoleOut.Flush();
				await ConsoleOut.WriteLineAsync("B");
				ConsoleOut.Flush();
				await ConsoleOut.WriteAsync(Writer => Writer.WriteAsync("C"));
				ConsoleOut.Flush();
				await ConsoleOut.FlushAsync();
				ConsoleOut.Flush();
			}).WaitAsync(maxWait);

			Assert.AreSequenceEqual(["AB", "C"], this.Output.Rows);
		}

		[TestMethod]
		public void Test_10_Properties()
		{
			Assert.AreEqual(this.Output.Encoding, ConsoleOut.Encoding);
			Assert.AreEqual(this.Output.FormatProvider, ConsoleOut.FormatProvider);
			Assert.AreEqual(this.Output.NewLine, ConsoleOut.NewLine);
			Assert.AreEqual(this.Output.Encoding, ConsoleOut.Writer.Encoding);
		}

		[TestMethod]
		public void Test_11_Colors()
		{
			ConsoleColor ForegroundColor = ConsoleOut.ForegroundColor;
			ConsoleColor BackgroundColor = ConsoleOut.BackgroundColor;

			try
			{
				ConsoleOut.ForegroundColor = ConsoleColor.Yellow;
				ConsoleOut.BackgroundColor = ConsoleColor.DarkBlue;

				Assert.AreEqual(ConsoleColor.Yellow, ConsoleOut.ForegroundColor);
				Assert.AreEqual(ConsoleColor.DarkBlue, ConsoleOut.BackgroundColor);
			}
			finally
			{
				ConsoleOut.ForegroundColor = ForegroundColor;
				ConsoleOut.BackgroundColor = BackgroundColor;
			}
		}
	}
}
