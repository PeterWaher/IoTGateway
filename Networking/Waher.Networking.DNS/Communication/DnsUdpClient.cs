using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Waher.Networking.DNS.Communication
{
	/// <summary>
	/// Implements a DNS UDP-based client.
	/// </summary>
	public class DnsUdpClient : DnsClient
	{
		private static readonly IPAddress[] defaultDnsAddresses = new IPAddress[]
		{
			IPAddress.Parse("8.8.8.8"),                 // Use Google Public DNS IP addresses as default, if no DNS addresses found.
            IPAddress.Parse("8.8.4.4"),
			IPAddress.Parse("2001:4860:4860::8888"),
			IPAddress.Parse("2001:4860:4860::8844")
		};

		private readonly LinkedList<UdpClient> sockets = new LinkedList<UdpClient>();
		private readonly IPEndPoint dnsEndpoint;
		private readonly IPAddress localAddress;

		/// <summary>
		/// Implements a DNS UDP-based client.
		/// </summary>
		public DnsUdpClient()
			: base()
		{
			KeyValuePair<IPAddress, IPAddress> P = this.FindDnsAddress();

			this.dnsEndpoint = new IPEndPoint(P.Key, DnsResolver.DefaultDnsPort);
			this.localAddress = P.Value;

			this.Init();
		}

		private KeyValuePair<IPAddress, IPAddress> FindDnsAddress()
		{
			IPAddress Result = null;
			IPAddress Local = null;
			int Step;

			for (Step = 0; Step < 2; Step++)
			{
				foreach (NetworkInterface Interface in NetworkInterface.GetAllNetworkInterfaces())
				{
					if (Interface.OperationalStatus != OperationalStatus.Up)
						continue;

					if (Interface.NetworkInterfaceType == NetworkInterfaceType.Loopback)
						continue;

					IPInterfaceProperties Properties = Interface.GetIPProperties();
					int c;

					if ((c = Properties.DnsAddresses?.Count ?? 0) == 0 && Step == 0)
						continue;

					foreach (UnicastIPAddressInformation UnicastAddress in Properties.UnicastAddresses)
					{
						IEnumerable<IPAddress> DnsAddresses = (IEnumerable<IPAddress>)Properties.DnsAddresses ?? defaultDnsAddresses;

						foreach (IPAddress DnsAddress in DnsAddresses)
						{
							if (UnicastAddress.Address.AddressFamily != DnsAddress.AddressFamily)
								continue;

							Result = DnsAddress;
							Local = UnicastAddress.Address;

							if (Result.AddressFamily == AddressFamily.InterNetwork)
								return new KeyValuePair<IPAddress, IPAddress>(Result, Local);
						}
					}
				}
			}

			if (!(Result is null))
				return new KeyValuePair<IPAddress, IPAddress>(Result, Local);

			throw new NotSupportedException("No route to DNS server found.");
		}

		/// <summary>
		/// Sends a message to a destination.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Message">Message</param>
		/// <param name="Destination">Destination. If null, default destination
		/// is assumed.</param>
		protected override async Task SendAsync(bool ConstantBuffer, byte[] Message, IPEndPoint Destination)
		{
			// Each message is sent from a socket of its own, with a port of its own. Some networks drop the
			// datagrams of a UDP flow that carries many DNS messages, for seconds at a time. A new port for each
			// message is also what RFC 5452 recommends, against forged responses.

			UdpClient Udp = new UdpClient(this.localAddress.AddressFamily)
			{
				//DontFragment = true,
				MulticastLoopback = false,
				Ttl = 30
			};

			lock (this.sockets)
			{
				this.sockets.AddLast(Udp);
			}

			try
			{
				Udp.Client.Bind(new IPEndPoint(this.localAddress, 0));
				await Udp.SendAsync(Message, Message.Length, Destination ?? this.dnsEndpoint);
			}
			catch (Exception)
			{
				this.Close(Udp);
				throw;
			}

			this.BeginReceive(Udp);
		}

		private async void BeginReceive(UdpClient Udp)   // Starts parallel task
		{
			bool Closed = false;

			try
			{
				Task<UdpReceiveResult> Receive = Udp.ReceiveAsync();

				if (await Task.WhenAny(Receive, Task.Delay(DefaultTimeout)) != Receive)
				{
					Closed = true;
					this.Close(Udp);    // No response. Closing the socket ends the receive.
				}

				UdpReceiveResult Data = await Receive;

				if (this.disposed)
					return;

				this.ReceiveBinary(true, Data.Buffer);

				try
				{
					DnsMessage Message = new DnsMessage(Data.Buffer);
					await this.ProcessIncomingMessage(Message);
				}
				catch (Exception ex)
				{
					this.Error("Unable to process DNS packet: " + ex.Message);
				}
			}
			catch (SocketException ex)
			when (ex.SocketErrorCode == SocketError.ConnectionReset ||
				ex.SocketErrorCode == SocketError.NetworkReset)
			{
				// Windows reports an ICMP error caused by the message (port unreachable, or time to live
				// exceeded) to the receive on its socket.
				this.Warning("The message was not delivered (" + ex.SocketErrorCode.ToString() + ").");
			}
			catch (Exception ex)
			{
				if (!Closed && !this.disposed)
					this.Exception(ex);
			}
			finally
			{
				this.Close(Udp);
			}
		}

		private void Close(UdpClient Udp)
		{
			lock (this.sockets)
			{
				this.sockets.Remove(Udp);
			}

			Udp.Dispose();
		}

		/// <inheritdoc/>
		public override void Dispose()
		{
			base.Dispose();

			UdpClient[] Sockets;

			lock (this.sockets)
			{
				Sockets = new UdpClient[this.sockets.Count];
				this.sockets.CopyTo(Sockets, 0);
				this.sockets.Clear();
			}

			foreach (UdpClient Udp in Sockets)
				Udp.Dispose();
		}

	}
}
