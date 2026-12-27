using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Persistence.Attributes;
using Waher.Persistence.Filters;
using Waher.Persistence.FullTextSearch.Files;
using Waher.Persistence.FullTextSearch.Keywords;
using Waher.Persistence.FullTextSearch.Orders;
using Waher.Persistence.FullTextSearch.Tokenizers;
using Waher.Persistence.LifeCycle;
using Waher.Persistence.Serialization;
using Waher.Runtime.Cache;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Runtime.Settings;
using Waher.Runtime.Threading;
using Waher.Script.Model;

namespace Waher.Persistence.FullTextSearch
{
	/// <summary>
	/// Full-text search module, controlling the life-cycle of the full-text-search engine.
	/// </summary>
	[ModuleDependency(typeof(DatabaseModule))]
	public class FullTextSearchModule : IModule
	{
		// Locks are taken in the following order:
		//
		// reindexSynchObj: Locked while indices are being rebuilt. Only one reindexation is made at a time.
		// updateSynchObj: Locked while an index is being updated, and while indices are being cleared.
		// synchObj: Protects the information below, and the contents of indices. Reindexations only lock it for short periods of time.
		//
		// Searches only lock synchObj, and do not have to wait for the others.

		private static readonly MultiReadSingleWriteObject reindexSynchObj = new MultiReadSingleWriteObject(typeof(FullTextSearchModule), false);
		private static readonly MultiReadSingleWriteObject updateSynchObj = new MultiReadSingleWriteObject(typeof(FullTextSearchModule), false);
		private static readonly MultiReadSingleWriteObject synchObj = new MultiReadSingleWriteObject(typeof(FullTextSearchModule), false);
		private static readonly LinkedList<ReindexationEventArgs> reindexationEvents = new LinkedList<ReindexationEventArgs>();
		private static readonly Version currentVersion = typeof(FullTextSearchModule).Assembly.GetName().Version;
		private static readonly string versionKey = typeof(FullTextSearchModule).FullName;
		private static Cache<string, QueryRecord> queryCache;
		private static Dictionary<string, bool> stopWords = new Dictionary<string, bool>();
		private static IPersistentDictionary collectionInformation;
		private static Dictionary<string, CollectionInformation> collections;
		private static Dictionary<string, IPersistentDictionary> indices;
		private static Dictionary<Type, TypeInformation> types;
		private static FullTextSearchModule instance = null;
		private static Reindexation reindexation = null;
		private static int nrReindexations = 0;
		private static bool allReindexationsCompleted = true;
		private static bool raisingReindexationEvents = false;
		private static bool completeExceptWaiting = false;      // If only indices waiting to be rebuilt are incomplete.

		private const string ReferenceCollection = "FullTextSearchObjects";
		private const string FileCollection = "FullTextSearchFiles";
		private const string CounterPrefix = " C(";
		private const int DeleteSize = 25;      // Number of references to delete at a time.

		/// <summary>
		/// Full-text search module, controlling the life-cycle of the full-text-search engine.
		/// </summary>
		public FullTextSearchModule()
		{
		}

		/// <summary>
		/// Starts the module.
		/// </summary>
		public async Task Start()
		{
			collectionInformation = await Database.GetDictionary("FullTextSearchCollections");
			collections = new Dictionary<string, CollectionInformation>();
			indices = new Dictionary<string, IPersistentDictionary>();
			types = new Dictionary<Type, TypeInformation>();
			queryCache = new Cache<string, QueryRecord>(int.MaxValue, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1));

			instance = this;

			Database.ObjectInserted += this.Database_ObjectInserted;
			Database.ObjectUpdated += this.Database_ObjectUpdated;
			Database.ObjectDeleted += this.Database_ObjectDeleted;
			Database.CollectionCleared += this.Database_CollectionCleared;

			Types.OnInvalidated += this.Types_OnInvalidated;

			await this.CheckVersion();
		}

		/// <summary>
		/// Starts to reindex all collections in the background, if they were last reindexed by another major or minor version of the library,
		/// or if the last reindexation was not completed.
		///
		/// Collections are not reindexed if only the release number has changed. Changes that require existing indices to be rebuilt
		/// must therefore be released with a new major or minor version number.
		/// </summary>
		private async Task CheckVersion()
		{
			try
			{
				string PreviousVersion = await RuntimeSettings.GetAsync(versionKey, string.Empty);

				if (IsCurrentVersion(PreviousVersion))
					return;

				BeginReindexation();    // Others can see that a reindexation is underway, as soon as the module has been started.

				_ = Task.Run(() => this.ReindexInBackground(PreviousVersion));
			}
			catch (Exception ex)
			{
				Log.Exception(ex, versionKey);
			}
		}

		/// <summary>
		/// Checks if a version is the current version of the library, not considering its release number.
		/// </summary>
		/// <param name="Version">String representation of version.</param>
		/// <returns>If the major and minor version numbers are the same.</returns>
		private static bool IsCurrentVersion(string Version)
		{
			return System.Version.TryParse(Version, out Version Parsed) &&
				Parsed.Major == currentVersion.Major &&
				Parsed.Minor == currentVersion.Minor;
		}

		/// <summary>
		/// Reindexes all collections. <see cref="BeginReindexation"/> must have been called.
		/// </summary>
		/// <param name="PreviousVersion">Version of the library that last reindexed all collections.</param>
		private async Task ReindexInBackground(string PreviousVersion)
		{
			try
			{
				Log.Informational("Reindexing all full-text-search collections. This may take some time. Searches may give incomplete results until it is completed.",
					versionKey,
					new KeyValuePair<string, object>("Version", currentVersion.ToString()),
					new KeyValuePair<string, object>("PreviousVersion", PreviousVersion));

				long NrObjects = await ReindexRegistered(null);

				Log.Notice("All full-text-search collections have been reindexed.", versionKey,
					new KeyValuePair<string, object>("Version", currentVersion.ToString()),
					new KeyValuePair<string, object>("PreviousVersion", PreviousVersion),
					new KeyValuePair<string, object>("NrObjects", NrObjects));
			}
			catch (Exception ex)
			{
				if (instance == this)   // If the module has been stopped, collections are reindexed the next time it is started.
					Log.Exception(ex, versionKey);
			}
		}

		/// <summary>
		/// Stops the module.
		/// </summary>
		public async Task Stop()
		{
			Database.ObjectInserted -= this.Database_ObjectInserted;
			Database.ObjectUpdated -= this.Database_ObjectUpdated;
			Database.ObjectDeleted -= this.Database_ObjectDeleted;
			Database.CollectionCleared -= this.Database_CollectionCleared;

			Types.OnInvalidated -= this.Types_OnInvalidated;

			// TODO: Wait for current objects to be finished.

			await updateSynchObj.BeginWrite();
			await synchObj.BeginWrite();
			try
			{
				queryCache?.Dispose();
				queryCache = null;

				if (!(indices is null))
				{
					foreach (IPersistentDictionary Index in indices.Values)
						Index.Dispose();

					indices.Clear();
					indices = null;
				}

				collectionInformation?.Dispose();
				collectionInformation = null;

				collections?.Clear();
				collections = null;

				types?.Clear();
				types = null;

				reindexation = null;
				completeExceptWaiting = false;
			}
			finally
			{
				instance = null;
				await EndUpdate();
			}

			// An ongoing reindexation ends as soon as it notices that the module has been stopped. If it is waiting for something else, it will
			// end later, without changing anything.

			if (await reindexSynchObj.TryBeginWrite(2000))
				await reindexSynchObj.EndWrite();
		}

		private void Database_ObjectInserted(object Sender, ObjectEventArgs e)
		{
			if (!(e.Object is ObjectReference))     // References to indexed objects are not indexed.
				Task.Run(() => this.ObjectInserted(e));
		}

		private async Task ObjectInserted(ObjectEventArgs e)
		{
			try
			{
				Tuple<CollectionInformation, TypeInformation, GenericObject> P = await Prepare(e.Object);
				if (P is null)
					return;

				ObjectReference Ref = await CreateReference(e.Object, P);
				if (Ref is null)
					return;

				Ref.Tokens = await GetTokens(e.Object, P);
				if (Ref.Tokens.Length == 0)
					return;

				if (!await BeginUpdate())
					return;

				try
				{
					reindexation?.ObjectChangedLocked(Ref.Collection, Ref.ObjectInstanceId);

					// The object has already been added to its index, if the collection was reindexed after the object was inserted.

					if (!(await FindReference(Ref.Collection, Ref.ObjectInstanceId) is null))
						return;

					await AddObjectLocked(Ref);
				}
				finally
				{
					await EndUpdate();
				}

				queryCache?.Clear();

				await Search.RaiseObjectAddedToIndex(this, new ObjectReferenceEventArgs(Ref));
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Waits for access to update indices. If given, <see cref="EndUpdate"/> must be called when done.
		/// </summary>
		/// <returns>If access was given. Access is not given if the module has been stopped.</returns>
		private static async Task<bool> BeginUpdate()
		{
			await updateSynchObj.BeginWrite();
			await synchObj.BeginWrite();

			if (!(indices is null))
				return true;

			await EndUpdate();

			return false;
		}

		/// <summary>
		/// Ends an update of indices.
		/// </summary>
		private static async Task EndUpdate()
		{
			await synchObj.EndWrite();
			await updateSynchObj.EndWrite();
		}

		/// <summary>
		/// Creates a reference to an object, without tokens, and without adding it to an index.
		/// </summary>
		/// <param name="Object">Object</param>
		/// <param name="Preparation">Information about the object, from <see cref="Prepare"/>.</param>
		/// <returns>Reference to object, or null if the object is not to be indexed.</returns>
		private static async Task<ObjectReference> CreateReference(object Object,
			Tuple<CollectionInformation, TypeInformation, GenericObject> Preparation)
		{
			object ObjectId = await Database.TryGetObjectId(Object);
			if (ObjectId is null)
				return null;

			CollectionInformation CollectionInfo = Preparation.Item1;
			string IndexName;

			if (Preparation.Item3 is null)
				IndexName = Preparation.Item2.GetIndexCollection(Object);
			else
				IndexName = CollectionInfo.IndexCollectionName;

			if (string.IsNullOrEmpty(IndexName))
				return null;

			return new ObjectReference()
			{
				IndexCollection = IndexName,
				Collection = CollectionInfo.CollectionName,
				ObjectInstanceId = ObjectId,
				Indexed = DateTime.UtcNow
			};
		}

		/// <summary>
		/// Gets the tokens in an object.
		/// </summary>
		/// <param name="Object">Object</param>
		/// <param name="Preparation">Information about the object, from <see cref="Prepare"/>.</param>
		/// <returns>Tokens</returns>
		private static async Task<TokenCount[]> GetTokens(object Object,
			Tuple<CollectionInformation, TypeInformation, GenericObject> Preparation)
		{
			PropertyDefinition[] Properties = Preparation.Item1.Properties;
			TokenCount[] Tokens;

			if (Preparation.Item3 is null)
				Tokens = await Preparation.Item2.Tokenize(Object, Properties);
			else
				Tokens = await Tokenize(Preparation.Item3, Properties);

			return Tokens ?? Array.Empty<TokenCount>();
		}

		/// <summary>
		/// Adds an object to its index. The object must not have been added already.
		/// </summary>
		/// <param name="Ref">Reference to object.</param>
		private static async Task AddObjectLocked(ObjectReference Ref)
		{
			Ref.Index = await GetNextIndexNrLocked(Ref.IndexCollection);

			await AddTokensToIndexLocked(Ref);
			await Database.Insert(Ref);
		}

		/// <summary>
		/// Finds the reference to an indexed object.
		/// </summary>
		/// <param name="CollectionName">Name of collection containing the object.</param>
		/// <param name="ObjectId">Object ID.</param>
		/// <returns>Reference to object, or null if the object has not been indexed.</returns>
		private static Task<ObjectReference> FindReference(string CollectionName, object ObjectId)
		{
			return Database.FindFirstIgnoreRest<ObjectReference>(new FilterAnd(
				new FilterFieldEqualTo("Collection", CollectionName),
				new FilterFieldEqualTo("ObjectInstanceId", ObjectId)));
		}

		private static async Task<IPersistentDictionary> GetIndexLocked(string IndexCollection, bool CreateIfNotFound)
		{
			if (indices.TryGetValue(IndexCollection, out IPersistentDictionary Result))
				return Result;

			if (CreateIfNotFound)
			{
				Result = await Database.GetDictionary(IndexCollection);
				indices[IndexCollection] = Result;
			}

			return Result;
		}

		private static async Task AddTokensToIndexLocked(ObjectReference Ref)
		{
			DateTime TP = DateTime.UtcNow;
			IPersistentDictionary Index = await GetIndexLocked(Ref.IndexCollection, true);

			foreach (TokenCount Token in Ref.Tokens)
			{
				TokenReferences References = await GetNewestBlockLocked(Index, Ref.IndexCollection, Token.Token) ?? CreateBlock();

				await MakeRoomLocked(Index, Ref.IndexCollection, Token.Token, References, 1);
				AddReference(References, Ref, Token, TP);

				await SaveBlockLocked(Index, Ref.IndexCollection, Token.Token, References);
			}
		}

		/// <summary>
		/// Gets the newest block of references to objects containing a token. During a reindexation, it can be newer than the one in the database.
		/// </summary>
		/// <param name="Index">Index</param>
		/// <param name="IndexCollection">Name of index.</param>
		/// <param name="Token">Token</param>
		/// <returns>Newest block, or null if there are no references.</returns>
		private static async Task<TokenReferences> GetNewestBlockLocked(IPersistentDictionary Index, string IndexCollection, string Token)
		{
			if (!(reindexation is null))
			{
				TokenReferences Block = await reindexation.TryGetBlockLocked(IndexCollection, Token);
				if (!(Block is null))
					return Block;
			}

			// The database can treat tokens as equal, even if they contain different characters. If so, it returns the block, but says that the
			// token was not found. As saving a block replaces the one the database returns, such tokens must share the same blocks.

			KeyValuePair<bool, object> P = await Index.TryGetValueAsync(Token);

			return P.Value as TokenReferences;
		}

		/// <summary>
		/// Makes room for references in the newest block of a token. If there is no room, the references in it are moved to a block of their own.
		/// </summary>
		/// <param name="Index">Index</param>
		/// <param name="IndexCollection">Name of index.</param>
		/// <param name="Token">Token</param>
		/// <param name="NewestBlock">Newest block of the token. It must be saved afterwards.</param>
		/// <param name="NrReferences">Number of references to make room for.</param>
		/// <returns>If references were moved.</returns>
		private static async Task<bool> MakeRoomLocked(IPersistentDictionary Index, string IndexCollection, string Token,
			TokenReferences NewestBlock, int NrReferences)
		{
			int c = NewestBlock.ObjectReferences.Length;

			if (c == 0 || c + NrReferences <= TokenReferences.MaxReferences)
				return false;

			string Key;

			// Indices made by earlier versions can contain blocks that have not been accounted for. They must not be overwritten.

			do
			{
				NewestBlock.LastBlock++;
				Key = Token + " " + NewestBlock.LastBlock.ToString();
			}
			while (await Index.ContainsKeyAsync(Key));

			await SaveBlockLocked(Index, IndexCollection, Key, MoveReferences(NewestBlock));

			return true;
		}

		/// <summary>
		/// Saves a block of references.
		/// </summary>
		/// <param name="Index">Index</param>
		/// <param name="IndexCollection">Name of index.</param>
		/// <param name="Key">Key of the block.</param>
		/// <param name="Block">Block to save.</param>
		private static async Task SaveBlockLocked(IPersistentDictionary Index, string IndexCollection, string Key, TokenReferences Block)
		{
			try
			{
				await Index.AddAsync(Key, Block, true);
			}
			catch (ArgumentException ex)
			{
				Log.Exception(ex, IndexCollection);     // The token is too long for the database. Objects can be found using their other tokens.
			}
		}

		private static TokenReferences CreateBlock()
		{
			return new TokenReferences()
			{
				LastBlock = 0,
				ObjectReferences = Array.Empty<ulong>(),
				Counts = Array.Empty<uint>(),
				Timestamps = Array.Empty<DateTime>()
			};
		}

		/// <summary>
		/// Moves the references in the newest block of a token to a block of their own.
		/// </summary>
		/// <param name="NewestBlock">Newest block of the token. It will be empty after the call.</param>
		/// <returns>Block with the references moved.</returns>
		private static TokenReferences MoveReferences(TokenReferences NewestBlock)
		{
			TokenReferences Result = new TokenReferences()
			{
				LastBlock = 0,
				ObjectReferences = NewestBlock.ObjectReferences,
				Counts = NewestBlock.Counts,
				Timestamps = NewestBlock.Timestamps
			};

			NewestBlock.ObjectReferences = Array.Empty<ulong>();
			NewestBlock.Counts = Array.Empty<uint>();
			NewestBlock.Timestamps = Array.Empty<DateTime>();

			return Result;
		}

		/// <summary>
		/// Adds a reference to an object to the newest block of a token.
		/// </summary>
		/// <param name="NewestBlock">Newest block of the token.</param>
		/// <param name="Ref">Reference to object.</param>
		/// <param name="Token">Occurrences of the token in the object.</param>
		/// <param name="Timestamp">When the object was indexed.</param>
		private static void AddReference(TokenReferences NewestBlock, ObjectReference Ref, TokenCount Token, DateTime Timestamp)
		{
			int c = NewestBlock.ObjectReferences.Length;
			ulong[] NewReferences = new ulong[c + 1];
			uint[] NewCounts = new uint[c + 1];
			DateTime[] NewTimestamps = new DateTime[c + 1];

			Array.Copy(NewestBlock.ObjectReferences, 0, NewReferences, 0, c);
			Array.Copy(NewestBlock.Counts, 0, NewCounts, 0, c);
			Array.Copy(NewestBlock.Timestamps, 0, NewTimestamps, 0, c);

			NewReferences[c] = Ref.Index;
			NewCounts[c] = (uint)Token.DocIndex.Length;
			NewTimestamps[c] = Timestamp;

			NewestBlock.ObjectReferences = NewReferences;
			NewestBlock.Counts = NewCounts;
			NewestBlock.Timestamps = NewTimestamps;

			Token.Block = NewestBlock.LastBlock + 1;
		}

		private static async Task<ulong> GetNextIndexNrLocked(string IndexedCollection)
		{
			ulong Nr = await GetLastIndexNrLocked(IndexedCollection) + 1;
			await SetLastIndexNrLocked(IndexedCollection, Nr);
			return Nr;
		}

		private static async Task<ulong> GetLastIndexNrLocked(string IndexedCollection)
		{
			if (collectionInformation is null)
				throw new ObjectDisposedException(nameof(FullTextSearchModule));

			KeyValuePair<bool, object> P = await collectionInformation.TryGetValueAsync(CounterPrefix + IndexedCollection + ")");

			return P.Key && P.Value is ulong Nr ? Nr : 0;
		}

		private static Task SetLastIndexNrLocked(string IndexedCollection, ulong Nr)
		{
			return collectionInformation.AddAsync(CounterPrefix + IndexedCollection + ")", Nr, true);
		}

		private static Task<CollectionInformation> GetCollectionInfoLocked(string CollectionName, bool CreateIfNotExists)
		{
			return GetCollectionInfoLocked(CollectionName, CollectionName, CreateIfNotExists);
		}

		private static async Task<CollectionInformation> GetCollectionInfoLocked(
			string IndexCollectionName, string CollectionName, bool CreateIfNotExists)
		{
			if (collections is null)
			{
				if (CreateIfNotExists)
					throw new NotSupportedException("Service not initialized or shut down.");
				else
					return null;
			}

			if (collections.TryGetValue(CollectionName, out CollectionInformation Result))
				return Result;

			KeyValuePair<bool, object> P = await collectionInformation.TryGetValueAsync(CollectionName);
			if (P.Key && P.Value is CollectionInformation Result2)
			{
				collections[CollectionName] = Result2;
				return Result2;
			}

			if (!CreateIfNotExists)
				return null;

			Result = new CollectionInformation(IndexCollectionName, CollectionName, false);
			collections[CollectionName] = Result;
			await collectionInformation.AddAsync(CollectionName, Result, true);

			return Result;
		}

		/// <summary>
		/// Gets the database collections that get indexed into a given index colltion.
		/// </summary>
		/// <returns>Collection Names indexed in the full-text-search index.</returns>
		public static async Task<Dictionary<string, string[]>> GetCollectionNames()
		{
			Dictionary<string, ChunkedList<string>> ByIndex = new Dictionary<string, ChunkedList<string>>();

			await synchObj.BeginRead();
			try
			{
				object[] Values = await collectionInformation.GetValuesAsync();
					
				foreach (object Obj in Values)
				{
					if (Obj is CollectionInformation Info && 
						Info.IndexForFullTextSearch &&
						!string.IsNullOrEmpty(Info.IndexCollectionName))
					{
						if (!ByIndex.TryGetValue(Info.IndexCollectionName, out ChunkedList<string> Collections))
						{
							Collections = new ChunkedList<string>();
							ByIndex[Info.IndexCollectionName] = Collections;
						}

						Collections.Add(Info.CollectionName);
					}
				}
			}
			finally
			{
				await synchObj.EndRead();
			}

			Dictionary<string, string[]> Result = new Dictionary<string, string[]>();

			foreach (KeyValuePair<string, ChunkedList<string>> Rec in ByIndex)
				Result[Rec.Key] = Rec.Value.ToArray();

			return Result;
		}

		/// <summary>
		/// Gets the database collections that get indexed into a given index colltion.
		/// </summary>
		/// <param name="IndexCollectionName">Index Collection Name</param>
		/// <returns>Collection Names indexed in the full-text-search index
		/// defined by <paramref name="IndexCollectionName"/>.</returns>
		public static async Task<string[]> GetCollectionNames(string IndexCollectionName)
		{
			await synchObj.BeginRead();
			try
			{
				return await GetCollectionNamesLocked(IndexCollectionName);
			}
			finally
			{
				await synchObj.EndRead();
			}
		}

		/// <summary>
		/// Gets the database collections that get indexed into a given index colltion.
		/// </summary>
		/// <param name="IndexCollectionName">Index Collection Name</param>
		/// <returns>Collection Names indexed in the full-text-search index
		/// defined by <paramref name="IndexCollectionName"/>.</returns>
		private static async Task<string[]> GetCollectionNamesLocked(string IndexCollectionName)
		{
			ChunkedList<string> Result = new ChunkedList<string>();

			foreach (object Obj in await collectionInformation.GetValuesAsync())
			{
				if (Obj is CollectionInformation Info && Info.IndexForFullTextSearch)
				{
					if (Info.IndexCollectionName == IndexCollectionName)
						Result.Add(Info.CollectionName);
				}
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Defines the Full-text-search index collection name, for objects in a given collection.
		/// </summary>
		/// <param name="IndexCollection">Collection name for full-text-search index of objects in the given collection.</param>
		/// <param name="CollectionName">Collection of objects to index.</param>
		/// <returns>If the configuration was changed.</returns>
		internal static async Task<bool> SetFullTextSearchIndexCollection(string IndexCollection, string CollectionName)
		{
			await synchObj.BeginWrite();
			try
			{
				CollectionInformation Info = await GetCollectionInfoLocked(IndexCollection, CollectionName, false);
				bool Created;

				if (Info is null)
				{
					Created = true;
					Info = await GetCollectionInfoLocked(IndexCollection, CollectionName, true);
				}
				else
					Created = false;

				if (Info.IndexCollectionName != IndexCollection)
				{
					Info.IndexCollectionName = IndexCollection;
					await collectionInformation.AddAsync(Info.CollectionName, Info, true);

					return true;
				}
				else
					return Created;
			}
			finally
			{
				await synchObj.EndWrite();
			}
		}

		/// <summary>
		/// Adds properties for full-text-search indexation.
		/// </summary>
		/// <param name="CollectionName">Collection name.</param>
		/// <param name="Properties">Properties to index.</param>
		/// <returns>If new property names were found and added.</returns>
		internal static async Task<bool> AddFullTextSearch(string CollectionName, params PropertyDefinition[] Properties)
		{
			await synchObj.BeginWrite();
			try
			{
				CollectionInformation Info = await GetCollectionInfoLocked(CollectionName, true);

				if (Info.AddIndexableProperties(Properties))
				{
					await collectionInformation.AddAsync(Info.CollectionName, Info, true);
					return true;
				}
				else
					return false;
			}
			finally
			{
				await synchObj.EndWrite();
			}
		}

		/// <summary>
		/// Removes properties from full-text-search indexation.
		/// </summary>
		/// <param name="CollectionName">Collection name.</param>
		/// <param name="Properties">Properties to remove from indexation.</param>
		/// <returns>If property names were found and removed.</returns>
		internal static async Task<bool> RemoveFullTextSearch(string CollectionName, params PropertyDefinition[] Properties)
		{
			await synchObj.BeginWrite();
			try
			{
				CollectionInformation Info = await GetCollectionInfoLocked(CollectionName, true);

				if (Info.RemoveIndexableProperties(Properties))
				{
					await collectionInformation.AddAsync(Info.CollectionName, Info, true);
					return true;
				}
				else
					return false;
			}
			finally
			{
				await synchObj.EndWrite();
			}
		}

		/// <summary>
		/// Gets indexed properties for full-text-search indexation.
		/// </summary>
		/// <returns>Dictionary of indexed properties, per collection.</returns>
		internal static async Task<Dictionary<string, PropertyDefinition[]>> GetFullTextSearchIndexedProperties()
		{
			Dictionary<string, PropertyDefinition[]> Result = new Dictionary<string, PropertyDefinition[]>();

			await synchObj.BeginRead();
			try
			{
				foreach (object Obj in await collectionInformation.GetValuesAsync())
				{
					if (Obj is CollectionInformation Info && Info.IndexForFullTextSearch)
						Result[Info.CollectionName] = Info.Properties;
				}
			}
			finally
			{
				await synchObj.EndRead();
			}

			return Result;
		}

		/// <summary>
		/// Gets indexed properties for full-text-search indexation.
		/// </summary>
		/// <param name="CollectionName">Collection name.</param>
		/// <returns>Array of indexed properties.</returns>
		internal static async Task<PropertyDefinition[]> GetFullTextSearchIndexedProperties(string CollectionName)
		{
			await synchObj.BeginRead();
			try
			{
				CollectionInformation Info = await GetCollectionInfoLocked(CollectionName, false);

				if (Info is null || !Info.IndexForFullTextSearch)
					return Array.Empty<PropertyDefinition>();
				else
					return (PropertyDefinition[])Info.Properties.Clone();
			}
			finally
			{
				await synchObj.EndRead();
			}
		}

		private static async Task<Tuple<CollectionInformation, TypeInformation, GenericObject>> Prepare(object Object)
		{
			Object = await ScriptNode.WaitPossibleTask(Object);

			await synchObj.BeginWrite();
			try
			{
				if (Object is GenericObject GenObj)
					return await PrepareLocked(GenObj);
				else
					return await PrepareLocked(Object.GetType(), Object);
			}
			finally
			{
				await synchObj.EndWrite();
			}
		}

		private static async Task<Tuple<CollectionInformation, TypeInformation, GenericObject>> PrepareLocked(GenericObject GenObj)
		{
			CollectionInformation CollectionInfo = await GetCollectionInfoLocked(GenObj.CollectionName, true);

			if (CollectionInfo.IndexForFullTextSearch)
				return new Tuple<CollectionInformation, TypeInformation, GenericObject>(CollectionInfo, null, GenObj);
			else
				return null;
		}

		private static async Task<TypeInformation> GetTypeInfoLocked(Type T, object Instance)
		{
			if (types is null)
				throw new Exception("Full text search module not started, or in the process of being stopped.");

			if (types.TryGetValue(T, out TypeInformation Result))
				return Result;

			TypeInfo TI = T.GetTypeInfo();
			IEnumerable<FullTextSearchAttribute> SearchAttrs = TI.GetCustomAttributes<FullTextSearchAttribute>(true);
			CollectionNameAttribute CollectionAttr = TI.GetCustomAttribute<CollectionNameAttribute>(true);
			ITokenizer CustomTokenizer = Types.FindBest<ITokenizer, Type>(T);

			if (CollectionAttr is null)
				Result = new TypeInformation(T, TI, null, null, CustomTokenizer, null);
			else
			{
				string CollectionName = CollectionAttr.Name;
				bool DynamicIndex = false;
				string IndexName;

				if (!(SearchAttrs is null))
				{
					foreach (FullTextSearchAttribute Attribute in SearchAttrs)
					{
						if (Attribute.DynamicIndexCollection)
						{
							DynamicIndex = true;
							break;
						}
					}
				}

				if (DynamicIndex)
					IndexName = null;
				else
				{
					IndexName = CollectionName;
					foreach (FullTextSearchAttribute Attribute in SearchAttrs)
					{
						IndexName = Attribute.GetIndexCollection(Instance);
						break;
					}
				}

				CollectionInformation Info = await GetCollectionInfoLocked(IndexName, CollectionName, true);

				Result = new TypeInformation(T, TI, CollectionName, Info, CustomTokenizer, SearchAttrs);

				if (Result.HasPropertyDefinitions && Info.AddIndexableProperties(Result.Properties))
					await collectionInformation.AddAsync(CollectionName, Info, true);
				else if (!(CustomTokenizer is null) && !Info.IndexForFullTextSearch)
				{
					Info.IndexForFullTextSearch = true;
					await collectionInformation.AddAsync(CollectionName, Info, true);
				}
			}

			types[T] = Result;

			return Result;
		}

		private static async Task<Tuple<CollectionInformation, TypeInformation, GenericObject>> PrepareLocked(Type T, object Instance)
		{
			TypeInformation TypeInfo = await GetTypeInfoLocked(T, Instance);
			if (!TypeInfo.HasCollection)
				return null;

			if (!TypeInfo.CollectionInformation?.IndexForFullTextSearch ?? false)
				return null;

			return new Tuple<CollectionInformation, TypeInformation, GenericObject>(TypeInfo.CollectionInformation, TypeInfo, null);
		}

		/// <summary>
		/// Parses a search string into keyworkds.
		/// </summary>
		/// <param name="Search">Search string.</param>
		/// <param name="TreatKeywordsAsPrefixes">If keywords should be treated as
		/// prefixes. Example: "test" would match "test", "tests" and "testing" if
		/// treated as a prefix, but also "tester", "testosterone", etc.</param>
		/// <returns>Keywords</returns>
		internal static Keyword[] ParseKeywords(string Search, bool TreatKeywordsAsPrefixes)
		{
			return ParseKeywords(Search, TreatKeywordsAsPrefixes, true);
		}

		/// <summary>
		/// Parses a search string into keyworkds.
		/// </summary>
		/// <param name="Search">Search string.</param>
		/// <param name="TreatKeywordsAsPrefixes">If keywords should be treated as
		/// prefixes. Example: "test" would match "test", "tests" and "testing" if
		/// treated as a prefix, but also "tester", "testosterone", etc.</param>
		/// <param name="ParseQuotes">If quotes are to be processed.</param>
		/// <returns>Keywords</returns>
		private static Keyword[] ParseKeywords(string Search, bool TreatKeywordsAsPrefixes,
			bool ParseQuotes)
		{
			ChunkedList<Keyword> Result = new ChunkedList<Keyword>();
			StringBuilder sb = new StringBuilder();
			bool First = true;
			bool Required = false;
			bool Prohibited = false;
			string Wildcard = null;
			int Type = 0;
			Keyword Keyword;
			string Token;

			foreach (char ch in Search.ToLower().Normalize(NormalizationForm.FormD))
			{
				UnicodeCategory Category = CharUnicodeInfo.GetUnicodeCategory(ch);
				if (Category == UnicodeCategory.NonSpacingMark)
					continue;

				if (char.IsLetterOrDigit(ch))
				{
					sb.Append(ch);
					First = false;
				}
				else if (Type == 2)
				{
					if (ch == '/')
					{
						Token = sb.ToString();
						sb.Clear();
						First = true;
						Type = 0;

						Add(new RegexKeyword(Token), Result, ref Required, ref Prohibited);
					}
					else
					{
						sb.Append(ch);
						First = false;
					}
				}
				else if (Type == 3)
				{
					if (ch == '"')
					{
						Token = sb.ToString();
						sb.Clear();
						First = true;
						Type = 0;

						Add(new SequenceOfKeywords(ParseKeywords(Token, false)),
							Result, ref Required, ref Prohibited);
					}
					else
						sb.Append(ch);
				}
				else if (Type == 4)
				{
					if (ch == '\'')
					{
						Token = sb.ToString();
						sb.Clear();
						First = true;
						Type = 0;

						Add(new SequenceOfKeywords(ParseKeywords(Token, false)),
							Result, ref Required, ref Prohibited);
					}
					else
						sb.Append(ch);
				}
				else if (Type == 0 && (ch == '*' || ch == '%' || ch == '¤' || ch == '#'))
				{
					sb.Append(ch);
					Type = 1;
					Wildcard = new string(ch, 1);
				}
				else
				{
					if (!First)
					{
						Token = sb.ToString();
						sb.Clear();
						First = true;

						if (Type == 1)
						{
							Keyword = new WildcardKeyword(Token, Wildcard);
							Wildcard = null;
						}
						else if (TreatKeywordsAsPrefixes)
							Keyword = new WildcardKeyword(Token);
						else
							Keyword = new PlainKeyword(Token);

						Add(Keyword, Result, ref Required, ref Prohibited);
						Type = 0;
					}

					if (ch == '+')
					{
						Required = true;
						Prohibited = false;
					}
					else if (ch == '-')
					{
						Prohibited = true;
						Required = false;
					}
					else if (ch == '/')
						Type = 2;
					else if (ch == '"' && ParseQuotes)
						Type = 3;
					else if (ch == '\'' && ParseQuotes)
						Type = 4;
				}
			}

			if (!First)
			{
				Token = sb.ToString();
				sb.Clear();

				switch (Type)
				{
					case 0:
					default:
						if (TreatKeywordsAsPrefixes)
							Keyword = new WildcardKeyword(Token);
						else
							Keyword = new PlainKeyword(Token);
						break;

					case 1:
						Keyword = new WildcardKeyword(Token, Wildcard);
						break;

					case 2:
						Keyword = new RegexKeyword(Token);
						break;
				}

				Add(Keyword, Result, ref Required, ref Prohibited);
			}

			return Result.ToArray();
		}

		private static void Add(Keyword Keyword, ChunkedList<Keyword> Result, ref bool Required, ref bool Prohibited)
		{
			if (Required)
			{
				Keyword = new RequiredKeyword(Keyword);
				Required = false;
			}

			if (Prohibited)
			{
				Keyword = new ProhibitedKeyword(Keyword);
				Prohibited = false;
			}

			Result.Add(Keyword);
		}

		/// <summary>
		/// Performs a Full-Text-Search
		/// </summary>
		/// <param name="IndexCollection">Index collection name.</param>
		/// <param name="Offset">Index of first object matching the keywords.</param>
		/// <param name="MaxCount">Maximum number of objects to return.</param>
		/// <param name="Order">The order of objects to return.</param>
		/// <param name="PaginationStrategy">How to handle pagination.</param>
		/// <param name="Keywords">Keywords to search for.</param>
		/// <returns>Array of objects. Depending on choice of
		/// <paramref name="PaginationStrategy"/>, null items may be returned
		/// if underlying object is not compatible with <typeparamref name="T"/>.</returns>
		internal static async Task<T[]> FullTextSearch<T>(string IndexCollection,
			int Offset, int MaxCount, FullTextSearchOrder Order,
			PaginationStrategy PaginationStrategy, params Keyword[] Keywords)
			where T : class
		{
			if (MaxCount <= 0 || Keywords is null)
				return Array.Empty<T>();

			int NrKeywords = Keywords.Length;
			if (NrKeywords == 0)
				return Array.Empty<T>();

			Keywords = (Keyword[])Keywords.Clone();
			Array.Sort(Keywords, orderOfProcessing);

			StringBuilder sb = new StringBuilder();

			sb.Append(IndexCollection);
			sb.Append(' ');
			sb.Append(Order.ToString());

			foreach (Keyword Keyword in Keywords)
			{
				if (!Keyword.Ignore)
				{
					sb.Append(' ');
					sb.Append(Keyword.ToString());
				}
			}

			string Key = sb.ToString();
			MatchInformation[] FoundReferences;
			SearchProcess Process = null;

			if (queryCache.TryGetValue(Key, out QueryRecord QueryRecord))
			{
				FoundReferences = QueryRecord.FoundReferences;
				Process = QueryRecord.Process;
			}
			else
			{
				IPersistentDictionary Index;

				await synchObj.BeginRead();
				try
				{
					Index = await GetIndexLocked(IndexCollection, false);

					if (!(Index is null))
					{
						Process = new SearchProcess(Index, IndexCollection);

						foreach (Keyword Keyword in Keywords)
						{
							if (Keyword.Ignore)
								continue;

							if (!await Keyword.Process(Process))
								return Array.Empty<T>();
						}
					}
				}
				finally
				{
					await synchObj.EndRead();
				}

				if (Index is null)
				{
					await synchObj.BeginWrite();
					try
					{
						Index = await GetIndexLocked(IndexCollection, true);

						Process = new SearchProcess(Index, IndexCollection);

						foreach (Keyword Keyword in Keywords)
						{
							if (Keyword.Ignore)
								continue;

							if (!await Keyword.Process(Process))
								return Array.Empty<T>();
						}
					}
					finally
					{
						await synchObj.EndWrite();
					}
				}

				int c = Process.ReferencesByObject.Count;

				FoundReferences = new MatchInformation[c];
				Process.ReferencesByObject.Values.CopyTo(FoundReferences, 0);

				switch (Order)
				{
					case FullTextSearchOrder.Relevance:
					default:
						Array.Sort(FoundReferences, relevanceOrder);
						break;

					case FullTextSearchOrder.Occurrences:
						Array.Sort(FoundReferences, occurrencesOrder);
						break;

					case FullTextSearchOrder.Newest:
						Array.Sort(FoundReferences, newestOrder);
						break;

					case FullTextSearchOrder.Oldest:
						Array.Sort(FoundReferences, oldestOrder);
						break;
				}

				queryCache[Key] = new QueryRecord()
				{
					FoundReferences = FoundReferences,
					Process = Process
				};
			}

			ChunkedList<T> Result = new ChunkedList<T>();

			switch (PaginationStrategy)
			{
				case PaginationStrategy.PaginateOverObjectsNullIfIncompatible:
				default:
					foreach (MatchInformation ObjectReference in FoundReferences)
					{
						if (Offset > 0)
						{
							Offset--;
							continue;
						}

						ulong RefIndex = ObjectReference.ObjectReference;
						ObjectReference Ref = await Process.TryGetObjectReference(RefIndex, true);
						if (Ref is null)
							Result.Add(null);
						else
						{
							T Object = await Database.TryLoadObject<T>(Ref.Collection, Ref.ObjectInstanceId);
							if (Object is null)
								Result.Add(null);
							else
								Result.Add(Object);
						}

						MaxCount--;

						if (MaxCount <= 0)
							break;
					}
					break;

				case PaginationStrategy.PaginateOverObjectsOnlyCompatible:
					foreach (MatchInformation ObjectReference in FoundReferences)
					{
						if (Offset > 0)
						{
							Offset--;
							continue;
						}

						ulong RefIndex = ObjectReference.ObjectReference;
						ObjectReference Ref = await Process.TryGetObjectReference(RefIndex, true);
						if (Ref is null)
							continue;

						T Object = await Database.TryLoadObject<T>(Ref.Collection, Ref.ObjectInstanceId);
						if (Object is null)
							continue;

						Result.Add(Object);
						MaxCount--;

						if (MaxCount <= 0)
							break;
					}
					break;

				case PaginationStrategy.PaginationOverCompatibleOnly:
					foreach (MatchInformation ObjectReference in FoundReferences)
					{
						ulong RefIndex = ObjectReference.ObjectReference;
						ObjectReference Ref = await Process.TryGetObjectReference(RefIndex, true);

						if (Ref is null)
							continue;

						T Object = await Database.TryLoadObject<T>(Ref.Collection, Ref.ObjectInstanceId);
						if (Object is null)
							continue;

						if (Offset > 0)
						{
							Offset--;
							continue;
						}

						Result.Add(Object);
						MaxCount--;

						if (MaxCount <= 0)
							break;
					}
					break;
			}

			return Result.ToArray();
		}

		private static readonly OrderOfProcessing orderOfProcessing = new OrderOfProcessing();
		private static readonly RelevanceOrder relevanceOrder = new RelevanceOrder();
		private static readonly OccurrencesOrder occurrencesOrder = new OccurrencesOrder();
		private static readonly NewestOrder newestOrder = new NewestOrder();
		private static readonly OldestOrder oldestOrder = new OldestOrder();

		private class QueryRecord
		{
			public MatchInformation[] FoundReferences;
			public SearchProcess Process;
		}

		private void Database_ObjectDeleted(object Sender, ObjectEventArgs e)
		{
			if (!(e.Object is ObjectReference))
				Task.Run(() => this.ObjectDeleted(e));
		}

		private async Task ObjectDeleted(ObjectEventArgs e)
		{
			try
			{
				Tuple<CollectionInformation, TypeInformation, GenericObject> P = await Prepare(e.Object);
				if (P is null)
					return;

				object ObjectId = await Database.TryGetObjectId(e.Object);
				if (ObjectId is null)
					return;

				ObjectReference Ref;

				if (!await BeginUpdate())
					return;

				try
				{
					reindexation?.ObjectChangedLocked(P.Item1.CollectionName, ObjectId);

					Ref = await FindReference(P.Item1.CollectionName, ObjectId);
					if (Ref is null)
						return;

					await RemoveTokensFromIndexLocked(Ref);
					await Database.Delete(Ref);
				}
				finally
				{
					await EndUpdate();
				}

				queryCache?.Clear();

				await Search.RaiseObjectRemovedFromIndex(this, new ObjectReferenceEventArgs(Ref));
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private static async Task RemoveTokensFromIndexLocked(ObjectReference Ref)
		{
			IPersistentDictionary Index = await GetIndexLocked(Ref.IndexCollection, true);

			foreach (TokenCount Token in Ref.Tokens)
			{
				string Key = Token.Token + " " + Token.Block.ToString();
				KeyValuePair<bool, object> P = await Index.TryGetValueAsync(Key);

				if (!(P.Value is TokenReferences References))
				{
					Key = Token.Token;
					References = await GetNewestBlockLocked(Index, Ref.IndexCollection, Key);

					if (References is null)
						continue;
				}

				int i = Array.IndexOf(References.ObjectReferences, Ref.Index);
				if (i < 0)
					continue;

				int c = References.ObjectReferences.Length;

				if (c == 1 && Key != Token.Token)
				{
					await Index.RemoveAsync(Key);	// References are only added to the newest block.
					continue;
				}

				ulong[] NewReferences = new ulong[c - 1];
				uint[] NewCounts = new uint[c - 1];
				DateTime[] NewTimestamps = new DateTime[c - 1];

				if (i > 0)
				{
					Array.Copy(References.ObjectReferences, 0, NewReferences, 0, i);
					Array.Copy(References.Counts, 0, NewCounts, 0, i);
					Array.Copy(References.Timestamps, 0, NewTimestamps, 0, i);
				}

				if (i < c - 1)
				{
					Array.Copy(References.ObjectReferences, i + 1, NewReferences, i, c - i - 1);
					Array.Copy(References.Counts, i + 1, NewCounts, i, c - i - 1);
					Array.Copy(References.Timestamps, i + 1, NewTimestamps, i, c - i - 1);
				}

				References.ObjectReferences = NewReferences;
				References.Counts = NewCounts;
				References.Timestamps = NewTimestamps;

				await SaveBlockLocked(Index, Ref.IndexCollection, Key, References);
			}
		}

		private void Database_ObjectUpdated(object Sender, ObjectEventArgs e)
		{
			if (!(e.Object is ObjectReference))
				Task.Run(() => ProcessObjectUpdate(e.Object));
		}

		/// <summary>
		/// Processes an object that has been updated.
		/// </summary>
		/// <param name="Object">Updated object.</param>
		public static async Task ProcessObjectUpdate(object Object)
		{
			try
			{
				Tuple<CollectionInformation, TypeInformation, GenericObject> P = await Prepare(Object);
				if (P is null)
					return;

				object ObjectId = await Database.TryGetObjectId(Object);
				if (ObjectId is null)
					return;

				string CollectionName = P.Item1.CollectionName;
				TokenCount[] Tokens = await GetTokens(Object, P);
				ObjectReference Ref;
				bool Added = false;

				if (!await BeginUpdate())
					return;

				try
				{
					reindexation?.ObjectChangedLocked(CollectionName, ObjectId);

					// Loaded in the lock, as the index might not have been updated yet, if the object was recently updated.

					Ref = await FindReference(CollectionName, ObjectId);

					if (AreSame(Tokens, Ref?.Tokens))
						return;

					if (Ref is null)
					{
						Ref = await CreateReference(Object, P);
						if (Ref is null)
							return;

						Ref.Tokens = Tokens;
						await AddObjectLocked(Ref);

						Added = true;
					}
					else
					{
						await RemoveTokensFromIndexLocked(Ref);

						if (reindexation?.IsObsoleteLocked(Ref) ?? false)
							Ref.Index = await GetNextIndexNrLocked(Ref.IndexCollection);    // References with earlier numbers are being deleted.

						Ref.Tokens = Tokens;
						await AddTokensToIndexLocked(Ref);

						await Database.Update(Ref);
					}
				}
				finally
				{
					await EndUpdate();
				}

				queryCache?.Clear();

				if (Added)
					await Search.RaiseObjectAddedToIndex(instance, new ObjectReferenceEventArgs(Ref));
				else
					await Search.RaiseObjectUpdatedInIndex(instance, new ObjectReferenceEventArgs(Ref));
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private static bool AreSame(TokenCount[] Tokens1, TokenCount[] Tokens2)
		{
			int c = Tokens1?.Length ?? 0;
			int d = Tokens2?.Length ?? 0;

			if (c != d)
				return false;

			int i;

			for (i = 0; i < c; i++)
			{
				if (!Tokens1[i].IsSame(Tokens2[i]))
					return false;
			}

			return true;
		}

		private async Task Database_CollectionCleared(object Sender, CollectionEventArgs e)
		{
			try
			{
				if (e.Collection == ReferenceCollection)
					return;     // Cleared when all indices are being rebuilt.

				await synchObj.BeginWrite();
				try
				{
					reindexation?.CollectionClearedLocked(e.Collection);
				}
				finally
				{
					await synchObj.EndWrite();
				}

				IEnumerable<ObjectReference> ObjectsDeleted;

				do
				{
					ObjectsDeleted = await Database.FindDelete<ObjectReference>(0, DeleteSize,
						new FilterFieldEqualTo("Collection", e.Collection));

					foreach (ObjectReference Ref in ObjectsDeleted)
					{
						if (!await BeginUpdate())
							return;

						try
						{
							await RemoveTokensFromIndexLocked(Ref);
						}
						finally
						{
							await EndUpdate();
						}

						queryCache?.Clear();

						await Search.RaiseObjectRemovedFromIndex(this, new ObjectReferenceEventArgs(Ref));
					}
				}
				while (!IsEmpty(ObjectsDeleted));
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private static bool IsEmpty(IEnumerable<object> Objects)
		{
			foreach (object _ in Objects)
				return false;

			return true;
		}

		/// <summary>
		/// If a reindexation is underway, or is waiting to start.
		/// </summary>
		internal static bool ReindexationOngoing
		{
			get
			{
				lock (reindexationEvents)
				{
					return nrReindexations > 0;
				}
			}
		}

		/// <summary>
		/// Registers a reindexation. <see cref="EndReindexation"/> must be called when it has ended. Others are informed when
		/// <see cref="RaiseReindexationEvents"/> is called.
		/// </summary>
		private static void BeginReindexation()
		{
			lock (reindexationEvents)
			{
				if (++nrReindexations == 1)
				{
					allReindexationsCompleted = true;
					reindexationEvents.AddLast(new ReindexationEventArgs(true, false));
				}
			}
		}

		/// <summary>
		/// Registers the end of a reindexation. Others are informed when <see cref="RaiseReindexationEvents"/> is called.
		/// </summary>
		/// <param name="Completed">If the reindexation was completed.</param>
		private static void EndReindexation(bool Completed)
		{
			lock (reindexationEvents)
			{
				if (!Completed)
					allReindexationsCompleted = false;

				if (--nrReindexations == 0)
					reindexationEvents.AddLast(new ReindexationEventArgs(false, allReindexationsCompleted));
			}
		}

		/// <summary>
		/// Raises events that have not been raised yet, one at a time, in the order they occurred. Must not be called when anything is locked.
		/// </summary>
		private static async Task RaiseReindexationEvents()
		{
			lock (reindexationEvents)
			{
				if (raisingReindexationEvents)
					return;     // Whoever is raising events will also raise the new ones.

				raisingReindexationEvents = true;
			}

			while (true)
			{
				ReindexationEventArgs e;

				lock (reindexationEvents)
				{
					if (reindexationEvents.First is null)
					{
						raisingReindexationEvents = false;
						return;
					}

					e = reindexationEvents.First.Value;
					reindexationEvents.RemoveFirst();
				}

				await Search.RaiseReindexationOngoingChanged(instance, e);
			}
		}

		/// <summary>
		/// Reindexes the full-text-search index for a database collection.
		/// </summary>
		/// <param name="IndexCollectionName">Index Collection</param>
		/// <returns>Number of objects reindexed.</returns>
		public static Task<long> ReindexCollection(string IndexCollectionName)
		{
			if (string.IsNullOrEmpty(IndexCollectionName))
				throw new ArgumentException("Empty index.", nameof(IndexCollectionName));

			return Reindex(IndexCollectionName);
		}

		/// <summary>
		/// Reindexes all full-text-search collections available, including collections of indexed files.
		/// </summary>
		/// <returns>Number of objects reindexed.</returns>
		public static Task<long> ReindexCollections()
		{
			return Reindex(null);
		}

		private static Task<long> Reindex(string IndexCollection)
		{
			BeginReindexation();
			return ReindexRegistered(IndexCollection);
		}

		/// <summary>
		/// Rebuilds one or all indices, when reindexations already underway have ended. <see cref="BeginReindexation"/> must have been called.
		/// </summary>
		/// <param name="IndexCollection">Name of index to rebuild, or null if all indices are to be rebuilt.</param>
		/// <returns>Number of objects reindexed.</returns>
		private static async Task<long> ReindexRegistered(string IndexCollection)
		{
			bool Completed = false;

			try
			{
				await RaiseReindexationEvents();

				await reindexSynchObj.BeginWrite();
				try
				{
					Reindexation Reindexation = new Reindexation(IndexCollection);
					long NrObjects = await Reindexation.Run();

					Completed = true;

					return NrObjects;
				}
				finally
				{
					await reindexSynchObj.EndWrite();
				}
			}
			finally
			{
				EndReindexation(Completed);
				await RaiseReindexationEvents();
			}
		}

		/// <summary>
		/// Rebuilds one or all indices, while others can search for, add, update and delete objects.
		///
		/// A few objects are read at a time, and their tokens are found without locking anything. Indices are only locked for short periods of
		/// time, when objects are added to them.
		///
		/// The newest block of each token is kept in memory until many objects have been added, instead of being loaded and saved every time an
		/// object is added to it. Until it has been saved, others must use the block in memory. See <see cref="GetNewestBlockLocked"/>.
		/// </summary>
		private class Reindexation
		{
			private const int PageSize = 25;             // Number of objects to read at a time.
			private const int MaxLockTime = 250;         // Milliseconds indices are locked, before letting others through.
			private const int MaxTokensPerInsert = 5000; // Number of tokens in objects added, before saving references to the objects.
			private const int MaxReferences = 250000;    // Number of references to keep in memory, before they are saved.
			private const int MaxWords = 1000000;        // Number of words in objects to keep in memory, before they are saved.

			private readonly Dictionary<string, IndexInMemory> indices = new Dictionary<string, IndexInMemory>();
			private readonly HashSet<Tuple<string, object>> changedObjects = new HashSet<Tuple<string, object>>();
			private readonly HashSet<string> clearedCollections = new HashSet<string>();
			private readonly ChunkedList<ObjectReference> objects = new ChunkedList<ObjectReference>();
			private readonly Stopwatch lockTime = new Stopwatch();
			private readonly string indexCollection;
			private ulong lastObsoleteIndexNr = 0;
			private long nrObjects = 0;
			private long pageNr = 0;
			private int nrReferences = 0;
			private int nrWords = 0;
			private bool wasComplete = false;

			/// <summary>
			/// Rebuilds one or all indices, while others can search for, add, update and delete objects.
			/// </summary>
			/// <param name="IndexCollection">Name of index to rebuild, or null if all indices are to be rebuilt.</param>
			public Reindexation(string IndexCollection)
			{
				this.indexCollection = IndexCollection;
			}

			private class IndexInMemory
			{
				public string Name;
				public IPersistentDictionary Index;

				// Compares tokens in the same way as the database, as tokens that are treated as equal share the same blocks.

				public readonly Dictionary<string, BlockInMemory> Blocks = new Dictionary<string, BlockInMemory>(StringComparer.CurrentCulture);
			}

			private class BlockInMemory
			{
				public string Token;
				public TokenReferences References;
				public long PageNr = 0;
				public int NrExpected = 0;      // Number of objects in the page, containing the token.
			}

			/// <summary>
			/// Rebuilds the indices.
			/// </summary>
			/// <returns>Number of objects reindexed.</returns>
			public async Task<long> Run()
			{
				try
				{
					ChunkedList<string> Failed = new ChunkedList<string>();

					foreach (string CollectionName in await this.ClearIndices())
					{
						try
						{
							await this.ProcessCollection(CollectionName);
						}
						catch (Exception ex)
						{
							this.CheckStatus();

							Log.Exception(ex, CollectionName);  // Other collections can still be reindexed.
							Failed.Add(CollectionName);
						}
					}

					await this.Save();

					if (Failed.HasFirstItem)
						throw new Exception("Unable to reindex all objects in the following collections: " + string.Join(", ", Failed.ToArray()));

					await this.SetComplete();

					return this.nrObjects;
				}
				finally
				{
					await synchObj.BeginWrite();
					try
					{
						if (reindexation == this)
							reindexation = null;
					}
					finally
					{
						await synchObj.EndWrite();
					}
				}
			}

			/// <summary>
			/// Clears the indices, and deletes the references to objects in them.
			/// </summary>
			/// <returns>Names of collections that can contain objects belonging to the indices.</returns>
			private async Task<string[]> ClearIndices()
			{
				HashSet<string> Collections = new HashSet<string>();
				string[] Result = null;

				await updateSynchObj.BeginWrite();      // Updates have to wait, but searches can be made.
				try
				{
					ChunkedList<IPersistentDictionary> Indices = new ChunkedList<IPersistentDictionary>();

					await synchObj.BeginWrite();
					try
					{
						if (instance is null)
							throw new ObjectDisposedException(nameof(FullTextSearchModule));    // Module has been stopped.

						reindexation = this;

						await this.SetIncomplete();

						if (this.indexCollection is null)
						{
							foreach (string IndexName in await GetIndexNamesLocked())
								Indices.Add(await GetIndexLocked(IndexName, true));
						}
						else
						{
							Indices.Add(await GetIndexLocked(this.indexCollection, true));
							this.lastObsoleteIndexNr = await GetLastIndexNrLocked(this.indexCollection);
						}
					}
					finally
					{
						await synchObj.EndWrite();
					}

					foreach (IPersistentDictionary Index in Indices)
						await Index.ClearAsync();

					if (this.indexCollection is null)
						await Database.Clear(ReferenceCollection);
				}
				finally
				{
					await updateSynchObj.EndWrite();
				}

				queryCache?.Clear();

				if (!(this.indexCollection is null))
					await this.DeleteObsoleteReferences(Collections);

				await this.CallLocked(async () => Result = await this.GetCollectionsLocked(Collections));

				return Result;
			}

			/// <summary>
			/// Gets the names of all indices.
			/// </summary>
			/// <returns>Names of indices.</returns>
			private static async Task<IEnumerable<string>> GetIndexNamesLocked()
			{
				HashSet<string> Result = new HashSet<string>();

				foreach (object Obj in await collectionInformation.GetValuesAsync())
				{
					if (Obj is CollectionInformation Info && Info.IndexForFullTextSearch && !string.IsNullOrEmpty(Info.IndexCollectionName))
						Result.Add(Info.IndexCollectionName);
				}

				// Objects can define what index they belong to. Such indices have counters, but might not be mentioned above.

				foreach (string Key in await collectionInformation.GetKeysAsync())
				{
					if (Key.StartsWith(CounterPrefix, StringComparison.Ordinal) && Key.EndsWith(")", StringComparison.Ordinal))
					{
						string IndexName = Key.Substring(CounterPrefix.Length, Key.Length - CounterPrefix.Length - 1);

						if (!string.IsNullOrEmpty(IndexName))
							Result.Add(IndexName);
					}
				}

				return Result;
			}

			/// <summary>
			/// Deletes the references that existed when the index was cleared. As others can add objects to the index at the same time, references
			/// with higher numbers must be kept.
			/// </summary>
			/// <param name="Collections">Will receive the names of the collections containing the objects.</param>
			private async Task DeleteObsoleteReferences(HashSet<string> Collections)
			{
				IEnumerable<ObjectReference> ObjectsDeleted = null;

				do
				{
					await this.CallLocked(async () =>
					{
						ObjectsDeleted = await Database.FindDelete<ObjectReference>(0, DeleteSize, new FilterAnd(
							new FilterFieldEqualTo("IndexCollection", this.indexCollection),
							new FilterFieldLesserOrEqualTo("Index", this.lastObsoleteIndexNr)));
					});

					foreach (ObjectReference Ref in ObjectsDeleted)
					{
						Collections.Add(Ref.Collection);
						await Search.RaiseObjectRemovedFromIndex(instance, new ObjectReferenceEventArgs(Ref));
					}
				}
				while (!IsEmpty(ObjectsDeleted));
			}

			/// <summary>
			/// If a reference existed when the index it belongs to was cleared. Such references are deleted.
			/// </summary>
			/// <param name="Ref">Reference to object.</param>
			/// <returns>If the reference is obsolete.</returns>
			public bool IsObsoleteLocked(ObjectReference Ref)
			{
				return Ref.IndexCollection == this.indexCollection && Ref.Index <= this.lastObsoleteIndexNr;
			}

			/// <summary>
			/// Gets the names of collections that can contain objects belonging to the indices.
			/// </summary>
			/// <param name="Collections">Collections known to contain such objects.</param>
			/// <returns>Names of collections.</returns>
			private async Task<string[]> GetCollectionsLocked(HashSet<string> Collections)
			{
				foreach (object Obj in await collectionInformation.GetValuesAsync())
				{
					// If the name of the index is empty, objects define what index they belong to.

					if (Obj is CollectionInformation Info &&
						Info.IndexForFullTextSearch &&
						(this.indexCollection is null ||
						string.IsNullOrEmpty(Info.IndexCollectionName) ||
						Info.IndexCollectionName == this.indexCollection))
					{
						Collections.Add(Info.CollectionName);
					}
				}

				ChunkedList<string> Result = new ChunkedList<string>();

				foreach (string CollectionName in Collections)
				{
					if (CollectionName != FileCollection)
						Result.Add(CollectionName);
				}

				Result.Add(FileCollection);

				return Result.ToArray();
			}

			/// <summary>
			/// Adds the objects in a collection to their indices.
			/// </summary>
			/// <param name="CollectionName">Name of collection.</param>
			private async Task ProcessCollection(string CollectionName)
			{
				if (CollectionName == FileCollection)
				{
					await this.ProcessFiles();
					return;
				}

				await this.CallLocked(this.ForgetChangesLocked);

				IPage<object> Page = await Database.FindFirst(CollectionName, PageSize);
				IEnumerable<object> Objects = Page.Items;
				int NrRead = 0;

				while (true)
				{
					object LastObject = null;

					foreach (object Object in Objects)
					{
						LastObject = Object;
						NrRead++;
					}

					if (LastObject is null)
						return;

					await this.ProcessObjects(Objects);
					await this.CallLocked(this.ForgetChangesLocked);

					// Objects without Object IDs are not indexed, but can be stored together with objects that are. It is not possible to get the
					// page following such an object.

					if (!(Page is null) && await Database.TryGetObjectId(LastObject) is null)
						Page = null;

					if (Page is null)
						Objects = await Database.Find(CollectionName, NrRead, PageSize);
					else
					{
						Page = await Database.FindNext(Page);
						Objects = Page.Items;
					}
				}
			}

			/// <summary>
			/// Adds files to their indices. References to files are stored without type names, so the type must be provided when reading them.
			/// </summary>
			private async Task ProcessFiles()
			{
				await this.CallLocked(this.ForgetChangesLocked);

				IPage<FileReference> Page = await Database.FindFirst<FileReference>(PageSize);

				while (!IsEmpty(Page.Items))
				{
					ChunkedList<FileReference> Files = new ChunkedList<FileReference>();

					foreach (FileReference File in Page.Items)
					{
						if (this.indexCollection is null || File.IndexCollection == this.indexCollection)
							Files.Add(File);
					}

					await this.ProcessObjects(Files);
					await this.CallLocked(this.ForgetChangesLocked);

					Page = await Database.FindNext(Page);
				}
			}

			/// <summary>
			/// Adds objects to their indices.
			/// </summary>
			/// <param name="Objects">Objects</param>
			private async Task ProcessObjects(IEnumerable<object> Objects)
			{
				ChunkedList<ObjectReference> References = new ChunkedList<ObjectReference>();

				foreach (object Object in Objects)
				{
					this.CheckStatus();

					Tuple<CollectionInformation, TypeInformation, GenericObject> P = await this.TryGet(() => Prepare(Object));
					if (P is null)
						continue;

					ObjectReference Ref = await this.TryGet(() => CreateReference(Object, P));
					if (Ref is null || !await this.IsToBeAdded(Ref))
						continue;

					Ref.Tokens = await this.TryGet(() => GetTokens(Object, P));
					if (Ref.Tokens is null || Ref.Tokens.Length == 0)
						continue;

					References.Add(Ref);

					this.nrReferences += Ref.Tokens.Length;

					foreach (TokenCount Token in Ref.Tokens)
						this.nrWords += Token.DocIndex.Length;

					if (this.nrReferences >= MaxReferences || this.nrWords >= MaxWords)
					{
						await this.CallLocked(() => this.AddObjectsLocked(References));
						References.Clear();

						await this.Save();
					}
				}

				if (References.HasFirstItem)
					await this.CallLocked(() => this.AddObjectsLocked(References));
			}

			/// <summary>
			/// Tries to get something from an object. If an object cannot be processed, it does not affect other objects.
			/// </summary>
			/// <typeparam name="T">Type of result.</typeparam>
			/// <param name="Method">Method to call.</param>
			/// <returns>Result of method, or null if the object cannot be processed.</returns>
			private async Task<T> TryGet<T>(Func<Task<T>> Method)
				where T : class
			{
				try
				{
					return await Method();
				}
				catch (Exception ex)
				{
					this.CheckStatus();
					Log.Exception(ex);

					return null;
				}
			}

			/// <summary>
			/// Checks if an object is to be added to its index. Others might already have added it, or it might belong to an index that is not
			/// being rebuilt.
			/// </summary>
			/// <param name="Ref">Reference to object.</param>
			/// <returns>If the object is to be added.</returns>
			private async Task<bool> IsToBeAdded(ObjectReference Ref)
			{
				bool Add = await FindReference(Ref.Collection, Ref.ObjectInstanceId) is null;

				if (Add || this.indexCollection is null || Ref.IndexCollection == this.indexCollection)
					this.nrObjects++;

				return Add;
			}

			/// <summary>
			/// Adds objects to their indices.
			/// </summary>
			/// <param name="References">References to objects.</param>
			private async Task AddObjectsLocked(ChunkedList<ObjectReference> References)
			{
				await this.PrepareBlocksLocked(References);
				await ReserveIndexNrsLocked(References);

				ChunkedList<ObjectReference> Added = new ChunkedList<ObjectReference>();
				int NrTokens = 0;

				foreach (ObjectReference Ref in References)
				{
					if (this.IsChangedLocked(Ref))
						continue;   // Others have processed the object, after it was read.

					IndexInMemory Index = await this.GetIndexInMemoryLocked(Ref.IndexCollection);

					foreach (TokenCount Token in Ref.Tokens)
					{
						BlockInMemory Block = await this.GetBlockLocked(Index, Token.Token);

						await this.MakeRoomLocked(Index, Block, 1);
						AddReference(Block.References, Ref, Token, Ref.Indexed);
					}

					Added.Add(Ref);
					NrTokens += Ref.Tokens.Length;

					if (NrTokens >= MaxTokensPerInsert || this.lockTime.ElapsedMilliseconds >= MaxLockTime)
					{
						// References must be available to others, before they are let through.

						await this.InsertLocked(Added);
						Added.Clear();
						NrTokens = 0;

						await this.LetOthersThrough();
					}
				}

				await this.InsertLocked(Added);
			}

			/// <summary>
			/// Loads the blocks that objects will be added to, and makes room for the objects in them. This is what takes time, and others can be
			/// let through at any time while it is being done.
			/// </summary>
			/// <param name="References">References to objects.</param>
			private async Task PrepareBlocksLocked(ChunkedList<ObjectReference> References)
			{
				this.pageNr++;

				foreach (ObjectReference Ref in References)
				{
					IndexInMemory Index = await this.GetIndexInMemoryLocked(Ref.IndexCollection);

					foreach (TokenCount Token in Ref.Tokens)
					{
						BlockInMemory Block = await this.GetBlockLocked(Index, Token.Token);

						if (Block.PageNr != this.pageNr)
						{
							Block.PageNr = this.pageNr;
							Block.NrExpected = 0;
						}

						await this.MakeRoomLocked(Index, Block, ++Block.NrExpected);
						await this.LetOthersThrough();
					}
				}
			}

			/// <summary>
			/// Reserves index numbers for objects, as others can add objects to the same indices, before all objects have been added.
			/// </summary>
			/// <param name="References">References to objects.</param>
			private static async Task ReserveIndexNrsLocked(ChunkedList<ObjectReference> References)
			{
				Dictionary<string, ulong> LastIndexNrs = new Dictionary<string, ulong>();

				foreach (ObjectReference Ref in References)
				{
					if (!LastIndexNrs.TryGetValue(Ref.IndexCollection, out ulong LastIndexNr))
						LastIndexNr = await GetLastIndexNrLocked(Ref.IndexCollection);

					Ref.Index = ++LastIndexNr;
					LastIndexNrs[Ref.IndexCollection] = LastIndexNr;
				}

				foreach (KeyValuePair<string, ulong> P in LastIndexNrs)
					await SetLastIndexNrLocked(P.Key, P.Value);
			}

			private async Task InsertLocked(ChunkedList<ObjectReference> References)
			{
				if (!References.HasFirstItem)
					return;

				await Database.Insert(References.ToArray());

				foreach (ObjectReference Ref in References)
					this.objects.Add(Ref);
			}

			private async Task<IndexInMemory> GetIndexInMemoryLocked(string IndexCollection)
			{
				if (!this.indices.TryGetValue(IndexCollection, out IndexInMemory Result))
				{
					Result = new IndexInMemory()
					{
						Name = IndexCollection,
						Index = await GetIndexLocked(IndexCollection, true)
					};

					this.indices[IndexCollection] = Result;
				}

				return Result;
			}

			/// <summary>
			/// Gets the newest block of a token. It is kept in memory until <see cref="Save"/> is called.
			/// </summary>
			/// <param name="Index">Index</param>
			/// <param name="Token">Token</param>
			/// <returns>Newest block.</returns>
			private async Task<BlockInMemory> GetBlockLocked(IndexInMemory Index, string Token)
			{
				if (!Index.Blocks.TryGetValue(Token, out BlockInMemory Block) || Block.Token != Token)
				{
					Block = new BlockInMemory()
					{
						Token = Token,
						References = await GetNewestBlockLocked(Index.Index, Index.Name, Token) ?? CreateBlock()
					};

					Index.Blocks[Token] = Block;
				}

				return Block;
			}

			/// <summary>
			/// Tries to get the newest block of a token, if it is kept in memory. If it is changed, it must also be saved.
			/// </summary>
			/// <param name="IndexCollection">Name of index.</param>
			/// <param name="Token">Token</param>
			/// <returns>Newest block, or null if the one in the database is the newest.</returns>
			public async Task<TokenReferences> TryGetBlockLocked(string IndexCollection, string Token)
			{
				if (!this.indices.TryGetValue(IndexCollection, out IndexInMemory Index) ||
					!Index.Blocks.TryGetValue(Token, out BlockInMemory Block))
				{
					return null;
				}

				if (Block.Token == Token)
					return Block.References;

				// The tokens contain different characters, but share the same blocks. The block will be loaded again, using the other token.

				await this.SaveBlockLocked(Index, Block);
				Index.Blocks.Remove(Token);

				return null;
			}

			private Task SaveBlockLocked(IndexInMemory Index, BlockInMemory Block)
			{
				return FullTextSearchModule.SaveBlockLocked(Index.Index, Index.Name, Block.Token, Block.References);
			}

			private async Task MakeRoomLocked(IndexInMemory Index, BlockInMemory Block, int NrReferences)
			{
				if (await FullTextSearchModule.MakeRoomLocked(Index.Index, Index.Name, Block.Token, Block.References, NrReferences))
					await this.SaveBlockLocked(Index, Block);   // Searches would otherwise find the references in both blocks.
			}

			/// <summary>
			/// Saves the blocks that are kept in memory.
			/// </summary>
			private async Task Save()
			{
				foreach (IndexInMemory Index in this.indices.Values)
				{
					string[] Tokens = null;

					await this.CallLocked(() =>
					{
						Tokens = new string[Index.Blocks.Count];
						Index.Blocks.Keys.CopyTo(Tokens, 0);

						return Task.CompletedTask;
					});

					Array.Sort(Tokens, StringComparer.CurrentCulture);

					await this.CallLocked(() => this.SaveBlocksLocked(Index, Tokens));
				}

				queryCache?.Clear();

				foreach (ObjectReference Ref in this.objects)
					await Search.RaiseObjectAddedToIndex(instance, new ObjectReferenceEventArgs(Ref));

				this.objects.Clear();
				this.nrReferences = 0;
				this.nrWords = 0;
			}

			private async Task SaveBlocksLocked(IndexInMemory Index, string[] Tokens)
			{
				int i;

				// Tokens are saved in descending order, as the object database compares new keys with existing keys from the beginning of each
				// block. If the index is empty, the position of each key is then found immediately.

				for (i = Tokens.Length - 1; i >= 0; i--)
				{
					if (Index.Blocks.TryGetValue(Tokens[i], out BlockInMemory Block))
					{
						await this.SaveBlockLocked(Index, Block);
						Index.Blocks.Remove(Tokens[i]);

						await this.LetOthersThrough();
					}
				}
			}

			/// <summary>
			/// Registers that indices are incomplete. All indices are rebuilt the next time the module is started, unless <see cref="SetComplete"/>
			/// is called.
			/// </summary>
			private async Task SetIncomplete()
			{
				bool IsComplete = IsCurrentVersion(await RuntimeSettings.GetAsync(versionKey, string.Empty));

				this.wasComplete = IsComplete || completeExceptWaiting;
				completeExceptWaiting = false;

				if (IsComplete)
					await RuntimeSettings.SetAsync(versionKey, string.Empty);
			}

			/// <summary>
			/// Registers that indices are complete. If only one index has been rebuilt, others can still be incomplete. This also applies to
			/// indices waiting to be rebuilt, in case the module is stopped before they have been.
			/// </summary>
			private async Task SetComplete()
			{
				bool Waiting;

				await synchObj.BeginWrite();
				try
				{
					this.CheckStatus();

					if (!this.wasComplete && !(this.indexCollection is null))
						return;

					lock (reindexationEvents)
					{
						Waiting = nrReindexations > 1;
					}

					if (Waiting)
						completeExceptWaiting = true;
					else
						await RuntimeSettings.SetAsync(versionKey, currentVersion.ToString());
				}
				finally
				{
					await synchObj.EndWrite();
				}
			}

			/// <summary>
			/// Registers that others have processed an object that has been added, updated or deleted. If the object was read before that, it must
			/// not be added to its index.
			/// </summary>
			/// <param name="CollectionName">Name of collection.</param>
			/// <param name="ObjectId">Object ID</param>
			public void ObjectChangedLocked(string CollectionName, object ObjectId)
			{
				this.changedObjects.Add(new Tuple<string, object>(CollectionName, ObjectId));
			}

			/// <summary>
			/// Registers that a collection has been cleared.
			/// </summary>
			/// <param name="CollectionName">Name of collection.</param>
			public void CollectionClearedLocked(string CollectionName)
			{
				this.clearedCollections.Add(CollectionName);
			}

			private bool IsChangedLocked(ObjectReference Ref)
			{
				return this.clearedCollections.Contains(Ref.Collection) ||
					this.changedObjects.Contains(new Tuple<string, object>(Ref.Collection, Ref.ObjectInstanceId));
			}

			/// <summary>
			/// Forgets changes. Must be called before objects are read, as the objects will include the changes.
			/// </summary>
			private Task ForgetChangesLocked()
			{
				this.changedObjects.Clear();
				this.clearedCollections.Clear();

				return Task.CompletedTask;
			}

			/// <summary>
			/// Calls a method while indices are locked.
			/// </summary>
			/// <param name="Method">Method to call. If it takes time, it must call <see cref="LetOthersThrough"/> regularly.</param>
			private async Task CallLocked(Func<Task> Method)
			{
				await synchObj.BeginWrite();
				try
				{
					this.CheckStatus();
					this.lockTime.Restart();

					await Method();
				}
				finally
				{
					await synchObj.EndWrite();
				}
			}

			/// <summary>
			/// Lets others use the indices, if they have been locked for some time.
			/// </summary>
			private async Task LetOthersThrough()
			{
				if (this.lockTime.ElapsedMilliseconds < MaxLockTime)
					return;

				await synchObj.EndWrite();
				await synchObj.BeginWrite();

				this.CheckStatus();
				this.lockTime.Restart();
			}

			/// <summary>
			/// Throws an exception if the module has been stopped.
			/// </summary>
			private void CheckStatus()
			{
				if (reindexation != this)
					throw new ObjectDisposedException(nameof(FullTextSearchModule));
			}
		}

		/// <summary>
		/// Registers stop-words with the search-engine.
		/// Stop-words are ignored in searches.
		/// </summary>
		/// <param name="StopWords">Stop words.</param>
		internal static void RegisterStopWords(params string[] StopWords)
		{
			Dictionary<string, bool> NewList = new Dictionary<string, bool>();

			foreach (KeyValuePair<string, bool> P in stopWords)
				NewList[P.Key] = P.Value;

			foreach (string StopWord in StopWords)
				NewList[StopWord] = true;

			stopWords = NewList;
		}

		/// <summary>
		/// Checks if a word is a stop word.
		/// </summary>
		/// <param name="StopWord">Word to check.</param>
		/// <returns>If word is a stop word.</returns>
		internal static bool IsStopWord(string StopWord)
		{
			return stopWords.TryGetValue(StopWord, out bool b) && b;
		}

		/// <summary>
		/// Tokenizes a set of objects using available tokenizers.
		/// Tokenizers are classes with a default contructor, implementing
		/// the <see cref="ITokenizer"/> interface.
		/// </summary>
		/// <param name="Objects">Objects to tokenize.</param>
		/// <returns>Tokens</returns>
		public static async Task<TokenCount[]> Tokenize(IEnumerable<object> Objects)
		{
			TokenizationProcess Process = new TokenizationProcess();
			await Tokenize(Objects, Process);

			return Process.ToArray();
		}

		/// <summary>
		/// Tokenizes a set of objects using available tokenizers.
		/// Tokenizers are classes with a default contructor, implementing
		/// the <see cref="ITokenizer"/> interface.
		/// </summary>
		/// <param name="Objects">Objects to tokenize.</param>
		/// <param name="Process">Tokenization process.</param>
		public static async Task Tokenize(IEnumerable<object> Objects,
			TokenizationProcess Process)
		{
			foreach (object Object in Objects)
			{
				if (Object is null)
					continue;

				object Object2 = await ScriptNode.WaitPossibleTask(Object);

				Type T = Object2.GetType();
				ITokenizer Tokenizer;
				bool Found;

				lock (tokenizers)
				{
					Found = tokenizers.TryGetValue(T, out Tokenizer);
				}

				if (!Found)
				{
					Tokenizer = Types.FindBest<ITokenizer, Type>(T);

					lock (tokenizers)
					{
						tokenizers[T] = Tokenizer;
					}
				}

				if (Tokenizer is null)
				{
					Tuple<CollectionInformation, TypeInformation, GenericObject> P = await Prepare(Object2);
					if (P is null)
						continue;

					object ObjectId = await Database.TryGetObjectId(Object2);
					if (ObjectId is null)
						return;

					CollectionInformation CollectionInfo = P.Item1;
					TypeInformation TypeInfo = P.Item2;
					GenericObject GenObj = P.Item3;

					if (GenObj is null)
						await TypeInfo.Tokenize(Object2, Process, CollectionInfo.Properties);
					else
						await Tokenize(GenObj, Process, CollectionInfo.Properties);
				}
				else
					await Tokenizer.Tokenize(Object2, Process);

				Process.DocumentIndexOffset++;
			}
		}

		private static readonly Dictionary<Type, ITokenizer> tokenizers = new Dictionary<Type, ITokenizer>();

		private void Types_OnInvalidated(object Sender, EventArgs e)
		{
			lock (tokenizers)
			{
				tokenizers.Clear();
			}
		}

		/// <summary>
		/// Gets the indexable property values from an object. Property values will be returned in lower-case.
		/// </summary>
		/// <param name="Obj">Generic object.</param>
		/// <param name="Properties">Indexable properties.</param>
		/// <returns>Indexable property values found.</returns>
		internal static async Task<TokenCount[]> Tokenize(GenericObject Obj, params PropertyDefinition[] Properties)
		{
			ChunkedList<object> Values = await GetValues(Obj, Properties);

			if (!Values.HasFirstItem)
				return null;

			return await Tokenize(Values);
		}

		/// <summary>
		/// Gets the indexable property values from an object. Property values will be returned in lower-case.
		/// </summary>
		/// <param name="Obj">Generic object.</param>
		/// <param name="Process">Tokenization process.</param>
		/// <param name="Properties">Indexable properties.</param>
		/// <returns>Indexable property values found.</returns>
		internal static async Task Tokenize(GenericObject Obj, TokenizationProcess Process, params PropertyDefinition[] Properties)
		{
			ChunkedList<object> Values = await GetValues(Obj, Properties);

			if (Values.HasFirstItem)
				await Tokenize(Values, Process);
		}

		/// <summary>
		/// Gets object property values from a generic object.
		/// </summary>
		/// <param name="Obj">Generic object</param>
		/// <param name="Properties">Properties</param>
		/// <returns>Enumeration of property values.</returns>
		internal static async Task<ChunkedList<object>> GetValues(GenericObject Obj, params PropertyDefinition[] Properties)
		{
			ChunkedList<object> Values = new ChunkedList<object>();
			object Value;

			if (!(Obj is null))
			{
				foreach (PropertyDefinition Property in Properties)
				{
					Value = await Property.GetValue(Obj);
					if (!(Value is null))
						Values.Add(Value);
				}
			}

			return Values;
		}

		/// <summary>
		/// Indexes or reindexes files in a folder.
		/// </summary>
		/// <param name="IndexCollection">Name of index collection.</param>
		/// <param name="Folder">Folder name.</param>
		/// <param name="Recursive">If processing of files in subfolders should be performed.</param>
		/// <param name="ExcludeSubfolders">Any subfolders to exclude (in recursive mode).</param>
		/// <returns>Statistics about indexation process.</returns>
		internal static async Task<FolderIndexationStatistics> IndexFolder(string IndexCollection, string Folder, bool Recursive,
			params string[] ExcludeSubfolders)
		{
			if (string.IsNullOrEmpty(IndexCollection))
				throw new ArgumentException("Empty index.", nameof(IndexCollection));

			if (string.IsNullOrEmpty(Folder))
				throw new ArgumentException("Empty folder.", nameof(Folder));

			Folder = Path.GetFullPath(Folder);
			if (!Directory.Exists(Folder))
				throw new ArgumentException("Folder does not exist.", nameof(Folder));

			if (Folder[Folder.Length - 1] != Path.DirectorySeparatorChar)
				Folder += Path.DirectorySeparatorChar;

			string[] FileNames = Directory.GetFiles(Folder, "*.*", Recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
			Dictionary<CaseInsensitiveString, FileReference> References = new Dictionary<CaseInsensitiveString, FileReference>();
			FolderIndexationStatistics Result = new FolderIndexationStatistics();
			int i, c, d;

			if (!(ExcludeSubfolders is null))
			{
				ExcludeSubfolders = (string[])ExcludeSubfolders.Clone();
				c = ExcludeSubfolders.Length;

				for (i = 0; i < c; i++)
				{
					ExcludeSubfolders[i] = Path.GetFullPath(ExcludeSubfolders[i]);
					d = ExcludeSubfolders[i].Length;

					if (d == 0 || ExcludeSubfolders[i][d - 1] != Path.DirectorySeparatorChar)
						ExcludeSubfolders[i] += Path.DirectorySeparatorChar;
				}
			}

			IEnumerable<FileReference> ReferencesInDB = await Database.Find<FileReference>(
				new FilterAnd(
					new FilterFieldEqualTo("IndexCollection", IndexCollection),
					new FilterFieldLikeRegEx("FileName", Database.WildcardToRegex(Folder + "*", "*"))));

			foreach (FileReference Reference in ReferencesInDB)
				References[Reference.FileName] = Reference;

			foreach (string FileName in FileNames)
			{
				if (!(ExcludeSubfolders is null))
				{
					bool Exclude = false;

					foreach (string s in ExcludeSubfolders)
					{
						if (FileName.StartsWith(s))
						{
							Exclude = true;
							break;
						}
					}

					if (Exclude)
						continue;
				}

				if (!FileReferenceTokenizer.HasTokenizer(FileName))
					continue;

				Result.NrFiles++;

				DateTime TP = File.GetLastWriteTimeUtc(FileName);

				if (References.TryGetValue(FileName, out FileReference Ref))
				{
					References.Remove(FileName);

					if (Ref.Timestamp == TP)
						continue;

					Ref.Timestamp = TP;
					await Database.Update(Ref); // Will trigger retokenization of file.

					Result.NrUpdated++;
					Result.TotalChanges++;
				}
				else
				{
					Ref = new FileReference()
					{
						FileName = FileName,
						IndexCollection = IndexCollection,
						Timestamp = TP
					};

					await Database.Insert(Ref); // Will trigger tokenization of file.

					Result.NrAdded++;
					Result.TotalChanges++;
				}
			}

			foreach (FileReference Reference in References.Values)
			{
				await Database.Delete(Reference);   // Will trigger removal of tokens.
				Result.NrDeleted++;
				Result.TotalChanges++;
			}

			return Result;
		}

		/// <summary>
		/// Indexes or reindexes a file.
		/// </summary>
		/// <param name="IndexCollection">Name of index collection.</param>
		/// <param name="FileName">File name.</param>
		/// <returns>If index was updated.</returns>
		internal static async Task<bool> IndexFile(string IndexCollection, string FileName)
		{
			FileName = Path.GetFullPath(FileName);

			FileReference ReferenceInDB = await Database.FindFirstIgnoreRest<FileReference>(
				new FilterAnd(
					new FilterFieldEqualTo("IndexCollection", IndexCollection),
					new FilterFieldEqualTo("FileName", FileName)));

			if (!FileReferenceTokenizer.HasTokenizer(FileName))
				return false;

			if (File.Exists(FileName))
			{
				DateTime TP = File.GetLastWriteTimeUtc(FileName);

				if (ReferenceInDB is null)
				{
					ReferenceInDB = new FileReference()
					{
						FileName = FileName,
						IndexCollection = IndexCollection,
						Timestamp = TP
					};

					await Database.Insert(ReferenceInDB); // Will trigger tokenization of file.

					return true;
				}
				else
				{
					if (ReferenceInDB.Timestamp == TP)
						return false;

					ReferenceInDB.Timestamp = TP;
					await Database.Update(ReferenceInDB); // Will trigger retokenization of file.

					return true;
				}
			}
			else if (ReferenceInDB is null)
				return false;
			else
			{
				await Database.Delete(ReferenceInDB);   // Will trigger removal of tokens.
				return true;
			}
		}

	}
}
