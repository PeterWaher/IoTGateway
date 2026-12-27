using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Events;
using Waher.Persistence.Filters;
using Waher.Persistence.MongoDB.Serialization;
using Waher.Persistence.MongoDB.Serialization.ReferenceTypes;
using Waher.Persistence.MongoDB.Serialization.ValueTypes;
using Waher.Persistence.Queues;
using Waher.Persistence.Serialization;
using Waher.Runtime.Cache;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Runtime.Profiling;
using Waher.Script.Abstraction.Elements;

namespace Waher.Persistence.MongoDB
{
	/// <summary>
	/// MongoDB database provider.
	/// </summary>
	public class MongoDBProvider : IDatabaseProvider, IDisposable
	{
		private readonly Dictionary<string, IMongoCollection<BsonDocument>> collections = [];
		private readonly Dictionary<Type, IObjectSerializer> serializers = [];
		private readonly Dictionary<string, MongoQueue> queues = [];
		private readonly Dictionary<object, Task> operations = new(ReferenceEqualityComparer.Instance);
		private MongoDBProviderOptions options;
		private byte[] encryptionKey;
		private MongoClientSettings settings;
		private MongoClient client;
		private IMongoDatabase database;
		private string id;
		private string defaultCollectionName;
		private string lastCollectionName = null;
		private string databaseName = null;
		private IMongoCollection<BsonDocument> lastCollection = null;
		private IMongoCollection<BsonDocument> defaultCollection;

		/// <summary>
		/// MongoDB database provider, for a local MongoDB database.
		/// </summary>
		/// <param name="DatabaseName">Name of database.</param>
		/// <param name="DefaultCollectionName">Default Collection Name.</param>
		public MongoDBProvider(string DatabaseName, string DefaultCollectionName)
			: this(DatabaseName, DefaultCollectionName, false)
		{
		}

		/// <summary>
		/// MongoDB database provider, for a local MongoDB database.
		/// </summary>
		/// <param name="DatabaseName">Name of database.</param>
		/// <param name="DefaultCollectionName">Default Collection Name.</param>
		/// <param name="UseTls">If the connection to MongoDB should use TLS.</param>
		public MongoDBProvider(string DatabaseName, string DefaultCollectionName, bool UseTls)
			: this(new MongoClientSettings { UseTls = UseTls }, DatabaseName, DefaultCollectionName)
		{
		}

		/// <summary>
		/// MongoDB database provider.
		/// </summary>
		/// <param name="HostName">Host name of MongoDB server.</param>
		/// <param name="DatabaseName">Name of database.</param>
		/// <param name="DefaultCollectionName">Name of default collection.</param>
		public MongoDBProvider(string HostName, string DatabaseName, string DefaultCollectionName)
			: this(HostName, DatabaseName, DefaultCollectionName, false)
		{
		}

		/// <summary>
		/// MongoDB database provider.
		/// </summary>
		/// <param name="HostName">Host name of MongoDB server.</param>
		/// <param name="DatabaseName">Name of database.</param>
		/// <param name="DefaultCollectionName">Name of default collection.</param>
		/// <param name="UseTls">If the connection to MongoDB should use TLS.</param>
		public MongoDBProvider(string HostName, string DatabaseName, string DefaultCollectionName, bool UseTls)
		{
			MongoClientSettings Settings = new()
			{
				Server = new MongoServerAddress(HostName),
				UseTls = UseTls
			};

			this.Init(Settings, DatabaseName, DefaultCollectionName);
		}

		/// <summary>
		/// MongoDB database provider.
		/// </summary>
		/// <param name="HostName">Host name of MongoDB server.</param>
		/// <param name="Port">Port number used to connect to MongoDB server.</param>
		/// <param name="DatabaseName">Name of database.</param>
		/// <param name="DefaultCollectionName">Name of default collection.</param>
		public MongoDBProvider(string HostName, int Port, string DatabaseName, string DefaultCollectionName)
			: this(HostName, Port, DatabaseName, DefaultCollectionName, false)
		{
		}

		/// <summary>
		/// MongoDB database provider.
		/// </summary>
		/// <param name="HostName">Host name of MongoDB server.</param>
		/// <param name="Port">Port number used to connect to MongoDB server.</param>
		/// <param name="DatabaseName">Name of database.</param>
		/// <param name="DefaultCollectionName">Name of default collection.</param>
		/// <param name="UseTls">If the connection to MongoDB should use TLS.</param>
		public MongoDBProvider(string HostName, int Port, string DatabaseName, string DefaultCollectionName, bool UseTls)
		{
			MongoClientSettings Settings = new()
			{
				Server = new MongoServerAddress(HostName, Port),
				UseTls = UseTls
			};

			this.Init(Settings, DatabaseName, DefaultCollectionName);
		}

		/// <summary>
		/// MongoDB database provider.
		/// </summary>
		/// <param name="Settings">Connection settings.</param>
		/// <param name="DatabaseName">Name of database.</param>
		/// <param name="DefaultCollectionName">Name of default collection.</param>
		public MongoDBProvider(MongoClientSettings Settings, string DatabaseName, string DefaultCollectionName)
		{
			this.Init(Settings, DatabaseName, DefaultCollectionName);
		}

		/// <summary>
		/// MongoDB database provider with configurable reference caching, representation of Object IDs and field encryption.
		/// </summary>
		/// <param name="Settings">Connection settings.</param>
		/// <param name="DatabaseName">Name of database.</param>
		/// <param name="DefaultCollectionName">Name of default collection.</param>
		/// <param name="Options">Reference cache settings, representation of Object IDs and an optional encryption key.</param>
		public MongoDBProvider(MongoClientSettings Settings, string DatabaseName, string DefaultCollectionName, MongoDBProviderOptions Options)
		{
			this.Init(Settings, DatabaseName, DefaultCollectionName, Options);
		}

		private void Init(MongoClientSettings Settings, string DatabaseName, string DefaultCollectionName, MongoDBProviderOptions Options = null)
		{
			this.options = Options ?? new MongoDBProviderOptions();
			ArgumentOutOfRangeException.ThrowIfNegative(this.options.ReferenceCacheCapacity);
			this.encryptionKey = this.options.EncryptionKey;
			if (this.encryptionKey is not null && this.encryptionKey.Length != 32)
				throw new ArgumentException("The field encryption key must be 32 bytes.", nameof(Options));
			if (this.options.ReferenceCacheCapacity > 0)
				this.loadCache = new Cache<string, object>(this.options.ReferenceCacheCapacity, this.options.ReferenceCacheLifetime, this.options.ReferenceCacheIdleTime, true);
			this.settings = Settings;
			this.id = Guid.NewGuid().ToString().Replace("-", string.Empty);
			this.client = new MongoClient(Settings);
			this.database = this.client.GetDatabase(DatabaseName);
			this.databaseName = DatabaseName;

			this.defaultCollectionName = DefaultCollectionName;
			this.defaultCollection = this.GetCollection(this.defaultCollectionName);

			ConstructorInfo DefaultConstructor;
			IObjectSerializer S;

			foreach (Type T in Types.GetTypesImplementingInterface(typeof(IObjectSerializer)))
			{
				try
				{
					DefaultConstructor = Types.GetDefaultConstructor(T);
					if (DefaultConstructor is null)
						continue;

					S = DefaultConstructor.Invoke(Types.NoParameters) as IObjectSerializer;
					if (S is null)
						continue;
				}
				catch (Exception)
				{
					continue;
				}

				this.serializers[S.ValueType] = S;
			}

			this.serializers[typeof(GenericObject)] = new GenericObjectSerializer(this, false);
			this.serializers[typeof(object)] = new GenericObjectSerializer(this, true);
		}

		/// <summary>
		/// Verifies the connection by sending a ping to the database.
		/// </summary>
		/// <param name="Settings">Connection settings.</param>
		/// <param name="DatabaseName">Name of database.</param>
		public static async Task TestConnection(MongoClientSettings Settings, string DatabaseName)
		{
			using MongoClient Client = new(Settings);
			await Client.GetDatabase(DatabaseName).RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
		}

		/// <summary>
		/// Unique identifier for this provider instance.
		/// </summary>
		public string Id => this.id;

		/// <summary>
		/// Number of bytes used by an Object ID.
		/// </summary>
		public int ObjectIdByteCount => 12;

		/// <summary>
		/// If Object IDs in members of type <see cref="string"/> and <see cref="byte"/> array are represented as GUIDs.
		/// </summary>
		public bool GuidObjectIds => this.options.GuidObjectIds;

		/// <summary>
		/// Gets a collection.
		/// </summary>
		/// <param name="CollectionName">Name of collection.</param>
		/// <returns>Collection</returns>
		public IMongoCollection<BsonDocument> GetCollection(string CollectionName)
		{
			if (string.IsNullOrEmpty(CollectionName))
				CollectionName = this.defaultCollectionName;

			IMongoCollection<BsonDocument> Result;

			lock (this.collections)
			{
				if (CollectionName == this.lastCollectionName)
					Result = this.lastCollection;
				else
				{
					if (!this.collections.TryGetValue(CollectionName, out Result))
					{
						Result = this.database.GetCollection<BsonDocument>(CollectionName);
						this.collections[CollectionName] = Result;
					}

					this.lastCollection = Result;
					this.lastCollectionName = CollectionName;
				}
			}

			return Result;
		}

		/// <summary>
		/// Underlying MongoDB client.
		/// </summary>
		public MongoClient Client => this.client;

		/// <summary>
		/// Default collection name.
		/// </summary>
		public string DefaultCollectionName => this.defaultCollectionName;

		/// <summary>
		/// Default collection.
		/// </summary>
		public IMongoCollection<BsonDocument> DefaultCollection => this.defaultCollection;

		/// <summary>
		/// Returns a serializer for a given type.
		/// </summary>
		/// <param name="Type">Type of objects to serialize.</param>
		/// <returns>Object serializer.</returns>
		public IObjectSerializer GetObjectSerializer(Type Type)
		{
			IObjectSerializer Result;
			TypeInfo TI = Type.GetTypeInfo();

			lock (this.collections)
			{
				if (this.serializers.TryGetValue(Type, out Result))
				{
					if (Result is ObjectSerializer Serializer)
						Serializer.EnsureIndices();

					return Result;
				}

				if (TI.IsEnum)
					Result = new EnumSerializer(Type);
				else if (typeof(BsonValue).IsAssignableFrom(Type) || Type == typeof(ObjectId) || Type == typeof(System.Text.RegularExpressions.Regex))
					Result = new NativeValueSerializer(Type);
				else if (Type == typeof(SkiaSharp.SKImage) || Type == typeof(SkiaSharp.SKBitmap))
					Result = new ImageSerializer(Type);
				else if (Type.IsArray)
				{
					Type ElementType = Type.GetElementType();
					Type T = Types.GetType(typeof(ByteArraySerializer).FullName.Replace("ByteArray", "Array"));
					Type SerializerType = T.MakeGenericType([ElementType]);
					Result = (IObjectSerializer)Activator.CreateInstance(SerializerType, this);
				}
				else if (TI.IsGenericType)
				{
					Type GT = Type.GetGenericTypeDefinition();
					if ((GT == typeof(Dictionary<,>) || GT == typeof(SortedDictionary<,>)) && Type.GenericTypeArguments[0] == typeof(string))
					{
						Type SerializerType = typeof(StringMapSerializer<,>).MakeGenericType(Type, Type.GenericTypeArguments[1]);
						Result = (IObjectSerializer)Activator.CreateInstance(SerializerType, this);
					}
					else if (GT == typeof(KeyValuePair<,>))
					{
						Type SerializerType = typeof(KeyValuePairSerializer<,>).MakeGenericType(Type.GenericTypeArguments);
						Result = (IObjectSerializer)Activator.CreateInstance(SerializerType, this);
					}
					else if (GT == typeof(Nullable<>))
					{
						Type NullableType = Type.GenericTypeArguments[0];

						if (NullableType.IsEnum)
							Result = new Serialization.NullableTypes.NullableEnumSerializer(NullableType);
						else
							Result = null;
					}
					else
						Result = null;
				}
				else
					Result = null;

				if (Result is not null)
				{
					this.serializers[Type] = Result;

					return Result;
				}
			}

			Result = new ObjectSerializer(Type, this);
			lock (this.collections)
			{
				if (this.serializers.TryGetValue(Type, out IObjectSerializer Existing))
					return Existing;

				this.serializers[Type] = Result;
			}

			return Result;
		}

		/// <summary>
		/// Gets the object serializer corresponding to a specific object.
		/// </summary>
		/// <param name="Object">Object to serialize</param>
		/// <returns>Object Serializer</returns>
		public ObjectSerializer GetObjectSerializerEx(object Object)
		{
			return this.GetObjectSerializerEx(Object.GetType());
		}

		/// <summary>
		/// Gets the object serializer corresponding to a specific object.
		/// </summary>
		/// <param name="Type">Type of object to serialize.</param>
		/// <returns>Object Serializer</returns>
		public ObjectSerializer GetObjectSerializerEx(Type Type)
		{
			if (this.GetObjectSerializer(Type) is not ObjectSerializer Serializer)
				throw new Exception("Objects of type " + Type.FullName + " must be embedded.");

			return Serializer;
		}

		/// <summary>
		/// Begins an operation on one or more objects. MongoDB processes operations on different connections concurrently. Operations on
		/// the same object instance are therefore performed one at a time, in the order they are requested, and use the state the object
		/// has when it is their turn. Otherwise, an update could reach the database before the insertion of the object, or an older state
		/// of the object could be stored last.
		/// </summary>
		/// <param name="Objects">Objects affected by the operation.</param>
		/// <returns>Operation, that must be disposed when it has completed.</returns>
		private async Task<ObjectOperation> BeginOperation(params object[] Objects)
		{
			ObjectOperation Operation = new(this.operations, Objects);
			await Operation.WaitForPrevious();
			return Operation;
		}

		private sealed class ObjectOperation : IDisposable
		{
			private readonly TaskCompletionSource<bool> completed = new(TaskCreationOptions.RunContinuationsAsynchronously);
			private readonly List<Task> previous = [];
			private readonly Dictionary<object, Task> operations;
			private readonly object[] objects;

			public ObjectOperation(Dictionary<object, Task> Operations, object[] Objects)
			{
				this.operations = Operations;
				this.objects = Objects;

				lock (Operations)
				{
					foreach (object Object in Objects)
					{
						if (Object is null)
							continue;

						if (Operations.TryGetValue(Object, out Task Previous) && Previous != this.completed.Task)
							this.previous.Add(Previous);

						Operations[Object] = this.completed.Task;
					}
				}
			}

			public Task WaitForPrevious()
			{
				return Task.WhenAll(this.previous);
			}

			public void Dispose()
			{
				lock (this.operations)
				{
					foreach (object Object in this.objects)
					{
						if (Object is not null && this.operations.TryGetValue(Object, out Task Last) && Last == this.completed.Task)
							this.operations.Remove(Object);
					}
				}

				this.completed.TrySetResult(true);
			}
		}

		/// <summary>
		/// Inserts an object into the database.
		/// </summary>
		/// <param name="Object">Object to insert.</param>
		public async Task Insert(object Object)
		{
			using ObjectOperation Operation = await this.BeginOperation(Object);
			ObjectSerializer Serializer = this.GetObjectSerializerEx(Object);
			string CollectionName = Serializer.CollectionName(Object);
			IMongoCollection<BsonDocument> Collection;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			if (Serializer.HasObjectIdField)
			{
				if (Serializer.HasObjectId(Object))
					throw new Exception("Object already has an Object ID. If updating an object, use the Update method.");
				else
					await Serializer.GetObjectId(Object, true);
			}
			else
			{
				Serializer.SetTimestamps(Object, true);
				BsonDocument Doc = Object.ToBsonDocument(Object.GetType(), Serializer);
				await Collection.InsertOneAsync(Doc);
			}
		}

		/// <summary>
		/// Inserts a collection of objects into the database.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		public Task Insert(params object[] Objects)
		{
			return this.Insert((IEnumerable<object>)Objects);
		}

		/// <summary>
		/// Inserts a collection of objects into the database.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		public async Task Insert(IEnumerable<object> Objects)
		{
			Dictionary<string, KeyValuePair<IMongoCollection<BsonDocument>, LinkedList<BsonDocument>>> DocumentsPerCollection = [];
			Type Type;
			Type LastType = null;
			ObjectSerializer Serializer = null;
			string CollectionName;
			string LastCollectionName = null;
			IMongoCollection<BsonDocument> Collection;
			IMongoCollection<BsonDocument> LastCollection = null;
			LinkedList<BsonDocument> Documents = null;
			BsonDocument Document;
			Dictionary<BsonDocument, KeyValuePair<ObjectSerializer, object>> AssignedIds = new(ReferenceEqualityComparer.Instance);
			object[] Items = Objects.ToArray();
			using ObjectOperation Operation = await this.BeginOperation(Items);

			foreach (object Object in Items)
			{
				Type = Object.GetType();

				if (Type != LastType)
				{
					Serializer = this.GetObjectSerializerEx(Type);
					LastType = Type;
				}

				CollectionName = Serializer.CollectionName(Object) ?? this.defaultCollectionName;
				if (CollectionName == LastCollectionName)
					Collection = LastCollection;
				else
				{
					LastCollectionName = CollectionName;

					if (string.IsNullOrEmpty(CollectionName))
						CollectionName = this.defaultCollectionName;

					if (DocumentsPerCollection.TryGetValue(CollectionName, out KeyValuePair<IMongoCollection<BsonDocument>, LinkedList<BsonDocument>> P))
						Collection = P.Key;
					else
					{
						Collection = this.GetCollection(CollectionName);
						P = new KeyValuePair<IMongoCollection<BsonDocument>, LinkedList<BsonDocument>>(Collection, new LinkedList<BsonDocument>());
						DocumentsPerCollection[CollectionName] = P;
					}

					Documents = P.Value;
					LastCollection = Collection;
				}

				Serializer.SetTimestamps(Object, true);
				if (Serializer.HasObjectIdField && !Serializer.HasObjectId(Object))
				{
					ObjectId Id = ObjectId.GenerateNewId();
					Serializer.SetObjectId(Object, Id);
					try
					{
						Document = Object.ToBsonDocument(Type, Serializer);
					}
					finally
					{
						Serializer.ClearObjectId(Object);
					}
					AssignedIds[Document] = new KeyValuePair<ObjectSerializer, object>(Serializer, Object);
				}
				else
					Document = Object.ToBsonDocument(Type, Serializer);
				Documents.AddLast(Document);
			}

			foreach (KeyValuePair<IMongoCollection<BsonDocument>, LinkedList<BsonDocument>> P2 in DocumentsPerCollection.Values)
			{
				int Inserted = 0;
				try
				{
					await P2.Key.InsertManyAsync(P2.Value);
					Inserted = P2.Value.Count;
				}
				catch (MongoBulkWriteException<BsonDocument> ex) when (ex.Result.IsAcknowledged)
				{
					Inserted = (int)ex.Result.InsertedCount;
					throw;
				}
				finally
				{
					foreach (BsonDocument Doc in P2.Value)
					{
						if (Inserted-- == 0)
							break;
						if (AssignedIds.TryGetValue(Doc, out KeyValuePair<ObjectSerializer, object> P))
							P.Key.SetObjectId(P.Value, Doc["_id"].AsObjectId);
					}
				}
			}
		}

		/// <summary>
		/// Inserts an object into the database, if unlocked. If locked, object will be inserted at next opportunity.
		/// </summary>
		/// <param name="Object">Object to insert.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public Task InsertLazy(object Object, ObjectCallback Callback)
			=> Process(Object, this.Insert(Object), Callback);

		/// <summary>
		/// Inserts an object into the database, if unlocked. If locked, object will be inserted at next opportunity.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public Task InsertLazy(object[] Objects, ObjectsCallback Callback)
			=> Process(Objects, this.Insert(Objects), Callback);

		/// <summary>
		/// Inserts an object into the database, if unlocked. If locked, object will be inserted at next opportunity.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public Task InsertLazy(IEnumerable<object> Objects, ObjectsCallback Callback)
		{
			object[] Snapshot = Objects.ToArray();
			return this.InsertLazy(Snapshot, Callback);
		}

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public Task<IEnumerable<T>> Find<T>(int Offset, int MaxCount, params string[] SortOrder)
			where T : class
		{
			return this.Find<T>(Offset, MaxCount, (Filter)null, SortOrder);
		}

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public Task<IEnumerable<T>> Find<T>(int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			string CollectionName = Serializer.CollectionName(null);
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Find<T>(Serializer, Collection, Offset, MaxCount, BsonFilter, null, SortOrder, PostFilter);
		}

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="ContinueAfter">Continue returning results after this object.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public Task<IEnumerable<T>> Find<T>(int Offset, int MaxCount, Filter Filter,
			T ContinueAfter, params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			string CollectionName = Serializer.CollectionName(null);
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Find(Serializer, Collection, Offset, MaxCount, BsonFilter, ContinueAfter, SortOrder, PostFilter);
		}

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="BsonFilter">Search filter.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public Task<IEnumerable<T>> Find<T>(int Offset, int MaxCount, FilterDefinition<BsonDocument> BsonFilter,
			params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			string CollectionName = Serializer.CollectionName(null);
			IMongoCollection<BsonDocument> Collection;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			return Find<T>(Serializer, Collection, Offset, MaxCount, BsonFilter, null, SortOrder);
		}

		/// <summary>
		/// Finds objects in a given collection.
		/// </summary>
		/// <param name="CollectionName">Collection Name</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public Task<IEnumerable<T>> Find<T>(string CollectionName, int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Find<T>(Serializer, Collection, Offset, MaxCount, BsonFilter, null, SortOrder, PostFilter);
		}

		/// <summary>
		/// Finds objects in a given collection.
		/// </summary>
		/// <param name="CollectionName">Collection Name</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="ContinueAfter">Continue returning results after this object.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public Task<IEnumerable<T>> Find<T>(string CollectionName, int Offset, int MaxCount, Filter Filter,
			T ContinueAfter, params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Find(Serializer, Collection, Offset, MaxCount, BsonFilter, ContinueAfter, SortOrder, PostFilter);
		}

		/// <summary>
		/// Finds objects in a given collection.
		/// </summary>
		/// <param name="CollectionName">Collection Name</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public Task<IEnumerable<object>> Find(string CollectionName, int Offset, int MaxCount, params string[] SortOrder)
		{
			return this.Find(CollectionName, Offset, MaxCount, null, SortOrder);
		}

		/// <summary>
		/// Finds objects in a given collection.
		/// </summary>
		/// <param name="CollectionName">Collection Name</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public Task<IEnumerable<object>> Find(string CollectionName, int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(object));
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Find<object>(Serializer, Collection, Offset, MaxCount, BsonFilter, null, SortOrder, PostFilter);
		}

		private static BsonDocument SortKeys(ObjectSerializer Serializer, string[] SortOrder)
		{
			BsonDocument Keys = new();
			foreach (string Field in SortOrder ?? [])
			{
				bool Descending = Field.StartsWith('-');
				Keys[Serializer.SortField(Descending ? Field[1..] : Field)] = Descending ? -1 : 1;
			}
			if (!Keys.Contains("_id"))
				Keys.Add("_id", 1);
			return Keys;
		}

		private static BsonDocument After(BsonDocument Bookmark, BsonDocument Sort)
		{
			// Form a lexicographic comparison with _id as a unique tiebreaker.
			BsonArray Prefix = [];
			BsonArray Alternatives = [];
			foreach (BsonElement Key in Sort)
			{
				BsonValue Value = new BsonDocument("$literal", GetField(Bookmark, Key.Name));

				BsonValue Field = new BsonDocument("$ifNull", new BsonArray { "$" + Key.Name, BsonNull.Value });
				BsonArray Operands = [Field, Value];
				BsonArray Branch = new(Prefix) { new BsonDocument(Key.Value.AsInt32 > 0 ? "$gt" : "$lt", Operands) };
				Alternatives.Add(new BsonDocument("$and", Branch));
				Prefix.Add(new BsonDocument("$eq", Operands));
			}
			return new BsonDocument("$expr", new BsonDocument("$or", Alternatives));
		}

		private static Task<IAsyncCursor<BsonDocument>> OpenCursor(ObjectSerializer Serializer, IMongoCollection<BsonDocument> Collection,
			FilterDefinition<BsonDocument> BsonFilter, BsonDocument Bookmark, string[] SortOrder, bool ApplyWindow, int Offset, int MaxCount,
			out BsonDocument DynamicSort)
		{
			BsonDocument Sort = SortKeys(Serializer, SortOrder);
			if (Serializer is GenericObjectSerializer && Sort.Names.Any(Name => Name != "_id"))
			{
				// With no declared type, a string and its _L sibling may be two ordinary fields.
				// Let MongoDB order both possible keys. The reader selects the one used by the serializer.
				DynamicSort = Sort;
				BsonDocument Projection = new("Document", "$$ROOT");
				BsonDocument Keys = new();
				BsonDocument AfterKeys = new();
				int i = 0;
				foreach (BsonElement Field in Sort)
				{
					string Key = Field.Name == "_id" ? "_id" : "k" + i++;
					Keys.Add(Key, Field.Value);
					if (Key != "_id")
					{
						BsonValue Original = "$" + Field.Name;
						BsonValue Lower = "$" + Field.Name + "_L";
						BsonDocument Pair = new("$and", new BsonArray
						{
							new BsonDocument("$eq", new BsonArray { new BsonDocument("$type", Original), "string" }),
							new BsonDocument("$eq", new BsonArray { new BsonDocument("$type", Lower), "string" }),
							new BsonDocument("$ne", new BsonArray { Original, Lower })
						});
						Projection.Add(Key, new BsonDocument("$cond", new BsonArray { Pair, new BsonArray { Original, Lower },
							new BsonArray { new BsonDocument("$ifNull", new BsonArray { Original, BsonNull.Value }) } }));
					}

					if (Bookmark is not null)
						AfterKeys.Add(Key, SortValue(Serializer, Bookmark, Field.Name));
				}

				IAggregateFluent<BsonDocument> Query = Collection.Aggregate().Match(BsonFilter).Project(Projection);
				foreach (string Key in Keys.Names)
				{
					if (Key != "_id")
						Query = Query.Unwind<BsonDocument>(Key);
				}

				if (Bookmark is not null)
					Query = Query.Match(After(AfterKeys, Keys));

				return Query.Sort(Keys).ToCursorAsync();
			}
			else
			{
				DynamicSort = null;
				if (Bookmark is not null)
					BsonFilter &= After(Bookmark, Sort);

				IFindFluent<BsonDocument, BsonDocument> Query = Collection.Find(BsonFilter).Sort(Sort);
				if (ApplyWindow)
					Query = Query.Skip(Offset).Limit(MaxCount);

				return Query.ToCursorAsync();
			}
		}

		private static BsonValue GetField(BsonDocument Document, string Path)
		{
			BsonValue Value = Document;
			foreach (string Part in Path.Split('.'))
				Value = Value.IsBsonDocument ? Value.AsBsonDocument.GetValue(Part, BsonNull.Value) : BsonNull.Value;

			return Value;
		}

		private static BsonValue SortValue(ObjectSerializer Serializer, BsonDocument Document, string Field)
		{
			BsonValue Original = GetField(Document, Field);
			if (!Original.IsString)
				return Original;

			BsonValue Lower = GetField(Document, Field + "_L");
			if (!Lower.IsString || Original == Lower)
				return Original;

			if (Serializer.ValueType == typeof(object) && Document.TryGetValue("_type", out BsonValue TypeName) && TypeName.IsString &&
				GeneratedObjectSerializerBase.ResolveType(TypeName.AsString) is Type Type &&
				Serializer.ProviderInstance.GetObjectSerializer(Type) is ObjectSerializer Typed && Typed.TryGetFieldType(Field, null, out Type FieldType))
			{
				return FieldType == typeof(CaseInsensitiveString) ? Lower : Original;
			}

			return ((CaseInsensitiveString)Original.AsString).LowerCase == Lower.AsString ? Lower : Original;
		}

		private static bool SelectSortKey(ObjectSerializer Serializer, BsonDocument Row, BsonDocument Sort, out BsonDocument Document)
		{
			if (Sort is null)
			{
				Document = Row;
				return true;
			}

			Document = Row["Document"].AsBsonDocument;
			int i = 0;
			foreach (string Field in Sort.Names)
			{
				if (Field != "_id" && Row["k" + i++] != SortValue(Serializer, Document, Field))
					return false;
			}

			return true;
		}

		private static async Task<IEnumerable<T>> Find<T>(ObjectSerializer Serializer, IMongoCollection<BsonDocument> Collection,
			int Offset, int MaxCount, FilterDefinition<BsonDocument> BsonFilter, T ContinueAfter, string[] SortOrder,
			Predicate<object> PostFilter = null, BsonDocument Bookmark = null, Action<BsonDocument> Selected = null)
			where T : class
		{
			ArgumentOutOfRangeException.ThrowIfNegative(Offset);
			ArgumentOutOfRangeException.ThrowIfNegative(MaxCount);
			if (MaxCount == 0)
				return Array.Empty<T>();

			if (ContinueAfter is not null)
				Bookmark = ContinueAfter.ToBsonDocument(ContinueAfter.GetType(), Serializer.ProviderInstance.GetObjectSerializerEx(ContinueAfter));

			bool ApplyWindow = PostFilter is null && (typeof(T) == typeof(object) || typeof(T) == typeof(GenericObject));
			using IAsyncCursor<BsonDocument> Cursor = await OpenCursor(Serializer, Collection, BsonFilter, Bookmark, SortOrder,
				ApplyWindow, Offset, MaxCount, out BsonDocument DynamicSort);
			if (ApplyWindow && DynamicSort is null)
				Offset = 0;

			LinkedList<T> Result = new();
			BsonDeserializationArgs Args = new()
			{
				NominalType = typeof(T)
			};

			while (await Cursor.MoveNextAsync())
			{
				foreach (BsonDocument Row in Cursor.Current)
				{
					if (!SelectSortKey(Serializer, Row, DynamicSort, out BsonDocument Document))
						continue;

					using BsonDocumentReader Reader = new(Document);
					BsonDeserializationContext Context = BsonDeserializationContext.CreateRoot(Reader);

					if (Serializer.Deserialize(Context, Args) is T Obj && (PostFilter is null || PostFilter(Obj)))
					{
						if (Offset > 0)
						{
							Offset--;
							continue;
						}
						if (Obj is GenericObject Generic)
							Generic.CollectionName = Collection.CollectionNamespace.CollectionName;
						Result.AddLast(Obj);
						Selected?.Invoke(Document);
						if (--MaxCount == 0)
							return Result;
					}
				}
			}

			return Result;
		}

		internal static bool Compare(FilterFieldValue Field, object Value)
		{
			// As in MongoDB, values are also different if their types cannot be compared with each other.
			if (Field is FilterFieldNotEqualTo)
				return !Compare(new FilterFieldEqualTo(Field.FieldName, Field.Value), Value);

			if (Value is null || Field.Value is null)
			{
				return Equals(Value, Field.Value) &&
					(Field is FilterFieldEqualTo || Field is FilterFieldGreaterOrEqualTo || Field is FilterFieldLesserOrEqualTo);
			}

			if ((Value is string or CaseInsensitiveString && IsText(Field.Value)) || (Field.Value is string or CaseInsensitiveString && IsText(Value)))
			{
				string Left = Value.ToString();
				string Right = Field.Value.ToString();
				if (Value is CaseInsensitiveString || Field.Value is CaseInsensitiveString)
				{
					Left = (Value as CaseInsensitiveString)?.LowerCase ?? Left.ToLower();
					Right = (Field.Value as CaseInsensitiveString)?.LowerCase ?? Right.ToLower();
				}

				return Compare(Field, Encoding.UTF8.GetBytes(Left).AsSpan().SequenceCompareTo(Encoding.UTF8.GetBytes(Right)));
			}
			else if (Value is DateTime Time && Field.Value is DateTime OtherTime)
				return Compare(Field, BsonUtils.ToMillisecondsSinceEpoch(Time).CompareTo(BsonUtils.ToMillisecondsSinceEpoch(OtherTime)));
			else if (IsExactNumber(Value) && IsExactNumber(Field.Value))
				return Compare(Field, decimal.Compare(System.Convert.ToDecimal(Value), System.Convert.ToDecimal(Field.Value)));
			else if (Value is byte[] Bytes && Field.Value is byte[] OtherBytes)
				return Compare(Field, Bytes.AsSpan().SequenceCompareTo(OtherBytes));
			else if (Value is ObjectId Id && Field.Value is ObjectId OtherId)
				return Compare(Field, Id.CompareTo(OtherId));

			return Field.Compare(Value);
		}

		// Types of values that are stored as strings in members of type object.
		private static bool IsText(object Value) => Value is string or CaseInsensitiveString or char or Guid or TimeSpan or Enum;

		private static bool IsExactNumber(object Value) => Value is sbyte or byte or short or ushort or int or uint or long or ulong or decimal;

		private static bool Compare(FilterFieldValue Field, int Comparison)
		{
			return Field switch
			{
				FilterFieldEqualTo => Comparison == 0,
				FilterFieldNotEqualTo => Comparison != 0,
				FilterFieldGreaterThan => Comparison > 0,
				FilterFieldGreaterOrEqualTo => Comparison >= 0,
				FilterFieldLesserThan => Comparison < 0,
				FilterFieldLesserOrEqualTo => Comparison <= 0,
				_ => throw UnknownFilterType(Field)
			};
		}

		internal static FilterDefinition<BsonDocument> Convert(FilterFieldValue Field, ObjectSerializer Serializer)
		{
			FilterDefinition<BsonDocument> Result = IncludeTypedValues(ConvertFilter(Field, Serializer), Field, Serializer);
			if (Serializer.TryGetDefault(Field.FieldName, out object DefaultValue))
			{
				string Name = Serializer.ToShortName(Field.FieldName);
				if (Compare(Field, DefaultValue))
					Result |= Builders<BsonDocument>.Filter.Exists(Name, false);
				else
					Result &= Builders<BsonDocument>.Filter.Exists(Name);
			}

			return Result;
		}

		/// <summary>
		/// If a field can contain values of any type, values can have been stored together with their types. (See <see cref="WriteDynamic"/>.)
		/// This method makes sure a condition includes such values.
		/// </summary>
		/// <param name="Condition">Condition on the value itself.</param>
		/// <param name="Filter">Filter the condition was created from.</param>
		/// <param name="Serializer">Serializer of the objects to search.</param>
		/// <returns>Condition to use.</returns>
		private static FilterDefinition<BsonDocument> IncludeTypedValues(FilterDefinition<BsonDocument> Condition, FilterFieldValue Filter,
			ObjectSerializer Serializer)
		{
			object Value = Filter.Value;
			string FieldName = Serializer.ToShortName(Filter.FieldName, ref Value);
			bool HasType = Serializer.TryGetFieldType(Filter.FieldName, null, out Type FieldType);

			if (Value is null or CaseInsensitiveString || FieldName == "_id" || (HasType && !IsDynamic(FieldType)))
				return Condition;

			FilterDefinitionBuilder<BsonDocument> Builder = Builders<BsonDocument>.Filter;
			BsonValue Stored = Serializer.ProviderInstance.WriteValue(Value);
			BsonValue[] Forms = Serializer.ProviderInstance.GetDynamicForms(Value);
			FilterDefinition<BsonDocument> Result;

			if (Filter is FilterFieldEqualTo or FilterFieldNotEqualTo && Forms.Length > 1 && !Stored.IsNumeric)
			{
				// Comparing entire documents makes it possible for MongoDB to find the values using an index.
				// Versions before 3.0.0 only stored the value.
				Result = Builder.In(FieldName, Forms.Append(Stored));
			}
			else
			{
				// Numbers and strings are compared with values of all types. The condition that the field contains a document limits
				// the part of an index that has to be searched.
				Result = CreateCondition(Filter, FieldName, Stored) |
					(Builder.Gte<BsonValue>(FieldName, new BsonDocument()) & CreateCondition(Filter, FieldName + "._value", Stored));
			}

			if (Filter is FilterFieldNotEqualTo)
				Result = Builder.Not(Result);

			// If the type of the field is not known, it can also be declared as a char or an enumeration. These are stored as numbers.
			if (HasType || Value is not (char or Enum))
				return Result;
			else if (Filter is FilterFieldNotEqualTo)
				return Condition & Result;
			else
				return Condition | Result;
		}

		// Creates a condition on a stored value. If selecting values that are not equal, the opposite condition is created.
		private static FilterDefinition<BsonDocument> CreateCondition(FilterFieldValue Filter, string FieldName, BsonValue Value)
		{
			FilterDefinitionBuilder<BsonDocument> Builder = Builders<BsonDocument>.Filter;

			return Filter switch
			{
				FilterFieldEqualTo or FilterFieldNotEqualTo => Builder.Eq(FieldName, Value),
				FilterFieldGreaterThan => Builder.Gt(FieldName, Value),
				FilterFieldGreaterOrEqualTo => Builder.Gte(FieldName, Value),
				FilterFieldLesserThan => Builder.Lt(FieldName, Value),
				FilterFieldLesserOrEqualTo => Builder.Lte(FieldName, Value),
				_ => throw UnknownFilterType(Filter)
			};
		}

		private static FilterDefinition<BsonDocument> ConvertFilter(FilterFieldValue Filter, ObjectSerializer Serializer)
		{
			object Value = Filter.Value;
			string FieldName = Serializer.ToShortName(Filter.FieldName, ref Value);
			bool HasType = Serializer.TryGetFieldType(Filter.FieldName, null, out Type FieldType);

			switch (Filter)
			{
				case FilterFieldEqualTo:
				{
					if (Value is string s)
					{
						if (HasType && FieldType == typeof(CaseInsensitiveString))
							return Builders<BsonDocument>.Filter.Eq<string>(FieldName + "_L", ((CaseInsensitiveString)s).LowerCase);
						else
							return Builders<BsonDocument>.Filter.Eq<string>(FieldName, s);
					}
					else if (Value is CaseInsensitiveString cis)
						return Builders<BsonDocument>.Filter.Eq<string>(FieldName + "_L", cis.LowerCase);
					else if (Value is sbyte i8)
						return Builders<BsonDocument>.Filter.Eq<int>(FieldName, i8);
					else if (Value is short i16)
						return Builders<BsonDocument>.Filter.Eq<int>(FieldName, i16);
					else if (Value is int i32)
						return Builders<BsonDocument>.Filter.Eq<int>(FieldName, i32);
					else if (Value is long i64)
						return Builders<BsonDocument>.Filter.Eq<long>(FieldName, i64);
					else if (Value is byte ui8)
						return Builders<BsonDocument>.Filter.Eq<int>(FieldName, ui8);
					else if (Value is ushort ui16)
						return Builders<BsonDocument>.Filter.Eq<int>(FieldName, ui16);
					else if (Value is uint ui32)
						return Builders<BsonDocument>.Filter.Eq<long>(FieldName, ui32);
					else if (Value is ulong ui64)
						return Builders<BsonDocument>.Filter.Eq<Decimal128>(FieldName, ui64);
					else if (Value is double d)
						return Builders<BsonDocument>.Filter.Eq<double>(FieldName, d);
					else if (Value is float f)
						return Builders<BsonDocument>.Filter.Eq<double>(FieldName, f);
					else if (Value is decimal d2)
						return Builders<BsonDocument>.Filter.Eq<Decimal128>(FieldName, d2);
					else if (Value is bool b)
						return Builders<BsonDocument>.Filter.Eq<bool>(FieldName, b);
					else if (Value is DateTime DT)
						return Builders<BsonDocument>.Filter.Eq<DateTime>(FieldName, DT);
					else if (Value is TimeSpan TS)
						return Builders<BsonDocument>.Filter.Eq<string>(FieldName, TS.ToString());
					else if (Value is Guid Guid)
						return Builders<BsonDocument>.Filter.Eq<string>(FieldName, Guid.ToString());
					else if (Value is ObjectId ObjectId)
						return Builders<BsonDocument>.Filter.Eq<ObjectId>(FieldName, ObjectId);
					else if (Value is byte[] Bin)
						return Builders<BsonDocument>.Filter.Eq<byte[]>(FieldName, Bin);
					else if (Value is null)
						return Builders<BsonDocument>.Filter.Eq<BsonValue>(FieldName, BsonNull.Value);
					else if (Value is char Character)
						return Builders<BsonDocument>.Filter.Eq<int>(FieldName, Character);
					else if (Value is Enum Enum)
						return Builders<BsonDocument>.Filter.Eq<BsonValue>(FieldName, Serializer.ProviderInstance.WriteValue(System.Convert.ChangeType(Enum, Enum.GetUnderlyingType(Enum.GetType()))));
					else
						throw UnhandledFilterValueDataType(Serializer.ValueType.FullName, FieldName, Value);
				}
				case FilterFieldNotEqualTo:
				{
					if (Value is string s)
					{
						if (HasType && FieldType == typeof(CaseInsensitiveString))
							return Builders<BsonDocument>.Filter.Ne<string>(FieldName + "_L", ((CaseInsensitiveString)s).LowerCase);
						else
							return Builders<BsonDocument>.Filter.Ne<string>(FieldName, s);
					}
					else if (Value is CaseInsensitiveString cis)
						return Builders<BsonDocument>.Filter.Ne<string>(FieldName + "_L", cis.LowerCase);
					else if (Value is sbyte i8)
						return Builders<BsonDocument>.Filter.Ne<int>(FieldName, i8);
					else if (Value is short i16)
						return Builders<BsonDocument>.Filter.Ne<int>(FieldName, i16);
					else if (Value is int i32)
						return Builders<BsonDocument>.Filter.Ne<int>(FieldName, i32);
					else if (Value is long i64)
						return Builders<BsonDocument>.Filter.Ne<long>(FieldName, i64);
					else if (Value is byte ui8)
						return Builders<BsonDocument>.Filter.Ne<int>(FieldName, ui8);
					else if (Value is ushort ui16)
						return Builders<BsonDocument>.Filter.Ne<int>(FieldName, ui16);
					else if (Value is uint ui32)
						return Builders<BsonDocument>.Filter.Ne<long>(FieldName, ui32);
					else if (Value is ulong ui64)
						return Builders<BsonDocument>.Filter.Ne<Decimal128>(FieldName, ui64);
					else if (Value is double d)
						return Builders<BsonDocument>.Filter.Ne<double>(FieldName, d);
					else if (Value is float f)
						return Builders<BsonDocument>.Filter.Ne<double>(FieldName, f);
					else if (Value is decimal d2)
						return Builders<BsonDocument>.Filter.Ne<Decimal128>(FieldName, d2);
					else if (Value is bool b)
						return Builders<BsonDocument>.Filter.Ne<bool>(FieldName, b);
					else if (Value is DateTime DT)
						return Builders<BsonDocument>.Filter.Ne<DateTime>(FieldName, DT);
					else if (Value is TimeSpan TS)
						return Builders<BsonDocument>.Filter.Ne<string>(FieldName, TS.ToString());
					else if (Value is Guid Guid)
						return Builders<BsonDocument>.Filter.Ne<string>(FieldName, Guid.ToString());
					else if (Value is ObjectId ObjectId)
						return Builders<BsonDocument>.Filter.Ne<ObjectId>(FieldName, ObjectId);
					else if (Value is byte[] Bin)
						return Builders<BsonDocument>.Filter.Ne<byte[]>(FieldName, Bin);
					else if (Value is null)
						return Builders<BsonDocument>.Filter.Ne<BsonValue>(FieldName, BsonNull.Value);
					else if (Value is char Character)
						return Builders<BsonDocument>.Filter.Ne<int>(FieldName, Character);
					else if (Value is Enum Enum)
						return Builders<BsonDocument>.Filter.Ne<BsonValue>(FieldName, Serializer.ProviderInstance.WriteValue(System.Convert.ChangeType(Enum, Enum.GetUnderlyingType(Enum.GetType()))));
					else
						throw UnhandledFilterValueDataType(Serializer.ValueType.FullName, FieldName, Value);
				}
				case FilterFieldGreaterThan:
				{
					if (Value is string s)
					{
						if (HasType && FieldType == typeof(CaseInsensitiveString))
							return Builders<BsonDocument>.Filter.Gt<string>(FieldName + "_L", ((CaseInsensitiveString)s).LowerCase);
						else
							return Builders<BsonDocument>.Filter.Gt<string>(FieldName, s);
					}
					else if (Value is CaseInsensitiveString cis)
						return Builders<BsonDocument>.Filter.Gt<string>(FieldName + "_L", cis.LowerCase);
					else if (Value is sbyte i8)
						return Builders<BsonDocument>.Filter.Gt<int>(FieldName, i8);
					else if (Value is short i16)
						return Builders<BsonDocument>.Filter.Gt<int>(FieldName, i16);
					else if (Value is int i32)
						return Builders<BsonDocument>.Filter.Gt<int>(FieldName, i32);
					else if (Value is long i64)
						return Builders<BsonDocument>.Filter.Gt<long>(FieldName, i64);
					else if (Value is byte ui8)
						return Builders<BsonDocument>.Filter.Gt<int>(FieldName, ui8);
					else if (Value is ushort ui16)
						return Builders<BsonDocument>.Filter.Gt<int>(FieldName, ui16);
					else if (Value is uint ui32)
						return Builders<BsonDocument>.Filter.Gt<long>(FieldName, ui32);
					else if (Value is ulong ui64)
						return Builders<BsonDocument>.Filter.Gt<Decimal128>(FieldName, ui64);
					else if (Value is double d)
						return Builders<BsonDocument>.Filter.Gt<double>(FieldName, d);
					else if (Value is float f)
						return Builders<BsonDocument>.Filter.Gt<double>(FieldName, f);
					else if (Value is decimal d2)
						return Builders<BsonDocument>.Filter.Gt<Decimal128>(FieldName, d2);
					else if (Value is bool b)
						return Builders<BsonDocument>.Filter.Gt<bool>(FieldName, b);
					else if (Value is DateTime DT)
						return Builders<BsonDocument>.Filter.Gt<DateTime>(FieldName, DT);
					else if (Value is TimeSpan TS)
						return Builders<BsonDocument>.Filter.Gt<string>(FieldName, TS.ToString());
					else if (Value is Guid Guid)
						return Builders<BsonDocument>.Filter.Gt<string>(FieldName, Guid.ToString());
					else if (Value is ObjectId ObjectId)
						return Builders<BsonDocument>.Filter.Gt<ObjectId>(FieldName, ObjectId);
					else if (Value is null)
						return Builders<BsonDocument>.Filter.Gt<BsonValue>(FieldName, BsonNull.Value);
					else if (Value is char Character)
						return Builders<BsonDocument>.Filter.Gt<int>(FieldName, Character);
					else if (Value is Enum Enum)
						return Builders<BsonDocument>.Filter.Gt<BsonValue>(FieldName, Serializer.ProviderInstance.WriteValue(System.Convert.ChangeType(Enum, Enum.GetUnderlyingType(Enum.GetType()))));
					else
						throw UnhandledFilterValueDataType(Serializer.ValueType.FullName, FieldName, Value);
				}
				case FilterFieldGreaterOrEqualTo:
				{
					if (Value is string s)
					{
						if (HasType && FieldType == typeof(CaseInsensitiveString))
							return Builders<BsonDocument>.Filter.Gte<string>(FieldName + "_L", ((CaseInsensitiveString)s).LowerCase);
						else
							return Builders<BsonDocument>.Filter.Gte<string>(FieldName, s);
					}
					else if (Value is CaseInsensitiveString cis)
						return Builders<BsonDocument>.Filter.Gte<string>(FieldName + "_L", cis.LowerCase);
					else if (Value is sbyte i8)
						return Builders<BsonDocument>.Filter.Gte<int>(FieldName, i8);
					else if (Value is short i16)
						return Builders<BsonDocument>.Filter.Gte<int>(FieldName, i16);
					else if (Value is int i32)
						return Builders<BsonDocument>.Filter.Gte<int>(FieldName, i32);
					else if (Value is long i64)
						return Builders<BsonDocument>.Filter.Gte<long>(FieldName, i64);
					else if (Value is byte ui8)
						return Builders<BsonDocument>.Filter.Gte<int>(FieldName, ui8);
					else if (Value is ushort ui16)
						return Builders<BsonDocument>.Filter.Gte<int>(FieldName, ui16);
					else if (Value is uint ui32)
						return Builders<BsonDocument>.Filter.Gte<long>(FieldName, ui32);
					else if (Value is ulong ui64)
						return Builders<BsonDocument>.Filter.Gte<Decimal128>(FieldName, ui64);
					else if (Value is double d)
						return Builders<BsonDocument>.Filter.Gte<double>(FieldName, d);
					else if (Value is float f)
						return Builders<BsonDocument>.Filter.Gte<double>(FieldName, f);
					else if (Value is decimal d2)
						return Builders<BsonDocument>.Filter.Gte<Decimal128>(FieldName, d2);
					else if (Value is bool b)
						return Builders<BsonDocument>.Filter.Gte<bool>(FieldName, b);
					else if (Value is DateTime DT)
						return Builders<BsonDocument>.Filter.Gte<DateTime>(FieldName, DT);
					else if (Value is TimeSpan TS)
						return Builders<BsonDocument>.Filter.Gte<string>(FieldName, TS.ToString());
					else if (Value is Guid Guid)
						return Builders<BsonDocument>.Filter.Gte<string>(FieldName, Guid.ToString());
					else if (Value is ObjectId ObjectId)
						return Builders<BsonDocument>.Filter.Gte<ObjectId>(FieldName, ObjectId);
					else if (Value is null)
						return Builders<BsonDocument>.Filter.Gte<BsonValue>(FieldName, BsonNull.Value);
					else if (Value is char Character)
						return Builders<BsonDocument>.Filter.Gte<int>(FieldName, Character);
					else if (Value is Enum Enum)
						return Builders<BsonDocument>.Filter.Gte<BsonValue>(FieldName, Serializer.ProviderInstance.WriteValue(System.Convert.ChangeType(Enum, Enum.GetUnderlyingType(Enum.GetType()))));
					else
						throw UnhandledFilterValueDataType(Serializer.ValueType.FullName, FieldName, Value);
				}
				case FilterFieldLesserThan:
				{
					if (Value is string s)
					{
						if (HasType && FieldType == typeof(CaseInsensitiveString))
							return Builders<BsonDocument>.Filter.Lt<string>(FieldName + "_L", ((CaseInsensitiveString)s).LowerCase);
						else
							return Builders<BsonDocument>.Filter.Lt<string>(FieldName, s);
					}
					else if (Value is CaseInsensitiveString cis)
						return Builders<BsonDocument>.Filter.Lt<string>(FieldName + "_L", cis.LowerCase);
					else if (Value is sbyte i8)
						return Builders<BsonDocument>.Filter.Lt<int>(FieldName, i8);
					else if (Value is short i16)
						return Builders<BsonDocument>.Filter.Lt<int>(FieldName, i16);
					else if (Value is int i32)
						return Builders<BsonDocument>.Filter.Lt<int>(FieldName, i32);
					else if (Value is long i64)
						return Builders<BsonDocument>.Filter.Lt<long>(FieldName, i64);
					else if (Value is byte ui8)
						return Builders<BsonDocument>.Filter.Lt<int>(FieldName, ui8);
					else if (Value is ushort ui16)
						return Builders<BsonDocument>.Filter.Lt<int>(FieldName, ui16);
					else if (Value is uint ui32)
						return Builders<BsonDocument>.Filter.Lt<long>(FieldName, ui32);
					else if (Value is ulong ui64)
						return Builders<BsonDocument>.Filter.Lt<Decimal128>(FieldName, ui64);
					else if (Value is double d)
						return Builders<BsonDocument>.Filter.Lt<double>(FieldName, d);
					else if (Value is float f)
						return Builders<BsonDocument>.Filter.Lt<double>(FieldName, f);
					else if (Value is decimal d2)
						return Builders<BsonDocument>.Filter.Lt<Decimal128>(FieldName, d2);
					else if (Value is bool b)
						return Builders<BsonDocument>.Filter.Lt<bool>(FieldName, b);
					else if (Value is DateTime DT)
						return Builders<BsonDocument>.Filter.Lt<DateTime>(FieldName, DT);
					else if (Value is TimeSpan TS)
						return Builders<BsonDocument>.Filter.Lt<string>(FieldName, TS.ToString());
					else if (Value is Guid Guid)
						return Builders<BsonDocument>.Filter.Lt<string>(FieldName, Guid.ToString());
					else if (Value is ObjectId ObjectId)
						return Builders<BsonDocument>.Filter.Lt<ObjectId>(FieldName, ObjectId);
					else if (Value is null)
						return Builders<BsonDocument>.Filter.Lt<BsonValue>(FieldName, BsonNull.Value);
					else if (Value is char Character)
						return Builders<BsonDocument>.Filter.Lt<int>(FieldName, Character);
					else if (Value is Enum Enum)
						return Builders<BsonDocument>.Filter.Lt<BsonValue>(FieldName, Serializer.ProviderInstance.WriteValue(System.Convert.ChangeType(Enum, Enum.GetUnderlyingType(Enum.GetType()))));
					else
						throw UnhandledFilterValueDataType(Serializer.ValueType.FullName, FieldName, Value);
				}
				case FilterFieldLesserOrEqualTo:
				{
					if (Value is string s)
					{
						if (HasType && FieldType == typeof(CaseInsensitiveString))
							return Builders<BsonDocument>.Filter.Lte<string>(FieldName + "_L", ((CaseInsensitiveString)s).LowerCase);
						else
							return Builders<BsonDocument>.Filter.Lte<string>(FieldName, s);
					}
					else if (Value is CaseInsensitiveString cis)
						return Builders<BsonDocument>.Filter.Lte<string>(FieldName + "_L", cis.LowerCase);
					else if (Value is sbyte i8)
						return Builders<BsonDocument>.Filter.Lte<int>(FieldName, i8);
					else if (Value is short i16)
						return Builders<BsonDocument>.Filter.Lte<int>(FieldName, i16);
					else if (Value is int i32)
						return Builders<BsonDocument>.Filter.Lte<int>(FieldName, i32);
					else if (Value is long i64)
						return Builders<BsonDocument>.Filter.Lte<long>(FieldName, i64);
					else if (Value is byte ui8)
						return Builders<BsonDocument>.Filter.Lte<int>(FieldName, ui8);
					else if (Value is ushort ui16)
						return Builders<BsonDocument>.Filter.Lte<int>(FieldName, ui16);
					else if (Value is uint ui32)
						return Builders<BsonDocument>.Filter.Lte<long>(FieldName, ui32);
					else if (Value is ulong ui64)
						return Builders<BsonDocument>.Filter.Lte<Decimal128>(FieldName, ui64);
					else if (Value is double d)
						return Builders<BsonDocument>.Filter.Lte<double>(FieldName, d);
					else if (Value is float f)
						return Builders<BsonDocument>.Filter.Lte<double>(FieldName, f);
					else if (Value is decimal d2)
						return Builders<BsonDocument>.Filter.Lte<Decimal128>(FieldName, d2);
					else if (Value is bool b)
						return Builders<BsonDocument>.Filter.Lte<bool>(FieldName, b);
					else if (Value is DateTime DT)
						return Builders<BsonDocument>.Filter.Lte<DateTime>(FieldName, DT);
					else if (Value is TimeSpan TS)
						return Builders<BsonDocument>.Filter.Lte<string>(FieldName, TS.ToString());
					else if (Value is Guid Guid)
						return Builders<BsonDocument>.Filter.Lte<string>(FieldName, Guid.ToString());
					else if (Value is ObjectId ObjectId)
						return Builders<BsonDocument>.Filter.Lte<ObjectId>(FieldName, ObjectId);
					else if (Value is null)
						return Builders<BsonDocument>.Filter.Lte<BsonValue>(FieldName, BsonNull.Value);
					else if (Value is char Character)
						return Builders<BsonDocument>.Filter.Lte<int>(FieldName, Character);
					else if (Value is Enum Enum)
						return Builders<BsonDocument>.Filter.Lte<BsonValue>(FieldName, Serializer.ProviderInstance.WriteValue(System.Convert.ChangeType(Enum, Enum.GetUnderlyingType(Enum.GetType()))));
					else
						throw UnhandledFilterValueDataType(Serializer.ValueType.FullName, FieldName, Value);
				}
				default:
					throw UnknownFilterType(Filter);
			}
		}

		private static NotSupportedException UnknownFilterType(Filter Filter)
		{
			return new NotSupportedException("Filters of type " + Filter.GetType().FullName + " not supported.");
		}

		private static NotSupportedException UnhandledFilterValueDataType(string TypeName, string FieldName, object Value)
		{
			if (Value is null)
			{
				return new NotSupportedException("Null filter values for field " + TypeName + "." + FieldName +
					  " not supported.");
			}
			else
			{
				return new NotSupportedException("Filter values of type " + Value.GetType().FullName +
					" for field " + TypeName + "." + FieldName + " not supported.");
			}
		}

		internal async Task<IPage<T>> GetPage<T>(string CollectionName, int PageSize, Filter Filter, string[] SortOrder, BsonDocument Bookmark) where T : class
		{
			ArgumentOutOfRangeException.ThrowIfNegativeOrZero(PageSize);
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			IMongoCollection<BsonDocument> Collection = this.GetCollection(CollectionName);
			FilterDefinition<BsonDocument> BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);
			BsonDocument Last = null;
			int Count = 0;
			IEnumerable<T> Items = await Find<T>(Serializer, Collection, 0, PageSize == int.MaxValue ? PageSize : PageSize + 1,
				BsonFilter, null, SortOrder, PostFilter, Bookmark, Document =>
				{
					if (++Count == PageSize)
						Last = Document;
				});
			return new Page<T>(PageSize, Collection.CollectionNamespace.CollectionName, Filter, SortOrder, Items.Take(PageSize).ToArray(), Serializer, this, Last, Count > PageSize);
		}

		/// <summary>
		/// Finds the first page of objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="PageSize">Number of items on a page.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>First page of objects.</returns>
		public async Task<IPage<T>> FindFirst<T>(int PageSize, params string[] SortOrder)
			where T : class
		{
			return await this.GetPage<T>(this.GetObjectSerializerEx(typeof(T)).CollectionName(null), PageSize, null, SortOrder, null);
		}

		/// <summary>
		/// Finds the first page of objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="PageSize">Number of items on a page.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>First page of objects.</returns>
		public async Task<IPage<T>> FindFirst<T>(int PageSize, Filter Filter, params string[] SortOrder)
			where T : class
		{
			return await this.GetPage<T>(this.GetObjectSerializerEx(typeof(T)).CollectionName(null), PageSize, Filter, SortOrder, null);
		}

		/// <summary>
		/// Finds the first page of objects in a given collection.
		/// </summary>
		/// <param name="Collection">Name of collection to search.</param>
		/// <param name="PageSize">Number of items on a page.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>First page of objects.</returns>
		public async Task<IPage<object>> FindFirst(string Collection, int PageSize, params string[] SortOrder)
		{
			return await this.GetPage<object>(Collection, PageSize, null, SortOrder, null);
		}

		/// <summary>
		/// Finds the first page of objects in a given collection.
		/// </summary>
		/// <param name="Collection">Name of collection to search.</param>
		/// <param name="PageSize">Number of items on a page.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>First page of objects.</returns>
		public async Task<IPage<object>> FindFirst(string Collection, int PageSize, Filter Filter, params string[] SortOrder)
		{
			return await this.GetPage<object>(Collection, PageSize, Filter, SortOrder, null);
		}

		/// <summary>
		/// Finds the first page of objects in a given collection.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Collection">Name of collection to search.</param>
		/// <param name="PageSize">Number of items on a page.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>First page of objects.</returns>
		public async Task<IPage<T>> FindFirst<T>(string Collection, int PageSize, Filter Filter, params string[] SortOrder)
			where T : class
		{
			return await this.GetPage<T>(Collection, PageSize, Filter, SortOrder, null);
		}

		/// <summary>
		/// Finds the next page of objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Page">Page reference.</param>
		/// <returns>Next page, directly following <paramref name="Page"/>.</returns>
		public Task<IPage<T>> FindNext<T>(IPage<T> Page)
			where T : class
		{
			if (Page is Page<T> CurrentPage)
				return CurrentPage.FindNext();
			else
				throw new IOException("Incompatible page.");
		}

		/// <summary>
		/// Finds the next page of objects in a given collection.
		/// </summary>
		/// <param name="Page">Page reference.</param>
		/// <returns>Next page, directly following <paramref name="Page"/>.</returns>
		public Task<IPage<object>> FindNext(IPage<object> Page)
		{
			if (Page is Page<object> CurrentPage)
				return CurrentPage.FindNext();
			else
				throw new IOException("Incompatible page.");
		}

		/// <summary>
		/// Tries to load an object given its Object ID <paramref name="ObjectId"/> and its base type <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Base type.</typeparam>
		/// <param name="ObjectId">Object ID</param>
		/// <returns>Loaded object, or null if not found.</returns>
		public Task<T> TryLoadObject<T>(object ObjectId)
			where T : class
		{
			return this.TryLoadObject<T>(GeneratedObjectSerializerBase.ToObjectId(ObjectId));
		}

		/// <summary>
		/// Tries to load an object of a given type and Object ID.
		/// </summary>
		/// <typeparam name="T">Type of object to load.</typeparam>
		/// <param name="ObjectId">Object ID of object to load.</param>
		/// <returns>Loaded object, or null if not found.</returns>
		public async Task<T> TryLoadObject<T>(ObjectId ObjectId)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			return await this.TryLoadObject<T>(Serializer.CollectionName(null), ObjectId);
		}

		/// <summary>
		/// Tries to load an object given its Object ID <paramref name="ObjectId"/> and its base type <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Base type.</typeparam>
		/// <param name="CollectionName">Name of collection in which the object resides.</param>
		/// <param name="ObjectId">Object ID</param>
		/// <returns>Loaded object, or null if not found.</returns>
		public Task<T> TryLoadObject<T>(string CollectionName, object ObjectId)
			where T : class
		{
			return this.TryLoadObject<T>(CollectionName, GeneratedObjectSerializerBase.ToObjectId(ObjectId));
		}

		/// <summary>
		/// Tries to load an object of a given type and Object ID.
		/// </summary>
		/// <typeparam name="T">Type of object to load.</typeparam>
		/// <param name="CollectionName">Name of collection in which the object resides.</param>
		/// <param name="ObjectId">Object ID of object to load.</param>
		/// <returns>Loaded object, or null if not found.</returns>
		public async Task<T> TryLoadObject<T>(string CollectionName, ObjectId ObjectId)
			where T : class
		{
			string Key = (CollectionName ?? this.defaultCollectionName) + " " + typeof(T).FullName + " " + ObjectId.ToString();

			if (this.loadCache is not null && this.loadCache.TryGetValue(Key, out object Obj) && Obj is T Result)
				return Result;

			IEnumerable<T> ReferencedObjects = await this.Find<T>(CollectionName, 0, 2, new FilterFieldEqualTo("_id", ObjectId));
			T First = default;

			foreach (T Item in ReferencedObjects)
			{
				if (First is null)
					First = Item;
				else
					throw new Exception("Multiple objects of type T found with object ID " + ObjectId.ToString());
			}

			if (First is not null)
				this.loadCache?.Add(Key, First);     // Speeds up readout if reading multiple objects referencing a few common sub-objects.

			return First;
		}

		/// <summary>
		/// Tries to load an object given its Object ID <paramref name="ObjectId"/> and its collection name <paramref name="CollectionName"/>.
		/// </summary>
		/// <param name="CollectionName">Name of collection in which the object resides.</param>
		/// <param name="ObjectId">Object ID</param>
		/// <returns>Loaded object, or null if not found.</returns>
		public async Task<object> TryLoadObject(string CollectionName, object ObjectId)
		{
			ObjectId OID = GeneratedObjectSerializerBase.ToObjectId(ObjectId);
			ObjectSerializer S = this.GetObjectSerializerEx(typeof(object));
			IEnumerable<object> ReferencedObjects = await this.Find(CollectionName, 0, 2, new FilterFieldEqualTo("_id", OID));
			object First = null;

			foreach (object Item in ReferencedObjects)
			{
				if (First is null)
					First = Item;
				else
					throw new Exception("Multiple objects of type T found with object ID " + ObjectId.ToString());
			}

			return First;
		}

		private Cache<string, object> loadCache;

		/// <summary>
		/// Processes objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Processor">Processor to call for every object, unless the
		/// processor returns false, in which the process is cancelled.</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to process.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If process was completed (true) or cancelled (false).</returns>
		public Task<bool> Process<T>(IProcessor<T> Processor, int Offset, int MaxCount, params string[] SortOrder)
			where T : class
		{
			return this.Process<T>(Processor, Offset, MaxCount, (Filter)null, SortOrder);
		}

		/// <summary>
		/// Processes objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Processor">Processor to call for every object, unless the
		/// processor returns false, in which the process is cancelled.</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to process.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If process was completed (true) or cancelled (false).</returns>
		public Task<bool> Process<T>(IProcessor<T> Processor, int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			string CollectionName = Serializer.CollectionName(null);
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Process(Processor, Serializer, Collection, Offset, MaxCount, BsonFilter, null, SortOrder, PostFilter);
		}

		/// <summary>
		/// Processes objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Processor">Processor to call for every object, unless the
		/// processor returns false, in which the process is cancelled.</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to process.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="ContinueAfter">Continue returning results after this object.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If process was completed (true) or cancelled (false).</returns>
		public Task<bool> Process<T>(IProcessor<T> Processor, int Offset, int MaxCount, Filter Filter,
			T ContinueAfter, params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			string CollectionName = Serializer.CollectionName(null);
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Process(Processor, Serializer, Collection, Offset, MaxCount, BsonFilter, ContinueAfter, SortOrder, PostFilter);
		}

		/// <summary>
		/// Processes objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Processor">Processor to call for every object, unless the
		/// processor returns false, in which the process is cancelled.</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to process.</param>
		/// <param name="BsonFilter">Search filter.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If process was completed (true) or cancelled (false).</returns>
		public Task<bool> Process<T>(IProcessor<T> Processor, int Offset, int MaxCount, FilterDefinition<BsonDocument> BsonFilter,
			params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			string CollectionName = Serializer.CollectionName(null);
			IMongoCollection<BsonDocument> Collection;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			return Process(Processor, Serializer, Collection, Offset, MaxCount, BsonFilter, null, SortOrder);
		}

		/// <summary>
		/// Processes objects in a given collection.
		/// </summary>
		/// <param name="Processor">Processor to call for every object, unless the
		/// processor returns false, in which the process is cancelled.</param>
		/// <param name="CollectionName">Collection Name</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to process.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If process was completed (true) or cancelled (false).</returns>
		public Task<bool> Process<T>(IProcessor<T> Processor, string CollectionName, int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Process(Processor, Serializer, Collection, Offset, MaxCount, BsonFilter, null, SortOrder, PostFilter);
		}

		/// <summary>
		/// Processes objects in a given collection.
		/// </summary>
		/// <param name="Processor">Processor to call for every object, unless the
		/// processor returns false, in which the process is cancelled.</param>
		/// <param name="CollectionName">Collection Name</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to process.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="ContinueAfter">Continue returning results after this object.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If process was completed (true) or cancelled (false).</returns>
		public Task<bool> Process<T>(IProcessor<T> Processor, string CollectionName, int Offset, int MaxCount, Filter Filter,
			T ContinueAfter, params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Process(Processor, Serializer, Collection, Offset, MaxCount, BsonFilter, ContinueAfter, SortOrder, PostFilter);
		}

		/// <summary>
		/// Processes objects in a given collection.
		/// </summary>
		/// <param name="Processor">Processor to call for every object, unless the
		/// processor returns false, in which the process is cancelled.</param>
		/// <param name="CollectionName">Collection Name</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to process.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If process was completed (true) or cancelled (false).</returns>
		public Task<bool> Process(IProcessor<object> Processor, string CollectionName, int Offset, int MaxCount, params string[] SortOrder)
		{
			return this.Process(Processor, CollectionName, Offset, MaxCount, null, SortOrder);
		}

		/// <summary>
		/// Processes objects in a given collection.
		/// </summary>
		/// <param name="Processor">Processor to call for every object, unless the
		/// processor returns false, in which the process is cancelled.</param>
		/// <param name="CollectionName">Collection Name</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to process.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If process was completed (true) or cancelled (false).</returns>
		public Task<bool> Process(IProcessor<object> Processor, string CollectionName, int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(object));
			IMongoCollection<BsonDocument> Collection;
			FilterDefinition<BsonDocument> BsonFilter;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);

			return Process(Processor, Serializer, Collection, Offset, MaxCount, BsonFilter, null, SortOrder, PostFilter);
		}

		private static async Task<bool> Process<T>(IProcessor<T> Processor, ObjectSerializer Serializer, IMongoCollection<BsonDocument> Collection,
			int Offset, int MaxCount, FilterDefinition<BsonDocument> BsonFilter, T ContinueAfter, string[] SortOrder,
			Predicate<object> PostFilter = null, BsonDocument Bookmark = null, Action<BsonDocument> Selected = null)
			where T : class
		{
			ArgumentOutOfRangeException.ThrowIfNegative(Offset);
			ArgumentOutOfRangeException.ThrowIfNegative(MaxCount);
			if (MaxCount == 0)
				return Processor.IsAsynchronous ? await Processor.FlushAsync() : Processor.Flush();

			if (ContinueAfter is not null)
				Bookmark = ContinueAfter.ToBsonDocument(ContinueAfter.GetType(), Serializer.ProviderInstance.GetObjectSerializerEx(ContinueAfter));

			bool ApplyWindow = PostFilter is null && (typeof(T) == typeof(object) || typeof(T) == typeof(GenericObject));
			using IAsyncCursor<BsonDocument> Cursor = await OpenCursor(Serializer, Collection, BsonFilter, Bookmark, SortOrder,
				ApplyWindow, Offset, MaxCount, out BsonDocument DynamicSort);
			if (ApplyWindow && DynamicSort is null)
				Offset = 0;

			BsonDeserializationArgs Args = new()
			{
				NominalType = typeof(T)
			};

			bool Asynchronous = Processor.IsAsynchronous;
			bool Continue;

			while (await Cursor.MoveNextAsync())
			{
				foreach (BsonDocument Row in Cursor.Current)
				{
					if (!SelectSortKey(Serializer, Row, DynamicSort, out BsonDocument Document))
						continue;

					using BsonDocumentReader Reader = new(Document);
					BsonDeserializationContext Context = BsonDeserializationContext.CreateRoot(Reader);

					if (Serializer.Deserialize(Context, Args) is T Obj && (PostFilter is null || PostFilter(Obj)))
					{
						if (Offset > 0)
						{
							Offset--;
							continue;
						}
						if (Obj is GenericObject Generic)
							Generic.CollectionName = Collection.CollectionNamespace.CollectionName;
						if (Asynchronous)
							Continue = await Processor.ProcessAsync(Obj);
						else
							Continue = Processor.Process(Obj);

						if (!Continue)
							return false;
						if (--MaxCount == 0)
							return Asynchronous ? await Processor.FlushAsync() : Processor.Flush();
					}
				}
			}

			if (Asynchronous)
				return await Processor.FlushAsync();
			else
				return Processor.Flush();
		}

		/// <summary>
		/// Updates an object in the database.
		/// </summary>
		/// <param name="Object">Object to insert.</param>
		public async Task Update(object Object)
		{
			using ObjectOperation Operation = await this.BeginOperation(Object);
			ObjectSerializer Serializer = this.GetObjectSerializerEx(Object);
			ObjectId ObjectId = await Serializer.GetObjectId(Object, false);
			string CollectionName = Serializer.CollectionName(Object);
			IMongoCollection<BsonDocument> Collection;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			Serializer.SetTimestamps(Object, false);
			BsonDocument Doc = Object.ToBsonDocument(Object.GetType(), Serializer);
			ReplaceOneResult Result = await Collection.ReplaceOneAsync(Builders<BsonDocument>.Filter.Eq<ObjectId>("_id", ObjectId), Doc);
			if (Result.IsAcknowledged && Result.MatchedCount == 0)
				throw new KeyNotFoundException("Object not found: " + ObjectId.ToString());
			this.loadCache?.Clear();
		}

		/// <summary>
		/// Updates a collection of objects in the database.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		public Task Update(params object[] Objects)
		{
			return this.Update((IEnumerable<object>)Objects);
		}

		/// <summary>
		/// Updates a collection of objects in the database.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		public async Task Update(IEnumerable<object> Objects)
		{
			foreach (object Obj in Objects)
				await this.Update(Obj);
		}

		/// <summary>
		/// Updates an object in the database, if unlocked. If locked, object will be updated at next opportunity.
		/// </summary>
		/// <param name="Object">Object to insert.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public Task UpdateLazy(object Object, ObjectCallback Callback)
			=> Process(Object, this.Update(Object), Callback);

		/// <summary>
		/// Updates a collection of objects in the database, if unlocked. If locked, objects will be updated at next opportunity.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public Task UpdateLazy(object[] Objects, ObjectsCallback Callback)
			=> Process(Objects, this.Update(Objects), Callback);

		/// <summary>
		/// Updates a collection of objects in the database, if unlocked. If locked, objects will be updated at next opportunity.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public Task UpdateLazy(IEnumerable<object> Objects, ObjectsCallback Callback)
		{
			object[] Snapshot = Objects.ToArray();
			return this.UpdateLazy(Snapshot, Callback);
		}

		/// <summary>
		/// Deletes an object in the database.
		/// </summary>
		/// <param name="Object">Object to insert.</param>
		public async Task Delete(object Object)
		{
			using ObjectOperation Operation = await this.BeginOperation(Object);
			ObjectSerializer Serializer = this.GetObjectSerializerEx(Object);
			ObjectId ObjectId = await Serializer.GetObjectId(Object, false);
			string CollectionName = Serializer.CollectionName(Object);
			IMongoCollection<BsonDocument> Collection;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.defaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			await Collection.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq<ObjectId>("_id", ObjectId));
			this.loadCache?.Clear();
		}

		/// <summary>
		/// Deletes a collection of objects in the database.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		public Task Delete(params object[] Objects)
		{
			return this.Delete((IEnumerable<object>)Objects);
		}

		/// <summary>
		/// Deletes a collection of objects in the database.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		public async Task Delete(IEnumerable<object> Objects)
		{
			foreach (object Obj in Objects)
				await this.Delete(Obj);
		}

		private static async Task Process(object Object, Task Op, ObjectCallback Callback)
		{
			await Op;
			if (Callback is not null)
				Callback(Object);
		}

		private static async Task Process(IEnumerable<object> Objects, Task Op, ObjectsCallback Callback)
		{
			await Op;

			if (Callback is not null)
				Callback(Objects);
		}

		/// <summary>
		/// Deletes an object in the database, if unlocked. If locked, object will be deleted at next opportunity.
		/// </summary>
		/// <param name="Object">Object to insert.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public Task DeleteLazy(object Object, ObjectCallback Callback)
			=> Process(Object, this.Delete(Object), Callback);

		/// <summary>
		/// Deletes a collection of objects in the database, if unlocked. If locked, objects will be deleted at next opportunity.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public Task DeleteLazy(object[] Objects, ObjectsCallback Callback)
			=> Process(Objects, this.Delete(Objects), Callback);

		/// <summary>
		/// Deletes a collection of objects in the database, if unlocked. If locked, objects will be deleted at next opportunity.
		/// </summary>
		/// <param name="Objects">Objects to insert.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public Task DeleteLazy(IEnumerable<object> Objects, ObjectsCallback Callback)
		{
			object[] Snapshot = Objects.ToArray();
			return this.DeleteLazy(Snapshot, Callback);
		}

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/> and deletes them in the same atomic operation.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public async Task<IEnumerable<T>> FindDelete<T>(int Offset, int MaxCount, params string[] SortOrder)
			where T : class
		{
			return await this.FindDelete<T>(Offset, MaxCount, null, SortOrder);
		}

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/> and deletes them in the same atomic operation.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public async Task<IEnumerable<T>> FindDelete<T>(int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
			where T : class
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
			return await this.FindDelete<T>(Serializer, Serializer.CollectionName(null), Offset, MaxCount, Filter, SortOrder);
		}

		/// <summary>
		/// Finds objects in a given collection and deletes them in the same atomic operation.
		/// </summary>
		/// <param name="Collection">Name of collection to search.</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public async Task<IEnumerable<object>> FindDelete(string Collection, int Offset, int MaxCount, params string[] SortOrder)
		{
			return await this.FindDelete(Collection, Offset, MaxCount, null, SortOrder);
		}

		/// <summary>
		/// Finds objects in a given collection and deletes them in the same atomic operation.
		/// </summary>
		/// <param name="Collection">Name of collection to search.</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>Objects found.</returns>
		public async Task<IEnumerable<object>> FindDelete(string Collection, int Offset, int MaxCount, Filter Filter, params string[] SortOrder)
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(object));
			return await this.FindDelete<object>(Serializer, Collection, Offset, MaxCount, Filter, SortOrder);
		}

		private async Task<IEnumerable<T>> FindDelete<T>(ObjectSerializer Serializer, string CollectionName, int Offset, int MaxCount,
			Filter Filter, string[] SortOrder) where T : class
		{
			IMongoCollection<BsonDocument> Collection = this.GetCollection(CollectionName);
			FilterDefinition<BsonDocument> BsonFilter = MongoDBFilter.Create(Filter, Serializer, out Predicate<object> PostFilter);
			Queue<BsonDocument> Documents = new();
			IEnumerable<T> Objects = await Find<T>(Serializer, Collection, Offset, MaxCount, BsonFilter, null, SortOrder,
				PostFilter, null, Documents.Enqueue);
			List<T> Deleted = [];

			foreach (T Object in Objects)
			{
				BsonDocument Doc = Documents.Dequeue();
				BsonDocument Match = new()
				{
					{ "_id", Doc["_id"] },
					{ "$expr", new BsonDocument("$eq", new BsonArray { "$$ROOT", new BsonDocument("$literal", Doc) }) }
				};
				if ((await Collection.DeleteOneAsync(Match)).DeletedCount > 0)
				{
					this.loadCache?.Clear();
					Deleted.Add(Object);
				}
			}

			return Deleted;
		}

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/> and deletes them in the same atomic operation.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public async Task DeleteLazy<T>(int Offset, int MaxCount, string[] SortOrder, ObjectsCallback Callback)
			where T : class
		{
			IEnumerable<T> Objects = await this.FindDelete<T>(Offset, MaxCount, SortOrder);
			if (Callback is not null)
				Callback(Objects);
		}

		/// <summary>
		/// Finds objects of a given class <typeparamref name="T"/> and deletes them in the same atomic operation.
		/// </summary>
		/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public async Task DeleteLazy<T>(int Offset, int MaxCount, Filter Filter, string[] SortOrder, ObjectsCallback Callback)
			where T : class
		{
			IEnumerable<T> Objects = await this.FindDelete<T>(Offset, MaxCount, Filter, SortOrder);
			if (Callback is not null)
				Callback(Objects);
		}

		/// <summary>
		/// Finds objects in a given collection and deletes them in the same atomic operation.
		/// </summary>
		/// <param name="Collection">Name of collection to search.</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public async Task DeleteLazy(string Collection, int Offset, int MaxCount, string[] SortOrder, ObjectsCallback Callback)
		{
			IEnumerable<object> Objects = await this.FindDelete(Collection, Offset, MaxCount, SortOrder);
			if (Callback is not null)
				Callback(Objects);
		}

		/// <summary>
		/// Finds objects in a given collection and deletes them in the same atomic operation.
		/// </summary>
		/// <param name="Collection">Name of collection to search.</param>
		/// <param name="Offset">Result offset.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <param name="Callback">Method to call when operation completes.</param>
		public async Task DeleteLazy(string Collection, int Offset, int MaxCount, Filter Filter, string[] SortOrder, ObjectsCallback Callback)
		{
			IEnumerable<object> Objects = await this.FindDelete(Collection, Offset, MaxCount, Filter, SortOrder);
			if (Callback is not null)
				Callback(Objects);
		}

		/// <summary>
		/// Clears a collection of all objects.
		/// </summary>
		/// <param name="CollectionName">Name of collection to clear.</param>
		/// <returns>Task object for synchronization purposes.</returns>
		public async Task Clear(string CollectionName)
		{
			IMongoCollection<BsonDocument> Collection = this.GetCollection(CollectionName);
			await Collection.DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);
			this.loadCache?.Clear();
		}

		/// <summary>
		/// Adds an index to a collection, if one does not already exist.
		/// </summary>
		/// <param name="CollectionName">Name of collection.</param>
		/// <param name="FieldNames">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		public async Task AddIndex(string CollectionName, string[] FieldNames)
		{
			IMongoCollection<BsonDocument> Collection;
			List<BsonDocument> Indices;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.DefaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			IAsyncCursor<BsonDocument> Cursor = await Collection.Indexes.ListAsync();
			Indices = await Cursor.ToListAsync<BsonDocument>();

			await ObjectSerializer.CheckIndexExists(Collection, Indices, FieldNames, null);
		}

		/// <summary>
		/// Removes an index from a collection, if one exist.
		/// </summary>
		/// <param name="CollectionName">Name of collection.</param>
		/// <param name="FieldNames">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		public async Task RemoveIndex(string CollectionName, string[] FieldNames)
		{
			IMongoCollection<BsonDocument> Collection;
			List<BsonDocument> Indices;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.DefaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			IAsyncCursor<BsonDocument> Cursor = await Collection.Indexes.ListAsync();
			Indices = await Cursor.ToListAsync<BsonDocument>();

			await ObjectSerializer.RemoveIndex(Collection, Indices, FieldNames);
		}

		/// <summary>
		/// Removes an index from a collection, if one exist.
		/// </summary>
		/// <param name="CollectionName">Name of collection.</param>
		/// <returns>Sort order of each index. Each string represents a field name. 
		/// By default, sort order is ascending. If descending sort order is desired, 
		/// the field name is prefixed by a hyphen (minus) sign.</returns>
		public async Task<string[][]> GetIndices(string CollectionName)
		{
			IMongoCollection<BsonDocument> Collection;

			if (string.IsNullOrEmpty(CollectionName))
				Collection = this.DefaultCollection;
			else
				Collection = this.GetCollection(CollectionName);

			IAsyncCursor<BsonDocument> Cursor = await Collection.Indexes.ListAsync();
			ChunkedList<string[]> Result = [];

			while (await Cursor.MoveNextAsync())
			{
				foreach (BsonDocument Index in Cursor.Current)
				{
					ChunkedList<string> FieldNames = null;

					foreach (BsonElement E in Index.Elements)
					{
						if (E.Name != "key")
							continue;

						FieldNames = [];

						foreach (BsonElement E2 in E.Value.AsBsonDocument.Elements)
						{
							// Value is typically 1 (ascending) or -1 (descending). Can also be "text" etc.
							if (E2.Value.IsInt32 || E2.Value.IsInt64 || E2.Value.IsDouble)
							{
								double v = E2.Value.ToDouble();
								if (v < 0)
									FieldNames.Add("-" + E2.Name);
								else
									FieldNames.Add(E2.Name);
							}
							else if (E2.Value.IsString)
							{
								// For text or hashed indexes we just report the field name without sign.
								FieldNames.Add(E2.Name);
							}
							else
							{
								// Fallback: just add field name.
								FieldNames.Add(E2.Name);
							}
						}

						break; // Done with this index.
					}

					if (FieldNames is not null && FieldNames.Count > 0)
						Result.Add([.. FieldNames]);
				}
			}

			return [.. Result];
		}

		/// <summary>
		/// Analyzes the database and exports findings to XML.
		/// </summary>
		/// <param name="Output">XML Output.</param>
		/// <param name="XsltPath">Optional XSLT to use to view the output.</param>
		/// <param name="ProgramDataFolder">Program data folder. Can be removed from filenames used, when referencing them in the report.</param>
		/// <param name="ExportData">If data in database is to be exported in output.</param>
		public Task<string[]> Analyze(XmlWriter Output, string XsltPath, string ProgramDataFolder, bool ExportData)
		{
			return this.Analyze(Output, XsltPath, ProgramDataFolder, ExportData, false);
		}

		/// <summary>
		/// Analyzes the database and exports findings to XML.
		/// </summary>
		/// <param name="Output">XML Output.</param>
		/// <param name="XsltPath">Optional XSLT to use to view the output.</param>
		/// <param name="ProgramDataFolder">Program data folder. Can be removed from filenames used, when referencing them in the report.</param>
		/// <param name="ExportData">If data in database is to be exported in output.</param>
		/// <param name="Thread">Optional Profiler thread.</param>
		public Task<string[]> Analyze(XmlWriter Output, string XsltPath, string ProgramDataFolder, bool ExportData, ProfilerThread Thread)
		{
			return this.Analyze(Output, XsltPath, ProgramDataFolder, ExportData, false, Thread);
		}

		/// <summary>
		/// Analyzes the database and repairs it if necessary. Results are exported to XML.
		/// </summary>
		/// <param name="Output">XML Output.</param>
		/// <param name="XsltPath">Optional XSLT to use to view the output.</param>
		/// <param name="ProgramDataFolder">Program data folder. Can be removed from filenames used, when referencing them in the report.</param>
		/// <param name="ExportData">If data in database is to be exported in output.</param>
		public Task<string[]> Repair(XmlWriter Output, string XsltPath, string ProgramDataFolder, bool ExportData)
		{
			return this.Analyze(Output, XsltPath, ProgramDataFolder, ExportData, true);
		}

		/// <summary>
		/// Analyzes the database and repairs it if necessary. Results are exported to XML.
		/// </summary>
		/// <param name="Output">XML Output.</param>
		/// <param name="XsltPath">Optional XSLT to use to view the output.</param>
		/// <param name="ProgramDataFolder">Program data folder. Can be removed from filenames used, when referencing them in the report.</param>
		/// <param name="ExportData">If data in database is to be exported in output.</param>
		/// <param name="Thread">Optional Profiler thread.</param>
		public Task<string[]> Repair(XmlWriter Output, string XsltPath, string ProgramDataFolder, bool ExportData, ProfilerThread Thread)
		{
			return this.Analyze(Output, XsltPath, ProgramDataFolder, ExportData, true, Thread);
		}

		/// <summary>
		/// Analyzes the database and exports findings to XML.
		/// </summary>
		/// <param name="Output">XML Output.</param>
		/// <param name="XsltPath">Optional XSLT to use to view the output.</param>
		/// <param name="ProgramDataFolder">Program data folder. Can be removed from filenames used, when referencing them in the report.</param>
		/// <param name="ExportData">If data in database is to be exported in output.</param>
		/// <param name="Repair">Whether to request repair of collections that fail validation.</param>
		public Task<string[]> Analyze(XmlWriter Output, string XsltPath, string ProgramDataFolder, bool ExportData, bool Repair)
		{
			return this.Analyze(Output, XsltPath, ProgramDataFolder, ExportData, Repair, null);
		}

		/// <summary>
		/// Analyzes the database and exports findings to XML.
		/// </summary>
		/// <param name="Output">XML Output.</param>
		/// <param name="XsltPath">Optional XSLT to use to view the output.</param>
		/// <param name="ProgramDataFolder">Program data folder. Can be removed from filenames used, when referencing them in the report.</param>
		/// <param name="ExportData">If data in database is to be exported in output.</param>
		/// <param name="Repair">Whether to request repair of collections that fail validation.</param>
		/// <param name="Thread">Optional Profiler thread.</param>
		public Task<string[]> Analyze(XmlWriter Output, string XsltPath, string ProgramDataFolder, bool ExportData, bool Repair,
			ProfilerThread Thread)
		{
			return this.Analyze(Output, XsltPath, ProgramDataFolder, ExportData, Repair, Thread, CancellationToken.None);
		}

		/// <summary>
		/// Analyzes the database and exports findings to XML.
		/// </summary>
		/// <param name="Output">XML Output.</param>
		/// <param name="XsltPath">Optional XSLT to use to view the output.</param>
		/// <param name="ProgramDataFolder">Program data folder. Can be removed from filenames used, when referencing them in the report.</param>
		/// <param name="ExportData">If data in database is to be exported in output.</param>
		/// <param name="Repair">Whether to request repair of collections that fail validation.</param>
		/// <param name="Thread">Optional Profiler thread.</param>
		/// <param name="Cancel">Cancellation token. If cancelled, the analysis ends early, without throwing an exception.
		/// Repairs already begun are completed first. Collections not yet analyzed are not included in the result.</param>
		public async Task<string[]> Analyze(XmlWriter Output, string XsltPath, string ProgramDataFolder, bool ExportData, bool Repair,
			ProfilerThread Thread, CancellationToken Cancel)
		{
			Thread?.Start();
			List<string> Errors = [];
			Output.WriteStartDocument();

			if (!string.IsNullOrEmpty(XsltPath))
			{
				if (File.Exists(XsltPath))
				{
					try
					{
						byte[] XsltBin = File.ReadAllBytes(XsltPath);

						Output.WriteProcessingInstruction("xml-stylesheet", "type=\"text/xsl\" href=\"data:text/xsl;base64," +
							System.Convert.ToBase64String(XsltBin) + "\"");
					}
					catch (Exception)
					{
						Output.WriteProcessingInstruction("xml-stylesheet", "type=\"text/xsl\" href=\"" + Encode(XsltPath) + "\"");
					}
				}
				else
					Output.WriteProcessingInstruction("xml-stylesheet", "type=\"text/xsl\" href=\"" + Encode(XsltPath) + "\"");
			}

			Output.WriteStartElement("DatabaseStatistics", "http://waher.se/Schema/Persistence/Statistics.xsd");

			foreach (string CollectionName in (await this.database.ListCollectionNamesAsync()).ToEnumerable())
			{
				if (Cancel.IsCancellationRequested)
					break;

				Thread?.NewState(CollectionName);

				IMongoCollection<BsonDocument> Collection = this.database.GetCollection<BsonDocument>(CollectionName);

				Output.WriteStartElement("File");
				Output.WriteAttributeString("id", Collection.CollectionNamespace.FullName);
				Output.WriteAttributeString("collectionName", CollectionName);
				Output.WriteAttributeString("count", (await Collection.CountDocumentsAsync(Builders<BsonDocument>.Filter.Empty)).ToString());

				if (Collection.Settings.WriteEncoding is not null)
					Output.WriteAttributeString("encoding", Collection.Settings.WriteEncoding.WebName);

				if (Collection.Settings.WriteConcern?.WTimeout.HasValue == true)
					Output.WriteAttributeString("timeoutMs", ((int)Collection.Settings.WriteConcern.WTimeout.Value.TotalMilliseconds).ToString());

				foreach (BsonDocument Index in (await Collection.Indexes.ListAsync()).ToEnumerable())
				{
					List<string> FieldNames = [];

					Output.WriteStartElement("Index");

					foreach (BsonElement E in Index.Elements)
					{
						switch (E.Name)
						{
							case "key":
								foreach (BsonElement E2 in E.Value.AsBsonDocument.Elements)
								{
									if (E2.Value.IsNumeric && E2.Value.ToDouble() < 0)
										FieldNames.Add("-" + E2.Name);
									else
										FieldNames.Add(E2.Name);
								}
								break;

							case "name":
								Output.WriteAttributeString("id", E.Value.AsString);
								break;
						}
					}

					foreach (string Field in FieldNames)
						Output.WriteElementString("Field", Field);

					Output.WriteEndElement();
				}

				BsonDocument Status;

				try
				{
					Status = await this.Validate(CollectionName, false, Cancel);
				}
				catch (OperationCanceledException) when (Cancel.IsCancellationRequested)
				{
					break;    // Any open elements are closed when ending the document.
				}

				if (!Status.GetValue("valid", false).AsBoolean)
				{
					Errors.Add(CollectionName);
					if (Repair)
						Status = await this.Validate(CollectionName, true, CancellationToken.None);
					foreach (BsonValue Error in Status.GetValue("errors", new BsonArray()).AsBsonArray)
						Output.WriteElementString("Error", Error.ToString());
				}
				if (ExportData)
				{
					using IAsyncCursor<BsonDocument> Cursor = await Collection.FindAsync(Builders<BsonDocument>.Filter.Empty);
					while (await Cursor.MoveNextAsync())
					{
						foreach (BsonDocument Document in Cursor.Current)
							Output.WriteElementString("Object", Document.ToJson());
					}
				}
				Output.WriteEndElement();
			}

			Output.WriteEndElement();
			Output.WriteEndDocument();

			Thread?.Idle();
			Thread?.Stop();

			return Errors.ToArray();
		}

		/// <summary>
		/// Repairs a set of collections.
		/// </summary>
		/// <param name="CollectionNames">Set of collections to repair.</param>
		/// <returns>Collections repaired.</returns>
		public Task<string[]> Repair(params string[] CollectionNames)
		{
			return this.Repair(null, CollectionNames);
		}

		/// <summary>
		/// Repairs a set of collections.
		/// </summary>
		/// <param name="Thread">Optional Profiler thread.</param>
		/// <param name="CollectionNames">Set of collections to repair.</param>
		/// <returns>Collections repaired.</returns>
		public async Task<string[]> Repair(ProfilerThread Thread, params string[] CollectionNames)
		{
			List<string> Repaired = [];
			foreach (string Name in CollectionNames ?? await this.GetCollections())
			{
				Thread?.NewState(Name);
				BsonDocument Status = await this.Validate(Name, false, CancellationToken.None);
				if (!Status.GetValue("valid", false).AsBoolean)
				{
					Status = await this.Validate(Name, true, CancellationToken.None);
					if (Status.GetValue("valid", false).AsBoolean)
						Repaired.Add(Name);
				}
			}
			return Repaired.ToArray();
		}

		private Task<BsonDocument> Validate(string CollectionName, bool Repair, CancellationToken Cancel)
		{
			BsonDocument Command = new("validate", CollectionName);
			if (Repair)
				Command["repair"] = true;
			return this.database.RunCommandAsync<BsonDocument>(Command, null, Cancel);
		}

		private static string Encode(string s)
		{
			return s.
				Replace("&", "&amp;").
				Replace("<", "&lt;").
				Replace(">", "&gt;").
				Replace("\"", "&quot;").
				Replace("'", "&apos;");
		}

		/// <summary>
		/// Performs an export of the database.
		/// </summary>
		/// <param name="Output">Database will be output to this interface.</param>
		/// <param name="CollectionNames">Optional array of collections to export. If null, all collections will be exported.</param>
		/// <returns>If export process was completed (true), or terminated by <paramref name="Output"/> (false).</returns>
		public Task<bool> Export(IDatabaseExport Output, string[] CollectionNames)
		{
			return this.Export(Output, CollectionNames, null);
		}

		/// <summary>
		/// Performs an export of the database.
		/// </summary>
		/// <param name="Output">Database will be output to this interface.</param>
		/// <param name="CollectionNames">Optional array of collections to export. If null, all collections will be exported.</param>
		/// <param name="Thread">Optional Profiler thread.</param>
		/// <returns>If export process was completed (true), or terminated by <paramref name="Output"/> (false).</returns>
		public async Task<bool> Export(IDatabaseExport Output, string[] CollectionNames, ProfilerThread Thread)
		{
			bool Continue;

			Thread?.Start();
			if (!await Output.StartDatabase(this))
				return false;
			try
			{
				IDatabaseExportFilter Filter = Output as IDatabaseExportFilter;
				ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(GenericObject));
				BsonDeserializationArgs Args = new()
				{
					NominalType = typeof(GenericObject)
				};

				foreach (string CollectionName in (await this.database.ListCollectionNamesAsync()).ToEnumerable())
				{
					if (CollectionNames is not null && Array.IndexOf(CollectionNames, CollectionName) < 0)
						continue;

					if (Filter is not null && !Filter.CanExportCollection(CollectionName))
						continue;

					Thread?.NewState(CollectionName);

					IMongoCollection<BsonDocument> Collection = this.database.GetCollection<BsonDocument>(CollectionName);

					if (!await Output.StartCollection(CollectionName))
						return false;
					try
					{
						foreach (BsonDocument Index in (await Collection.Indexes.ListAsync()).ToEnumerable())
						{
							if (!await Output.StartIndex())
								return false;

							foreach (BsonElement E in Index.Elements)
							{
								if (E.Name == "key")
								{
									foreach (BsonElement E2 in E.Value.AsBsonDocument.Elements)
									{
										if (!await Output.ReportIndexField(E2.Name, !E2.Value.IsNumeric || E2.Value.ToDouble() >= 0))
											return false;
									}

									break;
								}
							}

							if (!await Output.EndIndex())
								return false;
						}

						foreach (BsonDocument Doc in (await Collection.FindAsync<BsonDocument>(Builders<BsonDocument>.Filter.Empty)).ToEnumerable())
						{
							BsonDocumentReader Reader = new(Doc);
							BsonDeserializationContext Context = BsonDeserializationContext.CreateRoot(Reader);

							object Object = Serializer.Deserialize(Context, Args);

							if (Object is GenericObject Obj)
							{
								Obj.CollectionName = CollectionName;
								if (Filter is not null && !Filter.CanExportObject(Obj))
									continue;

								if (await Output.StartObject(Obj.ObjectId.ToString(), Obj.TypeName) is null)
									return false;
								try
								{
									foreach (KeyValuePair<string, object> P in Obj)
									{
										if (!await Output.ReportProperty(P.Key, GetPortableValue(P.Value)))
											return false;
									}
								}
								catch (Exception ex)
								{
									Thread?.Exception(ex);
									if (!await ReportException(ex, Output))
										return false;
								}
								finally
								{
									Continue = await Output.EndObject();
								}

								if (!Continue)
									return false;
							}
							else if (Object is not null)
							{
								if (!await Output.ReportError("Unable to load object " + Doc["_id"].ToString() + "."))
									return false;
							}
						}
					}
					catch (Exception ex)
					{
						Thread?.Exception(ex);
						if (!await ReportException(ex, Output))
							return false;
					}
					finally
					{
						Continue = await Output.EndCollection();
					}

					if (!Continue)
						return false;
				}
			}
			catch (Exception ex)
			{
				Thread?.Exception(ex);
				if (!await ReportException(ex, Output))
					return false;
			}
			finally
			{
				Continue = await Output.EndDatabase();
				Thread?.Idle();
				Thread?.Stop();
			}

			return Continue;
		}

		/// <summary>
		/// Gets a representation of a value that can be used outside of the provider, for instance in exports and ledgers. Value types
		/// specific to MongoDB are replaced: Object IDs by GUIDs, and encrypted values by byte arrays. Encrypted values are not
		/// decrypted.
		/// </summary>
		/// <param name="Value">Value, as read from the database.</param>
		/// <returns>Value that does not depend on MongoDB.</returns>
		private static object GetPortableValue(object Value)
		{
			if (Value is ObjectId ObjectId)
				return GeneratedObjectSerializerBase.ObjectIdToGuid(ObjectId);
			else if (Value is BsonBinaryData Binary)
				return Binary.Bytes;
			else if (Value is object[] Items)
			{
				object[] Result = new object[Items.Length];

				for (int i = 0; i < Items.Length; i++)
					Result[i] = GetPortableValue(Items[i]);

				return Result;
			}
			else if (Value is GenericObject Obj)
				return GetPortableObject(Obj);
			else
				return Value;
		}

		private static GenericObject GetPortableObject(GenericObject Object)
		{
			LinkedList<KeyValuePair<string, object>> Properties = new();

			foreach (KeyValuePair<string, object> P in Object)
				Properties.AddLast(new KeyValuePair<string, object>(P.Key, GetPortableValue(P.Value)));

			return new GenericObject(Object.CollectionName, Object.TypeName, Object.ObjectId, Properties);
		}

		private static async Task<bool> ReportException(Exception ex, IDatabaseExport Output)
		{
			ex = Log.UnnestException(ex);

			if (ex is AggregateException ex2)
			{
				foreach (Exception ex3 in ex2.InnerExceptions)
				{
					if (!await Output.ReportException(ex3))
						return false;
				}

				return true;
			}
			else
				return await Output.ReportException(ex);
		}

		/// <summary>
		/// Performs an iteration of contents of the entire database.
		/// </summary>
		/// <typeparam name="T">Type of objects to iterate.</typeparam>
		/// <param name="Recipient">Recipient of iterated objects.</param>
		/// <param name="CollectionNames">Optional array of collections to export. If null, all collections will be exported.</param>
		/// <returns>Task object for synchronization purposes.</returns>
		public Task Iterate<T>(IDatabaseIteration<T> Recipient, string[] CollectionNames)
			where T : class
		{
			return this.Iterate(Recipient, CollectionNames, null);
		}

		/// <summary>
		/// Performs an iteration of contents of the entire database.
		/// </summary>
		/// <typeparam name="T">Type of objects to iterate.</typeparam>
		/// <param name="Recipient">Recipient of iterated objects.</param>
		/// <param name="CollectionNames">Optional array of collections to export. If null, all collections will be exported.</param>
		/// <param name="Thread">Optional Profiler thread.</param>
		/// <returns>Task object for synchronization purposes.</returns>
		public async Task Iterate<T>(IDatabaseIteration<T> Recipient, string[] CollectionNames, ProfilerThread Thread)
			where T : class
		{
			Thread?.Start();
			await Recipient.StartDatabase();
			try
			{
				ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(T));
				BsonDeserializationArgs Args = new()
				{
					NominalType = typeof(GenericObject)
				};

				foreach (string CollectionName in (await this.database.ListCollectionNamesAsync()).ToEnumerable())
				{
					if (CollectionNames is not null && Array.IndexOf(CollectionNames, CollectionName) < 0)
						continue;

					Thread?.NewState(CollectionName);

					IMongoCollection<BsonDocument> Collection = this.database.GetCollection<BsonDocument>(CollectionName);

					await Recipient.StartCollection(CollectionName);
					try
					{
						foreach (BsonDocument Doc in (await Collection.FindAsync<BsonDocument>(Builders<BsonDocument>.Filter.Empty)).ToEnumerable())
						{
							BsonDocumentReader Reader = new(Doc);
							BsonDeserializationContext Context = BsonDeserializationContext.CreateRoot(Reader);

							object Object = Serializer.Deserialize(Context, Args);

							if (Object is T Obj)
								await Recipient.ProcessObject(Obj);
							else if (Object is not null)
							{
								await Recipient.IncompatibleObject(BsonTypeMapper.MapToDotNetValue(Doc["_id"]));
							}
						}
					}
					catch (Exception ex)
					{
						Thread?.Exception(ex);
						await ReportException(ex, Recipient);
					}
					finally
					{
						await Recipient.EndCollection();
					}
				}
			}
			catch (Exception ex)
			{
				Thread?.Exception(ex);
				await ReportException(ex, Recipient);
			}
			finally
			{
				await Recipient.EndDatabase();
				Thread?.Idle();
				Thread?.Stop();
			}
		}

		private static async Task ReportException<T>(Exception ex, IDatabaseIteration<T> Recipient)
			where T : class
		{
			ex = Events.Log.UnnestException(ex);

			if (ex is AggregateException ex2)
			{
				foreach (Exception ex3 in ex2.InnerExceptions)
					await Recipient.ReportException(ex3);
			}
			else
				await Recipient.ReportException(ex);
		}

		/// <summary>
		/// Starts bulk-proccessing of data. Must be followed by a call to <see cref="EndBulk"/>.
		/// </summary>
		public Task StartBulk()
		{
			return Task.CompletedTask;
		}

		/// <summary>
		/// Ends bulk-processing of data. Must be called once for every call to <see cref="StartBulk"/>.
		/// </summary>
		public Task EndBulk()
		{
			return Task.CompletedTask;
		}

		/// <summary>
		/// Called when processing starts.
		/// </summary>
		public Task Start()
		{
			return Task.CompletedTask;
		}

		/// <summary>
		/// Called when processing ends.
		/// </summary>
		public async Task Stop()
		{
			MongoQueue[] Queues;
			lock (this.queues)
				Queues = this.queues.Values.ToArray();
			foreach (MongoQueue Queue in Queues)
				await Queue.DisposeAsync();
			this.loadCache?.Clear();
		}

		/// <summary>
		/// Closes the connection to the database. The provider cannot be used after it has been disposed.
		/// </summary>
		public void Dispose()
		{
			this.loadCache?.Dispose();
			this.client.Dispose();
		}

		/// <summary>
		/// Persists any pending changes.
		/// </summary>
		public Task Flush()
		{
			return Task.CompletedTask;
		}

		/// <summary>
		/// Gets a persistent dictionary containing objects in a collection.
		/// </summary>
		/// <param name="Collection">Collection Name</param>
		/// <returns>Persistent dictionary</returns>
		public async Task<IPersistentDictionary> GetDictionary(string Collection)
		{
			StringDictionary Dictionary = new("DICT_" + Collection, this);
			await Dictionary.Open();
			return Dictionary;
		}

		/// <summary>
		/// Gets an array of available dictionary collections.
		/// </summary>
		/// <returns>Array of dictionary collections.</returns>
		public async Task<string[]> GetDictionaries()
		{
			IMongoCollection<BsonDocument> Collection = this.GetCollection(DictionaryEntry.CollectionName);
			using IAsyncCursor<string> Cursor = await Collection.DistinctAsync<string>("c", Builders<BsonDocument>.Filter.Regex("c", new BsonRegularExpression("^DICT_")));
			return (await Cursor.ToListAsync()).Select(Name => Name[5..]).OrderBy(Name => Name, StringComparer.Ordinal).ToArray();
		}

		/// <summary>
		/// Gets a persistent dictionary containing objects in a collection.
		/// </summary>
		/// <param name="QueueName">Queue Name</param>
		/// <param name="CanBeNull">Can return null if a queue is not found.</param>
		/// <returns>Persistent queue</returns>
		public Task<IPersistedQueue> GetQueue(string QueueName, bool CanBeNull)
		{
			IPersistedQueueCollection Collection = Types.FindBest<IPersistedQueueCollection, IDatabaseProvider>(this)
				?? throw new NotSupportedException("No queue collection creator found for database provider.");

			return Collection.GetQueue(this, QueueName, CanBeNull);
		}

		internal async Task<IPersistedQueue> OpenQueue(string QueueName, bool CanBeNull)
		{
			ArgumentException.ThrowIfNullOrEmpty(QueueName);
			lock (this.queues)
			{
				if (this.queues.TryGetValue(QueueName, out MongoQueue Open))
					return Open;
			}

			IMongoCollection<BsonDocument> Names = this.GetCollection(MongoDBQueueCollection.CollectionName);
			BsonDocument Name = new("QueueName", QueueName);
			if (!await Names.Find(Name).AnyAsync())
			{
				if (CanBeNull && !await this.GetCollection(QueuedItem.QueuedItemCollectionName).Find(Name).AnyAsync())
					return null;

				await Names.Indexes.CreateOneAsync(new CreateIndexModel<BsonDocument>(new BsonDocument("QueueName", 1),
					new CreateIndexOptions { Unique = true }));
				await Names.UpdateOneAsync(Name, Builders<BsonDocument>.Update.SetOnInsert("QueueName", QueueName),
					new UpdateOptions { IsUpsert = true });
			}

			lock (this.queues)
			{
				if (!this.queues.TryGetValue(QueueName, out MongoQueue Queue))
				{
					Queue = new MongoQueue(this, QueueName, () =>
					{
						lock (this.queues)
						{
							this.queues.Remove(QueueName);
						}
					});
					this.queues.Add(QueueName, Queue);
				}
				return Queue;
			}
		}

		/// <summary>
		/// Gets an array of available queue names.
		/// </summary>
		/// <returns>Array of queue names.</returns>
		public Task<string[]> GetQueues()
		{
			IPersistedQueueCollection Collection = Types.FindBest<IPersistedQueueCollection, IDatabaseProvider>(this)
				?? throw new NotSupportedException("No queue collection creator found for database provider.");

			return Collection.GetQueues(this);
		}

		internal async Task<string[]> GetMongoDBQueues()
		{
			IMongoCollection<BsonDocument> Collection = this.GetCollection(QueuedItem.QueuedItemCollectionName);
			FilterDefinition<BsonDocument> HasName = Builders<BsonDocument>.Filter.Exists("QueueName");
			using IAsyncCursor<string> Items = await Collection.DistinctAsync<string>("QueueName", HasName);
			using IAsyncCursor<string> Names = await this.GetCollection(MongoDBQueueCollection.CollectionName).DistinctAsync<string>("QueueName", HasName);
			return (await Names.ToListAsync()).Union(await Items.ToListAsync(), StringComparer.Ordinal).ToArray();
		}

		/// <summary>
		/// Gets an array of available collections.
		/// </summary>
		/// <returns>Array of collections.</returns>
		public async Task<string[]> GetCollections()
		{
			List<string> Collections = [];

			foreach (string CollectionName in (await this.database.ListCollectionNamesAsync()).ToEnumerable())
			{
				if (!CollectionName.StartsWith("DICT_"))
					Collections.Add(CollectionName);
			}

			return [.. Collections];
		}

		/// <summary>
		/// Gets the collection corresponding to a given type.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <returns>Collection name.</returns>
		public Task<string> GetCollection(Type Type)
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(Type);
			return Task.FromResult(Serializer.CollectionName(null) ?? this.defaultCollectionName);
		}

		/// <summary>
		/// Gets the collection corresponding to a given object.
		/// </summary>
		/// <param name="Object">Object</param>
		/// <returns>Collection name.</returns>
		public Task<string> GetCollection(object Object)
		{
			ObjectSerializer Serializer = this.GetObjectSerializerEx(Object);
			return Task.FromResult(Serializer.CollectionName(Object) ?? this.defaultCollectionName);
		}

		/// <summary>
		/// Checks if a string is a label in a given collection.
		/// </summary>
		/// <param name="CollectionName">Name of collection.</param>
		/// <param name="Label">Label to check.</param>
		/// <returns>If <paramref name="Label"/> is a label in the collection
		/// defined by <paramref name="CollectionName"/>.</returns>
		public async Task<bool> IsLabel(string CollectionName, string Label)
		{
			return await this.GetCollection(CollectionName).Find(Builders<BsonDocument>.Filter.Exists(Label)).AnyAsync();
		}

		/// <summary>
		/// Gets an array of available labels for a collection.
		/// </summary>
		/// <returns>Array of labels.</returns>
		public async Task<string[]> GetLabels(string Collection)
		{
			BsonDocument[] Pipeline = [
				new("$project", new BsonDocument("fields", new BsonDocument("$objectToArray", "$$ROOT"))),
				new("$unwind", "$fields"),
				new("$group", new BsonDocument("_id", "$fields.k")),
				new("$sort", new BsonDocument("_id", 1))
			];
			return (await this.Aggregate(Collection, Pipeline)).Select(Row => Row["_id"].AsString).ToArray();
		}

		/// <summary>
		/// Tries to get the Object ID of an object, if it exists.
		/// </summary>
		/// <param name="Object">Object whose Object ID is of interest.</param>
		/// <returns>Object ID, if found, null otherwise.</returns>
		public async Task<object> TryGetObjectId(object Object)
		{
			if (Object is null)
				return null;

			IObjectSerializer Serializer = this.GetObjectSerializer(Object.GetType());
			if (Serializer is ObjectSerializer SerializerEx &&
				SerializerEx.HasObjectId(Object))
			{
				return await SerializerEx.GetObjectId(Object, false);
			}
			else
				return null;
		}

		/// <summary>
		/// Drops a collection, if it exist.
		/// </summary>
		/// <param name="CollectionName">Name of collection.</param>
		public async Task DropCollection(string CollectionName)
		{
			lock (this.collections)
			{
				this.collections.Remove(CollectionName);

				if (CollectionName == this.lastCollectionName)
				{
					this.lastCollection = null;
					this.lastCollectionName = string.Empty;
				}
			}

			await this.database.DropCollectionAsync(CollectionName);
			this.loadCache?.Clear();

			lock (this.collections)
			{
				foreach (IObjectSerializer Serializer in this.serializers.Values)
				{
					if (Serializer is ObjectSerializer S && (S.CollectionNameConstant ?? this.defaultCollectionName) == CollectionName)
						S.InvalidateIndices();
				}
			}
		}

		/// <summary>
		/// Creates a generalized representation of an object.
		/// </summary>
		/// <param name="Object">Object</param>
		/// <returns>Generalized representation.</returns>
		public Task<GenericObject> Generalize(object Object)
		{
			if (Object is null)
				return Task.FromResult<GenericObject>(null);

			ObjectSerializer Serializer = this.GetObjectSerializerEx(Object);
			string CollectionName = Serializer.CollectionName(Object);

			BsonDocument Doc = Object.ToBsonDocument(Object.GetType(), Serializer);

			ObjectSerializer Deserializer = this.GetObjectSerializerEx(typeof(GenericObject));

			BsonDocumentReader Reader = new(Doc);
			BsonDeserializationContext Context = BsonDeserializationContext.CreateRoot(Reader);
			BsonDeserializationArgs Args = new()
			{
				NominalType = typeof(GenericObject)
			};

			if (Deserializer.Deserialize(Context, Args) is GenericObject Obj)
			{
				Obj = GetPortableObject(Obj);
				Obj.CollectionName = CollectionName ?? this.defaultCollectionName;
				Obj.TypeName = Object is GenericObject Generic ? Generic.TypeName : Object.GetType().FullName;
				Obj.ArchivingTime = Serializer.GetArchivingTimeDays(Object);
				return Task.FromResult(Obj);
			}
			else
				throw new InvalidOperationException("Unable to generalize object.");
		}

		/// <summary>
		/// Creates a specialized representation of a generic object.
		/// </summary>
		/// <param name="Object">Generic object.</param>
		/// <returns>Specialized representation.</returns>
		public Task<object> Specialize(GenericObject Object)
		{
			if (Object is null)
				return Task.FromResult<object>(null);

			Type T = string.IsNullOrEmpty(Object.TypeName) ? null : GeneratedObjectSerializerBase.ResolveType(Object.TypeName);
			if (T is null)
				return Task.FromResult<object>(Object);

			ObjectSerializer Serializer = this.GetObjectSerializerEx(typeof(GenericObject));
			string CollectionName = Serializer.CollectionName(Object);

			BsonDocument Doc = Object.ToBsonDocument(Object.GetType(), Serializer);

			Serializer = this.GetObjectSerializerEx(T);

			BsonDocumentReader Reader = new(Doc);
			BsonDeserializationContext Context = BsonDeserializationContext.CreateRoot(Reader);
			BsonDeserializationArgs Args = new()
			{
				NominalType = typeof(GenericObject)
			};

			return Task.FromResult<object>(Serializer.Deserialize(Context, Args));
		}

		/// <summary>
		/// Gets an array of collections that should be excluded from backups.
		/// </summary>
		/// <returns>Array of excluded collections.</returns>
		public string[] GetExcludedCollections()
		{
			SortedDictionary<string, bool> Sorted = new(StringComparer.OrdinalIgnoreCase);

			lock (this.collections)
			{
				foreach (IObjectSerializer Serializer in this.serializers.Values)
				{
					if (Serializer is ObjectSerializer ObjectSerializer && !ObjectSerializer.BackupCollection)
						Sorted[ObjectSerializer.CollectionNameConstant ?? this.defaultCollectionName] = true;
				}
			}

			string[] Result = new string[Sorted.Count];
			Sorted.Keys.CopyTo(Result, 0);

			return Result;
		}

		/// <summary>
		/// Creates an isolated database provider.
		/// </summary>
		/// <param name="Name">Isolation name.</param>
		/// <returns>Database provider</returns>
		public Task<IDatabaseProvider> CreateIsolatedProvider(string Name)
		{
			return Task.FromResult<IDatabaseProvider>(new MongoDBProvider(this.settings, 
				this.databaseName + Name, this.defaultCollectionName, this.options));
		}

		internal BsonValue WriteValue(object Value)
		{
			if (Value is null)
				return BsonNull.Value;
			if (Value is BsonValue Native)
				return Native;

			BsonDocument Doc = new();
			using BsonDocumentWriter Writer = new(Doc);
			Writer.WriteStartDocument();
			Writer.WriteName("v");
			this.GetObjectSerializer(Value.GetType()).Serialize(Writer, true, true, Value);
			Writer.WriteEndDocument();
			return Doc["v"];
		}

		internal object ReadValue(Type Type, BsonValue Value)
		{
			if (Value.IsBsonNull)
				return null;
			using BsonDocumentReader Reader = new(new BsonDocument("v", Value));
			Reader.ReadStartDocument();
			Reader.ReadName();
			return this.GetObjectSerializer(Type).Deserialize(Reader, Value.BsonType, true);
		}

		/// <summary>
		/// If members of a given type can contain values of any type.
		/// </summary>
		internal static bool IsDynamic(Type MemberType) => MemberType == typeof(object) || MemberType == typeof(IElement);

		// Preserve CLR types which BSON cannot distinguish when the declared type is object.
		internal BsonValue WriteDynamic(object Value)
		{
			if (Value is null || Value is string or bool or int or long or double or decimal or byte[] or DateTime)
				return this.WriteValue(Value);
			Type T = Value.GetType();
			BsonValue Bson = this.WriteValue(Value);
			if (Bson.IsBsonDocument && Bson.AsBsonDocument.TryGetValue("_type", out BsonValue Tag) && Tag.IsString && Tag.AsString == T.FullName)
				return Bson;
			// Values must be possible to find, regardless of the version of the assembly that was used when they were stored.
			return TypedValue(T.FullName + ", " + T.Assembly.GetName().Name, Bson);
		}

		private static BsonDocument TypedValue(string TypeName, BsonValue Value) => new() { { "_valueType", TypeName }, { "_value", Value } };

		/// <summary>
		/// Gets the forms in which a value can have been stored by <see cref="WriteDynamic"/>.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <returns>The current form. If it contains the type of the value, it is followed by the form used by versions 3.0.0-3.0.2.</returns>
		internal BsonValue[] GetDynamicForms(object Value)
		{
			BsonValue Stored = this.WriteDynamic(Value);

			if (Stored is BsonDocument Doc && Doc.TryGetValue("_valueType", out _))
				return [Stored, TypedValue(Value.GetType().AssemblyQualifiedName, Doc["_value"])];
			else
				return [Stored];
		}

		internal object ReadDynamic(BsonValue Value)
		{
			if (Value is BsonDocument Doc && Doc.ElementCount == 2 && Doc.TryGetValue("_valueType", out BsonValue TypeName) &&
				TypeName.IsString && Doc.TryGetValue("_value", out BsonValue Payload))
			{
				Type T = Type.GetType(TypeName.AsString, Name => AppDomain.CurrentDomain.GetAssemblies()
					.FirstOrDefault(Assembly => AssemblyName.ReferenceMatchesDefinition(Assembly.GetName(), Name)), null, false);
				if (T is not null && T != typeof(object) && this.IsKnownValueType(T))
					return this.ReadValue(T, Payload);
			}
			return this.ReadValue(typeof(object), Value);
		}

		private bool IsKnownValueType(Type T)
		{
			lock (this.serializers)
			{
				if (this.serializers.ContainsKey(T))
					return true;
			}
			if (T.IsArray)
				return this.IsKnownValueType(T.GetElementType());
			if (T.IsGenericType && T.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
				return this.IsKnownValueType(T.GenericTypeArguments[0]) && this.IsKnownValueType(T.GenericTypeArguments[1]);
			if (T.IsGenericType && (T.GetGenericTypeDefinition() == typeof(System.Collections.Generic.Dictionary<,>) ||
				T.GetGenericTypeDefinition() == typeof(System.Collections.Generic.SortedDictionary<,>)))
				return T.GenericTypeArguments[0] == typeof(string) && this.IsKnownValueType(T.GenericTypeArguments[1]);
			return Types.GetType(T.FullName) == T || typeof(BsonValue).IsAssignableFrom(T) || T == typeof(ObjectId) ||
				T == typeof(System.Text.RegularExpressions.Regex) || T == typeof(SkiaSharp.SKBitmap) || T == typeof(SkiaSharp.SKImage);
		}

		private byte[] FieldContext(Type Type, string Member, BsonValue Id) =>
			Encoding.UTF8.GetBytes(string.Join("\0", this.databaseName, Type.FullName, Member, Id.ToString()));

		internal BsonValue EncryptField(BsonValue Value, Type Type, string Member, BsonValue Id, int MinLength)
		{
			if (this.encryptionKey is null)
				throw new InvalidOperationException("Configure MongoDBProviderOptions.EncryptionKey to write encrypted fields.");

			byte[] Plain = new BsonDocument("v", Value).ToBson();
			int Size = Plain.Length;
			Array.Resize(ref Plain, Math.Max(Size, MinLength));
			RandomNumberGenerator.Fill(Plain.AsSpan(Size));
			// Version, 96-bit nonce, 128-bit authentication tag, then ciphertext.
			byte[] Envelope = new byte[29 + Plain.Length];
			Envelope[0] = 1;
			Span<byte> Nonce = Envelope.AsSpan(1, 12);
			RandomNumberGenerator.Fill(Nonce);
			try
			{
				using AesGcm Cipher = new(this.encryptionKey, 16);
				Cipher.Encrypt(Nonce, Plain, Envelope.AsSpan(29), Envelope.AsSpan(13, 16), this.FieldContext(Type, Member, Id));
				return new BsonBinaryData(Envelope, BsonBinarySubType.UserDefined);
			}
			finally
			{
				CryptographicOperations.ZeroMemory(Plain);
			}
		}

		internal BsonValue DecryptField(BsonValue Value, Type Type, string Member, BsonValue Id)
		{
			// Earlier versions persisted annotated fields as ordinary BSON.
			if (!Value.IsBsonBinaryData || Value.AsBsonBinaryData.SubType != BsonBinarySubType.UserDefined)
				return Value;
			if (this.encryptionKey is null)
				throw new InvalidOperationException("Configure MongoDBProviderOptions.EncryptionKey to read encrypted fields.");

			byte[] Envelope = Value.AsBsonBinaryData.Bytes;
			if (Envelope.Length < 34 || Envelope[0] != 1)
				throw new CryptographicException("Invalid encrypted field.");
			byte[] Plain = new byte[Envelope.Length - 29];
			try
			{
				using AesGcm Cipher = new(this.encryptionKey, 16);
				Cipher.Decrypt(Envelope.AsSpan(1, 12), Envelope.AsSpan(29), Envelope.AsSpan(13, 16), Plain, this.FieldContext(Type, Member, Id));
				int Length = BinaryPrimitives.ReadInt32LittleEndian(Plain);
				using MemoryStream Stream = new(Plain, 0, Length, false);
				using BsonBinaryReader Reader = new(Stream);
				return global::MongoDB.Bson.Serialization.Serializers.BsonDocumentSerializer.Instance.Deserialize(BsonDeserializationContext.CreateRoot(Reader))["v"];
			}
			finally
			{
				CryptographicOperations.ZeroMemory(Plain);
			}
		}

		/// <summary>
		/// Converts the binary representation of an encrypted field, as it is exported by the provider, to its stored representation.
		/// </summary>
		/// <param name="Value">Binary representation of the encrypted value.</param>
		/// <param name="Type">Class containing the encrypted member.</param>
		/// <param name="Member">Name of member, as stored in the database.</param>
		/// <param name="Id">Object ID of the object containing the member.</param>
		/// <returns>Encrypted value.</returns>
		/// <exception cref="CryptographicException">If the value cannot be decrypted by the provider.</exception>
		internal BsonBinaryData ImportEncryptedField(byte[] Value, Type Type, string Member, BsonValue Id)
		{
			BsonBinaryData Result = new(Value, BsonBinarySubType.UserDefined);

			try
			{
				this.DecryptField(Result, Type, Member, Id);
			}
			catch (CryptographicException ex)
			{
				throw new CryptographicException("Unable to store the encrypted property " + Member + " of the object " + Id.ToString() +
					" (" + Type.FullName + "). The value was encrypted using another key, or for another database, and cannot be decrypted.", ex);
			}

			return Result;
		}

		/// <summary>
		/// Executes an aggregation pipeline using the stored BSON field names.
		/// </summary>
		/// <param name="CollectionName">Name of the collection.</param>
		/// <param name="Pipeline">Aggregation stages to execute.</param>
		/// <returns>Documents returned by the pipeline.</returns>
		public async Task<List<BsonDocument>> Aggregate(string CollectionName, PipelineDefinition<BsonDocument, BsonDocument> Pipeline)
		{
			using IAsyncCursor<BsonDocument> Cursor = await this.GetCollection(CollectionName).AggregateAsync(Pipeline);
			return await Cursor.ToListAsync();
		}

	}
}
