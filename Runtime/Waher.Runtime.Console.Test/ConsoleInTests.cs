namespace Waher.Runtime.Console.Test
{
	[TestClass]
	[DoNotParallelize]
	public sealed class ConsoleInTests : ConsoleTestsBase
	{
		/// <summary>
		/// Those who wait for the console continue on threads of their own. They can wait for the console again.
		/// </summary>
		[TestMethod]
		public async Task Test_01_ReadLine()
		{
			System.Console.SetIn(new StringReader("A\r\nB\r\nC\r\nD"));

			Assert.AreEqual("A", await Task.Run(ConsoleIn.ReadLine).WaitAsync(maxWait));
			Assert.AreEqual("B", await ConsoleIn.ReadLineAsync().WaitAsync(maxWait));

			string[] Rows = await Task.Run(async () => new string[]
			{
				await ConsoleIn.ReadLineAsync(),
				ConsoleIn.ReadLine()
			}).WaitAsync(maxWait);

			Assert.AreSequenceEqual(["C", "D"], Rows);

			Assert.IsNull(await Task.Run(ConsoleIn.ReadLine).WaitAsync(maxWait));
			Assert.IsNull(await ConsoleIn.ReadLineAsync().WaitAsync(maxWait));
		}

		[TestMethod]
		public async Task Test_02_ReadCharacters()
		{
			System.Console.SetIn(new StringReader("AB"));

			Assert.AreEqual('A', await Task.Run(ConsoleIn.Peek).WaitAsync(maxWait));
			Assert.AreEqual('A', await ConsoleIn.PeekAsync().WaitAsync(maxWait));
			Assert.AreEqual('A', await Task.Run(ConsoleIn.Read).WaitAsync(maxWait));
			Assert.AreEqual('B', await ConsoleIn.ReadAsync().WaitAsync(maxWait));

			Assert.AreEqual(-1, await Task.Run(ConsoleIn.Peek).WaitAsync(maxWait));
			Assert.AreEqual(-1, await ConsoleIn.PeekAsync().WaitAsync(maxWait));
			Assert.AreEqual(-1, await Task.Run(ConsoleIn.Read).WaitAsync(maxWait));
			Assert.AreEqual(-1, await ConsoleIn.ReadAsync().WaitAsync(maxWait));
		}

		[TestMethod]
		public async Task Test_03_ReadBlocks()
		{
			char[] Buffer = new char[10];

			System.Console.SetIn(new StringReader("ABCDEFGH"));

			Assert.AreEqual(2, await Task.Run(() => ConsoleIn.Read(Buffer, 1, 2)).WaitAsync(maxWait));
			Assert.AreEqual(2, await ConsoleIn.ReadAsync(Buffer, 3, 2).WaitAsync(maxWait));
			Assert.AreEqual(2, await Task.Run(() => ConsoleIn.ReadBlock(Buffer, 5, 2)).WaitAsync(maxWait));
			Assert.AreEqual(2, await ConsoleIn.ReadBlockAsync(Buffer, 7, 3).WaitAsync(maxWait));	// Only two characters left.
			Assert.AreEqual("\0ABCDEFGH\0", new string(Buffer));

			Assert.AreEqual(0, await Task.Run(() => ConsoleIn.Read(Buffer, 0, 10)).WaitAsync(maxWait));
			Assert.AreEqual(0, await ConsoleIn.ReadAsync(Buffer, 0, 10).WaitAsync(maxWait));
			Assert.AreEqual(0, await Task.Run(() => ConsoleIn.ReadBlock(Buffer, 0, 10)).WaitAsync(maxWait));
			Assert.AreEqual(0, await ConsoleIn.ReadBlockAsync(Buffer, 0, 10).WaitAsync(maxWait));
		}

		[TestMethod]
		public async Task Test_04_ReadToEnd()
		{
			System.Console.SetIn(new StringReader("A\r\nB\r\nC"));

			Assert.AreEqual("A", await ConsoleIn.ReadLineAsync().WaitAsync(maxWait));
			Assert.AreEqual("B\r\nC", await Task.Run(ConsoleIn.ReadToEnd).WaitAsync(maxWait));
			Assert.AreEqual(string.Empty, await ConsoleIn.ReadToEndAsync().WaitAsync(maxWait));
		}

		[TestMethod]
		public async Task Test_05_InvalidArguments()
		{
			char[] Buffer = new char[10];

			await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => ConsoleIn.ReadAsync(null, 0, 0));
			await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => ConsoleIn.ReadAsync(Buffer, -1, 1));
			await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => ConsoleIn.ReadAsync(Buffer, 0, -1));
			await Assert.ThrowsExactlyAsync<ArgumentException>(() => ConsoleIn.ReadAsync(Buffer, 11, 0));
			await Assert.ThrowsExactlyAsync<ArgumentException>(() => ConsoleIn.ReadBlockAsync(Buffer, 5, 6));
		}

		/// <summary>
		/// If input cannot be read, the one who tries to read it is told so. The console continues to work.
		/// </summary>
		[TestMethod]
		public async Task Test_06_Exception()
		{
			TestReader Reader = new(() => throw new IOException());

			System.Console.SetIn(Reader);

			await Assert.ThrowsExactlyAsync<IOException>(() => ConsoleIn.ReadLineAsync().WaitAsync(maxWait));
			await Assert.ThrowsExactlyAsync<IOException>(() => ConsoleIn.ReadAsync().WaitAsync(maxWait));
			await Assert.ThrowsExactlyAsync<IOException>(() => ConsoleIn.ReadToEndAsync().WaitAsync(maxWait));

			System.Console.SetIn(new StringReader("A"));

			Assert.AreEqual("A", await ConsoleIn.ReadLineAsync().WaitAsync(maxWait));
		}

		/// <summary>
		/// Input and output is processed in the order it is requested. A question is shown before its answer is read.
		/// </summary>
		[TestMethod]
		public async Task Test_07_QuestionAndAnswer()
		{
			string? Shown = null;

			System.Console.SetIn(new TestReader(() =>
			{
				Shown = this.Output.Text;
				return "B";
			}));

			ConsoleOut.Write("A? ");
			Task<string> Answer = ConsoleIn.ReadLineAsync();
			ConsoleOut.Write("C");

			Assert.AreEqual("B", await Answer.WaitAsync(maxWait));
			Assert.AreEqual("A? ", Shown);

			await FlushAsync();
			Assert.AreEqual("A? C", this.Output.Text);
		}

		/// <summary>
		/// Calls a method when input is read.
		/// </summary>
		/// <param name="Method">Method that returns the input.</param>
		private sealed class TestReader(Func<string> Method)
			: TextReader
		{
			public override int Read() => Method()[0];
			public override string ReadLine() => Method();
			public override string ReadToEnd() => Method();
		}
	}
}
