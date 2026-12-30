using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shell;
using System.Windows.Threading;
using Waher.Content;
using Waher.Events;
using Waher.Events.Files;
using Waher.Runtime.Inventory;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Main window of an installer.
	/// </summary>
	public partial class SetupWindow : Window, INotifyPropertyChanged
	{
		private const int errorCancelled = 1223;		// Windows error code: The user did not permit the operation.
		private const double filesPercent = 95;			// Part of the progress bar used for copying files.
		private const int maxPageDelay = 1000;			// Milliseconds. If it takes longer to open a page, the user is informed.

		private readonly SetupProduct product;
		private readonly DispatcherTimer timer;
		private readonly bool isAdministrator = WindowsShell.IsUserAdministrator;
		private WindowEventSink? eventSink = null;
		private InstallationProgress? progress = null;
		private Task? initialization = null;
		private bool installing = false;
		private bool waiting = false;
		private bool colorModeSelected = false;
		private double percent = 0;
		private string operationTitle = string.Empty;
		private string resultTitle = string.Empty;
		private string resultText = string.Empty;
		private string resultLink = string.Empty;

		/// <summary>
		/// Main window of an installer.
		/// </summary>
		/// <param name="Product">Product being installed.</param>
		public SetupWindow(SetupProduct Product)
		{
			this.product = Product;
			this.LogFileName = "Installation " + DateTime.Now.ToString("yyyy-MM-dd'T'HH_mm_ss.fff") + ".xml";
			this.LogFilePath = Path.Combine(Path.GetTempPath(), this.LogFileName);
			this.ShieldIcon = this.isAdministrator ? null : WindowsShell.LoadShield();

			this.Install = new Command(this.IsIdle, this.ExecuteInstall);
			this.UpdateInstance = new Command(this.IsIdle, this.ExecuteUpdate);
			this.UninstallInstance = new Command(this.IsIdle, this.ExecuteUninstall);
			this.Quit = new Command(this.IsIdle, this.ExecuteQuit);
			this.ShowOverview = new Command(this.IsIdle, this.ExecuteShowOverview);
			this.OpenLink = new Command(null, this.ExecuteOpenLink);
			this.OpenLog = new Command(null, this.ExecuteOpenLog);

			ColorMode.Select(ColorMode.IsWindowsDark);
			this.InitializeComponent();

			this.Title = Product.DisplayName + " Setup";
			this.MinWidth = Math.Min(this.MinWidth, SystemParameters.WorkArea.Width);
			this.MinHeight = Math.Min(this.MinHeight, SystemParameters.WorkArea.Height);
			this.Width = Math.Min(this.Width, SystemParameters.WorkArea.Width);
			this.Height = Math.Min(this.Height, SystemParameters.WorkArea.Height);
			this.DataContext = this;
			this.ShowInstallations(Installation.Find(Product.Name));

			this.timer = new DispatcherTimer(TimeSpan.FromMilliseconds(100), DispatcherPriority.Background, this.Timer_Tick, this.Dispatcher);
			this.timer.Stop();
		}

		#region Properties

		/// <summary>
		/// Product being installed.
		/// </summary>
		public SetupProduct Product => this.product;

		/// <summary>
		/// Installations found on the computer.
		/// </summary>
		public ObservableCollection<Installation> Installations { get; } = [];

		/// <summary>
		/// Steps in the ongoing installation.
		/// </summary>
		public ObservableCollection<ProgressStep> Steps { get; } = [];

		/// <summary>
		/// Entries in the installation log.
		/// </summary>
		public ObservableCollection<LogEntry> LogEntries { get; } = [];

		/// <summary>
		/// Command that installs a new instance.
		/// </summary>
		public Command Install { get; }

		/// <summary>
		/// Command that updates or repairs an instance.
		/// </summary>
		public Command UpdateInstance { get; }

		/// <summary>
		/// Command that uninstalls an instance.
		/// </summary>
		public Command UninstallInstance { get; }

		/// <summary>
		/// Command that closes the application.
		/// </summary>
		public Command Quit { get; }

		/// <summary>
		/// Command that shows the installations on the computer.
		/// </summary>
		public Command ShowOverview { get; }

		/// <summary>
		/// Command that opens a link in the browser.
		/// </summary>
		public Command OpenLink { get; }

		/// <summary>
		/// Command that opens the log file.
		/// </summary>
		public Command OpenLog { get; }

		/// <summary>
		/// Name of the log file.
		/// </summary>
		public string LogFileName { get; }

		/// <summary>
		/// Full path of the log file.
		/// </summary>
		public string LogFilePath { get; }

		/// <summary>
		/// Shield shown on buttons, if Windows will ask the user for permission before the operation is performed. Null if the installer
		/// already has administrator privileges.
		/// </summary>
		public ImageSource? ShieldIcon { get; }

		/// <summary>
		/// If there is a note to show.
		/// </summary>
		public bool HasNote => !string.IsNullOrEmpty(this.product.Note);

		/// <summary>
		/// If installations have been found.
		/// </summary>
		public bool HasInstallations => this.Installations.Count > 0;

		/// <summary>
		/// If the default instance is available.
		/// </summary>
		private bool CanInstallDefault => this.Installations.All(Installation => Installation.Status == InstallationStatus.Removed);

		/// <summary>
		/// Text on the button that installs a new instance.
		/// </summary>
		public string InstallText => this.CanInstallDefault ? "Install " + this.product.DisplayName : "Install another instance";

		/// <summary>
		/// Describes the ongoing operation.
		/// </summary>
		public string OperationTitle
		{
			get => this.operationTitle;
			private set => this.SetProperty(ref this.operationTitle, value, nameof(this.OperationTitle));
		}

		/// <summary>
		/// Describes the result of the last operation.
		/// </summary>
		public string ResultTitle
		{
			get => this.resultTitle;
			private set => this.SetProperty(ref this.resultTitle, value, nameof(this.ResultTitle));
		}

		/// <summary>
		/// Explains the result of the last operation.
		/// </summary>
		public string ResultText
		{
			get => this.resultText;
			private set => this.SetProperty(ref this.resultText, value, nameof(this.ResultText));
		}

		/// <summary>
		/// Link to the instance that has been installed or updated.
		/// </summary>
		public string ResultLink
		{
			get => this.resultLink;
			private set => this.SetProperty(ref this.resultLink, value, nameof(this.ResultLink));
		}

		/// <summary>
		/// If the application is installing (or uninstalling).
		/// </summary>
		public bool Installing
		{
			get => this.installing;
			private set
			{
				this.SetProperty(ref this.installing, value, nameof(this.Installing));

				this.Cursor = value ? Cursors.AppStarting : null;
				this.Install.RaiseCanExecuteChanged();
				this.UpdateInstance.RaiseCanExecuteChanged();
				this.UninstallInstance.RaiseCanExecuteChanged();
				this.Quit.RaiseCanExecuteChanged();
				this.ShowOverview.RaiseCanExecuteChanged();
			}
		}

		/// <summary>
		/// <see cref="INotifyPropertyChanged.PropertyChanged"/>
		/// </summary>
		public event PropertyChangedEventHandler? PropertyChanged;

		private void RaisePropertyChanged(string PropertyName)
		{
			this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
		}

		private void SetProperty<T>(ref T Field, T Value, string PropertyName)
		{
			Field = Value;
			this.RaisePropertyChanged(PropertyName);
		}

		private bool IsIdle()
		{
			return !this.installing;
		}

		#endregion

		#region Window

		/// <summary>
		/// Called when the window has been created in Windows, before it is shown.
		/// </summary>
		protected override void OnSourceInitialized(EventArgs e)
		{
			base.OnSourceInitialized(e);

			this.ShowColorMode();
			HwndSource.FromHwnd(new WindowInteropHelper(this).Handle)?.AddHook(this.WindowMessage);
		}

		/// <summary>
		/// Called when the window receives a message from Windows. The window follows the settings of Windows, until the user selects dark mode or
		/// light mode in the window.
		/// </summary>
		private IntPtr WindowMessage(IntPtr Window, int Message, IntPtr Parameter1, IntPtr Parameter2, ref bool Handled)
		{
			if (!this.colorModeSelected && WindowsShell.IsColorChange(Message, Parameter2) && ColorMode.IsWindowsDark != ColorMode.IsDark)
				this.SwitchColorMode();

			return IntPtr.Zero;
		}

		private void ColorMode_Click(object Sender, RoutedEventArgs e)
		{
			this.colorModeSelected = true;
			this.SwitchColorMode();
		}

		private void SwitchColorMode()
		{
			ColorMode.Select(!ColorMode.IsDark);
			this.ShowColorMode();
		}

		/// <summary>
		/// Updates the parts of the window that are not updated by themselves, when dark mode or light mode is selected.
		/// </summary>
		private void ShowColorMode()
		{
			string OtherMode = ColorMode.IsDark ? "Light mode" : "Dark mode";
			string Description = ColorMode.IsDark ? "Switch to light mode" : "Switch to dark mode";

			this.ColorModeIcon.Text = ColorMode.IsDark ? "\uE706" : "\uE708";
			this.ColorModeText.Text = OtherMode;
			this.ColorModeButton.ToolTip = Description;
			AutomationProperties.SetName(this.ColorModeButton, Description);

			if (WindowsShell.SetWindowFrame(this, ColorMode.IsDark, ((SolidColorBrush)this.Frame.BorderBrush).Color))
				this.Frame.BorderThickness = new Thickness(0);
		}

		private void Window_StateChanged(object Sender, EventArgs e)
		{
			bool Maximized = this.WindowState == WindowState.Maximized;

			this.Frame.Margin = Maximized ? WindowsShell.GetMaximizedMargin(this) : new Thickness(0);
			this.MaximizeButton.Content = Maximized ? "\uE923" : "\uE922";
			this.MaximizeButton.ToolTip = Maximized ? "Restore" : "Maximize";
		}

		private void Minimize_Click(object Sender, RoutedEventArgs e)
		{
			this.WindowState = WindowState.Minimized;
		}

		private void Maximize_Click(object Sender, RoutedEventArgs e)
		{
			this.WindowState = this.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
		}

		private void Close_Click(object Sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private async void Window_ContentRendered(object Sender, EventArgs e)
		{
			try
			{
				await this.Initialize();
			}
			catch (Exception ex)
			{
				await this.ShowError("The installer could not be prepared", ex.Message);
			}
		}

		private async void Window_Closing(object Sender, CancelEventArgs e)
		{
			if (this.installing)
			{
				e.Cancel = true;
				await this.ShowError("Work in progress", "Wait until the ongoing operation is completed, and try again.");
			}
			else
				Log.Informational("Closing application.");
		}

		private void Window_Closed(object Sender, EventArgs e)
		{
			this.timer.Stop();
			Task.Run(Log.TerminateAsync).Wait(5000);	// On another thread, as this one cannot do anything else while it waits.
		}

		/// <summary>
		/// Prepares the log. This is done once the window is visible, as it takes a moment to load the libraries that are used.
		/// </summary>
		private Task Initialize()
		{
			return this.initialization ??= this.DoInitialize();
		}

		private async Task DoInitialize()
		{
			Type AppType = Application.Current.GetType();
			Installation[] Installations = [.. this.Installations];

			int?[] PortNumbers = await Task.Run(() =>
			{
				Types.Initialize(AppType.Assembly, typeof(JSON).Assembly);

				byte[] XsltBin = Runtime.IO.Resources.LoadResource(AppType.Namespace + ".EventXmlToHtml.xslt", AppType.Assembly);
				string Transform = "data:text/xsl;base64," + Convert.ToBase64String(XsltBin);

				this.eventSink = new WindowEventSink();

				Log.Register(new XmlFileEventSink("Installation Log", this.LogFilePath, Transform, int.MaxValue));
				Log.Register(this.eventSink);

				Log.Informational("Looking for existing installations...");

				foreach (Installation Installation in Installations)
				{
					string Name = string.IsNullOrEmpty(Installation.InstanceName) ? "Default installation" :
						"Installation instance \"" + Installation.InstanceName + "\"";

					if (Installation.Status == InstallationStatus.Installed)
						Log.Notice(Name + " found.");
					else
						Log.Warning(Name + " found, but it is managed by another installation tool.");
				}

				return this.GetPortNumbers(Installations);
			});

			for (int i = 0; i < Installations.Length; i++)
				Installations[i].PortNumber = PortNumbers[i];

			this.timer.Start();
		}

		private int?[] GetPortNumbers(Installation[] Installations)
		{
			return [.. Installations.Select(Installation => this.product.GetPort(Installation.GetProgramDataFolder(Installation.InstanceName)))];
		}

		/// <summary>
		/// Shows one of the views of the window.
		/// </summary>
		/// <param name="View">View to show.</param>
		private void ShowView(FrameworkElement View)
		{
			this.OverviewView.Visibility = View == this.OverviewView ? Visibility.Visible : Visibility.Collapsed;
			this.ProgressView.Visibility = View == this.ProgressView ? Visibility.Visible : Visibility.Collapsed;
			this.ResultView.Visibility = View == this.ResultView ? Visibility.Visible : Visibility.Collapsed;

			View.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(200)));
		}

		#endregion

		#region Dialogs

		/// <summary>
		/// Shows a dialog on top of the contents of the window.
		/// </summary>
		/// <param name="Dialog">Dialog to show.</param>
		/// <returns>If the user accepted the dialog.</returns>
		private async Task<bool> ShowDialog(IDialog Dialog)
		{
			IInputElement? Focused = Keyboard.FocusedElement;
			object? Previous = this.DialogContent.Content;

			this.DialogContent.Content = Dialog;
			this.DialogLayer.Visibility = Visibility.Visible;

			if (Previous is null)
				this.DialogLayer.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(140)));

			await this.Dispatcher.InvokeAsync(() => Dialog.InitialFocus.Focus(), DispatcherPriority.Input);

			bool Result = await Dialog.Result;

			this.DialogContent.Content = Previous;

			if (Previous is null)
				this.DialogLayer.Visibility = Visibility.Collapsed;

			Focused?.Focus();

			return Result;
		}

		private Task ShowError(string Heading, string Message)
		{
			return this.ShowDialog(new MessageDialog(MessageType.Error, Heading, Message, "OK", null));
		}

		/// <summary>
		/// Checks if the installer is executed using the account the user normally uses.
		/// </summary>
		/// <returns>If the operation can continue.</returns>
		private async Task<bool> CheckAccount()
		{
			if (!this.isAdministrator)
				return true;

			return await this.ShowDialog(new MessageDialog(MessageType.Question, "Is this your normal user account?",
				"You are running this application as an administrator. You should run the installation using your normal user account, as " +
				"privileges will be given to the current account.\r\n\r\nIf this is not your normal user account, press Cancel, close the " +
				"application, and start it again using your normal user account.", "Yes, continue", null));
		}

		#endregion

		#region Installations

		/// <summary>
		/// Shows installations found on the computer.
		/// </summary>
		/// <param name="Found">Installations found.</param>
		private void ShowInstallations(Installation[] Found)
		{
			foreach (Installation Installation in this.Installations)
			{
				if (!Found.Any(Item => IsSameInstance(Item, Installation)))
					Installation.Status = InstallationStatus.Removed;
			}

			foreach (Installation Installation in Found)
			{
				Installation? Existing = this.Installations.FirstOrDefault(Item => IsSameInstance(Item, Installation));

				if (Existing is null)
					this.Installations.Add(Installation);
				else
				{
					Existing.PortNumber = Installation.PortNumber;
					Existing.Status = Installation.Status;
				}
			}

			this.NoInstallations.Visibility = this.HasInstallations ? Visibility.Collapsed : Visibility.Visible;
			this.RaisePropertyChanged(nameof(this.HasInstallations));
			this.RaisePropertyChanged(nameof(this.InstallText));
		}

		private static bool IsSameInstance(Installation Installation1, Installation Installation2)
		{
			return string.Equals(Installation1.InstanceName, Installation2.InstanceName, StringComparison.OrdinalIgnoreCase);
		}

		private async Task UpdateInstallations()
		{
			Installation[] Found = await Task.Run(() =>
			{
				Installation[] Result = Installation.Find(this.product.Name);
				int?[] PortNumbers = this.GetPortNumbers(Result);

				for (int i = 0; i < Result.Length; i++)
					Result[i].PortNumber = PortNumbers[i];

				return Result;
			});

			this.ShowInstallations(Found);
		}

		#endregion

		#region Commands

		/// <summary>
		/// Performs an operation, making sure the user is informed if it fails.
		/// </summary>
		/// <param name="Operation">Operation to perform.</param>
		private async Task Try(Func<Task> Operation)
		{
			try
			{
				await this.Initialize();
				await Operation();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				await this.ShowError("The operation could not be performed", ex.Message);
			}
		}

		private Task ExecuteInstall(object? Parameter)
		{
			return this.Try(async () =>
			{
				string InstanceName = string.Empty;
				int PortNumber = await PortNumbers.FindAvailable();

				if (!await this.CheckAccount())
					return;

				if (this.CanInstallDefault && PortNumber == 80)
				{
					if (!await this.ShowDialog(new MessageDialog(MessageType.Question, "Install " + this.product.DisplayName + "?",
						this.product.DisplayName + " is installed as a Windows Service, that starts together with the computer. You access it using " +
						"your browser. Port number 80 will be used.", "Install", this.ShieldIcon)))
					{
						return;
					}
				}
				else
				{
					InstanceDialog Dialog = new(this.product, PortNumber, this.ShieldIcon);

					if (!await this.ShowDialog(Dialog))
						return;

					InstanceName = Dialog.Instance;
					PortNumber = Dialog.Port;
				}

				await this.Execute(OperationType.Install, InstanceName, PortNumber);
			});
		}

		private Task ExecuteUpdate(object? Parameter)
		{
			return this.Try(async () =>
			{
				if (Parameter is not Installation Installation || !await this.CheckAccount())
					return;

				if (!await this.ShowDialog(new MessageDialog(MessageType.Question, "Update or repair " + GetName(Installation.InstanceName) + "?",
					"The service will be stopped, and the application files will be reinstalled. The service is then started again.\r\n\r\nMake a " +
					"backup before you continue, and copy it to a secure location, outside of the program data folder of the instance.",
					"Update or repair", this.ShieldIcon)))
				{
					return;
				}

				await this.Execute(OperationType.Update, Installation.InstanceName, null);
			});
		}

		private Task ExecuteUninstall(object? Parameter)
		{
			return this.Try(async () =>
			{
				if (Parameter is not Installation Installation || !await this.CheckAccount())
					return;

				if (!await this.ShowDialog(new MessageDialog(MessageType.Warning, "Uninstall " + GetName(Installation.InstanceName) + "?",
					"This cannot be undone. All information stored in the instance will be lost, including backups held by the instance.\r\n\r\nMake " +
					"a backup before you continue, and copy it to a secure location, outside of the program data folder of the instance. Preferably, " +
					"also test the backup.", "Uninstall", this.ShieldIcon)))
				{
					return;
				}

				await this.Execute(OperationType.Uninstall, Installation.InstanceName, null);
			});
		}

		private static string GetName(string InstanceName)
		{
			return string.IsNullOrEmpty(InstanceName) ? "the default installation" : InstanceName;
		}

		private Task ExecuteShowOverview(object? Parameter)
		{
			this.ShowView(this.OverviewView);
			return Task.CompletedTask;
		}

		private Task ExecuteQuit(object? Parameter)
		{
			this.Close();
			return Task.CompletedTask;
		}

		private Task ExecuteOpenLink(object? Parameter)
		{
			return this.Try(async () =>
			{
				if (Parameter is not string Url)
					return;

				Uri Page = new(Url);

				if (Page.IsLoopback && !await this.WaitForPage(Page))
					return;

				Log.Informational("Opening " + Page.AbsoluteUri);

				try
				{
					Process.Start(new ProcessStartInfo(Page.AbsoluteUri)
					{
						UseShellExecute = true
					});
				}
				catch (Win32Exception ex)
				{
					Log.Exception(ex);
					await this.ShowError("The page could not be opened", "Open the following address in your browser: " + Url);
				}
			});
		}

		/// <summary>
		/// Waits until a page of an instance can be opened, as it takes some time for a service to start. The user is informed, and can cancel.
		/// </summary>
		/// <param name="Page">URL of the page.</param>
		/// <returns>If the page can be opened. False if the user cancelled, or if the installer is already waiting for a page.</returns>
		private async Task<bool> WaitForPage(Uri Page)
		{
			if (this.waiting)
				return false;

			using CancellationTokenSource Cancellation = new();

			this.waiting = true;
			try
			{
				Task<string?> Check = WebPages.Check(Page, Cancellation.Token);

				if (await Task.WhenAny(Check, Task.Delay(maxPageDelay)) == Check && await Check is null)
					return true;

				return await this.ShowDialog(new WaitDialog(this.product.DisplayName, Page, Check, Cancellation));
			}
			finally
			{
				this.waiting = false;
			}
		}

		private Task ExecuteOpenLog(object? Parameter)
		{
			return this.Try(() =>
			{
				Process.Start("notepad.exe", "\"" + this.LogFilePath + "\"");
				return Task.CompletedTask;
			});
		}

		#endregion

		#region Operations

		private enum OperationType
		{
			Install,
			Update,
			Uninstall
		}

		/// <summary>
		/// Performs an operation, and shows its progress and result.
		/// </summary>
		/// <param name="Type">Type of operation.</param>
		/// <param name="InstanceName">Name of the instance. Empty for the default instance.</param>
		/// <param name="PortNumber">Port number, for new installations.</param>
		private async Task Execute(OperationType Type, string InstanceName, int? PortNumber)
		{
			InstallationProgress Progress = new(this.product.InstallationEvent);
			string Name = string.IsNullOrEmpty(InstanceName) ? this.product.DisplayName : this.product.DisplayName + " (" + InstanceName + ")";
			bool Errors;

			PortNumbers.Clear();

			this.OperationTitle = Type switch
			{
				OperationType.Install => "Installing " + Name,
				OperationType.Update => "Updating " + Name,
				_ => "Uninstalling " + Name
			};

			this.percent = 0;
			this.Steps.Clear();
			this.progress = Progress;
			this.Installing = true;
			this.ShowView(this.ProgressView);
			this.ShowProgress();

			try
			{
				if (this.isAdministrator)
					Errors = await this.ExecuteInProcess(Type, InstanceName, PortNumber, Progress);
				else
					Errors = await this.ExecuteElevated(Type, InstanceName, PortNumber, Progress);

				LogResult(Type, Errors, Progress);

				await this.UpdateInstallations();
			}
			catch (Win32Exception ex) when (ex.NativeErrorCode == errorCancelled)
			{
				Log.Warning("The user did not permit the operation.");

				this.StopProgress();
				this.ShowResult("Nothing has been changed", "Windows needs your permission before the installer can make changes to this computer. You " +
					"can try again when you are ready.", "\uE711", "InformationBrush", string.Empty, false, false);
				return;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				Errors = true;
			}

			this.StopProgress();

			int? InstancePort = PortNumber ?? this.Installations.FirstOrDefault(Item => string.Equals(Item.InstanceName, InstanceName,
				StringComparison.OrdinalIgnoreCase))?.PortNumber;
			string Link = Type == OperationType.Uninstall || !InstancePort.HasValue ? string.Empty : Installation.GetMainPage(InstancePort.Value);

			if (Errors)
			{
				this.ShowResult(Type == OperationType.Uninstall ? "The uninstallation was not completed" : "The installation was not completed",
					"There were errors. The installation log shows what happened.", "\uE711", "ErrorBrush", string.Empty, true, false);
			}
			else
			{
				switch (Type)
				{
					case OperationType.Install:
						this.ShowResult(Name + " has been installed", "The service has been started. The next step is to configure it, which you do in your browser.",
							"\uE73E", "SuccessBrush", Link, false, true);
						break;

					case OperationType.Update:
						this.ShowResult(Name + " has been updated", "The application files have been reinstalled, and the service has been started again.",
							"\uE73E", "SuccessBrush", Link, false, true);
						break;

					default:
						this.ShowResult(Name + " has been uninstalled", "The service, the application files and the data of the instance have been removed.",
							"\uE73E", "SuccessBrush", Link, false, false);
						break;
				}
			}
		}

		private static void LogResult(OperationType Type, bool Errors, InstallationProgress Progress)
		{
			string Message = (Type == OperationType.Uninstall ? "Uninstallation" : "Installation") + (Errors ? " failed." : " completed.");
			KeyValuePair<string, object>[] Tags = Type == OperationType.Uninstall ? [] :
			[
				new("NrFilesCopied", Progress.NrFilesCopied),
				new("NrFilesSkipped", Progress.NrFilesSkipped),
				new("NrFilesDeleted", Progress.NrFilesDeleted)
			];

			if (Errors)
				Log.Error(Message, Tags);
			else
				Log.Notice(Message, Tags);
		}

		/// <summary>
		/// Performs an operation in this process, which already has the privileges required.
		/// </summary>
		private async Task<bool> ExecuteInProcess(OperationType Type, string InstanceName, int? PortNumber, InstallationProgress Progress)
		{
			Log.Register(Progress);
			try
			{
				return await Task.Run(() =>
				{
					if (Type == OperationType.Uninstall)
						return this.product.Uninstall(InstanceName);
					else
						return this.product.Install(InstanceName, PortNumber);
				});
			}
			finally
			{
				Log.Unregister(Progress);
			}
		}

		/// <summary>
		/// Performs an operation in a separate process, which Windows gives administrator privileges, if the user permits it.
		/// </summary>
		private async Task<bool> ExecuteElevated(OperationType Type, string InstanceName, int? PortNumber, InstallationProgress Progress)
		{
			string FileName = Environment.ProcessPath ?? throw new Exception("The file of the installer was not found.");
			string TempFileName = Path.GetTempFileName();
			string LogFileName = TempFileName + ".xml";

			try
			{
				StringBuilder Arguments = new();

				Arguments.Append(Type == OperationType.Uninstall ? "-uninst \"" : "-inst \"");
				Arguments.Append(InstanceName);
				Arguments.Append('"');

				if (PortNumber.HasValue)
				{
					Arguments.Append(" -port ");
					Arguments.Append(PortNumber.Value);
				}

				Arguments.Append(" -log \"");
				Arguments.Append(LogFileName);
				Arguments.Append('"');

				ProcessStartInfo StartInfo = new()
				{
					FileName = FileName,
					WorkingDirectory = Directory.GetCurrentDirectory(),
					Arguments = Arguments.ToString(),
					Verb = "runas", // Starts with administrator rights.
					CreateNoWindow = true,
					WindowStyle = ProcessWindowStyle.Hidden,
					UseShellExecute = true
				};

				Log.Informational("Executing operation in process with administrative privileges.",
					new KeyValuePair<string, object>("FileName", StartInfo.FileName),
					new KeyValuePair<string, object>("WorkingDirectory", StartInfo.WorkingDirectory),
					new KeyValuePair<string, object>("Arguments", StartInfo.Arguments),
					new KeyValuePair<string, object>("Verb", StartInfo.Verb));

				this.ProgressText.Text = "Waiting for your permission";
				this.ProgressDetails.Text = "Windows asks if you want to allow the installer to make changes to this computer.";

				int ExitCode = await Task.Run(async () =>
				{
					using Process P = Process.Start(StartInfo)
						?? throw new Exception("Unable to start the process.");

					Progress.Start();

					while (!P.HasExited)
					{
						Progress.ProcessLogFile(LogFileName, TempFileName);
						await Task.Delay(100);
					}

					// The last events must not be lost. The file can be held for a moment by other programs, such as virus scanners.

					for (int i = 0; i < 50 && !Progress.ProcessLogFile(LogFileName, TempFileName); i++)
						await Task.Delay(100);

					return P.ExitCode;
				});

				if (ExitCode == 0)
					return false;

				Log.Error("The process reported errors.", new KeyValuePair<string, object>("ExitCode", ExitCode));

				return true;
			}
			finally
			{
				DeleteTempFile(TempFileName);
				DeleteTempFile(LogFileName);
			}
		}

		private static void DeleteTempFile(string FileName)
		{
			try
			{
				File.Delete(FileName);
			}
			catch (Exception)
			{
				// The file is in a folder for temporary files, and does no harm.
			}
		}

		#endregion

		#region Progress and result

		private void Timer_Tick(object? Sender, EventArgs e)
		{
			LogEntry? Last = null;

			while (this.eventSink?.TryGetNext(out LogEntry? Entry) ?? false)
			{
				this.LogEntries.Add(Entry);
				Last = Entry;
			}

			if (Last is not null && this.LogPanel.IsVisible)
				this.LogList.ScrollIntoView(Last);

			if (this.installing)
				this.ShowProgress();
		}

		private void ShowProgress()
		{
			InstallationProgress? Progress = this.progress;
			if (Progress is null)
				return;

			while (Progress.TryGetNextStep(out ProgressStep? Step))
			{
				this.Steps.Add(Step);

				if (this.percent >= filesPercent)
					this.percent = Math.Min(this.percent + 1, 99);
			}

			int NrFiles = Progress.NrFilesCopied + Progress.NrFilesSkipped;

			this.percent = Math.Max(this.percent, Math.Min(NrFiles, this.product.NrFilesExpected) * filesPercent / this.product.NrFilesExpected);

			if (this.Steps.LastOrDefault(Step => Step.State == ProgressStepState.Running) is ProgressStep Running)
			{
				this.ProgressText.Text = Running.Description;
				this.ProgressDetails.Text = string.Empty;
			}

			if (NrFiles > 0)
				this.ProgressDetails.Text = NrFiles.ToString() + (NrFiles == 1 ? " file" : " files");

			bool Indeterminate = NrFiles == 0;

			this.Progress.IsIndeterminate = Indeterminate;
			this.ProgressPercent.Text = Indeterminate ? string.Empty : ((int)this.percent).ToString() + " %";
			this.TaskbarInfo.ProgressState = Indeterminate ? TaskbarItemProgressState.Indeterminate : TaskbarItemProgressState.Normal;
			this.TaskbarInfo.ProgressValue = this.percent / 100;

			if (!Indeterminate)
				this.Progress.BeginAnimation(ProgressBar.ValueProperty, new DoubleAnimation(this.percent, TimeSpan.FromMilliseconds(250)));
		}

		private void StopProgress()
		{
			this.progress = null;
			this.Progress.IsIndeterminate = false;
			this.Progress.BeginAnimation(ProgressBar.ValueProperty, null);
			this.TaskbarInfo.ProgressState = TaskbarItemProgressState.None;
			this.Installing = false;
		}

		/// <summary>
		/// Shows the result of an operation.
		/// </summary>
		/// <param name="Title">Describes the result.</param>
		/// <param name="Text">Explains the result.</param>
		/// <param name="Icon">Icon representing the result.</param>
		/// <param name="BrushKey">Color representing the result.</param>
		/// <param name="Link">Optional link to the instance.</param>
		/// <param name="Errors">If there were errors.</param>
		/// <param name="Introduce">If the introduction to the product is to be shown, if there is one.</param>
		private void ShowResult(string Title, string Text, string Icon, string BrushKey, string Link, bool Errors, bool Introduce)
		{
			UIElement? Introduction = Introduce ? this.product.Introduction?.Invoke() : null;

			this.ResultTitle = Title;
			this.ResultText = Text;
			this.ResultLink = Link;
			this.ResultIcon.Text = Icon;
			this.ResultHalo.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, BrushKey);
			this.ResultCircle.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, BrushKey);
			this.ContinueButton.Visibility = string.IsNullOrEmpty(Link) ? Visibility.Collapsed : Visibility.Visible;
			this.OpenLogButton.Visibility = Errors ? Visibility.Visible : Visibility.Collapsed;
			this.ResultIntroduction.Content = Introduction;
			this.ResultIntroduction.Visibility = Introduction is null ? Visibility.Collapsed : Visibility.Visible;

			if (Errors)
				this.LogToggle.IsChecked = true;

			this.ResultView.ScrollToTop();
			this.ShowView(this.ResultView);
			this.Activate();
		}

		private void LogToggle_Changed(object Sender, RoutedEventArgs e)
		{
			this.LogPanel.Visibility = this.LogToggle.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;

			if (this.LogPanel.IsVisible && this.LogEntries.Count > 0)
				this.LogList.ScrollIntoView(this.LogEntries[this.LogEntries.Count - 1]);
		}

		private void LogList_Copy(object Sender, ExecutedRoutedEventArgs e)
		{
			Clipboard.SetText(string.Join("\r\n", this.LogEntries.Where(Entry => this.LogList.SelectedItems.Contains(Entry))));
		}

		#endregion
	}
}
