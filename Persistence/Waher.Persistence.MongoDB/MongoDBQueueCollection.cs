using System.Threading.Tasks;
using Waher.Persistence.Queues;
using Waher.Runtime.Inventory;

namespace Waher.Persistence.MongoDB
{
	/// <summary>
	/// Provides persisted queues for a MongoDB database.
	/// </summary>
	public class MongoDBQueueCollection : IPersistedQueueCollection
	{
		internal const string CollectionName = "PersistentQueues";

		/// <inheritdoc/>
		public Grade Supports(IDatabaseProvider Provider)
		{
			return Provider is MongoDBProvider ? Grade.Ok : Grade.NotAtAll;
		}

		/// <inheritdoc/>
		public Task<IPersistedQueue> GetQueue(IDatabaseProvider Provider, string QueueName, bool CanBeNull)
		{
			return ((MongoDBProvider)Provider).OpenQueue(QueueName, CanBeNull);
		}

		/// <inheritdoc/>
		public Task<string[]> GetQueues(IDatabaseProvider Provider)
		{
			return ((MongoDBProvider)Provider).GetMongoDBQueues();
		}
	}
}
