using System.Threading.Tasks;

namespace Waher.Security.DTLS.Test
{
	internal class DropFinalFlight : ICommunicationLayer
	{
		private readonly ICommunicationLayer transport;

		public DropFinalFlight(ICommunicationLayer Transport)
		{
			this.transport = Transport;
			this.transport.PacketReceived += this.DataReceived;
		}

		public bool Dropped { get; private set; }

		public event DataReceivedEventHandler PacketReceived;

		private Task DataReceived(bool ConstantBuffer, byte[] Data, object RemoteEndpoint)
		{
			if (!this.Dropped && Data.Length > 0 && Data[0] == (byte)ContentType.change_cipher_spec)
			{
				this.Dropped = true;
				return Task.CompletedTask;
			}

			return this.PacketReceived?.Invoke(ConstantBuffer, Data, RemoteEndpoint) ?? Task.CompletedTask;
		}

		public Task SendPacket(bool ConstantBuffer, byte[] Packet, object RemoteEndpoint)
		{
			return this.transport.SendPacket(ConstantBuffer, Packet, RemoteEndpoint);
		}
	}
}
