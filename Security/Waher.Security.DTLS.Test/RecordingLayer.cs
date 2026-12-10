using System.Collections.Generic;
using System.Threading.Tasks;

namespace Waher.Security.DTLS.Test
{
	/// <summary>
	/// Records the datagrams sent and received using an underlying communication layer.
	/// </summary>
	internal class RecordingLayer : ICommunicationLayer
	{
		private readonly ICommunicationLayer transport;
		private readonly List<byte[]> sent = [];
		private readonly List<byte[]> received = [];

		public RecordingLayer(ICommunicationLayer Transport)
		{
			this.transport = Transport;
			this.transport.PacketReceived += this.DataReceived;
		}

		/// <summary>
		/// Datagrams sent.
		/// </summary>
		public byte[][] Sent
		{
			get
			{
				lock (this.sent)
				{
					return [.. this.sent];
				}
			}
		}

		/// <summary>
		/// Datagrams received.
		/// </summary>
		public byte[][] Received
		{
			get
			{
				lock (this.received)
				{
					return [.. this.received];
				}
			}
		}

		public event DataReceivedEventHandler PacketReceived;

		private Task DataReceived(bool ConstantBuffer, byte[] Data, object RemoteEndpoint)
		{
			lock (this.received)
			{
				this.received.Add((byte[])Data.Clone());
			}

			return this.PacketReceived?.Invoke(ConstantBuffer, Data, RemoteEndpoint) ?? Task.CompletedTask;
		}

		public Task SendPacket(bool ConstantBuffer, byte[] Packet, object RemoteEndpoint)
		{
			lock (this.sent)
			{
				this.sent.Add((byte[])Packet.Clone());
			}

			return this.transport.SendPacket(ConstantBuffer, Packet, RemoteEndpoint);
		}
	}
}
