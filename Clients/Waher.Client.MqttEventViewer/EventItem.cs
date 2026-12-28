using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Media;
using Waher.Events;

namespace Waher.Client.MqttEventViewer
{
	/// <summary>
	/// Represents one item in a event log.
	/// </summary>
	public class EventItem : INotifyPropertyChanged
	{
		// Yellow text needs this red or a darker one, but darker ones look like critical events.
		private static readonly Brush errorBackground = CreateBrush(228, 0, 0);

		private readonly Event e;
		private readonly string message;
		private readonly Brush foreground;
		private readonly Brush background;
		private bool selected = false;

		/// <summary>
		/// Represents one item in a event log.
		/// </summary>
		/// <param name="Event">Event</param>
		public EventItem(Event Event)
			: base()
		{
			this.e = Event;

			switch (Event.Type)
			{
				case EventType.Debug:
					this.foreground = Brushes.White;
					this.background = Brushes.DarkBlue;
					break;

				case EventType.Informational:
					this.foreground = Brushes.Black;
					this.background = Brushes.White;
					break;

				case EventType.Notice:
					this.foreground = Brushes.Black;
					this.background = Brushes.LightYellow;
					break;

				case EventType.Warning:
					this.foreground = Brushes.Black;
					this.background = Brushes.Yellow;
					break;

				case EventType.Error:
					this.foreground = Brushes.Yellow;
					this.background = errorBackground;
					break;

				case EventType.Critical:
					this.foreground = Brushes.White;
					this.background = Brushes.DarkRed;
					break;

				case EventType.Alert:
					this.foreground = Brushes.White;
					this.background = Brushes.Purple;
					break;

				case EventType.Emergency:
					this.foreground = Brushes.White;
					this.background = Brushes.Black;
					break;

				default:
					this.foreground = Brushes.Black;
					this.background = Brushes.White;
					break;
			}

			if ((Event.Tags?.Length ?? 0) == 0)
				this.message = Event.Message;
			else
			{
				StringBuilder sb = new();
				sb.Append(Event.Message);

				foreach (KeyValuePair<string, object> P in Event.Tags)
				{
					sb.AppendLine();
					sb.Append(P.Key);
					sb.Append(" = ");
					sb.Append(P.Value?.ToString() ?? string.Empty);
				}

				this.message = sb.ToString();
			}
		}

		private static SolidColorBrush CreateBrush(byte R, byte G, byte B)
		{
			SolidColorBrush Result = new(Color.FromRgb(R, G, B));
			Result.Freeze();	// Items are created by the thread that receives the events.
			return Result;
		}

		protected void Raise(EventHandler h)
		{
			if (h is not null)
			{
				try
				{
					h(this, EventArgs.Empty);
				}
				catch (Exception ex)
				{
					MessageBox.Show(MainWindow.currentInstance, ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}

		/// <summary>
		/// Event raised when the value of a property shown in the GUI has changed.
		/// </summary>
		public event PropertyChangedEventHandler PropertyChanged = null;

		/// <summary>
		/// If the node is selected.
		/// </summary>
		public bool IsSelected
		{
			get => this.selected;
			set
			{
				if (this.selected != value)
				{
					this.selected = value;
					this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.IsSelected)));

					if (this.selected)
						this.OnSelected();
					else
						this.OnDeselected();
				}
			}
		}

		/// <summary>
		/// Event raised when the node has been selected.
		/// </summary>
		public event EventHandler Selected = null;

		/// <summary>
		/// Event raised when the node has been deselected.
		/// </summary>
		public event EventHandler Deselected = null;

		/// <summary>
		/// Raises the <see cref="Selected"/> event.
		/// </summary>
		protected virtual void OnSelected()
		{
			this.Raise(this.Selected);
		}

		/// <summary>
		/// Raises the <see cref="Deselected"/> event.
		/// </summary>
		protected virtual void OnDeselected()
		{
			this.Raise(this.Deselected);
		}

		/// <summary>
		/// Foreground brush
		/// </summary>
		public Brush Foreground => this.foreground;

		/// <summary>
		/// Background brush
		/// </summary>
		public Brush Background => this.background;

		/// <summary>
		/// Timestamp of event.
		/// </summary>
		public DateTime Timestamp { get { return this.e.Timestamp; } }

		/// <summary>
		/// Type of event.
		/// </summary>
		public EventType Type { get { return this.e.Type; } }

		/// <summary>
		/// Event Level.
		/// </summary>
		public EventLevel Level { get { return this.e.Level; } }

		/// <summary>
		/// Free-text event message, followed by the event-specific information available in tags, one tag on each row.
		/// </summary>
		public string Message => this.message;

		/// <summary>
		/// Object related to the event.
		/// </summary>
		public string Object { get { return this.e.Object; } }

		/// <summary>
		/// Actor responsible for the action causing the event.
		/// </summary>
		public string Actor { get { return this.e.Actor; } }

		/// <summary>
		/// Computer-readable Event ID identifying type of even.
		/// </summary>
		public string EventId { get { return this.e.EventId; } }

		/// <summary>
		/// Facility can be either a facility in the network sense or in the system sense.
		/// </summary>
		public string Facility { get { return this.e.Facility; } }

		/// <summary>
		/// Module where the event is reported.
		/// </summary>
		public string Module { get { return this.e.Module; } }

		/// <summary>
		/// Stack Trace of event.
		/// </summary>
		public string StackTrace { get { return this.e.StackTrace; } }

		/// <summary>
		/// Variable set of tags providing event-specific information.
		/// </summary>
		public KeyValuePair<string, object>[] Tags { get { return this.e.Tags; } }

	}
}
