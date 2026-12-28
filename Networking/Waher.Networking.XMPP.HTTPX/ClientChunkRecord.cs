using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking.HTTP;
using Waher.Security;

namespace Waher.Networking.XMPP.HTTPX
{
	/// <summary>
	/// Receives the contents of a response that is sent separately from the response. Contents can arrive before the response has been
	/// processed by the one who made the request. Such contents is kept until <see cref="Start"/> is called.
	/// </summary>
	internal class ClientChunkRecord : ChunkRecord
	{
		private readonly HttpxClient client;
		private readonly HttpxResponseEventArgs e;
		private readonly object state;
		private readonly string streamId;
		private readonly string from;
		private readonly string to;
		private readonly string endpointReference;
		private readonly bool e2e;
		private readonly EventHandlerAsync<HttpxResponseDataEventArgs> dataCallback;
		private readonly IE2eSymmetricCipher symmetricCipher;
		private readonly SemaphoreSlim synchObj = new SemaphoreSlim(1);
		private Dictionary<int, Chunk> chunks = null;
		private HttpResponse response;
		private string failure = null;
		private int nextChunk = 0;
		private bool started = false;
		private bool done = false;
		private bool disposed = false;

		internal ClientChunkRecord(HttpxClient Client, HttpxResponseEventArgs e, HttpResponse Response,
			EventHandlerAsync<HttpxResponseDataEventArgs> DataCallback, object State, string StreamId, string From, string To, bool E2e,
			string EndpointReference, IE2eSymmetricCipher SymmetricCipher)
			: base()
		{
			this.client = Client;
			this.e = e;
			this.response = Response;
			this.dataCallback = DataCallback;
			this.state = State;
			this.streamId = StreamId;
			this.from = From;
			this.to = To;
			this.e2e = E2e;
			this.endpointReference = EndpointReference;
			this.symmetricCipher = SymmetricCipher;
		}

		public string From => this.from;
		public string To => this.to;
		public bool E2e => this.e2e;
		public string EndpointReference => this.endpointReference;
		public IE2eSymmetricCipher SymmetricCipher => this.symmetricCipher;

		/// <summary>
		/// Starts delivering contents. Is called when the response has been processed by the one who made the request.
		/// </summary>
		internal async Task Start()
		{
			await this.synchObj.WaitAsync();
			try
			{
				this.started = true;

				if (await this.DeliverWaitingLocked() && !(this.failure is null))
					await this.FailLocked(this.failure);
			}
			finally
			{
				this.synchObj.Release();
			}
		}

		internal override async Task<bool> ChunkReceived(int Nr, bool Last, bool ConstantBuffer, byte[] Data)
		{
			await this.synchObj.WaitAsync();
			try
			{
				if (this.disposed)
					return false;

				if (this.done || Nr < this.nextChunk)
					return true;	// Has already been received.

				if (this.started && Nr == this.nextChunk)
				{
					return await this.DeliverLocked(Nr, Last, ConstantBuffer, Data) &&
						await this.DeliverWaitingLocked();
				}

				this.chunks ??= new Dictionary<int, Chunk>();
				this.chunks[Nr] = new Chunk(Nr, Last, true, ConstantBuffer ? Data : (byte[])Data.Clone());

				return true;
			}
			finally
			{
				this.synchObj.Release();
			}
		}

		private async Task<bool> DeliverLocked(int Nr, bool Last, bool ConstantBuffer, byte[] Data)
		{
			if (Data.Length > 0 || Last)
			{
				HttpxResponseDataEventArgs e = new HttpxResponseDataEventArgs(null, ConstantBuffer, Data, this.streamId, Last, this.state);
				if (!await this.dataCallback.Raise(this.client, e, false))
				{
					await this.client.CancelTransfer(this.e.From, this.streamId);
					return false;
				}
			}

			this.nextChunk = Nr + 1;

			if (Last)
				await this.DoneLocked();

			return true;
		}

		private async Task<bool> DeliverWaitingLocked()
		{
			while (!(this.chunks is null) && this.chunks.TryGetValue(this.nextChunk, out Chunk Chunk))
			{
				this.chunks.Remove(Chunk.Nr);

				if (!await this.DeliverLocked(Chunk.Nr, Chunk.Last, Chunk.ConstantBuffer, Chunk.Data))
					return false;
			}

			return true;
		}

		private async Task DoneLocked()
		{
			this.done = true;
			this.chunks = null;

			if (!(this.response is null))
			{
				try
				{
					await this.response.DisposeAsync();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}
		}

		internal override async Task Fail(string Message)
		{
			await this.synchObj.WaitAsync();
			try
			{
				if (this.started)
					await this.FailLocked(Message);
				else
					this.failure ??= Message;
			}
			finally
			{
				this.synchObj.Release();
			}
		}

		private async Task FailLocked(string Message)
		{
			if (this.done || this.response is null)
				return;

			HttpxResponseDataEventArgs e = new HttpxResponseDataEventArgs(null, true, Array.Empty<byte>(), this.streamId, true, false, this.state);
			await this.dataCallback.Raise(this.client, e, false);

			if (!this.response.HeaderSent)
				await this.response.SendResponse(new InternalServerErrorException(Message));

			await this.client.CancelTransfer(this.e.From, this.streamId);

			await this.DoneLocked();
		}

		public override async Task DisposeAsync()
		{
			if (!this.disposed)
			{
				this.disposed = true;

				await this.synchObj.WaitAsync();
				try
				{
					if (!(this.response is null))
					{
						await this.response.DisposeAsync();
						this.response = null;
					}

					this.chunks = null;
				}
				finally
				{
					this.synchObj.Release();	// Not disposed, as there can be others waiting for it.
				}
			}
		}
	}
}
