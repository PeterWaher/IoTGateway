using System;
using System.Collections.Generic;
using System.Text;
using Waher.Events;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// An entry in the installation log.
	/// </summary>
	public class LogEntry
	{
		/// <summary>
		/// An entry in the installation log.
		/// </summary>
		/// <param name="Event">Logged event.</param>
		public LogEntry(Event Event)
		{
			StringBuilder sb = new(Event.Message);

			Append(sb, "Object", Event.Object);
			Append(sb, "Actor", Event.Actor);
			Append(sb, "Module", Event.Module);
			Append(sb, "Facility", Event.Facility);

			if (Event.Tags is not null)
			{
				foreach (KeyValuePair<string, object> P in Event.Tags)
					Append(sb, P.Key, P.Value?.ToString());
			}

			this.Time = Event.Timestamp.ToLocalTime().ToString("HH:mm:ss");
			this.Type = Event.Type;
			this.Message = sb.ToString();
		}

		/// <summary>
		/// When the event was logged.
		/// </summary>
		public string Time { get; }

		/// <summary>
		/// Type of event.
		/// </summary>
		public EventType Type { get; }

		/// <summary>
		/// Message, including the properties of the event.
		/// </summary>
		public string Message { get; }

		/// <inheritdoc/>
		public override string ToString()
		{
			if (this.Type == EventType.Informational)
				return this.Time + " " + this.Message;
			else
				return this.Time + " " + this.Type.ToString() + ": " + this.Message;
		}

		private static void Append(StringBuilder sb, string Label, string? Value)
		{
			if (!string.IsNullOrEmpty(Value))
			{
				sb.Append(" (");
				sb.Append(Label);
				sb.Append(": ");
				sb.Append(Value);
				sb.Append(')');
			}
		}
	}
}
