using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.P2P;

namespace Waher.Networking.XMPP.RDP
{
	/// <summary>
	/// Enumeration identifying mouse button being used.
	/// </summary>
	public enum MouseButton
	{
		/// <summary>
		/// Left mouse button
		/// </summary>
		Left,

		/// <summary>
		/// Middle mouse button
		/// </summary>
		Middle,

		/// <summary>
		/// Right mouse button
		/// </summary>
		Right
	}

	/// <summary>
	/// Maintains the client-side state of a Remote Desktop Session.
	/// </summary>
	public class RemoteDesktopSession
	{
		private readonly string sessionId;
		private readonly string remoteJid;
		private readonly RemoteDesktopClient client;
		private readonly ScreenReceiver receiver;
		private readonly object synchObj = new object();
		private RemoteDesktopSessionState state = RemoteDesktopSessionState.Starting;
		private RemoteDesktopTransport? transport = null;
		private XmppClient peerClient = null;
		private bool startRequested = false;
		private ScreenInfo[] screens = Array.Empty<ScreenInfo>();
		private string deviceName = string.Empty;
		private int bitsPerPixel = 0;
		private int left = 0;
		private int top = 0;
		private int width = 0;
		private int height = 0;
		private int tileSize = 0;
		private long nextInputNr = -1;

		/// <summary>
		/// Maintains the client-side state of a Remote Desktop Session. The session is started by calling
		/// <see cref="RemoteDesktopClient.StartSessionAsync(RemoteDesktopSession)"/>. Event handlers registered before that receive all events.
		/// </summary>
		/// <param name="SessionId">Session ID. Must be unique.</param>
		/// <param name="RemoteJid">Full JID of remote computer.</param>
		/// <param name="Client">Remote Desktop Client</param>
		public RemoteDesktopSession(string SessionId, string RemoteJid, RemoteDesktopClient Client)
		{
			this.sessionId = SessionId;
			this.remoteJid = RemoteJid;
			this.client = Client;
			this.receiver = new ScreenReceiver(this);
		}

		/// <summary>
		/// Session ID
		/// </summary>
		public string SessionId => this.sessionId;

		/// <summary>
		/// Remote JID
		/// </summary>
		public string RemoteJid => this.remoteJid;

		/// <summary>
		/// Remote Desktop Client
		/// </summary>
		public RemoteDesktopClient Client => this.client;

		/// <summary>
		/// Session state changed.
		/// </summary>
		public RemoteDesktopSessionState State => this.state;

		/// <summary>
		/// How the screen of the remote computer is received. The value is null until the first part of the screen has been received.
		/// </summary>
		public RemoteDesktopTransport? Transport => this.transport;

		/// <summary>
		/// Receives and decrypts the screen of the remote computer.
		/// </summary>
		internal ScreenReceiver Receiver => this.receiver;

		/// <summary>
		/// Peer-to-peer client connected to the remote computer, or null if the session does not use a peer-to-peer connection.
		/// </summary>
		internal XmppClient PeerClient => this.peerClient;

		/// <summary>
		/// If the remote computer has been, or is about to be, asked to start the session.
		/// </summary>
		internal bool StartRequested => this.startRequested;

		/// <summary>
		/// Is called right before the remote computer is asked to start the session.
		/// </summary>
		/// <param name="PeerClient">Peer-to-peer client to use in the session, or null if a peer-to-peer connection is not available.</param>
		/// <returns>If the session can be started. It cannot, if it has been stopped.</returns>
		internal bool RequestStart(XmppClient PeerClient)
		{
			lock (this.synchObj)
			{
				if (this.state != RemoteDesktopSessionState.Starting)
					return false;

				this.peerClient = PeerClient;
				this.startRequested = true;

				return true;
			}
		}

		/// <summary>
		/// Changes the state of the session. A session never returns to an earlier state.
		/// </summary>
		/// <param name="NewState">New state.</param>
		internal async Task SetState(RemoteDesktopSessionState NewState)
		{
			lock (this.synchObj)
			{
				if (NewState <= this.state)
					return;

				this.state = NewState;
			}

			if (NewState >= RemoteDesktopSessionState.Stopping)
				this.receiver.Close();

			await this.StateChanged.Raise(this, EventArgs.Empty);

			if (NewState == RemoteDesktopSessionState.Stopped)
				await this.receiver.CloseStream();
		}

		/// <summary>
		/// If a stanza has been sent by the remote computer, and is end-to-end encrypted.
		/// </summary>
		/// <param name="From">Sender of the stanza.</param>
		/// <param name="UsesE2eEncryption">If the stanza was end-to-end encrypted.</param>
		/// <returns>If the stanza can be trusted.</returns>
		internal bool IsFromRemoteComputer(string From, bool UsesE2eEncryption)
		{
			return UsesE2eEncryption && this.IsRemoteJid(From);
		}

		/// <summary>
		/// If a JID is the JID of the remote computer.
		/// </summary>
		/// <param name="Jid">JID</param>
		/// <returns>If it is the JID of the remote computer.</returns>
		internal bool IsRemoteJid(string Jid)
		{
			return string.Equals(Jid, this.remoteJid, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Is called when the remote computer has started the session. Events about its screen are raised after the state has changed.
		/// </summary>
		/// <param name="Keys">Public key of the remote computer for this session, or null if it does not encrypt what it sends over
		/// SOCKS5.</param>
		internal async Task Started(XmlElement Keys)
		{
			await this.SetState(RemoteDesktopSessionState.Started);
			this.receiver.Start(Keys);
		}

		/// <summary>
		/// Is called when a part of the screen is received.
		/// </summary>
		/// <param name="Transport">How it was received.</param>
		internal void ReceivingScreen(RemoteDesktopTransport Transport)
		{
			if (!this.transport.HasValue)
			{
				this.transport = Transport;

				Log.Informational("Receiving the screen of the remote computer.",
					new KeyValuePair<string, object>("RemoteJid", this.remoteJid),
					new KeyValuePair<string, object>("SessionId", this.sessionId),
					new KeyValuePair<string, object>("Transport", Transport));
			}
		}

		/// <summary>
		/// Event raised when state has been changed.
		/// </summary>
		public event EventHandlerAsync StateChanged;

		/// <summary>
		/// Available remote screens.
		/// </summary>
		public ScreenInfo[] Screens
		{
			get => this.screens;
			internal set => this.screens = value;
		}

		/// <summary>
		/// Bits per pixel.
		/// </summary>
		public int BitsPerPixel
		{
			get => this.bitsPerPixel;
			internal set => this.bitsPerPixel = value;
		}

		/// <summary>
		/// Left coordinate
		/// </summary>
		public int Left
		{
			get => this.left;
			internal set => this.left = value;
		}

		/// <summary>
		/// Top coordinate
		/// </summary>
		public int Top
		{
			get => this.top;
			internal set => this.top = value;
		}

		/// <summary>
		/// Width of screen
		/// </summary>
		public int Width
		{
			get => this.width;
			internal set => this.width = value;
		}

		/// <summary>
		/// Height of screen
		/// </summary>
		public int Height
		{
			get => this.height;
			internal set => this.height = value;
		}

		/// <summary>
		/// Tile size
		/// </summary>
		public int TileSize
		{
			get => this.tileSize;
			internal set => this.tileSize = value;
		}

		/// <summary>
		/// Number of the next mouse or keyboard input sent to the remote computer. It is negative, if the remote computer does not check the
		/// number of what it receives.
		/// </summary>
		internal long NextInputNr
		{
			get => this.nextInputNr;
			set => this.nextInputNr = value;
		}

		/// <summary>
		/// Name of device
		/// </summary>
		public string DeviceName
		{
			get => this.deviceName;
			internal set => this.deviceName = value;
		}

		internal void UpdateTile(int X, int Y, string TileBase64)
		{
			if (this.IsOnScreen(X, Y))
				this.TileUpdated.Raise(this, new TileEventArgs(this, X, Y, TileBase64));
		}

		internal void UpdateTile(int X, int Y, byte[] Tile)
		{
			if (this.IsOnScreen(X, Y))
				this.TileUpdated.Raise(this, new TileEventArgs(this, X, Y, Tile));
		}

		private bool IsOnScreen(int X, int Y)
		{
			return X >= 0 && Y >= 0 && (long)X * this.tileSize < this.width && (long)Y * this.tileSize < this.height;
		}

		/// <summary>
		/// Event raised when a tile on the remote desktop has been updated.
		/// </summary>
		public event EventHandler<TileEventArgs> TileUpdated;

		internal Task ScanCompleted()
		{
			return this.ScanComplete.Raise(this, EventArgs.Empty);
		}

		/// <summary>
		/// Event raised when the screen has been successfully scanned and transferred.
		/// </summary>
		public event EventHandlerAsync ScanComplete;

		/// <summary>
		/// Reports the mouse having moved to a given position.
		/// </summary>
		/// <param name="X">X-coodrinate.</param>
		/// <param name="Y">Y-coordinate.</param>
		public void MouseMoved(int X, int Y)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<mouseMoved xmlns='");
			Xml.Append(RemoteDesktopClient.RemoteDesktopNamespace);
			Xml.Append("' sid='");
			Xml.Append(XML.Encode(this.sessionId));
			this.AppendInputNr(Xml);
			Xml.Append("' x='");
			Xml.Append(X.ToString());
			Xml.Append("' y='");
			Xml.Append(Y.ToString());
			Xml.Append("'/>");

			this.SendMessage(Xml.ToString());
		}

		/// <summary>
		/// Appends the number of the input. The remote computer selects the first number, and only accepts each number once. Otherwise, anyone
		/// along the way of a peer-to-peer connection could record input, and send it again, although it is encrypted.
		/// </summary>
		private void AppendInputNr(StringBuilder Xml)
		{
			lock (this.synchObj)
			{
				if (this.nextInputNr < 0)
					return;

				Xml.Append("' nr='");
				Xml.Append(this.nextInputNr.ToString());

				this.nextInputNr++;
			}
		}

		private Task SendMessage(string Xml)
		{
			return this.client.E2E.SendMessage(this.peerClient ?? this.client.Client, E2ETransmission.AssertE2E, QoSLevel.Unacknowledged,
				MessageType.Normal, string.Empty, this.remoteJid, Xml, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, null, null);
		}

		/// <summary>
		/// Reports the mouse having been pressed down.
		/// </summary>
		/// <param name="X">X-coodrinate.</param>
		/// <param name="Y">Y-coordinate.</param>
		/// <param name="Button">Mouse button being pressed.</param>
		public void MouseDown(int X, int Y, MouseButton Button)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<mouseDown xmlns='");
			Xml.Append(RemoteDesktopClient.RemoteDesktopNamespace);
			Xml.Append("' sid='");
			Xml.Append(XML.Encode(this.sessionId));
			this.AppendInputNr(Xml);
			Xml.Append("' x='");
			Xml.Append(X.ToString());
			Xml.Append("' y='");
			Xml.Append(Y.ToString());
			Xml.Append("' b='");
			Xml.Append(Button.ToString());
			Xml.Append("'/>");

			this.SendMessage(Xml.ToString());
		}

		/// <summary>
		/// Reports the mouse having been released up.
		/// </summary>
		/// <param name="X">X-coodrinate.</param>
		/// <param name="Y">Y-coordinate.</param>
		/// <param name="Button">Mouse button being released.</param>
		public void MouseUp(int X, int Y, MouseButton Button)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<mouseUp xmlns='");
			Xml.Append(RemoteDesktopClient.RemoteDesktopNamespace);
			Xml.Append("' sid='");
			Xml.Append(XML.Encode(this.sessionId));
			this.AppendInputNr(Xml);
			Xml.Append("' x='");
			Xml.Append(X.ToString());
			Xml.Append("' y='");
			Xml.Append(Y.ToString());
			Xml.Append("' b='");
			Xml.Append(Button.ToString());
			Xml.Append("'/>");

			this.SendMessage(Xml.ToString());
		}

		/// <summary>
		/// Reports the mouse wheel having been turned.
		/// </summary>
		/// <param name="X">X-coodrinate.</param>
		/// <param name="Y">Y-coordinate.</param>
		/// <param name="Delta">Wheel delta</param>
		public void MouseWheel(int X, int Y, int Delta)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<mouseWheel xmlns='");
			Xml.Append(RemoteDesktopClient.RemoteDesktopNamespace);
			Xml.Append("' sid='");
			Xml.Append(XML.Encode(this.sessionId));
			this.AppendInputNr(Xml);
			Xml.Append("' x='");
			Xml.Append(X.ToString());
			Xml.Append("' y='");
			Xml.Append(Y.ToString());
			Xml.Append("' d='");
			Xml.Append(Delta.ToString());
			Xml.Append("'/>");

			this.SendMessage(Xml.ToString());
		}

		/// <summary>
		/// Reports a key having been pressed.
		/// </summary>
		/// <param name="KeyCode">Key Code.</param>
		public void KeyDown(int KeyCode)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<keyDown xmlns='");
			Xml.Append(RemoteDesktopClient.RemoteDesktopNamespace);
			Xml.Append("' sid='");
			Xml.Append(XML.Encode(this.sessionId));
			this.AppendInputNr(Xml);
			Xml.Append("' key='");
			Xml.Append(KeyCode.ToString());
			Xml.Append("'/>");

			this.SendMessage(Xml.ToString());
		}

		/// <summary>
		/// Reports a key having been released.
		/// </summary>
		/// <param name="KeyCode">Key Code.</param>
		public void KeyUp(int KeyCode)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<keyUp xmlns='");
			Xml.Append(RemoteDesktopClient.RemoteDesktopNamespace);
			Xml.Append("' sid='");
			Xml.Append(XML.Encode(this.sessionId));
			this.AppendInputNr(Xml);
			Xml.Append("' key='");
			Xml.Append(KeyCode.ToString());
			Xml.Append("'/>");

			this.SendMessage(Xml.ToString());
		}
	}
}
