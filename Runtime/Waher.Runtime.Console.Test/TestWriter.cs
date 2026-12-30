using System.Text;

namespace Waher.Runtime.Console.Test
{
	/// <summary>
	/// Collects what is written to the console. Like a real console, it can fail, or stand still.
	/// </summary>
	internal sealed class TestWriter : TextWriter
	{
		private readonly StringBuilder text = new();
		private readonly ManualResetEventSlim unlocked = new(true);
		private volatile bool failing = false;
		private volatile bool failingFlush = false;
		private int nrFlushes = 0;

		/// <summary>
		/// Encoding of the text.
		/// </summary>
		public override Encoding Encoding => Encoding.UTF8;

		/// <summary>
		/// If nothing can be written, for instance because the program that receives the output has ended.
		/// </summary>
		public bool Failing
		{
			get => this.failing;
			set => this.failing = value;
		}

		/// <summary>
		/// If text can be written, but not flushed.
		/// </summary>
		public bool FailingFlush
		{
			get => this.failingFlush;
			set => this.failingFlush = value;
		}

		/// <summary>
		/// If the console stands still, as when the user selects text in its window. Whoever writes to it has to wait.
		/// </summary>
		public bool Locked
		{
			get => !this.unlocked.IsSet;
			set
			{
				if (value)
					this.unlocked.Reset();
				else
					this.unlocked.Set();
			}
		}

		/// <summary>
		/// Number of times the text has been flushed.
		/// </summary>
		public int NrFlushes => this.nrFlushes;

		/// <summary>
		/// Text that has been written.
		/// </summary>
		public string Text
		{
			get
			{
				lock (this.text)
				{
					return this.text.ToString();
				}
			}
		}

		/// <summary>
		/// Rows that have been written, except empty rows.
		/// </summary>
		public string[] Rows => this.Text.Split(this.NewLine, StringSplitOptions.RemoveEmptyEntries);

		/// <summary>
		/// Makes the console work again.
		/// </summary>
		public void Restore()
		{
			this.Failing = false;
			this.FailingFlush = false;
			this.Locked = false;
		}

		/// <summary>
		/// Writes text.
		/// </summary>
		/// <param name="value">Text to write.</param>
		public override void Write(string? value)
		{
			this.unlocked.Wait();

			if (this.failing)
				throw new IOException("Unable to write to the console.");

			lock (this.text)
			{
				this.text.Append(value);
			}
		}

		/// <summary>
		/// Writes a character.
		/// </summary>
		/// <param name="value">Character to write.</param>
		public override void Write(char value)
		{
			this.Write(value.ToString());
		}

		/// <summary>
		/// Writes characters.
		/// </summary>
		/// <param name="buffer">Contains the characters to write.</param>
		/// <param name="index">Index of the first character to write.</param>
		/// <param name="count">Number of characters to write.</param>
		public override void Write(char[] buffer, int index, int count)
		{
			this.Write(new string(buffer, index, count));
		}

		/// <summary>
		/// Flushes the text.
		/// </summary>
		public override void Flush()
		{
			this.unlocked.Wait();

			if (this.failing || this.failingFlush)
				throw new IOException("Unable to flush the console.");

			this.nrFlushes++;
		}
	}
}
