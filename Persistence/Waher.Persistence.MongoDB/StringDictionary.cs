using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using MongoDB.Bson;
using MongoDB.Driver;
using Waher.Persistence.Filters;
using Waher.Persistence.MongoDB.Serialization;

namespace Waher.Persistence.MongoDB
{
	/// <summary>
	/// This class manages a string dictionary in a persisted storage.
	/// </summary>
	public class StringDictionary : IPersistentDictionary
	{
		private readonly MongoDBProvider provider;
		private readonly string collectionName;

		/// <summary>
		/// This class manages a string dictionary in a persisted storage.
		/// </summary>
		/// <param name="CollectionName">Collection Name.</param>
		/// <param name="Provider">Database provider that stores the dictionary.</param>
		public StringDictionary(string CollectionName, MongoDBProvider Provider)
		{
			this.provider = Provider;
			this.entries = Provider.GetCollection(DictionaryEntry.CollectionName);
			this.collectionName = CollectionName;
		}

		private readonly IMongoCollection<BsonDocument> entries;
		private static readonly FilterDefinitionBuilder<BsonDocument> filters = Builders<BsonDocument>.Filter;
		private Filter ObjectsInDictionary => new FilterAnd(new FilterFieldEqualTo("Collection", this.collectionName), new FilterFieldNotEqualTo("Key", null));

		private FilterDefinition<BsonDocument> KeyFilter(string Key)
		{
			ArgumentNullException.ThrowIfNull(Key);
			return filters.Eq("c", this.collectionName) & filters.Eq("k", Key);
		}

		private Task EnsureIndex() => this.entries.Indexes.CreateOneAsync(new CreateIndexModel<BsonDocument>(
			new BsonDocument { { "c", 1 }, { "k", 1 } }, new CreateIndexOptions { Unique = true, Name = "dictionary_key" }));

		internal async Task Open()
		{
			await this.EnsureIndex();
			// A marker keeps an empty dictionary discoverable. Older entries use the same c/k/v layout.
			FilterDefinition<BsonDocument> Marker = filters.Eq("c", this.collectionName) & filters.Exists("k", false);
			try
			{
				await this.entries.UpdateOneAsync(Marker,
					Builders<BsonDocument>.Update.SetOnInsert("c", this.collectionName), new UpdateOptions { IsUpsert = true });
			}
			catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
			{
				// A concurrent open can insert the same marker first.
				if (!await this.entries.Find(Marker).AnyAsync())
					throw;
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
		}

		/// <summary>
		/// Determines whether the System.Collections.Generic.IDictionary{string,object} contains an element with the specified key.
		/// </summary>
		/// <param name="key">The key to locate in the System.Collections.Generic.IDictionary{string,object}.</param>
		/// <returns>true if the System.Collections.Generic.IDictionary{string,object} contains an element with the key; otherwise, false.</returns>
		public bool ContainsKey(string key)
		{
			return this.ContainsKeyAsync(key).GetAwaiter().GetResult();
		}

		/// <summary>
		/// Determines whether the System.Collections.Generic.IDictionary{string,object} contains an element with the specified key.
		/// </summary>
		/// <param name="key">The key to locate in the System.Collections.Generic.IDictionary{string,object}.</param>
		/// <returns>true if the System.Collections.Generic.IDictionary{string,object} contains an element with the key; otherwise, false.</returns>
		public async Task<bool> ContainsKeyAsync(string key)
		{
			return await this.entries.Find(this.KeyFilter(key)).AnyAsync();
		}

		/// <summary>
		/// Adds an element with the provided key and value to the System.Collections.Generic.IDictionary{string,object}.
		/// </summary>
		/// <param name="key">The object to use as the key of the element to add.</param>
		/// <param name="value">The object to use as the value of the element to add.</param>
		/// <exception cref="ArgumentNullException">key is null</exception>
		/// <exception cref="ArgumentException">An element with the same key already exists in the System.Collections.Generic.IDictionary{string,object}.</exception>
		public void Add(string key, object value)
		{
			this.AddAsync(key, value, false).GetAwaiter().GetResult();
		}

		/// <summary>
		/// Adds an element with the provided key and value to the System.Collections.Generic.IDictionary{string,object}.
		/// </summary>
		/// <param name="key">The object to use as the key of the element to add.</param>
		/// <param name="value">The object to use as the value of the element to add.</param>
		/// <exception cref="ArgumentNullException">key is null</exception>
		/// <exception cref="ArgumentException">An element with the same key already exists in the System.Collections.Generic.IDictionary{string,object}.</exception>
		public Task AddAsync(string key, object value)
		{
			return this.AddAsync(key, value, false);
		}

		/// <summary>
		/// Adds an element with the provided key and value to the System.Collections.Generic.IDictionary{string,object}.
		/// </summary>
		/// <param name="key">The object to use as the key of the element to add.</param>
		/// <param name="value">The object to use as the value of the element to add.</param>
		/// <param name="ReplaceIfExists">If replacement of any existing value is desired.</param>
		/// <exception cref="ArgumentNullException">key is null</exception>
		/// <exception cref="ArgumentException">An element with the same key already exists in the System.Collections.Generic.IDictionary{string,object}.</exception>
		public async Task AddAsync(string key, object value, bool ReplaceIfExists)
		{
			FilterDefinition<BsonDocument> Filter = this.KeyFilter(key);
			BsonValue Stored = this.provider.WriteDynamic(value);
			await this.EnsureIndex();
			try
			{
				if (ReplaceIfExists)
				{
					UpdateDefinition<BsonDocument> Update = Builders<BsonDocument>.Update.Set("v", Stored).SetOnInsert("_type", typeof(DictionaryEntry).FullName);
					await this.entries.UpdateOneAsync(Filter, Update, new UpdateOptions { IsUpsert = true });
				}
				else
					await this.entries.InsertOneAsync(new BsonDocument { { "c", this.collectionName }, { "k", key }, { "v", Stored }, { "_type", typeof(DictionaryEntry).FullName } });
			}
			catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
			{
				if (!ReplaceIfExists)
					throw new ArgumentException("Key already exists.", nameof(key), ex);
				await this.entries.UpdateOneAsync(Filter, Builders<BsonDocument>.Update.Set("v", Stored), new UpdateOptions { IsUpsert = true });
			}
		}

		/// <summary>
		/// Removes the element with the specified key from the System.Collections.IDictionary object.
		/// </summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <returns>If key was found and removed.</returns>
		/// <exception cref="ArgumentNullException">key is null.</exception>
		public bool Remove(string key)
		{
			return this.RemoveAsync(key).GetAwaiter().GetResult();
		}

		/// <summary>
		/// Removes the element with the specified key from the System.Collections.IDictionary object.
		/// </summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <returns>If key was found and removed.</returns>
		/// <exception cref="ArgumentNullException">key is null.</exception>
		public async Task<bool> RemoveAsync(string key)
		{
			return (await this.entries.DeleteOneAsync(this.KeyFilter(key))).DeletedCount != 0;
		}

		/// <summary>
		/// Gets the value associated with the specified key.
		/// </summary>
		/// <param name="key">The key whose value to get.</param>
		/// <param name="value">When this method returns, the value associated with the specified key, if the key is found; otherwise, 
		/// the default value for the type of the value parameter. This parameter is passed uninitialized.</param>
		/// <returns>true if the object that implements System.Collections.Generic.IDictionary{string,object} contains an element with the specified key; 
		/// otherwise, false.</returns>
		/// <exception cref="ArgumentNullException">key is null.</exception>
		public bool TryGetValue(string key, out object value)
		{
			KeyValuePair<bool, object> Result = this.TryGetValueAsync(key).GetAwaiter().GetResult();
			value = Result.Value;
			return Result.Key;
		}

		/// <summary>
		/// Gets the value associated with the specified key.
		/// </summary>
		/// <param name="key">The key whose value to get.</param>
		/// <returns>Returns a pair of values:
		/// 
		/// First value is true if the object that implements System.Collections.Generic.IDictionary{string,object} contains an element 
		/// with the specified key; otherwise, false.
		/// When this method returns, the second value contains the value associated with the key, if the key is found; otherwise, 
		/// the default value for the type of the value parameter.</returns>
		/// <exception cref="ArgumentNullException">key is null.</exception>
		public async Task<KeyValuePair<bool, object>> TryGetValueAsync(string key)
		{
			BsonDocument Doc = await this.entries.Find(this.KeyFilter(key)).FirstOrDefaultAsync();
			return new(Doc is not null, Doc is null ? null : this.provider.ReadDynamic(Doc.GetValue("v", BsonNull.Value)));
		}

		/// <summary>
		/// Gets a range of entries from one key to another.
		/// </summary>
		/// <param name="FromKey">Inclusive limit. If null, all keys to <paramref name="ToKey"/> are included.</param>
		/// <param name="ToKey">Exclusive limit. If null, all keys from <paramref name="FromKey"/> are included.</param>
		/// <returns>Found entries.</returns>
		public async Task<KeyValuePair<string, object>[]> GetEntriesAsync(string FromKey, string ToKey)
		{
			IEnumerable<DictionaryEntry> Entries;

			if (FromKey is null)
			{
				if (ToKey is null)
				{
					Entries = await this.provider.Find<DictionaryEntry>(0, int.MaxValue,
						this.ObjectsInDictionary, "Key");
				}
				else
				{
					Entries = await this.provider.Find<DictionaryEntry>(0, int.MaxValue, new FilterAnd(
						this.ObjectsInDictionary,
						new FilterFieldLesserThan("Key", ToKey)), "Key");
				}
			}
			else if (ToKey is null)
			{
				Entries = await this.provider.Find<DictionaryEntry>(0, int.MaxValue, new FilterAnd(
					new FilterFieldEqualTo("Collection", this.collectionName),
					new FilterFieldGreaterOrEqualTo("Key", FromKey)), "Key");
			}
			else
			{
				Entries = await this.provider.Find<DictionaryEntry>(0, int.MaxValue, new FilterAnd(
					new FilterFieldEqualTo("Collection", this.collectionName),
					new FilterFieldGreaterOrEqualTo("Key", FromKey),
					new FilterFieldLesserThan("Key", ToKey)), "Key");
			}

			List<KeyValuePair<string, object>> Result = new List<KeyValuePair<string, object>>();

			foreach (DictionaryEntry Entry in Entries)
				Result.Add(new KeyValuePair<string, object>(Entry.Key, Entry.Value));

			return Result.ToArray();
		}

		/// <summary>
		/// Gets the value associated with the specified key.
		/// </summary>
		/// <param name="key">The key whose value to get.</param>
		/// <returns>Returns the value associated with the specified key, if the key is found.</returns>
		/// <exception cref="ArgumentNullException">key is null.</exception>
		/// <exception cref="KeyNotFoundException">If <paramref name="key"/> was not found.</exception>
		public async Task<KeyValuePair<string, object>> GetValueAsync(string key)
		{
			KeyValuePair<bool, object> Entry = await this.TryGetValueAsync(key);
			return Entry.Key ? new(key, Entry.Value) : throw new KeyNotFoundException(key);
		}

		/// <summary>
		/// <see cref="ICollection{T}.Add(T)"/>
		/// </summary>
		public void Add(KeyValuePair<string, object> item)
		{
			this.Add(item.Key, item.Value);
		}

		/// <summary>
		/// <see cref="ICollection{T}.Clear()"/>
		/// </summary>
		public void Clear()
		{
			this.ClearAsync().GetAwaiter().GetResult();
		}

		/// <summary>
		/// Clears the dictionary.
		/// </summary>
		public async Task ClearAsync()
		{
			while (true)
			{
				IEnumerable<DictionaryEntry> Entries = await this.provider.Find<DictionaryEntry>(0, 1000, this.ObjectsInDictionary, "Key");
				bool Empty = true;

				foreach (DictionaryEntry Entry in Entries)
				{
					Empty = false;
					break;
				}

				if (Empty)
					break;

				await this.provider.Delete(Entries);
			}
		}

		/// <summary>
		/// <see cref="ICollection{T}.Contains(T)"/>
		/// </summary>
		public bool Contains(KeyValuePair<string, object> item)
		{
			if (!this.TryGetValue(item.Key, out object Value))
				return false;

			return Equals(Value, item.Value);
		}

		/// <summary>
		/// <see cref="ICollection{T}.CopyTo(T[], int)"/>
		/// </summary>
		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			IEnumerable<DictionaryEntry> Entries = this.provider.Find<DictionaryEntry>(0, int.MaxValue, this.ObjectsInDictionary, "Key").GetAwaiter().GetResult();

			foreach (DictionaryEntry Entry in Entries)
				array[arrayIndex++] = new KeyValuePair<string, object>(Entry.Key, Entry.Value);
		}

		/// <summary>
		/// Loads the entire table and returns it as an array.
		/// </summary>
		/// <returns>Array of key-value pairs.</returns>
		public KeyValuePair<string, object>[] ToArray()
		{
			return this.ToArrayAsync().GetAwaiter().GetResult();
		}

		/// <summary>
		/// Loads the entire table and returns it as an array.
		/// </summary>
		/// <returns>Array of key-value pairs.</returns>
		public async Task<KeyValuePair<string, object>[]> ToArrayAsync()
		{
			List<KeyValuePair<string, object>> Result = new List<KeyValuePair<string, object>>();

			IEnumerable<DictionaryEntry> Entries = await this.provider.Find<DictionaryEntry>(0, int.MaxValue, this.ObjectsInDictionary, "Key");

			foreach (DictionaryEntry Entry in Entries)
				Result.Add(new KeyValuePair<string, object>(Entry.Key, Entry.Value));

			return Result.ToArray();
		}

		/// <summary>
		/// <see cref="ICollection{T}.Remove(T)"/>
		/// </summary>
		public bool Remove(KeyValuePair<string, object> item)
		{
			FilterDefinition<BsonDocument> Filter = this.KeyFilter(item.Key) & Builders<BsonDocument>.Filter.In("v", this.provider.GetDynamicForms(item.Value));
			return this.entries.DeleteOne(Filter).DeletedCount != 0;
		}

		/// <summary>
		/// <see cref="IEnumerable{T}.GetEnumerator"/>
		/// </summary>
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return this.GetEnumeratorAsync().GetAwaiter().GetResult();
		}

		/// <summary>
		/// <see cref="IEnumerable.GetEnumerator"/>
		/// </summary>
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumeratorAsync().GetAwaiter().GetResult();
		}

		/// <summary>
		/// Gets an enumerator for all entries in the dictionary.
		/// </summary>
		/// <returns>Enumerator</returns>
		public async Task<IEnumerator<KeyValuePair<string, object>>> GetEnumeratorAsync()
		{
			IEnumerable<DictionaryEntry> Entries = await this.provider.Find<DictionaryEntry>(0, int.MaxValue, this.ObjectsInDictionary, "Key");
			return new DictionaryEnumerator(Entries);
		}

		/// <summary>
		/// Name of corresponding collection name.
		/// </summary>
		public string CollectionName => this.collectionName;

		/// <summary>
		/// <see cref="IDictionary{TKey, TValue}.Keys"/>
		/// </summary>
		public ICollection<string> Keys
		{
			get
			{
				if (this.keyCollection is null)
					this.keyCollection = new KeyCollection(this);

				return this.keyCollection;
			}
		}

		private KeyCollection keyCollection = null;

		/// <summary>
		/// <see cref="IDictionary{TKey, TValue}.Values"/>
		/// </summary>
		public ICollection<object> Values
		{
			get
			{
				if (this.valueCollection is null)
					this.valueCollection = new ValueCollection(this);

				return this.valueCollection;
			}
		}

		private ValueCollection valueCollection = null;

		/// <summary>
		/// <see cref="ICollection{T}.Count"/>
		/// </summary>
		public int Count
		{
			get
			{
				ObjectSerializer Serializer = this.provider.GetObjectSerializerEx(typeof(DictionaryEntry));
				IMongoCollection<BsonDocument> Collection = this.provider.GetCollection(DictionaryEntry.CollectionName);
				FilterDefinition<BsonDocument> BsonFilter = MongoDBFilter.Create(this.ObjectsInDictionary, Serializer, out _);

				long Result = Collection.CountDocuments(BsonFilter);

				if (Result > int.MaxValue)
					return int.MaxValue;
				else if (Result < int.MinValue)
					return int.MinValue;
				else
					return (int)Result;
			}
		}

		/// <summary>
		/// <see cref="ICollection{T}.IsReadOnly"/>
		/// </summary>
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets or sets the element with the specified key.
		/// </summary>
		/// <param name="key">The key of the element to get or set.</param>
		/// <returns>The element with the specified key.</returns>
		/// <exception cref="ArgumentNullException">key is null.</exception>
		/// <exception cref="KeyNotFoundException">The property is retrieved and key is not found.</exception>
		public object this[string key]
		{
			get
			{
				return this.GetValueAsync(key).GetAwaiter().GetResult().Value;
			}

			set
			{
				this.AddAsync(key, value, true).GetAwaiter().GetResult();
			}
		}

		/// <summary>
		/// Deletes the dictionary and disposes the object.
		/// </summary>
		public void DeleteAndDispose()
		{
			this.entries.DeleteMany(new BsonDocument("c", this.collectionName));
			this.Dispose();
		}

		/// <summary>
		/// Copies available keys to a string array.
		/// </summary>
		/// <param name="Keys">Array to receive keys.</param>
		/// <param name="Offset">Offset into array to start copying to.</param>
		public async Task CopyKeysToAsync(string[] Keys, int Offset)
		{
			(await this.GetKeysAsync()).CopyTo(Keys, Offset);
		}

		/// <summary>
		/// Copies available values to an array.
		/// </summary>
		/// <param name="Values">Array to receive values.</param>
		/// <param name="Offset">Offset into array to start copying to.</param>
		public async Task CopyValuesToAsync(object[] Values, int Offset)
		{
			(await this.GetValuesAsync()).CopyTo(Values, Offset);
		}

		/// <summary>
		/// Gets all keys.
		/// </summary>
		/// <returns>Array of keys.</returns>
		public async Task<string[]> GetKeysAsync()
		{
			KeyValuePair<string, object>[] Entries = await this.ToArrayAsync();
			return Array.ConvertAll(Entries, Entry => Entry.Key);
		}

		/// <summary>
		/// Gets all values.
		/// </summary>
		/// <returns>Array of values.</returns>
		public async Task<object[]> GetValuesAsync()
		{
			KeyValuePair<string, object>[] Entries = await this.ToArrayAsync();
			return Array.ConvertAll(Entries, Entry => Entry.Value);
		}
	}
}
