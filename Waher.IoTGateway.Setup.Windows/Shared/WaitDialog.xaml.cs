using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Waher.Events;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Informs the user that a service is starting, and waits until one of its pages can be opened.
	/// </summary>
	public partial class WaitDialog : UserControl, IDialog
	{
		private const int interval = 2000;		// Milliseconds between checks. The page the service shows while it starts uses the same interval.

		private readonly CancellationTokenSource cancellation;

		/// <summary>
		/// Informs the user that a service is starting, and waits until one of its pages can be opened.
		/// </summary>
		/// <param name="ProductName">Displayable name of the product.</param>
		/// <param name="Page">URL of the page.</param>
		/// <param name="FirstCheck">First check of the page, which has already been started.</param>
		/// <param name="Cancellation">Stops the checks. This is also done if the user presses the Cancel button.</param>
		public WaitDialog(string ProductName, Uri Page, Task<string?> FirstCheck, CancellationTokenSource Cancellation)
		{
			this.cancellation = Cancellation;

			this.InitializeComponent();

			this.Heading.Text = "Waiting for " + ProductName + " to start";
			this.Result = this.Wait(Page, FirstCheck);
		}

		/// <summary>
		/// If the page can be opened. False if the user cancelled the dialog.
		/// </summary>
		public Task<bool> Result { get; }

		/// <summary>
		/// Control that receives the keyboard focus, when the dialog is shown.
		/// </summary>
		public Control InitialFocus => this.CancelButton;

		private async Task<bool> Wait(Uri Page, Task<string?> Check)
		{
			string? LastReason = null;

			while (true)
			{
				string? Reason = await Check;

				if (this.cancellation.IsCancellationRequested)
				{
					Log.Notice("Stopped waiting for " + Page.AbsoluteUri);
					return false;
				}

				if (Reason is null)
					return true;

				if (Reason != LastReason)
				{
					Log.Informational("Waiting for " + Page.AbsoluteUri + ": " + Reason);
					LastReason = Reason;
				}

				await Task.WhenAny(Task.Delay(interval, this.cancellation.Token));		// Does not throw an exception, if it is cancelled.
				Check = WebPages.Check(Page, this.cancellation.Token);
			}
		}

		private void CancelButton_Click(object Sender, RoutedEventArgs e)
		{
			this.cancellation.Cancel();
		}
	}
}
