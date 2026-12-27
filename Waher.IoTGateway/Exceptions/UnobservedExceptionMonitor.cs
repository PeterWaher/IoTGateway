using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;

namespace Waher.IoTGateway.Exceptions
{
	/// <summary>
	/// Monitors unobserved task exceptions, and alerts the operator. The first exception of a kind generates an alert. If more exceptions of
	/// the same kind follow, they are counted, and reported in one alert per hour. Exceptions are of the same kind if they have the same type,
	/// and were thrown from the same place in the code.
	/// </summary>
	public class UnobservedExceptionMonitor
	{
		private const int maxReported = 1000;
		private const int maxKinds = 10;

		private static readonly TimeSpan period = TimeSpan.FromHours(1);
		private static readonly char[] crlf = new char[] { '\r', '\n' };
		private static Timer timer = null;

		private readonly Dictionary<string, ExceptionKind> kinds = new Dictionary<string, ExceptionKind>();
		private readonly object synchObj = new object();
		private ExceptionKind otherKinds = null;
		private Exception[] reported = new Exception[maxReported];
		private Exception[] processed = new Exception[maxReported];
		private int nrReported = 0;
		private int nrNotExamined = 0;

		/// <summary>
		/// Monitors unobserved task exceptions, and alerts the operator. The first exception of a kind generates an alert. If more exceptions of
		/// the same kind follow, they are counted, and reported in one alert per hour. Exceptions are of the same kind if they have the same
		/// type, and were thrown from the same place in the code.
		/// </summary>
		public UnobservedExceptionMonitor()
		{
		}

		/// <summary>
		/// Starts monitoring unobserved task exceptions in the current process.
		/// </summary>
		public static void Start()
		{
			UnobservedExceptionMonitor Monitor = new UnobservedExceptionMonitor();

			timer = new Timer((_) =>
			{
				try
				{
					Monitor.Process(DateTime.UtcNow);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
				finally
				{
					timer.Change(1000, Timeout.Infinite);
				}
			}, null, Timeout.Infinite, Timeout.Infinite);

			timer.Change(1000, Timeout.Infinite);

			TaskScheduler.UnobservedTaskException += (Sender, e) =>
			{
				e.SetObserved();
				Monitor.Report(e.Exception);
			};
		}

		/// <summary>
		/// Reports an unobserved exception. Unobserved exceptions are found by the finalizer thread, which must not be blocked: Other threads
		/// may wait for it, while holding a lock. The exception is therefore only stored, without allocating memory. It is processed by
		/// another thread, that calls <see cref="Process(DateTime)"/>.
		/// </summary>
		/// <param name="Exception">Unobserved exception.</param>
		public void Report(Exception Exception)
		{
			lock (this.synchObj)
			{
				if (this.nrReported < maxReported)
					this.reported[this.nrReported++] = Exception;
				else
					this.nrNotExamined++;
			}
		}

		/// <summary>
		/// Processes reported exceptions, and logs alerts. The method should be called once a second.
		/// </summary>
		/// <param name="Now">Current time (UTC).</param>
		public void Process(DateTime Now)
		{
			Exception[] Exceptions;
			int i, c;

			lock (this.synchObj)	// No memory is allocated here, since the finalizer thread can be waiting.
			{
				Exceptions = this.reported;
				this.reported = this.processed;
				this.processed = Exceptions;

				c = this.nrReported;
				this.nrReported = 0;
			}

			this.EndPeriods(Now);

			for (i = 0; i < c; i++)
			{
				this.Examine(Exceptions[i], Now);
				Exceptions[i] = null;
			}
		}

		private void Examine(Exception Exception, DateTime Now)
		{
			Exception = Log.UnnestException(Exception);

			string StackTrace = Log.CleanStackTrace(Exception.StackTrace);
			if (string.IsNullOrEmpty(StackTrace))
				StackTrace = Exception.StackTrace;	// Only contains rows from system libraries.

			string Key = Exception.GetType().FullName + "\n" + GetPlace(StackTrace);

			if (!this.kinds.TryGetValue(Key, out ExceptionKind Kind))
			{
				if (this.kinds.Count < maxKinds)
				{
					this.kinds[Key] = new ExceptionKind(Now);
					this.LogAlert("Unobserved Task Exception", string.Empty, Exception.Message, StackTrace,
						"If more exceptions of the same kind occur during the next hour, they are counted, and reported in one alert.");

					return;
				}
				else if (this.otherKinds is null)
				{
					this.otherKinds = new ExceptionKind(Now);
					this.LogAlert("Unobserved Task Exception", string.Empty, Exception.Message, StackTrace,
						"More than " + maxKinds.ToString() + " kinds of exceptions have occurred during the last hour. If more exceptions of new " +
						"kinds occur during the next hour, they are counted together, and reported in one alert.");

					return;
				}
				else
					Kind = this.otherKinds;
			}

			if (Kind.Count++ == 0)
				Kind.First = Now;

			Kind.Last = Now;
			Kind.Message = Exception.Message;
			Kind.StackTrace = StackTrace;
		}

		/// <summary>
		/// Gets the first row of a stack trace that is not from a system library, or if there is none, the first row.
		/// </summary>
		private static string GetPlace(string StackTrace)
		{
			if (string.IsNullOrEmpty(StackTrace))
				return string.Empty;	// Exception has not been thrown.

			string[] Rows = StackTrace.Split(crlf, StringSplitOptions.RemoveEmptyEntries);

			foreach (string Row in Rows)
			{
				if (!Row.StartsWith("   at System.") && !Row.StartsWith("   at Microsoft.") && !Row.StartsWith("--- "))
					return Row;
			}

			return Rows[0];
		}

		private void EndPeriods(DateTime Now)
		{
			List<string> Forgotten = null;

			foreach (KeyValuePair<string, ExceptionKind> P in this.kinds)
			{
				if (this.IsForgotten(P.Value, Now, "More exceptions of the same kind have occurred. Latest exception:"))
				{
					Forgotten ??= new List<string>();
					Forgotten.Add(P.Key);
				}
			}

			if (!(Forgotten is null))
			{
				foreach (string Key in Forgotten)
					this.kinds.Remove(Key);
			}

			if (!(this.otherKinds is null) &&
				this.IsForgotten(this.otherKinds, Now, "More exceptions of new kinds have occurred. Latest exception:"))
			{
				this.otherKinds = null;
			}
		}

		/// <summary>
		/// Checks if the period of a kind of exceptions has ended. If exceptions have been counted during the period, they are reported, and a
		/// new period starts. If not, the kind is forgotten, and the next exception of the kind generates an alert.
		/// </summary>
		private bool IsForgotten(ExceptionKind Kind, DateTime Now, string Introduction)
		{
			if (Now < Kind.PeriodEnd)
				return false;

			if (Kind.Count == 0)
				return true;

			int Count = Kind.Count;

			Kind.Count = 0;
			Kind.PeriodEnd = Now + period;

			this.LogAlert("Unobserved Task Exceptions", Introduction, Kind.Message, Kind.StackTrace, string.Empty,
				new KeyValuePair<string, object>("Count", Count),
				new KeyValuePair<string, object>("First", ToString(Kind.First)),
				new KeyValuePair<string, object>("Last", ToString(Kind.Last)));

			return false;
		}

		private static string ToString(DateTime Timestamp)
		{
			return Timestamp.ToShortDateString() + ", " + Timestamp.ToLongTimeString() + " (UTC)";
		}

		private void LogAlert(string Title, string Introduction, string Message, string StackTrace, string Conclusion,
			params KeyValuePair<string, object>[] Tags)
		{
			StringBuilder Markdown = new StringBuilder();

			Markdown.AppendLine(Title);
			Markdown.AppendLine("============================");
			Markdown.AppendLine();

			if (!string.IsNullOrEmpty(Introduction))
			{
				Markdown.AppendLine(Introduction);
				Markdown.AppendLine();
			}

			Markdown.AppendLine(Message);

			if (!string.IsNullOrEmpty(StackTrace))
			{
				Markdown.AppendLine();
				Markdown.AppendLine("```");
				Markdown.AppendLine(StackTrace.TrimEnd());
				Markdown.AppendLine("```");
			}

			if (!string.IsNullOrEmpty(Conclusion))
			{
				Markdown.AppendLine();
				Markdown.AppendLine(Conclusion);
			}

			int NrNotExamined;

			lock (this.synchObj)
			{
				NrNotExamined = this.nrNotExamined;
				this.nrNotExamined = 0;
			}

			if (NrNotExamined > 0)
			{
				Array.Resize(ref Tags, Tags.Length + 1);
				Tags[^1] = new KeyValuePair<string, object>("Not examined", NrNotExamined);
			}

			Log.Alert(Markdown.ToString(), Tags);
		}

		private class ExceptionKind
		{
			public DateTime PeriodEnd;
			public DateTime First;
			public DateTime Last;
			public string Message;
			public string StackTrace;
			public int Count = 0;

			public ExceptionKind(DateTime Now)
			{
				this.PeriodEnd = Now + period;
			}
		}
	}
}
