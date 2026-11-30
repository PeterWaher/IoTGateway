using System.Threading.Tasks;

namespace Waher.Security.DTLS.Test
{
	public class DtlsBridge : ICommunicationLayer
	{
		private DtlsBridge remoteBridge;

		public DtlsBridge(DtlsBridge Bridge)
		{
			this.remoteBridge = Bridge;
		}

		public DtlsBridge RemoteBridge
		{
			get => this.remoteBridge;
			internal set => this.remoteBridge = value;
		}

		internal bool DropNextPacket { get; set; }

		internal byte[] DroppedPacket { get; private set; }

		public event DataReceivedEventHandler PacketReceived;

		public async Task SendPacket(bool ConstantBuffer, byte[] Packet, object RemoteEndpoint)
		{
			if (this.DropNextPacket)
			{
				this.DropNextPacket = false;
				this.DroppedPacket = (byte[])Packet.Clone();
				return;
			}

			if (this.remoteBridge is not null)
			{
				DataReceivedEventHandler h = this.remoteBridge.PacketReceived;
				if (h is not null)
					await h(ConstantBuffer, Packet, RemoteEndpoint);
			}
		}
	}
}
