using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Type of message.
	/// </summary>
	public enum MessageType
	{
		/// <summary>
		/// The user is asked to confirm an operation.
		/// </summary>
		Question,

		/// <summary>
		/// The user is warned about the consequences of an operation, and is asked to confirm it.
		/// </summary>
		Warning,

		/// <summary>
		/// The user is informed about an error.
		/// </summary>
		Error
	}

	/// <summary>
	/// Shows a message to the user, and waits for an answer.
	/// </summary>
	public partial class MessageDialog : UserControl, IDialog
	{
		private readonly TaskCompletionSource<bool> result = new();

		/// <summary>
		/// Shows a message to the user, and waits for an answer.
		/// </summary>
		/// <param name="Type">Type of message.</param>
		/// <param name="Heading">Heading</param>
		/// <param name="Message">Message</param>
		/// <param name="AcceptText">Text on the button that accepts the message.</param>
		/// <param name="Shield">Optional shield, if Windows will ask for permission, when the message is accepted.</param>
		public MessageDialog(MessageType Type, string Heading, string Message, string AcceptText, ImageSource? Shield)
		{
			this.InitializeComponent();

			this.Heading.Text = Heading;
			this.Message.Text = Message;
			this.AcceptText.Text = AcceptText;

			if (Shield is not null)
			{
				this.Shield.Source = Shield;
				this.Shield.Visibility = Visibility.Visible;
			}

			switch (Type)
			{
				case MessageType.Question:
					this.Icon.Text = "\uE897";
					this.Icon.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
					this.AcceptButton.IsDefault = true;
					this.CancelButton.IsCancel = true;
					break;

				case MessageType.Warning:
					this.Icon.Text = "\uE7BA";
					this.Icon.SetResourceReference(TextBlock.ForegroundProperty, "WarningBrush");
					this.IconTile.SetResourceReference(BackgroundProperty, "WarningTileBrush");
					this.AcceptButton.SetResourceReference(StyleProperty, "ConfirmDangerButton");
					this.CancelButton.IsDefault = true;
					this.CancelButton.IsCancel = true;
					break;

				case MessageType.Error:
					this.Icon.Text = "\uE783";
					this.Icon.SetResourceReference(TextBlock.ForegroundProperty, "ErrorBrush");
					this.IconTile.SetResourceReference(BackgroundProperty, "ErrorTileBrush");
					this.AcceptButton.IsDefault = true;
					this.AcceptButton.IsCancel = true;
					this.CancelButton.Visibility = Visibility.Collapsed;
					break;
			}
		}

		/// <summary>
		/// If the user accepted the message.
		/// </summary>
		public Task<bool> Result => this.result.Task;

		/// <summary>
		/// Control that receives the keyboard focus, when the dialog is shown.
		/// </summary>
		public Control InitialFocus => this.CancelButton.IsDefault ? this.CancelButton : this.AcceptButton;

		private void AcceptButton_Click(object Sender, RoutedEventArgs e)
		{
			this.result.TrySetResult(true);
		}

		private void CancelButton_Click(object Sender, RoutedEventArgs e)
		{
			this.result.TrySetResult(false);
		}
	}
}
