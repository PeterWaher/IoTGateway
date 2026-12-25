using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Waher.Client.WPF.Model;
using Waher.Events;
using Waher.Networking.XMPP;
using Waher.Networking.XMPP.P2P.SOCKS5;
using Waher.Networking.XMPP.RDP;

namespace Waher.Client.WPF.Controls
{
	/// <summary>
	/// Interaction logic for RemoteDesktopView.xaml
	/// </summary>
	[SupportedOSPlatform("windows")]
	public partial class RemoteDesktopView : UserControl, ITabView
	{
		private const int unassignedKey = 0xe8;     // Virtual key code Windows does not use for any key.

		private static readonly int[] menuKeys =    // Keys that open a menu, if pressed and released alone.
		[
			KeyInterop.VirtualKeyFromKey(Key.LeftAlt),
			KeyInterop.VirtualKeyFromKey(Key.RightAlt),
			KeyInterop.VirtualKeyFromKey(Key.LWin),
			KeyInterop.VirtualKeyFromKey(Key.RWin)
		];

		private readonly LinkedList<(Pending, int, int)> queue = new();
		private readonly HashSet<int> pressedKeys = [];
		private readonly XmppContact node;
		private readonly XmppClient client;
		private readonly RemoteDesktopClient rdpClient;
		private readonly object synchObj = new();
		private readonly object decodeObj = new();
		private RemoteDesktopSession session;
		private Pending[,] pendingTiles = null;
		private WriteableBitmap desktop = null;
		private DateTime updateScreenTimer;
		private ModifierKeys heldModifiers = ModifierKeys.None;
		private int columns;
		private int rows;
		private bool disposeRdpClient;

		private class Pending
		{
			public string Base64;
			public byte[] Bin;

			public Pending(string Base64)
			{
				this.Base64 = Base64;
			}

			public Pending(byte[] Bin)
			{
				this.Bin = Bin;
			}
		}

		private class DecodedTile
		{
			public Int32Rect Rect;
			public byte[] Pixels;
			public int Stride;
			public int X;
			public int Y;
		}

		public RemoteDesktopView(XmppContact Node, XmppClient Client, RemoteDesktopClient RdpClient, bool DisposeRdpClient)
		{
			this.node = Node;
			this.client = Client;
			this.rdpClient = RdpClient;
			this.disposeRdpClient = DisposeRdpClient;

			this.InitializeComponent();

			this.Focusable = true;
			this.IsTabStop = true;  // Otherwise, the tab header takes the focus when the tab is selected.
			Keyboard.Focus(this);
		}

		public RemoteDesktopSession Session
		{
			get => this.session;
			internal set
			{
				if (this.session is not null)
				{
					this.session.StateChanged -= this.Session_StateChanged;
					this.session.TileUpdated -= this.Session_TileUpdated;
					this.session.ScanComplete -= this.Session_ScanComplete;
				}

				this.session = value;

				this.session.StateChanged += this.Session_StateChanged;
				this.session.TileUpdated += this.Session_TileUpdated;
				this.session.ScanComplete += this.Session_ScanComplete;

				this.CheckStarted();    // The session may have started before the event handlers were registered.
			}
		}

		/// <summary>
		/// If the remote computer can receive input. When the session has ended, keys are left to the client, for example to close the tab.
		/// </summary>
		private bool IsSessionActive => this.session?.State is RemoteDesktopSessionState.Starting or RemoteDesktopSessionState.Started;

		private Task Session_StateChanged(object Sender, EventArgs e)
		{
			this.CheckStarted();
			return Task.CompletedTask;
		}

		private void CheckStarted()
		{
			if (this.session.State != RemoteDesktopSessionState.Started)
				return;

			lock (this.synchObj)
			{
				if (this.pendingTiles is not null)
					return;

				int ScreenWidth = this.session.Width;
				int ScreenHeight = this.session.Height;
				this.columns = (ScreenWidth + this.session.TileSize - 1) / this.session.TileSize;
				this.rows = (ScreenHeight + this.session.TileSize - 1) / this.session.TileSize;
				this.pendingTiles = new Pending[this.rows, this.columns];

				foreach ((Pending Tile, int X, int Y) in this.queue)
					this.pendingTiles[Y, X] = Tile;

				this.queue.Clear();
			}
		}

		private void Session_TileUpdated(object Sender, TileEventArgs e)
		{
			lock (this.synchObj)
			{
				if (this.pendingTiles is null)
					this.queue.AddLast((new Pending(e.TileBase64), e.X, e.Y));
				else
					this.pendingTiles[e.Y, e.X] = new Pending(e.TileBase64);

				if (this.updateScreenTimer == DateTime.MinValue)
					this.updateScreenTimer = MainWindow.Scheduler?.Add(DateTime.Now.AddMilliseconds(250), this.UpdateScreen, null) ?? DateTime.MinValue;
			}
		}

		private Task Session_ScanComplete(object Sender, EventArgs e)
		{
			this.UpdateScreen(null);
			return Task.CompletedTask;
		}

		private byte[] buffer;
		private byte[] block;
		private int blockState = 0;
		private int blockLen = 0;
		private int blockLeft = 0;
		private int blockPos = 0;
		private int state = 0;
		private byte command = 0;
		private int len = 0;
		private int left = 0;
		private int pos = 0;
		private int x = 0;
		private int y = 0;

		internal async Task Socks5DataReceived(object Sender, DataReceivedEventArgs e)
		{
			RemoteDesktopSession Session = (RemoteDesktopSession)e.State;
			byte[] Data = e.Buffer;
			int i = e.Offset;
			int c = e.Count;

			while (c > 0)
			{
				switch (this.blockState)
				{
					case 0:
						this.blockLen = Data[i++];
						this.blockState++;
						c--;
						break;

					case 1:
						this.blockLen <<= 8;
						this.blockLen |= Data[i++];
						c--;

						if (this.blockLen == 0)     // End of stream
						{
							this.blockState = 0;
							break;
						}

						this.blockLeft = this.blockLen;
						if ((this.block?.Length ?? 0) != this.blockLen)
							this.block = new byte[this.blockLen];
						this.blockPos = 0;
						this.blockState++;
						break;

					case 2:
						int j = Math.Min(this.blockLeft, c);
						Buffer.BlockCopy(Data, i, this.block, this.blockPos, j);
						this.blockPos += j;
						this.blockLeft -= j;
						i += j;
						c -= j;

						if (this.blockLeft == 0)
						{
							byte[] Decrypted = await Session.DecryptBlock(this.block);
							if (Decrypted is null)
							{
								await e.Stream.DisposeAsync();
								return;
							}

							this.BlockReceived(Decrypted);
							this.blockState = 0;
						}
						break;
				}
			}
		}

		private void BlockReceived(byte[] Data)
		{
			int i = 0;
			int c = Data.Length;
			int j;

			while (c > 0)
			{
				switch (this.state)
				{
					case 0:
						this.command = Data[i++];
						c--;
						this.state++;
						break;

					case 1:
						this.len = Data[i++];
						c--;
						this.state++;
						break;

					case 2:
						this.len |= Data[i++] << 8;
						c--;
						this.state++;
						break;

					case 3:
						this.len |= Data[i++] << 16;
						c--;
						this.left = this.len;
						this.buffer = new byte[this.len];
						this.pos = 0;
						this.state++;
						break;

					case 4:
						this.x = Data[i++];
						c--;
						this.state++;
						break;

					case 5:
						this.x |= Data[i++] << 8;
						c--;
						this.state++;
						break;

					case 6:
						this.y = Data[i++];
						c--;
						this.state++;
						break;

					case 7:
						this.y |= Data[i++] << 8;
						c--;

						if (this.left > 0)
							this.state++;
						else
						{
							this.ProcessCommand();
							this.state = 0;
						}
						break;

					case 8:
						j = Math.Min(this.left, c);
						Buffer.BlockCopy(Data, i, this.buffer, this.pos, j);
						this.pos += j;
						this.left -= j;
						i += j;
						c -= j;

						if (this.left == 0)
						{
							this.ProcessCommand();
							this.state = 0;
						}
						break;

					default:
						c = 0;
						break;
				}
			}
		}

		private void ProcessCommand()
		{
			switch (this.command)
			{
				case 0:
					lock (this.synchObj)
					{
						if (this.pendingTiles is null)
							this.queue.AddLast((new Pending(this.buffer), this.x, this.y));
						else
							this.pendingTiles[this.y, this.x] = new Pending(this.buffer);

						if (this.updateScreenTimer == DateTime.MinValue)
							this.updateScreenTimer = MainWindow.Scheduler?.Add(DateTime.Now.AddMilliseconds(250), this.UpdateScreen, null) ?? DateTime.MinValue;
					}
					break;

				case 1:
					this.UpdateScreen(null);
					break;
			}
		}

		internal static Task Socks5StreamClosed(object Sender, StreamEventArgs e)
		{
			return Task.CompletedTask;  // TODO
		}

		/// <summary>
		/// Decodes the tiles that have been received, and shows them. The GUI thread is only used to show the decoded tiles.
		/// </summary>
		private void UpdateScreen(object _)
		{
			lock (this.synchObj)
			{
				this.updateScreenTimer = DateTime.MinValue;
			}

			lock (this.decodeObj)   // Tiles are shown in the order they are decoded.
			{
				List<DecodedTile> Tiles = [];
				Pending PendingTile;
				int Size = this.session.TileSize;
				int x, y;

				for (y = 0; y < this.rows; y++)
				{
					for (x = 0; x < this.columns; x++)
					{
						lock (this.synchObj)
						{
							PendingTile = this.pendingTiles[y, x];
							if (PendingTile is null)
								continue;

							this.pendingTiles[y, x] = null;
						}

						try
						{
							Tiles.Add(Decode(PendingTile, x * Size, y * Size));
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
						}
					}
				}

				if (Tiles.Count > 0)
					MainWindow.UpdateGui(this.ShowTiles, Tiles);
			}
		}

		private static DecodedTile Decode(Pending PendingTile, int X, int Y)
		{
			using MemoryStream ms = new(PendingTile.Bin ?? Convert.FromBase64String(PendingTile.Base64));
			using Bitmap Tile = (Bitmap)Bitmap.FromStream(ms);
			BitmapData Data = Tile.LockBits(new Rectangle(0, 0, Tile.Width, Tile.Height), ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

			try
			{
				DecodedTile Result = new()
				{
					Rect = new Int32Rect(0, 0, Tile.Width, Tile.Height),
					Pixels = new byte[Data.Stride * Data.Height],
					Stride = Data.Stride,
					X = X,
					Y = Y
				};

				Marshal.Copy(Data.Scan0, Result.Pixels, 0, Result.Pixels.Length);

				return Result;
			}
			finally
			{
				Tile.UnlockBits(Data);
			}
		}

		private Task ShowTiles(object State)
		{
			List<DecodedTile> Tiles = (List<DecodedTile>)State;

			if (this.desktop is null)
			{
				this.desktop = new WriteableBitmap(this.session.Width, this.session.Height, 96, 96, PixelFormats.Bgra32, null);
				this.DesktopImage.Source = this.desktop;
			}

			this.desktop.Lock();
			try
			{
				foreach (DecodedTile Tile in Tiles)
					this.desktop.WritePixels(Tile.Rect, Tile.Pixels, Tile.Stride, Tile.X, Tile.Y);
			}
			finally
			{
				this.desktop.Unlock();
			}

			return Task.CompletedTask;
		}

		public async void Dispose()
		{
			try
			{
				this.node?.XmppAccountNode?.UnregisterView(this);

				if (this.session is not null)
				{
					this.session.StateChanged -= this.Session_StateChanged;
					this.session.TileUpdated -= this.Session_TileUpdated;
					this.session.ScanComplete -= this.Session_ScanComplete;
				}

				if (this.updateScreenTimer > DateTime.MinValue)
				{
					MainWindow.Scheduler?.Remove(this.updateScreenTimer);
					this.updateScreenTimer = DateTime.MinValue;
				}

				await this.StopSession();

				if (this.disposeRdpClient)
				{
					this.rdpClient.Dispose();
					this.disposeRdpClient = false;
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			this.node?.ViewClosed();
		}

		/// <summary>
		/// Stops the session, if it is active, so the remote computer does not continue to capture its screen.
		/// </summary>
		internal async Task StopSession()
		{
			try
			{
				if (this.IsSessionActive)
				{
					this.ReleaseKeys();
					await this.rdpClient.StopSessionAsync(this.session.RemoteJid, this.session.SessionId);
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		public XmppContact Node => this.node;
		public XmppClient Client => this.client;
		public RemoteDesktopClient RdpClient => this.rdpClient;

		private void UserControl_MouseMove(object Sender, MouseEventArgs e)
		{
			if (this.IsSessionActive)
			{
				this.GetPosition(e, out int X, out int Y);
				this.session.MouseMoved(X, Y);
				e.Handled = true;
			}
		}

		private void GetPosition(MouseEventArgs e, out int X, out int Y)
		{
			System.Windows.Point P = e.GetPosition(this.DesktopImage);

			X = (int)(this.session.Width * P.X / this.DesktopImage.ActualWidth + 0.5);
			Y = (int)(this.session.Height * P.Y / this.DesktopImage.ActualHeight + 0.5);
		}

		private void UserControl_MouseDown(object Sender, MouseButtonEventArgs e)
		{
			Keyboard.Focus(this);   // Keys are only sent to the remote computer if the view has the focus.

			if (this.IsSessionActive)
			{
				this.GetPosition(e, out int X, out int Y);

				switch (e.ChangedButton)
				{
					case System.Windows.Input.MouseButton.Left:
						this.session.MouseDown(X, Y, Networking.XMPP.RDP.MouseButton.Left);
						e.Handled = true;
						break;

					case System.Windows.Input.MouseButton.Middle:
						this.session.MouseDown(X, Y, Networking.XMPP.RDP.MouseButton.Middle);
						e.Handled = true;
						break;

					case System.Windows.Input.MouseButton.Right:
						this.session.MouseDown(X, Y, Networking.XMPP.RDP.MouseButton.Right);
						e.Handled = true;
						break;

					default:
						e.Handled = false;
						break;
				}
			}
		}

		private void UserControl_MouseUp(object Sender, MouseButtonEventArgs e)
		{
			if (this.IsSessionActive)
			{
				this.GetPosition(e, out int X, out int Y);

				switch (e.ChangedButton)
				{
					case System.Windows.Input.MouseButton.Left:
						this.session.MouseUp(X, Y, Networking.XMPP.RDP.MouseButton.Left);
						e.Handled = true;
						break;

					case System.Windows.Input.MouseButton.Middle:
						this.session.MouseUp(X, Y, Networking.XMPP.RDP.MouseButton.Middle);
						e.Handled = true;
						break;

					case System.Windows.Input.MouseButton.Right:
						this.session.MouseUp(X, Y, Networking.XMPP.RDP.MouseButton.Right);
						e.Handled = true;
						break;

					default:
						e.Handled = false;
						break;
				}
			}
		}

		private void UserControl_MouseWheel(object Sender, MouseWheelEventArgs e)
		{
			if (this.IsSessionActive)
			{
				this.GetPosition(e, out int X, out int Y);
				this.session.MouseWheel(X, Y, e.Delta);
				e.Handled = true;
			}
		}

		private void UserControl_GotKeyboardFocus(object Sender, KeyboardFocusChangedEventArgs e)
		{
			this.heldModifiers = Keyboard.Modifiers;
		}

		private void UserControl_LostKeyboardFocus(object Sender, KeyboardFocusChangedEventArgs e)
		{
			this.ReleaseKeys();
		}

		/// <summary>
		/// Releases the keys that are pressed on the remote computer. If the view loses the focus while a key is held down, for example ALT when
		/// pressing ALT+TAB, the client is not told when the key is released.
		/// </summary>
		private void ReleaseKeys()
		{
			if (this.IsSessionActive)
			{
				if (this.pressedKeys.Overlaps(menuKeys))
				{
					this.session.KeyDown(unassignedKey);    // Another key in between prevents the menu from opening.
					this.session.KeyUp(unassignedKey);
				}

				foreach (int KeyCode in this.pressedKeys)
					this.session.KeyUp(KeyCode);
			}

			this.pressedKeys.Clear();
		}

		/// <summary>
		/// If a modifier key has been held down since before the view got the focus. The remote computer has not been told about it, so
		/// other keys belong to a local shortcut, for example when CTRL is held down, and W pressed several times, to close several tabs.
		/// </summary>
		private bool IsLocalShortcut()
		{
			this.heldModifiers &= Keyboard.Modifiers;
			return this.heldModifiers != ModifierKeys.None;
		}

		/// <summary>
		/// Gets the virtual key code of a key. WPF reports some keys in separate properties, for example F10, and keys pressed together with ALT.
		/// </summary>
		private static int GetKeyCode(KeyEventArgs e)
		{
			return KeyInterop.VirtualKeyFromKey(e.Key switch
			{
				Key.System => e.SystemKey,
				Key.ImeProcessed => e.ImeProcessedKey,
				Key.DeadCharProcessed => e.DeadCharProcessedKey,
				_ => e.Key
			});
		}

		private void UserControl_KeyDown(object Sender, KeyEventArgs e)
		{
			if (this.IsSessionActive && !this.IsLocalShortcut())
			{
				int KeyCode = GetKeyCode(e);
				this.pressedKeys.Add(KeyCode);
				this.session.KeyDown(KeyCode);
				e.Handled = true;
			}
		}

		private void UserControl_KeyUp(object Sender, KeyEventArgs e)
		{
			if (this.IsSessionActive && !this.IsLocalShortcut())
			{
				int KeyCode = GetKeyCode(e);
				this.pressedKeys.Remove(KeyCode);
				this.session.KeyUp(KeyCode);
				e.Handled = true;
			}
		}

		private void UserControl_IsVisibleChanged(object Sender, DependencyPropertyChangedEventArgs e)
		{
			if (this.IsVisible)
				Keyboard.Focus(this);
		}

		public void SaveButton_Click(object Sender, RoutedEventArgs e)
		{
			// TODO: screen capture?
		}

		public void SaveAsButton_Click(object Sender, RoutedEventArgs e)
		{
			// TODO: screen capture?
		}

		public void NewButton_Click(object Sender, RoutedEventArgs e)
		{
			// TODO: Refresh screen?
		}

		public void OpenButton_Click(object Sender, RoutedEventArgs e)
		{
			// TODO: ?
		}
	}
}
