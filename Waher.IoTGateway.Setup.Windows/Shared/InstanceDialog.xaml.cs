using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Lets the user enter the name and port number of a new instance.
	/// </summary>
	public partial class InstanceDialog : UserControl, IDialog
	{
		private readonly TaskCompletionSource<bool> result = new();
		private readonly SetupProduct product;

		/// <summary>
		/// Lets the user enter the name and port number of a new instance.
		/// </summary>
		/// <param name="Product">Product being installed.</param>
		/// <param name="Port">Proposed port number.</param>
		/// <param name="Shield">Optional shield, if Windows will ask for permission, when the dialog is accepted.</param>
		public InstanceDialog(SetupProduct Product, int Port, ImageSource? Shield)
		{
			this.product = Product;

			this.InitializeComponent();

			this.ProductName.Text = Product.DisplayName;
			this.Shield.Source = Shield;
			this.Shield.Visibility = Shield is null ? Visibility.Collapsed : Visibility.Visible;
			this.PortNumber.Text = Port.ToString();
		}

		/// <summary>
		/// Name of the new instance.
		/// </summary>
		public string Instance { get; private set; } = string.Empty;

		/// <summary>
		/// Port number of the new instance.
		/// </summary>
		public int Port { get; private set; }

		/// <summary>
		/// If the user accepted the dialog.
		/// </summary>
		public Task<bool> Result => this.result.Task;

		/// <summary>
		/// Control that receives the keyboard focus, when the dialog is shown.
		/// </summary>
		public Control InitialFocus => this.InstanceName;

		private async void Input_Changed(object Sender, TextChangedEventArgs e)
		{
			try
			{
				string Name = this.InstanceName.Text;
				string PortText = this.PortNumber.Text;

				this.AcceptButton.IsEnabled = false;

				string? Error = await this.CheckInput(Name, PortText);

				// Checking the port takes time. The user may have changed the input in the meantime.

				if (Name == this.InstanceName.Text && PortText == this.PortNumber.Text)
					this.ShowStatus(Error);
			}
			catch (Exception ex)
			{
				this.ShowStatus(ex.Message);
			}
		}

		/// <summary>
		/// Checks the input.
		/// </summary>
		/// <param name="Name">Name of instance.</param>
		/// <param name="PortText">Port number.</param>
		/// <returns>Error message, or null if the input is correct.</returns>
		private async Task<string?> CheckInput(string Name, string PortText)
		{
			if (string.IsNullOrEmpty(Name))
				return "Enter the name of the instance.";

			foreach (char ch in Name)
			{
				if (char.IsWhiteSpace(ch))
					return "The name cannot contain spaces.";

				if ((ch < 'a' || ch > 'z') && (ch < 'A' || ch > 'Z') && (ch < '0' || ch > '9'))
					return "Invalid character in the name: " + ch;
			}

			if (Directory.Exists(Installation.GetInstallationFolder(this.product.Name, Name)))
				return "The name conflicts with an existing installation.";

			if (!int.TryParse(PortText, out int Port) || Port <= 0 || Port > ushort.MaxValue)
				return "The port number must be an integer between 1 and 65535.";

			bool? Available = await PortNumbers.Check(Port);

			if (!Available.HasValue)
				return "Unable to check the port number. Is a network available?";

			if (!Available.Value)
				return "The port number is used by something else. Try another one.";

			this.Instance = Name;
			this.Port = Port;

			return null;
		}

		private void ShowStatus(string? Error)
		{
			bool Ok = string.IsNullOrEmpty(Error);
			bool Incomplete = string.IsNullOrEmpty(this.InstanceName.Text);
			string BrushKey = Ok ? "SuccessBrush" : Incomplete ? "MutedTextBrush" : "ErrorBrush";

			this.Message.Text = Ok ? "The name and the port number are available." : Error;
			this.Message.SetResourceReference(TextBlock.ForegroundProperty, BrushKey);
			this.MessageIcon.Text = Ok ? "\uE73E" : Incomplete ? "\uE946" : "\uE783";
			this.MessageIcon.SetResourceReference(TextBlock.ForegroundProperty, BrushKey);
			this.AcceptButton.IsEnabled = Ok;
		}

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
