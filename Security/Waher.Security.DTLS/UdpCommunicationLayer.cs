using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using Waher.Events;
using Waher.Networking.Sniffers;
using Waher.Networking;

namespace Waher.Security.DTLS
{
	/// <summary>
	/// Class acting as an interface for DTLS to communicate UDP.
	/// </summary>
	public class UdpCommunicationLayer : CommunicationLayer, IDisposable, ICommunicationLayer
	{
		private readonly LinkedList<KeyValuePair<byte[], IPEndPoint>> outputQueue = new LinkedList<KeyValuePair<byte[], IPEndPoint>>();
		private UdpClient client;
		private bool disposed = false;
		private bool isWriting = false;

		/// <summary>
		/// Class acting as an interface for DTLS to communicate UDP.
		/// </summary>
		/// <param name="UdpClient">UDP client.</param>
		/// <param name="Sniffers">Sniffers.</param>
		public UdpCommunicationLayer(UdpClient UdpClient, params ISniffer[] Sniffers)
			: base(false, Sniffers)
		{
			this.client = UdpClient;
			this.BeginReceive();
		}

		/// <summary>
		/// UDP Client.
		/// </summary>
		public UdpClient Client => this.client;

		private async void BeginReceive()   // Starts parallel task
		{
			try
			{
				while (!this.disposed)
				{
					UdpReceiveResult Data;

					try
					{
						Data = await this.client.ReceiveAsync();
					}
					catch (SocketException ex)
					{
						if (this.disposed)
							return;

						if (ex.SocketErrorCode == SocketError.ConnectionReset ||
							ex.SocketErrorCode == SocketError.NetworkReset ||
							ex.SocketErrorCode == SocketError.HostUnreachable ||
							ex.SocketErrorCode == SocketError.NetworkUnreachable)
						{
							continue;   // ICMP errors reported on UDP sockets, for datagrams sent earlier.
						}

						throw;
					}

					if (this.disposed)
						return;

					this.ReceiveBinary(true, Data.Buffer);

					try
					{
						DataReceivedEventHandler h = this.PacketReceived;

						if (!(h is null))
							await h(true, Data.Buffer, Data.RemoteEndPoint);
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}
			}
			catch (ObjectDisposedException)
			{
				// Session closed.
			}
			catch (Exception ex)
			{
				if (!this.disposed)
					this.Exception(ex);
			}
		}

		private async Task BeginTransmit(bool ConstantBuffer, byte[] Packet, IPEndPoint RemoteEndpoint)
		{
			if (this.disposed)
				return;

			lock (this.outputQueue)
			{
				if (this.isWriting)
				{
					if (!ConstantBuffer)
					{
						Packet = (byte[])Packet.Clone();
						ConstantBuffer = true;
					}

					this.outputQueue.AddLast(new KeyValuePair<byte[], IPEndPoint>(Packet, RemoteEndpoint));
					return;
				}
				else
					this.isWriting = true;
			}

			while (!(Packet is null))
			{
				try
				{
					await this.client.SendAsync(Packet, Packet.Length, RemoteEndpoint);
				}
				catch (Exception ex)
				{
					// The packets after it are still sent.
					this.Exception(ex);
				}

				if (this.disposed)
					return;

				lock (this.outputQueue)
				{
					if (this.outputQueue.First is null)
					{
						this.isWriting = false;
						Packet = null;
					}
					else
					{
						Packet = this.outputQueue.First.Value.Key;
						RemoteEndpoint = this.outputQueue.First.Value.Value;
						this.outputQueue.RemoveFirst();
					}
				}
			}
		}

		/// <summary>
		/// Event is reaised whenever data has been received from the UDP layer.
		/// </summary>
		public event DataReceivedEventHandler PacketReceived;

		/// <summary>
		/// Method called by the DTLS layer when a datagram is to be sent.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Packet">Datagram</param>
		/// <param name="RemoteEndpoint">Remote endpoint.</param>
		public Task SendPacket(bool ConstantBuffer, byte[] Packet, object RemoteEndpoint)
		{
			IPEndPoint EP = (IPEndPoint)RemoteEndpoint;
			return this.BeginTransmit(ConstantBuffer, Packet, EP);
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			this.disposed = true;

			if (!(this.client is null))
			{
				try
				{
					this.client.Client?.Shutdown(SocketShutdown.Both);
				}
				catch (SocketException)
				{
					// Some platforms (e.g. Linux) do not allow unconnected UDP sockets
					// to be shut down. The socket is closed below, regardless.
				}
				catch (ObjectDisposedException)
				{
					// Socket already closed.
				}

				this.client.Dispose();
				this.client = null;
			}
		}
	}
}
