using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Threading.Tasks;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.PeerToPeer;

namespace Waher.Networking.XMPP.P2P
{
	/// <summary>
	/// Peer connection state.
	/// </summary>
	public class PeerState : ITextTransportLayer
	{
		private const int MaxFragmentSize = 40000000;

		private readonly UTF8Encoding encoding = new UTF8Encoding(false, false);
		private readonly StringBuilder fragment = new StringBuilder();
		private int fragmentLength = 0;
		private XmppState state = XmppState.StreamNegotiation;
		private PeerConnection peer;
		private XmppServerlessMessaging parent;
		private XmppClient xmppClient;
		private LinkedList<KeyValuePair<EventHandlerAsync<PeerConnectionEventArgs>, object>> callbacks = null;
		private readonly object callbackSynch = new object();
		private DateTime lastActivity = DateTime.Now;
		private int inputState = 0;
		private int inputDepth = 0;
		private readonly string parentFullJid;
		private string streamHeader;
		private string streamFooter;
		private string streamId;
		private double version;
		private string remoteFullJid;
		private bool headerSent = false;
		private bool closed = false;

		/// <summary>
		/// Event raised when a text packet has been sent.
		/// </summary>
		public event TextEventHandler OnTextSent = null;

		/// <summary>
		/// Event raised when a text packet (XML fragment) has been received.
		/// </summary>
		public event TextEventHandler OnTextReceived = null;

		/// <summary>
		/// Peer connection state.
		/// </summary>
		/// <param name="Peer">Peer connection.</param>
		/// <param name="Parent">Parent object.</param>
		public PeerState(PeerConnection Peer, XmppServerlessMessaging Parent)
		{
			this.parent = Parent;
			this.peer = Peer;
			this.parentFullJid = Parent.FullJid;

			this.AddPeerHandlers();
		}

		/// <summary>
		/// Peer connection state.
		/// </summary>
		/// <param name="Peer">Peer connection.</param>
		/// <param name="Parent">Parent object.</param>
		/// <param name="RemoteFullJID">Remote Full JID</param>
		/// <param name="StreamHeader">Stream header</param>
		/// <param name="StreamFooter">Stream footer</param>
		/// <param name="StreamId">Stream ID</param>
		/// <param name="Version">Protocol version</param>
		/// <param name="Callback">Callback method</param>
		/// <param name="State">State object</param>
		public PeerState(PeerConnection Peer, XmppServerlessMessaging Parent, string RemoteFullJID, string StreamHeader, string StreamFooter,
			string StreamId, double Version, EventHandlerAsync<PeerConnectionEventArgs> Callback, object State)
		{
			this.parent = Parent;
			this.peer = Peer;
			this.remoteFullJid = RemoteFullJID;
			this.streamHeader = StreamHeader;
			this.streamFooter = StreamFooter;
			this.streamId = StreamId;
			this.version = Version;
			this.parentFullJid = Parent.FullJid;

			this.callbacks = new LinkedList<KeyValuePair<EventHandlerAsync<PeerConnectionEventArgs>, object>>();
			this.callbacks.AddLast(new KeyValuePair<EventHandlerAsync<PeerConnectionEventArgs>, object>(Callback, State));

			this.AddPeerHandlers();
		}

		/// <summary>
		/// Adds a callback to call when the connection is established, or has failed.
		/// </summary>
		/// <returns>true, if the callback was queued; false if the connection was established
		/// before it could be queued, in which case the caller uses <see cref="XmppClient"/> directly.</returns>
		internal bool AddCallback(EventHandlerAsync<PeerConnectionEventArgs> Callback, object State)
		{
			lock (this.callbackSynch)
			{
				if (!(this.xmppClient is null) && this.state == XmppState.Connected)
					return false;

				this.callbacks ??= new LinkedList<KeyValuePair<EventHandlerAsync<PeerConnectionEventArgs>, object>>();
				this.callbacks.AddLast(new KeyValuePair<EventHandlerAsync<PeerConnectionEventArgs>, object>(Callback, State));
				return true;
			}
		}

		private void AddPeerHandlers()
		{
			if (!(this.peer is null))
			{
				this.peer.OnSent += this.Peer_OnSent;
				this.peer.OnReceived += this.Peer_OnReceived;
				this.peer.OnClosed += this.Peer_OnClosed;
			}
		}

		/// <summary>
		/// If reading has been paused.
		/// </summary>
		public bool Paused => this.peer.Paused;

		/// <summary>
		/// Continues a paused connection.
		/// </summary>
		public void Continue()
		{
			this.peer.Continue();
		}

		private void RemoveHandlers()
		{
			if (!(this.peer is null))
			{
				this.peer.OnSent -= this.Peer_OnSent;
				this.peer.OnReceived -= this.Peer_OnReceived;
				this.peer.OnClosed -= this.Peer_OnClosed;
			}
		}

		/// <summary>
		/// Data received from a peer.
		/// </summary>
		/// <param name="Sender">Sender of event</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Buffer">Binary Data Buffer</param>
		/// <param name="Offset">Start index of first byte read.</param>
		/// <param name="Count">Number of bytes read.</param>
		/// <returns>If the process should be continued.</returns>
		public async Task<bool> Peer_OnReceived(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			string s = this.encoding.GetString(Buffer, Offset, Count);

			this.lastActivity = DateTime.Now;
			if (this.xmppClient is null)
				this.parent.ReceiveText(s);

			return await this.ParseIncoming(s);
		}

		private async Task<bool> ParseIncoming(string s)
		{
			bool Result = true;

			// Earlier versions pass on characters that are not permitted in XML as they are. The connection would be closed, as they cannot be read.
			s = s.Replace('\ufffe', '\ufffd').Replace('\uffff', '\ufffd');

			foreach (char ch in s)
			{
				switch (this.inputState)
				{
					case 0:     // Waiting for first <
						if (ch == '<')
						{
							this.fragment.Append(ch);
							if (++this.fragmentLength > MaxFragmentSize)
							{
								await this.ToError();
								return false;
							}
							else
								this.inputState++;
						}
						else if (ch > ' ')
						{
							await this.ToError();
							return false;
						}
						break;

					case 1:     // Waiting for ? or >
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '?')
							this.inputState++;
						else if (ch == '>')
						{
							this.inputState = 5;
							this.inputDepth = 1;
							await this.ProcessStream(this.fragment.ToString());
							this.fragment.Clear();
							this.fragmentLength = 0;
						}
						break;

					case 2:     // In processing instruction. Waiting for ?>
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '>')
							this.inputState++;
						break;

					case 3:     // Waiting for <stream
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '<')
							this.inputState++;
						else if (ch > ' ')
						{
							await this.ToError();
							return false;
						}
						break;

					case 4:     // Waiting for >
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '>')
						{
							this.inputState++;
							this.inputDepth = 1;
							await this.ProcessStream(this.fragment.ToString());
							this.fragment.Clear();
							this.fragmentLength = 0;
						}
						break;

					case 5: // Waiting for start element.
						if (ch == '<')
						{
							this.fragment.Append(ch);
							if (++this.fragmentLength > MaxFragmentSize)
							{
								await this.ToError();
								return false;
							}
							else
								this.inputState++;
						}
						else if (this.inputDepth > 1)
						{
							this.fragment.Append(ch);
							if (++this.fragmentLength > MaxFragmentSize)
							{
								await this.ToError();
								return false;
							}
						}
						else if (ch > ' ')
						{
							await this.ToError();
							return false;
						}
						break;

					case 6: // Second character in tag
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '/')
							this.inputState++;
						else if (ch == '!')
							this.inputState = 13;
						else if (ch == '?') // Processing instructions are not permitted, and could be used to hide other stanzas.
						{
							await this.ToError();
							return false;
						}
						else
							this.inputState += 2;
						break;

					case 7: // Waiting for end of closing tag
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '>')
						{
							this.inputDepth--;
							if (this.inputDepth < 1)
							{
								await this.ToError();
								return false;
							}
							else
							{
								if (this.inputDepth == 1)
								{
									if (!await this.ProcessFragment(this.fragment.ToString()))
										Result = false;

									this.fragment.Clear();
									this.fragmentLength = 0;
								}

								if (this.inputState > 0)
									this.inputState = 5;
							}
						}
						break;

					case 8: // Wait for end of start tag
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '>')
						{
							this.inputDepth++;
							this.inputState = 5;
						}
						else if (ch == '/')
							this.inputState++;
						else if (ch <= ' ')
							this.inputState += 2;
						break;

					case 9: // Check for end of childless tag.
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '>')
						{
							if (this.inputDepth == 1)
							{
								if (!await this.ProcessFragment(this.fragment.ToString()))
									Result = false;

								this.fragment.Clear();
								this.fragmentLength = 0;
							}

							if (this.inputState != 0)
								this.inputState = 5;
						}
						else
							this.inputState--;
						break;

					case 10:    // Check for attributes.
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '>')
						{
							this.inputDepth++;
							this.inputState = 5;
						}
						else if (ch == '/')
							this.inputState--;
						else if (ch == '"')
							this.inputState++;
						else if (ch == '\'')
							this.inputState += 2;
						break;

					case 11:    // Double quote attribute.
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '"')
							this.inputState--;
						break;

					case 12:    // Single quote attribute.
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '\'')
							this.inputState -= 2;
						break;

					case 13:    // Third character in start of comment
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '-')
							this.inputState++;
						else if (ch == '[')
							this.inputState = 18;
						else
						{
							await this.ToError();
							return false;
						}
						break;

					case 14:    // Fourth character in start of comment
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '-')
							this.inputState++;
						else
						{
							await this.ToError();
							return false;
						}
						break;

					case 15:    // In comment
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '-')
							this.inputState++;
						break;

					case 16:    // Second character in end of comment
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '-')
							this.inputState++;
						else
							this.inputState--;
						break;

					case 17:    // Third character in end of comment
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '>')
							this.inputState = 5;
						else
							this.inputState -= 2;
						break;

					case 18:    // Fourth character in start of CDATA
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == 'C')
							this.inputState++;
						else
						{
							await this.ToError();
							return false;
						}
						break;

					case 19:    // Fifth character in start of CDATA
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == 'D')
							this.inputState++;
						else
						{
							await this.ToError();
							return false;
						}
						break;

					case 20:    // Sixth character in start of CDATA
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == 'A')
							this.inputState++;
						else
						{
							await this.ToError();
							return false;
						}
						break;

					case 21:    // Seventh character in start of CDATA
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == 'T')
							this.inputState++;
						else
						{
							await this.ToError();
							return false;
						}
						break;

					case 22:    // Eighth character in start of CDATA
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == 'A')
							this.inputState++;
						else
						{
							await this.ToError();
							return false;
						}
						break;

					case 23:    // Ninth character in start of CDATA
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '[')
							this.inputState++;
						else
						{
							await this.ToError();
							return false;
						}
						break;

					case 24:    // In CDATA
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == ']')
							this.inputState++;
						break;

					case 25:    // Second character in end of CDATA
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == ']')
							this.inputState++;
						else
							this.inputState--;
						break;

					case 26:    // Third character in end of CDATA
						this.fragment.Append(ch);
						if (++this.fragmentLength > MaxFragmentSize)
						{
							await this.ToError();
							return false;
						}
						else if (ch == '>')
							this.inputState = 5;
						else if (ch != ']')
							this.inputState -= 2;
						break;

					default:
						break;
				}
			}

			return Result;
		}

		private async Task ToError()
		{
			this.inputState = -1;
			this.state = XmppState.Error;

			await this.CallCallbacks();

			if (!(this.peer is null))
			{
				await this.peer.DisposeAsync();
				this.peer = null;
			}
		}

		private async Task ProcessStream(string Xml)
		{
			try
			{
				int i = Xml.IndexOf("?>");
				if (i >= 0)
					Xml = Xml[(i + 2)..].TrimStart();

				this.streamHeader = Xml;

				i = Xml.IndexOf(":stream");
				if (i < 0)
					this.streamFooter = "</stream>";
				else
					this.streamFooter = "</" + Xml[1..i] + ":stream>";

				XmlDocument Doc = XML.ParseXml(Xml + this.streamFooter, true);

				if (Doc.DocumentElement.LocalName != "stream")
					throw new XmppException("Invalid stream.", Doc.DocumentElement);

				XmlElement Stream = Doc.DocumentElement;

				this.version = XML.Attribute(Stream, "version", 0.0);
				this.streamId = XML.Attribute(Stream, "id");
				this.remoteFullJid = XML.Attribute(Stream, "from");

				if (this.version < 1.0)
					throw new XmppException("Version not supported.", Stream);

				if (this.parentFullJid != XML.Attribute(Stream, "to"))
					throw new XmppException("Invalid destination JID.", Stream);

				this.state = XmppState.Authenticating;

				string Header = "<?xml version='1.0'?><stream:stream xmlns='jabber:client' xmlns:stream='http://etherx.jabber.org/streams' from='" +
					XML.Encode(this.parentFullJid) + "' to='" + XML.Encode(this.remoteFullJid) + "' version='1.0'>";

				string Error;

				try
				{
					Error = this.parent.AuthenticatePeer(this.peer, this.remoteFullJid);
				}
				catch (Exception ex)
				{
					this.parent.Exception(ex);
					Error = ex.Message;
				}

				if (!string.IsNullOrEmpty(Error))
				{
					Header += "<stream:error><invalid-from xmlns='urn:ietf:params:xml:ns:xmpp-streams'/>" +
						"<text xmlns='urn:ietf:params:xml:ns:xmpp-streams'>" + XML.Encode(Error) +
						"</text></stream:error></stream:stream>";

					this.headerSent = true;
					await this.SendAsync(Header, (Sender, e) =>
					{
						return this.ToError();
					}, null);

					return;
				}

				// Register the peer before responding. Once the remote peer receives the
				// response header, it considers the connection established, and may ask
				// this side for it. A request arriving before registration would otherwise
				// create a second, competing connection. Until the XMPP client is created
				// below, such requests are queued as callbacks.
				this.parent.PeerAuthenticated(this);

				if (!this.headerSent)
				{
					this.headerSent = true;
					await this.SendAsync(Header);
				}

				XmppClient Client = new XmppClient(this, XmppState.Connected, Header, "</stream:stream>", this.parentFullJid,
					typeof(XmppServerlessMessaging).Assembly)
				{
					SendFromAddress = true,
					EnforceE2ee = true
				};

				await this.parent.NewXmppClient(Client, this.parentFullJid, this.remoteFullJid);

				Client.OnStateChanged += this.XmppClient_OnStateChanged;

				// Publish the client, and report the connection as established, only when it is ready
				// for use. Requests for the connection made before this point are queued as callbacks.
				// If the peer connection closed while the client was being created, the client is
				// disposed instead, as nothing can be sent or received through it.
				bool Closed;

				lock (this.callbackSynch)
				{
					Closed = this.closed;

					if (!Closed)
					{
						this.xmppClient = Client;
						this.state = XmppState.Connected;
					}
				}

				if (Closed)
					await DisposeClosedClient(Client);

				await this.CallCallbacks();
			}
			catch (Exception ex)
			{
				this.parent.Exception(ex);
				await this.ToError();
			}
		}

		private async Task XmppClient_OnStateChanged(object _, XmppState NewState)
		{
			this.state = NewState;

			if (NewState == XmppState.Connected)
				await this.CallCallbacks();
			else if (NewState == XmppState.Error || NewState == XmppState.Offline)
			{
				this.parent?.PeerClosed(this);

				if (!(this.xmppClient is null))
				{
					await this.xmppClient.DisposeAsync();
					this.xmppClient = null;
				}

				await this.CallCallbacks();
			}
		}

		/// <summary>
		/// Current connection state.
		/// </summary>
		public XmppState State
		{
			get
			{
				if (!(this.xmppClient is null))
					return this.xmppClient.State;
				else
					return this.state;
			}
		}

		internal bool HeaderSent
		{
			get => this.headerSent;
			set => this.headerSent = value;
		}

		/// <summary>
		/// Peer-to-peer connection object.
		/// </summary>
		public PeerConnection Peer
		{
			get => this.peer;
			internal set
			{
				this.RemoveHandlers();
				this.peer = value;
				this.AddPeerHandlers();
			}
		}

		/// <summary>
		/// XMPP client.
		/// </summary>
		public XmppClient XmppClient => this.xmppClient;

		/// <summary>
		/// Parent object.
		/// </summary>
		public XmppServerlessMessaging Parent => this.parent;

		/// <summary>
		/// Remote Full JID
		/// </summary>
		public string RemoteFullJid => this.remoteFullJid;

		internal bool HasCallbacks
		{
			get { return !(this.callbacks is null); }
		}

		internal void ClearCallbacks()
		{
			lock (this.callbackSynch)
			{
				this.callbacks = null;
			}
		}

		internal async Task CallCallbacks()
		{
			LinkedList<KeyValuePair<EventHandlerAsync<PeerConnectionEventArgs>, object>> Callbacks;
			XmppClient Client;

			lock (this.callbackSynch)
			{
				Callbacks = this.callbacks;
				this.callbacks = null;
				Client = this.xmppClient;
			}

			if (!(Callbacks is null))
			{
				foreach (KeyValuePair<EventHandlerAsync<PeerConnectionEventArgs>, object> P in Callbacks)
					await P.Key.Raise(this, new PeerConnectionEventArgs(Client, P.Value, this.parentFullJid, this.remoteFullJid));
			}
		}

		private async Task<bool> ProcessFragment(string Xml)
		{
			bool Result;
			TextEventHandler h = this.OnTextReceived;

			if (h is null)
				Result = false;
			else
			{
				try
				{
					Result = await h(this, Xml);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
					Result = false;
				}

				//if (Result && !(this.callbacks is null))
				//	this.CallCallbacks();
			}

			return Result;
		}

		private async Task Peer_OnClosed(object Sender, EventArgs e)
		{
			XmppClient Client;

			this.parent?.PeerClosed(this);
			this.parent = null;
			this.peer = null;

			lock (this.callbackSynch)
			{
				this.closed = true;
				Client = this.xmppClient;
				this.xmppClient = null;
			}

			if (!(Client is null))
				await DisposeClosedClient(Client);

			if (!(this.callbacks is null))
				await this.CallCallbacks();
		}

		/// <summary>
		/// Disposes of an XMPP client whose peer connection has closed. Nothing can be sent or
		/// received through the client anymore. Disposing it reports it offline, fails its pending
		/// requests, and raises its <see cref="XmppClient.OnDisposed"/> event, so its owner can
		/// release it. Otherwise it would remain connected, and silently drop everything sent
		/// through it.
		/// </summary>
		/// <param name="Client">XMPP client.</param>
		private static async Task DisposeClosedClient(XmppClient Client)
		{
			try
			{
				await Client.OfflineAndDisposeAsync(true);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// CLoses the connection.
		/// </summary>
		public async Task Close()
		{
			if (!(this.peer is null))
			{
				try
				{
					await this.peer.DisposeAsync();
				}
				catch (Exception)
				{
					// Ignore.
				}

				this.peer = null;
			}

			if (!(this.xmppClient is null))
			{
				try
				{
					await this.xmppClient.OfflineAndDisposeAsync(true);
				}
				catch (Exception)
				{
					// Ignore.
				}

				this.xmppClient = null;
			}
		}

		private async Task Peer_OnSent(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			TextEventHandler h = this.OnTextSent;
			if (!(h is null))
			{
				try
				{
					string s = this.encoding.GetString(Buffer, Offset, Count);
					await h(this, s);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}
		}

		/// <summary>
		/// Sends a packet.
		/// </summary>
		/// <param name="Packet"></param>
		public Task<bool> SendAsync(string Packet)
		{
			return this.SendAsync(Packet, null, null);
		}

		/// <summary>
		/// Sends a packet.
		/// </summary>
		/// <param name="Packet"></param>
		/// <param name="Callback">Optional method to call when packet has been sent.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task<bool> SendAsync(string Packet, EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			PeerConnection Peer = this.peer;

			if (Peer is null)
				return this.NotSent(Callback, State);

			byte[] Data = this.encoding.GetBytes(Packet);

			Peer.SendTcp(true, Data, Callback, State);
			this.lastActivity = DateTime.Now;

			return Task.FromResult(true);
		}

		/// <summary>
		/// Reports a packet as not sent, as there is no peer connection to send it on. The
		/// callback is still called, so that a sender waiting for it is not left waiting.
		/// </summary>
		/// <param name="Callback">Optional method to call when packet has been sent.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		/// <returns>false, as the packet was not sent.</returns>
		private async Task<bool> NotSent(EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			if (!(Callback is null))
				await Callback.Raise(this, new DeliveryEventArgs(State, false));

			return false;
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		[Obsolete("Use DisposeAsync()")]
		public void Dispose()
		{
			this.DisposeAsync().Wait();
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public Task DisposeAsync()
		{
			return this.Close();
		}

		/// <summary>
		/// Seconds since object was active.
		/// </summary>
		public double AgeSeconds
		{
			get
			{
				return (DateTime.Now - this.lastActivity).TotalSeconds;
			}
		}
	}
}
