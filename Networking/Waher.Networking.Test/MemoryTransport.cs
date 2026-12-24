using System.Threading.Channels;
using Waher.Events;

namespace Waher.Networking.Test
{
	/// <summary>
	/// Binary transport layer connecting two parties in memory. Blocks are delivered in order,
	/// one at a time. Tests can change blocks on their way to the other party.
	/// </summary>
	internal sealed class MemoryTransport : IBinaryTransportLayer
	{
		private readonly Channel<byte[]> incoming = Channel.CreateUnbounded<byte[]>();
		private MemoryTransport? remote;
		private int nrSent = 0;

		private MemoryTransport()
		{
		}

		/// <summary>
		/// Creates two connected transport layers.
		/// </summary>
		/// <returns>Connected transport layers.</returns>
		public static (MemoryTransport, MemoryTransport) CreatePair()
		{
			MemoryTransport Transport1 = new();
			MemoryTransport Transport2 = new() { remote = Transport1 };

			Transport1.remote = Transport2;

			return (Transport1, Transport2);
		}

		/// <summary>
		/// Optional method called with each block sent, and the zero-based index of the block. The
		/// block it returns is delivered to the other party.
		/// </summary>
		public Func<byte[], int, byte[]>? InTransit { get; set; }

		/// <summary>
		/// Optional method called before each block is sent. The block is sent when the task returned
		/// completes. If it does not complete directly, other blocks can be sent before the block.
		/// </summary>
		public Func<Task>? BeforeSending { get; set; }

		/// <summary>
		/// Event raised when a packet has been sent.
		/// </summary>
		public event BinaryDataWrittenEventHandler? OnSent;

		/// <summary>
		/// Event received when binary data has been received.
		/// </summary>
		public event BinaryDataReadEventHandler? OnReceived;

		/// <summary>
		/// If the reading is paused.
		/// </summary>
		public bool Paused { get; private set; } = true;

		/// <summary>
		/// Call this method to start receiving blocks.
		/// </summary>
		public void Continue()
		{
			if (this.Paused)
			{
				this.Paused = false;
				Task.Run(this.Deliver);
			}
		}

		private async Task Deliver()
		{
			await foreach (byte[] Block in this.incoming.Reader.ReadAllAsync())
			{
				BinaryDataReadEventHandler? h = this.OnReceived;
				if (h is not null)
					await h(this, true, Block, 0, Block.Length);
			}
		}

		/// <summary>
		/// Sends a binary packet.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Packet">Binary packet.</param>
		/// <returns>If data was sent.</returns>
		public Task<bool> SendAsync(bool ConstantBuffer, byte[] Packet)
		{
			return this.SendAsync(ConstantBuffer, Packet, 0, Packet.Length, null, null);
		}

		/// <summary>
		/// Sends a binary packet.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Packet">Binary packet.</param>
		/// <param name="Callback">Method to call when packet has been sent.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		/// <returns>If data was sent.</returns>
		public Task<bool> SendAsync(bool ConstantBuffer, byte[] Packet,
			EventHandlerAsync<DeliveryEventArgs>? Callback, object? State)
		{
			return this.SendAsync(ConstantBuffer, Packet, 0, Packet.Length, Callback, State);
		}

		/// <summary>
		/// Sends a binary packet.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Buffer">Binary Data Buffer</param>
		/// <param name="Offset">Start index of first byte to write.</param>
		/// <param name="Count">Number of bytes to write.</param>
		/// <returns>If data was sent.</returns>
		public Task<bool> SendAsync(bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			return this.SendAsync(ConstantBuffer, Buffer, Offset, Count, null, null);
		}

		/// <summary>
		/// Sends a binary packet.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Buffer">Binary Data Buffer</param>
		/// <param name="Offset">Start index of first byte to write.</param>
		/// <param name="Count">Number of bytes to write.</param>
		/// <param name="Callback">Method to call when packet has been sent.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		/// <returns>If data was sent.</returns>
		public async Task<bool> SendAsync(bool ConstantBuffer, byte[] Buffer, int Offset, int Count,
			EventHandlerAsync<DeliveryEventArgs>? Callback, object? State)
		{
			byte[] Block = Buffer[Offset..(Offset + Count)];
			int Index = Interlocked.Increment(ref this.nrSent) - 1;

			if (this.BeforeSending is not null)
				await this.BeforeSending();

			if (this.InTransit is not null)
				Block = this.InTransit(Block, Index);

			if (!this.remote!.incoming.Writer.TryWrite(Block))
				return false;

			BinaryDataWrittenEventHandler? h = this.OnSent;
			if (h is not null)
				await h(this, ConstantBuffer, Buffer, Offset, Count);

			if (Callback is not null)
				await Callback(this, new DeliveryEventArgs(State, true));

			return true;
		}

		/// <summary>
		/// Flushes any pending or intermediate data.
		/// </summary>
		/// <returns>If output has been flushed.</returns>
		public Task<bool> FlushAsync()
		{
			return Task.FromResult(true);
		}

		/// <summary>
		/// Closes the connection, in both directions.
		/// </summary>
		public void Dispose()
		{
			this.incoming.Writer.TryComplete();
			this.remote!.incoming.Writer.TryComplete();
		}
	}
}
