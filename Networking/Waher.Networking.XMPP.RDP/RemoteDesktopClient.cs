using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.P2P;
using Waher.Runtime.Cache;
using Waher.Security.E2EE;

namespace Waher.Networking.XMPP.RDP
{
	/// <summary>
	/// Remote Desktop Client
	/// </summary>
	public class RemoteDesktopClient : XmppExtension
	{
		private readonly Cache<string, RemoteDesktopSession> sessions;
		private readonly EndpointSecurity e2e;

		/// <summary>
		/// http://waher.se/rdp/1.0
		/// </summary>
		public const string RemoteDesktopNamespace = "http://waher.se/rdp/1.0";

		/// <summary>
		/// Remote Desktop Client
		/// </summary>
		/// <param name="Client">XMPP Client.</param>
		/// <param name="E2e">End-to-end encryption</param>
		public RemoteDesktopClient(XmppClient Client, EndpointSecurity E2e)
			: base(Client)
		{
			this.e2e = E2e;

			// Sessions have no time limit. When the remote screen is received over SOCKS5, nothing needs to be received over XMPP.

			this.sessions = new Cache<string, RemoteDesktopSession>(int.MaxValue, TimeSpan.MaxValue, TimeSpan.MaxValue, true);
			this.sessions.Removed += this.Sessions_Removed;

			Client.RegisterMessageHandler("started", RemoteDesktopNamespace, this.StartedMessageHandler, true);
			Client.RegisterMessageHandler("stopped", RemoteDesktopNamespace, this.StoppedMessageHandler, false);
			Client.RegisterMessageHandler("tile", RemoteDesktopNamespace, this.TileMessageHandler, false);
			Client.RegisterMessageHandler("tiles", RemoteDesktopNamespace, this.TilesMessageHandler, false);
			Client.RegisterMessageHandler("scanComplete", RemoteDesktopNamespace, this.ScanCompleteHandler, false);
			Client.RegisterIqGetHandler("isActive", RemoteDesktopNamespace, this.IsActiveHandler, false);
		}

		/// <summary>
		/// Disposes of the extension.
		/// </summary>
		public override void Dispose()
		{
			this.client.UnregisterMessageHandler("started", RemoteDesktopNamespace, this.StartedMessageHandler, true);
			this.client.UnregisterMessageHandler("stopped", RemoteDesktopNamespace, this.StoppedMessageHandler, false);
			this.client.UnregisterMessageHandler("tile", RemoteDesktopNamespace, this.TileMessageHandler, false);
			this.client.UnregisterMessageHandler("tiles", RemoteDesktopNamespace, this.TilesMessageHandler, false);
			this.client.UnregisterMessageHandler("scanComplete", RemoteDesktopNamespace, this.ScanCompleteHandler, false);
			this.client.UnregisterIqGetHandler("isActive", RemoteDesktopNamespace, this.IsActiveHandler, false);

			this.sessions.Dispose();
			base.Dispose();
		}

		/// <summary>
		/// Implemented extensions.
		/// </summary>
		public override string[] Extensions => new string[0];

		/// <summary>
		/// End-to-end encryption
		/// </summary>
		public EndpointSecurity E2E => this.e2e;

		/// <summary>
		/// Tries to get a Remote Desktop session, for example when a SOCKS5 stream has been offered. The Stream ID is the Session ID.
		/// </summary>
		/// <param name="SessionId">Session ID</param>
		/// <param name="Session">Session, if found, null otherwise.</param>
		/// <returns>If the session was found.</returns>
		public bool TryGetSession(string SessionId, out RemoteDesktopSession Session)
		{
			return this.sessions.TryGetValue(SessionId, out Session);
		}

		/// <summary>
		/// Starts a Remote Desktop session.
		/// </summary>
		/// <param name="To">Full JID of remote client.</param>
		/// <returns>Remote Desktop Session object.</returns>
		public Task<RemoteDesktopSession> StartSessionAsync(string To)
		{
			return this.StartSessionAsync(To, Guid.NewGuid());
		}

		/// <summary>
		/// Starts a Remote Desktop session.
		/// </summary>
		/// <param name="To">Full JID of remote client.</param>
		/// <param name="SessionGuid">Session ID to use.</param>
		/// <returns>Remote Desktop Session object.</returns>
		public async Task<RemoteDesktopSession> StartSessionAsync(string To, Guid SessionGuid)
		{
			StringBuilder sb = new StringBuilder();
			string SessionId = SessionGuid.ToString();
			RemoteDesktopSession Session = new RemoteDesktopSession(SessionId, To, this);

			sb.Append("<start xmlns='");
			sb.Append(RemoteDesktopNamespace);
			sb.Append("'>");
			sb.Append(SessionId);
			Session.AppendStreamKeys(sb);
			sb.Append("</start>");

			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();

			this.sessions[SessionId] = Session;     // The remote computer can offer its SOCKS5 stream before it responds.

			try
			{
				await this.e2e.SendIqSet(this.client, E2ETransmission.NormalIfNotE2E, To, sb.ToString(), (Sender, e) =>
				{
					if (e.Ok)
						Result.TrySetResult(true);
					else
						Result.TrySetException(e.StanzaError ?? new Exception("Unable to start Remote Desktop Session."));

					return Task.CompletedTask;
				}, null);

				await Result.Task;
			}
			catch (Exception)
			{
				await this.sessions.RemoveAsync(SessionId);
				throw;
			}

			return Session;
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
			StringBuilder sb = new StringBuilder();

			sb.Append("<stop xmlns='");
			sb.Append(RemoteDesktopNamespace);
			sb.Append("'>");
			sb.Append(SessionId);
			sb.Append("</stop>");

			if (this.sessions.TryGetValue(SessionId, out RemoteDesktopSession Session) && Session.State != RemoteDesktopSessionState.Stopped)
				await Session.SetState(RemoteDesktopSessionState.Stopping);

			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();

			try
			{
				await this.e2e.SendIqSet(this.client, E2ETransmission.NormalIfNotE2E, To, sb.ToString(), (Sender, e) =>
				{
					if (e.Ok)
						Result.TrySetResult(true);
					else
						Result.TrySetException(e.StanzaError ?? new Exception("Unable to stop Remote Desktop Session."));

					return Task.CompletedTask;
				}, null);

				await Result.Task;
			}
			finally
			{
				await this.sessions.RemoveAsync(SessionId);
			}
		}

		private async Task StartedMessageHandler(object State, MessageEventArgs e)
		{
			List<ScreenInfo> Screens = new List<ScreenInfo>();
			XmlElement StreamKeys = null;
			string SessionId = XML.Attribute(e.Content, "sessionId");

			if (!this.sessions.TryGetValue(SessionId, out RemoteDesktopSession Session))
				return;

			if (!Session.IsFromRemoteComputer(e))
			{
				// Otherwise, anyone along the way could make the client accept a SOCKS5 stream that is not encrypted.

				Log.Warning("Message ignored. It was not sent by the remote computer, using end-to-end encryption.", SessionId, e.From);
				return;
			}

			Session.DeviceName = XML.Attribute(e.Content, "deviceName");
			Session.BitsPerPixel = XML.Attribute(e.Content, "bitsPerPixel", 0);
			Session.Left = XML.Attribute(e.Content, "left", 0);
			Session.Top = XML.Attribute(e.Content, "top", 0);
			Session.Width = XML.Attribute(e.Content, "width", 0);
			Session.Height = XML.Attribute(e.Content, "height", 0);
			Session.TileSize = XML.Attribute(e.Content, "tileSize", 0);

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

		private async Task StoppedMessageHandler(object State, MessageEventArgs e)
		{
			string SessionId = XML.Attribute(e.Content, "sessionId");
			string Reason = XML.Attribute(e.Content, "reason");

			if (!this.sessions.TryGetValue(SessionId, out RemoteDesktopSession Session))
				return;

			await Session.SetState(RemoteDesktopSessionState.Stopped);
			this.sessions.Remove(SessionId);

			Log.Informational("Remote desktop session stopped.",
				new KeyValuePair<string, object>("RemoteJid", Session.RemoteJid),
				new KeyValuePair<string, object>("SessionId", Session.SessionId),
				new KeyValuePair<string, object>("Reason", Reason));
		}

		private Task TileMessageHandler(object State, MessageEventArgs e)
		{
			RemoteDesktopSession Session = null;
			string TileBase64 = e.Content.InnerText;
			int X = 0;
			int Y = 0;

			foreach (XmlAttribute Attr in e.Content.Attributes)
			{
				switch (Attr.Name)
				{
					case "sessionId":
						if (!this.sessions.TryGetValue(Attr.Value, out Session))
							return Task.CompletedTask;
						break;

					case "x":
						if (!int.TryParse(Attr.Value, out X))
							return Task.CompletedTask;
						break;

					case "y":
						if (!int.TryParse(Attr.Value, out Y))
							return Task.CompletedTask;
						break;
				}
			}

			if (Session is null || TileBase64 is null)
				return Task.CompletedTask;

			Session.UpdateTile(X, Y, TileBase64);

			return Task.CompletedTask;
		}

		private Task TilesMessageHandler(object State, MessageEventArgs e)
		{
			string SessionId = XML.Attribute(e.Content, "sessionId");
			if (!this.sessions.TryGetValue(SessionId, out RemoteDesktopSession Session))
				return Task.CompletedTask;

			foreach (XmlNode N in e.Content.ChildNodes)
			{
				if (N is XmlElement E && E.LocalName == "tile" && E.NamespaceURI == e.Content.NamespaceURI)
				{
					string TileBase64 = E.InnerText;
					int X = 0;
					int Y = 0;

					foreach (XmlAttribute Attr in E.Attributes)
					{
						switch (Attr.Name)
						{
							case "x":
								if (!int.TryParse(Attr.Value, out X))
									continue;
								break;

							case "y":
								if (!int.TryParse(Attr.Value, out Y))
									continue;
								break;
						}
					}

					Session.UpdateTile(X, Y, TileBase64);
				}
			}

			return Task.CompletedTask;
		}

		private Task ScanCompleteHandler(object State, MessageEventArgs e)
		{
			string SessionId = XML.Attribute(e.Content, "sessionId");
			if (!this.sessions.TryGetValue(SessionId, out RemoteDesktopSession Session))
				return Task.CompletedTask;

			return Session.ScanCompleted();
		}

		/// <summary>
		/// The remote computer asks regularly if a session is still active. If it is not, for example if it was closed while the client
		/// was offline, the remote computer ends the session.
		/// </summary>
		private Task IsActiveHandler(object Sender, IqEventArgs e)
		{
			bool Active = this.sessions.TryGetValue(e.Query.InnerText, out RemoteDesktopSession Session) &&
				(Session.State == RemoteDesktopSessionState.Starting || Session.State == RemoteDesktopSessionState.Started);

			return e.IqResult("<isActive xmlns='" + RemoteDesktopNamespace + "'>" + CommonTypes.Encode(Active) + "</isActive>");
		}
	}
}
