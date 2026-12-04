using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using Waher.Persistence.Queues;

namespace Waher.Persistence.MongoDB
{
	/// <summary>
	/// Persists queue items in a MongoDB collection.
	/// </summary>
	internal sealed class MongoQueue : IPersistedQueue
	{
		private readonly MongoDBProvider provider;
		private readonly string name;
		private readonly IMongoCollection<BsonDocument> collection;
		private readonly Action onDisposed;
		private readonly object sync = new();
		private TaskCompletionSource<bool> changed = new(TaskCreationOptions.RunContinuationsAsynchronously);
		private volatile bool disposed;
		private int waiting;

		internal MongoQueue(MongoDBProvider Provider, string Name, Action OnDisposed)
		{
			this.provider = Provider;
			this.name = Name;
			this.collection = Provider.GetCollection(QueuedItem.QueuedItemCollectionName);
			this.onDisposed = OnDisposed;
		}

		/// <inheritdoc/>
		public Task<bool> Enqueue(object Item) => this.Enqueue(Item, int.MaxValue);

		/// <inheritdoc/>
		public async Task<bool> Enqueue(object Item, int TimeoutMilliseconds)
		{
			ArgumentNullException.ThrowIfNull(Item);
			ArgumentOutOfRangeException.ThrowIfNegative(TimeoutMilliseconds);
			if (this.disposed)
				return false;
			await this.provider.Insert(new QueuedItem { QueueName = this.name, CreatedUtc = DateTime.UtcNow, Content = Item });
			lock (this.sync)
			{
				this.changed.TrySetResult(true);
				this.changed = new(TaskCreationOptions.RunContinuationsAsynchronously);
			}
			return true;
		}

		/// <inheritdoc/>
		public Task<object> TryDequeue() => this.Dequeue(0);
		/// <inheritdoc/>
		public Task<object> Dequeue() => this.Dequeue(int.MaxValue);

		/// <inheritdoc/>
		public async Task<object> Dequeue(int TimeoutMilliseconds)
		{
			ArgumentOutOfRangeException.ThrowIfNegative(TimeoutMilliseconds);
			Stopwatch Clock = Stopwatch.StartNew();
			while (!this.disposed)
			{
				Task Signal;
				lock (this.sync)
					Signal = this.changed.Task;
				BsonDocument Doc = await this.collection.FindOneAndDeleteAsync(new BsonDocument("QueueName", this.name),
					new FindOneAndDeleteOptions<BsonDocument> { Sort = Order });
				if (Doc is not null)
					return this.provider.ReadDynamic(Doc["Content"]);
				int Remaining = (int)Math.Max(0, TimeoutMilliseconds - Clock.ElapsedMilliseconds);
				if (Remaining == 0)
					break;
				Interlocked.Increment(ref this.waiting);
				try
				{
					// Other processes can enqueue without signaling this provider.
					await Task.WhenAny(Signal, Task.Delay(Math.Min(Remaining, 250)));
				}
				finally
				{
					Interlocked.Decrement(ref this.waiting);
				}
			}
			return null;
		}

		private static readonly SortDefinition<BsonDocument> Order = new BsonDocument { { "CreatedUtc", 1 }, { "_id", 1 } };

		/// <inheritdoc/>
		public async Task<object> Peek()
		{
			if (this.disposed)
				return null;
			BsonDocument Doc = await this.collection.Find(new BsonDocument("QueueName", this.name)).Sort(Order).FirstOrDefaultAsync();
			return Doc is null ? null : this.provider.ReadDynamic(Doc["Content"]);
		}

		/// <inheritdoc/>
		public Task Clear() => this.collection.DeleteManyAsync(new BsonDocument("QueueName", this.name));
		/// <inheritdoc/>
		public Task<int> GetNrDequeuers() => Task.FromResult(Volatile.Read(ref this.waiting));
		/// <inheritdoc/>
		public Task<int> GetNrEnqueuers() => Task.FromResult(0);

		/// <inheritdoc/>
		[Obsolete("Use DisposeAsync instead.")]
		public void Dispose() => this.DisposeAsync().GetAwaiter().GetResult();

		/// <inheritdoc/>
		public Task DisposeAsync()
		{
			lock (this.sync)
			{
				if (this.disposed)
					return Task.CompletedTask;
				this.disposed = true;
				this.changed.TrySetResult(false);
			}
			this.onDisposed();
			return Task.CompletedTask;
		}
	}
}
