using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Waher.Security;

namespace Waher.Networking.XMPP.P2P.SOCKS5
{
	/// <summary>
	/// Class managing the transmission of a SOCKS5 bytestream.
	/// </summary>
	public class OutgoingStream : OutgoingByteStream
	{
		private readonly IEndToEndEncryption e2e;
		private readonly string from;
		private Socks5Client client = null;
		private int id = 0;

		/// <summary>
		/// Class managing the transmission of a SOCKS5 bytestream.
		/// </summary>
		/// <param name="StreamId">Stream ID.</param>
		/// <param name="From">From</param>
		/// <param name="To">To</param>
		/// <param name="BlockSize">Block size</param>
		/// <param name="E2E">End-to-end encryption, if used.</param>
		public OutgoingStream(string StreamId, string From, string To, int BlockSize, IEndToEndEncryption E2E)
			: base(StreamId, To, BlockSize)
		{
			this.from = From;
			this.e2e = E2E;
		}

		/// <summary>
		/// Sender of stream.
		/// </summary>
		public string From => this.from;

		/// <summary>
		/// Flushes any outgoing data.
		/// </summary>
		public Task Flush()
		{
			this.SendStored();

			return Task.CompletedTask;
		}

		/// <summary>
		/// Opens the output.
		/// </summary>
		/// <param name="Client">SOCKS5 client with established connection. It is closed when the stream ends.</param>
		public async Task Opened(Socks5Client Client)
		{
			this.client = Client;
			Client.OnStateChange += this.Client_OnStateChange;

			if (Client.State != Socks5State.Connected)
				await this.Abort();

			if (this.Aborted)
				await Client.DisposeAsync();
			else
				this.SetOpened();
		}

		private Task Client_OnStateChange(object Sender, EventArgs e)
		{
			Socks5State? State = this.client?.State;

			if (State == Socks5State.Offline || State == Socks5State.Error)
				return this.Abort();
			else
				return Task.CompletedTask;
		}

		/// <inheritdoc/>
		protected override void Ended(bool Sent)
		{
			if (!Sent)
				this.client?.DisposeAsync();	// The recipient has not been told that everything was sent. It knows that data is missing.
		}

		/// <inheritdoc/>
		protected override async Task<bool> SendBlock(byte[] Block)
		{
			if (!(this.e2e is null))
			{
				KeyValuePair<byte[], IE2eEndpoint> P = await this.e2e.Encrypt(this.id.ToString(), this.StreamId, this.from, this.To, Block);

				Block = P.Key;
				if (Block is null)
					return false;

				this.id++;
			}

			int Length = Block.Length;
			byte[] Packet = new byte[Length + 2];

			Packet[0] = (byte)(Length >> 8);
			Packet[1] = (byte)Length;

			Buffer.BlockCopy(Block, 0, Packet, 2, Length);

			return await this.client.Send(true, Packet);
		}

		/// <inheritdoc/>
		protected override async Task<bool> SendClose()
		{
			this.client.OnStateChange -= this.Client_OnStateChange;

			if (!await this.client.Send(true, new byte[] { 0, 0 }))
				return false;

			await this.client.CloseWhenDone();

			return true;
		}
	}
}