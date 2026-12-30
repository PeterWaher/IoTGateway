using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Waher.Runtime.Queue;

namespace Waher.Runtime.Console.Worker
{
	/// <summary>
	/// Abstract base class for custom writers
	/// </summary>
	public abstract class ConsoleCustomWriter : WorkItem
	{
		private readonly ConsoleColor? foregroundColor;
		private readonly ConsoleColor? backgroundColor;
		private ConsoleColor originalBackgroundColor;
		private ConsoleRowWriter rowWriter = null;

		/// <summary>
		/// Abstract base class for custom writers
		/// </summary>
		/// <param name="ForegroundColor">Optional Foreground Color to use.</param>
		/// <param name="BackgroundColor">Optional Background Color to use.</param>
		public ConsoleCustomWriter(ConsoleColor? ForegroundColor, ConsoleColor? BackgroundColor)
		{
			this.foregroundColor = ForegroundColor;
			this.backgroundColor = BackgroundColor;
		}

		/// <summary>
		/// Executes the console operation.
		/// </summary>
		/// <param name="Cancel">Cancellation token.</param>
		public override sealed async Task Execute(CancellationToken Cancel)
		{
			try
			{
				ConsoleColor FgBak = System.Console.ForegroundColor;
				ConsoleColor BgBak = System.Console.BackgroundColor;

				this.originalBackgroundColor = BgBak;

				if (this.foregroundColor.HasValue)
					System.Console.ForegroundColor = this.foregroundColor.Value;

				if (this.backgroundColor.HasValue)
					System.Console.BackgroundColor = this.backgroundColor.Value;

				await this.DoWrite();
				this.rowWriter?.WriteLastRows();

				System.Console.ForegroundColor = FgBak;
				System.Console.BackgroundColor = BgBak;

				ConsoleWorker.Written();
			}
			catch (Exception ex)
			{
				ConsoleWorker.LogFailure(ex);
			}
		}

		/// <summary>
		/// Method that does the actual custom writing.
		/// </summary>
		protected abstract Task DoWrite();

		/// <summary>
		/// Gets the text writer to use for custom writing. If a background color is used, the writer fills the rows of the text
		/// with it, to the right edge of the console. Empty rows at the end of the text are not filled.
		/// </summary>
		/// <param name="Output">Console output.</param>
		/// <returns>Text writer.</returns>
		protected TextWriter GetWriter(TextWriter Output)
		{
			if (!this.backgroundColor.HasValue || !ConsoleOut.HasConsole)
				return Output;

			this.rowWriter = new ConsoleRowWriter(Output, this.backgroundColor.Value, this.originalBackgroundColor);

			return this.rowWriter;
		}
	}
}
