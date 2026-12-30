using System.Threading.Tasks;
using Waher.Runtime.Collections;

namespace Waher.Networking.XMPP.HTTPX
{
	/// <summary>
	/// Keeps chunks that are received before the request, or response, they belong to.
	/// </summary>
	internal class PendingChunkRecord : ChunkRecord
	{
		private readonly ChunkedList<ChunkEvent> pending = new ChunkedList<ChunkEvent>();
		private long nrBytesWaiting = 0;
		private bool tooMuch = false;
		private bool keep = false;
		private bool disposed = false;

		internal PendingChunkRecord()
			: base()
		{
		}

		/// <summary>
		/// Releases what has been counted, if the chunks have not been replayed.
		/// </summary>
		~PendingChunkRecord()
		{
			HttpxChunks.StopWaiting(ref this.nrBytesWaiting);
		}

		/// <summary>
		/// Is called when the request, or response, has been received. The chunks are kept until they have been replayed.
		/// </summary>
		internal void KeepUntilReplayed()
		{
			lock (this.pending)
			{
				this.keep = true;
			}
		}

		public override Task DisposeAsync()
		{
			lock (this.pending)
			{
				this.disposed = true;

				if (!this.keep)
					this.ClearLocked();
			}

			return Task.CompletedTask;
		}

		private void ClearLocked()
		{
			this.pending.Clear();
			HttpxChunks.StopWaiting(ref this.nrBytesWaiting);
		}

		private abstract class ChunkEvent
		{
			public abstract Task Replay(ChunkRecord To);
		}

		private class ChunkReceivedEvent : ChunkEvent
		{
			public int Nr;
			public bool Last;
			public bool ConstantBuffer;
			public byte[] Data;

			public override Task Replay(ChunkRecord To)
			{
				return To.ChunkReceived(this.Nr, this.Last, this.ConstantBuffer, this.Data);
			}
		}

		private class ChunkFailEvent : ChunkEvent
		{
			public string Message;

			public override Task Replay(ChunkRecord To)
			{
				return To.Fail(this.Message);
			}
		}

		internal override Task<bool> ChunkReceived(int Nr, bool Last, bool ConstantBuffer, byte[] Data)
		{
			lock (this.pending)
			{
				if (this.disposed || this.tooMuch)
					return Task.FromResult(true);

				if (!HttpxChunks.TryWait(Data.Length, ref this.nrBytesWaiting))
				{
					this.tooMuch = true;
					this.ClearLocked();

					return Task.FromResult(true);
				}

				this.pending.Add(new ChunkReceivedEvent()
				{
					Nr = Nr,
					Last = Last,
					ConstantBuffer = true,
					Data = ConstantBuffer ? Data : (byte[])Data.Clone()
				});
			}

			return Task.FromResult(true);
		}

		internal override Task Fail(string Message)
		{
			lock (this.pending)
			{
				if (!this.disposed && !this.tooMuch)
				{
					this.pending.Add(new ChunkFailEvent()
					{
						Message = Message
					});
				}
			}

			return Task.CompletedTask;
		}

		internal async Task Replay(ChunkRecord To)
		{
			ChunkEvent[] Events;

			lock (this.pending)
			{
				Events = this.pending.ToArray();
			}

			try
			{
				if (this.tooMuch)
					await To.Fail("Too much content was received in advance.");
				else
				{
					foreach (ChunkEvent E in Events)
						await E.Replay(To);
				}
			}
			finally
			{
				lock (this.pending)
				{
					this.ClearLocked();
				}
			}
		}
	}
}
