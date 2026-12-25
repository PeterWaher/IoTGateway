using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.P2P;
using Waher.Networking.XMPP.P2P.SOCKS5;
using Waher.Security.EllipticCurves.E2EE;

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
		private readonly EndpointSecurity streamSecurity;
		private readonly TaskCompletionSource<bool> started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		private RemoteDesktopSessionState state = RemoteDesktopSessionState.Starting;
		private ScreenInfo[] screens = new ScreenInfo[0];
		private string deviceName = string.Empty;
		private int bitsPerPixel = 0;
		private int left = 0;
		private int top = 0;
		private int width = 0;
		private int height = 0;
		private int tileSize = 0;
		private string streamFrom = null;
		private string streamTo = null;
		private bool streamEncrypted = false;
		private int streamOpened = 0;
		private int nrStreamBlocks = 0;

		/// <summary>
		/// Maintains the client-side state of a Remote Desktop Session.
		/// </summary>
		/// <param name="SessionId">Session ID</param>
		/// <param name="RemoteJid">Remote JID</param>
		/// <param name="Client">Remote Desktop Client</param>
		public RemoteDesktopSession(string SessionId, string RemoteJid, RemoteDesktopClient Client)
		{
			this.sessionId = SessionId;
			this.remoteJid = RemoteJid;
			this.client = Client;

			// Each session has its own key. It is only used to decrypt what the remote computer sends over SOCKS5.

			this.streamSecurity = new EndpointSecurity(null, 128, new Curve25519Endpoint());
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

		internal async Task SetState(RemoteDesktopSessionState value)
		{
			if (this.state != value)
			{
				this.state = value;

				if (value == RemoteDesktopSessionState.Stopped)
					this.started.TrySetResult(false);   // If the session never started.

				await this.StateChanged.Raise(this, EventArgs.Empty);
			}
		}

		/// <summary>
		/// Appends the public key of the session, which the remote computer uses to encrypt what it sends over SOCKS5.
		/// </summary>
		/// <param name="Xml">XML output</param>
		internal void AppendStreamKeys(StringBuilder Xml)
		{
			this.streamSecurity.AppendE2eInfo(Xml);
		}

		/// <summary>
		/// If a message has been sent by the remote computer, and is end-to-end encrypted.
		/// </summary>
		/// <param name="e">Message</param>
		/// <returns>If the message can be trusted.</returns>
		internal bool IsFromRemoteComputer(MessageEventArgs e)
		{
			return e.UsesE2eEncryption && this.IsRemoteJid(e.From);
		}

		private bool IsRemoteJid(string Jid)
		{
			return string.Equals(Jid, this.remoteJid, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Is called when the remote computer has started the session.
		/// </summary>
		/// <param name="StreamKeys">Public key of the remote computer for this session, or null if it does not encrypt what it sends
		/// over SOCKS5.</param>
		internal Task Started(XmlElement StreamKeys)
		{
			if (!(StreamKeys is null))
			{
				this.streamEncrypted = true;    // Also if the key cannot be used. No block is accepted in that case.
				this.streamSecurity.AddPeerPkiInfo(this.remoteJid, StreamKeys);
			}

			this.started.TrySetResult(true);

			return this.SetState(RemoteDesktopSessionState.Started);
		}

		/// <summary>
		/// Checks if a SOCKS5 stream, offered by a remote entity, contains the screen of this session. If it does, the stream can be accepted.
		/// Each block received must then be decrypted using <see cref="DecryptBlock(byte[])"/>.
		/// </summary>
		/// <param name="e">Event arguments of the offered stream.</param>
		/// <returns>If the stream belongs to the session. There is only one such stream per session.</returns>
		public bool TryOpenStream(ValidateStreamEventArgs e)
		{
			if (e.StreamId != this.sessionId || !this.IsRemoteJid(e.From) || Interlocked.Exchange(ref this.streamOpened, 1) != 0)
				return false;

			this.streamFrom = e.From;
			this.streamTo = e.Client.FullJID;

			return true;
		}

		/// <summary>
		/// Decrypts a block received over the SOCKS5 stream of the session. Blocks must be decrypted one at a time, in the order they are
		/// received.
		/// </summary>
		/// <param name="Block">Block received</param>
		/// <returns>Contents of block. If null, the block is not valid, or the session has ended, and the stream should be closed.</returns>
		public async Task<byte[]> DecryptBlock(byte[] Block)
		{
			// The first block can arrive before the message that starts the session, and that contains the key of the remote computer.

			if (!await this.started.Task || this.state == RemoteDesktopSessionState.Stopped)
				return null;

			int BlockNr = this.nrStreamBlocks++;

			if (!this.streamEncrypted)
			{
				if (BlockNr == 0)
				{
					Log.Warning("The remote computer does not encrypt its screen when sending it over SOCKS5. It needs to be updated.",
						this.sessionId, this.remoteJid);
				}

				return Block;
			}

			try
			{
				byte[] Decrypted = await this.streamSecurity.Decrypt(null, BlockNr.ToString(), this.sessionId, this.streamFrom, this.streamTo,
					Block, null);

				if (!(Decrypted is null))
					return Decrypted;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			Log.Error("Screen received over SOCKS5 could not be decrypted, and is ignored.", this.sessionId, this.remoteJid,
				new KeyValuePair<string, object>("Block", BlockNr));

			return null;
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
		/// Name of device
		/// </summary>
		public string DeviceName
		{
			get => this.deviceName;
			internal set => this.deviceName = value;
		}

		internal void UpdateTile(int X, int Y, string TileBase64)
		{
			this.TileUpdated.Raise(this, new TileEventArgs(this, X, Y, TileBase64));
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
			Xml.Append("' x='");
			Xml.Append(X.ToString());
			Xml.Append("' y='");
			Xml.Append(Y.ToString());
			Xml.Append("'/>");

			this.SendMessage(Xml.ToString());
		}

		private Task SendMessage(string Xml)
		{
			return this.client.E2E.SendMessage(this.client.Client, E2ETransmission.NormalIfNotE2E, QoSLevel.Unacknowledged, MessageType.Normal,
				string.Empty, this.remoteJid, Xml, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, null, null);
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
			Xml.Append("' key='");
			Xml.Append(KeyCode.ToString());
			Xml.Append("'/>");

			this.SendMessage(Xml.ToString());
		}
	}
}
