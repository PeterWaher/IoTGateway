using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Waher.Persistence.Attributes;
using Waher.Persistence.Filters;
using Waher.Persistence.MongoDB.Serialization;
using Waher.Persistence.Processors;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[DoNotParallelize]
	public class MongoDBFeatureTests : MongoDBTestBase
	{
		[TestMethod]
		public async Task Test_01_CrudUsesAssignedIdsAcrossCollectionsAndInputForms()
		{
			Record A = Row(1);
			DefaultRecord B = new() { Name = "initial" };
			Derived C = new() { Rank = 3, Extra = "child" };
			await this.provider.Insert((IEnumerable<object>)[A, B, C]);
			Assert.AreNotEqual(Guid.Empty, A.Id);
			Assert.HasCount(12, B.Id);
			Assert.AreEqual(12, this.provider.ObjectIdByteCount);
			Assert.AreEqual("Default", await this.provider.GetCollection(typeof(DefaultRecord)));
			Assert.AreEqual(Records, await this.provider.GetCollection(A));
			ObjectId Id = (ObjectId)await this.provider.TryGetObjectId(A);
			foreach (object Key in new object[] { Id, Id.ToString(), Id.ToByteArray(), A.Id, A.Id.ToString(), A.Id.ToByteArray() })
				Assert.AreEqual(1, (await this.provider.TryLoadObject<Record>(Records, Key)).Rank);
			Assert.IsInstanceOfType<Derived>(await this.provider.TryLoadObject(Records, C.Id));
			Assert.IsNull(await this.provider.TryGetObjectId(new Record()));
			Assert.IsNull(await this.provider.TryGetObjectId(null));
			Assert.IsNull(await this.provider.TryLoadObject<Record>("Other", A.Id));
			B.Name = "updated";
			A.Rank = 2;
			await this.provider.Update(A, B);
			Assert.AreEqual("updated", (await this.provider.TryLoadObject<DefaultRecord>(B.Id)).Name);
			Assert.AreEqual(2, (await this.provider.TryLoadObject<Record>(A.Id)).Rank);
			await Assert.ThrowsExactlyAsync<Exception>(() => this.provider.Insert(A));
			await this.provider.Delete(A, B);
			Assert.IsNull(await this.provider.TryLoadObject<Record>(A.Id));
			Assert.IsNull(await this.provider.TryLoadObject<DefaultRecord>(B.Id));
			CollectionAssert.AreEqual(new[] { C.Id }, (await this.provider.Find<Record>(0, 10)).Select(X => X.Id).ToArray());
		}

		[TestMethod]
		public async Task Test_02_FiltersAliasesDefaultsAndProcessingAgree()
		{
			Record[] Rows = Enumerable.Range(0, 6).Select(I => Row(I, I % 2 == 0 ? "a" : "b")).ToArray();
			Rows[1].Detail = new() { Value = "nested" };
			Rows[1].Priority = 2;
			await this.provider.Insert(Rows);
			async Task Check(Filter F, params int[] Expected)
			{
				CollectionAssert.AreEqual(Expected, (await this.provider.Find<Record>(0, 100, F, "Rank")).Select(X => X.Rank).ToArray());
			}
			await Check(new FilterAnd(new FilterFieldGreaterOrEqualTo("Rank", 1), new FilterFieldLesserThan("Rank", 4)), 1, 2, 3);
			await Check(new FilterOr(new FilterFieldLesserOrEqualTo("Rank", 0), new FilterFieldGreaterThan("Rank", 4)), 0, 5);
			await Check(new FilterNot(new FilterFieldEqualTo("Group", "a")), 1, 3, 5);
			await Check(new FilterFieldNotEqualTo("Priority", 7), 1);
			await Check(new FilterFieldEqualTo("Priority", 7), 0, 2, 3, 4, 5);
			await Check(new FilterFieldEqualTo("Detail.Value", "nested"), 1);
			await Check(new FilterFieldEqualTo("Title", "MIXED"), 0, 1, 2, 3, 4, 5);
			await Check(new FilterFieldLikeRegEx("Group", "^b$"), 1, 3, 5);
			await Check(new FilterAnd(new FilterFieldGreaterThan("Rank", 1), new FilterCustom<Record>(X => X.Rank % 2 == 1)), 3, 5);
			Assert.IsEmpty(await this.provider.Find<Record>(0, 0));
			List<int> Seen = [];
			Assert.IsTrue(await this.provider.Process<Record>(new PredicateProcessor<Record>(X =>
			{
				Seen.Add(X.Rank);
				return true;
			}), Records, 1, 2, null, "-Rank"));
			CollectionAssert.AreEqual(new[] { 4, 3 }, Seen);
			RecordingProcessor Stop = new(true, 2);
			Assert.IsFalse(await this.provider.Process(Stop, Records, 0, 10, "Rank"));
			Assert.HasCount(2, Stop.Values);
			Assert.IsFalse(Stop.Flushed);
			RecordingProcessor Finish = new(true, 100);
			Assert.IsTrue(await this.provider.Process(Finish, Records, 0, 10, new FilterFieldEqualTo("g", "a"), "Rank"));
			Assert.HasCount(3, Finish.Values);
			Assert.IsTrue(Finish.Flushed);
		}

		private class RecordingProcessor : IProcessor<object>
		{
			private readonly bool asynchronous;
			private readonly int limit;

			public RecordingProcessor(bool Asynchronous, int Limit)
			{
				this.asynchronous = Asynchronous;
				this.limit = Limit;
			}

			public List<object> Values { get; } = [];
			public bool Flushed { get; private set; }
			public bool IsAsynchronous => this.asynchronous;
			public bool Process(object Value)
			{
				this.Values.Add(Value);
				return this.Values.Count < this.limit;
			}

			public Task<bool> ProcessAsync(object Value) => Task.FromResult(this.Process(Value));
			public bool Flush()
			{
				this.Flushed = true;
				return true;
			}

			public Task<bool> FlushAsync() => Task.FromResult(this.Flush());
		}

		[TestMethod]
		public async Task Test_03_PagesUseStoredCompoundKeysAcrossTiesAndDeletedBookmarks()
		{
			Record[] Rows = [Row(1), Row(1), Row(1), Row(2), Row(2, "b"), Row(3, "b")];
			await this.provider.Insert(Rows);
			string[] Order = ["Group", "-Rank"];
			Guid[] Expected = (await this.provider.Find<Record>(0, 20, Order)).Select(X => X.Id).ToArray();
			IPage<Record> Page = await this.provider.FindFirst<Record>(Records, 2, null, Order);
			Assert.IsTrue(Page.More);
			List<Guid> Seen = Page.Items.Select(X => X.Id).ToList();
			Record Last = Page.Items.Last();
			await this.provider.Delete(Last);
			Last.Rank = 500;
			while (Page.More)
			{
				Page = await this.provider.FindNext(Page);
				Seen.AddRange(Page.Items.Select(X => X.Id));
			}
			CollectionAssert.AreEqual(Expected, Seen);
			Assert.IsEmpty((await this.provider.FindNext(Page)).Items);
			IPage<object> Untyped = await this.provider.FindFirst(Records, 2, new FilterFieldEqualTo("g", "a"), "-Rank");
			Assert.IsTrue(Untyped.More);
			Assert.HasCount(1, (await this.provider.FindNext(Untyped)).Items);
			IPage<Record> All = await this.provider.FindFirst<Record>(10, new FilterFieldEqualTo("Group", "missing"));
			Assert.IsEmpty(All.Items);
			Assert.IsFalse(All.More);
			await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => this.provider.FindFirst<Record>(0));
		}

		[TestMethod]
		public async Task Test_04_GenericRecordsKeepCollectionIdentityAndSupportMixedBatch()
		{
			GenericObject A = new("First", "Unknown.Type", Guid.Empty, new KeyValuePair<string, object>("field", 1));
			GenericObject B = new("Second", "Unknown.Type", Guid.Empty, new KeyValuePair<string, object>("field", 2));
			await this.provider.Insert(A, B);
			Assert.AreNotEqual(Guid.Empty, A.ObjectId);
			Assert.AreEqual("First", ((GenericObject)await this.provider.TryLoadObject("First", A.ObjectId)).CollectionName);
			Assert.AreEqual(2, ((GenericObject)await this.provider.TryLoadObject("Second", B.ObjectId))["field"]);
			A["field"] = 5;
			await this.provider.Update(A);
			Assert.AreEqual(5, (await this.provider.TryLoadObject<GenericObject>("First", A.ObjectId))["field"]);
			Assert.HasCount(1, await this.provider.FindDelete("First", 0, 1, new FilterFieldEqualTo("field", 5)));
			Assert.IsNull(await this.provider.TryLoadObject("First", A.ObjectId));
			Assert.IsNotNull(await this.provider.TryLoadObject("Second", B.ObjectId));
			Assert.AreSame(B, await this.provider.Specialize(B));
		}

		[TestMethod]
		public async Task Test_05_LazyOperationsReportPersistedObjectsAndReferencesRefresh()
		{
			Record A = Row(1);
			RefRecord Ref = new() { Target = A };
			object Seen = null;
			await this.provider.InsertLazy(Ref, X => Seen = X);
			Assert.AreSame(Ref, Seen);
			Assert.AreNotEqual(Guid.Empty, A.Id);
			Assert.AreEqual(1, (await this.provider.TryLoadObject<RefRecord>(Ref.Id)).Target.Rank);
			A.Rank = 8;
			await this.provider.UpdateLazy(A, X => Seen = X);
			Assert.AreSame(A, Seen);
			Assert.AreEqual(8, (await this.provider.TryLoadObject<RefRecord>(Ref.Id)).Target.Rank);
			Record[] Batch = [Row(2), Row(3)];
			int Count = 0;
			await this.provider.InsertLazy(Batch, X => Count = X.Count());
			Assert.AreEqual(2, Count);
			await this.provider.UpdateLazy((IEnumerable<object>)Batch, X => Count += X.Count());
			Assert.AreEqual(4, Count);
			await this.provider.DeleteLazy<Record>(0, 2, new FilterFieldLesserThan("Rank", 5), ["Rank"], X => Count = X.Count());
			Assert.AreEqual(2, Count);
			await this.provider.DeleteLazy(Ref, X => Seen = X);
			Assert.AreSame(Ref, Seen);
			Assert.IsNull(await this.provider.TryLoadObject<RefRecord>(Ref.Id));
		}

		[TestMethod]
		public async Task Test_06_OrderedBatchFailurePreservesIdsForInsertedRecords()
		{
			Record Existing = Row(0);
			await this.provider.Insert(Existing);
			Record First = Row(1);
			Record Duplicate = Row(2);
			Record Last = Row(3);
			Duplicate.Id = Existing.Id;

			await Assert.ThrowsAsync<MongoBulkWriteException<BsonDocument>>(() => this.provider.Insert(First, Duplicate, Last));
			Assert.AreNotEqual(Guid.Empty, First.Id);
			Assert.AreEqual(Existing.Id, Duplicate.Id);
			Assert.AreEqual(Guid.Empty, Last.Id);
			CollectionAssert.AreEqual(new[] { 0, 1 }, (await this.provider.Find<Record>(0, 10, "Rank")).Select(Item => Item.Rank).ToArray());
			await this.provider.Insert(Last);
			Assert.AreEqual(3, (await this.provider.TryLoadObject<Record>(Last.Id)).Rank);
		}

		[TestMethod]
		public async Task Test_07_ConcurrentFindDeleteReturnsEachRecordOnce()
		{
			Record[] Items = Enumerable.Range(0, 8).Select(I => Row(I)).ToArray();
			await this.provider.Insert(Items);
			IEnumerable<Record>[] Results = await Task.WhenAll(
				this.provider.FindDelete<Record>(0, 8, "Rank"),
				this.provider.FindDelete<Record>(0, 8, "Rank"));
			CollectionAssert.AreEquivalent(Items.Select(Item => Item.Id).ToArray(),
				Results.SelectMany(Result => Result).Select(Item => Item.Id).ToArray());
			Assert.IsEmpty(await this.provider.Find<Record>(0, 10));
		}

		[TestMethod]
		public async Task Test_08_ContinuationAppliesToFindAndProcess()
		{
			await this.provider.Insert(Row(1), Row(2), Row(2), Row(4));
			Record[] Items = (await this.provider.Find<Record>(0, 10, "-Rank")).ToArray();
			Guid[] Expected = Items.Skip(2).Select(Item => Item.Id).ToArray();
			Record[] Rest = (await this.provider.Find<Record>(0, 10, null, Items[1], "-Rank")).ToArray();
			CollectionAssert.AreEqual(Expected, Rest.Select(Item => Item.Id).ToArray());
			List<Guid> Seen = [];
			Assert.IsTrue(await this.provider.Process(new PredicateProcessor<Record>(Item =>
			{
				Seen.Add(Item.Id);
				return true;
			}), Records, 0, 10, null, Items[1], "-Rank"));
			CollectionAssert.AreEqual(Expected, Seen);
			Assert.HasCount(2, await this.provider.Find<Record>(0, 10, new BsonDocument("Rank", 2)));
		}

		[TestMethod]
		public async Task Test_09_DefaultValueFiltersIncludeExplicitAndOmittedDefaults()
		{
			Record Omitted = Row(1);
			Record Explicit = Row(2);
			Record Smaller = Row(3);
			Smaller.Priority = 2;
			await this.provider.Insert(Omitted, Explicit, Smaller);
			ObjectId Id = (ObjectId)await this.provider.TryGetObjectId(Explicit);
			await this.provider.GetCollection(Records).UpdateOneAsync(new BsonDocument("_id", Id),
				new BsonDocument("$set", new BsonDocument("Priority", 7)));

			foreach (Filter Filter in new Filter[] { new FilterFieldEqualTo("Priority", 7),
				new FilterFieldGreaterThan("Priority", 4), new FilterFieldGreaterOrEqualTo("Priority", 7) })
			{
				CollectionAssert.AreEqual(new[] { 1, 2 }, (await this.provider.Find<Record>(0, 10, Filter, "Rank")).Select(Item => Item.Rank).ToArray());
			}
			Assert.HasCount(3, await this.provider.Find<Record>(0, 10, new FilterFieldLesserOrEqualTo("Priority", 7)));
			Assert.HasCount(1, await this.provider.Find<Record>(0, 10, new FilterFieldNotEqualTo("Priority", 7)));
		}

		[TestMethod]
		public async Task Test_10_NamedAndTypedOverloadsSharePagingAndDeletionSemantics()
		{
			Record[] Items = Enumerable.Range(1, 9).Select(I => Row(I)).ToArray();
			List<object> Completed = [];
			await this.provider.InsertLazy((IEnumerable<object>)Items, Values => Completed.AddRange(Values));
			CollectionAssert.AreEqual(Items, Completed.ToArray());
			Assert.AreEqual("Default", this.provider.DefaultCollectionName);
			Assert.HasCount(9, await this.provider.Find(Records, 0, 20, "Rank"));

			IPage<object> First = await this.provider.FindFirst(Records, 2, "Rank");
			Assert.IsTrue(First.More);
			Assert.AreEqual(2, ((Record)First.Items.Last()).Rank);
			Record[] Next = (await this.provider.Find(Records, 0, 2, null, Items[1], "Rank")).ToArray();
			CollectionAssert.AreEqual(new[] { 3, 4 }, Next.Select(Item => Item.Rank).ToArray());

			List<int> Ranks = [];
			PredicateProcessor<Record> Processor = new(Item =>
			{
				Ranks.Add(Item.Rank);
				return true;
			});
			Assert.IsTrue(await this.provider.Process(Processor, 0, 2, null, Items[1], "Rank"));
			CollectionAssert.AreEqual(new[] { 3, 4 }, Ranks);
			Ranks.Clear();
			Assert.IsTrue(await this.provider.Process(Processor, 0, 2, new BsonDocument("Rank", 5), "Rank"));
			CollectionAssert.AreEqual(new[] { 5 }, Ranks);

			Completed.Clear();
			await this.provider.DeleteLazy(new object[] { Items[0] }, Values => Completed.AddRange(Values));
			await this.provider.DeleteLazy((IEnumerable<object>)new[] { Items[1] }, Values => Completed.AddRange(Values));
			await this.provider.DeleteLazy<Record>(0, 1, ["Rank"], Values => Completed.AddRange(Values));
			await this.provider.DeleteLazy(Records, 0, 1, ["Rank"], Values => Completed.AddRange(Values));
			await this.provider.DeleteLazy(Records, 0, 1, new FilterFieldEqualTo("Rank", 5), ["Rank"], Values => Completed.AddRange(Values));
			CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, Completed.Cast<Record>().Select(Item => Item.Rank).ToArray());
			Assert.AreEqual(6, ((Record)(await this.provider.FindDelete(Records, 0, 1, "Rank")).Single()).Rank);
			Assert.HasCount(3, await this.provider.Find<Record>(0, 10));
		}
		[TestMethod]
		public async Task Test_11_NamedCollectionSortUsesTheStoredCaseOfEachValue()
		{
			const string Collection = "SortOrder";
			GenericObject Row(object Name, int Rank) => new(Collection, string.Empty, Guid.Empty,
				new KeyValuePair<string, object>("Name", Name), new KeyValuePair<string, object>("Rank", Rank));

			GenericObject[] Rows = [Row((CaseInsensitiveString)"Z", 4), Row((CaseInsensitiveString)"B", 2),
				Row("C", 0), Row("a", 1), Row((CaseInsensitiveString)"b", 3), Row((CaseInsensitiveString)"É", 5), Row("Ø", 6)];
			Rows[6]["Name_L"] = "independent";
			await this.provider.Insert(Rows);
			foreach (bool Descending in new bool[] { false, true })
			{
				string[] Order = Descending ? ["-Name", "-Rank"] : ["Name", "Rank"];
				IPage<object> Page = await this.provider.FindFirst(Collection, 2, Order);
				List<int> Ranks = [];
				while (true)
				{
					Ranks.AddRange(Page.Items.Cast<GenericObject>().Select(Item => (int)Item["Rank"]));
					if (!Page.More)
						break;

					Page = await this.provider.FindNext(Page);
				}

				int[] Expected = [0, 1, 2, 3, 4, 6, 5];
				if (Descending)
					Array.Reverse(Expected);
				CollectionAssert.AreEqual(Expected, Ranks.ToArray());
			}
		}
		public class PlainSortRecord
		{
			[ObjectId]
			public Guid Id;
			public string Name;
			public string Name_L;
		}

		[TestMethod]
		public async Task Test_12_NamedSortKeepsIndependentStringFields()
		{
			await this.provider.Insert(new PlainSortRecord { Name = "Z", Name_L = "z" }, new PlainSortRecord { Name = "a" });
			IEnumerable<object> Sorted = await this.provider.Find("Default", 0, 2, "Name");
			CollectionAssert.AreEqual(new[] { "Z", "a" }, Sorted.Cast<PlainSortRecord>().Select(Item => Item.Name).ToArray());
		}

		[TestMethod]
		public async Task Test_13_GuidsIdentifyObjectsRegardlessOfTypeOfObjectIdMember()
		{
			Record A = Row(1);
			RefRecord B = new();
			DefaultRecord C = new() { Name = "initial" };
			await this.provider.Insert(A, B, C);

			foreach (object Object in new object[] { A, B, C })
			{
				ObjectId Id = (ObjectId)await this.provider.TryGetObjectId(Object);
				Guid Guid = GeneratedObjectSerializerBase.ObjectIdToGuid(Id);
				string Collection = await this.provider.GetCollection(Object);

				foreach (object Key in new object[] { Id, Id.ToString(), Id.ToByteArray(), Guid, Guid.ToString(), Guid.ToByteArray() })
				{
					object Loaded = await this.provider.TryLoadObject(Collection, Key);
					Assert.AreEqual(Object.GetType(), Loaded.GetType());
					Assert.AreEqual(Id, await this.provider.TryGetObjectId(Loaded));
					Assert.AreEqual(Guid, (await this.provider.TryLoadObject<GenericObject>(Collection, Key)).ObjectId);
					Assert.HasCount(1, await this.provider.Find<GenericObject>(Collection, 0, 10, new FilterFieldEqualTo("ObjectId", Key)));
				}

				Assert.HasCount(1, await this.provider.Find<Record>(0, 10, new FilterFieldEqualTo(nameof(Record.Id), A.Id.ToString())));
			}

			C.Id = GeneratedObjectSerializerBase.ObjectIdToGuid(new ObjectId(C.Id)).ToByteArray();
			C.Name = "updated";
			await this.provider.Update(C);
			C = await this.provider.TryLoadObject<DefaultRecord>(C.Id);
			Assert.AreEqual("updated", C.Name);
			Assert.HasCount(12, C.Id);

			B.Id = GeneratedObjectSerializerBase.ObjectIdToGuid(ObjectId.Parse(B.Id)).ToString();
			await this.provider.Delete(B);
			Assert.IsEmpty(await this.provider.Find<RefRecord>(0, 10));
		}

		[TestMethod]
		public async Task Test_14_GuidsThatDoNotFitAnObjectIdAreRejected()
		{
			Guid Foreign = Guid.Parse("f38cf86a-6f14-4236-b216-d4c27305ed19");
			Record Item = Row(1);
			RefRecord Ref = new();
			await this.provider.Insert(Item, Ref);

			async Task CheckRejected(Func<Task> Operation)
			{
				ArgumentException ex = await Assert.ThrowsExactlyAsync<ArgumentException>(Operation);
				Assert.Contains(Foreign.ToString(), ex.Message);
				Assert.Contains("The last 4 bytes of the GUID are truncated, and must therefore be zero.", ex.Message);
			}

			foreach (object Key in new object[] { Foreign, Foreign.ToString(), Foreign.ToString("N"), Foreign.ToByteArray() })
			{
				await CheckRejected(() => this.provider.TryLoadObject<Record>(Key));
				await CheckRejected(() => this.provider.TryLoadObject<Record>(Records, Key));
				await CheckRejected(() => this.provider.TryLoadObject(Records, Key));
				await CheckRejected(() => this.provider.Find<Record>(0, 10, new FilterFieldEqualTo(nameof(Record.Id), Key)));
			}

			Record Changed = Row(2);
			Changed.Id = Foreign;
			await CheckRejected(() => this.provider.Update(Changed));
			await CheckRejected(() => this.provider.Delete(Changed));
			await CheckRejected(() => this.provider.Insert((IEnumerable<object>)[Changed]));
			await CheckRejected(() => this.provider.Insert((IEnumerable<object>)[new GenericObject(Records, string.Empty, Foreign)]));

			Ref.Id = Foreign.ToString();
			await CheckRejected(() => this.provider.Update(Ref));
			await CheckRejected(() => this.provider.Delete(Ref));
			await CheckRejected(() => this.provider.Insert((IEnumerable<object>)[Ref]));

			Assert.AreEqual(1, (await this.provider.Find<Record>(0, 10)).Single().Rank);
			Assert.HasCount(1, await this.provider.Find<RefRecord>(0, 10));
		}

		[TestMethod]
		public async Task Test_15_ObjectIdsCanBeRepresentedAsGuids()
		{
			MongoDBProvider GuidProvider = new(this.settings, this.databaseName, "Default", new MongoDBProviderOptions { GuidObjectIds = true });
			try
			{
				Assert.IsFalse(this.provider.GuidObjectIds);
				Assert.IsTrue(GuidProvider.GuidObjectIds);
				Assert.AreEqual(12, GuidProvider.ObjectIdByteCount);

				async Task Check(MongoDBProvider Provider, Record A, RefRecord B, DefaultRecord C)
				{
					ObjectId IdA = (ObjectId)await Provider.TryGetObjectId(A);
					ObjectId IdB = (ObjectId)await Provider.TryGetObjectId(B);
					ObjectId IdC = (ObjectId)await Provider.TryGetObjectId(C);
					Assert.AreEqual(GeneratedObjectSerializerBase.ObjectIdToGuid(IdA), A.Id);

					if (Provider.GuidObjectIds)
					{
						Assert.AreEqual(GeneratedObjectSerializerBase.ObjectIdToGuid(IdB).ToString(), B.Id);
						Assert.EndsWith("00000000", B.Id);
						Assert.HasCount(16, C.Id);
						Assert.AreEqual(GeneratedObjectSerializerBase.ObjectIdToGuid(IdC), new Guid(C.Id));
					}
					else
					{
						Assert.AreEqual(IdB.ToString(), B.Id);
						CollectionAssert.AreEqual(IdC.ToByteArray(), C.Id);
					}
				}

				foreach (MongoDBProvider Writer in new[] { this.provider, GuidProvider })
				{
					Record Target = Row(1);
					RefRecord Reference = new() { Target = Target };
					DefaultRecord Default = new() { Name = "single" };
					await Writer.Insert(Reference);
					await Writer.Insert(Default);
					await Check(Writer, Target, Reference, Default);

					Record Target2 = Row(2);
					RefRecord Reference2 = new();
					DefaultRecord Default2 = new() { Name = "batch" };
					await Writer.Insert(Target2, Reference2, Default2);
					await Check(Writer, Target2, Reference2, Default2);

					foreach (MongoDBProvider Reader in new[] { this.provider, GuidProvider })
					{
						// IDs from one provider can be used in the other.
						RefRecord Loaded = await Reader.TryLoadObject<RefRecord>(Reference.Id);
						DefaultRecord Loaded2 = await Reader.TryLoadObject<DefaultRecord>(Default.Id);
						await Check(Reader, Loaded.Target, Loaded, Loaded2);
						Assert.AreEqual(1, Loaded.Target.Rank);

						Loaded = (await Reader.Find<RefRecord>(0, 10, new FilterFieldEqualTo(nameof(RefRecord.Id), Reference2.Id))).Single();
						Loaded2 = Assert.IsInstanceOfType<DefaultRecord>(await Reader.TryLoadObject("Default", Default2.Id));
						await Check(Reader, Target2, Loaded, Loaded2);
						Assert.AreEqual("batch", Loaded2.Name);

						GenericObject Generic = await Reader.Generalize(Loaded);
						Assert.AreEqual(GeneratedObjectSerializerBase.ObjectIdToGuid((ObjectId)await Reader.TryGetObjectId(Loaded)), Generic.ObjectId);
						Loaded = Assert.IsInstanceOfType<RefRecord>(await Reader.Specialize(Generic));
						await Check(Reader, Target2, Loaded, Loaded2);

						Loaded2.Name = "updated";
						await Reader.Update(Loaded2);
						Assert.AreEqual("updated", (await Reader.TryLoadObject<DefaultRecord>(Default2.Id)).Name);
						Loaded2.Name = "batch";
						await Reader.Update(Loaded2);

						// Interface used by the MongoDB driver
						Assert.IsTrue(Reader.GetObjectSerializerEx(typeof(RefRecord)).TryGetMemberSerializationInfo(nameof(RefRecord.Id), out BsonSerializationInfo Info));
						BsonValue Stored = Info.SerializeValue(Reference.Id);
						Assert.AreEqual(await Reader.TryGetObjectId(Reference), Stored.AsObjectId);
						Assert.AreEqual((await Reader.TryLoadObject<RefRecord>(Reference.Id)).Id, Info.DeserializeValue(Stored));
					}

					await Writer.Delete(Target, Target2, Reference, Reference2, Default, Default2);
				}

				Assert.IsEmpty(await this.provider.Find<object>(Records, 0, 10, null));
				Assert.IsEmpty(await this.provider.Find<object>("Default", 0, 10, null));
			}
			finally
			{
				await GuidProvider.Stop();
				GuidProvider.Client.Dispose();
			}
		}

		public class HashRecord
		{
			[ObjectId]
			public string Id;
			public string Realm;
			public byte[] Hash;
		}

		[TestMethod]
		public async Task Test_16_ByteArraysCanBeUsedInFilters()
		{
			byte[][] Hashes = [[1, 2, 3], [1, 2, 4], [], [1, 2, 3, 0]];
			HashRecord[] Items = Hashes.Select((Hash, i) => new HashRecord() { Realm = "R" + (i % 2).ToString(), Hash = Hash }).ToArray();
			await this.provider.Insert(Items);

			async Task Check(Filter Filter, params int[] Expected)
			{
				string[] Found = (await this.provider.Find<HashRecord>(0, 10, Filter)).Select(Item => Item.Id).ToArray();
				CollectionAssert.AreEquivalent(Expected.Select(i => Items[i].Id).ToArray(), Found);
			}

			for (int i = 0; i < Hashes.Length; i++)
			{
				byte[] Hash = Hashes[i].ToArray();
				int[] Others = Enumerable.Range(0, Hashes.Length).Where(j => j != i).ToArray();
				Filter Equal = new FilterFieldEqualTo(nameof(HashRecord.Hash), Hash);
				Filter Custom = new FilterCustom<HashRecord>(_ => true);

				await Check(Equal, i);
				await Check(new FilterFieldNotEqualTo(nameof(HashRecord.Hash), Hash), Others);
				await Check(new FilterAnd(new FilterFieldEqualTo(nameof(HashRecord.Realm), "R" + (i % 2).ToString()), Equal), i);
				await Check(new FilterAnd(new FilterFieldEqualTo(nameof(HashRecord.Realm), "Other"), Equal));

				// Evaluated by the provider, not MongoDB.
				await Check(new FilterNot(new FilterAnd(Custom, Equal)), Others);
			}

			await Assert.ThrowsExactlyAsync<NotSupportedException>(() => this.provider.Find<HashRecord>(0, 10,
				new FilterFieldGreaterThan(nameof(HashRecord.Hash), Hashes[0])));
		}

		[TestMethod]
		public async Task Test_17_OperationsOnTheSameObjectAreProcessedInOrder()
		{
			Record[] Items = Enumerable.Range(0, 50).Select(_ => Row(0)).ToArray();
			Record[] Batch = Enumerable.Range(0, 50).Select(_ => Row(0)).ToArray();
			List<Task> Operations = [this.provider.Insert(Batch)];

			foreach (Record Item in Items)
				Operations.Add(this.provider.Insert(Item));

			for (int i = 1; i <= 10; i++)
			{
				foreach (Record Item in Items.Concat(Batch))
				{
					Item.Rank = i;
					Operations.Add(this.provider.Update(Item));
				}
			}

			await Task.WhenAll(Operations);

			Record[] Stored = (await this.provider.Find<Record>(0, 1000)).ToArray();
			CollectionAssert.AreEquivalent(Items.Concat(Batch).Select(Item => Item.Id).ToArray(), Stored.Select(Item => Item.Id).ToArray());
			Assert.IsTrue(Stored.All(Item => Item.Rank == 10));

			Operations.Clear();

			foreach (Record Item in Stored)
			{
				Item.Rank++;
				Operations.Add(this.provider.Update(Item));
				Operations.Add(this.provider.Delete(Item));
			}

			await Task.WhenAll(Operations);
			Assert.IsEmpty(await this.provider.Find<Record>(0, 1000));

			// Failed operations do not block following operations.
			Record Failing = Row(1);
			Task Update = this.provider.Update(Failing);
			Task Insert = this.provider.Insert(Failing);
			await Assert.ThrowsExactlyAsync<Exception>(() => Update);
			await Insert;
			Assert.AreEqual(1, (await this.provider.TryLoadObject<Record>(Failing.Id)).Rank);

			// The same object can occur more than once in a batch.
			await this.provider.Update(Failing, Failing);
			await this.provider.Delete(Failing, Failing);
			Assert.IsEmpty(await this.provider.Find<Record>(0, 1000));
		}
	}
}
