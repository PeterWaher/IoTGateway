namespace Waher.Runtime.Console.Test
{
	[TestClass]
	[DoNotParallelize]
	public sealed class ConsoleErrorTests : ConsoleTestsBase
	{
		[TestMethod]
		public async Task Test_01_Write()
		{
			ConsoleError.Write("A");
			ConsoleError.Write(string.Empty);
			ConsoleError.WriteLine("B");
			ConsoleError.WriteLine();
			ConsoleError.Write("C");
			await FlushAsync();

			Assert.AreEqual("AB" + Environment.NewLine + Environment.NewLine + "C", this.Error.Text);
			Assert.AreEqual(string.Empty, this.Output.Text);
		}

		/// <summary>
		/// Text is written in the same way as by other text writers.
		/// </summary>
		[TestMethod]
		public async Task Test_02_Writer()
		{
			using StringWriter Expected = new();

			WriteValues(Expected);
			WriteValues(ConsoleError.Writer);
			await FlushAsync();

			Assert.AreEqual(Expected.ToString(), this.Error.Text);
		}

		/// <summary>
		/// Asynchronous methods return when the text has been written.
		/// </summary>
		[TestMethod]
		public async Task Test_03_WriteAsync()
		{
			await ConsoleError.WriteAsync("A").WaitAsync(maxWait);
			Assert.AreEqual("A", this.Error.Text);

			await ConsoleError.WriteLineAsync("B").WaitAsync(maxWait);
			Assert.AreEqual("AB" + Environment.NewLine, this.Error.Text);
		}

		[TestMethod]
		public async Task Test_04_WriterAsync()
		{
			using StringWriter Expected = new();

			await WriteValuesAsync(Expected);
			await WriteValuesAsync(ConsoleError.Writer).WaitAsync(maxWait);

			Assert.AreEqual(Expected.ToString(), this.Error.Text);
		}

		[TestMethod]
		public async Task Test_05_CustomWriter()
		{
			ConsoleError.Write(Writer => Writer.WriteLine("A"));
			ConsoleError.Write(Writer => Writer.WriteLine("B"), ConsoleColor.Red, null);
			await ConsoleError.WriteAsync(Writer => Writer.WriteLineAsync("C")).WaitAsync(maxWait);
			await ConsoleError.WriteAsync(Writer => Writer.WriteLineAsync("D"), ConsoleColor.Red, null).WaitAsync(maxWait);

			Assert.AreSequenceEqual(["A", "B", "C", "D"], this.Error.Rows);
			Assert.AreEqual(string.Empty, this.Output.Text);
		}

		/// <summary>
		/// Normally, output and errors are shown in the same window. They must be shown in the order they were written.
		/// </summary>
		[TestMethod]
		public async Task Test_06_OutputAndError()
		{
			string[] Expected = [.. Enumerable.Range(0, 200).Select(i => i.ToString())];

			System.Console.SetError(this.Output);

			for (int i = 0; i < Expected.Length; i++)
			{
				if (i % 2 == 0)
					ConsoleOut.WriteLine(Expected[i]);
				else
					ConsoleError.WriteLine(Expected[i]);
			}

			await FlushAsync();

			Assert.AreSequenceEqual(Expected, this.Output.Rows);
		}

		[TestMethod]
		public void Test_07_Properties()
		{
			Assert.AreEqual(this.Error.Encoding, ConsoleError.Encoding);
			Assert.AreEqual(this.Error.FormatProvider, ConsoleError.FormatProvider);
			Assert.AreEqual(this.Error.NewLine, ConsoleError.NewLine);
			Assert.AreEqual(this.Error.Encoding, ConsoleError.Writer.Encoding);
		}
	}
}
