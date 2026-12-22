using System;
using System.Collections.Generic;
using System.Net.Sockets;
using Waher.Events;

namespace Waher.Networking.CoAP.Transport
{
	internal abstract class ClientUdpBase : ClientBase
	{
		public UdpClient Client;
		private bool disposed = false;
		private readonly LinkedList<Message> outputQueue = new LinkedList<Message>();
		private bool isWriting = false;

		public override void Dispose()
		{
			this.disposed = true;

			this.Client?.Dispose();
			this.Client = null;
		}

		public override bool IsEncrypted => false;

		public async override void BeginReceive()
		{
			try
			{
				while (!this.disposed)
				{
					UdpClient Client = this.Client;
					if (Client is null)
						return;

					UdpReceiveResult Data;

					try
					{
						Data = await Client.ReceiveAsync();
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

					this.Endpoint.ReceiveBinary(true, Data.Buffer);

					try
					{
						await this.Endpoint.Decode(this, Data.Buffer, Data.RemoteEndPoint, null);
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}
			}
			catch (ObjectDisposedException)
			{
				// Closed.
			}
			catch (Exception ex)
			{
				this.Endpoint.Exception(ex);
			}
		}

		public async override void BeginTransmit(Message Message)
		{
			if (this.disposed)
				return;

			lock (this.outputQueue)
			{
				if (this.isWriting)
				{
					this.outputQueue.AddLast(Message);
					return;
				}
				else
					this.isWriting = true;
			}

			while (!(Message is null))
			{
				try
				{
					this.Endpoint.TransmitBinary(true, Message.encoded);

					await this.Client.SendAsync(Message.encoded, Message.encoded.Length, Message.destination);
				}
				catch (Exception ex)
				{
					// The messages after it are still sent.
					this.Endpoint.Exception(ex);
				}

				if (this.disposed)
					return;

				lock (this.outputQueue)
				{
					if (this.outputQueue.First is null)
					{
						this.isWriting = false;
						Message = null;
					}
					else
					{
						Message = this.outputQueue.First.Value;
						this.outputQueue.RemoveFirst();
					}
				}
			}
		}

	}
}
