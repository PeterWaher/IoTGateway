using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Persistence.Files.Storage.PrimaryKeys;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;
using Waher.Script;

#if !LW
using Waher.Persistence.Files.Test.Classes;

namespace Waher.Persistence.Files.Test
#else
using Waher.Persistence.Files;
using Waher.Persistence.FilesLW.Test.Classes;

namespace Waher.Persistence.FilesLW.Test
#endif
{
	/// <summary>
	/// Tests operations on objects that refer to other objects. The objects referred to can be in the same collection, or in a collection
	/// that someone is writing to at the same time. An object must not be left out because of this.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesReferenceTests
	{
		private const string Folder = "DataReferences";

		/// <summary>
		/// Time limit of each operation. It is shorter than the time limit of the database.
		/// </summary>
		private const int TimeLimitMilliseconds = 5000;

		/// <summary>
		/// Number of objects that refer to other objects. They have the values 1, 2, ... An additional object has the value 0, and does not
		/// refer to any object.
		/// </summary>
		private const int NrObjects = 5;

		private FilesProvider provider;
		private ObjectBTreeFile referring;
		private ObjectBTreeFile referred;

		/// <summary>
		/// What objects refer to.
		/// </summary>
		public enum Refers
		{
			/// <summary>
			/// An object in the same collection.
			/// </summary>
			ToSame,

			/// <summary>
			/// An object in another collection.
			/// </summary>
			ToOther,

			/// <summary>
			/// An object in another collection, which refers to an object in the first collection.
			/// </summary>
			ToOtherAndBack
		}

		[TestInitialize]
		public async Task TestInitialize()
		{
			DeleteFolder();
			await this.Open(2 * TimeLimitMilliseconds);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			await this.provider.DisposeAsync();
			DeleteFolder();
		}

		private static void DeleteFolder()
		{
			if (Directory.Exists(Folder))
				Directory.Delete(Folder, true);
		}

		private async Task Open(int TimeoutMilliseconds)
		{
#if !LW
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 1024, 10000, 8192, Encoding.UTF8, TimeoutMilliseconds, false, true);
#else
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 1024, 10000, 8192, Encoding.UTF8, TimeoutMilliseconds);
#endif
			this.referring = await this.provider.GetFile("Referring");
			this.referred = await this.provider.GetFile("Referred");
		}

		private async Task Reopen(int TimeoutMilliseconds)
		{
			await this.provider.DisposeAsync();
			await this.Open(TimeoutMilliseconds);

			// Creating serializers can take several seconds. This is not part of the time limits.

			await this.provider.GetObjectSerializer(typeof(ReferringObject));
			await this.provider.GetObjectSerializer(typeof(ReferredObject));
		}

		#region Tests

		/// <summary>
		/// Searches for objects, while someone is writing to the collection of the objects they refer to.
		/// </summary>
		/// <param name="Method">How to search for objects.</param>
		/// <param name="Expected">Values of the objects expected to be found, in order.</param>
		[TestMethod]
		[DataRow("All", new int[] { 0, 1, 2, 3, 4, 5 })]
		[DataRow("Value", new int[] { 2, 3, 4, 5 })]
		[DataRow("ValueDescending", new int[] { 5, 4, 3, 2 })]
		[DataRow("ObjectId", new int[] { 3 })]
		[DataRow("Unindexed", new int[] { 2, 3, 4, 5 })]
		[DataRow("SortedUnindexed", new int[] { 5, 4, 3, 2, 1, 0 })]
		[DataRow("Custom", new int[] { 3, 4, 5 })]
		[DataRow("Or", new int[] { 2, 4 })]
		[DataRow("OffsetAndMaxCount", new int[] { 2, 3 })]
		[DataRow("ContinueAfter", new int[] { 3, 4, 5 })]
		[DataRow("Pages", new int[] { 0, 1, 2, 3, 4, 5 })]
		[DataRow("Collection", new int[] { 0, 1, 2, 3, 4, 5 })]
		[DataRow("CollectionValue", new int[] { 2, 3, 4, 5 })]
		[DataRow("CollectionContinueAfter", new int[] { 3, 4, 5 })]
		[DataRow("CollectionPages", new int[] { 0, 1, 2, 3, 4, 5 })]
		[DataRow("Process", new int[] { 2, 3, 4, 5 })]
		[DataRow("ProcessContinueAfter", new int[] { 3, 4, 5 })]
		[DataRow("ProcessCollection", new int[] { 2, 3, 4, 5 })]
		[DataRow("Iterate", new int[] { 0, 1, 2, 3, 4, 5 })]
		[DataRow("TryLoadObject", new int[] { 2 })]
		[DataRow("TryLoadObjectFromCollection", new int[] { 2 })]
		[DataRow("TryLoadGenericObjectFromCollection", new int[] { 2 })]
		[DataRow("LoadObject", new int[] { 2 })]
		[DataRow("Specialize", new int[] { 2 })]
		public async Task DBFiles_References_01_Search(string Method, int[] Expected)
		{
			await this.CreateObjects(Refers.ToOther);

			AssertObjects(Refers.ToOther, await InTime(this.Search(Method)), Expected);
			AssertObjects(Refers.ToOther, await WhileWriting(this.referred, () => this.Search(Method)), Expected);
			AssertObjects(Refers.ToOther, await InTime(this.Search(Method)), Expected);
		}

		/// <summary>
		/// Searches for objects using script, while someone is writing to the collection of the objects they refer to.
		/// </summary>
		/// <param name="Script">Script</param>
		[TestMethod]
		[DataRow("select Value, Other.Value from ReferringObject where Value>1 order by Value")]
		[DataRow("select Value, Other.Value from Referring where Value>1 order by Value")]
		[DataRow("select Value, Other.Value from ReferringObject where Other.Value>10 order by Value")]
		public async Task DBFiles_References_02_SearchByScript(string Script)
		{
			await this.CreateObjects(Refers.ToOther);

			const string Expected = "[[2,20],[3,30],[4,40],[5,50]]";

			Assert.AreEqual(Expected, WithoutSpace(await InTime(this.Evaluate(Script))));
			Assert.AreEqual(Expected, WithoutSpace(await WhileWriting(this.referred, () => this.Evaluate(Script))));
		}

		private static string WithoutSpace(object Value)
		{
			return string.Concat(Expression.ToExpressionString(Value).Where(ch => !char.IsWhiteSpace(ch)));
		}

		/// <summary>
		/// Deletes an object that refers to another object.
		/// </summary>
		/// <param name="Method">How to delete the object.</param>
		/// <param name="Refers">What the object refers to.</param>
		/// <param name="Writing">If someone is writing to the collection of the object it refers to.</param>
		[TestMethod]
		[DynamicData(nameof(ReferencesAndMethods), new object[] { new string[] { "Delete", "DeleteLazy", "ObjectId", "Value", "Unindexed", "Custom",
			"Collection", "CollectionCustom", "Lazy", "LazyCollection", "Script", "ScriptCollection", "ScriptObjectId" } })]
		public async Task DBFiles_References_03_Delete(string Method, Refers Refers, bool Writing)
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers);
			Task Delete() => this.Delete(Method, Objects[NrObjects]);

			if (Writing)
				await WhileWriting(this.referred, Delete);
			else
				await InTime(Delete());

			await this.AssertSaved(Refers, 0, 1, 2, 3, 4);
			await this.Delete(Method, Objects[NrObjects - 1]);
			await this.AssertSaved(Refers, 0, 1, 2, 3);
		}

		/// <summary>
		/// Updates an object that refers to another object.
		/// </summary>
		/// <param name="Method">How to update the object.</param>
		/// <param name="Refers">What the object refers to.</param>
		/// <param name="Writing">If someone is writing to the collection of the object it refers to.</param>
		[TestMethod]
		[DynamicData(nameof(ReferencesAndMethods), new object[] { new string[] { "Update", "UpdateMany", "UpdateLazy", "UpdateManyLazy" } })]
		public async Task DBFiles_References_04_Update(string Method, Refers Refers, bool Writing)
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers);

			Objects[2].Value = 12;
			Objects[4].Value = 14;

			Task Update() => this.Update(Method, Objects[2], Objects[4]);

			if (Writing)
				await WhileWriting(this.referred, Update);
			else
				await InTime(Update());

			await this.AssertSaved(Refers, 0, 1, 3, 5, 12, 14);

			Objects[2].Value = 2;
			Objects[4].Value = 4;
			await InTime(Update());

			await this.AssertSaved(Refers, 0, 1, 2, 3, 4, 5);
		}

		/// <summary>
		/// Requests that objects are updated and deleted at the next opportunity. The one who ends the lock performs the operations.
		/// </summary>
		/// <param name="Refers">What the objects refer to.</param>
		/// <param name="Write">If the collection is locked for writing (true), or for reading (false).</param>
		/// <param name="Writing">If someone is writing to the collection of the objects they refer to.</param>
		[TestMethod]
		[DataRow(Refers.ToSame, true, false)]
		[DataRow(Refers.ToSame, false, false)]
		[DataRow(Refers.ToOther, true, false)]
		[DataRow(Refers.ToOther, false, false)]
		[DataRow(Refers.ToOther, true, true)]
		[DataRow(Refers.ToOther, false, true)]
		[DataRow(Refers.ToOtherAndBack, true, false)]
		[DataRow(Refers.ToOtherAndBack, false, false)]
		[DataRow(Refers.ToOtherAndBack, true, true)]
		[DataRow(Refers.ToOtherAndBack, false, true)]
		public async Task DBFiles_References_05_LazyOperations(Refers Refers, bool Write, bool Writing)
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers);
			List<object> Updated = [];
			List<object> Deleted = [];

			if (Write)
				await this.referring.BeginWrite();
			else
				await this.referring.BeginRead();

			Objects[1].Value = 11;
			await InTime(this.provider.UpdateLazy(Objects[1], Updated.Add));

			Objects[2].Value = 12;
			await InTime(this.provider.UpdateLazy([Objects[2]], Updated.AddRange));

			await InTime(this.provider.DeleteLazy<ReferringObject>(0, int.MaxValue, new FilterFieldEqualTo("Value", 5), [], Deleted.AddRange));
			await InTime(this.provider.DeleteLazy("Referring", 0, int.MaxValue, HasId(4), [], Deleted.AddRange));
			await InTime(this.provider.DeleteLazy(Objects[3], Deleted.Add));

			if (Write && Writing)
				await WhileWriting(this.referred, this.referring.EndWrite);
			else if (Write)
				await InTime(this.referring.EndWrite());
			else if (Writing)
				await WhileWriting(this.referred, this.referring.EndRead);
			else
				await InTime(this.referring.EndRead());

			CollectionAssert.AreEqual(new int[] { 11, 12 }, Updated.Select(GetValue).ToArray());
			CollectionAssert.AreEqual(new int[] { 5, 4, 3 }, Deleted.Select(GetValue).ToArray());

			await this.AssertSaved(Refers, 0, 11, 12);
		}

		/// <summary>
		/// Generates indices, while someone is writing to the collection of the objects that the indexed objects refer to.
		/// </summary>
		/// <param name="Refers">What the objects refer to.</param>
		/// <param name="Writing">If someone is writing to the collection of the objects they refer to.</param>
		/// <param name="New">If the index is a new index.</param>
		[TestMethod]
		[DataRow(Refers.ToSame, false, false)]
		[DataRow(Refers.ToSame, false, true)]
		[DataRow(Refers.ToOther, true, false)]
		[DataRow(Refers.ToOther, true, true)]
		[DataRow(Refers.ToOtherAndBack, true, false)]
		[DataRow(Refers.ToOtherAndBack, true, true)]
		public async Task DBFiles_References_06_GenerateIndex(Refers Refers, bool Writing, bool New)
		{
			await this.CreateObjects(Refers);

			Task Generate() => New ? this.provider.AddIndex("Referring", ["Order"]) : this.referring.RegenerateIndices();

			if (Writing)
				await WhileWriting(this.referred, Generate);
			else
				await InTime(Generate());

			foreach (IndexBTreeFile Index in this.referring.Indices)
				Assert.AreEqual((ulong)(NrObjects + 1), await Index.CountAsync);

			await this.AssertSaved(Refers, 0, 1, 2, 3, 4, 5);

			AssertObjects(Refers, await InTime(this.provider.Find<ReferringObject>(0, int.MaxValue, new FilterFieldLesserThan("Order", 98), "Order")),
				5, 4, 3);
		}

		/// <summary>
		/// Gets objects from a dictionary, while someone is writing to the collection of the objects they refer to.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_References_07_Dictionary()
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers.ToOther);

			using IPersistentDictionary Dictionary = await this.provider.GetDictionary("References");

			for (int i = 1; i <= NrObjects; i++)
				await Dictionary.AddAsync("Key" + i, new ReferringObject() { Value = i, Other = Objects[i].Other });

			KeyValuePair<bool, object> P = await WhileWriting(this.referred, () => Dictionary.TryGetValueAsync("Key2"));
			Assert.IsTrue(P.Key);
			AssertObjects(Refers.ToOther, [P.Value], 2);

			AssertObjects(Refers.ToOther, await WhileWriting(this.referred, Dictionary.GetValuesAsync), 1, 2, 3, 4, 5);

			Assert.IsTrue(await WhileWriting(this.referred, () => Dictionary.RemoveAsync("Key2")));
			AssertObjects(Refers.ToOther, await InTime(Dictionary.GetValuesAsync()), 1, 3, 4, 5);
		}

		/// <summary>
		/// Deletes an object that another object refers to, just before it is loaded by a search. The one ending the lock must not be disturbed.
		/// The object that refers to the deleted object can no longer be loaded.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_References_08_ReferencedObjectDeleted()
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers.ToOther);

			await this.referred.BeginWrite();

			Task Delete = this.provider.Delete(Objects[2].Other);       // First in line.
			Task<IEnumerable<ReferringObject>> Search = this.Search("All");
			Task Update = this.provider.Update(Objects[3]);
			Task LoadOther = this.provider.TryLoadObject<ReferringObject>(Objects[4].ObjectId);
			Task LoadDeleted = this.provider.TryLoadObject<ReferringObject>(Objects[2].ObjectId);

			await Task.WhenAny(Task.WhenAll(Search, Update, LoadOther, LoadDeleted), Task.Delay(200));
			await InTime(this.referred.EndWrite());
			await InTime(Delete);

			AssertObjects(Refers.ToOther, await InTime(Search), 0, 1, 3, 4, 5);
			await InTime(Update);
			await InTime(LoadOther);
			await Assert.ThrowsAsync<KeyNotFoundException>(() => InTime(LoadDeleted));
		}

		/// <summary>
		/// Drops the collection of the objects that are referred to, while a search waits for access to it.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_References_09_ReferencedCollectionDropped()
		{
			await this.CreateObjects(Refers.ToOther);

			await this.referred.BeginWrite();

			Task Drop = this.provider.DropCollection("Referred");       // First in line.
			Task<IEnumerable<ReferringObject>> Search = this.Search("All");

			await Task.WhenAny(Search, Task.Delay(200));
			await InTime(this.referred.EndWrite());
			await InTime(Drop);

			AssertObjects(Refers.ToOther, await InTime(Search), 0);
		}

		/// <summary>
		/// Performs operations, while someone is writing to the collection of the objects that are referred to. The one writing also needs access
		/// to the first collection, to be able to complete. They must not wait for each other.
		/// </summary>
		/// <param name="Method">Operation</param>
		/// <param name="Expected">Values of the objects expected to be left.</param>
		[TestMethod]
		[DataRow("Find", new int[] { 0, 1, 2, 3, 4, 5, 100 })]
		[DataRow("TryLoadObject", new int[] { 0, 1, 2, 3, 4, 5, 100 })]
		[DataRow("Update", new int[] { 0, 1, 2, 3, 4, 15, 100 })]
		[DataRow("UpdateMany", new int[] { 0, 1, 2, 3, 14, 15, 100 })]
		[DataRow("FindDelete", new int[] { 0, 1, 2, 3, 4, 100 })]
		[DataRow("FindDeleteCollection", new int[] { 0, 1, 2, 3, 4, 100 })]
		[DataRow("Delete", new int[] { 0, 1, 2, 3, 4, 100 })]
		public async Task DBFiles_References_10_WriterNeedsSameCollection(string Method, int[] Expected)
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers.ToOther);

			bool Saved = await this.WhileSavingBothCollections(async () =>
			{
				switch (Method)
				{
					case "Find":
						AssertObjects(Refers.ToOther, (await this.Search("All")).Where(Object => Object.Value != 100), 0, 1, 2, 3, 4, 5);
						break;

					case "TryLoadObject":
						AssertObjects(Refers.ToOther, await this.Search("TryLoadObject"), 2);
						break;

					case "Update":
						Objects[5].Value = 15;
						await this.provider.Update(Objects[5]);
						break;

					case "UpdateMany":
						Objects[4].Value = 14;
						Objects[5].Value = 15;
						await this.provider.Update(Objects[4], Objects[5]);
						break;

					case "FindDelete":
						AssertObjects(Refers.ToOther, await this.provider.FindDelete<ReferringObject>(0, int.MaxValue,
							new FilterFieldEqualTo("Value", 5)), 5);
						break;

					case "FindDeleteCollection":
						AssertObjects(Refers.ToOther, await this.provider.FindDelete("Referring", 0, int.MaxValue,
							new FilterFieldEqualTo("Value", 5)), 5);
						break;

					case "Delete":
						await this.provider.Delete(Objects[5]);
						break;

					default:
						Assert.Fail("Unknown operation: " + Method);
						break;
				}
			});

			Assert.IsTrue(Saved);
			await this.AssertSaved(Refers.ToOther, Expected);
		}

		/// <summary>
		/// Same as <see cref="DBFiles_References_10_WriterNeedsSameCollection"/>, for operations that cannot start over, since they call the
		/// caller for each object. When the time is up, the operation or the one writing ends with an error, depending on who started to wait
		/// first. The operation must not leave objects out, without an error.
		/// </summary>
		/// <param name="Method">Operation</param>
		[TestMethod]
		[DataRow("Process")]
		[DataRow("ProcessCollection")]
		[DataRow("Iterate")]
		public async Task DBFiles_References_11_WriterNeedsSameCollection_Process(string Method)
		{
			await this.CreateObjects(Refers.ToOther);
			await this.Reopen(1000);

			bool Saved = await this.WhileSavingBothCollections(async () =>
			{
				try
				{
					AssertObjects(Refers.ToOther, (await this.Search(Method)).Where(Object => Object.Value != 100), 0, 1, 2, 3, 4, 5);
				}
				catch (TimeoutException)
				{
					// The time was up.
				}
			});

			await this.AssertSaved(Refers.ToOther, Saved ? [0, 1, 2, 3, 4, 5, 100] : [0, 1, 2, 3, 4, 5]);
		}

		/// <summary>
		/// Performs many operations at the same time, on two collections that refer to each other.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_References_12_ParallelOperations()
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers.ToOtherAndBack);
			int[] All = [.. Enumerable.Range(0, NrObjects + 1)];

			await InTime(Task.WhenAll(Enumerable.Range(0, 8).Select(i => Task.Run(async () =>
			{
				for (int j = 0; j < 30; j++)
				{
					switch ((i + j) % 5)
					{
						case 0:
							await this.provider.Update(Objects[1 + j % NrObjects]);
							break;

						case 1:
							await this.provider.Update(Objects[1 + j % NrObjects].Other);
							break;

						case 2:
							AssertObjects(Refers.ToOtherAndBack, await this.Search("All"), All);
							break;

						case 3:
							IEnumerable<ReferredObject> Found = await this.provider.Find<ReferredObject>(0, int.MaxValue, "Value");
							CollectionAssert.AreEqual(new int[] { 10, 20, 30, 40, 50 }, Found.Select(Object => Object.Value).ToArray());
							break;

						case 4:
							AssertObjects(Refers.ToOtherAndBack, await this.Search("Process"), 2, 3, 4, 5);
							break;
					}
				}
			}))), 6 * TimeLimitMilliseconds);

			await this.AssertSaved(Refers.ToOtherAndBack, All);
		}

		/// <summary>
		/// Searches for many objects, while others write to the collection of the objects they refer to, all the time.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_References_13_AlwaysWriting()
		{
			const int Count = 500;
			ReferringObject[] Objects = [.. Enumerable.Range(1, Count).Select(i => new ReferringObject()
			{
				Value = i,
				Other = new ReferredObject() { Value = 10 * i }
			})];

			await this.provider.Insert(Objects);

			int NrWrites = 0;
			bool Done = false;
			Task[] Writers = [.. Enumerable.Range(0, 4).Select(i => Task.Run(async () =>
			{
				while (!Volatile.Read(ref Done))
				{
					await this.provider.Update(Objects[i].Other);
					Interlocked.Increment(ref NrWrites);
				}
			}))];

			try
			{
				for (int i = 0; i < 5; i++)
				{
					int NrWritesBefore = NrWrites;
					AssertObjects(Refers.ToOther, await InTime(this.Search("All")), [.. Enumerable.Range(1, Count)]);
					AssertObjects(Refers.ToOther, await InTime(this.Search("Process")), [.. Enumerable.Range(2, Count - 1)]);

					Task Writing = Task.Run(async () =>
					{
						while (NrWrites == NrWritesBefore)
							await Task.Delay(1);
					});

					await InTime(Writing);      // Others must get access as well.
				}
			}
			finally
			{
				Volatile.Write(ref Done, true);
				await InTime(Task.WhenAll(Writers));
			}
		}

		/// <summary>
		/// Updates several objects. One of them gets a new object to refer to, which is saved at the same time. This requires access to the
		/// collection that someone was writing to, when the objects were to be updated.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_References_14_UpdateAndInsert()
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers.ToOther);

			for (int i = 1; i <= NrObjects; i++)
			{
				Objects[i].Value = 10 + i;
				Objects[i].Other = new ReferredObject() { Value = 10 * (10 + i) };
			}

			await WhileWriting(this.referred, () => this.provider.Update(Objects));

			await this.AssertSaved(Refers.ToOther, 0, 11, 12, 13, 14, 15);
			Assert.HasCount(2 * NrObjects, (await this.provider.Find<ReferredObject>(0, int.MaxValue)).ToArray());
		}

		/// <summary>
		/// Performs operations, while someone is writing to the collection of the objects that are referred to, for a longer time than operations
		/// wait. They must end with an error. They must not leave objects out.
		/// </summary>
		/// <param name="Method">Operation</param>
		[TestMethod]
		[DataRow("All")]
		[DataRow("Value")]
		[DataRow("ObjectId")]
		[DataRow("SortedUnindexed")]
		[DataRow("Collection")]
		[DataRow("TryLoadObject")]
		[DataRow("LoadObject")]
		[DataRow("Process")]
		[DataRow("Iterate")]
		[DataRow("Update")]
		[DataRow("UpdateMany")]
		[DataRow("FindDelete")]
		[DataRow("FindDeleteCollection")]
		[DataRow("RegenerateIndices")]
		[DataRow("AddIndex")]
		public async Task DBFiles_References_15_Timeout(string Method)
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers.ToOther);

			await this.Reopen(500);

			Task Operation() => Method switch
			{
				"Update" => this.provider.Update(Objects[2]),
				"UpdateMany" => this.provider.Update(Objects[2], Objects[3]),
				"FindDelete" => this.provider.FindDelete<ReferringObject>(0, int.MaxValue, HasId(2)),
				"FindDeleteCollection" => this.provider.FindDelete("Referring", 0, int.MaxValue, new FilterFieldGreaterThan("Value", 2)),
				"RegenerateIndices" => this.referring.RegenerateIndices(),
				"AddIndex" => this.provider.AddIndex("Referring", ["Order"]),
				_ => this.Search(Method)
			};

			await this.referred.BeginWrite();
			try
			{
				await Assert.ThrowsAsync<TimeoutException>(() => InTime(Operation()));
			}
			finally
			{
				await InTime(this.referred.EndWrite());
			}

			if (Method == "RegenerateIndices")
				await InTime(this.referring.RegenerateIndices());

			await this.AssertSaved(Refers.ToOther, 0, 1, 2, 3, 4, 5);

			AssertObjects(Refers.ToOther, await InTime(this.provider.Find<ReferringObject>(0, int.MaxValue, new FilterFieldLesserThan("Order", 98), "Order")),
				5, 4, 3);
		}

		/// <summary>
		/// Repairs a collection of objects that refer to other objects. No object may be lost, not even one that refers to an object that does not
		/// exist.
		/// </summary>
		/// <param name="Refers">What the objects refer to.</param>
		[TestMethod]
		[DataRow(Refers.ToSame)]
		[DataRow(Refers.ToOther)]
		[DataRow(Refers.ToOtherAndBack)]
		public async Task DBFiles_References_16_Repair(Refers Refers)
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers);
			ReferringObject Last = new()
			{
				ObjectId = CreateId(NrObjects + 1),
				Value = NrObjects + 1,
				Same = Objects[NrObjects]
			};

			await this.provider.Insert(Last);

			if (Refers == Refers.ToOther)
				await this.provider.Delete(Objects[3].Other);
			else
			{
				Objects[0].Same = Last;         // Refers to an object that is repaired after it.
				Objects[NrObjects].Same = null;
				Objects[NrObjects].Other = null;
				await this.provider.Update(Objects[NrObjects], Objects[0]);
			}

			string[] Damaged = new string[] { "Referring" };

			await DamageCollection(this.referring);

			CollectionAssert.AreEqual(Damaged, await this.FindErrors(new StringBuilder()));
			CollectionAssert.AreEqual(Damaged, await InTime(this.provider.Repair(Damaged)));
			await this.AssertNoErrors();

			IEnumerable<GenericObject> Found = await this.provider.Find<GenericObject>("Referring", 0, int.MaxValue, null);
			CollectionAssert.AreEquivalent(new int[] { 0, 1, 2, 3, 4, 5, 6 }, Found.Select(Object => (int)Object["Value"]).ToArray());

			if (Refers != Refers.ToOther)
			{
				Assert.AreEqual(Last.Value, (await InTime(this.provider.TryLoadObject<ReferringObject>(Objects[0].ObjectId))).Same.Value);
				Assert.AreEqual(5, (await InTime(this.provider.TryLoadObject<ReferringObject>(Last.ObjectId))).Same.Value);
			}
		}

		/// <summary>
		/// Performs operations that load objects from the second collection. When the first of them is being loaded, the operation becomes the
		/// last one using that collection. An object has been waiting to be inserted into it, together with a new object in the first collection,
		/// which the operation uses. The operation must not wait for itself.
		/// </summary>
		/// <param name="Method">Operation</param>
		/// <param name="Expected">Values of the objects expected to be left.</param>
		[TestMethod]
		[DataRow("All", new int[] { 0, 1, 2, 3, 4, 5, 100 })]
		[DataRow("TryLoadObject", new int[] { 0, 1, 2, 3, 4, 5, 100 })]
		[DataRow("Process", new int[] { 0, 1, 2, 3, 4, 5, 100 })]
		[DataRow("ProcessCollection", new int[] { 0, 1, 2, 3, 4, 5, 100 })]
		[DataRow("Iterate", new int[] { 0, 1, 2, 3, 4, 5, 100 })]
		[DataRow("Update", new int[] { 0, 1, 3, 4, 5, 12, 100 })]
		[DataRow("UpdateLazy", new int[] { 0, 1, 3, 4, 5, 12, 100 })]
		[DataRow("FindDelete", new int[] { 0, 1, 2, 3, 4, 100 })]
		[DataRow("RegenerateIndices", new int[] { 0, 1, 2, 3, 4, 5, 100 })]
		[DataRow("AddIndex", new int[] { 0, 1, 2, 3, 4, 5, 100 })]
		public async Task DBFiles_References_17_WaitingOperationNeedsSameCollection(string Method, int[] Expected)
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers.ToOther);
			List<object> Inserted = [];

			await this.provider.Find<ReferredObject>(0, 1);     // Creates its index. This cannot be done while someone uses the collection.
			await this.referred.BeginRead();

			await InTime(this.provider.InsertLazy(new ReferredObject()
			{
				Value = 1000,
				Back = new ReferringObject() { Value = 100 }
			}, Inserted.Add));

			Assert.IsEmpty(Inserted);

			ReferredObject.Creating = () =>
			{
				ReferredObject.Creating = null;
				this.referred.EndRead().Wait();
			};

			try
			{
				switch (Method)
				{
					case "Update":
						Objects[2].Value = 12;
						await InTime(this.provider.Update(Objects[2]));
						break;

					case "UpdateLazy":
						Objects[2].Value = 12;
						await this.referring.BeginRead();
						await InTime(this.provider.UpdateLazy(Objects[2], null));
						await InTime(this.referring.EndRead());
						break;

					case "FindDelete":
						await InTime(this.provider.FindDelete<ReferringObject>(0, int.MaxValue, new FilterFieldEqualTo("Value", 5)));
						break;

					case "RegenerateIndices":
						await InTime(this.referring.RegenerateIndices());
						break;

					case "AddIndex":
						await InTime(this.provider.AddIndex("Referring", ["Order"]));
						break;

					default:
						await InTime(this.Search(Method));
						break;
				}
			}
			finally
			{
				ReferredObject.Creating = null;
			}

			Assert.HasCount(1, Inserted);
			await this.AssertSaved(Refers.ToOther, Expected);
		}

		/// <summary>
		/// Repairs a collection of objects that refer to other objects, while someone is writing to the collection of these, for a longer time
		/// than the repair waits. No object may be lost. The index cannot be created. It must be removed, and created when it is needed.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_References_18_RepairTimeout()
		{
			string[] Damaged = new string[] { "Referring" };

			await this.CreateObjects(Refers.ToOther);
			await this.Reopen(500);
			await DamageCollection(this.referring);

			await this.referred.BeginWrite();
			try
			{
				CollectionAssert.AreEqual(Damaged, await InTime(this.provider.Repair(Damaged)));
			}
			finally
			{
				await InTime(this.referred.EndWrite());
			}

			Assert.IsEmpty(this.referring.Indices);
			await this.AssertSaved(Refers.ToOther, 0, 1, 2, 3, 4, 5);
			Assert.HasCount(1, this.referring.Indices);
		}

		/// <summary>
		/// Repairs a collection of objects that refer to other objects, and after it, the collection of these. One of the objects referred to
		/// cannot be recovered. No object may be lost in the first collection. Its index cannot be created before the second one is repaired.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_References_19_RepairBothCollections()
		{
			ReferringObject[] Objects = await this.CreateObjects(Refers.ToOther);
			string[] Damaged = new string[] { "Referring" };
			string[] Damaged2 = new string[] { "Referred" };

			await this.Reopen(2 * TimeLimitMilliseconds);
			await DamageCollection(this.referring);
			await DamageCollection(this.referred);
			await DamageObject(this.referred, Objects[NrObjects].Other.ObjectId);

			CollectionAssert.AreEqual(Damaged, await InTime(this.provider.Repair(Damaged)));

			IEnumerable<GenericObject> Found = await this.provider.Find<GenericObject>("Referring", 0, int.MaxValue, null);
			CollectionAssert.AreEquivalent(new int[] { 0, 1, 2, 3, 4, 5 }, Found.Select(Object => (int)Object["Value"]).ToArray());
			Assert.IsEmpty(this.referring.Indices);

			CollectionAssert.AreEqual(Damaged2, await InTime(this.provider.Repair(Damaged2)));
			await this.AssertNoErrors();

			AssertObjects(Refers.ToOther, await InTime(this.Search("Value")), 2, 3, 4);
			Assert.HasCount(1, this.referring.Indices);
		}

		#endregion

		#region Methods used by tests

		/// <summary>
		/// Combines methods with what objects refer to, and if someone is writing to the collection of the objects referred to.
		/// </summary>
		/// <param name="Methods">Methods</param>
		/// <returns>Parameters of test cases.</returns>
		public static IEnumerable<object[]> ReferencesAndMethods(string[] Methods)
		{
			foreach (string Method in Methods)
			{
				yield return new object[] { Method, Refers.ToSame, false };

				foreach (bool Writing in new bool[] { false, true })
				{
					yield return new object[] { Method, Refers.ToOther, Writing };
					yield return new object[] { Method, Refers.ToOtherAndBack, Writing };
				}
			}
		}

		/// <summary>
		/// Waits for an operation to complete.
		/// </summary>
		/// <param name="Operation">Operation</param>
		/// <param name="TimeLimit">Time limit, in milliseconds.</param>
		private static async Task InTime(Task Operation, int TimeLimit = TimeLimitMilliseconds)
		{
			if (await Task.WhenAny(Operation, Task.Delay(TimeLimit)) != Operation)
				Assert.Fail("The operation was not completed within " + TimeLimit + " ms.");

			await Operation;
		}

		/// <summary>
		/// Waits for an operation to complete.
		/// </summary>
		/// <typeparam name="T">Type of result.</typeparam>
		/// <param name="Operation">Operation</param>
		/// <returns>Result of operation.</returns>
		private static async Task<T> InTime<T>(Task<T> Operation)
		{
			await InTime((Task)Operation);
			return await Operation;
		}

		/// <summary>
		/// Starts an operation while someone is writing to a collection. The operation can complete when the writing ends.
		/// </summary>
		/// <param name="File">File being written to.</param>
		/// <param name="Operation">Operation</param>
		private static async Task WhileWriting(ObjectBTreeFile File, Func<Task> Operation)
		{
			await File.BeginWrite();

			Task Result = Operation();
			await Task.WhenAny(Result, Task.Delay(200));
			await InTime(File.EndWrite());

			await InTime(Result);
		}

		/// <summary>
		/// Starts an operation while someone is writing to a collection. The operation can complete when the writing ends.
		/// </summary>
		/// <typeparam name="T">Type of result.</typeparam>
		/// <param name="File">File being written to.</param>
		/// <param name="Operation">Operation</param>
		/// <returns>Result of operation.</returns>
		private static async Task<T> WhileWriting<T>(ObjectBTreeFile File, Func<Task<T>> Operation)
		{
			Task<T> Result = null;
			await WhileWriting(File, (Func<Task>)(() => Result = Operation()));
			return await Result;
		}

		/// <summary>
		/// Starts an operation while an object is being saved in the second collection. It refers to a new object in the first collection, which is
		/// saved when the operation has started.
		/// </summary>
		/// <param name="Operation">Operation</param>
		/// <returns>If the objects were saved. If not, the time was up.</returns>
		private async Task<bool> WhileSavingBothCollections(Func<Task> Operation)
		{
			using ManualResetEventSlim Paused = new(false);
			using ManualResetEventSlim Proceed = new(false);

			ReferredObject Object = new()
			{
				Value = 1000,
				Back = new ReferringObject() { Value = 100 }
			};

			Object.ReadingBack = () =>
			{
				Paused.Set();
				Proceed.Wait();
			};

			Task Insert = Task.Run(() => this.provider.Insert(Object));
			Task Result;

			try
			{
				Assert.IsTrue(Paused.Wait(TimeLimitMilliseconds));

				Result = Operation();
				await Task.WhenAny(Result, Task.Delay(200));
			}
			finally
			{
				Proceed.Set();
			}

			bool Saved = true;

			try
			{
				await InTime(Insert);
			}
			catch (TimeoutException)
			{
				Saved = false;
			}

			await InTime(Result);

			if (Saved)
				Assert.AreEqual(100, (await InTime(this.provider.TryLoadObject<ReferredObject>(Object.ObjectId))).Back.Value);

			return Saved;
		}

		private static Guid CreateId(int Nr)
		{
			return new Guid(1, 0, (short)Nr, 0, 0, 0, 0, 0, 0, 0, 1);
		}

		private static FilterFieldEqualTo HasId(int Nr)
		{
			return new FilterFieldEqualTo("ObjectId", CreateId(Nr));
		}

		private static int GetValue(object Object)
		{
			return ((ReferringObject)Object).Value;
		}

		/// <summary>
		/// Creates objects that refer to other objects.
		/// </summary>
		/// <param name="Refers">What the objects refer to.</param>
		/// <returns>Objects. The first object does not refer to any object.</returns>
		private async Task<ReferringObject[]> CreateObjects(Refers Refers)
		{
			ReferringObject[] Objects = new ReferringObject[NrObjects + 1];

			for (int Nr = 0; Nr <= NrObjects; Nr++)
			{
				ReferringObject Object = new()
				{
					ObjectId = CreateId(Nr),
					Value = Nr,
					Order = 100 - Nr
				};

				if (Nr > 0)
				{
					if (Refers == Refers.ToSame)
						Object.Same = Objects[Nr - 1];
					else
					{
						Object.Other = new ReferredObject()
						{
							Value = 10 * Nr,
							Back = Refers == Refers.ToOtherAndBack ? Objects[0] : null
						};
					}
				}

				await this.provider.Insert(Object);
				Objects[Nr] = Object;
			}

			return Objects;
		}

		/// <summary>
		/// Checks that the expected objects were found, and that the objects they refer to have been loaded.
		/// </summary>
		/// <param name="Refers">What the objects refer to.</param>
		/// <param name="Objects">Objects found.</param>
		/// <param name="Expected">Values of the objects expected to be found, in order.</param>
		private static void AssertObjects(Refers Refers, IEnumerable<object> Objects, params int[] Expected)
		{
			CollectionAssert.AreEqual(Expected, Objects.Select(GetValue).ToArray(), "Objects found: " +
				string.Join(", ", Objects.Select(GetValue)) + ". Expected: " + string.Join(", ", Expected) + ".");

			foreach (ReferringObject Object in Objects.Cast<ReferringObject>())
			{
				if (Object.Value == 0 || Object.Value == 100)
					continue;

				if (Refers == Refers.ToSame)
					Assert.IsNotNull(Object.Same);
				else
				{
					Assert.IsNotNull(Object.Other);

					if (Object.Value < 10 || Object.Other.Value > 100)
						Assert.AreEqual(10 * Object.Value, Object.Other.Value);

					if (Refers == Refers.ToOtherAndBack)
						Assert.AreEqual(0, Object.Other.Back.Value);
				}
			}
		}

		/// <summary>
		/// Checks that the expected objects are stored in the collection, and in its index, and that there are no errors in the database.
		/// </summary>
		/// <param name="Refers">What the objects refer to.</param>
		/// <param name="Expected">Values of the objects expected to be found.</param>
		private async Task AssertSaved(Refers Refers, params int[] Expected)
		{
			AssertObjects(Refers, (await InTime(this.provider.Find<ReferringObject>(0, int.MaxValue))).OrderBy(Object => Object.Value), Expected);

			for (int Value = 0; Value <= 20; Value++)
			{
				AssertObjects(Refers, await InTime(this.provider.Find<ReferringObject>(0, int.MaxValue, new FilterFieldEqualTo("Value", Value))),
					[.. Expected.Where(Value2 => Value2 == Value)]);
			}

			IEnumerable<GenericObject> Found = await InTime(this.provider.Find<GenericObject>("Referring", 0, int.MaxValue, null));
			CollectionAssert.AreEquivalent(Expected, Found.Select(Object => (int)Object["Value"]).ToArray());

			await this.AssertNoErrors();
		}

		/// <summary>
		/// Writes garbage after the last object of a collection. No object is damaged, but the collection has to be repaired.
		/// </summary>
		/// <param name="File">File of the collection.</param>
		private static async Task DamageCollection(ObjectBTreeFile File)
		{
			byte[] Block = (byte[])(await File.LoadBlock(0)).Clone();
			Block[^1] = 1;
			await File.SaveBlock(0, Block);
		}

		/// <summary>
		/// Damages an object, so that it cannot be loaded.
		/// </summary>
		/// <param name="File">File of the collection.</param>
		/// <param name="ObjectId">Object ID</param>
		private static async Task DamageObject(ObjectBTreeFile File, Guid ObjectId)
		{
			byte[] Id = ObjectId.ToByteArray();
			byte[] Block = (byte[])(await File.LoadBlock(0)).Clone();
			int i = Block.AsSpan().IndexOf(Id);

			Assert.IsGreaterThan(0, i);
			Block[i + Id.Length + 1] = 127;     // Name of the class, after the length of the object. This name does not exist.

			await File.SaveBlock(0, Block);
		}

		private async Task AssertNoErrors()
		{
			StringBuilder Report = new();
			Assert.IsEmpty(await this.FindErrors(Report), Report.ToString());
		}

		/// <summary>
		/// Finds collections with errors.
		/// </summary>
		/// <param name="Report">A report is added here.</param>
		/// <returns>Names of collections with errors.</returns>
		private async Task<string[]> FindErrors(StringBuilder Report)
		{
			using XmlWriter Output = XmlWriter.Create(Report);
			return await this.provider.Analyze(Output, string.Empty, Folder, false);
		}

		private async Task<object> Evaluate(string Script)
		{
			Database.Register(this.provider, false);
			try
			{
				return await Expression.EvalAsync(Script, new Variables() { ["Id"] = CreateId(NrObjects).ToString() });
			}
			finally
			{
				Database.Register(new NullDatabaseProvider(), false);
			}
		}

		private async Task Update(string Method, params ReferringObject[] Objects)
		{
			switch (Method)
			{
				case "Update":
					foreach (ReferringObject Object in Objects)
						await this.provider.Update(Object);
					break;

				case "UpdateMany":
					await this.provider.Update(Objects);
					break;

				case "UpdateLazy":
					foreach (ReferringObject Object in Objects)
						await this.provider.UpdateLazy(Object, null);
					break;

				case "UpdateManyLazy":
					await this.provider.UpdateLazy(Objects, null);
					break;

				default:
					Assert.Fail("Unknown method: " + Method);
					break;
			}
		}

		private async Task Delete(string Method, ReferringObject Object)
		{
			FilterFieldEqualTo Value = new("Value", Object.Value);
			FilterFieldEqualTo ObjectId = new("ObjectId", Object.ObjectId);
			FilterCustom<object> Custom = new(Object2 => Object2 is ReferringObject Object3 && Object3.Value == Object.Value &&
				(Object3.Same?.Value ?? Object3.Other.Value) > 0);
			List<object> Deleted = [];

			switch (Method)
			{
				case "Delete":
					await this.provider.Delete(Object);
					Deleted.Add(Object);
					break;

				case "DeleteLazy":
					await this.provider.DeleteLazy(Object, Deleted.Add);
					break;

				case "ObjectId":
					Deleted.AddRange(await this.provider.FindDelete<ReferringObject>(0, int.MaxValue, ObjectId));
					break;

				case "Value":
					Deleted.AddRange(await this.provider.FindDelete<ReferringObject>(0, int.MaxValue, Value));
					break;

				case "Unindexed":
					Deleted.AddRange(await this.provider.FindDelete<ReferringObject>(0, int.MaxValue, new FilterFieldEqualTo("Order", Object.Order)));
					break;

				case "Custom":
					Deleted.AddRange(await this.provider.FindDelete<ReferringObject>(0, int.MaxValue, Custom));
					break;

				case "Collection":
					Deleted.AddRange(await this.provider.FindDelete("Referring", 0, int.MaxValue, Value));
					break;

				case "CollectionCustom":
					Deleted.AddRange(await this.provider.FindDelete("Referring", 0, int.MaxValue, Custom));
					break;

				case "Lazy":
					await this.provider.DeleteLazy<ReferringObject>(0, int.MaxValue, Value, [], Deleted.AddRange);
					break;

				case "LazyCollection":
					await this.provider.DeleteLazy("Referring", 0, int.MaxValue, Value, [], Deleted.AddRange);
					break;

				case "Script":
					Assert.AreEqual(1.0, await this.Evaluate("delete from ReferringObject where Value=" + Object.Value));
					return;

				case "ScriptCollection":
					Assert.AreEqual(1.0, await this.Evaluate("delete from Referring where Value=" + Object.Value));
					return;

				case "ScriptObjectId":
					Assert.AreEqual(1.0, await this.Evaluate("delete from ReferringObject where ObjectId='" + Object.ObjectId + "'"));
					return;

				default:
					Assert.Fail("Unknown method: " + Method);
					break;
			}

			CollectionAssert.AreEqual(new int[] { Object.Value }, Deleted.Select(GetValue).ToArray());
		}

		/// <summary>
		/// Searches for objects.
		/// </summary>
		/// <param name="Method">How to search for objects.</param>
		/// <returns>Objects found.</returns>
		private async Task<IEnumerable<ReferringObject>> Search(string Method)
		{
			FilterFieldGreaterThan Value = new("Value", 1);
			Collector Collector = new();

			switch (Method)
			{
				case "All":
					return await this.provider.Find<ReferringObject>(0, int.MaxValue, "Value");

				case "Value":
					return await this.provider.Find<ReferringObject>(0, int.MaxValue, Value, "Value");

				case "ValueDescending":
					return await this.provider.Find<ReferringObject>(0, int.MaxValue, Value, "-Value");

				case "ObjectId":
					return await this.provider.Find<ReferringObject>(0, int.MaxValue, HasId(3));

				case "Unindexed":
					return await this.provider.Find<ReferringObject>(0, int.MaxValue, new FilterFieldLesserThan("Order", 99));

				case "SortedUnindexed":
					return await this.provider.Find<ReferringObject>(0, int.MaxValue, "Order");

				case "Custom":
					return await this.provider.Find<ReferringObject>(0, int.MaxValue, new FilterCustom<ReferringObject>(Object => Object.Other.Value > 20));

				case "Or":
					return await this.provider.Find<ReferringObject>(0, int.MaxValue,
						new FilterOr(new FilterFieldEqualTo("Value", 2), new FilterFieldEqualTo("Value", 4)), "Value");

				case "OffsetAndMaxCount":
					return await this.provider.Find<ReferringObject>(2, 2, "Value");

				case "ContinueAfter":
					return await this.provider.Find(0, int.MaxValue, Value, await this.LoadWithoutReference(2), "Value");

				case "Pages":
					IPage<ReferringObject> Page = await this.provider.FindFirst<ReferringObject>(2, "Value");
					Collector.Objects.AddRange(Page.Items);

					while (Page.More)
					{
						Page = await this.provider.FindNext(Page);
						Collector.Objects.AddRange(Page.Items);
					}
					break;

				case "Collection":
					return (await this.provider.Find("Referring", 0, int.MaxValue, "Value")).Cast<ReferringObject>();

				case "CollectionValue":
					return await this.provider.Find<ReferringObject>("Referring", 0, int.MaxValue, Value, "Value");

				case "CollectionContinueAfter":
					return await this.provider.Find("Referring", 0, int.MaxValue, Value, await this.LoadWithoutReference(2), "Value");

				case "CollectionPages":
					IPage<object> Page2 = await this.provider.FindFirst("Referring", 2, "Value");
					Collector.Objects.AddRange(Page2.Items.Cast<ReferringObject>());

					while (Page2.More)
					{
						Page2 = await this.provider.FindNext(Page2);
						Collector.Objects.AddRange(Page2.Items.Cast<ReferringObject>());
					}
					break;

				case "Process":
					Assert.IsTrue(await this.provider.Process(Collector, 0, int.MaxValue, Value, "Value"));
					Assert.IsTrue(Collector.Flushed);
					break;

				case "ProcessContinueAfter":
					Assert.IsTrue(await this.provider.Process(Collector, 0, int.MaxValue, Value, await this.LoadWithoutReference(2), "Value"));
					Assert.IsTrue(Collector.Flushed);
					break;

				case "ProcessCollection":
					Assert.IsTrue(await this.provider.Process(Collector, "Referring", 0, int.MaxValue, Value, "Value"));
					Assert.IsTrue(Collector.Flushed);
					break;

				case "Iterate":
					await this.provider.Iterate(Collector, ["Referring"]);

					if (Collector.Exception is not null)
						throw Collector.Exception;

					Assert.IsEmpty(Collector.Incompatible, "Objects left out.");
					break;

				case "TryLoadObject":
					return [await this.provider.TryLoadObject<ReferringObject>(CreateId(2))];

				case "TryLoadObjectFromCollection":
					return [await this.provider.TryLoadObject<ReferringObject>("Referring", CreateId(2))];

				case "TryLoadGenericObjectFromCollection":
					return [(ReferringObject)await this.provider.TryLoadObject("Referring", CreateId(2))];

				case "LoadObject":
					return [await this.referring.LoadObject<ReferringObject>(new GuidPrimaryKey(CreateId(2)))];

				case "Specialize":
					GenericObject Generic = (await this.provider.Find<GenericObject>("Referring", 0, int.MaxValue, HasId(2))).Single();
					return [(ReferringObject)await this.provider.Specialize(Generic)];

				default:
					Assert.Fail("Unknown method: " + Method);
					break;
			}

			return Collector.Objects;
		}

		/// <summary>
		/// Gets an object to continue after, without loading the object it refers to.
		/// </summary>
		/// <param name="Nr">Number of object.</param>
		/// <returns>Object</returns>
		private Task<ReferringObject> LoadWithoutReference(int Nr)
		{
			return Task.FromResult(new ReferringObject()
			{
				ObjectId = CreateId(Nr),
				Value = Nr,
				Order = 100 - Nr
			});
		}

		/// <summary>
		/// Collects objects that are processed.
		/// </summary>
		private class Collector : IProcessor<ReferringObject>, IDatabaseIteration<ReferringObject>
		{
			public List<ReferringObject> Objects = [];
			public List<object> Incompatible = [];
			public Exception Exception = null;
			public bool Flushed = false;

			public bool IsAsynchronous => false;

			public bool Process(ReferringObject Object)
			{
				this.Objects.Add(Object);
				return true;
			}

			public Task<bool> ProcessAsync(ReferringObject Object)
			{
				return Task.FromResult(this.Process(Object));
			}

			public bool Flush()
			{
				this.Flushed = true;
				return true;
			}

			public Task<bool> FlushAsync()
			{
				return Task.FromResult(this.Flush());
			}

			public Task ProcessObject(ReferringObject Object)
			{
				this.Objects.Add(Object);
				return Task.CompletedTask;
			}

			public Task IncompatibleObject(object ObjectId)
			{
				this.Incompatible.Add(ObjectId);
				return Task.CompletedTask;
			}

			public Task ReportException(Exception Exception)
			{
				this.Exception = Exception;
				return Task.CompletedTask;
			}

			public Task StartDatabase() => Task.CompletedTask;
			public Task EndDatabase() => Task.CompletedTask;
			public Task StartCollection(string CollectionName) => Task.CompletedTask;
			public Task EndCollection() => Task.CompletedTask;
		}

		#endregion
	}
}
