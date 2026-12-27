using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Waher.Events;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Collects logged events, so that the window can show them. Thousands of events are logged during an installation. For this reason,
	/// the window fetches them at regular intervals, instead of being updated for each one of them.
	/// </summary>
	public class WindowEventSink : EventSink
	{
		private readonly ConcurrentQueue<LogEntry> entries = new();

		/// <summary>
		/// Collects logged events, so that the window can show them.
		/// </summary>
		public WindowEventSink()
			: base("Window event sink")
		{
		}

		/// <summary>
		/// Processes an event.
		/// </summary>
		/// <param name="Event">Event that has been logged.</param>
		public override Task Queue(Event Event)
		{
			this.entries.Enqueue(new LogEntry(Event));
			return Task.CompletedTask;
		}

		/// <summary>
		/// Gets the next entry that has not been shown yet.
		/// </summary>
		/// <param name="Entry">Next entry.</param>
		/// <returns>If there was an entry.</returns>
		public bool TryGetNext([MaybeNullWhen(false)] out LogEntry Entry) => this.entries.TryDequeue(out Entry);
	}
}
