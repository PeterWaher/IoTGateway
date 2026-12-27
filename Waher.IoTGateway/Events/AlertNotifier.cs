using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Content.Emoji;
using Waher.Content.Markdown;
using Waher.Events;

namespace Waher.IoTGateway.Events
{
	/// <summary>
	/// Event sink that forwards events as notification messages to administrators.
	/// </summary>
	public class AlertNotifier : EventSink
	{
		// Beginning of control characters, as encoded by Log.EncodeControlCharacters. In Markdown, they would be HTML elements, and not visible.
		private static readonly Regex encodedControlCharacter = new Regex(@"<(?=(NUL|SOH|STX|ETX|EOT|ENQ|ACK|BEL|BS|VT|FF|SO|SI|DLE|DC[1-4]|NAK|SYN|ETB|CAN|EM|SUB|ESC|FS|GS|RS|US|DEL|U\+[0-9A-F]{4})>)", RegexOptions.Compiled);

		/// <summary>
		/// Event sink that forwards events as notification messages to administrators.
		/// </summary>
		/// <param name="ObjectID">Log Object ID</param>
		public AlertNotifier(string ObjectID)
			: base(ObjectID)
		{
		}

		/// <summary>
		/// Queues an event to be output.
		/// </summary>
		/// <param name="Event">Event to queue.</param>
		public override Task Queue(Event Event)
		{
			StringBuilder Markdown = new StringBuilder();

			if (!Event.Message.Contains("=======" + Environment.NewLine))
			{
				Markdown.AppendLine(Event.Type.ToString());
				Markdown.AppendLine("===============");
				Markdown.AppendLine();
			}

			Markdown.AppendLine(encodedControlCharacter.Replace(Event.Message, "\\<"));

			Markdown.AppendLine();
			Markdown.AppendLine("| Information ||");
			Markdown.AppendLine("|:------|:-----|");

			StringBuilder sb = new StringBuilder();

			sb.Append(Event.Timestamp.ToShortDateString());
			sb.Append(", ");
			sb.Append(Event.Timestamp.ToLongTimeString());

			if (Event.Timestamp.Kind == DateTimeKind.Utc)
				sb.Append(" (UTC)");

			this.AppendLabel("Timestamp", sb.ToString(), Markdown);
			this.AppendLabel("Event ID", Event.EventId, Markdown);
			this.AppendLabel("Actor", Event.Actor, Markdown);
			this.AppendLabel("Object", Event.Object, Markdown);
			this.AppendLabel("Module", Event.Module, Markdown);
			this.AppendLabel("Facility", Event.Facility, Markdown);

			if (!(Event.Tags is null) && Event.Tags.Length > 0)
			{
				foreach (KeyValuePair<string, object> P in Event.Tags)
					this.AppendLabel(P.Key, P.Value?.ToString(), Markdown);
			}

			return Gateway.SendNotification(Markdown.ToString());
		}

		private void AppendLabel(string Label, string Value, StringBuilder Markdown)
		{
			if (string.IsNullOrWhiteSpace(Value))
				return;

			bool First = true;

			Markdown.Append("| ");
			Markdown.Append(MarkdownDocument.Encode(Label));
			Markdown.Append(" | ");

			if (Value.Length > 2 && Value.StartsWith(":") && Value.EndsWith(":") &&
				EmojiUtilities.TryGetEmoji(Value[1..^1], out EmojiInfo _))
			{
				Markdown.Append(Value);
			}
			else
			{
				foreach (string Row in Value.Trim().Replace("\r\n", "\n").Replace("\r", "\n").Split('\n'))
				{
					if (First)
						First = false;
					else
						Markdown.Append("<br/>");

					Markdown.Append(MarkdownDocument.Encode(Row));
				}
			}

			Markdown.AppendLine(" |");
		}
	}
}
