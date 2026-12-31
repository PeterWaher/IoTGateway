using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP;

namespace Waher.Networking.XMPP.HTTPX
{
	/// <summary>
	/// Receives the content of a request in chunks. Small content is kept in memory. Before more is stored, the request is checked: if it will be
	/// refused, its content is not stored. The sender gets the error when all chunks have been received.
	/// </summary>
	internal class ServerChunkRecord : ChunkRecord
	{
		private readonly HttpxServer server;
		private readonly XmppClient client;
		private readonly IEndToEndEncryption e2e;
		private readonly string id;
		private readonly string from;
		private readonly string to;
		private readonly string e2eReference;
		private readonly string postResource;
		private readonly int maxChunkSize;
		private readonly bool sipub;
		private readonly bool ibb;
		private readonly bool s5;
		private readonly bool jingle;
		private readonly SemaphoreSlim synchObj = new SemaphoreSlim(1);
		private readonly HttpRequest request;
		private Dictionary<int, Chunk> chunks = null;			// Chunks waiting for earlier chunks.
		private long nrBytesWaiting = 0;
		private int nextChunk = 0;
		private bool done = false;								// No more chunks are accepted.

		internal ServerChunkRecord(HttpxServer Server, XmppClient Client, string Id, string From, string To, HttpRequest Request,
			IEndToEndEncryption E2e, string EndpointReference, int MaxChunkSize, bool Sipub, bool Ibb,
			bool Socks5, bool Jingle, string PostResource)
			: base()
		{
			this.server = Server;
			this.client = Client;
			this.id = Id;
			this.from = From;
			this.to = To;
			this.request = Request;
			this.e2e = E2e;
			this.e2eReference = EndpointReference;
			this.maxChunkSize = MaxChunkSize;
			this.sipub = Sipub;
			this.ibb = Ibb;
			this.s5 = Socks5;
			this.jingle = Jingle;
			this.postResource = PostResource;
		}

		/// <summary>
		/// Is called when a chunk has been received.
		/// </summary>
		/// <returns>If more chunks are expected. If not, the record can be removed.</returns>
		internal override async Task<bool> ChunkReceived(int Nr, bool Last, bool ConstantBuffer, byte[] Data)
		{
			await this.synchObj.WaitAsync();
			try
			{
				if (this.done)
					return false;

				if (Nr > this.nextChunk)
				{
					if (!(this.chunks is null) && this.chunks.ContainsKey(Nr))
						return true;

					if (!HttpxChunks.TryWait(Data.Length, ref this.nrBytesWaiting))
					{
						await this.RefuseLocked(new BadRequestException("Chunks are missing."));
						return false;
					}

					this.chunks ??= new Dictionary<int, Chunk>();
					this.chunks[Nr] = new Chunk(Nr, Last, ConstantBuffer, Data);
				}
				else if (Nr == this.nextChunk)
				{
					await this.ReceiveLocked(Last, Data);

					while (!this.done && !(this.chunks is null) && this.chunks.TryGetValue(this.nextChunk, out Chunk Chunk))
					{
						this.chunks.Remove(Chunk.Nr);
						HttpxChunks.StopWaiting(Chunk.Data.Length, ref this.nrBytesWaiting);

						await this.ReceiveLocked(Chunk.Last, Chunk.Data);
					}
				}

				return !this.done;
			}
			finally
			{
				this.synchObj.Release();
			}
		}

		private async Task ReceiveLocked(bool Last, byte[] Data)
		{
			await this.request.ContentReceived(Data, 0, Data.Length);
			this.nextChunk++;

			if (Last)
			{
				this.StopLocked();
				this.request.EndOfContent();

				await this.server.Process(this.client, this.id, this.from, this.to, this.request, this.e2e, this.e2eReference, this.maxChunkSize,
					this.postResource, this.ibb, this.s5, null);
			}
		}

		private Task RefuseLocked(HttpException Reason)
		{
			this.StopLocked();

			return this.server.Refuse(this.client, this.id, this.from, this.to, this.request, this.e2e, this.e2eReference, this.maxChunkSize,
				this.postResource, Reason);
		}

		private void StopLocked()
		{
			this.done = true;
			this.chunks = null;

			HttpxChunks.StopWaiting(ref this.nrBytesWaiting);
		}

		/// <summary>
		/// Is called if the rest of the content will not be received. The request is not executed.
		/// </summary>
		/// <param name="Message">Reason</param>
		internal override async Task Fail(string Message)
		{
			await this.synchObj.WaitAsync();
			try
			{
				if (!this.done)
					await this.RefuseLocked(new BadRequestException(Message));
			}
			finally
			{
				this.synchObj.Release();
			}
		}

		/// <summary>
		/// Removes the content received. If the request is being executed, it is allowed to finish first.
		/// </summary>
		public override async Task DisposeAsync()
		{
			await this.synchObj.WaitAsync();
			try
			{
				this.StopLocked();
				this.request.Dispose();
			}
			finally
			{
				this.synchObj.Release();
			}
		}
	}
}
