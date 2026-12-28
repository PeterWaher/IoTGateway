using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Console;

namespace Waher.Events.Console
{
	/// <summary>
	/// Outputs events to the console standard output.
	/// </summary>
	public class ConsoleEventSink : EventSink
	{
		private const int TabWidth = 8;
		private readonly bool beep;
		private readonly bool includeStackTraces = false;
		private bool consoleWidthWorks = true;

		/// <summary>
		/// Outputs events to the console standard output.
		/// </summary>
		public ConsoleEventSink()
			: this(true, false)
		{
		}

		/// <summary>
		/// Outputs events to the console standard output.
		/// </summary>
		/// <param name="Beep">Beep if events of type <see cref="EventType.Critical"/>, <see cref="EventType.Alert"/>
		/// or <see cref="EventType.Emergency"/> are logged.</param>
		public ConsoleEventSink(bool Beep)
			: this(Beep, false)
		{
		}

		/// <summary>
		/// Outputs events to the console standard output.
		/// </summary>
		/// <param name="Beep">Beep if events of type <see cref="EventType.Critical"/>, <see cref="EventType.Alert"/>
		/// or <see cref="EventType.Emergency"/> are logged.</param>
		/// <param name="IncludeStackTraces">If Stack traces should be included in console output.</param>
		public ConsoleEventSink(bool Beep, bool IncludeStackTraces)
			: base("Console Event Sink")
		{
			this.beep = Beep;
			this.includeStackTraces = IncludeStackTraces;
		}

		/// <inheritdoc/>
		public override Task Queue(Event Event)
		{
			ConsoleColor? ForegroundColor;
			ConsoleColor? BackgroundColor;
			int Width = 80;
			StringBuilder sb = new StringBuilder();
			int i;

			if (this.consoleWidthWorks && ConsoleOut.HasConsole)
			{
				try
				{
					Width = ConsoleOut.WindowWidth;

					if (Width <= 0)
						Width = 80;
				}
				catch (Exception)
				{
					this.consoleWidthWorks = false;
				}
			}

			switch (Event.Type)
			{
				case EventType.Debug:
					ForegroundColor = ConsoleColor.White;
					BackgroundColor = ConsoleColor.DarkBlue;
					break;

				case EventType.Informational:
					ForegroundColor = ConsoleColor.Green;
					BackgroundColor = ConsoleColor.Black;
					break;

				case EventType.Notice:
					ForegroundColor = ConsoleColor.White;
					BackgroundColor = ConsoleColor.Black;
					break;

				case EventType.Warning:
					ForegroundColor = ConsoleColor.Yellow;
					BackgroundColor = ConsoleColor.Black;
					break;

				case EventType.Error:
					ForegroundColor = ConsoleColor.Red;
					BackgroundColor = ConsoleColor.Black;
					break;

				case EventType.Critical:
					ForegroundColor = ConsoleColor.White;
					BackgroundColor = ConsoleColor.DarkRed;    // As exceptions in sniffers. Red would look like an error.

					if (this.beep)
						ConsoleOut.Beep();
					break;

				case EventType.Alert:
					ForegroundColor = ConsoleColor.White;

					// In older PowerShell windows, DarkMagenta is the background color of the window itself.

					if (ConsoleOut.BackgroundColor == ConsoleColor.DarkMagenta)
						BackgroundColor = ConsoleColor.Magenta;
					else
						BackgroundColor = ConsoleColor.DarkMagenta;

					if (this.beep)
						ConsoleOut.Beep();
					break;

				case EventType.Emergency:
					ForegroundColor = ConsoleColor.DarkRed;     // Magenta is too close to the color of alerts.
					BackgroundColor = ConsoleColor.White;

					if (this.beep)
						ConsoleOut.Beep();
					break;

				default:
					ForegroundColor = null;
					BackgroundColor = null;
					break;
			}

			if (!string.IsNullOrEmpty(Event.EventId))
			{
				sb.Append(Event.EventId);
				sb.Append(": ");
			}

			if (Event.Message.IndexOf('\t') >= 0)
			{
				string[] Parts = Event.Message.Split('\t');
				bool First = true;

				foreach (string Part in Parts)
				{
					if (First)
						First = false;
					else
					{
						i = sb.ToString().Length % TabWidth;
						sb.Append(new string(' ', TabWidth - i));
					}

					sb.Append(Part);
				}
			}
			else
				sb.Append(Event.Message);

			sb.AppendLine();

			if (this.includeStackTraces && !string.IsNullOrEmpty(Event.StackTrace))
				sb.AppendLine(Event.StackTrace);

			int RowStart = sb.Length;

			sb.Append("  ");

			this.AddTag(sb, ref RowStart, Width, "Timestamp", Event.Timestamp.ToString(), true);
			this.AddTag(sb, ref RowStart, Width, "Level", Event.Level.ToString(), false);

			if (!string.IsNullOrEmpty(Event.Object))
				this.AddTag(sb, ref RowStart, Width, "Object", Event.Object, false);

			if (!string.IsNullOrEmpty(Event.Actor))
				this.AddTag(sb, ref RowStart, Width, "Actor", Event.Actor, false);

			if (!string.IsNullOrEmpty(Event.Facility))
				this.AddTag(sb, ref RowStart, Width, "Facility", Event.Facility, false);

			if (!string.IsNullOrEmpty(Event.Module))
				this.AddTag(sb, ref RowStart, Width, "Module", Event.Module, false);

			if (!(Event.Tags is null) && Event.Tags.Length > 0)
			{
				foreach (KeyValuePair<string, object> P in Event.Tags)
				{
					if (P.Value is Array A)
					{
						StringBuilder sb2 = new StringBuilder();
						bool First = true;

						foreach (object Item in A)
						{
							if (First)
								First = false;
							else
								sb2.Append(", ");

							sb2.Append(Item.ToString());
						}

						this.AddTag(sb, ref RowStart, Width, P.Key, sb2.ToString(), false);
					}
					else
						this.AddTag(sb, ref RowStart, Width, P.Key, P.Value, false);
				}
			}

			sb.AppendLine();

			ConsoleOut.Write((Output) =>
			{
				Output.WriteLine(sb.ToString());
			}, ForegroundColor, BackgroundColor);

			return Task.CompletedTask;
		}

		private void AddTag(StringBuilder sb, ref int RowStart, int Width, string Key, object Value, bool First)
		{
			string ValueStr = Value is null ? string.Empty : Value.ToString();

			int i = (sb.Length - RowStart) % Width;

			if (i + Key.Length + 1 + ValueStr.Length + (First ? 0 : 2) > Width)
			{
				sb.AppendLine();
				RowStart = sb.Length;
				sb.Append("  ");

				First = true;
			}

			if (!First)
				sb.Append(", ");

			sb.Append(Key);
			sb.Append('=');
			sb.Append(Value);
		}

	}
}
