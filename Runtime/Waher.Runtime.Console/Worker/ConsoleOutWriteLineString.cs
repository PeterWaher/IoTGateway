using System.Threading;
using System.Threading.Tasks;
using Waher.Runtime.Queue;

namespace Waher.Runtime.Console.Worker
{
	/// <summary>
	/// Writes a string to the console, appending a newline at the end.
	/// </summary>
	public class ConsoleOutWriteLineString : WorkItem
	{
		private readonly string value;

		/// <summary>
		/// Writes a string to the console, appending a newline at the end.
		/// </summary>
		/// <param name="Value">Value to write.</param>
		public ConsoleOutWriteLineString(string Value)
		{
			this.value = Value;
		}

		/// <summary>
		/// Executes the console operation.
		/// </summary>
		/// <param name="Cancel">Cancellation token.</param>
		public override Task Execute(CancellationToken Cancel)
		{
			System.Console.Out.WriteLine(this.value);
			ConsoleWorker.Written();
			return Task.CompletedTask;
		}
	}
}
