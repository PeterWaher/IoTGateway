using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MongoDB.Bson;
using MongoDB.Driver;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[DoNotParallelize]
	public class ProviderFeatureTests : MongoDBTestBase
	{
		[TestMethod]
		public async Task Test_01_DictionaryViewsRangesNullsAndConcurrentAdds()
		{
			using IPersistentDictionary Dictionary = await this.provider.GetDictionary("demo");
			CollectionAssert.AreEqual(new[] { "demo" }, await this.provider.GetDictionaries());
			Assert.IsFalse(await Dictionary.ContainsKeyAsync("missing"));
			Assert.ThrowsExactly<KeyNotFoundException>(() => { _ = Dictionary["missing"]; });
			Dictionary["c"] = 3;
			await Dictionary.AddAsync("a", null);
			await Dictionary.AddAsync("b", "old");
			Dictionary["b"] = "new";
			Assert.AreEqual("new", Dictionary["b"]);
			Assert.AreEqual(3, Dictionary.Count);
			Assert.IsTrue(Dictionary.Contains(new("a", null)));
			Assert.IsTrue(Dictionary.Values.Contains(null));
			Assert.ThrowsExactly<NotSupportedException>(() => Dictionary.Keys.Remove("a"));
			KeyValuePair<string, object>[] Range = await Dictionary.GetEntriesAsync("a", "c");
			CollectionAssert.AreEqual(new[] { "a", "b" }, Range.Select(X => X.Key).ToArray());
			Assert.HasCount(1, await Dictionary.GetEntriesAsync(null, "b"));
			Assert.HasCount(1, await Dictionary.GetEntriesAsync("c", null));
			string[] Keys = new string[5];
			object[] Values = new object[5];
			await Dictionary.CopyKeysToAsync(Keys, 1);
			await Dictionary.CopyValuesToAsync(Values, 2);
			CollectionAssert.AreEqual(new string[] { null, "a", "b", "c", null }, Keys);
			CollectionAssert.AreEqual(new object[] { null, null, null, "new", 3 }, Values);
			CollectionAssert.AreEqual(Dictionary.Keys.ToArray(), await Dictionary.GetKeysAsync());
			CollectionAssert.AreEqual(Dictionary.Values.ToArray(), await Dictionary.GetValuesAsync());
			Assert.IsFalse(Dictionary.Remove(new KeyValuePair<string, object>("b", "wrong")));
			Assert.IsTrue(Dictionary.Remove(new KeyValuePair<string, object>("b", "new")));
			Assert.IsFalse(await Dictionary.RemoveAsync("unknown"));
			int Won = 0;
			await Task.WhenAll(Enumerable.Range(0, 8).Select(async I =>
			{
				try
				{
					await Dictionary.AddAsync("race", I);
					System.Threading.Interlocked.Increment(ref Won);
				}
				catch (ArgumentException)
				{
					// Another insert already claimed the key.
				}
			}));
			Assert.AreEqual(1, Won);
			await Dictionary.ClearAsync();
			Assert.IsEmpty(Dictionary);
			CollectionAssert.AreEqual(new[] { "demo" }, await this.provider.GetDictionaries());
			Dictionary.DeleteAndDispose();
			Assert.IsEmpty(await this.provider.GetDictionaries());
		}

		[TestMethod]
		public async Task Test_02_IsolatedProvidersCanOpenExistingDictionaryDataAndIndependentQueues()
		{
			string OtherName = this.databaseName + "_child";
			MongoDBProvider Other = (MongoDBProvider)await this.provider.CreateIsolatedProvider("_child");
			try
			{
				Assert.AreNotEqual(this.provider.Id, Other.Id);
				await this.provider.GetCollection(DictionaryEntry.CollectionName).InsertOneAsync(
					new BsonDocument { { "c", "DICT_shared" }, { "k", "key" }, { "v", "legacy" } });
				using IPersistentDictionary Local = await this.provider.GetDictionary("shared");
				using IPersistentDictionary Remote = await Other.GetDictionary("shared");
				Assert.AreEqual("legacy", Local["key"]);
				Assert.IsFalse(Remote.ContainsKey("key"));
				Remote["key"] = "child";
				Assert.AreEqual("legacy", Local["key"]);
				Assert.IsNull(await Other.GetQueue("absent", true));
				IPersistedQueue A = await this.provider.GetQueue("queue", false);
				IPersistedQueue B = await Other.GetQueue("queue", false);
				Assert.IsTrue(await A.Enqueue("first"));
				Assert.IsTrue(await A.Enqueue(42, 1000));
				Assert.IsTrue(await B.Enqueue("other"));
				Assert.AreEqual("first", await A.Peek());
				Assert.AreEqual("first", await A.TryDequeue());
				Assert.AreEqual(42, await A.Dequeue());
				Assert.AreEqual("other", await B.Dequeue(1000));
				Assert.Contains("queue", await Other.GetQueues());
				Assert.AreSame(B, await Other.GetQueue("queue", true));
				Assert.IsNull(await B.Peek());
				Assert.IsNull(await A.Dequeue(15));
				Task<object> Waiting = A.Dequeue(3000);
				await A.Enqueue("wake");
				Assert.AreEqual("wake", await Waiting);
				await A.Enqueue("discard");
				await A.Clear();
				Assert.IsNull(await A.TryDequeue());
				Assert.AreEqual(0, await A.GetNrEnqueuers());
				Assert.AreEqual(0, await A.GetNrDequeuers());
				Task<object> Cancelled = A.Dequeue();
				await A.DisposeAsync();
				Assert.IsNull(await Cancelled.WaitAsync(TimeSpan.FromSeconds(2)));
				Assert.IsFalse(await A.Enqueue("disposed"));
			}
			finally
			{
				await Other.Stop();
				await Other.Client.DropDatabaseAsync(OtherName);
				Other.Client.Dispose();
			}
		}

		[TestMethod]
		public async Task Test_03_CollectionMetadataIndexDirectionsAggregationAndStatistics()
		{
			await this.provider.Start();
			await this.provider.StartBulk();
			await this.provider.Insert(Row(1), Row(2), Row(3, "b"));
			await this.provider.EndBulk();
			await this.provider.Flush();
			Assert.Contains(Records, await this.provider.GetCollections());
			Assert.IsTrue((await this.provider.GetIndices(Records)).Any(Index => Index.SequenceEqual(new[] { "g", "-Rank" })));
			await this.provider.AddIndex(Records, ["g", "Rank"]);
			await this.provider.AddIndex(Records, ["g", "Rank"]);
			Assert.AreEqual(1, (await this.provider.GetIndices(Records)).Count(Index => Index.SequenceEqual(new[] { "g", "Rank" })));
			await this.provider.RemoveIndex(Records, ["g", "-Rank"]);
			Assert.IsFalse((await this.provider.GetIndices(Records)).Any(Index => Index.SequenceEqual(new[] { "g", "-Rank" })));
			Assert.IsTrue((await this.provider.GetIndices(Records)).Any(Index => Index.SequenceEqual(new[] { "g", "Rank" })));
			await this.provider.RemoveIndex(Records, ["absent"]);
			await this.provider.AddIndex("NewCollection", ["-z"]);
			Assert.IsTrue((await this.provider.GetIndices("NewCollection")).Any(Index => Index.SequenceEqual(new[] { "-z" })));
			Assert.IsEmpty(await this.provider.GetLabels("missing"));
			Assert.IsTrue(await this.provider.IsLabel(Records, "d")); // All values are BSON null.
			Assert.IsFalse(await this.provider.IsLabel(Records, "missing"));
			string[] Labels = await this.provider.GetLabels(Records);
			Assert.Contains("_id", Labels);
			Assert.Contains("g", Labels);
			Assert.AreEqual(Labels.Distinct().Count(), Labels.Length);
			BsonDocument[] Pipeline = [new("$group", new BsonDocument { { "_id", "$g" }, { "sum", new BsonDocument("$sum", "$Rank") } }), new("$sort", new BsonDocument("_id", 1))];
			List<BsonDocument> Groups = await this.provider.Aggregate(Records, Pipeline);
			Assert.HasCount(2, Groups);
			Assert.AreEqual(3, Groups[0]["sum"].AsInt32);
			Assert.AreEqual("b", Groups[1]["_id"].AsString);
			foreach (bool IncludeData in new[] { true, false })
			{
				StringBuilder Xml = new();
				using (XmlWriter Writer = XmlWriter.Create(Xml))
					Assert.IsEmpty(await this.provider.Analyze(Writer, null, null, IncludeData));
				XDocument Report = XDocument.Parse(Xml.ToString());
				XNamespace Ns = Report.Root.Name.Namespace;
				XElement Collection = Report.Root.Elements(Ns + "File").Single(E => (string)E.Attribute("collectionName") == Records);
				Assert.AreEqual("3", (string)Collection.Attribute("count"));
				Assert.AreEqual(IncludeData ? 3 : 0, Collection.Elements(Ns + "Object").Count());
			}
			Assert.IsEmpty(await this.provider.Repair(Records));
			using (XmlWriter Writer = XmlWriter.Create(new StringBuilder()))
				Assert.IsEmpty(await this.provider.Repair(Writer, null, null, false));
			await this.provider.Clear(Records);
			Assert.IsEmpty(await this.provider.Find<Record>(0, 5));
			await this.provider.DropCollection(Records);
			Assert.DoesNotContain(Records, await this.provider.GetCollections());
			await this.provider.Insert(Row(9));
			Assert.IsTrue((await this.provider.GetIndices(Records)).Any(Index => Index.SequenceEqual(new[] { "g", "-Rank" })));
		}

		[TestMethod]
		public async Task Test_04_ExportsAndIterationsHonorSelectionAndAwaitCallbacks()
		{
			await this.provider.Insert(Row(1), Row(2), new DefaultRecord { Name = "outside" });
			Recorder Output = new();
			Assert.IsTrue(await this.provider.Export(Output, [Records]));
			Assert.AreEqual(1, Output.Objects);
			Assert.Contains("g", Output.Fields);
			Assert.Contains("-Rank", Output.IndexFields);
			CollectionAssert.AreEqual(new[] { "database", Records, "/collection", "/database" }, Output.Events);
			Output = new Recorder { StopAtProperty = true };
			Assert.IsFalse(await this.provider.Export(Output, null));
			Assert.AreEqual("/database", Output.Events.Last());
			Iteration Iteration = new();
			await this.provider.Iterate(Iteration, [Records, "Default"]);
			CollectionAssert.AreEquivalent(new[] { 1, 2 }, Iteration.Ranks);
			Assert.AreEqual(1, Iteration.Incompatible.Count);
			Assert.AreEqual(0, Iteration.Errors);
			Assert.AreEqual(2, Iteration.ClosedCollections);
			Assert.IsTrue(Iteration.Closed);
		}

		[TestMethod]
		public async Task Test_05_ReferenceCacheRespectsCapacityAndCollection()
		{
			Record Item = Row(1);
			await this.provider.Insert(Item);
			ObjectId Id = (ObjectId)await this.provider.TryGetObjectId(Item);
			BsonDocument Filter = new("_id", Id);
			BsonDocument Copy = await this.provider.GetCollection(Records).Find(Filter).SingleAsync();
			Copy["Rank"] = 2;
			await this.provider.GetCollection("Copy").InsertOneAsync(Copy);
			Assert.AreEqual(1, (await this.provider.TryLoadObject<Record>(Records, Id)).Rank);
			Assert.AreEqual(2, (await this.provider.TryLoadObject<Record>("Copy", Id)).Rank);

			MongoDBProvider Uncached = new(this.settings, this.databaseName, "Default",
				new MongoDBProviderOptions { ReferenceCacheCapacity = 0 });
			try
			{
				Assert.AreEqual(1, (await Uncached.TryLoadObject<Record>(Id)).Rank);
				await this.provider.GetCollection(Records).UpdateOneAsync(Filter, new BsonDocument("$set", new BsonDocument("Rank", 3)));
				Assert.AreEqual(3, (await Uncached.TryLoadObject<Record>(Id)).Rank);
			}
			finally
			{
				await Uncached.Stop();
				Uncached.Client.Dispose();
			}
			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new MongoDBProvider(this.settings, this.databaseName, "Default",
				new MongoDBProviderOptions { ReferenceCacheCapacity = -1 }));
			Assert.ThrowsExactly<ArgumentException>(() => new MongoDBProvider(this.settings, this.databaseName, "Default",
				new MongoDBProviderOptions { EncryptionKey = new byte[8] }));
		}


		[TestMethod]
		public async Task Test_06_SynchronousDictionaryViewsAndCopies()
		{
			using StringDictionary Dictionary = (StringDictionary)await this.provider.GetDictionary("sync");
			Assert.AreEqual("DICT_sync", Dictionary.CollectionName);
			Assert.IsFalse(Dictionary.IsReadOnly);
			Dictionary.Add("first", 1);
			Dictionary.Add(new KeyValuePair<string, object>("second", 2));
			KeyValuePair<string, object>[] Expected = [new("first", 1), new("second", 2)];
			KeyValuePair<string, object>[] Copy = new KeyValuePair<string, object>[3];
			Dictionary.CopyTo(Copy, 1);
			CollectionAssert.AreEqual(Expected, Copy.Skip(1).ToArray());
			CollectionAssert.AreEqual(Expected, Dictionary.ToArray());
			System.Collections.IEnumerator Entries = ((System.Collections.IEnumerable)Dictionary).GetEnumerator();
			foreach (KeyValuePair<string, object> Item in Expected)
			{
				Assert.IsTrue(Entries.MoveNext());
				Assert.AreEqual(Item, Entries.Current);
			}
			Assert.IsFalse(Entries.MoveNext());
			Assert.IsTrue(Dictionary.Keys.IsReadOnly);
			Assert.IsTrue(Dictionary.Values.IsReadOnly);
			Assert.ThrowsExactly<NotSupportedException>(() => Dictionary.Keys.Add("third"));
			Assert.ThrowsExactly<NotSupportedException>(() => Dictionary.Values.Add(3));
			Assert.ThrowsExactly<NotSupportedException>(() => Dictionary.Keys.Clear());
			Assert.ThrowsExactly<NotSupportedException>(() => Dictionary.Values.Clear());
			Assert.ThrowsExactly<NotSupportedException>(() => Dictionary.Values.Remove(1));
			Assert.IsTrue(Dictionary.Remove("first"));
			Assert.IsFalse(Dictionary.Remove("first"));
			Dictionary.Clear();
			Assert.AreEqual(0, Dictionary.Count);
		}


		[TestMethod]
		public async Task Test_07_QueueNamesAndContentsSurviveReopening()
		{
			IPersistedQueue Empty = await this.provider.GetQueue("empty", false);
			IPersistedQueue Full = await this.provider.GetQueue("full", false);
			await Full.Enqueue("persisted");
			await Empty.DisposeAsync();
			await Full.DisposeAsync();

			MongoDBProvider Reopened = new(this.settings, this.databaseName, "Default");
			try
			{
				CollectionAssert.AreEquivalent(new[] { "empty", "full" }, await Reopened.GetQueues());
				Assert.IsNull(await Reopened.GetQueue("missing", true));
				Empty = await Reopened.GetQueue("empty", true);
				Assert.IsNotNull(Empty);
				Assert.IsNull(await Empty.TryDequeue());
				Full = await Reopened.GetQueue("full", true);
				Assert.AreEqual("persisted", await Full.Dequeue(1000));
				await Full.DisposeAsync();
				Assert.Contains("full", await this.provider.GetQueues());
			}
			finally
			{
				await Reopened.Stop();
				Reopened.Client.Dispose();
			}
		}

		private sealed class Recorder : IDatabaseExportFilter
		{
			public List<string> Events { get; } = [];
			public List<string> Fields { get; } = [];
			public List<string> IndexFields { get; } = [];
			public int Objects;
			public bool StopAtProperty;
			public bool CanExportCollection(string Name) => Name == Records;
			public bool CanExportObject(GenericObject Object) => Object.CollectionName == Records && (int)Object["Rank"] == 2;
			public Task<bool> StartDatabase(IDatabaseProvider Provider)
			{
				this.Events.Add("database");
				return Task.FromResult(true);
			}

			public Task<bool> EndDatabase()
			{
				this.Events.Add("/database");
				return Task.FromResult(true);
			}

			public Task<bool> StartCollection(string Name)
			{
				this.Events.Add(Name);
				return Task.FromResult(true);
			}

			public Task<bool> EndCollection()
			{
				this.Events.Add("/collection");
				return Task.FromResult(true);
			}

			public Task<bool> StartIndex() => Task.FromResult(true);
			public Task<bool> EndIndex() => Task.FromResult(true);
			public Task<bool> ReportIndexField(string Name, bool Ascending)
			{
				this.IndexFields.Add(Ascending ? Name : "-" + Name);
				return Task.FromResult(true);
			}

			public Task<string> StartObject(string Id, string Type)
			{
				this.Objects++;
				return Task.FromResult(Id);
			}

			public Task<bool> EndObject() => Task.FromResult(true);
			public Task<bool> ReportProperty(string Name, object Value)
			{
				this.Fields.Add(Name);
				return Task.FromResult(!this.StopAtProperty);
			}

			public Task<bool> ReportError(string Message) => throw new AssertFailedException(Message);
			public Task<bool> ReportException(Exception Exception) => throw new AssertFailedException(Exception.Message);
		}

		private sealed class Iteration : IDatabaseIteration<Record>
		{
			public List<int> Ranks { get; } = [];
			public List<object> Incompatible { get; } = [];
			public int ClosedCollections;
			public bool Closed;
			public int Errors;
			public Task StartDatabase() => Task.CompletedTask;
			public Task EndDatabase()
			{
				this.Closed = true;
				return Task.CompletedTask;
			}

			public Task StartCollection(string Name) => Task.CompletedTask;
			public Task EndCollection()
			{
				this.ClosedCollections++;
				return Task.CompletedTask;
			}

			public Task ProcessObject(Record Item)
			{
				this.Ranks.Add(Item.Rank);
				return Task.CompletedTask;
			}

			public Task IncompatibleObject(object Id)
			{
				this.Incompatible.Add(Id);
				return Task.CompletedTask;
			}

			public async Task ReportException(Exception Error)
			{
				await Task.Yield();
				this.Errors++;
			}

		}
	}
}
