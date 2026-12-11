using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Waher.Networking.CoAP.Test
{
	/// <summary>
	/// Simulates a NAT on the loopback interface. Datagrams from the client, sent to the
	/// inside endpoint, are forwarded to the server from the outside endpoint. Responses
	/// are forwarded back to the client. Rebinding replaces the outside endpoint, as when
	/// a NAT mapping expires. Datagrams sent to an expired mapping are silently dropped.
	/// </summary>
	internal sealed class NatSimulator : IDisposable
	{
		private readonly UdpClient inside;
		private readonly IPEndPoint server;
		private readonly List<UdpClient> expired = [];
		private UdpClient outside;
		private IPEndPoint client;
		private volatile bool rebindOnNextDatagram = false;
		private bool disposed = false;

		public NatSimulator(IPEndPoint Server)
		{
			this.server = Server;
			this.inside = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
			this.outside = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));

			this.ForwardToServer();
			this.ForwardToClient(this.outside);
		}

		/// <summary>
		/// Endpoint the client sends datagrams to.
		/// </summary>
		public IPEndPoint InsideEndpoint => (IPEndPoint)this.inside.Client.LocalEndPoint;

		/// <summary>
		/// Endpoint the server receives datagrams from.
		/// </summary>
		public IPEndPoint OutsideEndpoint => (IPEndPoint)this.outside.Client.LocalEndPoint;

		/// <summary>
		/// Replaces the outside endpoint.
		/// </summary>
		public void Rebind()
		{
			UdpClient Prev = this.outside;

			this.outside = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
			this.ForwardToClient(this.outside);

			// The expired mapping is kept open, so datagrams sent to it are dropped silently,
			// as by a real NAT. A closed port could make the sender report errors on some
			// platforms.

			lock (this.expired)
			{
				this.expired.Add(Prev);
			}
		}

		/// <summary>
		/// Replaces the outside endpoint when the next datagram is received from the client,
		/// before it is forwarded. Until then, the current mapping is used in both directions.
		/// </summary>
		public void RebindOnNextDatagram()
		{
			this.rebindOnNextDatagram = true;
		}

		private async void ForwardToServer()
		{
			while (!this.disposed)
			{
				try
				{
					UdpReceiveResult Datagram = await this.inside.ReceiveAsync();
					this.client = Datagram.RemoteEndPoint;

					if (this.rebindOnNextDatagram)
					{
						this.rebindOnNextDatagram = false;
						this.Rebind();
					}

					await this.outside.SendAsync(Datagram.Buffer, Datagram.Buffer.Length, this.server);
				}
				catch (ObjectDisposedException)
				{
					// Inside socket closed, or outside socket replaced.
				}
				catch (Exception)
				{
					if (this.disposed)
						return;
				}
			}
		}

		private async void ForwardToClient(UdpClient Outside)
		{
			try
			{
				while (!this.disposed)
				{
					UdpReceiveResult Datagram = await Outside.ReceiveAsync();

					if (Outside == this.outside)    // Datagrams to expired mappings are dropped.
						await this.inside.SendAsync(Datagram.Buffer, Datagram.Buffer.Length, this.client);
				}
			}
			catch (Exception)
			{
				// Socket closed.
			}
		}

		public void Dispose()
		{
			this.disposed = true;
			this.inside.Dispose();
			this.outside.Dispose();

			lock (this.expired)
			{
				foreach (UdpClient Client in this.expired)
					Client.Dispose();

				this.expired.Clear();
			}
		}
	}
}
