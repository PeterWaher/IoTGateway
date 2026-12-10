using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Waher.Security.DTLS.Test
{
	/// <summary>
	/// Simulated datagram network. Packets are delivered synchronously to the node with the
	/// destination address, and are reported as coming from the current address of the
	/// sending node. Changing the address of a node simulates NAT rebinding.
	/// </summary>
	internal class DtlsTestNetwork
	{
		private readonly List<DtlsTestNode> nodes = [];

		public DtlsTestNode AddNode(object Address)
		{
			DtlsTestNode Node = new(this, Address);
			this.nodes.Add(Node);
			return Node;
		}

		internal Task Deliver(object Source, object Destination, byte[] Packet)
		{
			foreach (DtlsTestNode Node in this.nodes)
			{
				if (Node.Address.Equals(Destination))
					return Node.Receive(Packet, Source);
			}

			return Task.CompletedTask;  // No node with the destination address: Packet is lost.
		}
	}

	/// <summary>
	/// Node in a simulated datagram network.
	/// </summary>
	internal class DtlsTestNode(DtlsTestNetwork Network, object Address) : ICommunicationLayer
	{
		private readonly DtlsTestNetwork network = Network;

		/// <summary>
		/// Current address of node.
		/// </summary>
		public object Address { get; set; } = Address;

		/// <summary>
		/// Packets sent by the node, and their destinations.
		/// </summary>
		public List<KeyValuePair<byte[], object>> Sent { get; } = [];

		/// <summary>
		/// Packets dropped by the node.
		/// </summary>
		public List<byte[]> Dropped { get; } = [];

		/// <summary>
		/// Optional filter. If it returns true, the outgoing packet is dropped.
		/// </summary>
		public Func<byte[], bool> DropOutgoing { get; set; }

		/// <summary>
		/// Optional filter. If it returns true, the incoming packet is dropped.
		/// </summary>
		public Func<byte[], bool> DropIncoming { get; set; }

		public event DataReceivedEventHandler PacketReceived;

		public Task SendPacket(bool ConstantBuffer, byte[] Packet, object RemoteEndpoint)
		{
			Packet = (byte[])Packet.Clone();
			this.Sent.Add(new KeyValuePair<byte[], object>(Packet, RemoteEndpoint));

			if (this.DropOutgoing?.Invoke(Packet) ?? false)
			{
				this.Dropped.Add(Packet);
				return Task.CompletedTask;
			}

			return this.network.Deliver(this.Address, RemoteEndpoint, Packet);
		}

		/// <summary>
		/// Delivers a packet to the node, as if sent from <paramref name="Source"/>.
		/// </summary>
		public async Task Receive(byte[] Packet, object Source)
		{
			if (this.DropIncoming?.Invoke(Packet) ?? false)
			{
				this.Dropped.Add(Packet);
				return;
			}

			DataReceivedEventHandler h = this.PacketReceived;
			if (h is not null)
				await h(true, Packet, Source);
		}
	}
}
