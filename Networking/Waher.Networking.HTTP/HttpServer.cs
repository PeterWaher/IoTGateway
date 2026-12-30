using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
#if WINDOWS_UWP
using Windows.Networking;
using Windows.Networking.Connectivity;
using Windows.Networking.Sockets;
#else
using System.Security.Authentication;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
#endif
using Waher.Content;
using Waher.Events;
using Waher.Events.Statistics;
using Waher.Networking.HTTP.Authentication;
using Waher.Networking.HTTP.HeaderFields;
using Waher.Networking.HTTP.HTTP2;
using Waher.Networking.HTTP.Interfaces;
using Waher.Networking.HTTP.TransferEncodings;
using Waher.Networking.HTTP.Vanity;
using Waher.Networking.Sniffers;
using Waher.Runtime.Cache;
using Waher.Runtime.IO;
using Waher.Script;
using Waher.Script.Objects;
using Waher.Security;

namespace Waher.Networking.HTTP
{
	/// <summary>
	/// Implements an HTTP server.
	/// </summary>
	public class HttpServer : CommunicationLayer, IDisposableAsync, IResourceMap
#if !WINDOWS_UWP
		, ITlsCertificateEndpoint
#endif
	{
		/// <summary>
		/// Default HTTP Port (80).
		/// </summary>
		public const int DefaultHttpPort = 80;

		/// <summary>
		/// Default HTTPS port (443).
		/// </summary>
		public const int DefaultHttpsPort = 443;

		/// <summary>
		/// Default Connection backlog (10).
		/// </summary>
		public const int DefaultConnectionBacklog = BinaryTcpServer.DefaultC2SConnectionBacklog;

		/// <summary>
		/// Default buffer size (16384).
		/// </summary>
		public const int DefaultBufferSize = 16384;

		/// <summary>
		/// Default maximum size of the content of a request from a client that has not logged in (32 MB).
		/// </summary>
		public const long DefaultMaxAnonymousContentSize = 32 * 1024 * 1024;

		/// <summary>
		/// Maximum size of the content of requests kept in memory at the same time (128 MB).
		/// </summary>
		private const long maxContentInMemory = 128 * 1024 * 1024;

		/// <summary>
		/// Maximum size of posted content that clients that have not logged in can leave in their sessions (64 MB).
		/// </summary>
		private const long maxPostedContent = 64 * 1024 * 1024;

		private static readonly RandomNumberGenerator rnd = RandomNumberGenerator.Create();

#if WINDOWS_UWP
		private LinkedList<KeyValuePair<StreamSocketListener, Guid>> listeners = new LinkedList<KeyValuePair<StreamSocketListener, Guid>>();
#else
		private LinkedList<KeyValuePair<TcpListener, bool>> listeners = new LinkedList<KeyValuePair<TcpListener, bool>>();
		private X509Certificate serverCertificate;
		private Dictionary<int, KeyValuePair<ClientCertificates, bool>> portSpecificMTlsSettings;
		private ClientCertificates clientCertificates = ClientCertificates.NotUsed;
		private bool trustClientCertificates = false;
		private bool clientCertificateSettingsLocked = false;
#endif
		private readonly Dictionary<string, HttpResource> resources = new Dictionary<string, HttpResource>(StringComparer.CurrentCultureIgnoreCase);
		private readonly Dictionary<string, HttpReverseProxyResource> domainProxies = new Dictionary<string, HttpReverseProxyResource>(StringComparer.CurrentCultureIgnoreCase);
		private TimeSpan sessionTimeout = TimeSpan.FromMinutes(20);
		private TimeSpan requestTimeout = TimeSpan.FromMinutes(2);
		private Cache<HttpRequest, RequestInfo> currentRequests;
		private Cache<string, SessionVariables> sessions;
		private readonly IdempotencyCache idempotentRequests = new IdempotencyCache(64 * 1024 * 1024);
		private readonly IdempotencyCache senderIdempotentRequests = new IdempotencyCache(16 * 1024 * 1024);
		private readonly IdempotencyCache unverifiedIdempotentRequests = new IdempotencyCache(16 * 1024 * 1024);
		private readonly object contentSynch = new object();
		private readonly Queue<KeyValuePair<WeakReference<PostedInformation>, long>> postedContent = new Queue<KeyValuePair<WeakReference<PostedInformation>, long>>();
		private long maxAnonymousContentSize = DefaultMaxAnonymousContentSize;
		private long? maxAnonymousContentStored = null;
		private long contentInMemory = 0;
		private long postedContentSize = 0;
		private long anonymousContentStored = 0;
		private long anonymousContentLimit = 0;								// Calculated, if no limit has been set.
		private DateTime anonymousContentLimitCalculated = DateTime.MinValue;
		private DateTime anonymousContentRefused = DateTime.MinValue;		// When it was last logged.
		private string resourceOverride = null;
		private Regex resourceOverrideFilter = null;
		private readonly object statSynch = new object();
		private Dictionary<string, Statistic> callsPerMethod = new Dictionary<string, Statistic>();
		private Dictionary<string, Statistic> callsPerUserAgent = new Dictionary<string, Statistic>();
		private Dictionary<string, Statistic> callsPerFrom = new Dictionary<string, Statistic>();
		private Dictionary<string, Statistic> callsPerResource = new Dictionary<string, Statistic>();
		private readonly Dictionary<Guid, HttpClientConnection> connections = new Dictionary<Guid, HttpClientConnection>();
		private readonly Dictionary<int, bool> failedPorts = new Dictionary<int, bool>();
		private readonly VanityResources vanityResources = new VanityResources();
		private ILoginAuditor loginAuditor = null;
		private IWebApplicationFirewall webApplicationFirewall = null;
		private DateTime lastStat = DateTime.MinValue;
		private string eTagSalt = string.Empty;
		private string name = typeof(HttpServer).Namespace;
		private int[] httpPorts;
		private long nrBytesRx = 0;
		private long nrBytesTx = 0;
		private long nrCalls = 0;
#if !WINDOWS_UWP
		private readonly HashSet<BinaryTcpClient> tlsHandshakes = new HashSet<BinaryTcpClient>();	// Synchronized on connections.
		private readonly object portsSynch = new object();
		private int[] httpsPorts;
		private int? upgradePort = null;
#endif
		private bool disposed = false;
		private bool adaptToNetworkChanges;
		private bool hasProxyDomains = false;

		// HTTP/2 default settings

		private int http2InitialStreamWindowSize = ConnectionSettings.DefaultHttp2InitialConnectionWindowSize;
		private int http2InitialConnectionWindowSize = ConnectionSettings.DefaultHttp2InitialConnectionWindowSize;
		private int http2MaxFrameSize = ConnectionSettings.DefaultHttp2MaxFrameSize;
		private int http2MaxConcurrentStreams = ConnectionSettings.DefaultHttp2MaxConcurrentStreams;
		private int http2HeaderTableSize = ConnectionSettings.DefaultHttp2HeaderTableSize;
		private bool http2EnablePush = ConnectionSettings.DefaultHttp2EnablePush;
		private bool http2Enabled = true;
		private bool http2SettingsLocked = false;
		private bool http2NoRfc7540Priorities = false;
		private bool http2Profiling = false;

		#region Constructors

		/// <summary>
		/// Implements an HTTPS server.
		/// </summary>
		/// <param name="Sniffers">Sniffers.</param>
		public HttpServer(params ISniffer[] Sniffers)
#if WINDOWS_UWP
			: this(new int[] { DefaultHttpPort }, false, Sniffers)
#else
			: this(new int[] { DefaultHttpPort }, null, null, false, Sniffers)
#endif
		{
		}

		/// <summary>
		/// Implements an HTTPS server.
		/// </summary>
		/// <param name="HttpPort">HTTP Port</param>
		/// <param name="Sniffers">Sniffers.</param>
		public HttpServer(int HttpPort, params ISniffer[] Sniffers)
#if WINDOWS_UWP
			: this(new int[] { HttpPort }, false, Sniffers)
#else
			: this(new int[] { HttpPort }, null, null, false, Sniffers)
#endif
		{
		}

#if !WINDOWS_UWP
		/// <summary>
		/// Implements an HTTPS server.
		/// </summary>
		/// <param name="ServerCertificate">Server certificate identifying the domain of the server.</param>
		/// <param name="Sniffers">Sniffers.</param>
		public HttpServer(X509Certificate ServerCertificate, params ISniffer[] Sniffers)
			: this(new int[] { DefaultHttpPort }, new int[] { DefaultHttpsPort }, ServerCertificate, false, Sniffers)
		{
		}

		/// <summary>
		/// Implements an HTTPS server.
		/// </summary>
		/// <param name="HttpPort">HTTP Port</param>
		/// <param name="HttpsPort">HTTPS Port</param>
		/// <param name="ServerCertificate">Server certificate identifying the domain of the server.</param>
		/// <param name="Sniffers">Sniffers.</param>
		public HttpServer(int HttpPort, int HttpsPort, X509Certificate ServerCertificate, params ISniffer[] Sniffers)
			: this(new int[] { HttpPort }, new int[] { HttpsPort }, ServerCertificate, false, Sniffers)
		{
		}
#endif

#if WINDOWS_UWP
		/// <summary>
		/// Implements an HTTPS server.
		/// </summary>
		/// <param name="HttpPorts">HTTP Ports</param>
		/// <param name="Sniffers">Sniffers.</param>
		public HttpServer(int[] HttpPorts, params ISniffer[] Sniffers)
			: this(HttpPorts, false, Sniffers)
		{
		}

		/// <summary>
		/// Implements an HTTPS server.
		/// </summary>
		/// <param name="HttpPorts">HTTP Ports</param>
		/// <param name="AdaptToNetworkChanges">If the server is to adapt to network changes automatically.</param>
		/// <param name="Sniffers">Sniffers.</param>
		public HttpServer(int[] HttpPorts, bool AdaptToNetworkChanges, params ISniffer[] Sniffers)
#else
		/// <summary>
		/// Implements an HTTPS server.
		/// </summary>
		/// <param name="HttpPorts">HTTP Ports</param>
		/// <param name="Sniffers">Sniffers.</param>
		/// <param name="HttpsPorts">HTTPS Ports</param>
		/// <param name="ServerCertificate">Server certificate identifying the domain of the server.</param>
		public HttpServer(int[] HttpPorts, int[] HttpsPorts, X509Certificate ServerCertificate, params ISniffer[] Sniffers)
			: this(HttpPorts, HttpsPorts, ServerCertificate, false, Sniffers)
		{
		}

		/// <summary>
		/// Implements an HTTPS server.
		/// </summary>
		/// <param name="HttpPorts">HTTP Ports</param>
		/// <param name="HttpsPorts">HTTPS Ports</param>
		/// <param name="ServerCertificate">Server certificate identifying the domain of the server.</param>
		/// <param name="AdaptToNetworkChanges">If the server is to adapt to network changes automatically.</param>
		/// <param name="Sniffers">Sniffers.</param>
		public HttpServer(int[] HttpPorts, int[] HttpsPorts, X509Certificate ServerCertificate, bool AdaptToNetworkChanges,
			params ISniffer[] Sniffers)
			: this(HttpPorts, HttpsPorts, ServerCertificate, AdaptToNetworkChanges, ClientCertificates.NotUsed, false, null, false, Sniffers)
		{
		}

		/// <summary>
		/// Implements an HTTPS server.
		/// </summary>
		/// <param name="HttpPorts">HTTP Ports</param>
		/// <param name="HttpsPorts">HTTPS Ports</param>
		/// <param name="ServerCertificate">Server certificate identifying the domain of the server.</param>
		/// <param name="AdaptToNetworkChanges">If the server is to adapt to network changes automatically.</param>
		/// <param name="ClientCertificates">If client certificates are not used, optional or required.</param>
		/// <param name="TrustClientCertificates">If client certificates should be trusted, even if they do not validate.</param>
		/// <param name="PortSpecificSettings">Port-specific mTLS settings.</param>
		/// <param name="LockSettings">If client certificate settings should be locked.</param>
		/// <param name="Sniffers">Sniffers.</param>
		public HttpServer(int[] HttpPorts, int[] HttpsPorts, X509Certificate ServerCertificate, bool AdaptToNetworkChanges,
			ClientCertificates ClientCertificates, bool TrustClientCertificates,
			Dictionary<int, KeyValuePair<ClientCertificates, bool>> PortSpecificSettings, bool LockSettings,
			params ISniffer[] Sniffers)
#endif
			: base(false, Sniffers)
		{
#if !WINDOWS_UWP
			this.serverCertificate = ServerCertificate;
			this.clientCertificates = ClientCertificates;
			this.trustClientCertificates = TrustClientCertificates;
			this.portSpecificMTlsSettings = PortSpecificSettings;
			this.clientCertificateSettingsLocked = LockSettings;
#endif
			this.sessions = new Cache<string, SessionVariables>(int.MaxValue, TimeSpan.MaxValue, this.sessionTimeout, true);
			this.sessions.Removed += this.Sessions_Removed;

			this.currentRequests = new Cache<HttpRequest, RequestInfo>(int.MaxValue, TimeSpan.MaxValue, this.requestTimeout, true);
			this.currentRequests.Removed += this.CurrentRequests_Removed;

			this.lastStat = DateTime.UtcNow;
			this.adaptToNetworkChanges = AdaptToNetworkChanges;

			this.httpPorts = Array.Empty<int>();

#if WINDOWS_UWP
			Task _ = this.AddHttpPorts(HttpPorts);

			if (this.adaptToNetworkChanges)
				NetworkInformation.NetworkStatusChanged += this.NetworkChange_NetworkAddressChanged;
#else
			this.AddHttpPorts(HttpPorts);
			this.httpsPorts = Array.Empty<int>();
			this.AddHttpsPorts(HttpsPorts);

			if (this.adaptToNetworkChanges)
				NetworkChange.NetworkAddressChanged += this.NetworkChange_NetworkAddressChanged;
#endif
		}

#if WINDOWS_UWP
		private void NetworkChange_NetworkAddressChanged(object sender)
		{
			Task _ = this.NetworkChanged();
		}

		/// <summary>
		/// Adapts the server to changes in the network. This method can be called automatically by calling the constructor accordingly.
		/// </summary>
		public async Task NetworkChanged()
#else
		private void NetworkChange_NetworkAddressChanged(object Sender, EventArgs e)
		{
			this.NetworkChanged();
		}

		/// <summary>
		/// Adapts the server to changes in the network. This method can be called automatically by calling the constructor accordingly.
		/// </summary>
		public async void NetworkChanged()
#endif
		{
			try
			{
#if WINDOWS_UWP
				int[] HttpPorts = this.httpPorts;
				this.httpPorts = Array.Empty<int>();
				this.failedPorts.Clear();

				LinkedList<KeyValuePair<StreamSocketListener, Guid>> Listeners = this.listeners;
				this.listeners = new LinkedList<KeyValuePair<StreamSocketListener, Guid>>();

				foreach (KeyValuePair<StreamSocketListener, Guid> P in Listeners)
				{
					try
					{
						P.Key.Dispose();
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}

				await this.AddHttpPorts(HttpPorts, Listeners);
#else
				lock (this.portsSynch)  // Changes can overlap, for instance when the computer wakes up from sleep.
				{
					if (this.disposed)
						return;

					int[] HttpPorts = this.httpPorts;
					this.httpPorts = Array.Empty<int>();

					int[] HttpsPorts = this.httpsPorts;
					this.httpsPorts = Array.Empty<int>();

					LinkedList<KeyValuePair<TcpListener, bool>> Listeners = this.listeners;
					this.listeners = new LinkedList<KeyValuePair<TcpListener, bool>>();
					this.failedPorts.Clear();

					foreach (KeyValuePair<TcpListener, bool> P in Listeners)
					{
						try
						{
							P.Key.Stop();
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
						}
					}

					this.AddHttpPorts(HttpPorts, Listeners);
					this.AddHttpsPorts(HttpsPorts, Listeners);
				}
#endif
				await this.OnNetworkChanged.Raise(this, EventArgs.Empty);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Event raised when the network has been changed.
		/// </summary>
		public event EventHandlerAsync OnNetworkChanged = null;

		/// <summary>
		/// If the server is to adapt to network changes automatically.
		/// </summary>
		public bool AdaptToNetworkChanges
		{
			get => this.adaptToNetworkChanges;

			set
			{
				if (value != this.adaptToNetworkChanges)
				{
					this.adaptToNetworkChanges = value;

					if (value)
					{
#if WINDOWS_UWP
						NetworkInformation.NetworkStatusChanged += this.NetworkChange_NetworkAddressChanged;
#else
						NetworkChange.NetworkAddressChanged += this.NetworkChange_NetworkAddressChanged;
#endif
					}
					else
					{
#if WINDOWS_UWP
						NetworkInformation.NetworkStatusChanged -= this.NetworkChange_NetworkAddressChanged;
#else
						NetworkChange.NetworkAddressChanged -= this.NetworkChange_NetworkAddressChanged;
#endif
					}
				}
			}
		}

#if WINDOWS_UWP
		/// <summary>
		/// Opens additional HTTP ports, if not already open.
		/// </summary>
		/// <param name="HttpPorts">HTTP ports</param>
		public async Task AddHttpPorts(params int[] HttpPorts)
		{
			await this.AddHttpPorts(HttpPorts, null);
		}
#else
		/// <summary>
		/// Opens additional HTTP ports, if not already open.
		/// </summary>
		/// <param name="HttpPorts">HTTP ports</param>33
		public void AddHttpPorts(params int[] HttpPorts)
		{
			lock (this.portsSynch)
			{
				this.AddHttpPorts(HttpPorts, null);
			}
		}
#endif

#if WINDOWS_UWP
		private async Task AddHttpPorts(int[] HttpPorts, LinkedList<KeyValuePair<StreamSocketListener, Guid>> Listeners)
#else
		private void AddHttpPorts(int[] HttpPorts, LinkedList<KeyValuePair<TcpListener, bool>> Listeners)
#endif
		{
			if (HttpPorts is null)
				return;

			try
			{
#if WINDOWS_UWP
				StreamSocketListener Listener;

				foreach (ConnectionProfile Profile in NetworkInformation.GetConnectionProfiles())
				{
					if (Profile.GetNetworkConnectivityLevel() == NetworkConnectivityLevel.None)
						continue;

					foreach (int HttpPort in HttpPorts)
					{
						if (Array.IndexOf(this.httpPorts, HttpPort) >= 0)
							continue;

						Listener = null;

						LinkedListNode<KeyValuePair<StreamSocketListener, Guid>> Node;

						Node = Listeners?.First;
						while (!(Node is null))
						{
							StreamSocketListener L = Node.Value.Key;
							Guid AdapterId = Node.Value.Value;

							if (AdapterId == Profile.NetworkAdapter.NetworkAdapterId)
							{
								Listener = L;
								Listeners.Remove(Node);
								break;
							}

							Node = Node.Next;
						}

						if (Listener is null)
						{
							try
							{
								Listener = new StreamSocketListener();
								await Listener.BindServiceNameAsync(HttpPort.ToString(), SocketProtectionLevel.PlainSocket, Profile.NetworkAdapter);
								Listener.ConnectionReceived += this.Listener_ConnectionReceived;

								this.listeners.AddLast(new KeyValuePair<StreamSocketListener, Guid>(Listener, Profile.NetworkAdapter.NetworkAdapterId));
							}
							catch (Exception ex)
							{
								this.failedPorts[HttpPort] = true;
								Log.Exception(ex, Profile.ProfileName);
							}
						}
						else
							this.listeners.AddLast(new KeyValuePair<StreamSocketListener, Guid>(Listener, Profile.NetworkAdapter.NetworkAdapterId));
					}
				}
#else
				TcpListener Listener;

				foreach (NetworkInterface Interface in NetworkInterface.GetAllNetworkInterfaces())
				{
					if (Interface.OperationalStatus != OperationalStatus.Up)
						continue;

					IPInterfaceProperties Properties = Interface.GetIPProperties();

					foreach (UnicastIPAddressInformation UnicastAddress in Properties.UnicastAddresses)
					{
						if ((UnicastAddress.Address.AddressFamily == AddressFamily.InterNetwork && Socket.OSSupportsIPv4) ||
							(UnicastAddress.Address.AddressFamily == AddressFamily.InterNetworkV6 && Socket.OSSupportsIPv6))
						{
							foreach (int HttpPort in HttpPorts)
							{
								if (Array.IndexOf(this.httpPorts, HttpPort) >= 0)
									continue;

								Listener = null;

								LinkedListNode<KeyValuePair<TcpListener, bool>> Node;
								IPEndPoint DesiredEndpoint = new IPEndPoint(UnicastAddress.Address, HttpPort);

								Node = Listeners?.First;
								while (!(Node is null))
								{
									TcpListener L = Node.Value.Key;
									bool Tls = Node.Value.Value;

									if ((!Tls) && L.LocalEndpoint == DesiredEndpoint)
									{
										Listener = L;
										Listeners.Remove(Node);
										break;
									}

									Node = Node.Next;
								}

								if (Listener is null)
								{
									try
									{
										Listener = new TcpListener(UnicastAddress.Address, HttpPort);
										Listener.Start(DefaultConnectionBacklog);
										Task T = this.ListenForIncomingConnections(Listener, false, HttpPort, ClientCertificates.NotUsed, false);

										this.listeners.AddLast(new KeyValuePair<TcpListener, bool>(Listener, false));
									}
									catch (SocketException ex) when (this.adaptToNetworkChanges &&
										ex.SocketErrorCode == SocketError.AddressNotAvailable)
									{
										// Address cannot be used yet, or any more. Ports are reopened when it becomes available.
									}
									catch (SocketException)
									{
										this.failedPorts[HttpPort] = true;
										Log.Error("Unable to open HTTP port for listening.",
											new KeyValuePair<string, object>("Address", UnicastAddress.Address.ToString()),
											new KeyValuePair<string, object>("Port", HttpPort));
									}
									catch (Exception ex)
									{
										this.failedPorts[HttpPort] = true;
										Log.Exception(ex, UnicastAddress.Address.ToString() + ":" + HttpPort);
									}
								}
								else
									this.listeners.AddLast(new KeyValuePair<TcpListener, bool>(Listener, false));
							}
						}
					}
				}
#endif
				foreach (int HttpPort in HttpPorts)
				{
					if (Array.IndexOf(this.httpPorts, HttpPort) < 0)
					{
						int c = this.httpPorts.Length;
						Array.Resize(ref this.httpPorts, c + 1);
						this.httpPorts[c] = HttpPort;
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

#if !WINDOWS_UWP
		/// <summary>
		/// Opens additional HTTPS ports, if not already open.
		/// </summary>
		/// <param name="HttpsPorts">HTTP ports</param>
		public void AddHttpsPorts(params int[] HttpsPorts)
		{
			lock (this.portsSynch)
			{
				this.AddHttpsPorts(HttpsPorts, null);
			}
		}

		private void AddHttpsPorts(int[] HttpsPorts, LinkedList<KeyValuePair<TcpListener, bool>> Listeners)
		{
			if (HttpsPorts is null)
				return;

			try
			{
				TcpListener Listener;

				foreach (NetworkInterface Interface in NetworkInterface.GetAllNetworkInterfaces())
				{
					if (Interface.OperationalStatus != OperationalStatus.Up)
						continue;

					IPInterfaceProperties Properties = Interface.GetIPProperties();

					foreach (UnicastIPAddressInformation UnicastAddress in Properties.UnicastAddresses)
					{
						if ((UnicastAddress.Address.AddressFamily == AddressFamily.InterNetwork && Socket.OSSupportsIPv4) ||
							(UnicastAddress.Address.AddressFamily == AddressFamily.InterNetworkV6 && Socket.OSSupportsIPv6))
						{
							foreach (int HttpsPort in HttpsPorts)
							{
								if (Array.IndexOf(this.httpsPorts, HttpsPort) >= 0)
									continue;

								Listener = null;

								LinkedListNode<KeyValuePair<TcpListener, bool>> Node;
								IPEndPoint DesiredEndpoint = new IPEndPoint(UnicastAddress.Address, HttpsPort);

								Node = Listeners?.First;
								while (!(Node is null))
								{
									TcpListener L = Node.Value.Key;
									bool Tls = Node.Value.Value;

									if (Tls && L.LocalEndpoint == DesiredEndpoint)
									{
										Listener = L;
										Listeners.Remove(Node);
										break;
									}

									Node = Node.Next;
								}

								if (Listener is null)
								{
									try
									{
										this.GetMTlsSettings(HttpsPort, out ClientCertificates ClientCertificates, out bool TrustCertificates);

										Listener = new TcpListener(DesiredEndpoint);
										Listener.Start(DefaultConnectionBacklog);
										Task T = this.ListenForIncomingConnections(Listener, true, HttpsPort, ClientCertificates, TrustCertificates);

										this.listeners.AddLast(new KeyValuePair<TcpListener, bool>(Listener, true));
									}
									catch (SocketException ex) when (this.adaptToNetworkChanges &&
										ex.SocketErrorCode == SocketError.AddressNotAvailable)
									{
										// Address cannot be used yet, or any more. Ports are reopened when it becomes available.
									}
									catch (SocketException)
									{
										this.failedPorts[HttpsPort] = true;
										Log.Error("Unable to open HTTPS port for listening.",
											new KeyValuePair<string, object>("Address", UnicastAddress.Address.ToString()),
											new KeyValuePair<string, object>("Port", HttpsPort));
									}
									catch (Exception ex)
									{
										this.failedPorts[HttpsPort] = true;
										Log.Exception(ex, UnicastAddress.Address.ToString() + ":" + HttpsPort);
									}
								}
								else
									this.listeners.AddLast(new KeyValuePair<TcpListener, bool>(Listener, true));
							}
						}
					}
				}

				foreach (int HttpsPort in HttpsPorts)
				{
					if (Array.IndexOf(this.httpsPorts, HttpsPort) < 0)
					{
						int c = this.httpsPorts.Length;
						Array.Resize(ref this.httpsPorts, c + 1);
						this.httpsPorts[c] = HttpsPort;
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			this.upgradePort = null;
		}
#endif
		/// <summary>
		/// If object has been disposed.
		/// </summary>
		public bool Disposed => this.disposed;

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		[Obsolete("Use DisposeAsync instead.")]
		public void Dispose()
		{
			this.DisposeAsync().Wait();
		}

		/// <summary>
		/// <see cref="IDisposableAsync.DisposeAsync"/>
		/// </summary>
		public async Task DisposeAsync()
		{
			this.disposed = true;
#if WINDOWS_UWP
			NetworkInformation.NetworkStatusChanged -= this.NetworkChange_NetworkAddressChanged;
#else
			NetworkChange.NetworkAddressChanged -= this.NetworkChange_NetworkAddressChanged;
#endif

			if (!(this.listeners is null))
			{
#if WINDOWS_UWP
				LinkedList<KeyValuePair<StreamSocketListener, Guid>> Listeners = this.listeners;
				this.listeners = null;

				foreach (KeyValuePair<StreamSocketListener, Guid> Listener in Listeners)
				{
					try
					{
						Listener.Key.Dispose();
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}
#else
				LinkedList<KeyValuePair<TcpListener, bool>> Listeners;

				lock (this.portsSynch)
				{
					Listeners = this.listeners;
					this.listeners = null;
				}

				foreach (KeyValuePair<TcpListener, bool> Listener in Listeners)
				{
					try
					{
						Listener.Key.Stop();
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}
#endif
			}

#if !WINDOWS_UWP
			BinaryTcpClient[] Handshakes;

			lock (this.connections)
			{
				Handshakes = new BinaryTcpClient[this.tlsHandshakes.Count];
				this.tlsHandshakes.CopyTo(Handshakes);
				this.tlsHandshakes.Clear();
			}

			foreach (BinaryTcpClient Client in Handshakes)
			{
				try
				{
					await Client.DisposeAsync();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}
#endif
			HttpClientConnection[] Connections = this.GetConnections(true);

			foreach (HttpClientConnection Connection in Connections)
			{
				try
				{
					await this.Remove(Connection);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				try
				{
					await Connection.DisposeAsync();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}

			try
			{
				this.sessions?.Dispose();
				this.sessions = null;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			try
			{
				this.currentRequests?.Dispose();
				this.currentRequests = null;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			this.idempotentRequests.Dispose();
			this.senderIdempotentRequests.Dispose();
			this.unverifiedIdempotentRequests.Dispose();

			foreach (HttpResource Resource in this.resources.Values)
			{
				try
				{
					if (Resource is IDisposableAsync AsyncDisposable)
						await AsyncDisposable.DisposeAsync();
					else if (Resource is IDisposable Disposable)
						Disposable.Dispose();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}

			this.resources.Clear();
		}

		/// <summary>
		/// Ports successfully opened.
		/// </summary>
		public int[] OpenPorts => this.GetPorts(true, true);

		/// <summary>
		/// HTTP Ports successfully opened.
		/// </summary>
		public int[] OpenHttpPorts => this.GetPorts(true, false);

		/// <summary>
		/// HTTPS Ports successfully opened.
		/// </summary>
		public int[] OpenHttpsPorts => this.GetPorts(false, true);

		/// <summary>
		/// IP Addresses receiving requests on.
		/// </summary>
		public IPAddress[] LocalIpAddresses
		{
			get
			{
				Dictionary<IPAddress, bool> Addresses = new Dictionary<IPAddress, bool>();

#if WINDOWS_UWP
				foreach (HostName HostName in NetworkInformation.GetHostNames())
				{
					if ((HostName.Type == HostNameType.Ipv4 || HostName.Type == HostNameType.Ipv6) &&
						!(HostName.IPInformation?.NetworkAdapter is null) &&
						IPAddress.TryParse(HostName.CanonicalName, out IPAddress Addr))
					{
						Addresses[Addr] = true;
					}
				}
#else
				lock (this.portsSynch)
				{
					if (!(this.listeners is null))
					{
						foreach (KeyValuePair<TcpListener, bool> P in this.listeners)
						{
							if (P.Key.LocalEndpoint is IPEndPoint Endpoint)
								Addresses[Endpoint.Address] = true;
						}
					}
				}
#endif
				IPAddress[] Result = new IPAddress[Addresses.Count];
				Addresses.Keys.CopyTo(Result, 0);
				return Result;
			}
		}

		/// <summary>
		/// Salt value used when calculating ETag values.
		/// </summary>
		public string ETagSalt => this.eTagSalt;

		/// <summary>
		/// Sets a new salt value used when calculating ETag values.
		/// </summary>
		public async Task SetETagSalt(string NewSalt)
		{
			if (this.eTagSalt != NewSalt)
			{
				this.eTagSalt = NewSalt;

				await this.ETagSaltChanged.Raise(this, EventArgs.Empty);
			}
		}

		/// <summary>
		/// Server name. This string will be shown on the Server header field if nothing else is provided. If it is blank,
		/// the server header field will be omitted.
		/// </summary>
		public string Name
		{
			get => this.name;
			set => this.name = value;
		}

		/// <summary>
		/// Event raised when the <see cref="ETagSalt"/> value has changed.
		/// </summary>
		public event EventHandlerAsync ETagSaltChanged = null;

		/// <summary>
		/// Gets open ports
		/// </summary>
		/// <param name="Http">If HTTP ports should be included.</param>
		/// <param name="Https">If HTTPs ports should be included.</param>
		/// <returns>Open ports.</returns>
		public int[] GetPorts(bool Http, bool Https)
		{
			SortedDictionary<int, bool> Open = new SortedDictionary<int, bool>();

#if WINDOWS_UWP
			if (!(this.listeners is null))
			{
				foreach (KeyValuePair<StreamSocketListener, Guid> Listener in this.listeners)
				{
					if (Http)
					{
						if (int.TryParse(Listener.Key.Information.LocalPort, out int i) && !this.failedPorts.ContainsKey(i))
							Open[i] = true;
					}
				}
			}
#else
			lock (this.portsSynch)
			{
				if (!(this.listeners is null))
				{
					IPEndPoint IPEndPoint;

					foreach (KeyValuePair<TcpListener, bool> Listener in this.listeners)
					{
						if ((Listener.Value && Https) || ((!Listener.Value) && Http))
						{
							IPEndPoint = Listener.Key.LocalEndpoint as IPEndPoint;
							if (!(IPEndPoint is null) && !this.failedPorts.ContainsKey(IPEndPoint.Port))
								Open[IPEndPoint.Port] = true;
						}
					}
				}
			}
#endif

			int[] Result = new int[Open.Count];
			Open.Keys.CopyTo(Result, 0);

			return Result;
		}

#if !WINDOWS_UWP
		internal int? UpgradePort
		{
			get
			{
				if (this.upgradePort.HasValue)
					return this.upgradePort;

				if (this.serverCertificate is null)
					return null;

				int? Result = null;
				int Port;

				lock (this.portsSynch)
				{
					if (!(this.listeners is null))
					{
						IPEndPoint IPEndPoint;

						foreach (KeyValuePair<TcpListener, bool> Listener in this.listeners)
						{
							if (Listener.Value)
							{
								IPEndPoint = Listener.Key.LocalEndpoint as IPEndPoint;
								if (!(IPEndPoint is null) && !this.failedPorts.ContainsKey(Port = IPEndPoint.Port))
								{
									if (Port == DefaultHttpsPort || !Result.HasValue)
										Result = Port;
								}
							}
						}
					}

					this.upgradePort = Result;
				}

				return Result;
			}
		}

		/// <summary>
		/// Updates the server certificate
		/// </summary>
		/// <param name="ServerCertificate">Server Certificate.</param>
		public void UpdateCertificate(X509Certificate ServerCertificate)
		{
			this.serverCertificate = ServerCertificate;
			this.upgradePort = null;
		}

		/// <summary>
		/// Configures Mutual-TLS capabilities of the server. Affects all connections, all resources.
		/// </summary>
		/// <param name="ClientCertificates">If client certificates are not used, optional or required.</param>
		/// <param name="TrustClientCertificates">If client certificates should be trusted, even if they do not validate.</param>
		/// <param name="LockSettings">If client certificate settings should be locked.</param>
		public void ConfigureMutualTls(ClientCertificates ClientCertificates, bool TrustClientCertificates, bool LockSettings)
		{
			this.ConfigureMutualTls(ClientCertificates, TrustClientCertificates, null, LockSettings);
		}

		/// <summary>
		/// Configures Mutual-TLS capabilities of the server. Affects all connections, all resources.
		/// </summary>
		/// <param name="ClientCertificates">If client certificates are not used, optional or required.</param>
		/// <param name="TrustClientCertificates">If client certificates should be trusted, even if they do not validate.</param>
		/// <param name="PortSpecificSettings">Port-specific mTLS settings.</param>
		/// <param name="LockSettings">If client certificate settings should be locked.</param>
		public void ConfigureMutualTls(ClientCertificates ClientCertificates, bool TrustClientCertificates,
			Dictionary<int, KeyValuePair<ClientCertificates, bool>> PortSpecificSettings, bool LockSettings)
		{
			if (this.clientCertificateSettingsLocked)
				throw new InvalidOperationException("Mutual TLS settings locked.");

			this.clientCertificates = ClientCertificates;
			this.trustClientCertificates = TrustClientCertificates;
			this.portSpecificMTlsSettings = PortSpecificSettings;
			this.clientCertificateSettingsLocked = LockSettings;
		}

		/// <summary>
		/// If client certificates are not used by default, optional or required.
		/// </summary>
		public ClientCertificates ClientCertificates => this.clientCertificates;

		/// <summary>
		/// If client certificates should be trusted by default, even if they do not validate.
		/// </summary>
		public bool TrustClientCertificates => this.trustClientCertificates;

		/// <summary>
		/// Gets mTLS settings for a given port number.
		/// </summary>
		/// <param name="Port">Port number.</param>
		/// <param name="ClientCertificates">How to configure mTLS for the corresponding port number.</param>
		/// <param name="TrustClientCertificates">If client certificates are to be trusted by default.</param>
		public void GetMTlsSettings(int Port, out ClientCertificates ClientCertificates, out bool TrustClientCertificates)
		{
			if (!(this.portSpecificMTlsSettings is null) && this.portSpecificMTlsSettings.TryGetValue(Port,
				out KeyValuePair<ClientCertificates, bool> P))
			{
				ClientCertificates = P.Key;
				TrustClientCertificates = P.Value;
			}
			else
			{
				ClientCertificates = this.clientCertificates;
				TrustClientCertificates = this.trustClientCertificates;
			}
		}
#endif

		/// <summary>
		/// Generates a set of random bytes.
		/// </summary>
		/// <param name="Nr">Number of bytes to generate.</param>
		/// <returns>Random bytes.</returns>
		public static byte[] NextBytes(int Nr)
		{
			byte[] Bin = new byte[Nr];

			lock (rnd)
			{
				rnd.GetBytes(Bin);
			}

			return Bin;
		}

		#endregion

		#region HTTP/2 Properties

		/// <summary>
		/// HTTP/2: Enabled or not.
		/// </summary>
		public bool Http2Enabled => this.http2Enabled;

		/// <summary>
		/// HTTP/2: Initial stream window size.
		/// </summary>
		public int Http2InitialStreamWindowSize => this.http2InitialStreamWindowSize;

		/// <summary>
		/// HTTP/2: Initial connection window size.
		/// </summary>
		public int Http2InitialConnectionWindowSize => this.http2InitialConnectionWindowSize;

		/// <summary>
		/// HTTP/2: Maximum frame size.
		/// </summary>
		public int Http2MaxFrameSize => this.http2MaxFrameSize;

		/// <summary>
		/// HTTP/2: Maximum number of concurrent streams.
		/// </summary>
		public int Http2MaxConcurrentStreams => this.http2MaxConcurrentStreams;

		/// <summary>
		/// HTTP/2: Header table size.
		/// </summary>
		public int Http2HeaderTableSize => this.http2HeaderTableSize;

		/// <summary>
		/// HTTP/2: If push promises are enabled.
		/// </summary>
		public bool Http2EnablePush => this.http2EnablePush;

		/// <summary>
		/// HTTP/2: If RFC 7540 priorities are obsoleted, as defined in RFC 9218:
		/// https://www.rfc-editor.org/rfc/rfc9218.html
		/// </summary>
		public bool Http2NoRfc7540Priorities => this.http2NoRfc7540Priorities;

		/// <summary>
		/// HTTP/2 connection settings (SETTINGS).
		/// </summary>
		/// <param name="InitialStreamWindowSize">Initial stream window size.</param>
		/// <param name="InitialConnectionWindowSize">Initial connection window size.</param>
		/// <param name="MaxFrameSize">Maximum frame size.</param>
		/// <param name="MaxConcurrentStreams">Maximum number of concurrent streams.</param>
		/// <param name="HeaderTableSize">Header table size.</param>
		/// <param name="EnablePush">If push promises are enabled.</param>
		/// <param name="NoRfc7540Priorities">If RFC 7540 priorities are obsoleted.</param>
		/// <param name="Lock">If settings are to be locked.</param>
		public void SetHttp2ConnectionSettings(int InitialStreamWindowSize,
			int InitialConnectionWindowSize, int MaxFrameSize, int MaxConcurrentStreams,
			int HeaderTableSize, bool EnablePush, bool NoRfc7540Priorities, bool Lock)
		{
			this.SetHttp2ConnectionSettings(true, InitialStreamWindowSize,
				InitialConnectionWindowSize, MaxFrameSize, MaxConcurrentStreams,
				HeaderTableSize, EnablePush, NoRfc7540Priorities, Lock);
		}

		/// <summary>
		/// HTTP/2 connection settings (SETTINGS).
		/// </summary>
		/// <param name="Http2Enabled">If HTTP/2 is enabled or not.</param>
		/// <param name="InitialStreamWindowSize">Initial stream window size.</param>
		/// <param name="InitialConnectionWindowSize">Initial connection window size.</param>
		/// <param name="MaxFrameSize">Maximum frame size.</param>
		/// <param name="MaxConcurrentStreams">Maximum number of concurrent streams.</param>
		/// <param name="HeaderTableSize">Header table size.</param>
		/// <param name="EnablePush">If push promises are enabled.</param>
		/// <param name="NoRfc7540Priorities">If RFC 7540 priorities are obsoleted.</param>
		/// <param name="Lock">If settings are to be locked.</param>
		public void SetHttp2ConnectionSettings(bool Http2Enabled, int InitialStreamWindowSize,
			int InitialConnectionWindowSize, int MaxFrameSize, int MaxConcurrentStreams,
			int HeaderTableSize, bool EnablePush, bool NoRfc7540Priorities, bool Lock)
		{
			this.SetHttp2ConnectionSettings(Http2Enabled, InitialStreamWindowSize,
				InitialConnectionWindowSize, MaxFrameSize, MaxConcurrentStreams,
				HeaderTableSize, EnablePush, NoRfc7540Priorities, false, Lock);
		}

		/// <summary>
		/// HTTP/2 connection settings (SETTINGS).
		/// </summary>
		/// <param name="Http2Enabled">If HTTP/2 is enabled or not.</param>
		/// <param name="InitialStreamWindowSize">Initial stream window size.</param>
		/// <param name="InitialConnectionWindowSize">Initial connection window size.</param>
		/// <param name="MaxFrameSize">Maximum frame size.</param>
		/// <param name="MaxConcurrentStreams">Maximum number of concurrent streams.</param>
		/// <param name="HeaderTableSize">Header table size.</param>
		/// <param name="EnablePush">If push promises are enabled.</param>
		/// <param name="NoRfc7540Priorities">If RFC 7540 priorities are obsoleted.</param>
		/// <param name="Profiling">Enables HTTP/2 connection profiling for performance analysis.</param>
		/// <param name="Lock">If settings are to be locked.</param>
		public void SetHttp2ConnectionSettings(bool Http2Enabled, int InitialStreamWindowSize,
			int InitialConnectionWindowSize, int MaxFrameSize, int MaxConcurrentStreams,
			int HeaderTableSize, bool EnablePush, bool NoRfc7540Priorities, bool Profiling,
			bool Lock)
		{
			if (this.http2SettingsLocked)
				throw new InvalidOperationException("HTTP/2 settings locked.");

			this.http2Enabled = Http2Enabled;
			this.http2InitialStreamWindowSize = InitialStreamWindowSize;
			this.http2InitialConnectionWindowSize = InitialConnectionWindowSize;
			this.http2MaxFrameSize = MaxFrameSize;
			this.http2MaxConcurrentStreams = MaxConcurrentStreams;
			this.http2HeaderTableSize = HeaderTableSize;
			this.http2EnablePush = EnablePush;
			this.http2NoRfc7540Priorities = NoRfc7540Priorities;
			this.http2Profiling = Profiling;
			this.http2SettingsLocked = Lock;
		}

		/// <summary>
		/// Event raised when an HTTP/2 connection profile has been completed.
		/// </summary>
		public event EventHandlerAsync<ProfilingEventArgs> ConnectionProfiled;

		#endregion

		#region Connections

#if WINDOWS_UWP
		private async void Listener_ConnectionReceived(StreamSocketListener sender, StreamSocketListenerConnectionReceivedEventArgs args)
		{
			try
			{
				StreamSocket Client = args.Socket;

				if (NetworkingModule.Stopping)
				{
					Client?.Dispose();
					return;
				}

				this.Information("Connection accepted from " + Client.Information.RemoteAddress.ToString() + ":" + Client.Information.RemotePort + ".");

				if (!int.TryParse(sender.Information.LocalPort, out int Port))
					Port = this.httpPorts[0];

				BinaryTcpClient BinaryTcpClient = new BinaryTcpClient(Client, false);
				BinaryTcpClient.Bind(true);

				ISniffer[] Sniffers = await this.GetConnectionSniffers(BinaryTcpClient.RemoteEndPoint);
				HttpClientConnection Connection = new HttpClientConnection(this, BinaryTcpClient, false, Port, this.http2Profiling, Sniffers);
				await this.StartConnection(Connection, BinaryTcpClient);
			}
			catch (SocketException)
			{
				// Ignore
			}
			catch (Exception ex)
			{
				if (this.listeners is null)
					return;

				Log.Exception(ex);
			}
		}
#else
		private async Task ListenForIncomingConnections(TcpListener Listener, bool Tls, int Port, ClientCertificates ClientCertificates,
			bool TrustCertificates)
		{
			try
			{
				await Task.Yield(); // Connections must not be processed by the thread opening the ports.

				while (!this.disposed && !NetworkingModule.Stopping)
				{
					try
					{
						TcpClient Client;

						try
						{
							Client = await AcceptTcpClient(Listener);
							if (this.disposed || NetworkingModule.Stopping)
							{
								Client?.Dispose();
								return;
							}
						}
						catch (InvalidOperationException)
						{
							lock (this.portsSynch)
							{
								LinkedListNode<KeyValuePair<TcpListener, bool>> Node = this.listeners?.First;

								while (!(Node is null))
								{
									if (Node.Value.Key == Listener)
									{
										this.listeners.Remove(Node);
										break;
									}

									Node = Node.Next;
								}
							}

							return;
						}

						if (!(Client is null))
						{
							BinaryTcpClient BinaryTcpClient = new BinaryTcpClient(Client, false);
							BinaryTcpClient.Bind(true);

							this.Information("Connection accepted from " + BinaryTcpClient.RemoteEndPoint + ".");

							if (Tls)
							{
								Task _ = this.SwitchToTls(BinaryTcpClient, ClientCertificates, TrustCertificates, Port);
							}
							else
							{
								ISniffer[] Sniffers = await this.GetConnectionSniffers(BinaryTcpClient.RemoteEndPoint);
								HttpClientConnection Connection = new HttpClientConnection(this, BinaryTcpClient, false, Port, this.http2Profiling, Sniffers);
								await this.StartConnection(Connection, BinaryTcpClient);
							}
						}
					}
					catch (SocketException)
					{
						// Ignore
					}
					catch (ObjectDisposedException)
					{
						// Ignore
					}
					catch (NullReferenceException)
					{
						// Ignore
					}
					catch (Exception ex)
					{
						bool Found = false;

						lock (this.portsSynch)
						{
							if (this.disposed || this.listeners is null)
								break;

							foreach (KeyValuePair<TcpListener, bool> P in this.listeners)
							{
								if (P.Key == Listener)
								{
									Found = true;
									break;
								}
							}
						}

						if (Found)
							Log.Exception(ex);
						else
							break;  // Removed, for instance due to network change
					}
				}
			}
			catch (Exception ex)
			{
				if (this.disposed || this.listeners is null)
					return;

				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Waits for the next connection. When a listener is stopped, <see cref="TcpListener.AcceptTcpClientAsync"/> can fail on Windows,
		/// even though a client has just been connected. The connection is then left open, without anyone having access to it, and the client
		/// waits for responses that are never sent. For this reason, the socket is created in advance, so it can be closed.
		/// </summary>
		/// <param name="Listener">Listener</param>
		/// <returns>Connected client.</returns>
		private static async Task<TcpClient> AcceptTcpClient(TcpListener Listener)
		{
			if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
				return await Listener.AcceptTcpClientAsync();

			Socket Server = Listener.Server;
			TcpClient Client = new TcpClient(Server.AddressFamily);

			try
			{
				await Server.AcceptAsync(Client.Client);
				return Client;
			}
			catch (Exception)
			{
				Client.Dispose();
				throw;
			}
		}

		private async Task SwitchToTls(BinaryTcpClient Client, ClientCertificates ClientCertificates, bool TrustCertificates, int Port)
		{
			string RemoteEndpoint = Client.RemoteEndPoint.RemovePortNumber();

			if (Security.LoginMonitor.LoginAuditor.CanStartTls(RemoteEndpoint))
			{
				try
				{
					bool Stopped;

					lock (this.connections)
					{
						Stopped = this.disposed;
						if (!Stopped)
							this.tlsHandshakes.Add(Client);
					}

					if (Stopped)
					{
						await Client.DisposeAsync();
						return;
					}

					if (this.HasSniffers)
					{
						this.Information("Switching to TLS. (Client Certificates: " + ClientCertificates.ToString() +
							", Trust Certificates: " + TrustCertificates.ToString() + ")");
					}

					if (this.http2Enabled)
					{
						await Client.UpgradeToTlsAsServer(this.serverCertificate, Crypto.SecureTls,
							ClientCertificates, null, TrustCertificates, "h2", "http/1.1");
					}
					else
					{
						await Client.UpgradeToTlsAsServer(this.serverCertificate, Crypto.SecureTls,
							ClientCertificates, null, TrustCertificates, "http/1.1");
					}

					if (this.HasSniffers)
					{
						StringBuilder sb = new StringBuilder();

						sb.Append("TLS established");
						sb.Append(". Cipher Strength: ");
						sb.Append(Client.CipherStrength.ToString());
						sb.Append(", Hash Strength: ");
						sb.Append(Client.HashStrength.ToString());
						sb.Append(", Key Exchange Strength: ");
						sb.Append(Client.KeyExchangeStrength.ToString());

						this.Information(sb.ToString());

						if (!(Client.RemoteCertificate is null))
						{
							if (this.HasSniffers)
							{
								sb.Clear();

								sb.Append("Remote Certificate received. Valid: ");
								sb.Append(Client.RemoteCertificateValid.ToString());
								sb.Append(", Subject: ");
								sb.Append(Client.RemoteCertificate.Subject);
								sb.Append(", Issuer: ");
								sb.Append(Client.RemoteCertificate.Issuer);
								sb.Append(", S/N: ");
								sb.Append(Convert.ToBase64String(Client.RemoteCertificate.GetSerialNumber()));
								sb.Append(", Hash: ");
								sb.Append(Convert.ToBase64String(Client.RemoteCertificate.GetCertHash()));

								this.Information(sb.ToString());
							}
						}
					}

					ISniffer[] Sniffers = await this.GetConnectionSniffers(Client.RemoteEndPoint);
					HttpClientConnection Connection = new HttpClientConnection(this, Client, true, Port, this.http2Profiling, Sniffers);

					if (this.HasSniffers)
					{
						foreach (ISniffer Sniffer in this.Sniffers)
							Connection.Add(Sniffer);
					}

					await this.StartConnection(Connection, Client);
				}
				catch (Exception) when (this.disposed)
				{
					await Client.DisposeAsync();	// The server was stopped during the handshake. It is not an attack.
				}
				catch (AuthenticationException ex)
				{
					if (this.HasSniffers)
						this.Exception(ex);

					await this.LoginFailure(ex, Client, RemoteEndpoint);
				}
				catch (SocketException ex)
				{
					if (this.HasSniffers)
						this.Exception(ex);

					await Client.DisposeAsync();
				}
				catch (Win32Exception ex)
				{
					if (this.HasSniffers)
						this.Exception(ex);

					await this.LoginFailure(ex, Client, RemoteEndpoint);
				}
				catch (IOException ex)
				{
					if (this.HasSniffers)
						this.Exception(ex);

					await Client.DisposeAsync();
				}
				catch (Exception ex)
				{
					if (this.HasSniffers)
						this.Exception(ex);

					await Client.DisposeAsync();
					Log.Exception(ex);
				}
				finally
				{
					lock (this.connections)
					{
						this.tlsHandshakes.Remove(Client);
					}
				}
			}
			else
			{
				if (this.HasSniffers)
					this.Error("Connection closed. Remote endpoint not allowed to start TLS: " + RemoteEndpoint);

				await Client.DisposeAsync();
			}
		}

		private async Task LoginFailure(Exception ex, BinaryTcpClient Client, string RemoteIpEndpoint)
		{
			Exception ex2 = Log.UnnestException(ex);
			Security.LoginMonitor.LoginAuditor.ReportTlsHackAttempt(RemoteIpEndpoint, "TLS handshake failed: " + ex2.Message, "TLS (HTTP)");

			if (this.HasSniffers)
				this.Error("Connection closed (authentication failed).");

			await Client.DisposeAsync();
		}
#endif
		/// <summary>
		/// Starts receiving requests on a new connection. If the server has been stopped while the connection was being prepared, the
		/// connection is closed instead, as nobody would respond to the requests.
		/// </summary>
		/// <param name="Connection">New connection</param>
		/// <param name="Client">Client, which is paused.</param>
		private async Task StartConnection(HttpClientConnection Connection, BinaryTcpClient Client)
		{
			bool Stopped;

			lock (this.connections)
			{
				Stopped = this.disposed;
				if (!Stopped)
					this.connections[Connection.Id] = Connection;	// Before reading, as the client can disconnect at once.
			}

			if (Stopped)
				await Connection.DisposeAsync();
			else
				Client.Continue();
		}

		private async Task<ISniffer[]> GetConnectionSniffers(string RemoteEndpoint)
		{
			EventHandlerAsync<CustomSniffersEventArgs> h = this.GetCustomSniffers;
			if (h is null)
				return this.Sniffers;

			CustomSniffersEventArgs e = new CustomSniffersEventArgs(RemoteEndpoint, this.Sniffers);
			await h.Raise(this, e);

			return e.Sniffers ?? Array.Empty<ISniffer>();
		}

		/// <summary>
		/// Event raised when custom sniffers are requested for a new connection.
		/// </summary>
		public event EventHandlerAsync<CustomSniffersEventArgs> GetCustomSniffers = null;

		internal async Task<bool> Remove(HttpClientConnection Connection)
		{
			bool Result;

			lock (this.connections)
			{
				Result = this.connections.Remove(Connection.Id);
			}

			if (!(Connection.Http2Profiler is null))
			{
				ProfilingEventArgs e = new ProfilingEventArgs(Connection.Http2Profiler, Connection.FlowControl);
				await this.ConnectionProfiled.Raise(this, e);
			}

			return Result;
		}

		internal HttpClientConnection[] GetConnections(bool Clear)
		{
			HttpClientConnection[] Connections;

			lock (this.connections)
			{
				Connections = new HttpClientConnection[this.connections.Count];
				this.connections.Values.CopyTo(Connections, 0);

				if (Clear)
					this.connections.Clear();
			}

			return Connections;
		}

		/// <summary>
		/// <see cref="ICommunicationLayer.Add"/>
		/// </summary>
		public override void Add(ISniffer Sniffer)
		{
			base.Add(Sniffer);

			foreach (HttpClientConnection Connection in this.GetConnections(false))
			{
				if (!Connection.Disposed)
					Connection.Add(Sniffer);
			}
		}

		/// <summary>
		/// <see cref="ICommunicationLayer.AddRange"/>
		/// </summary>
		public override void AddRange(IEnumerable<ISniffer> Sniffers)
		{
			base.AddRange(Sniffers);

			foreach (HttpClientConnection Connection in this.GetConnections(false))
			{
				if (!Connection.Disposed)
					Connection.AddRange(Sniffers);
			}
		}

		/// <summary>
		/// <see cref="ICommunicationLayer.Remove"/>
		/// </summary>
		public override bool Remove(ISniffer Sniffer)
		{
			bool Result = base.Remove(Sniffer);

			foreach (HttpClientConnection Connection in this.GetConnections(false))
			{
				if (!Connection.Disposed)
					Connection.Remove(Sniffer);
			}

			return Result;
		}

		#endregion

		#region Resources

		/// <summary>
		/// By default, this property is null. If not null, or empty, every request made to the web server will
		/// be redirected to this resource.
		/// </summary>
		public string ResourceOverride
		{
			get => this.resourceOverride;
			set => this.resourceOverride = value;
		}

		/// <summary>
		/// If null, all resources are redirected to <see cref="ResourceOverride"/>, if provided.
		/// If not null, only resources matching this regular expression will be redirected to <see cref="ResourceOverride"/>, if provided.
		/// </summary>
		public string ResourceOverrideFilter
		{
			get { return this.resourceOverrideFilter?.ToString(); }
			set
			{
				if (value is null)
					this.resourceOverrideFilter = null;
				else
					this.resourceOverrideFilter = new Regex(value, RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.Singleline);
			}
		}

		/// <summary>
		/// Reference to login-auditor to help remove malicious users from the server.
		/// </summary>
		public ILoginAuditor LoginAuditor
		{
			get => this.loginAuditor;
			set
			{
				if (this.loginAuditor is null || this.loginAuditor == value)
					this.loginAuditor = value;
				else
					throw new InvalidOperationException("Login Auditor already set.");
			}
		}

		/// <summary>
		/// Reference to Web Application Firewall (WAF) to help remove unwanted communication
		/// from the server
		/// </summary>
		public IWebApplicationFirewall WebApplicationFirewall
		{
			get => this.webApplicationFirewall;
			set
			{
				if (this.webApplicationFirewall is null || this.webApplicationFirewall == value)
					this.webApplicationFirewall = value;
				else
					throw new InvalidOperationException("Web Application Firewall already set.");
			}
		}

		/// <summary>
		/// Registers a resource with the server.
		/// </summary>
		/// <param name="Resource">Resource</param>
		/// <returns>Registered resource.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource Register(HttpResource Resource)
		{
			lock (this.resources)
			{
				if (!this.resources.ContainsKey(Resource.ResourceName))
					this.resources[Resource.ResourceName] = Resource;
				else
					throw new Exception("Resource name already registered: " + Resource.ResourceName);
			}

			Resource.AddReference(this);

			return Resource;
		}

		/// <summary>
		/// Registers a domain proxy resource with the server.
		/// </summary>
		/// <param name="LocalDomain">Local domain</param>
		/// <param name="DomainProxy">Domain proxy resource</param>
		/// <returns>Registered resource.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource RegisterDomainProxy(string LocalDomain, HttpReverseProxyResource DomainProxy)
		{
			lock (this.resources)
			{
				if (!this.domainProxies.ContainsKey(LocalDomain))
					this.domainProxies[LocalDomain] = DomainProxy;
				else
					throw new Exception("Proxy domain already registered: " + LocalDomain);

				this.hasProxyDomains = true;
			}

			DomainProxy.AddReference(this);

			return DomainProxy;
		}

		/// <summary>
		/// Registers a resource with the server.
		/// </summary>
		/// <param name="ResourceName">Resource Name.</param>
		/// <param name="GET">GET method handler.</param>
		/// <param name="AuthenticationSchemes">Any authentication schemes used to authenticate users before access is granted.</param>
		/// <returns>Registered resource.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource Register(string ResourceName, HttpMethodHandler GET, params HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			return this.Register(ResourceName, GET, true, false, false, AuthenticationSchemes);
		}

		/// <summary>
		/// Registers a resource with the server.
		/// </summary>
		/// <param name="ResourceName">Resource Name.</param>
		/// <param name="GET">GET method handler.</param>
		/// <param name="Synchronous">If the resource is synchronous (i.e. returns a response in the method handler), or if it is asynchronous
		/// (i.e. sends the response from another thread).</param>
		/// <param name="AuthenticationSchemes">Any authentication schemes used to authenticate users before access is granted.</param>
		/// <returns>Registered resource.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource Register(string ResourceName, HttpMethodHandler GET, bool Synchronous, params HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			return this.Register(ResourceName, GET, Synchronous, false, false, AuthenticationSchemes);
		}

		/// <summary>
		/// Registers a resource with the server.
		/// </summary>
		/// <param name="ResourceName">Resource Name.</param>
		/// <param name="GET">GET method handler.</param>
		/// <param name="Synchronous">If the resource is synchronous (i.e. returns a response in the method handler), or if it is asynchronous
		/// (i.e. sends the response from another thread).</param>
		/// <param name="HandlesSubPaths">If sub-paths are handled.</param>
		/// <param name="AuthenticationSchemes">Any authentication schemes used to authenticate users before access is granted.</param>
		/// <returns>Registered resource.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource Register(string ResourceName, HttpMethodHandler GET, bool Synchronous, bool HandlesSubPaths,
			params HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			return this.Register(ResourceName, GET, Synchronous, HandlesSubPaths, false, AuthenticationSchemes);
		}

		/// <summary>
		/// Registers a resource with the server.
		/// </summary>
		/// <param name="ResourceName">Resource Name.</param>
		/// <param name="GET">GET method handler.</param>
		/// <param name="Synchronous">If the resource is synchronous (i.e. returns a response in the method handler), or if it is asynchronous
		/// (i.e. sends the response from another thread).</param>
		/// <param name="HandlesSubPaths">If sub-paths are handled.</param>
		/// <param name="UserSessions">If the resource uses user sessions.</param>
		/// <param name="AuthenticationSchemes">Any authentication schemes used to authenticate users before access is granted.</param>
		/// <returns>Reference to generated HTTP resource object.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource Register(string ResourceName, HttpMethodHandler GET, bool Synchronous, bool HandlesSubPaths,
			bool UserSessions, params HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			return this.Register(new HttpGetDelegateResource(ResourceName, GET, Synchronous, HandlesSubPaths, UserSessions, AuthenticationSchemes));
		}

		/// <summary>
		/// Registers a resource with the server.
		/// </summary>
		/// <param name="ResourceName">Resource Name.</param>
		/// <param name="GET">GET method handler.</param>
		/// <param name="POST">POST method handler.</param>
		/// <param name="AuthenticationSchemes">Any authentication schemes used to authenticate users before access is granted.</param>
		/// <returns>Reference to generated HTTP resource object.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource Register(string ResourceName, HttpMethodHandler GET, HttpMethodHandler POST, params HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			return this.Register(ResourceName, GET, POST, true, false, false, AuthenticationSchemes);
		}

		/// <summary>
		/// Registers a resource with the server.
		/// </summary>
		/// <param name="ResourceName">Resource Name.</param>
		/// <param name="GET">GET method handler.</param>
		/// <param name="POST">POST method handler.</param>
		/// <param name="Synchronous">If the resource is synchronous (i.e. returns a response in the method handler), or if it is asynchronous
		/// (i.e. sends the response from another thread).</param>
		/// <param name="AuthenticationSchemes">Any authentication schemes used to authenticate users before access is granted.</param>
		/// <returns>Reference to generated HTTP resource object.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource Register(string ResourceName, HttpMethodHandler GET, HttpMethodHandler POST, bool Synchronous,
			params HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			return this.Register(ResourceName, GET, POST, Synchronous, false, false, AuthenticationSchemes);
		}

		/// <summary>
		/// Registers a resource with the server.
		/// </summary>
		/// <param name="ResourceName">Resource Name.</param>
		/// <param name="GET">GET method handler.</param>
		/// <param name="POST">POST method handler.</param>
		/// <param name="Synchronous">If the resource is synchronous (i.e. returns a response in the method handler), or if it is asynchronous
		/// (i.e. sends the response from another thread).</param>
		/// <param name="HandlesSubPaths">If sub-paths are handled.</param>
		/// <param name="AuthenticationSchemes">Any authentication schemes used to authenticate users before access is granted.</param>
		/// <returns>Reference to generated HTTP resource object.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource Register(string ResourceName, HttpMethodHandler GET, HttpMethodHandler POST, bool Synchronous, bool HandlesSubPaths,
			params HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			return this.Register(ResourceName, GET, POST, Synchronous, HandlesSubPaths, false, AuthenticationSchemes);
		}

		/// <summary>
		/// Registers a resource with the server.
		/// </summary>
		/// <param name="ResourceName">Resource Name.</param>
		/// <param name="GET">GET method handler.</param>
		/// <param name="POST">POST method handler.</param>
		/// <param name="Synchronous">If the resource is synchronous (i.e. returns a response in the method handler), or if it is asynchronous
		/// (i.e. sends the response from another thread).</param>
		/// <param name="HandlesSubPaths">If sub-paths are handled.</param>
		/// <param name="UserSessions">If the resource uses user sessions.</param>
		/// <param name="AuthenticationSchemes">Any authentication schemes used to authenticate users before access is granted.</param>
		/// <returns>Reference to generated HTTP resource object.</returns>
		/// <exception cref="Exception">If a resource with the same resource name is already registered.</exception>
		public HttpResource Register(string ResourceName, HttpMethodHandler GET, HttpMethodHandler POST, bool Synchronous, bool HandlesSubPaths,
			bool UserSessions, params HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			return this.Register(new HttpGetPostDelegateResource(ResourceName, GET, POST, Synchronous, HandlesSubPaths, UserSessions, AuthenticationSchemes));
		}

		/// <summary>
		/// Unregisters a resource from the server.
		/// </summary>
		/// <param name="Resource">Resource to unregister.</param>
		/// <returns>If the resource was found and removed.</returns>
		public bool Unregister(HttpResource Resource)
		{
			if (Resource is null)
				return false;

			lock (this.resources)
			{
				if (this.resources.TryGetValue(Resource.ResourceName, out HttpResource Resource2) && Resource2 == Resource)
					this.resources.Remove(Resource.ResourceName);
				else
					return false;
			}

			Resource.RemoveReference(this);

			return true;
		}

		/// <summary>
		/// Unregisters a domain proxy resource from the server.
		/// </summary>
		/// <param name="LocalDomain">Local domain</param>
		/// <param name="DomainProxy">Domain proxy resource</param>
		/// <returns>Registered resource.</returns>
		/// <returns>If the resource was found and removed.</returns>
		public bool UnregisterDomainProxy(string LocalDomain, HttpReverseProxyResource DomainProxy)
		{
			if (DomainProxy is null)
				return false;

			lock (this.resources)
			{
				if (!this.domainProxies.TryGetValue(LocalDomain, out HttpReverseProxyResource DomainProxy2) && DomainProxy2 == DomainProxy)
				{
					if (this.domainProxies.Remove(LocalDomain))
					{
						DomainProxy.RemoveReference(this);
						this.hasProxyDomains = this.domainProxies.Count > 0;
						return true;
					}
				}

				return false;
			}
		}

		/// <summary>
		/// Tries to get a resource from the server.
		/// </summary>
		/// <param name="Request">Current Request object.</param>
		/// <param name="Resource">Resource matching the full resource name.</param>
		/// <param name="SubPath">Trailing end of full resource name, relative to the best resource that was found.</param>
		/// <returns>If a resource was found matching the full resource name.</returns>
		public bool TryGetResource(HttpRequest Request, out HttpResource Resource, out string SubPath)
		{
			return this.TryGetResource(Request.Header, true, out Resource, out SubPath);
		}

		/// <summary>
		/// Tries to get a resource from the server.
		/// </summary>
		/// <param name="Request">Current Request object.</param>
		/// <param name="PermitResourceOverride">If resource overrides should be considered.</param>
		/// <param name="Resource">Resource matching the full resource name.</param>
		/// <param name="SubPath">Trailing end of full resource name, relative to the best resource that was found.</param>
		/// <returns>If a resource was found matching the full resource name.</returns>
		public bool TryGetResource(HttpRequest Request, bool PermitResourceOverride, out HttpResource Resource, out string SubPath)
		{
			return this.TryGetResource(Request.Header, PermitResourceOverride, out Resource, out SubPath);
		}

		/// <summary>
		/// Tries to get a resource from the server.
		/// </summary>
		/// <param name="RequestHeader">Current Request headers.</param>
		/// <param name="Resource">Resource matching the full resource name.</param>
		/// <param name="SubPath">Trailing end of full resource name, relative to the best resource that was found.</param>
		/// <returns>If a resource was found matching the full resource name.</returns>
		public bool TryGetResource(HttpRequestHeader RequestHeader, out HttpResource Resource, out string SubPath)
		{
			return this.TryGetResource(RequestHeader, true, out Resource, out SubPath);
		}

		/// <summary>
		/// Tries to get a resource from the server.
		/// </summary>
		/// <param name="RequestHeader">Current Request headers.</param>
		/// <param name="PermitResourceOverride">If resource overrides should be considered.</param>
		/// <param name="Resource">Resource matching the full resource name.</param>
		/// <param name="SubPath">Trailing end of full resource name, relative to the best resource that was found.</param>
		/// <returns>If a resource was found matching the full resource name.</returns>
		public bool TryGetResource(HttpRequestHeader RequestHeader, bool PermitResourceOverride, out HttpResource Resource, out string SubPath)
		{
			HttpFieldHost Host = RequestHeader.Host;

			if (this.hasProxyDomains && !(Host is null) &&
				this.TryGetDomainProxy(Host.Value, out HttpReverseProxyResource DomainProxy))
			{
				Resource = DomainProxy;
				SubPath = RequestHeader.ResourcePart;
				return true;
			}
			else
			{
				string ResourcePart = RequestHeader.Resource;

				bool Result = this.TryGetResource(ref ResourcePart, PermitResourceOverride,
					out Resource, out SubPath, ref Host);

				string s = ResourcePart + SubPath;
				if (s != RequestHeader.Resource)
				{
					RequestHeader.Resource = s;

					if (Host != RequestHeader.Host)
						RequestHeader.Host = Host;
				}

				return Result;
			}
		}

		/// <summary>
		/// Tries to get a resource from the server.
		/// </summary>
		/// <param name="ResourceName">Full resource name. The resource name can be changed.
		/// Absolute path resources will be converted to origin resources.</param>
		/// <param name="Resource">Resource matching the full resource name.</param>
		/// <param name="SubPath">Trailing end of full resource name, relative to the best resource that was found.</param>
		/// <returns>If a resource was found matching the full resource name.</returns>
		public bool TryGetResource(ref string ResourceName, out HttpResource Resource, out string SubPath)
		{
			HttpFieldHost Host = null;
			return this.TryGetResource(ref ResourceName, true, out Resource, out SubPath, ref Host);
		}

		/// <summary>
		/// Tries to get a resource from the server.
		/// </summary>
		/// <param name="ResourceName">Full resource name. The resource name can be changed.
		/// Absolute path resources will be converted to origin resources.</param>
		/// <param name="PermitResourceOverride">If resource overrides should be considered.</param>
		/// <param name="Resource">Resource matching the full resource name.</param>
		/// <param name="SubPath">Trailing end of full resource name, relative to the best resource that was found.</param>
		/// <returns>If a resource was found matching the full resource name.</returns>
		public bool TryGetResource(ref string ResourceName, bool PermitResourceOverride, out HttpResource Resource, out string SubPath)
		{
			HttpFieldHost Host = null;
			return this.TryGetResource(ref ResourceName, PermitResourceOverride, out Resource, out SubPath, ref Host);
		}

		/// <summary>
		/// Tries to get a resource from the server.
		/// </summary>
		/// <param name="ResourceName">Full resource name. The resource name can be changed.
		/// Absolute path resources will be converted to origin resources.</param>
		/// <param name="PermitResourceOverride">If resource overrides should be considered.</param>
		/// <param name="Resource">Resource matching the full resource name.</param>
		/// <param name="SubPath">Trailing end of full resource name, relative to the best resource that was found.</param>
		/// <param name="HostHeader">Host header reference.</param>
		/// <returns>If a resource was found matching the full resource name.</returns>
		public bool TryGetResource(ref string ResourceName, bool PermitResourceOverride,
			out HttpResource Resource, out string SubPath, ref HttpFieldHost HostHeader)
		{
			int i;

			if (PermitResourceOverride && !string.IsNullOrEmpty(this.resourceOverride))
			{
				if (this.resourceOverrideFilter is null || this.resourceOverrideFilter.IsMatch(ResourceName))
					ResourceName = this.resourceOverride;
			}
			else
			{
				if (!string.IsNullOrEmpty(ResourceName) &&
					ResourceName[0] != '/' &&
					ResourceName.StartsWith("http") &&
					(i = ResourceName.IndexOf(':')) > 0 &&
					ResourceName.Length > i + 2 &&
					ResourceName[i + 1] == '/' &&
					ResourceName[i + 2] == '/') // Absolute form, RFC 7230, §5.3.2.
				{
					int j = ResourceName.IndexOf('/', i + 3);
					if (j > 0)
					{
						string Authority = ResourceName.Substring(i + 3, j - (i + 3));

						if (HostHeader is null)
							HostHeader = new HttpFieldHost("Host", Authority);
						else if (HostHeader.Value != Authority)
						{
							Resource = null;
							SubPath = null;
							return false;
						}

						ResourceName = ResourceName.Substring(j);
					}
				}
			}

			SubPath = string.Empty;

			lock (this.resources)
			{
				while (true)
				{
					if (this.resources.TryGetValue(ResourceName, out Resource))
					{
						if (Resource.HandlesSubPaths || string.IsNullOrEmpty(SubPath))
							return true;
					}

					i = ResourceName.LastIndexOf('/');
					if (i < 0)
						break;

					SubPath = ResourceName.Substring(i) + SubPath;
					ResourceName = ResourceName.Substring(0, i);
				}
			}

			Resource = null;

			return false;
		}

		/// <summary>
		/// Tries to get a resource from the server.
		/// </summary>
		/// <param name="LocalDomain">Local domain name.</param>
		/// <param name="Resource">Resource matching the full resource name.</param>
		/// <returns>If a resource was found matching the full resource name.</returns>
		public bool TryGetDomainProxy(string LocalDomain, out HttpReverseProxyResource Resource)
		{
			lock (this.resources)
			{
				if (!this.hasProxyDomains)
				{
					Resource = null;
					return false;
				}
				else
					return this.domainProxies.TryGetValue(LocalDomain, out Resource);
			}
		}

		/// <summary>
		/// Gets all registered domain proxy resources.
		/// </summary>
		/// <returns>Array of domain proxy resources.</returns>
		public KeyValuePair<string, HttpReverseProxyResource>[] GetDomainProxies()
		{
			lock (this.resources)
			{
				KeyValuePair<string, HttpReverseProxyResource>[] Result = new KeyValuePair<string, HttpReverseProxyResource>[this.domainProxies.Count];
				int i = 0;

				foreach (KeyValuePair<string, HttpReverseProxyResource> P in this.domainProxies)
					Result[i++] = P;

				return Result;
			}
		}

		internal string CheckResourceOverride(string ResourceName)
		{
			if (!string.IsNullOrEmpty(this.resourceOverride))
			{
				if (this.resourceOverrideFilter is null || this.resourceOverrideFilter.IsMatch(ResourceName))
					return this.resourceOverride;
			}

			return ResourceName;
		}

		/// <summary>
		/// Gets registered resources of a specific type.
		/// </summary>
		/// <typeparam name="T">Type of resource to get.</typeparam>
		/// <returns>Registered resources of type <typeparamref name="T"/>.</returns>
		public T[] GetRegisteredResources<T>()
			where T : HttpResource
		{
			List<T> Result = new List<T>();

			lock (this.resources)
			{
				foreach (HttpResource Resource in this.resources.Values)
				{
					if (Resource is T TypedResource)
						Result.Add(TypedResource);
				}
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Tries to get a file name for a resource, if local.
		/// </summary>
		/// <param name="Resource">Resource</param>
		/// <param name="Host">Optional host, if available.</param>
		/// <param name="FileName">File name, if resource identified as a local resource.</param>
		/// <returns>If successful in identifying a local file name for the resource.</returns>
		public bool TryGetLocalResourceFileName(string Resource, string Host, out string FileName)
		{
			TryGetLocalResourceFileName h = this.OnTryGetLocalResourceFileName;
			if (!(h is null))
			{
				try
				{
					return h(Resource, Host, out FileName);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}

			FileName = null;
			return false;
		}

		/// <summary>
		/// Event raised when a local resource file name is to be resolved.
		/// </summary>
		public event TryGetLocalResourceFileName OnTryGetLocalResourceFileName;

		#endregion

		#region Sessions

		/// <summary>
		/// Session timeout. Default is 20 minutes.
		/// </summary>
		public TimeSpan SessionTimeout
		{
			get => this.sessionTimeout;

			set
			{
				if (value <= TimeSpan.Zero)
					throw new ArgumentOutOfRangeException("The session timeout must be positive.", nameof(value));

				this.sessionTimeout = value;
				this.sessions.MaxTimeUnused = value;
			}
		}

		/// <summary>
		/// Gets the set of session states corresponing to a given session ID. If no such session is known, a new is created.
		/// </summary>
		/// <param name="SessionId">Session ID</param>
		/// <returns>Session states.</returns>
		public SessionVariables GetSession(string SessionId)
		{
			return this.GetSession(SessionId, true);
		}

		/// <summary>
		/// Gets the set of session states corresponing to a given session ID. If no such session is known, a new is created.
		/// </summary>
		/// <param name="SessionId">Session ID</param>
		/// <param name="CreateIfNotFound">If a sesion should be created if not found.</param>
		/// <returns>Session states, or null if not found and not crerated.</returns>
		public SessionVariables GetSession(string SessionId, bool CreateIfNotFound)
		{
			if (this.sessions is null)
				return null;

			if (this.sessions.TryGetValue(SessionId, out SessionVariables Result))
				return Result;

			if (CreateIfNotFound)
			{
				Result = CreateSessionVariables();
				this.sessions.Add(SessionId, Result);
				return Result;
			}
			else
				return null;
		}

		/// <summary>
		/// Clears the set of sessions, forcing all users to re-authenticate.
		/// </summary>
		public void ClearSessions()
		{
			this.sessions?.Clear();
		}

		/// <summary>
		/// Creates a new collection of variables, that contains access to the global set of variables.
		/// </summary>
		/// <returns>Variables collection.</returns>
		public static SessionVariables CreateSessionVariables()
		{
			return new SessionVariables();
		}

		internal SessionVariables SetSession(string SessionId, SessionVariables Variables)
		{
			if (this.sessions.TryGetValue(SessionId, out SessionVariables Variables2))
				return Variables2;
			else
			{
				this.sessions[SessionId] = Variables;
				return Variables;
			}
		}

		private Task Sessions_Removed(object Sender, CacheItemEventArgs<string, SessionVariables> e)
		{
			e.Value.Dispose();
			return this.SessionRemoved.Raise(this, e);
		}

		/// <summary>
		/// Event raised when a session has been closed.
		/// </summary>
		public event EventHandlerAsync<CacheItemEventArgs<string, SessionVariables>> SessionRemoved = null;

		/// <summary>
		/// Event raised before sending an error back to a client. Allows the server to prepare custom error pages.
		/// </summary>
		public event EventHandlerAsync<CustomErrorEventArgs> CustomError = null;

		internal bool HasCustomErrors => !(this.CustomError is null);

		internal Task CustomizeError(CustomErrorEventArgs e)
		{
			return this.CustomError.Raise(this, e, false);
		}

		#endregion

		#region Statistics

		/// <summary>
		/// Call this method when data has been received.
		/// </summary>
		/// <param name="NrRead">Number of bytes received.</param>
		internal void DataReceived(int NrRead)
		{
			lock (this.statSynch)
			{
				this.nrBytesRx += NrRead;
			}
		}

		/// <summary>
		/// Call this method when data has been written back to a client.
		/// </summary>
		/// <param name="NrWritten">Number of bytes transmitted.</param>
		internal void DataTransmitted(int NrWritten)
		{
			lock (this.statSynch)
			{
				this.nrBytesTx += NrWritten;
			}
		}

		/// <summary>
		/// Registers an incoming request.
		/// 
		/// Note: Each call to <see cref="RequestReceived"/> must be followed by a call to
		/// <see cref="RequestResponded"/>.
		/// </summary>
		/// <param name="Request">Request object.</param>
		/// <param name="ClientAddress">Address of client, from where the request was received.</param>
		/// <param name="Resource">Matching resource, if found, or null, if not found.</param>
		/// <param name="SubPath">Sub-path of request.</param>
		public void RequestReceived(HttpRequest Request, string ClientAddress, HttpResource Resource, string SubPath)
		{
			if (Request is null)
				return;

			HttpFieldUserAgent UserAgent;
			HttpFieldFrom From;

			// A request that waits for 100 (Continue) is registered twice, before and after its content is received,
			// but counted once.

			if (!Request.Header.continue100Sent)
			{
				lock (this.statSynch)
				{
					this.nrCalls++;

					this.IncLocked(Request.Header.Method, this.callsPerMethod);

					if (!(Resource is null))
						this.IncLocked(Resource.ResourceName, this.callsPerResource);

					if (!((UserAgent = Request.Header.UserAgent) is null) &&
						!string.IsNullOrEmpty(UserAgent.Value))
					{
						this.IncLocked(UserAgent.Value, this.callsPerUserAgent);
					}

					if (!((From = Request.Header.From) is null))
						this.IncLocked(From.Value, this.callsPerFrom);
					else
						this.IncLocked(Request.RemoteEndPoint.RemovePortNumber(), this.callsPerFrom);
				}
			}

			RequestInfo Info = new RequestInfo()
			{
				ClientAddress = ClientAddress,
				Resource = Resource,
				SubPath = SubPath,
				ResourceStr = Request.Header.Resource,
				Method = Request.Header.Method,
				Request = Request
			};

			this.currentRequests?.Add(Request, Info);
		}

		private void IncLocked(string Key, Dictionary<string, Statistic> Stat)
		{
			if (!Stat.TryGetValue(Key, out Statistic Rec))
			{
				Rec = new Statistic(1);
				Stat[Key] = Rec;
			}
			else
				Rec.Inc();
		}

		/// <summary>
		/// Gets communication statistics since last call.
		/// </summary>
		/// <returns>Communication statistics.</returns>
		public CommunicationStatistics GetCommunicationStatisticsSinceLast()
		{
			CommunicationStatistics Result;
			DateTime TP = DateTime.UtcNow;

			lock (this.statSynch)
			{
				Result = new CommunicationStatistics()
				{
					CallsPerMethod = this.callsPerMethod,
					CallsPerUserAgent = this.callsPerUserAgent,
					CallsPerFrom = this.callsPerFrom,
					CallsPerResource = this.callsPerResource,
					LastStat = this.lastStat,
					CurrentStat = TP,
					NrBytesRx = this.nrBytesRx,
					NrBytesTx = this.nrBytesTx,
					NrCalls = this.nrCalls
				};

				this.callsPerMethod = new Dictionary<string, Statistic>();
				this.callsPerUserAgent = new Dictionary<string, Statistic>();
				this.callsPerFrom = new Dictionary<string, Statistic>();
				this.callsPerResource = new Dictionary<string, Statistic>();
				this.lastStat = TP;
				this.nrBytesRx = 0;
				this.nrBytesTx = 0;
				this.nrCalls = 0;
			}

			return Result;
		}

		private class RequestInfo
		{
			public DateTime Received = DateTime.UtcNow;
			public HttpResource Resource;
			public HttpRequest Request;
			public string ClientAddress;
			public string SubPath;
			public string Method;
			public string ResourceStr;
			public int? StatusCode = null;
		}

		/// <summary>
		/// Registers an outgoing response to a requesst.
		/// </summary>
		/// <param name="Request">Original request object.</param>
		/// <param name="StatusCode">Status code.</param>
		public void RequestResponded(HttpRequest Request, int StatusCode)
		{
			if (!(this.currentRequests is null) && !(Request is null))
			{
				if (this.currentRequests.TryGetValue(Request, out RequestInfo Info))
				{
					Info.StatusCode = StatusCode;
					this.currentRequests.Remove(Request);
				}
				else if (StatusCode >= 200)		// Interim responses, as 100 (Continue) in HTTP/2, can precede the registration of the request.
				{
					Log.Warning("Late response.", Request.Header.Resource,
						Request.RemoteEndPoint, "LateResponse",
						new KeyValuePair<string, object>("Response", StatusCode),
						new KeyValuePair<string, object>("Method", Request.Header.Method));
				}
			}
		}

		/// <summary>
		/// Keeps the request alive, without timing out
		/// </summary>
		/// <param name="Request">Request.</param>
		/// <returns>If request found among current requests.</returns>
		public bool PingRequest(HttpRequest Request)
		{
			return this.currentRequests?.Ping(Request) ?? false;
		}

		private Task CurrentRequests_Removed(object Sender, CacheItemEventArgs<HttpRequest, RequestInfo> e)
		{
			RequestInfo Info = e.Value;

			if (e.Reason != RemovedReason.Manual)
			{
				Log.Warning("HTTP request timed out.", Info.ResourceStr,
					new KeyValuePair<string, object>("From", Info.ClientAddress),
					new KeyValuePair<string, object>("Method", Info.Method));

				HttpResponse Response = Info.Request.Response;

				if (!(Response?.ResponseSent ?? true))
				{
					if (!Response.HeaderSent)
						return Response.SendResponse(new TooManyRequestsException());

					// A response that has begun is not interrupted. It can be a stream of events, which can be silent for a long time.

					Response.InternalClientConnection?.Error("HTTP request timed out.");
					Info.Request.idempotencyRecord?.Interrupted();
				}
			}

			return Task.CompletedTask;
		}

		/// <summary>
		/// Request timeout. Default is 2 minutes.
		/// </summary>
		public TimeSpan RequestTimeout
		{
			get => this.requestTimeout;

			set
			{
				if (value <= TimeSpan.Zero)
					throw new ArgumentOutOfRangeException("The request timeout must be positive.", nameof(value));

				this.requestTimeout = value;

				if (!(this.currentRequests is null))
					this.currentRequests.MaxTimeUnused = value;
			}
		}

		#endregion

		#region GET

		/// <summary>
		/// Performs an internal GET operation.
		/// </summary>
		/// <param name="LocalUrl">Local URL</param>
		/// <param name="Session">Session variables, if available, or null if not.</param>
		/// <returns>Status Code, Content-Type and binary representation of resource, if available.</returns>
		public async Task<Tuple<int, string, byte[]>> GET(string LocalUrl, SessionVariables Session)
		{
			string ResourceName = LocalUrl;
			int i = ResourceName.IndexOf('?');
			if (i >= 0)
				ResourceName = ResourceName.Substring(0, i);

			if (NetworkingModule.Stopping)
				return new Tuple<int, string, byte[]>(ServiceUnavailableException.Code, ServiceUnavailableException.StatusMessage, null);
			else if (this.TryGetResource(ref ResourceName, true, out HttpResource Resource, out string SubPath) &&
				Resource is IHttpGetMethod GetMethod)
			{
				using (MemoryStream ms = new MemoryStream())
				{
					HttpRequest Request = new HttpRequest(this,
						new HttpRequestHeader("GET " + LocalUrl + " HTTP/1.1",
						this.vanityResources, "http"), null, "internal", "internal")
					{
						Session = Session,
						SubPath = SubPath,
						Resource = Resource
					};

					InternalTransfer InternalTransfer = new InternalTransfer(ms);
					HttpResponse Response = new HttpResponse(InternalTransfer, this, Request);

					this.RequestReceived(Request, string.Empty, Resource, SubPath);
					await GetMethod.GET(Request, Response);

					await InternalTransfer.WaitUntilSent(10000);

					return new Tuple<int, string, byte[]>(Response.StatusCode, Response.ContentType, ms.ToArray());
				}
			}
			else
				return new Tuple<int, string, byte[]>(NotFoundException.Code, NotFoundException.StatusMessage, null);
		}

		/// <summary>
		/// Tries to get the full path of a file-based resource.
		/// </summary>
		/// <param name="LocalUrl">Local URL</param>
		/// <param name="FileName">File name, if found.</param>
		/// <returns>If the resource points to a file.</returns>
		public bool TryGetFileName(string LocalUrl, out string FileName)
		{
			return this.TryGetFileName(LocalUrl, true, out FileName);
		}

		/// <summary>
		/// Tries to get the full path of a file-based resource.
		/// </summary>
		/// <param name="LocalUrl">Local URL</param>
		/// <param name="MustExist">If file must exist.</param>
		/// <param name="FileName">File name, if found.</param>
		/// <returns>If the resource points to a file.</returns>
		public bool TryGetFileName(string LocalUrl, bool MustExist, out string FileName)
		{
			string ResourceName = LocalUrl;
			int i = ResourceName.IndexOf('?');
			if (i >= 0)
				ResourceName = ResourceName.Substring(0, i);

			this.vanityResources.CheckVanityResource(ref ResourceName);

			HttpFieldHost Host = null;

			if (this.TryGetResource(ref ResourceName, false, out HttpResource Resource,
				out string SubPath, ref Host) && Resource is IFolderResource FolderResource)
			{
				return FolderResource.TryGetFileName(SubPath, Host?.Value ?? string.Empty,
					MustExist, out FileName);
			}
			else
			{
				FileName = null;
				return false;
			}
		}

		#endregion

		#region Vanity resource names

		/// <summary>
		/// Registers a vanity resource.
		/// </summary>
		/// <param name="RegexPattern">Regular expression used to match incoming requests.</param>
		/// <param name="MapTo">Resources matching <paramref name="RegexPattern"/> will be mapped to resources of this type.
		/// Named group values found using the regular expression can be used in the map, between curly braces { and }.</param>
		public void RegisterVanityResource(string RegexPattern, string MapTo)
		{
			this.vanityResources.RegisterVanityResource(RegexPattern, MapTo);
		}

		/// <summary>
		/// Registers a vanity resource.
		/// </summary>
		/// <param name="RegexPattern">Regular expression used to match incoming requests.</param>
		/// <param name="MapTo">Resources matching <paramref name="RegexPattern"/> will be mapped to resources of this type.
		/// Named group values found using the regular expression can be used in the map, between curly braces { and }.</param>
		/// <param name="Tag">Tags the expression with an object. This tag can be used when
		/// unregistering all vanity resources tagged with the given tag.</param>
		public void RegisterVanityResource(string RegexPattern, string MapTo, object Tag)
		{
			this.vanityResources.RegisterVanityResource(RegexPattern, MapTo, Tag);
		}

		/// <summary>
		/// Unregisters a vanity resource.
		/// </summary>
		/// <param name="RegexPattern">Regular expression used to match incoming requests.</param>
		/// <returns>If a vanity resource matching the parameters was found, and consequently removed.</returns>
		public bool UnregisterVanityResource(string RegexPattern)
		{
			return this.vanityResources.UnregisterVanityResource(RegexPattern);
		}

		/// <summary>
		/// Unregisters vanity resources tagged with a specific object.
		/// </summary>
		/// <param name="Tag">Remove all vanity resources tagged with this object.</param>
		/// <returns>Number of vanity resources removed.</returns>
		public int UnregisterVanityResources(object Tag)
		{
			return this.vanityResources.UnregisterVanityResources(Tag);
		}

		/// <summary>
		/// Checks if a resource name is a vanity resource name. If so, it is expanded to the true resource name.
		/// </summary>
		/// <param name="ResourceName">Resource name.</param>
		/// <returns>If resource was a vanity resource, and has been updated to reflect the true resource name.</returns>
		public bool CheckVanityResource(ref string ResourceName)
		{
			return this.vanityResources.CheckVanityResource(ref ResourceName);
		}

		/// <summary>
		/// Vanity resources.
		/// </summary>
		public VanityResources VanityResources => this.vanityResources;

		/// <summary>
		/// Checks if a resource name needs to be mapped to an alternative resource.
		/// </summary>
		/// <param name="ResourceName">Resource name.</param>
		/// <returns>If resource is mapped, and has been updated to reflect the true resource name.</returns>
		public bool CheckResource(ref string ResourceName)
		{
			return this.vanityResources.CheckVanityResource(ref ResourceName);
		}

		#endregion

		#region Idempotent requests

		/// <summary>
		/// Executes a request on a resource. If the request has an Idempotency-Key, which the resource does not handle itself (see
		/// <see cref="HttpResource.HandlesIdempotency"/>), the request is executed once. If the client repeats the request, it receives
		/// the same response again.
		/// </summary>
		/// <param name="Resource">Resource to execute the request on.</param>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <param name="Sender">Address of the sender, if authenticated by the underlying transport (for instance the bare JID, if the
		/// request was received over XMPP), or null, if not.</param>
		/// <exception cref="HttpException">If an error occurred when processing the request.</exception>
		public async Task ExecuteRequest(HttpResource Resource, HttpRequest Request, HttpResponse Response, string Sender)
		{
			if (!Resource.HandlesIdempotency)
			{
				string Key = Request.Header.IdempotencyField?.Value;

				if (!string.IsNullOrEmpty(Key) && await this.CheckIdempotencyKey(Key, Request, Response, Sender))
					return;
			}

			try
			{
				await Resource.Execute(this, Request, Response);
			}
			catch (Exception)
			{
				if (Response.HeaderSent)		// If not, an error will be returned, and saved, instead.
					Request.idempotencyRecord?.Interrupted();

				throw;
			}
		}

		/// <summary>
		/// Checks the Idempotency-Key of a request. If the request has been executed before, its response is sent again.
		/// </summary>
		/// <param name="Key">Idempotency-Key</param>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <param name="Sender">Address of the sender, if authenticated by the underlying transport, or null, if not.</param>
		/// <returns>If a response was sent. If false, the request is to be executed.</returns>
		/// <exception cref="HttpException">If the key cannot be used for the request.</exception>
		private async Task<bool> CheckIdempotencyKey(string Key, HttpRequest Request, HttpResponse Response, string Sender)
		{
			HttpRequestHeader Header = Request.Header;

			if (!(Header.Range is null) || !(Header.ContentRange is null))
				throw IdempotencyKeyNotSupported("The Idempotency-Key header is not supported for ranged requests.");

			string Client = this.GetIdempotencyClient(Request, Sender, out IdempotencyCache Cache);

			// Safe methods do not change anything, and can be executed again. A connection opened by CONNECT cannot be repeated.

			if (Header.IsMethodSafe || Header.Method == "CONNECT")
				return false;

			// If the client has logged in, its Authorization header can differ every time, for instance if using Digest authentication.

			string Authorization = IsAuthenticated(Request.User) ? null : Header.Authorization?.Value;
			string Fingerprint = IdempotencyRecord.CalcFingerprint(Request, Authorization);

			if (Cache.TryAdd(IdempotencyRecord.CalcHash(Client, Header.Method, Header.Resource, Key), Client, Fingerprint,
				out IdempotencyRecord Record))
			{
				Request.idempotencyRecord = Record;
				return false;
			}

			if (Record.Fingerprint != Fingerprint)
			{
				throw new UnprocessableEntityException(ProblemDetails("Idempotency-Key is already used",
					"This operation is idempotent and it requires correct usage of Idempotency Key. Idempotency Key must not be reused across different payloads of this operation."),
					problemDetailsContentType);
			}

			if (!Record.Completed)
			{
				throw new ConflictException(ProblemDetails("A request is outstanding for this Idempotency-Key",
					"A request with the same Idempotency-Key for the same operation is being processed or is outstanding."),
					problemDetailsContentType);
			}

			IdempotentResponse SavedResponse = Record.Response;

			if (SavedResponse is null)
			{
				throw new UnprocessableEntityException(ProblemDetails("Response is not available",
					"The request has already been processed, and is not processed again. The response cannot be repeated, as it was interrupted, or is too large to keep."),
					problemDetailsContentType);
			}

			await Response.Repeat(SavedResponse);

			return true;
		}

		/// <summary>
		/// Identifies the client sending a request with an Idempotency-Key. Keys and responses are separated by client.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Sender">Address of the sender, if authenticated by the underlying transport, or null, if not.</param>
		/// <param name="Cache">Where responses to the client are kept. Anyone can use any number of addresses and unverified identities. They
		/// are kept apart, so they cannot push out responses to users.</param>
		/// <returns>ID of client.</returns>
		/// <exception cref="HttpException">If the client cannot be identified.</exception>
		private string GetIdempotencyClient(HttpRequest Request, string Sender, out IdempotencyCache Cache)
		{
			string Authorization = Request.Header.Authorization?.Value;
			string SessionId = Request.Header.Cookie?[HttpResource.HttpSessionID];
			SessionVariables Session = string.IsNullOrEmpty(SessionId) ? null : this.GetSession(SessionId, false);

			Cache = this.idempotentRequests;

			if (IsAuthenticated(Request.User))
				return GetClientId(Request.User);

			if (!(Session is null) &&
				Session.TryGetVariable(SessionAuthentication.DefaultUserVariable, out Variable v) &&
				v.ValueObject is IUser SessionUser &&
				IsAuthenticated(SessionUser))
			{
				return GetClientId(SessionUser);
			}

			// The Authorization header has not been verified. It still goes before the sender, as the sender can be a proxy used by several
			// clients. Digests differ in every request, and do not identify the client.

			Cache = this.unverifiedIdempotentRequests;

			if (!string.IsNullOrEmpty(Authorization) && !Authorization.StartsWith("Digest ", StringComparison.OrdinalIgnoreCase))
				return IdempotencyRecord.CalcHash("Authorization", Sender, Authorization);

			if (!(Session is null))
				return IdempotencyRecord.CalcHash("Session", Sender, SessionId);

			Cache = this.senderIdempotentRequests;

			if (!string.IsNullOrEmpty(Sender))
				return IdempotencyRecord.CalcHash("Sender", Sender);

			throw IdempotencyKeyNotSupported("The Idempotency-Key header is only available to authenticated users. " +
				"Use an Authorization header that identifies the client, or send the request without the Idempotency-Key header.");
		}

		/// <summary>
		/// Gets the Idempotency-Key to use when a request is forwarded in the name of another client, for instance by a proxy that users log
		/// in to. The receiver cannot tell the users apart. The key is therefore replaced by a key that is different for each user.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <returns>Key to use, or null, if the request has no key.</returns>
		/// <exception cref="HttpException">If the client cannot be identified.</exception>
		public string GetForwardedIdempotencyKey(HttpRequest Request)
		{
			string Key = Request.Header.IdempotencyField?.Value;

			if (string.IsNullOrEmpty(Key) || Request.Header.IsMethodSafe)		// Has no effect on safe methods.
				return Key;

			return "\"" + IdempotencyRecord.CalcHash(this.GetIdempotencyClient(Request, null, out _), Key) + "\"";
		}

		private static bool IsAuthenticated(IUser User)
		{
			return !string.IsNullOrEmpty(User?.UserName) && !(User is AnonymousAuthentication.AnonymousUser);
		}

		private static string GetClientId(IUser User)
		{
			return IdempotencyRecord.CalcHash("User", User.GetType().FullName, User.UserName, User.FederatedUserName);
		}

		private const string problemDetailsContentType = "application/problem+json";

		private static byte[] ProblemDetails(string Title, string Detail)
		{
			return Encoding.UTF8.GetBytes(JSON.Encode(new Dictionary<string, object>()
			{
				{ "type", "https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/" },
				{ "title", Title },
				{ "detail", Detail }
			}, false));
		}

		private static NotImplementedException IdempotencyKeyNotSupported(string Detail)
		{
			// Without Cache-Control, the response could be cached, and returned to clients that do not use the header.

			return new NotImplementedException(ProblemDetails("Idempotency-Key is not supported", Detail), problemDetailsContentType,
				new KeyValuePair<string, string>("Cache-Control", "no-store"));
		}

		#endregion

		#region Content of requests

		/// <summary>
		/// Maximum size of the content of a request, in bytes, if the client has not logged in. Default is 32 MB. Resources can have other limits,
		/// see <see cref="HttpResource.GetMaxContentSize(HttpRequest, ref bool)"/>.
		/// </summary>
		public long MaxAnonymousContentSize
		{
			get => this.maxAnonymousContentSize;
			set
			{
				if (value < 0)
					throw new ArgumentOutOfRangeException(nameof(value), "The maximum size cannot be negative.");

				this.maxAnonymousContentSize = value;
			}
		}

		/// <summary>
		/// Maximum number of bytes stored at the same time, for requests with large content from clients that have not logged in. If null (default),
		/// a quarter of the free disk space can be used. If more is received, the requests are refused with 503 (Service Unavailable).
		/// </summary>
		public long? MaxAnonymousContentStored
		{
			get => this.maxAnonymousContentStored;
			set
			{
				if (value < 0)
					throw new ArgumentOutOfRangeException(nameof(value), "The maximum number of bytes cannot be negative.");

				this.maxAnonymousContentStored = value;
			}
		}

		/// <summary>
		/// Number of bytes currently stored, for requests with large content from clients that have not logged in.
		/// </summary>
		public long AnonymousContentStored
		{
			get
			{
				lock (this.contentSynch)
				{
					return this.anonymousContentStored;
				}
			}
		}

		/// <summary>
		/// Counts content of requests that is kept in memory, until the requests have been processed.
		/// </summary>
		/// <param name="NrBytes">Number of bytes. Negative, if content has been removed from memory.</param>
		/// <returns>If more can be kept in memory. If not, large content is to be stored in files instead.</returns>
		internal bool ContentInMemory(long NrBytes)
		{
			return Interlocked.Add(ref this.contentInMemory, NrBytes) <= maxContentInMemory;
		}

		/// <summary>
		/// Counts content that is to be stored for a client that has not logged in.
		/// </summary>
		/// <param name="NrBytes">Number of bytes.</param>
		/// <returns>If the content can be stored. If so, <see cref="AnonymousContentRemoved(long)"/> must be called when it is removed.</returns>
		internal bool TryCountAnonymousContent(long NrBytes)
		{
			long Stored;
			long Max;

			lock (this.contentSynch)
			{
				Stored = this.anonymousContentStored;
				Max = this.maxAnonymousContentStored ?? this.GetAnonymousContentLimitLocked();

				if (Stored + NrBytes <= Max)
				{
					this.anonymousContentStored += NrBytes;
					return true;
				}

				DateTime Now = DateTime.UtcNow;
				if (Math.Abs((Now - this.anonymousContentRefused).TotalMinutes) < 1)
					return false;

				this.anonymousContentRefused = Now;
			}

			Log.Warning("Requests with large content are refused, unless the clients have logged in, as too much content is being received.",
				new KeyValuePair<string, object>("Stored", Stored),
				new KeyValuePair<string, object>("Max", Max));

			return false;
		}

		/// <summary>
		/// Is called when content counted by <see cref="TryCountAnonymousContent(long)"/> has been removed.
		/// </summary>
		/// <param name="NrBytes">Number of bytes.</param>
		internal void AnonymousContentRemoved(long NrBytes)
		{
			lock (this.contentSynch)
			{
				this.anonymousContentStored -= NrBytes;
			}
		}

		/// <summary>
		/// Is called when a client that has not logged in has posted content that is kept in its session, until a page uses it. The content can be
		/// left there, for instance if the client does not follow the redirection to the page. It is therefore removed, when enough content has been
		/// posted after it.
		/// </summary>
		/// <param name="Posted">Posted content.</param>
		/// <param name="Size">Size of the content, in bytes.</param>
		internal void AnonymousContentPosted(PostedInformation Posted, long Size)
		{
			Size += 1024;	// Small content also needs memory.

			lock (this.contentSynch)
			{
				this.postedContent.Enqueue(new KeyValuePair<WeakReference<PostedInformation>, long>(new WeakReference<PostedInformation>(Posted), Size));
				this.postedContentSize += Size;

				while (this.postedContentSize > maxPostedContent && this.postedContent.Count > 1)
				{
					KeyValuePair<WeakReference<PostedInformation>, long> Oldest = this.postedContent.Dequeue();

					this.postedContentSize -= Oldest.Value;

					if (Oldest.Key.TryGetTarget(out PostedInformation OldestPosted))
						OldestPosted.DecodedContent = ObjectValue.Null;
				}
			}
		}

		private long GetAnonymousContentLimitLocked()
		{
			DateTime Now = DateTime.UtcNow;

			if (Math.Abs((Now - this.anonymousContentLimitCalculated).TotalSeconds) >= 1)
			{
				this.anonymousContentLimitCalculated = Now;

				try
				{
					// What has been stored already is not included in the free space.
					this.anonymousContentLimit = (new DriveInfo(Path.GetTempPath()).AvailableFreeSpace + this.anonymousContentStored) / 4;
				}
				catch (Exception)
				{
					this.anonymousContentLimit = 1024 * 1024 * 1024;	// Not known, for instance if the folder is on another computer.
				}
			}

			return this.anonymousContentLimit;
		}

		/// <summary>
		/// If a client has to log in, to access a resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="AuthenticationSchemes">Authentication schemes of the resource.</param>
		/// <returns>If a login is required.</returns>
		public static bool RequiresLogin(HttpRequest Request, HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			return !(AuthenticationSchemes is null) &&
				AuthenticationSchemes.Length > 0 &&
				Request.Header.Method != "OPTIONS";
		}

		/// <summary>
		/// Checks if a client has logged in, when it accesses a resource that requires it. If so, <see cref="HttpRequest.User"/> is set.
		///
		/// The login is checked before large content is stored, and when all content has been received.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Resource">Resource being accessed.</param>
		/// <param name="AuthenticationSchemes">Authentication schemes of the resource.</param>
		/// <returns>Error to return, if the client is not permitted to log in at the moment, or null otherwise.</returns>
		public async Task<HttpException> CheckLogin(HttpRequest Request, HttpResource Resource, HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			if (!(Request.loginResource is null))
			{
				// Credentials in the request are only checked once, as some, for instance digests, can only be used once. Sessions are checked
				// again, as they can have ended while the content was received.

				Request.RenewSession();

				if (Request.loginResource == Resource && !(Request.Header.Authorization is null))
					return Request.loginError;

				Request.User = null;
			}

			Request.loginResource = Resource;
			Request.loginError = await this.GetLoginError(Request);

			if (Request.loginError is null)
			{
				foreach (HttpAuthenticationScheme Scheme in AuthenticationSchemes)
				{
					if (!Scheme.CanBeUsed(Request))
						continue;

					if (Scheme.UserSessions && Request.Session is null)
						Request.GetSessionFromCookie();

					IUser User = await Scheme.IsAuthenticated(Request);
					if (!(User is null))
					{
						Request.User = User;
						break;
					}
				}
			}

			return Request.loginError;
		}

		/// <summary>
		/// Checks if a client has been blocked, because of failed attempts to log in. Only the addresses of clients that are connected to the web
		/// server are checked, not clients using other transports, such as XMPP.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <returns>Error to return, or null, if the client is permitted to log in.</returns>
		private async Task<HttpException> GetLoginError(HttpRequest Request)
		{
			if (this.loginAuditor is null || Request.clientConnection is null)
				return null;

			DateTime? Next = await this.loginAuditor.GetEarliestLoginOpportunity(Request.RemoteEndPoint, "HTTP");
			if (!Next.HasValue)
				return null;

			StringBuilder sb = new StringBuilder();

			if (Next.Value == DateTime.MaxValue)
			{
				sb.Append("This endpoint (");
				sb.Append(Request.RemoteEndPoint);
				sb.Append(") has been blocked from the system.");

				return new ForbiddenException(sb.ToString());
			}

			sb.Append("Too many failed login attempts in a row registered. Try again in ");

			TimeSpan Span = Next.Value - DateTime.Now;
			double d;

			if ((d = Span.TotalDays) >= 1)
			{
				d = Math.Ceiling(d);
				sb.Append(d.ToString());
				sb.Append(" day");
			}
			else if ((d = Span.TotalHours) >= 1)
			{
				d = Math.Ceiling(d);
				sb.Append(d.ToString());
				sb.Append(" hour");
			}
			else
			{
				d = Math.Ceiling(Span.TotalMinutes);
				sb.Append(d.ToString());
				sb.Append(" minute");
			}

			if (d > 1)
				sb.Append('s');

			sb.Append(". Remote Endpoint: ");
			sb.Append(Request.RemoteEndPoint);

			return new TooManyRequestsException(sb.ToString());
		}

		/// <summary>
		/// Gets the challenges to return with 401 (Unauthorized), when a client has to log in.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="AuthenticationSchemes">Authentication schemes of the resource.</param>
		/// <returns>Header fields</returns>
		public static KeyValuePair<string, string>[] GetChallenges(HttpRequest Request, HttpAuthenticationScheme[] AuthenticationSchemes)
		{
			List<KeyValuePair<string, string>> Challenges = new List<KeyValuePair<string, string>>();

			foreach (HttpAuthenticationScheme Scheme in AuthenticationSchemes)
			{
				if (!Scheme.CanBeUsed(Request))
					continue;

				foreach (string Challenge in Scheme.GetChallenges(Request))
					Challenges.Add(new KeyValuePair<string, string>("WWW-Authenticate", Challenge));
			}

			return Challenges.ToArray();
		}

		/// <summary>
		/// If the client sending a request has logged in, either to access the resource, or in the session.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <returns>If the client has logged in.</returns>
		internal bool IsLoggedIn(HttpRequest Request)
		{
			if (IsAuthenticated(Request.User))
				return true;

			string SessionId = Request.Header.Cookie?[HttpResource.HttpSessionID];
			SessionVariables Session = string.IsNullOrEmpty(SessionId) ? null : this.GetSession(SessionId, false);

			if (!(Session is null))
			{
				foreach (Variable v in Session)		// Different login pages use variables with different names.
				{
					if (v.ValueObject is IUser User && IsAuthenticated(User))
						return true;
				}
			}

			return false;
		}

		#endregion

		// TODO: Web Service resources
	}
}
