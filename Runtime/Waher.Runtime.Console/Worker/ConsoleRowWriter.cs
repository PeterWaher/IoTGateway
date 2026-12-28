using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Runtime.Console.Worker
{
	/// <summary>
	/// Fills rows with their background color, to the right edge of the console.
	/// </summary>
	internal class ConsoleRowWriter : TextWriter
	{
		private const int TabWidth = 8;
		private const char FirstCharacterOfUnknownWidth = '\u0300';

		private static readonly bool isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
		private static readonly bool handlesEscapeSequences = HandlesEscapeSequences();

		private readonly TextWriter output;
		private readonly ConsoleColor backgroundColor;
		private readonly ConsoleColor originalBackgroundColor;
		private bool colored = true;
		private bool controlCharacters = false;
		private bool unknownWidth = false;
		private int emptyRows = 0;
		private int start = 0;
		private int length = 0;

		/// <summary>
		/// Fills rows with their background color, to the right edge of the console.
		/// </summary>
		/// <param name="Output">Console output.</param>
		/// <param name="BackgroundColor">Background color of the rows. The console already uses it.</param>
		/// <param name="OriginalBackgroundColor">Background color the console used before.</param>
		public ConsoleRowWriter(TextWriter Output, ConsoleColor BackgroundColor, ConsoleColor OriginalBackgroundColor)
			: base(Output.FormatProvider)
		{
			this.output = Output;
			this.backgroundColor = BackgroundColor;
			this.originalBackgroundColor = OriginalBackgroundColor;
			this.NewLine = Output.NewLine;
		}

		public override Encoding Encoding => this.output.Encoding;
		public override void Flush() => this.output.Flush();
		public override void Write(char value) => this.Write(new string(value, 1));
		public override void Write(char[] buffer, int index, int count) => this.Write(new string(buffer, index, count));
		public override void WriteLine(char value) => this.WriteLine(new string(value, 1));
		public override void WriteLine(char[] buffer) => this.WriteLine(new string(buffer));
		public override void WriteLine(char[] buffer, int index, int count) => this.WriteLine(new string(buffer, index, count));
		public override void WriteLine(string value) => this.Write(value + this.NewLine);

		// Asynchronous methods complete before they return, as in the text writer of the console.

		public override Task FlushAsync() => Completed(() => this.Flush());
		public override Task WriteAsync(char value) => Completed(() => this.Write(value));
		public override Task WriteAsync(string value) => Completed(() => this.Write(value));
		public override Task WriteAsync(char[] buffer, int index, int count) => Completed(() => this.Write(buffer, index, count));
		public override Task WriteLineAsync() => Completed(() => this.WriteLine());
		public override Task WriteLineAsync(char value) => Completed(() => this.WriteLine(value));
		public override Task WriteLineAsync(string value) => Completed(() => this.WriteLine(value));
		public override Task WriteLineAsync(char[] buffer, int index, int count) => Completed(() => this.WriteLine(buffer, index, count));

		private static Task Completed(Action Operation)
		{
			Operation();
			return Task.CompletedTask;
		}

		/// <summary>
		/// Writes text to the console.
		/// </summary>
		/// <param name="value">Value to be written.</param>
		public override void Write(string value)
		{
			if (string.IsNullOrEmpty(value))
				return;

			int Start = 0;
			int i;

			// The text writer of the console uses the same lock. Without it, text that other threads write directly to the console
			// could end up in the middle of a row, and be erased when the row is filled.

			lock (this.output)
			{
				bool HasText = false;

				if (this.length == 0)
					this.FindStart();

				while ((i = value.IndexOf('\n', Start)) >= 0)
				{
					int End = i;

					while (End > Start && value[End - 1] == '\r')
						End--;

					HasText |= this.WriteText(value.Substring(Start, End - Start));

					if (this.length > 0)
						this.EndRow();
					else
						this.emptyRows++;	// Filled only if text follows.

					Start = i + 1;
				}

				HasText |= this.WriteText(value.Substring(Start));

				if (HasText)
					this.WriteLastRows();
			}
		}

		/// <summary>
		/// Writes the empty rows that end the text. They separate it from what follows, and are not filled.
		/// </summary>
		public void WriteLastRows()
		{
			lock (this.output)
			{
				this.SetColor(false);

				while (this.emptyRows > 0)
				{
					this.emptyRows--;
					this.output.WriteLine();
				}
			}
		}

		/// <summary>
		/// Finds the column where the text starts. The row can begin with other text.
		/// </summary>
		private void FindStart()
		{
			try
			{
				if (isWindows)
					this.start = System.Console.CursorLeft;
			}
			catch (Exception)
			{
				// Occurs if the console has been closed.
			}
		}

		/// <summary>
		/// Writes text without line breaks.
		/// </summary>
		/// <param name="Text">Text to write.</param>
		/// <returns>If there was any text to write.</returns>
		private bool WriteText(string Text)
		{
			if (Text.Length == 0)
				return false;

			while (this.emptyRows > 0)
			{
				this.emptyRows--;
				this.EndRow();
			}

			this.SetColor(true);

			// Consoles that handle escape sequences don't color the space they skip when they receive a tab character.

			int i;

			while ((i = Text.IndexOf('\t')) >= 0)
			{
				int NrSpaces = TabWidth - (this.start + this.length + i) % TabWidth;
				Text = Text.Substring(0, i) + new string(' ', NrSpaces) + Text.Substring(i + 1);
			}

			foreach (char ch in Text)
			{
				if (char.IsControl(ch))
					this.controlCharacters = true;
				else if (ch >= FirstCharacterOfUnknownWidth)
					this.unknownWidth = true;
			}

			this.output.Write(Text);
			this.length += Text.Length;

			return true;
		}

		/// <summary>
		/// Fills the rest of the current row, and moves to the next row.
		/// </summary>
		private void EndRow()
		{
			bool ClearNextRow = false;

			this.SetColor(true);

			try
			{
				// Control characters can move the cursor, so that it isn't at the end of the text. Filling the row could erase text.

				if (!this.controlCharacters)
				{
					if (isWindows)
						this.FillRowOnWindows(out ClearNextRow);
					else
						this.FillRow();
				}
			}
			catch (Exception)
			{
				// Occurs if the window is resized at the same time. The rest of the row is not filled.
			}

			// If the console scrolls, it fills the new row with the current background color.

			this.SetColor(false);
			this.output.WriteLine();

			try
			{
				if (ClearNextRow)
					FillColumns(0, System.Console.BufferWidth, this.originalBackgroundColor);
			}
			catch (Exception)
			{
				// Occurs if the window is resized at the same time.
			}

			this.start = 0;
			this.length = 0;
			this.controlCharacters = false;
			this.unknownWidth = false;
		}

		private void SetColor(bool Colored)
		{
			if (this.colored != Colored)
			{
				System.Console.BackgroundColor = Colored ? this.backgroundColor : this.originalBackgroundColor;
				this.colored = Colored;
			}
		}

		/// <summary>
		/// Fills the rest of the current row with the current background color.
		/// </summary>
		private void FillRow()
		{
			int Width = System.Console.WindowWidth;
			bool Full = this.length > 0 && Width > 0 && this.length % Width == 0;

			// The space makes sure text is never erased: If the last column has been written, the cursor is still there.

			if (handlesEscapeSequences && !Full)
				this.output.Write(" \u001b[K");
		}

		/// <summary>
		/// Fills the rest of the current row with the background color of the text.
		/// </summary>
		/// <param name="ClearNextRow">If the next row has received the background color of the text, and needs to be cleared.</param>
		private void FillRowOnWindows(out bool ClearNextRow)
		{
			int Width = System.Console.BufferWidth;
			int Left = System.Console.CursorLeft;
			int NrCharacters = this.start + this.length;

			ClearNextRow = false;

			if (Left == 0 && this.length > 0 && 2 * NrCharacters >= Width)
			{
				// The text ends in the last column, and the console has already moved to the next row. It returns, so that the row can
				// end with a line break of its own. Otherwise, the console joins the two rows, if the window is made wider.

				int Top = System.Console.CursorTop;

				if (System.Console.BufferWidth == Width)
				{
					System.Console.SetCursorPosition(Width - 1, Top - 1);
					ClearNextRow = Top == System.Console.BufferHeight - 1;	// The console might have scrolled.
				}
			}
			else if (Left < Width - 1 || (!this.unknownWidth && NrCharacters % Width == Width - 1))
				FillColumns(Left, Width, this.backgroundColor);

			// Otherwise, the last column might contain text: Consoles that handle escape sequences don't move to the next row until
			// more text is written.
		}

		/// <summary>
		/// Fills the last columns of the current row with a color, without moving the cursor.
		/// </summary>
		/// <param name="Left">First column to fill.</param>
		/// <param name="Width">Width of the console.</param>
		/// <param name="Color">Color to use.</param>
		private static void FillColumns(int Left, int Width, ConsoleColor Color)
		{
			int Top = System.Console.CursorTop;

			// The columns are moved out of the console, which leaves empty columns with the given color behind.

			System.Console.MoveBufferArea(Left, Top, Width - Left, 1, Width, Top, ' ', ConsoleColor.Black, Color);
		}

		private static bool HandlesEscapeSequences()
		{
			string Terminal = Environment.GetEnvironmentVariable("TERM");

			return !string.IsNullOrEmpty(Terminal) && Terminal != "dumb";
		}
	}
}
