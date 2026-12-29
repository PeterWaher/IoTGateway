using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Waher.Events;

namespace Waher.Networking.HTTP.TransferEncodings
{
	/// <summary>
	/// Keeps responses to requests with an Idempotency-Key in memory, so a request that is repeated gets the same response, without
	/// being executed again.
	/// </summary>
	internal class IdempotencyCache : IDisposable
	{
		/// <summary>
		/// Maximum number of responses kept for each client.
		/// </summary>
		public const int MaxResponsesPerClient = 10;

		/// <summary>
		/// Maximum number of responses kept in total.
		/// </summary>
		public const int MaxResponses = 10000;

		/// <summary>
		/// Maximum size of a response that is kept, including its header. If a response is larger, the request is still not executed again,
		/// but the response cannot be repeated.
		/// </summary>
		public const int MaxResponseSize = 4 * 1024 * 1024;

		private readonly object synchObj = new object();
		private readonly Dictionary<string, IdempotencyRecord> records = new Dictionary<string, IdempotencyRecord>();
		private readonly LinkedList<IdempotencyRecord> completed = new LinkedList<IdempotencyRecord>();		// Oldest first.
		private readonly Dictionary<string, Queue<IdempotencyRecord>> completedByClient = new Dictionary<string, Queue<IdempotencyRecord>>();
		private readonly TimeSpan lifetime = TimeSpan.FromMinutes(5);
		private readonly Timer timer;
		private readonly long maxSize;
		private long size = 0;
		private bool disposed = false;

		/// <summary>
		/// Keeps responses to requests with an Idempotency-Key in memory, so a request that is repeated gets the same response, without
		/// being executed again.
		/// </summary>
		/// <param name="MaxSize">Maximum number of bytes to keep, in total. When exceeded, the oldest responses are removed. Their requests
		/// are still not executed again.</param>
		public IdempotencyCache(long MaxSize)
		{
			this.maxSize = MaxSize;
			this.timer = new Timer(this.RemoveExpired, null, Timeout.Infinite, Timeout.Infinite);
		}

		/// <summary>
		/// Removes all responses, and stops keeping new ones.
		/// </summary>
		public void Dispose()
		{
			lock (this.synchObj)
			{
				this.disposed = true;
				this.timer.Dispose();
				this.records.Clear();
				this.completed.Clear();
				this.completedByClient.Clear();
			}
		}

		/// <summary>
		/// Adds a record for a request, if there is none. This is done in one step: If identical requests are received at the same time,
		/// a record is only added for one of them.
		/// </summary>
		/// <param name="Key">Key identifying the request.</param>
		/// <param name="Client">Client sending the request.</param>
		/// <param name="Fingerprint">Fingerprint of the request.</param>
		/// <param name="Record">Record of the request.</param>
		/// <returns>If a record was added, and the request is to be executed. If false, the request has been received before.</returns>
		public bool TryAdd(string Key, string Client, string Fingerprint, out IdempotencyRecord Record)
		{
			lock (this.synchObj)
			{
				if (this.disposed)
					throw new ServiceUnavailableException("Service is shutting down. Please try again later.");

				this.RemoveExpiredLocked(DateTime.UtcNow);

				if (this.records.TryGetValue(Key, out Record))
					return false;

				Record = new IdempotencyRecord(this, Key, Client, Fingerprint);
				this.records[Key] = Record;

				return true;
			}
		}

		/// <summary>
		/// Saves content of a response.
		/// </summary>
		/// <param name="Record">Record of the request.</param>
		/// <param name="Data">Data buffer.</param>
		/// <param name="Offset">Start of content in buffer.</param>
		/// <param name="Count">Number of bytes.</param>
		/// <param name="ContentLength">Length of the entire content, if known.</param>
		internal void Write(IdempotencyRecord Record, byte[] Data, int Offset, int Count, long? ContentLength)
		{
			lock (this.synchObj)
			{
				if (Record.Content is null)
					return;

				if (this.disposed || (ContentLength ?? 0) > MaxResponseSize || !this.AddSizeLocked(Record, Count))
					this.RemoveContentLocked(Record);
				else
					Record.Content.Write(Data, Offset, Count);
			}
		}

		/// <summary>
		/// Removes content that has been saved, as another response will be sent instead.
		/// </summary>
		/// <param name="Record">Record of the request.</param>
		internal void Restart(IdempotencyRecord Record)
		{
			lock (this.synchObj)
			{
				if (!Record.Completed && !this.disposed)
				{
					this.RemoveContentLocked(Record);
					Record.Content = new MemoryStream();
				}
			}
		}

		/// <summary>
		/// Is called when a request has been processed.
		/// </summary>
		/// <param name="Record">Record of the request.</param>
		/// <param name="Response">Response, or null, if it was interrupted and cannot be repeated.</param>
		internal void Complete(IdempotencyRecord Record, IdempotentResponse Response)
		{
			lock (this.synchObj)
			{
				if (Record.Completed || this.disposed)
					return;

				if (Response is null || Record.Content is null || !this.AddSizeLocked(Record, Response.HeaderSize))
					this.RemoveContentLocked(Record);
				else
				{
					Response.Content = Record.Content.Length == Record.Content.Capacity ? Record.Content.GetBuffer() : Record.Content.ToArray();
					Record.Response = Response;
					Record.Content = null;
				}

				Record.Expires = DateTime.UtcNow + this.lifetime;
				Record.Completed = true;
				Record.Node = this.completed.AddLast(Record);

				if (!this.completedByClient.TryGetValue(Record.Client, out Queue<IdempotencyRecord> Responses))
					this.completedByClient[Record.Client] = Responses = new Queue<IdempotencyRecord>();

				Responses.Enqueue(Record);

				if (Responses.Count > MaxResponsesPerClient)
					this.RemoveLocked(Responses.Peek());

				if (this.completed.Count > MaxResponses)
					this.RemoveLocked(this.completed.First.Value);

				if (this.completed.Count == 1)
					this.timer.Change(this.lifetime, Timeout.InfiniteTimeSpan);
			}
		}

		private void RemoveExpired(object State)
		{
			try
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						return;

					DateTime Now = DateTime.UtcNow;

					this.RemoveExpiredLocked(Now);

					if (this.completed.Count > 0)
					{
						TimeSpan Next = this.completed.First.Value.Expires - Now;

						this.timer.Change(Next.TotalSeconds < 1 ? TimeSpan.FromSeconds(1) : Next, Timeout.InfiniteTimeSpan);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private void RemoveExpiredLocked(DateTime Now)
		{
			while (this.completed.Count > 0 && this.completed.First.Value.Expires <= Now)
				this.RemoveLocked(this.completed.First.Value);
		}

		/// <summary>
		/// Removes a record. It must be the oldest one, either of all, or of its client.
		/// </summary>
		private void RemoveLocked(IdempotencyRecord Record)
		{
			Queue<IdempotencyRecord> Responses = this.completedByClient[Record.Client];

			Responses.Dequeue();		// Also the oldest one of its client, if it is the oldest one of all.
			if (Responses.Count == 0)
				this.completedByClient.Remove(Record.Client);

			this.RemoveContentLocked(Record);
			this.completed.Remove(Record.Node);
			this.records.Remove(Record.Key);
		}

		private void RemoveContentLocked(IdempotencyRecord Record)
		{
			this.size -= Record.Size;

			Record.Size = 0;
			Record.Content = null;
			Record.Response = null;
		}

		/// <summary>
		/// Adds to the size of a response, if there is room for it. If necessary, the oldest responses are removed.
		/// </summary>
		private bool AddSizeLocked(IdempotencyRecord Record, int Count)
		{
			if (Record.Size + Count > MaxResponseSize)
				return false;

			LinkedListNode<IdempotencyRecord> Loop = this.completed.First;

			while (this.size + Count > this.maxSize && !(Loop is null))
			{
				if (Loop.Value.Size > 0)
					this.RemoveContentLocked(Loop.Value);

				Loop = Loop.Next;
			}

			if (this.size + Count > this.maxSize)
				return false;

			Record.Size += Count;
			this.size += Count;

			return true;
		}
	}
}
