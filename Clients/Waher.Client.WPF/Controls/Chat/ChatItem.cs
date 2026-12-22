using System;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using Waher.Client.WPF.Model;
using Waher.Content.Markdown;
using Waher.Content.Markdown.Model;
using Waher.Content.Markdown.Wpf;
using Waher.Events;

namespace Waher.Client.WPF.Controls.Chat
{
	public enum ChatItemType
	{
		Received,
		Transmitted,
		Event
	}

	/// <summary>
	/// Represents one item in a chat.
	/// </summary>
	public class ChatItem : ColorableItem
	{
		private readonly ChatItemType type;
		private readonly DateTime timestamp;
		private bool lastIsTable;
		private readonly string threadId;
		private string from;
		private string fromStr;
		private DateTime lastUpdated;
		private string message;
		private object formattedMessage;
		private DateTime timer = DateTime.MinValue;
		private int refreshNr = 0;

		/// <summary>
		/// Represents one item in a chat output.
		/// </summary>
		/// <param name="Type">Type of chat record.</param>
		/// <param name="Message">Message</param>
		/// <param name="From">From where the message came.</param>
		/// <param name="ThreadId">Thread ID</param>
		/// <param name="FormattedMessage">Formatted message.</param>
		/// <param name="Data">Optional binary data.</param>
		/// <param name="ForegroundColor">Foreground Color</param>
		/// <param name="BackgroundColor">Background Color</param>
		private ChatItem(ChatItemType Type, DateTime Timestamp, string Message, string From, string ThreadId,
			Color ForegroundColor, Color BackgroundColor)
			: base(ForegroundColor, BackgroundColor)
		{
			this.type = Type;
			this.timestamp = this.lastUpdated = Timestamp;
			this.message = Message;
			this.from = From;
			this.fromStr = GetShortFrom(From);
			this.threadId = ThreadId;
		}

		public static async Task<ChatItem> CreateAsync(ChatItemType Type, DateTime Timestamp, string Message, string From, MarkdownDocument Markdown, string ThreadId,
			Color ForegroundColor, Color BackgroundColor)
		{
			ChatItem Result = new ChatItem(Type, Timestamp, Message, From, ThreadId, ForegroundColor, BackgroundColor);

			if (Markdown is null)
			{
				XamlSettings Settings = ChatView.GetXamlSettings();

				Result.formattedMessage = new TextBlock()
				{
					TextWrapping = TextWrapping.Wrap,
					Margin = new Thickness(Settings.ParagraphMarginLeft, Settings.ParagraphMarginTop, Settings.ParagraphMarginRight, Settings.ParagraphMarginBottom),
					Text = Message
				};

				Result.lastIsTable = false;
			}
			else
			{
				await Result.ParseMarkdown(Markdown);

				foreach (MarkdownElement E in Markdown)
					Result.lastIsTable = E is Content.Markdown.Model.BlockElements.Table;
			}

			return Result;
		}

		internal bool LastIsTable => this.lastIsTable;

		/// <summary>
		/// Checks if a message only contains table rows, without a header of its own, so that it continues a table
		/// sent in an earlier message.
		/// </summary>
		/// <param name="Message">Message text.</param>
		/// <param name="Markdown">Parsed message, or null if not parsed as Markdown.</param>
		/// <returns>If the message continues a table.</returns>
		internal static bool IsTableRows(string Message, MarkdownDocument Markdown)
		{
			bool HasRows = false;

			foreach (string Row in Message.Split(Content.CommonTypes.CRLF, StringSplitOptions.RemoveEmptyEntries))
			{
				string s = Row.Trim();

				if (string.IsNullOrEmpty(s))
					continue;

				if (s[0] != '|')
					return false;

				HasRows = true;
			}

			if (!HasRows)
				return false;

			if (Markdown is not null)
			{
				foreach (MarkdownElement E in Markdown)
				{
					if (E is Content.Markdown.Model.BlockElements.Table)
						return false;   // Has a header, so it starts a new table.
				}
			}

			return true;
		}

		/// <summary>
		/// Appends table rows to the message. The item is redrawn one second after the last rows arrive, so that
		/// a table sent in many messages is not parsed and drawn again for each one.
		/// </summary>
		/// <param name="Message">Table rows.</param>
		/// <param name="ChatView">Chat view showing the item.</param>
		internal void Append(string Message, ChatView ChatView)
		{
			StringBuilder sb = new StringBuilder(this.message);

			if (!this.message.EndsWith("\n"))
				sb.Append(Environment.NewLine);

			sb.Append(Message);
			if (!Message.EndsWith("\n"))
				sb.Append(Environment.NewLine);

			this.message = sb.ToString();
			this.lastUpdated = DateTime.Now;

			if (this.timer > DateTime.MinValue)
				MainWindow.Scheduler?.Remove(this.timer);

			this.timer = MainWindow.Scheduler?.Add(DateTime.Now.AddSeconds(1), this.Refresh, new object[] { ChatView, ++this.refreshNr }) ?? DateTime.MinValue;
		}

		private void Refresh(object P)
		{
			object[] P2 = (object[])P;
			ChatView ChatView = (ChatView)P2[0];
			int Nr = (int)P2[1];

			MainWindow.UpdateGui(() => this.Refresh2(ChatView, Nr));
		}

		private async Task Refresh2(ChatView ChatView, int Nr)
		{
			try
			{
				if (Nr != this.refreshNr)
					return;     // More rows have arrived. The refresh scheduled for them redraws the item.

				string s = this.message;
				MarkdownDocument Markdown = await MarkdownDocument.CreateAsync(s, ChatView.GetMarkdownSettings());

				if (Nr != this.refreshNr)
					return;

				await this.Update(s, Markdown);
				ChatView.ItemUpdated();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private async Task ParseMarkdown(MarkdownDocument Markdown)
		{
			try
			{
				if (Markdown is not null)
				{
					string XAML = await Markdown.GenerateXAML(ChatView.GetXamlSettings());
					this.formattedMessage = XamlReader.Parse(XAML);
				}
				else
					this.formattedMessage = this.Message;
			}
			catch (Exception)
			{
				this.formattedMessage = this.Message;
			}
		}

		/// <summary>
		/// Updates the message. The row showing the item is updated also. Has to be called from the GUI thread.
		/// </summary>
		/// <param name="Message">New message.</param>
		/// <param name="Markdown">Parsed message, or null if not parsed as Markdown.</param>
		public async Task Update(string Message, MarkdownDocument Markdown)
		{
			this.message = Message;
			this.lastUpdated = DateTime.Now;

			await this.ParseMarkdown(Markdown);

			this.RaisePropertyChanged(nameof(this.Message), nameof(this.FormattedMessage));
		}

		/// <summary>
		/// Timestamp of item.
		/// </summary>
		public DateTime Timestamp => this.timestamp;

		/// <summary>
		/// Timestamp when item was last updated.
		/// </summary>
		public DateTime LastUpdated => this.lastUpdated;

		/// <summary>
		/// Chat item type.
		/// </summary>
		public ChatItemType Type => this.type;

		/// <summary>
		/// Who sent the message.
		/// </summary>
		public string From
		{
			get => this.from;
			set
			{
				this.from = value;
				this.fromStr = GetShortFrom(value);
				this.RaisePropertyChanged(nameof(this.From), nameof(this.FromStr));
			}
		}

		/// <summary>
		/// Thread ID
		/// </summary>
		public string ThreadId => this.threadId;

		/// <summary>
		/// Nick-name of sender.
		/// </summary>
		public string FromStr => this.fromStr;

		internal static string GetShortFrom(string From)
		{
			if (From is null)
				return string.Empty;

			int i = From.IndexOfAny(Content.CommonTypes.CRLF);
			if (i >= 0)
			{
				StringBuilder sb = new StringBuilder();
				bool First = true;

				foreach (string Row in From.Split(Content.CommonTypes.CRLF, StringSplitOptions.RemoveEmptyEntries))
				{
					if (First)
						First = false;
					else
						sb.AppendLine();

					sb.Append(GetShortFrom(Row));
				}

				return sb.ToString();
			}
			else
			{
				i = From.IndexOf('/');
				if (i < 0)
					return From;

				return From.Substring(i + 1);
			}
		}

		/// <summary>
		/// Resource-name of who sent the message.
		/// </summary>
		public string FromResource
		{
			get
			{
				int i = this.from?.IndexOf('/') ?? -1;
				if (i < 0)
					return string.Empty;
				else
					return this.from.Substring(i + 1);
			}
		}

		/// <summary>
		/// Time of day of reception, as a string.
		/// </summary>
		public string Received
		{
			get
			{
				if (this.type == ChatItemType.Received || this.type == ChatItemType.Event)
					return this.timestamp.ToLongTimeString();
				else
					return string.Empty;
			}
		}

		/// <summary>
		/// Time of day of transmission, as a string.
		/// </summary>
		public string Sent
		{
			get
			{
				if (this.type == ChatItemType.Transmitted)
					return this.timestamp.ToLongTimeString();
				else
					return string.Empty;
			}
		}

		/// <summary>
		/// Message
		/// </summary>
		public string Message => this.message;

		/// <summary>
		/// Formatted Message
		/// </summary>
		public object FormattedMessage => this.formattedMessage;

	}
}
