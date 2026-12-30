using System;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Runtime.Queue;

namespace Waher.Runtime.Console.Worker
{
	/// <summary>
	/// Processes console tasks, such as input and output, in a serialized asynchronous manner.
	/// </summary>
	public static class ConsoleWorker
	{
		private const int MaxQueueSize = 1000;
		private const int MaxDelay = 20;

		private static AsyncProcessor<WorkItem> worker = new ConsoleProcessor();
		private static volatile bool failureLogged = false;

		static ConsoleWorker()
		{
			Log.Terminating += Log_Terminating;
			AppDomain.CurrentDomain.ProcessExit += CurrentDomain_ProcessExit;
			AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		}

		private static async Task Log_Terminating(object Sender, EventArgs e)
		{
			await Terminate();
			Log.Terminating -= Log_Terminating;
		}

		private static void CurrentDomain_ProcessExit(object Sender, EventArgs e)
		{
			WaitUntilWritten();
		}

		private static void CurrentDomain_UnhandledException(object Sender, UnhandledExceptionEventArgs e)
		{
			if (e.IsTerminating)
				WaitUntilWritten();     // The last rows can explain what happened.
		}

		/// <summary>
		/// Text is written by a thread of its own. If the program ends without flushing the console, this method waits until the text
		/// has been written. It stops waiting if nothing more is being written, for instance if the console is locked by the user.
		/// </summary>
		private static void WaitUntilWritten()
		{
			try
			{
				Task Flushed = ConsoleOut.FlushAsync();
				int NrLeft = int.MaxValue;
				int Prev;

				while (!Flushed.Wait(1000))
				{
					Prev = NrLeft;
					NrLeft = worker?.QueueSize ?? 0;

					if (NrLeft >= Prev)
						break;
				}
			}
			catch (Exception)
			{
				// Ignore. The program is ending.
			}
		}

		internal static async Task Terminate()
		{
			if (!(worker is null))
			{
				await worker.DisposeAsync();
				worker = null;
			}
		}

		/// <summary>
		/// Forwards a work item for processing.
		/// </summary>
		/// <param name="Work">Item to process.</param>
		/// <returns>If item was forwarded for processing (true), or if it was discarded (false).</returns>
		public static Task<bool> Forward(WorkItem Work)
		{
			AsyncProcessor<WorkItem> Worker = worker;
			if (Worker is null)
				return Task.FromResult(false);

			Task<bool> Result = Worker.Forward(Work);

			// If a program writes faster than the console can show it, it is slowed down. Otherwise, the queue would use more and more
			// memory. It must not be blocked, however, as the console can be locked by the user.

			if (Worker.QueueSize > MaxQueueSize)
				Result.Wait(MaxDelay);

			return Result;
		}

		/// <summary>
		/// If the console worker is being terminated.
		/// </summary>
		public static bool Terminating => worker?.Terminating ?? true;

		/// <summary>
		/// If the console worker has been terminated.
		/// </summary>
		public static bool Terminated => worker?.Terminated ?? true;

		/// <summary>
		/// Is called when something has been written to the console. Other operations, such as beeps, do not count, as they can succeed
		/// when nothing can be written.
		/// </summary>
		internal static void Written()
		{
			failureLogged = false;
		}

		/// <summary>
		/// Logs a console operation that failed. If events are shown in the console, this event would also fail, and be logged, without
		/// end. Therefore, only the first failure is logged, until something has been written again.
		/// </summary>
		/// <param name="Exception">Exception that occurred.</param>
		internal static void LogFailure(Exception Exception)
		{
			if (!failureLogged)
			{
				failureLogged = true;
				Log.Exception(Exception);
			}
		}

		private class ConsoleProcessor : AsyncProcessor<WorkItem>
		{
			public ConsoleProcessor()
				: base(1, "Console Output")
			{
			}

			protected override void LogException(WorkItem Item, Exception Exception)
			{
				LogFailure(Exception);
			}
		}
	}
}
