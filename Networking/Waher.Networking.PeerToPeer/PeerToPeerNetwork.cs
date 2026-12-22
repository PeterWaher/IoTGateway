using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using Waher.Events;
using Waher.Networking.Sniffers;

namespace Waher.Networking.PeerToPeer
{
	/// <summary>
	/// Manages a peer-to-peer network that can receive connections from outside of a NAT-enabled firewall.
	/// </summary>
	public class PeerToPeerNetwork : InternetGatewayRegistrator
	{
		/// <summary>
		/// Default desired port number. (0 = any port number.)
		/// </summary>
		public const ushort DefaultPort = 0;

		/// <summary>
		/// Default connection backlog (10).
		/// </summary>
		public const int DefaultBacklog = BinaryTcpServer.DefaultC2CConnectionBacklog;

		private readonly LinkedList<KeyValuePair<IPEndPoint, byte[]>> writeQueue = new LinkedList<KeyValuePair<IPEndPoint, byte[]>>();
		private readonly object socketsLock = new object();
		private TcpListener tcpListener;
		private UdpClient udpClient;
		private IPEndPoint localEndpoint;
		private IPEndPoint externalEndpoint;
		private readonly int backlog;
		private bool encapsulatePackets = true;
		private bool isWriting = false;

		/// <summary>
		/// Manages a peer-to-peer network that can receive connections from outside of a NAT-enabled firewall.
		/// </summary>
		/// <param name="ApplicationName">Name of Peer-to-Peer application. Any NAT port mappings in the firewall
		/// having the same name and pointing to a port on the same machine that is not in use, will be removed. To
		/// allow multiple port mappings on the same machine, each mapping needs a unique name.</param>
		/// <param name="Sniffers">Sniffers</param>
		public PeerToPeerNetwork(string ApplicationName, params ISniffer[] Sniffers)
			: this(false, ApplicationName, DefaultPort, DefaultPort, DefaultBacklog, Sniffers)
		{
		}

		/// <summary>
		/// Manages a peer-to-peer network that can receive connections from outside of a NAT-enabled firewall.
		/// </summary>
		/// <param name="ApplicationName">Name of Peer-to-Peer application. Any NAT port mappings in the firewall
		/// having the same name and pointing to a port on the same machine that is not in use, will be removed. To
		/// allow multiple port mappings on the same machine, each mapping needs a unique name.</param>
		/// <param name="LocalPort">Desired local port number. If 0, a dynamic port number will be assigned.</param>
		/// <param name="ExternalPort">Desired external port number. If 0, a dynamic port number will be assigned.</param>
		/// <param name="Sniffers">Sniffers</param>
		public PeerToPeerNetwork(string ApplicationName, ushort LocalPort, 
			ushort ExternalPort, params ISniffer[] Sniffers)
			: this(false, ApplicationName, LocalPort, ExternalPort, DefaultBacklog, Sniffers)
		{
		}

		/// <summary>
		/// Manages a peer-to-peer network that can receive connections from outside of a NAT-enabled firewall.
		/// </summary>
		/// <param name="ApplicationName">Name of Peer-to-Peer application. Any NAT port mappings in the firewall
		/// having the same name and pointing to a port on the same machine that is not in use, will be removed. To
		/// allow multiple port mappings on the same machine, each mapping needs a unique name.</param>
		/// <param name="LocalPort">Desired local port number. If 0, a dynamic port number will be assigned.</param>
		/// <param name="ExternalPort">Desired external port number. If 0, a dynamic port number will be assigned.</param>
		/// <param name="Backlog">Connection backlog.</param>
		/// <param name="Sniffers">Sniffers</param>
		public PeerToPeerNetwork(string ApplicationName, ushort LocalPort, 
			ushort ExternalPort, int Backlog, params ISniffer[] Sniffers)
			: this(false, ApplicationName, LocalPort, ExternalPort, Backlog, Sniffers)
		{
		}

		/// <summary>
		/// Manages a peer-to-peer network that can receive connections from outside of a NAT-enabled firewall.
		/// </summary>
		/// <param name="OnlyLocal">If sufficient with only local access (i.e. no
		/// search for internet gateways, with corresponding registration).</param>
		/// <param name="ApplicationName">Name of Peer-to-Peer application. Any NAT port mappings in the firewall
		/// having the same name and pointing to a port on the same machine that is not in use, will be removed. To
		/// allow multiple port mappings on the same machine, each mapping needs a unique name.</param>
		/// <param name="Sniffers">Sniffers</param>
		public PeerToPeerNetwork(bool OnlyLocal, string ApplicationName, params ISniffer[] Sniffers)
			: this(OnlyLocal, ApplicationName, DefaultPort, DefaultPort, DefaultBacklog, Sniffers)
		{
		}

		/// <summary>
		/// Manages a peer-to-peer network that can receive connections from outside of a NAT-enabled firewall.
		/// </summary>
		/// <param name="OnlyLocal">If sufficient with only local access (i.e. no
		/// search for internet gateways, with corresponding registration).</param>
		/// <param name="ApplicationName">Name of Peer-to-Peer application. Any NAT port mappings in the firewall
		/// having the same name and pointing to a port on the same machine that is not in use, will be removed. To
		/// allow multiple port mappings on the same machine, each mapping needs a unique name.</param>
		/// <param name="LocalPort">Desired local port number. If 0, a dynamic port number will be assigned.</param>
		/// <param name="ExternalPort">Desired external port number. If 0, a dynamic port number will be assigned.</param>
		/// <param name="Sniffers">Sniffers</param>
		public PeerToPeerNetwork(bool OnlyLocal, string ApplicationName, ushort LocalPort,
			ushort ExternalPort, params ISniffer[] Sniffers)
			: this(OnlyLocal, ApplicationName, LocalPort, ExternalPort, DefaultBacklog, Sniffers)
		{
		}

		/// <summary>
		/// Manages a peer-to-peer network that can receive connections from outside of a NAT-enabled firewall.
		/// </summary>
		/// <param name="OnlyLocal">If sufficient with only local access (i.e. no
		/// search for internet gateways, with corresponding registration).</param>
		/// <param name="ApplicationName">Name of Peer-to-Peer application. Any NAT port mappings in the firewall
		/// having the same name and pointing to a port on the same machine that is not in use, will be removed. To
		/// allow multiple port mappings on the same machine, each mapping needs a unique name.</param>
		/// <param name="LocalPort">Desired local port number. If 0, a dynamic port number will be assigned.</param>
		/// <param name="ExternalPort">Desired external port number. If 0, a dynamic port number will be assigned.</param>
		/// <param name="Backlog">Connection backlog.</param>
		/// <param name="Sniffers">Sniffers</param>
		public PeerToPeerNetwork(bool OnlyLocal, string ApplicationName, ushort LocalPort, 
			ushort ExternalPort, int Backlog, params ISniffer[] Sniffers)
			: base(OnlyLocal, new InternetGatewayRegistration[] 
			{ 
				new InternetGatewayRegistration()
				{
					ApplicationName = ApplicationName,
					LocalPort = LocalPort,
					ExternalPort = ExternalPort,
					Tcp = true,
					Udp = true
				} 
			}, Sniffers)
		{
			this.backlog = Backlog;

			this.tcpListener = null;
			this.udpClient = null;

			Task.Run(async () =>
			{
				try
				{
					await this.Start();
				}
				catch (Exception ex)
				{
					if (!this.disposed)
						Log.Exception(ex);
				}
			});
		}

		/// <summary>
		/// Starts searching for Internet Gateways. Once found, ports will be registered.
		/// </summary>
		public override async Task Start()
		{
			if (this.NoGatewayNeeded())
			{
				ushort Port = this.ports[0].ExternalPort;

				if (this.OnlyLocal && this.ports[0].LocalPort != 0)
					Port = this.ports[0].LocalPort;

				try
				{
					TcpListener Listener;
					UdpClient Client;

					lock (this.socketsLock)
					{
						this.localAddress = this.externalAddress ?? throw new IOException("Not connected to a network.");

						ushort PublicPort = this.OpenSockets(Port, out Listener, out Client);

						this.localEndpoint = new IPEndPoint(this.localAddress, PublicPort);
						this.externalEndpoint = new IPEndPoint(this.externalAddress, PublicPort);
					}

					await this.SetState(PeerToPeerNetworkState.Ready);

					this.StartReceiving(Listener, Client);
				}
				catch (Exception ex)
				{
					if (!this.disposed && !(this.externalAddress is null))  // Not an error to be without network.
					{
						Log.Error("Unable to open port for peer-to-peer network: " + ex.Message,
							new KeyValuePair<string, object>("Port", Port),
							new KeyValuePair<string, object>("Local Address", this.localAddress?.ToString() ?? string.Empty),
							new KeyValuePair<string, object>("Application", this.ApplicationName));
					}

					this.exception = ex;
					await this.SetState(PeerToPeerNetworkState.Error);

					this.CloseSockets();
				}
			}

			await base.Start();
		}

		/// <summary>
		/// Opens a TCP port, and the UDP port with the same number.
		/// </summary>
		/// <param name="Port">Port number. If 0, a dynamic port number will be assigned.</param>
		/// <param name="Listener">TCP socket opened.</param>
		/// <param name="Client">UDP socket opened.</param>
		/// <returns>Port number opened.</returns>
		private ushort OpenSockets(ushort Port, out TcpListener Listener, out UdpClient Client)
		{
			lock (this.socketsLock)
			{
				this.CloseSockets();    // When registering again, sockets opened earlier would occupy the port.

				for (int NrAttempts = 1; ; NrAttempts++)
				{
					try
					{
						Listener = new TcpListener(this.localAddress, Port);
						this.tcpListener = Listener;
						Listener.Start(this.backlog);

						Client = new UdpClient(Listener.LocalEndpoint.AddressFamily);
						this.udpClient = Client;
						Client.Client.Bind(Listener.LocalEndpoint);

						return (ushort)((IPEndPoint)Listener.LocalEndpoint).Port;
					}
					catch (SocketException) when (Port == 0 && NrAttempts < 10000)
					{
						this.CloseSockets();    // UDP port used, or reserved (can be hundreds in a row). Try next dynamic port number.
					}
					catch (Exception)
					{
						this.CloseSockets();
						throw;
					}
				}
			}
		}

		private void StartReceiving(TcpListener Listener, UdpClient Client)
		{
			if (this.disposed)
				this.CloseSockets();    // Disposed while the sockets were being opened.
			else
			{
				this.AcceptTcpClients(Listener);
				this.BeginReceiveUdp(Client);
			}
		}

		private void CloseSockets()
		{
			lock (this.socketsLock)
			{
				TcpListener Listener = this.tcpListener;
				UdpClient Client = this.udpClient;

				// Must be cleared before the sockets are closed. Pending operations would otherwise be treated as errors.
				this.tcpListener = null;
				this.udpClient = null;

				Listener?.Stop();
				Client?.Dispose();
			}
		}

		private async void AcceptTcpClients(TcpListener Listener)
		{
			try
			{
				while (!this.disposed && this.tcpListener == Listener)  // Replaced when registering again.
				{
					try
					{
						TcpClient TcpClient;

						try
						{
							TcpClient = await Listener.AcceptTcpClientAsync();
							if (this.disposed)
								return;
						}
						catch (InvalidOperationException)
						{
							if (this.tcpListener == Listener)   // Otherwise closed on purpose.
							{
								await this.SetState(PeerToPeerNetworkState.Error);

								this.CloseSockets();
							}

							return;
						}

						if (!(TcpClient is null))
						{
							PeerConnection Connection = null;

							try
							{
								BinaryTcpClient Client = new BinaryTcpClient(TcpClient, false);
								Client.Bind(true);

								Connection = new PeerConnection(Client, this,
									(IPEndPoint)TcpClient.Client.RemoteEndPoint, this.encapsulatePackets);

								await this.SetState(PeerToPeerNetworkState.Ready);

								await this.PeerConnected(Connection);

								Connection.Start();
							}
							catch (Exception)
							{
								if (!(Connection is null))
									await Connection.DisposeAsync();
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
						if (!this.disposed)
							Log.Exception(ex);
					}
				}
			}
			catch (Exception ex)
			{
				if (!this.disposed)
					Log.Exception(ex);
			}
		}

		/// <summary>
		/// Desired local port number. If 0, a dynamic port number will be assigned.
		/// </summary>
		public ushort DesiredLocalPort
		{
			get { return this.ports[0].LocalPort; }
			set { this.ports[0].LocalPort = value; }
		}

		/// <summary>
		/// Desired external port number. If 0, a dynamic port number will be assigned.
		/// </summary>
		public ushort DesiredExternalPort
		{
			get { return this.ports[0].ExternalPort; }
			set { this.ports[0].ExternalPort = value; }
		}

		/// <summary>
		/// Application Name
		/// </summary>
		public string ApplicationName
		{
			get { return this.ports[0].ApplicationName; }
		}

		/// <summary>
		/// External IP Endpoint.
		/// </summary>
		public IPEndPoint ExternalEndpoint => this.externalEndpoint;

		/// <summary>
		/// Local IP Endpoint.
		/// </summary>
		public IPEndPoint LocalEndpoint => this.localEndpoint;

		/// <summary>
		/// If packets are to be encapsulated and delivered as ordered units (true), or if fragmentation in the 
		/// TCP case, or reordering of received datagrams in the UDP case, are allowed (false).
		/// </summary>
		public bool EncapsulatePackets
		{
			get => this.encapsulatePackets;
			set => this.encapsulatePackets = value;
		}

		/// <summary>
		/// is called before performing a registration.
		/// </summary>
		/// <param name="Registration">Registration to be performed.</param>
		/// <param name="TcpPortMapped">What TCP Ports are already mapped.</param>
		/// <param name="UdpPortMapped">What UDP Ports are already mapped.</param>
		protected override Task BeforeRegistration(InternetGatewayRegistration Registration,
			Dictionary<ushort, bool> TcpPortMapped, Dictionary<ushort, bool> UdpPortMapped)
		{
			bool IsOccupied(ushort Port) => Port == 0 || TcpPortMapped.ContainsKey(Port) || UdpPortMapped.ContainsKey(Port);
			TcpListener Listener;
			UdpClient Client;

			lock (this.socketsLock)
			{
				Registration.LocalPort = this.OpenSockets(Registration.LocalPort, out Listener, out Client);

				if (IsOccupied(Registration.ExternalPort))
					Registration.ExternalPort = Registration.LocalPort;

				while (IsOccupied(Registration.ExternalPort))
					Registration.ExternalPort++;

				this.localEndpoint = new IPEndPoint(this.localAddress, Registration.LocalPort);
				this.externalEndpoint = new IPEndPoint(this.externalAddress, Registration.ExternalPort);
			}

			this.StartReceiving(Listener, Client);

			return Task.CompletedTask;
		}

		/// <summary>
		/// Called when a new peer has connected.
		/// </summary>
		/// <param name="Connection">Peer connection</param>
		protected virtual Task PeerConnected(PeerConnection Connection)
		{
			return this.OnPeerConnected.Raise(this, Connection);
		}

		/// <summary>
		/// Event raised when a new peer has connected.
		/// </summary>
		public event EventHandlerAsync<PeerConnection> OnPeerConnected = null;

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public override Task DisposeAsync()
		{
			// Must be set before the sockets are closed. Pending operations would otherwise be logged as errors.
			this.disposed = true;

			this.CloseSockets();

			return base.DisposeAsync();
		}

		/// <summary>
		/// Connects to a peer in the peer-to-peer network. If the remote end point resides behind the same firewall as the current application,
		/// a direct connection to the local peer is made, for improved performance.
		/// </summary>
		/// <param name="RemoteEndPoint">Remote End-point.</param>
		/// <returns>Peer connection</returns>
		public async Task<PeerConnection> ConnectToPeer(IPEndPoint RemoteEndPoint)
		{
			if (this.State != PeerToPeerNetworkState.Ready)
				throw new IOException("Peer-to-peer network not ready.");

			BinaryTcpClient Client = new BinaryTcpClient(false);
			IPEndPoint RemoteEndPoint2 = RemoteEndPoint;

			try
			{
				RemoteEndPoint2 = this.CheckLocalRemoteEndpoint(RemoteEndPoint);
				await Client.ConnectAsync(RemoteEndPoint2.Address, RemoteEndPoint2.Port, true);
			}
			catch (Exception ex)
			{
				await Client.DisposeAsync();
				System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex).Throw();
			}

			PeerConnection Result = new PeerConnection(Client, this, RemoteEndPoint2, this.encapsulatePackets);

			Result.StartIdleTimer();

			return Result;
		}

		private async void BeginReceiveUdp(UdpClient Client)    // Starts parallel task
		{
			try
			{
				while (!this.disposed && this.udpClient == Client)  // Replaced when registering again.
				{
					UdpReceiveResult Data;

					try
					{
						Data = await Client.ReceiveAsync();
					}
					catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionReset ||
						ex.SocketErrorCode == SocketError.NetworkReset ||
						ex.SocketErrorCode == SocketError.HostUnreachable ||
						ex.SocketErrorCode == SocketError.NetworkUnreachable)
					{
						continue;   // ICMP errors reported on UDP sockets, for datagrams sent earlier.
					}

					if (!this.disposed)
						await this.OnUdpDatagramReceived.Raise(this, new UdpDatagramEventArgs(Data.RemoteEndPoint, Data.Buffer));
				}
			}
			catch (Exception ex)
			{
				if (!this.disposed && this.udpClient == Client)     // Otherwise closed on purpose.
					Log.Exception(ex);
			}
		}

		/// <summary>
		/// Event raised when an incoming UDP datagram has been received.
		/// </summary>
		public event EventHandlerAsync<UdpDatagramEventArgs> OnUdpDatagramReceived = null;

		/// <summary>
		/// Sends an UDP datagram to a remote destination.
		/// </summary>
		/// <param name="RemoteEndpoint">Remote endpoint of destination.</param>
		/// <param name="Datagram">UDP Datagram to send.</param>
		public async Task SendUdp(IPEndPoint RemoteEndpoint, byte[] Datagram)
		{
			lock (this.writeQueue)
			{
				if (this.isWriting)
				{
					this.writeQueue.AddLast(new KeyValuePair<IPEndPoint, byte[]>(RemoteEndpoint, Datagram));
					return;
				}
				else
					this.isWriting = true;
			}

			try
			{
				while (!this.disposed && !(Datagram is null))
				{
					await this.udpClient.SendAsync(Datagram, Datagram.Length, RemoteEndpoint);

					await this.OnUdpDatagramSent.Raise(this, new UdpDatagramEventArgs(RemoteEndpoint, Datagram));

					lock (this.writeQueue)
					{
						if (!(this.writeQueue.First is null))
						{
							KeyValuePair<IPEndPoint, byte[]> Rec = this.writeQueue.First.Value;
							this.writeQueue.RemoveFirst();

							RemoteEndpoint = Rec.Key;
							Datagram = Rec.Value;
						}
						else
						{
							this.isWriting = false;
							Datagram = null;
						}
					}
				}
			}
			catch (Exception ex)
			{
				lock (this.writeQueue)
				{
					this.isWriting = false;
					this.writeQueue.Clear();
				}

				if (!this.disposed)
					Log.Exception(ex);
			}
		}

		/// <summary>
		/// Event raised when an outgoing UDP datagram has been sent.
		/// </summary>
		public event EventHandlerAsync<UdpDatagramEventArgs> OnUdpDatagramSent = null;
	}
}
