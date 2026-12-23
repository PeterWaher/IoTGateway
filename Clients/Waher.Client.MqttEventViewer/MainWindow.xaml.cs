using Microsoft.Win32;
using System;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Waher.Events.MQTT;
using Waher.Networking.MQTT;

namespace Waher.Client.MqttEventViewer
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	[SupportedOSPlatform("windows")]
	public partial class MainWindow : Window
	{
		internal static MainWindow currentInstance = null;

		private readonly ItemFeed<EventItem> feed;
		private MqttClient mqtt = null;
		private MqttEventReceptor receptor = null;
		private string topic = string.Empty;

		public MainWindow()
		{
			currentInstance = this;
			this.InitializeComponent();

			this.feed = new ItemFeed<EventItem>(this.EventListView, (Item) => Item.Timestamp);
		}

		private void ConnectButton_Click(object Sender, RoutedEventArgs e)
		{
			try
			{
				this.Message.Content = string.Empty;

				if (!int.TryParse(this.Port.Text, out int Port))
					throw new Exception("Invalid port number.");

				this.topic = this.Topic.Text;

				this.mqtt = new MqttClient(this.Host.Text, Port, this.Tls.IsChecked.HasValue && this.Tls.IsChecked.Value,
					this.UserName.Text, this.Password.Password)
				{
					TrustServer = this.Trust.IsChecked.HasValue && this.Trust.IsChecked.Value,
				};

				this.mqtt.OnStateChanged += this.Mqtt_OnStateChanged;
				this.mqtt.OnConnectionError += this.Mqtt_OnConnectionError;
				this.mqtt.OnError += this.Mqtt_OnError;
				this.mqtt.OnSubscribed += this.Mqtt_OnSubscribed;

				this.receptor = new MqttEventReceptor(this.mqtt);
				this.receptor.OnEvent += this.Receptor_OnEvent;

				this.ConnectionState.Content = this.mqtt.State.ToString();
				this.EnableControls(false);
				this.CloseButton.IsEnabled = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void EnableControls(bool Enabled)
		{
			this.ConnectButton.IsEnabled = Enabled;
			this.Host.IsEnabled = Enabled;
			this.Port.IsEnabled = Enabled;
			this.UserName.IsEnabled = Enabled;
			this.Password.IsEnabled = Enabled;
			this.Topic.IsEnabled = Enabled;
			this.Tls.IsEnabled = Enabled;
			this.Trust.IsEnabled = Enabled;
		}

		private async Task Mqtt_OnStateChanged(object Sender, MqttState NewState)
		{
			this.UpdateStatus(Sender, () => this.ConnectionState.Content = NewState.ToString());

			if (NewState == MqttState.Connected && Sender is MqttClient Client)
			{
				try
				{
					await Client.SUBSCRIBE(this.topic);
				}
				catch (Exception ex)
				{
					this.UpdateStatus(Sender, () => this.Message.Content = ex.Message);
				}
			}
		}

		private Task Mqtt_OnError(object Sender, Exception Exception)
		{
			this.UpdateStatus(Sender, () => this.Message.Content = Exception.Message);
			return Task.CompletedTask;
		}

		private Task Mqtt_OnConnectionError(object Sender, Exception Exception)
		{
			this.UpdateStatus(Sender, () => this.Message.Content = Exception.Message);
			return Task.CompletedTask;
		}

		private Task Mqtt_OnSubscribed(object Sender, ushort PacketIdentifier)
		{
			this.UpdateStatus(Sender, () => this.Message.Content = "Subscribed to " + this.topic);
			return Task.CompletedTask;
		}

		/// <summary>
		/// Updates the status bar. The method does not wait for the GUI, as this would delay the network connection. Updates from
		/// connections that have been closed are ignored.
		/// </summary>
		/// <param name="Client">Client reporting the change.</param>
		/// <param name="Update">Method updating the status bar.</param>
		private void UpdateStatus(object Client, Action Update)
		{
			this.Dispatcher.BeginInvoke(new Action(() =>
			{
				if (Client == this.mqtt)
					Update();
			}));
		}

		private Task Receptor_OnEvent(object Sender, EventEventArgs e)
		{
			this.feed.Add(new EventItem(e.Event));
			return Task.CompletedTask;
		}

		private async void CloseButton_Click(object Sender, RoutedEventArgs e)
		{
			try
			{
				this.CloseButton.IsEnabled = false;

				await this.CloseConnection();

				this.Message.Content = string.Empty;
				this.ConnectionState.Content = MqttState.Offline.ToString();
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
			finally
			{
				this.EnableControls(true);
			}
		}

		/// <summary>
		/// Closes the current connection, if there is one. This is done on another thread, so the GUI can respond while the server
		/// is informed.
		/// </summary>
		private Task CloseConnection()
		{
			MqttEventReceptor Receptor = this.receptor;
			MqttClient Client = this.mqtt;

			this.receptor = null;
			this.mqtt = null;

			Receptor?.Dispose();

			if (Client is null)
				return Task.CompletedTask;
			else
				return Task.Run(() => Client.DisposeAsync());
		}

		internal static readonly string registryKey = Registry.CurrentUser + @"\Software\Waher Data AB\Waher.Client.MqttEventViewer";

		private void Window_Closing(object Sender, System.ComponentModel.CancelEventArgs e)
		{
			Task Closing = this.CloseConnection();
			int i;

			// A minimized or maximized window does not have the size it is given when it is restored.

			Rect Bounds = this.WindowState == WindowState.Normal ? new Rect(this.Left, this.Top, this.Width, this.Height) : this.RestoreBounds;
			WindowState State = this.WindowState == WindowState.Minimized ? WindowState.Normal : this.WindowState;

			Registry.SetValue(registryKey, "WindowLeft", (int)Bounds.Left, RegistryValueKind.DWord);
			Registry.SetValue(registryKey, "WindowTop", (int)Bounds.Top, RegistryValueKind.DWord);
			Registry.SetValue(registryKey, "WindowWidth", (int)Bounds.Width, RegistryValueKind.DWord);
			Registry.SetValue(registryKey, "WindowHeight", (int)Bounds.Height, RegistryValueKind.DWord);
			Registry.SetValue(registryKey, "WindowState", State.ToString(), RegistryValueKind.String);

			GridView GridView = (GridView)this.EventListView.View;
			for (i = 0; i < 9; i++)
				Registry.SetValue(registryKey, "Col" + i.ToString(), (int)Math.Round(GridView.Columns[i].ActualWidth), RegistryValueKind.DWord);

			Registry.SetValue(MainWindow.registryKey, "Host", this.Host.Text, RegistryValueKind.String);
			Registry.SetValue(MainWindow.registryKey, "UserName", this.UserName.Text, RegistryValueKind.String);
			Registry.SetValue(MainWindow.registryKey, "Password", this.Password.Password, RegistryValueKind.String);
			Registry.SetValue(MainWindow.registryKey, "Topic", this.Topic.Text, RegistryValueKind.String);

			if (int.TryParse(this.Port.Text, out i))
				Registry.SetValue(MainWindow.registryKey, "Port", i, RegistryValueKind.DWord);

			if (this.Tls.IsChecked.HasValue)
				Registry.SetValue(MainWindow.registryKey, "Tls", this.Tls.IsChecked.Value ? 1 : 0, RegistryValueKind.DWord);

			if (this.Trust.IsChecked.HasValue)
				Registry.SetValue(MainWindow.registryKey, "Trust", this.Trust.IsChecked.Value ? 1 : 0, RegistryValueKind.DWord);

			Task.WaitAny([Closing], 2000);
		}

		private void Window_Loaded(object Sender, RoutedEventArgs e)
		{
			object Value;

			try
			{
				Value = Registry.GetValue(registryKey, "WindowLeft", (int)this.Left);
				if (Value is not null && Value is int Left)
					this.Left = Left;

				Value = Registry.GetValue(registryKey, "WindowTop", (int)this.Top);
				if (Value is not null && Value is int Top)
					this.Top = Top;

				Value = Registry.GetValue(registryKey, "WindowWidth", (int)this.Width);
				if (Value is not null && Value is int Width)
					this.Width = Width;

				Value = Registry.GetValue(registryKey, "WindowHeight", (int)this.Height);
				if (Value is not null && Value is int Height)
					this.Height = Height;

				Value = Registry.GetValue(registryKey, "WindowState", this.WindowState.ToString());
				if (Value is not null && Value is string WindowState)
					this.WindowState = (WindowState)Enum.Parse(typeof(WindowState), WindowState);

				Value = Registry.GetValue(registryKey, "Host", string.Empty);
				if (Value is not null && Value is string Host)
					this.Host.Text = Host;

				Value = Registry.GetValue(registryKey, "UserName", string.Empty);
				if (Value is not null && Value is string UserName)
					this.UserName.Text = UserName;

				Value = Registry.GetValue(registryKey, "Password", string.Empty);
				if (Value is not null && Value is string Password)
					this.Password.Password = Password;

				Value = Registry.GetValue(registryKey, "Topic", string.Empty);
				if (Value is not null && Value is string Topic)
					this.Topic.Text = Topic;

				Value = Registry.GetValue(registryKey, "Port", 0);
				if (Value is not null && Value is int Port)
					this.Port.Text = Port.ToString();

				Value = Registry.GetValue(registryKey, "Tls", 0);
				if (Value is not null && Value is int Tls)
					this.Tls.IsChecked = Tls != 0;

				Value = Registry.GetValue(registryKey, "Trust", 0);
				if (Value is not null && Value is int Trust)
					this.Trust.IsChecked = Trust != 0;

				GridView GridView = (GridView)this.EventListView.View;
				int i;

				for (i = 0; i < 9; i++)
				{
					Value = Registry.GetValue(registryKey, "Col" + i.ToString(), GridView.Columns[i].Width);
					if (Value is not null && Value is int ColWidth)
						GridView.Columns[i].Width = ColWidth;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Unable to load values from registry.", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}
