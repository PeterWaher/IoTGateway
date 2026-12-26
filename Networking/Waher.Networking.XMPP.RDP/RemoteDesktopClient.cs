using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.PeerToPeer;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.P2P;
using Waher.Networking.XMPP.P2P.SOCKS5;
using Waher.Networking.XMPP.ServiceDiscovery;
using Waher.Runtime.Cache;
using Waher.Security.E2EE;

namespace Waher.Networking.XMPP.RDP
{
	/// <summary>
	/// Remote Desktop Client. Receives the screens of remote computers, and sends mouse and keyboard input to them. Everything is
	/// end-to-end encrypted, and is decrypted by the client.
	/// 
	/// The screen of a remote computer is received over a peer-to-peer connection, if one can be established. This requires
	/// <see cref="EndpointSecurity.ServerlessMessaging"/> to be set. Otherwise, it is received over SOCKS5, if a SOCKS5 proxy is available.
	/// If not, it is received over XMPP.
	/// </summary>
	public class RemoteDesktopClient : XmppExtension
	{
		private const string PeerToPeerFeature = RemoteDesktopNamespace + "#p2p";
		private const int PeerToPeerNetworkTimeout = 5000;
		private const int PeerToPeerConnectionTimeout = 5000;
		private const int PeerToPeerStopTimeout = 5000;

		private readonly Cache<string, RemoteDesktopSession> sessions;
		private readonly HashSet<XmppClient> peerClients = new HashSet<XmppClient>();
		private readonly EndpointSecurity e2e;
		private readonly Socks5Proxy socks5Proxy;
		private PeerToPeerNetwork peerToPeerNetwork = null;
		private Task<bool> peerToPeerNetworkReady = null;

		/// <summary>
		/// http://waher.se/rdp/1.0
		/// </summary>
		public const string RemoteDesktopNamespace = "http://waher.se/rdp/1.0";

		/// <summary>
		/// Remote Desktop Client, that does not use SOCKS5.
		/// </summary>
		/// <param name="Client">XMPP Client.</param>
		/// <param name="E2e">End-to-end encryption</param>
		public RemoteDesktopClient(XmppClient Client, EndpointSecurity E2e)
			: this(Client, E2e, null)
		{
		}

		/// <summary>
		/// Remote Desktop Client
		/// </summary>
		/// <param name="Client">XMPP Client.</param>
		/// <param name="E2e">End-to-end encryption</param>
		/// <param name="Socks5Proxy">Receives SOCKS5 streams offered by remote computers. If null, SOCKS5 is not used.</param>
		public RemoteDesktopClient(XmppClient Client, EndpointSecurity E2e, Socks5Proxy Socks5Proxy)
			: base(Client)
		{
			this.e2e = E2e;
			this.socks5Proxy = Socks5Proxy;

			// Sessions have no time limit. When the remote screen is received over SOCKS5, nothing needs to be received over XMPP.

			this.sessions = new Cache<string, RemoteDesktopSession>(int.MaxValue, TimeSpan.MaxValue, TimeSpan.MaxValue, true);
			this.sessions.Removed += this.Sessions_Removed;

			this.RegisterHandlers(Client, true);

			if (!(Socks5Proxy is null))
				Socks5Proxy.OnOpen += this.Socks5Proxy_OnOpen;
		}

		/// <summary>
		/// Disposes of the extension.
		/// </summary>
		public override void Dispose()
		{
			XmppClient[] PeerClients;

			if (!(this.socks5Proxy is null))
				this.socks5Proxy.OnOpen -= this.Socks5Proxy_OnOpen;

			lock (this.peerClients)
			{
				PeerClients = new XmppClient[this.peerClients.Count];
				this.peerClients.CopyTo(PeerClients);
			}

			foreach (XmppClient PeerClient in PeerClients)
				this.UnregisterHandlers(PeerClient, false);

			this.UnregisterHandlers(this.client, true);

			this.sessions.Dispose();
			base.Dispose();
		}

		private void RegisterHandlers(XmppClient Client, bool PublishFeature)
		{
			Client.RegisterMessageHandler("started", RemoteDesktopNamespace, this.StartedMessageHandler, PublishFeature);
			Client.RegisterMessageHandler("stopped", RemoteDesktopNamespace, this.StoppedMessageHandler, false);
			Client.RegisterMessageHandler("tile", RemoteDesktopNamespace, this.TileMessageHandler, false);
			Client.RegisterMessageHandler("tiles", RemoteDesktopNamespace, this.TilesMessageHandler, false);
			Client.RegisterMessageHandler("scanComplete", RemoteDesktopNamespace, this.ScanCompleteHandler, false);
			Client.RegisterMessageHandler("block", RemoteDesktopNamespace, this.BlockMessageHandler, false);
			Client.RegisterIqGetHandler("isActive", RemoteDesktopNamespace, this.IsActiveHandler, false);
		}

		private void UnregisterHandlers(XmppClient Client, bool FeaturePublished)
		{
			Client.UnregisterMessageHandler("started", RemoteDesktopNamespace, this.StartedMessageHandler, FeaturePublished);
			Client.UnregisterMessageHandler("stopped", RemoteDesktopNamespace, this.StoppedMessageHandler, false);
			Client.UnregisterMessageHandler("tile", RemoteDesktopNamespace, this.TileMessageHandler, false);
			Client.UnregisterMessageHandler("tiles", RemoteDesktopNamespace, this.TilesMessageHandler, false);
			Client.UnregisterMessageHandler("scanComplete", RemoteDesktopNamespace, this.ScanCompleteHandler, false);
			Client.UnregisterMessageHandler("block", RemoteDesktopNamespace, this.BlockMessageHandler, false);
			Client.UnregisterIqGetHandler("isActive", RemoteDesktopNamespace, this.IsActiveHandler, false);
		}

		/// <summary>
		/// Implemented extensions.
		/// </summary>
		public override string[] Extensions => Array.Empty<string>();

		/// <summary>
		/// End-to-end encryption
		/// </summary>
		public EndpointSecurity E2E => this.e2e;

		/// <summary>
		/// Starts a Remote Desktop session. Events raised before event handlers have been registered on the session returned, are lost. Use
		/// <see cref="StartSessionAsync(RemoteDesktopSession)"/> to receive all events.
		/// </summary>
		/// <param name="To">Full JID of remote client.</param>
		/// <returns>Remote Desktop Session object.</returns>
		public Task<RemoteDesktopSession> StartSessionAsync(string To)
		{
			return this.StartSessionAsync(To, Guid.NewGuid());
		}

		/// <summary>
		/// Starts a Remote Desktop session. Events raised before event handlers have been registered on the session returned, are lost. Use
		/// <see cref="StartSessionAsync(RemoteDesktopSession)"/> to receive all events.
		/// </summary>
		/// <param name="To">Full JID of remote client.</param>
		/// <param name="SessionGuid">Session ID to use.</param>
		/// <returns>Remote Desktop Session object.</returns>
		public async Task<RemoteDesktopSession> StartSessionAsync(string To, Guid SessionGuid)
		{
			RemoteDesktopSession Session = new RemoteDesktopSession(SessionGuid.ToString(), To, this);

			await this.StartSessionAsync(Session);

			return Session;
		}

		/// <summary>
		/// Starts a Remote Desktop session.
		/// </summary>
		/// <param name="Session">Session to start.</param>
		public async Task StartSessionAsync(RemoteDesktopSession Session)
		{
			if (Session.Client != this)
				throw new ArgumentException("Session belongs to another client.", nameof(Session));

			if (Session.StartRequested || Session.State != RemoteDesktopSessionState.Starting)
				throw new InvalidOperationException("Session has already been started.");

			this.sessions[Session.SessionId] = Session;     // The remote computer can send its screen before it responds.

			try
			{
				XmppClient PeerClient = await this.TryGetPeerClient(Session.RemoteJid);

				if (!Session.RequestStart(PeerClient))
					return;     // The session has been stopped.

				StringBuilder Xml = new StringBuilder();

				Xml.Append("<start xmlns='");
				Xml.Append(RemoteDesktopNamespace);
				Xml.Append("'>");
				Xml.Append(XML.Encode(Session.SessionId));

				if (!(PeerClient is null && this.socks5Proxy is null))
					Session.Receiver.AppendKeys(Xml);

				Xml.Append("</start>");

				await this.e2e.IqSetAsync(PeerClient ?? this.client, E2ETransmission.AssertE2E, Session.RemoteJid, Xml.ToString());
			}
			catch (Exception)
			{
				await this.sessions.RemoveAsync(Session.SessionId);
				throw;
			}
		}

		private Task Sessions_Removed(object Sender, CacheItemEventArgs<string, RemoteDesktopSession> e)
		{
			return e.Value.SetState(RemoteDesktopSessionState.Stopped);
		}

		/// <summary>
		/// Stops a Remote Desktop session.
		/// </summary>
		/// <param name="To">Full JID of remote client.</param>
		/// <param name="SessionId">Session ID</param>
		public async Task StopSessionAsync(string To, string SessionId)
		{
			if (this.sessions.TryGetValue(SessionId, out RemoteDesktopSession Session))
				await Session.SetState(RemoteDesktopSessionState.Stopping);

			try
			{
				if (Session is null || Session.StartRequested)
					await this.RequestStop(Session?.PeerClient, To, SessionId);
			}
			finally
			{
				await this.sessions.RemoveAsync(SessionId);
			}
		}

		private async Task RequestStop(XmppClient PeerClient, string To, string SessionId)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<stop xmlns='");
			Xml.Append(RemoteDesktopNamespace);
			Xml.Append("'>");
			Xml.Append(XML.Encode(SessionId));
			Xml.Append("</stop>");

			if (!(PeerClient is null) && !PeerClient.Disposed)
			{
				// The peer-to-peer connection is preferred, as input sent over it (for example keys being released) then is received first.

				try
				{
					Task Stopped = this.e2e.IqSetAsync(PeerClient, E2ETransmission.AssertE2E, To, Xml.ToString());

					if (await Task.WhenAny(Stopped, Task.Delay(PeerToPeerStopTimeout)) == Stopped)
					{
						await Stopped;
						return;
					}
				}
				catch (Exception)
				{
					// The connection may have been closed.
				}
			}

			await this.e2e.IqSetAsync(this.client, E2ETransmission.AssertE2E, To, Xml.ToString());
		}

		/// <summary>
		/// Ends a session, if its screen can no longer be received. The remote computer is asked to stop as well.
		/// </summary>
		/// <param name="Session">Session to end.</param>
		/// <param name="Reason">Reason for ending the session.</param>
		internal async Task EndSession(RemoteDesktopSession Session, string Reason)
		{
			if (Session.State >= RemoteDesktopSessionState.Stopping)
				return;

			Log.Error(Reason, Session.SessionId, Session.RemoteJid);

			try
			{
				await this.StopSessionAsync(Session.RemoteJid, Session.SessionId);
			}
			catch (Exception)
			{
				// The remote computer has already ended the session, or cannot be reached.
			}
		}

		/// <summary>
		/// Tries to connect directly to a remote computer.
		/// </summary>
		/// <param name="To">Full JID of remote computer.</param>
		/// <returns>XMPP client of the peer-to-peer connection, or null if a connection is not available.</returns>
		private async Task<XmppClient> TryGetPeerClient(string To)
		{
			XmppServerlessMessaging ServerlessMessaging = this.e2e.ServerlessMessaging;
			PeerToPeerNetwork Network = ServerlessMessaging?.Network;

			if (Network is null)
				return null;

			if (!await this.SupportsPeerToPeer(To))
				return PeerNotAvailable(To, "The remote computer cannot send its screen over peer-to-peer connections.");

			if (!await this.IsReady(Network))
				return PeerNotAvailable(To, "The peer-to-peer network is not ready: " + Network.State.ToString());

			Task<XmppClient> Connection = this.ConnectToPeer(ServerlessMessaging, To);

			if (await Task.WhenAny(Connection, Task.Delay(PeerToPeerConnectionTimeout)) != Connection)
				return PeerNotAvailable(To, "Timeout.");

			return await Connection;
		}

		/// <summary>
		/// Checks if a remote computer can send its screen over a peer-to-peer connection. Earlier versions accept such connections as well,
		/// but only use them for other purposes.
		/// </summary>
		private async Task<bool> SupportsPeerToPeer(string To)
		{
			try
			{
				ServiceDiscoveryEventArgs e = await this.client.ServiceDiscoveryAsync(To);
				return e.HasFeature(PeerToPeerFeature);
			}
			catch (Exception)
			{
				return false;
			}
		}

		private static XmppClient PeerNotAvailable(string To, string Reason)
		{
			Log.Informational("No peer-to-peer connection to the remote computer.",
				new KeyValuePair<string, object>("RemoteJid", To),
				new KeyValuePair<string, object>("Reason", Reason));

			return null;
		}

		/// <summary>
		/// Checks if the peer-to-peer network is ready. If it is being set up, the method waits for it, for a limited time. It only waits once
		/// for each network. If the network was not ready in time, later sessions do not wait for it.
		/// </summary>
		private Task<bool> IsReady(PeerToPeerNetwork Network)
		{
			if (Network.State == PeerToPeerNetworkState.Ready)
				return Task.FromResult(true);

			lock (this.peerClients)
			{
				if (this.peerToPeerNetwork != Network)
				{
					this.peerToPeerNetwork = Network;
					this.peerToPeerNetworkReady = WaitUntilReady(Network);
				}

				return this.peerToPeerNetworkReady;
			}
		}

		private static async Task<bool> WaitUntilReady(PeerToPeerNetwork Network)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

			Task StateChanged(object Sender, PeerToPeerNetworkState NewState)
			{
				switch (NewState)
				{
					case PeerToPeerNetworkState.Ready:
						Result.TrySetResult(true);
						break;

					case PeerToPeerNetworkState.Error:
					case PeerToPeerNetworkState.Closed:
						Result.TrySetResult(false);
						break;
				}

				return Task.CompletedTask;
			}

			Network.OnStateChange += StateChanged;
			try
			{
				await StateChanged(Network, Network.State);     // The state can have changed before the event handler was registered.
				await Task.WhenAny(Result.Task, Task.Delay(PeerToPeerNetworkTimeout));

				return Result.Task.IsCompleted && Result.Task.Result;
			}
			finally
			{
				Network.OnStateChange -= StateChanged;
			}
		}

		private async Task<XmppClient> ConnectToPeer(XmppServerlessMessaging ServerlessMessaging, string To)
		{
			try
			{
				// Both computers get the current addresses and public keys of each other.

				TaskCompletionSource<IqResultEventArgs> Synchronized = new TaskCompletionSource<IqResultEventArgs>(TaskCreationOptions.RunContinuationsAsynchronously);

				await this.e2e.SynchronizeE2e(To, (Sender, e) =>
				{
					Synchronized.TrySetResult(e);
					return Task.CompletedTask;
				});

				IqResultEventArgs Response = await Synchronized.Task;

				if (!Response.Ok)
					return PeerNotAvailable(To, Response.ErrorText);

				if (!ServerlessMessaging.CanConnectToPeer(To))
					return PeerNotAvailable(To, "The remote computer does not accept peer-to-peer connections.");

				PeerConnectionEventArgs Connection = await ServerlessMessaging.GetPeerConnectionAsync(To);
				XmppClient PeerClient = Connection.Client;

				if (PeerClient is null)
					return PeerNotAvailable(To, "Unable to connect to the remote computer.");

				this.RegisterPeerClient(PeerClient);

				// A response shows that both computers can send and decrypt stanzas over the connection.

				ServiceDiscoveryEventArgs Features = await PeerClient.ServiceDiscoveryAsync(this.e2e, To);

				if (!Features.Ok)
					return PeerNotAvailable(To, Features.ErrorText);

				return PeerClient;
			}
			catch (Exception ex)
			{
				return PeerNotAvailable(To, ex.Message);
			}
		}

		private void RegisterPeerClient(XmppClient PeerClient)
		{
			lock (this.peerClients)
			{
				if (!this.peerClients.Add(PeerClient))
					return;
			}

			this.e2e.RegisterHandlers(PeerClient);
			this.RegisterHandlers(PeerClient, false);

			PeerClient.OnDisposed += this.PeerClient_OnDisposed;
		}

		private async Task PeerClient_OnDisposed(object Sender, EventArgs e)
		{
			if (!(Sender is XmppClient PeerClient))
				return;

			lock (this.peerClients)
			{
				this.peerClients.Remove(PeerClient);
			}

			this.UnregisterHandlers(PeerClient, false);
			this.e2e.UnregisterHandlers(PeerClient);

			foreach (RemoteDesktopSession Session in this.sessions.GetValues())
			{
				if (Session.PeerClient == PeerClient)
					await Session.Receiver.ConnectionClosed("The peer-to-peer connection to the remote computer has been closed.");
			}
		}

		/// <summary>
		/// A remote entity offers a SOCKS5 stream. If it is for the screen of a session, the Stream ID is the Session ID.
		/// </summary>
		private Task Socks5Proxy_OnOpen(object Sender, ValidateStreamEventArgs e)
		{
			if (this.sessions.TryGetValue(e.StreamId, out RemoteDesktopSession Session) && Session.IsRemoteJid(e.From) &&
				Session.StartRequested && Session.PeerClient is null)
			{
				Session.Receiver.AcceptStream(e);
			}

			return Task.CompletedTask;
		}

		/// <summary>
		/// Gets the session a message belongs to. Messages are only accepted from the remote computer, and only if they are end-to-end
		/// encrypted. Otherwise, anyone along the way could show another screen, or make the client accept a SOCKS5 stream that is not
		/// encrypted.
		/// </summary>
		private bool TryGetSession(MessageEventArgs e, out RemoteDesktopSession Session)
		{
			string SessionId = XML.Attribute(e.Content, "sessionId");

			if (!this.sessions.TryGetValue(SessionId, out Session))
				return false;

			if (Session.IsFromRemoteComputer(e.From, e.UsesE2eEncryption))
				return true;

			Log.Warning("Message ignored. It was not sent by the remote computer, using end-to-end encryption.", SessionId, e.From);

			return false;
		}

		private async Task StartedMessageHandler(object Sender, MessageEventArgs e)
		{
			List<ScreenInfo> Screens = new List<ScreenInfo>();
			XmlElement StreamKeys = null;

			if (!this.TryGetSession(e, out RemoteDesktopSession Session) || Session.State != RemoteDesktopSessionState.Starting)
				return;

			Session.DeviceName = XML.Attribute(e.Content, "deviceName");
			Session.BitsPerPixel = XML.Attribute(e.Content, "bitsPerPixel", 0);
			Session.Left = XML.Attribute(e.Content, "left", 0);
			Session.Top = XML.Attribute(e.Content, "top", 0);
			Session.Width = XML.Attribute(e.Content, "width", 0);
			Session.Height = XML.Attribute(e.Content, "height", 0);
			Session.TileSize = XML.Attribute(e.Content, "tileSize", 0);
			Session.NextInputNr = XML.Attribute(e.Content, "inputNr", -1L);

			foreach (XmlNode N in e.Content.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				if (E.LocalName == "e2e" && Array.IndexOf(E2eEndpoint.NamespacesIoTHarmonizationE2E, E.NamespaceURI) >= 0)
					StreamKeys = E;
				else if (E.LocalName == "screen" && E.NamespaceURI == RemoteDesktopNamespace)
				{
					string DeviceName2 = XML.Attribute(E, "deviceName");
					int BitsPerPixel2 = XML.Attribute(E, "bitsPerPixel", 0);
					int Left2 = XML.Attribute(E, "left", 0);
					int Top2 = XML.Attribute(E, "top", 0);
					int Width2 = XML.Attribute(E, "width", 0);
					int Height2 = XML.Attribute(E, "height", 0);
					bool Primary = XML.Attribute(E, "primary", false);

					Screens.Add(new ScreenInfo(Primary, BitsPerPixel2, Left2, Top2, Width2, Height2, DeviceName2));
				}
			}

			Session.Screens = Screens.ToArray();
			await Session.Started(StreamKeys);

			Log.Informational("Remote desktop session started.",
				new KeyValuePair<string, object>("RemoteJid", Session.RemoteJid),
				new KeyValuePair<string, object>("SessionId", Session.SessionId));
		}

		private async Task StoppedMessageHandler(object Sender, MessageEventArgs e)
		{
			string Reason = XML.Attribute(e.Content, "reason");

			if (!this.TryGetSession(e, out RemoteDesktopSession Session))
				return;

			await Session.SetState(RemoteDesktopSessionState.Stopped);
			this.sessions.Remove(Session.SessionId);

			Log.Informational("Remote desktop session stopped.",
				new KeyValuePair<string, object>("RemoteJid", Session.RemoteJid),
				new KeyValuePair<string, object>("SessionId", Session.SessionId),
				new KeyValuePair<string, object>("Reason", Reason));
		}

		private Task TileMessageHandler(object Sender, MessageEventArgs e)
		{
			if (!this.TryGetSession(e, out RemoteDesktopSession Session))
				return Task.CompletedTask;

			return TilesReceived(Session, () =>
			{
				UpdateTile(Session, e.Content);
				return Task.CompletedTask;
			});
		}

		private Task TilesMessageHandler(object Sender, MessageEventArgs e)
		{
			if (!this.TryGetSession(e, out RemoteDesktopSession Session))
				return Task.CompletedTask;

			return TilesReceived(Session, () =>
			{
				foreach (XmlNode N in e.Content.ChildNodes)
				{
					if (N is XmlElement E && E.LocalName == "tile" && E.NamespaceURI == e.Content.NamespaceURI)
						UpdateTile(Session, E);
				}

				return Task.CompletedTask;
			});
		}

		private static void UpdateTile(RemoteDesktopSession Session, XmlElement Tile)
		{
			if (int.TryParse(XML.Attribute(Tile, "x"), out int X) && int.TryParse(XML.Attribute(Tile, "y"), out int Y))
				Session.UpdateTile(X, Y, Tile.InnerText);
		}

		private Task ScanCompleteHandler(object Sender, MessageEventArgs e)
		{
			if (!this.TryGetSession(e, out RemoteDesktopSession Session))
				return Task.CompletedTask;

			// Can also be received over XMPP while the tiles are received over SOCKS5. It does not show how the screen is received.

			return Session.Receiver.Process(Session.ScanCompleted);
		}

		private static Task TilesReceived(RemoteDesktopSession Session, Func<Task> Received)
		{
			return Session.Receiver.Process(() =>
			{
				Session.ReceivingScreen(Session.PeerClient is null ? RemoteDesktopTransport.Xmpp : RemoteDesktopTransport.PeerToPeer);
				return Received();
			});
		}

		/// <summary>
		/// A block containing a part of the screen has been received over a peer-to-peer connection. It is encrypted using the keys of the
		/// session, not as an end-to-end encrypted message.
		/// </summary>
		private Task BlockMessageHandler(object Sender, MessageEventArgs e)
		{
			string SessionId = XML.Attribute(e.Content, "sessionId");

			if (!this.sessions.TryGetValue(SessionId, out RemoteDesktopSession Session) || Session.PeerClient is null ||
				Session.PeerClient != Sender || !Session.IsRemoteJid(e.From))
			{
				return Task.CompletedTask;
			}

			byte[] Block;

			try
			{
				Block = Convert.FromBase64String(e.Content.InnerText);
			}
			catch (FormatException)
			{
				Block = Array.Empty<byte>();    // Cannot be decrypted, and ends the session.
			}

			return Session.Receiver.BlockReceived(Block, e.From, e.To, RemoteDesktopTransport.PeerToPeer);
		}

		/// <summary>
		/// The remote computer asks regularly if a session is still active. If it is not, for example if it was closed while the client
		/// was offline, the remote computer ends the session.
		/// </summary>
		private Task IsActiveHandler(object Sender, IqEventArgs e)
		{
			bool Active = this.sessions.TryGetValue(e.Query.InnerText, out RemoteDesktopSession Session) &&
				Session.State <= RemoteDesktopSessionState.Started && Session.IsFromRemoteComputer(e.From, e.UsesE2eEncryption);

			return e.IqResult("<isActive xmlns='" + RemoteDesktopNamespace + "'>" + CommonTypes.Encode(Active) + "</isActive>");
		}
	}
}
