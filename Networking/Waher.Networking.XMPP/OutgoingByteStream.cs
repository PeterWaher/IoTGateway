using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Runtime.IO;
using Waher.Runtime.Temporary;

namespace Waher.Networking.XMPP
{
	/// <summary>
	/// Abstract base class for outgoing byte streams. Data written to the stream is stored until it can be sent. It is sent in blocks, one at
	/// a time, at the rate the recipient receives them.
	/// </summary>
	public abstract class OutgoingByteStream : IDisposable
	{
		private const int MaxBytesMoved = 0x40000;

		private readonly TaskCompletionSource<bool> ended = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		private readonly object syncObject = new object();
		private readonly string streamId;
		private readonly string to;
		private readonly int blockSize;
		private TemporaryStream tempStream = new TemporaryStream();		// Null, if the stream has ended.
		private TaskCompletionSource<bool> progress = null;				// If someone waits for stored data to be sent.
		private object state = null;
		private long maxBytesWaiting = long.MaxValue;
		private long pos = 0;
		private int recipientTimeoutMs = 120000;
		private bool opened = false;
		private bool isSending = false;
		private bool flush = false;
		private bool done = false;

		/// <summary>
		/// Abstract base class for outgoing byte streams. Data written to the stream is stored until it can be sent. It is sent in blocks, one
		/// at a time, at the rate the recipient receives them.
		/// </summary>
		/// <param name="StreamId">Stream ID.</param>
		/// <param name="To">Recipient of stream.</param>
		/// <param name="BlockSize">Block size</param>
		protected OutgoingByteStream(string StreamId, string To, int BlockSize)
		{
			this.streamId = StreamId;
			this.to = To;
			this.blockSize = BlockSize;
		}

		/// <summary>
		/// Stream ID
		/// </summary>
		public string StreamId => this.streamId;

		/// <summary>
		/// Recipient of stream.
		/// </summary>
		public string To => this.to;

		/// <summary>
		/// Block Size
		/// </summary>
		public int BlockSize => this.blockSize;

		/// <summary>
		/// If the stream has been aborted, or closed. Nothing more can be written to it.
		/// </summary>
		public bool Aborted => this.tempStream is null;

		/// <summary>
		/// State object.
		/// </summary>
		public object State
		{
			get => this.state;
			set => this.state = value;
		}

		/// <summary>
		/// Maximum number of bytes to store, while waiting for the recipient. When it is reached, <see cref="Write(byte[], int, int)"/> waits
		/// until the recipient has received enough of what was written before. The limit is at least one block. By default there is no limit,
		/// and everything that is written is stored.
		/// </summary>
		/// <remarks>
		/// If there is a limit, data must not be written from methods that the XMPP client calls to process stanzas. The client does not
		/// process the next stanza until such a method returns, and the recipient may have to reply before more data can be sent.
		/// </remarks>
		public long MaxBytesWaiting
		{
			get => this.maxBytesWaiting;
			set => this.maxBytesWaiting = Math.Max(value, this.blockSize);
		}

		/// <summary>
		/// How long to wait for the recipient to receive the next block, in milliseconds, before the stream is aborted. It is only used by
		/// methods that wait for the recipient. The default value is two minutes.
		/// </summary>
		public int RecipientTimeoutMs
		{
			get => this.recipientTimeoutMs;
			set => this.recipientTimeoutMs = value;
		}

		/// <summary>
		/// Disposes allocated resources. Data that has not been sent is lost.
		/// </summary>
		public void Dispose()
		{
			this.End(false);
		}

		/// <summary>
		/// Writes data to the stream.
		/// </summary>
		/// <param name="Data">Data</param>
		/// <exception cref="IOException">If the stream has been closed or aborted, or if the recipient does not receive the data.</exception>
		public Task Write(byte[] Data)
		{
			return this.Write(Data, 0, Data.Length);
		}

		/// <summary>
		/// Writes data to the stream.
		/// </summary>
		/// <param name="Data">Data</param>
		/// <param name="Offset">Offset into array where writing is to start.</param>
		/// <param name="Count">Number of bytes to write.</param>
		/// <exception cref="IOException">If the stream has been closed or aborted, or if the recipient does not receive the data.</exception>
		public async Task Write(byte[] Data, int Offset, int Count)
		{
			while (true)
			{
				Task Progress = null;
				bool Send;

				lock (this.syncObject)
				{
					this.AssertOpenLocked();

					long NrBytesFree = this.maxBytesWaiting - (this.tempStream.Length - this.pos);
					int NrBytes = (int)Math.Max(0, Math.Min(Count, NrBytesFree));

					this.tempStream.Position = this.tempStream.Length;
					this.tempStream.Write(Data, Offset, NrBytes);

					Offset += NrBytes;
					Count -= NrBytes;

					if (Count > 0)
						Progress = this.GetProgressLocked();

					Send = this.StartSendingLocked();
				}

				if (Send)
					this.SendBlocks();

				if (Progress is null)
					return;

				if (!await this.WaitForRecipient(Progress))
					throw new IOException("Recipient does not receive data.");
			}
		}

		/// <summary>
		/// Closes the stream, when everything that has been written to it has been sent. The method does not wait for that. Use
		/// <see cref="WaitClosed"/> to wait.
		/// </summary>
		public Task Close()
		{
			bool Send;

			lock (this.syncObject)
			{
				this.done = true;
				Send = this.StartSendingLocked();
			}

			if (Send)
				this.SendBlocks();

			return Task.CompletedTask;
		}

		/// <summary>
		/// Waits until everything has been sent, after the stream has been closed. If the recipient does not receive the data, the stream is
		/// aborted.
		/// </summary>
		/// <returns>If everything was sent. If false, the stream was aborted or disposed before that.</returns>
		public async Task<bool> WaitClosed()
		{
			while (true)
			{
				Task Progress;

				lock (this.syncObject)
				{
					if (this.tempStream is null)
						break;

					Progress = this.GetProgressLocked();
				}

				if (!await this.WaitForRecipient(Progress))
					return false;
			}

			return await this.ended.Task;
		}

		/// <summary>
		/// Event raised when stream is aborted.
		/// </summary>
		public event EventHandlerAsync OnAbort = null;

		/// <summary>
		/// Aborts the stream. Data that has not been sent is lost.
		/// </summary>
		protected internal async Task Abort()
		{
			if (this.End(false))
				await this.OnAbort.Raise(this, EventArgs.Empty);
		}

		/// <summary>
		/// Sends a block of data to the recipient. The next block is not sent until the method returns.
		/// </summary>
		/// <param name="Block">Block to send.</param>
		/// <returns>If the block was sent. If false, the stream is aborted.</returns>
		protected abstract Task<bool> SendBlock(byte[] Block);

		/// <summary>
		/// Tells the recipient that everything has been sent, and that the stream is closed.
		/// </summary>
		/// <returns>If the recipient could be told. If false, the stream is aborted.</returns>
		protected abstract Task<bool> SendClose();

		/// <summary>
		/// Is called when the stream has ended, and its resources have been released.
		/// </summary>
		/// <param name="Sent">If everything was sent. If false, the stream was aborted or disposed.</param>
		protected virtual void Ended(bool Sent)
		{
		}

		/// <summary>
		/// Is called when the recipient has opened the stream. Data that has been written to the stream can be sent from now on.
		/// </summary>
		protected void SetOpened()
		{
			bool Send;

			lock (this.syncObject)
			{
				this.opened = true;
				Send = this.StartSendingLocked();
			}

			if (Send)
				this.SendBlocks();
		}

		/// <summary>
		/// Sends everything that has been written to the stream, without waiting for a complete block.
		/// </summary>
		/// <exception cref="IOException">If the stream has been closed or aborted.</exception>
		protected void SendStored()
		{
			bool Send;

			lock (this.syncObject)
			{
				this.AssertOpenLocked();

				this.flush = this.tempStream.Length > this.pos;
				Send = this.StartSendingLocked();
			}

			if (Send)
				this.SendBlocks();
		}

		private void AssertOpenLocked()
		{
			if (this.tempStream is null || this.done)
				throw new IOException("Stream not open");
		}

		private Task GetProgressLocked()
		{
			if (this.progress is null)
				this.progress = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

			return this.progress.Task;
		}

		private bool HasBlockLocked()
		{
			long NrBytes = this.tempStream.Length - this.pos;

			return NrBytes >= this.blockSize || this.done || (this.flush && NrBytes > 0);
		}

		/// <summary>
		/// Checks if there is something to send, and if nobody is sending it. The caller must then call <see cref="SendBlocks"/>, after the
		/// lock has been released.
		/// </summary>
		private bool StartSendingLocked()
		{
			if (this.tempStream is null || !this.opened || this.isSending || !this.HasBlockLocked())
				return false;

			this.isSending = true;
			return true;
		}

		/// <summary>
		/// Sends stored blocks, until there are no more blocks to send, or the stream has ended.
		/// </summary>
		private async void SendBlocks()
		{
			try
			{
				byte[] Block = this.GetNextBlock();
				bool Sent = true;

				while (Sent && !(Block is null))
				{
					if (Block.Length == 0)
					{
						Sent = await this.SendClose();
						if (Sent)
							this.End(true);

						Block = null;
					}
					else
					{
						Sent = await this.SendBlock(Block);
						if (Sent)
							Block = this.GetNextBlock();
					}
				}

				if (!Sent)
					await this.Abort();
			}
			catch (Exception ex)
			{
				if (!(ex is IOException) && !this.Aborted)
					Log.Exception(ex);

				await this.Abort();
			}
		}

		/// <summary>
		/// Gets the next block to send, and releases its storage.
		/// </summary>
		/// <returns>Next block. An empty block means that everything has been sent, and that the stream is to be closed. Null means that there
		/// is nothing to send now.</returns>
		private byte[] GetNextBlock()
		{
			TaskCompletionSource<bool> Progress;
			byte[] Block;

			lock (this.syncObject)
			{
				if (this.tempStream is null)
					return null;

				if (!this.HasBlockLocked())
				{
					this.isSending = false;
					this.flush = false;
					return null;
				}

				Block = new byte[(int)Math.Min(this.tempStream.Length - this.pos, this.blockSize)];

				this.tempStream.Position = this.pos;
				this.tempStream.ReadAll(Block, 0, Block.Length);
				this.pos += Block.Length;

				// Storage is reused, as a stream can be open for a long time.

				int NrBytes = (int)Math.Min(this.tempStream.Length - this.pos, int.MaxValue);

				if (NrBytes <= this.pos && NrBytes <= MaxBytesMoved)
				{
					if (NrBytes > 0)
					{
						byte[] Rest = new byte[NrBytes];

						this.tempStream.Position = this.pos;
						this.tempStream.ReadAll(Rest, 0, NrBytes);
						this.tempStream.Position = 0;
						this.tempStream.Write(Rest, 0, NrBytes);
					}

					this.tempStream.SetLength(NrBytes);
					this.pos = 0;
				}

				Progress = this.progress;
				this.progress = null;
			}

			Progress?.TrySetResult(true);

			return Block;
		}

		/// <summary>
		/// Waits until stored data has been sent, or the stream has ended. If the recipient does not receive the data, the stream is aborted.
		/// </summary>
		private async Task<bool> WaitForRecipient(Task Progress)
		{
			if (!Progress.IsCompleted)
			{
				using (CancellationTokenSource Cancel = new CancellationTokenSource())
				{
					Task Timeout = Task.Delay(this.recipientTimeoutMs, Cancel.Token);

					if (await Task.WhenAny(Progress, Timeout) == Timeout)
					{
						await this.Abort();
						return false;
					}

					Cancel.Cancel();
				}
			}

			return true;
		}

		/// <summary>
		/// Ends the stream, and releases its resources.
		/// </summary>
		private bool End(bool Sent)
		{
			TaskCompletionSource<bool> Progress;

			lock (this.syncObject)
			{
				if (this.tempStream is null)
					return false;

				this.tempStream.Dispose();
				this.tempStream = null;

				Progress = this.progress;
				this.progress = null;
			}

			this.ended.TrySetResult(Sent);
			Progress?.TrySetResult(true);

			this.Ended(Sent);

			return true;
		}
	}
}