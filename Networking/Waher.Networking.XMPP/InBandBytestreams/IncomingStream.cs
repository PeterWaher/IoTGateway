using System;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;

namespace Waher.Networking.XMPP.InBandBytestreams
{
	/// <summary>
	/// Reason for closing stream.
	/// </summary>
	public enum CloseReason
	{
		/// <summary>
		/// Stream complete.
		/// </summary>
		Done,

		/// <summary>
		/// Stream aborted.
		/// </summary>
		Aborted,

		/// <summary>
		/// Stream timeout.
		/// </summary>
		Timeout
	}

	/// <summary>
	/// Class managing the reception of an in-band bytestream.
	/// </summary>
	public class IncomingStream : IDisposable
	{
		private const int MaxQueueLength = 16;

		private readonly SemaphoreSlim queue = new SemaphoreSlim(MaxQueueLength);
		private readonly object syncObject = new object();
		private Task last = Task.CompletedTask;
		private EventHandlerAsync<DataReceivedEventArgs> dataCallback;
		private EventHandlerAsync<StreamClosedEventArgs> closeCallback;
		private readonly object state;
		private int expectedSeq = 0;
		private readonly int blockSize;

		/// <summary>
		/// Class managing the reception of an in-band bytestream.
		/// </summary>
		/// <param name="DataCallback">Method called when binary data has been received.</param>
		/// <param name="CloseCallback">Method called when stream has been closed.</param>
		/// <param name="State">State object</param>
		/// <param name="BlockSize">Block size.</param>
		public IncomingStream(EventHandlerAsync<DataReceivedEventArgs> DataCallback,
			EventHandlerAsync<StreamClosedEventArgs> CloseCallback, object State, int BlockSize)
		{
			this.dataCallback = DataCallback;
			this.closeCallback = CloseCallback;
			this.state = State;
			this.blockSize = BlockSize;
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			this.dataCallback = null;
			this.closeCallback = null;
		}

		internal int BlockSize => this.blockSize;

		/// <summary>
		/// Performs work related to the stream, when the work queued before it has been performed. The recipient of the data can take a long
		/// time to process it. The XMPP client must be able to process other stanzas meanwhile. The caller only has to wait, if the sender
		/// sends many blocks without waiting for the recipient.
		/// </summary>
		/// <param name="Work">Work to perform.</param>
		internal async Task Enqueue(Func<Task> Work)
		{
			await this.queue.WaitAsync();

			lock (this.syncObject)
			{
				Task Previous = this.last;

				this.last = Task.Run(async () =>
				{
					await Previous;

					try
					{
						await Work();
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
					finally
					{
						this.queue.Release();
					}
				});
			}
		}

		/// <summary>
		/// Is called when a block has been received.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary data in block.</param>
		/// <param name="Seq">Sequence number of block.</param>
		/// <returns>If the stream can continue. If false, blocks are missing before this one, and the stream must be closed.</returns>
		internal async Task<bool> DataReceived(bool ConstantBuffer, byte[] Data, int Seq)
		{
			lock (this.syncObject)
			{
				if (Seq < 0x10000)
					Seq = this.expectedSeq + (short)(Seq - this.expectedSeq);	// Sequence numbers start again at 0, after 65535.

				if (Seq < this.expectedSeq)
					return true;	// Probably a retry

				if (Seq > this.expectedSeq)
					return false;

				this.expectedSeq++;
			}

			await this.dataCallback.Raise(this, new DataReceivedEventArgs(ConstantBuffer, Data, this.state));

			return true;
		}

		internal Task Closed(CloseReason Reason)
		{
			try
			{
				return this.closeCallback.Raise(this, new StreamClosedEventArgs(Reason, this.state));
			}
			finally
			{
				this.closeCallback = null;
				this.dataCallback = null;
			}
		}
	}

}