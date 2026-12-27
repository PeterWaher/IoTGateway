using System.Globalization;
using Waher.Persistence.Filters;
using Waher.Persistence.FullTextSearch.Test.Classes;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.FullTextSearch.Test
{
	/// <summary>
	/// Tests the contents of an index after its collections have been reindexed, also when objects have been changed at the same time.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class ReindexChangesTests
	{
		private const string IndexCollection = "SharedIndex";
		private const string Collection1 = "SharedIndex1";
		private const string Collection2 = "SharedIndex2";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(60);

		/// <summary>
		/// What has been done with the objects in a collection.
		/// </summary>
		public enum Progress
		{
			/// <summary>
			/// Nothing yet.
			/// </summary>
			NotRead,

			/// <summary>
			/// They have been read, but have not been added to the index.
			/// </summary>
			Read,

			/// <summary>
			/// They have been added to the index.
			/// </summary>
			Added
		}

		private readonly List<ReindexTestClass> objects1 = [];
		private readonly List<ReindexTestClass> objects2 = [];
		private int nrAdded = 0;
		private int nrUpdated = 0;
		private int nrRemoved = 0;

		[TestInitialize]
		public async Task TestInitialize()
		{
			await Clear();

			Search.ObjectAddedToIndex += this.ObjectAdded;
			Search.ObjectUpdatedInIndex += this.ObjectUpdated;
			Search.ObjectRemovedFromIndex += this.ObjectRemoved;

			for (int i = 1; i <= 3; i++)
			{
				await Insert(this.objects1, new SharedIndexTestClass1() { Text = "Common first" + i.ToString() });
				await Insert(this.objects2, new SharedIndexTestClass2() { Text = "Common second" + i.ToString() });
			}

			await this.WaitForEvents(6, 0, 0);
			await this.AssertIndex();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			Search.ObjectAddedToIndex -= this.ObjectAdded;
			Search.ObjectUpdatedInIndex -= this.ObjectUpdated;
			Search.ObjectRemovedFromIndex -= this.ObjectRemoved;

			await Clear();
		}

		private static async Task Clear()
		{
			await Database.Clear(Collection1);
			await Database.Clear(Collection2);
			await (await Database.GetDictionary(IndexCollection)).ClearAsync();
		}

		/// <summary>
		/// Objects are changed while collections are being reindexed. The changes are processed immediately.
		/// </summary>
		/// <param name="Progress">What has been done with the objects that are changed.</param>
		[TestMethod]
		[DataRow(Progress.NotRead)]
		[DataRow(Progress.Read)]
		[DataRow(Progress.Added)]
		public async Task Test_01_ObjectsChanged(Progress Progress)
		{
			await this.Reindex(Progress, async (Objects) =>
			{
				await Database.Delete(Objects[0]);

				Objects[1].Text = "Common changed";
				await Database.Update(Objects[1]);

				await Insert(Objects, (ReindexTestClass)Activator.CreateInstance(Objects[0].GetType())!, "Common inserted");
				Objects.RemoveAt(0);

				if (Progress == Progress.Added)
					await this.WaitForEvents(1, 1, 7);
				else
					await this.WaitForEvents(2, 0, 6);

				Assert.AreEqual(1, (await Find("changed")).Length);
				Assert.AreEqual(1, (await Find("inserted")).Length);
			});

			// Changes are processed in order. When this object has been indexed, all previous changes have been processed.

			await Insert(this.objects1, new SharedIndexTestClass1() { Text = "Common last" });

			if (Progress == Progress.Added)
				await this.WaitForEvents(8, 1, 7);
			else
				await this.WaitForEvents(7, 0, 6);

			await this.AssertIndex();
		}

		/// <summary>
		/// A collection is cleared while collections are being reindexed. It is cleared immediately.
		/// </summary>
		/// <param name="Progress">What has been done with the objects in the collection.</param>
		[TestMethod]
		[DataRow(Progress.NotRead)]
		[DataRow(Progress.Read)]
		[DataRow(Progress.Added)]
		public async Task Test_02_CollectionCleared(Progress Progress)
		{
			await this.Reindex(Progress, async (Objects) =>
			{
				await Database.Clear(Objects == this.objects1 ? Collection1 : Collection2).WaitAsync(timeout);
				Objects.Clear();
			});

			await this.AssertIndex();
		}

		/// <summary>
		/// Searches do not have to wait for the index to be complete.
		/// </summary>
		[TestMethod]
		public async Task Test_03_SearchWhileReindexing()
		{
			await this.Reindex(Progress.Added, async (_) =>
			{
				Assert.AreEqual(0, (await Find("common").WaitAsync(timeout)).Length);
			});

			Assert.AreEqual(6, (await Find("common")).Length);
		}

		/// <summary>
		/// The index is saved in parts, if there are too many words to keep in memory. References to objects in the last part are added
		/// to blocks that have already been saved.
		/// </summary>
		[TestMethod]
		public async Task Test_04_SavedInParts()
		{
			List<ReindexTestClass> Objects = [];
			bool SavedInParts = false;

			for (int i = 0; i < 270; i++)
			{
				Objects.Add(new SharedIndexTestClass1()
				{
					Text = "Common part" + (i % 7).ToString(),
					Repetitions = i == 130 ? 600000 : 1
				});
			}

			await Database.Provider.Insert(Objects);	// Does not raise events.
			this.objects1.AddRange(Objects);

			ReindexTokenizer.BeforeTokenize = (_) =>
			{
				SavedInParts |= this.nrAdded > 0;
				return Task.CompletedTask;
			};

			this.ResetEvents();
			try
			{
				Assert.AreEqual(276, await Search.ReindexCollection(IndexCollection));
			}
			finally
			{
				ReindexTokenizer.BeforeTokenize = null;
			}

			Assert.IsTrue(SavedInParts, "Index not saved in parts.");
			await this.AssertIndex();

			// References to objects can be found in the block where they were added.

			this.ResetEvents();

			for (int i = 200; i >= 0; i -= 20)
			{
				await Database.Delete(Objects[i]);
				this.objects1.Remove(Objects[i]);

				Objects[i + 1].Text = "Common changed";
				await Database.Update(Objects[i + 1]);
			}

			await this.WaitForEvents(0, 11, 11);
			await this.AssertIndex();
		}

		/// <summary>
		/// Words that are too long for the database do not affect other words, regardless of how objects are indexed.
		/// </summary>
		[TestMethod]
		public async Task Test_05_LongWord()
		{
			this.ResetEvents();
			await Insert(this.objects1, new SharedIndexTestClass1() { Text = "Before " + new string('x', 10000) + " after" });
			await this.WaitForEvents(1, 0, 0);

			await AssertFound();
			await Search.ReindexCollection(IndexCollection);
			await AssertFound();

			this.ResetEvents();
			await Database.Delete(this.objects1[3]);
			this.objects1.RemoveAt(3);
			await this.WaitForEvents(0, 0, 1);
			await this.AssertIndex();

			async Task AssertFound()
			{
				Assert.AreEqual(this.objects1[3].ObjectID, (await Find("before")).Single()?.ObjectID);
				Assert.AreEqual(this.objects1[3].ObjectID, (await Find("after")).Single()?.ObjectID);
			}
		}

		/// <summary>
		/// An object is deleted, and then inserted again with the same Object ID.
		/// </summary>
		[TestMethod]
		public async Task Test_06_InsertedAgain()
		{
			ReindexTestClass Object = this.objects1[0];

			this.ResetEvents();
			await Database.Delete(Object);
			this.objects1.RemoveAt(0);
			await this.WaitForEvents(0, 0, 1);
			await this.AssertIndex();

			await Insert(this.objects1, Object);
			await this.WaitForEvents(1, 0, 1);
			await this.AssertIndex();
		}

		/// <summary>
		/// An object that cannot be indexed does not affect other objects.
		/// </summary>
		[TestMethod]
		public async Task Test_07_ObjectNotIndexed()
		{
			string ObjectId = this.objects1[1].ObjectID!;

			ReindexTokenizer.BeforeTokenize = (Object) =>
			{
				if (Object.ObjectID == ObjectId)
					throw new Exception("Unable to tokenize object.");
				else
					return Task.CompletedTask;
			};

			try
			{
				Assert.AreEqual(6, await Search.ReindexCollection(IndexCollection));
			}
			finally
			{
				ReindexTokenizer.BeforeTokenize = null;
			}

			this.objects1.RemoveAt(1);
			await this.AssertIndex();
		}

		/// <summary>
		/// Objects are changed at random, while collections with many objects are being reindexed.
		/// </summary>
		/// <param name="Seed">Seed for random numbers.</param>
		/// <param name="AllIndices">If all indices are reindexed.</param>
		[TestMethod]
		[DataRow(1, false)]
		[DataRow(2, false)]
		[DataRow(3, true)]
		[DataRow(4, true)]
		public async Task Test_08_RandomChanges(int Seed, bool AllIndices)
		{
			Random Random = new(Seed);

			await this.InsertWithoutEvents(400, (i) => new SharedIndexTestClass1() { Text = RandomText() });
			await this.InsertWithoutEvents(400, (i) => new SharedIndexTestClass2() { Text = RandomText() });

			// Each object is only changed once, as two changes made at the same time can be processed in any order.

			List<ReindexTestClass> NotChanged = [.. this.objects1, .. this.objects2];
			Task Reindexing = AllIndices ? Search.ReindexCollections() : Search.ReindexCollection(IndexCollection);
			int NrChanges = 0;

			while (!Reindexing.IsCompleted && NotChanged.Count > 0)
			{
				int i = Random.Next(NotChanged.Count);
				ReindexTestClass Object = NotChanged[i];
				List<ReindexTestClass> Objects = Object is SharedIndexTestClass1 ? this.objects1 : this.objects2;

				NotChanged.RemoveAt(i);

				switch (Random.Next(3))
				{
					case 0:
						await Database.Delete(Object);
						Objects.Remove(Object);
						break;

					case 1:
						Object.Text = RandomText();
						await Database.Update(Object);
						break;

					case 2:
						await Insert(Objects, (ReindexTestClass)Activator.CreateInstance(Object.GetType())!, RandomText());
						break;
				}

				NrChanges++;
			}

			await Reindexing.WaitAsync(timeout);
			Assert.IsTrue(NrChanges >= 50, "Only " + NrChanges.ToString() + " objects were changed.");

			await this.WaitForIndex();

			string RandomText() => "Common part" + Random.Next(5).ToString() + " word" + Random.Next(100).ToString();
		}

		/// <summary>
		/// A collection can be configured to use another index than the one its objects belong to. The objects are still found.
		/// </summary>
		[TestMethod]
		public async Task Test_09_OtherIndexConfigured()
		{
			await this.InsertWithoutEvents(150, (i) => new SharedIndexTestClass2() { Text = "Common other" + (i % 3).ToString() });

			await Search.SetFullTextSearchIndexCollection(Collection2, Collection2);
			try
			{
				Assert.AreEqual(150, await Search.ReindexCollection(Collection2));	// Objects that were not indexed.
				await this.AssertIndex();

				Assert.AreEqual(156, await Search.ReindexCollection(IndexCollection));
				await this.AssertIndex();

				Assert.IsTrue(await Search.ReindexCollections() >= 156);
				await this.AssertIndex();

				Assert.AreEqual(0, await Search.ReindexCollection(Collection2));
				await this.AssertIndex();
			}
			finally
			{
				await Search.SetFullTextSearchIndexCollection(IndexCollection, Collection2);
			}
		}

		/// <summary>
		/// Objects without Object IDs cannot be indexed. They do not affect other objects in the same collection.
		/// </summary>
		[TestMethod]
		public async Task Test_10_NoObjectIds()
		{
			for (int i = 0; i < 90; i++)
			{
				string Text = "Common number" + i.ToString();

				if (i % 40 < 20)
					await this.InsertWithoutEvents(1, (_) => new SharedIndexTestClass1() { Text = Text });
				else
				{
					await Database.Provider.Insert(new GenericObject(Collection1, typeof(NoObjectIdTestClass).FullName, Guid.Empty,
						new KeyValuePair<string, object>("Text", Text)));
				}
			}

			Assert.AreEqual(56, await Search.ReindexCollection(IndexCollection));
			await this.AssertIndex();
		}

		/// <summary>
		/// More objects contain a word that is too long for the database, than there is room for in a block. Other words are not affected.
		/// </summary>
		[TestMethod]
		public async Task Test_11_LongWordInManyObjects()
		{
			string LongWord = new('x', 10000);

			await this.InsertWithoutEvents(150, (i) => new SharedIndexTestClass1() { Text = "Before " + LongWord + " after" });
			Assert.AreEqual(156, await Search.ReindexCollection(IndexCollection));

			Assert.AreEqual(6, (await Find("common")).Length);
			Assert.AreEqual(150, (await Find("before")).Length);
			Assert.AreEqual(150, (await Find("after")).Length);
		}

		/// <summary>
		/// The database treats some words as equal, even if they contain different characters. They share the same blocks, regardless of how
		/// objects are indexed.
		/// </summary>
		[TestMethod]
		public async Task Test_12_EqualWords()
		{
			char Ignored = 'a';

			while (!IsIgnored(++Ignored))
			{
				if (Ignored == char.MaxValue)
					Assert.Inconclusive("No letters are ignored when comparing strings.");
			}

			Console.Out.WriteLine("Ignored letter: U+" + ((int)Ignored).ToString("X4"));

			this.ResetEvents();
			await Insert(this.objects1, new SharedIndexTestClass1() { Text = "equal" });
			await this.WaitForEvents(1, 0, 0);
			await Insert(this.objects1, new SharedIndexTestClass1() { Text = "equal" + Ignored });
			await this.WaitForEvents(2, 0, 0);
			await AssertFound(2);

			await this.InsertWithoutEvents(250, (i) => new SharedIndexTestClass1() { Text = i % 3 == 0 ? "equal" : "equal" + Ignored });
			Assert.AreEqual(258, await Search.ReindexCollection(IndexCollection));
			await AssertFound(252);

			this.ResetEvents();
			await Database.Delete(this.objects1[3]);
			await Database.Delete(this.objects1[254]);
			await this.WaitForEvents(0, 0, 2);
			await AssertFound(250);

			async Task AssertFound(int Expected)
			{
				Assert.AreEqual(Expected, (await Find("equal")).Length);
				Assert.AreEqual(Expected, (await Find("equal" + Ignored)).Length);
			}

			static bool IsIgnored(char ch)
			{
				string s = "equal" + ch;

				return char.IsLetterOrDigit(ch) &&
					CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark &&
					s.ToLower().Normalize(System.Text.NormalizationForm.FormD) == s &&
					string.Compare(s, "equal") == 0;
			}
		}

		/// <summary>
		/// Objects are read a page at a time. The last objects of a page, and the first objects of the next, are changed before the next page
		/// has been read.
		/// </summary>
		[TestMethod]
		public async Task Test_13_ChangesBetweenPages()
		{
			const int PageSize = 25;

			await this.InsertWithoutEvents(80, (i) => new SharedIndexTestClass1() { Text = "Common number" + i.ToString() });

			string[] ObjectIds = [.. (await Database.Find(Collection1)).Cast<ReindexTestClass>().Select((Object) => Object.ObjectID!)];

			using ReindexPause Pause = new((Object) => Object is SharedIndexTestClass1);
			Task Reindexing = Search.ReindexCollection(IndexCollection);

			Assert.AreEqual(ObjectIds[0], (await Pause.Paused).ObjectID);

			foreach (int i in (int[])[0, 7, PageSize - 1, PageSize, PageSize + 1])
			{
				ReindexTestClass Object = this.objects1.Single((Object) => Object.ObjectID == ObjectIds[i]);

				await Database.Delete(Object);
				this.objects1.Remove(Object);
			}

			foreach (int i in (int[])[1, 8, PageSize - 2, PageSize + 2])
			{
				ReindexTestClass Object = this.objects1.Single((Object) => Object.ObjectID == ObjectIds[i]);

				Object.Text = "Common changed" + i.ToString();
				await Database.Update(Object);
			}

			await this.InsertLast();

			Pause.Resume();
			await Reindexing.WaitAsync(timeout);
			await this.WaitForIndex();
		}

		/// <summary>
		/// When one index is reindexed, others can change objects while the old references are being deleted.
		/// </summary>
		[TestMethod]
		public async Task Test_14_ChangesWhileDeletingReferences()
		{
			TaskCompletionSource Paused = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Resumed = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.InsertWithoutEvents(80, (i) => new SharedIndexTestClass1() { Text = "Common number" + i.ToString() });
			await Search.ReindexCollection(IndexCollection);
			await this.AssertIndex();

			Search.ObjectRemovedFromIndex += Pause;
			try
			{
				Task Reindexing = Search.ReindexCollection(IndexCollection);
				await Paused.Task.WaitAsync(timeout);

				int NrReferences = (await Database.Find<ObjectReference>(new FilterFieldEqualTo("IndexCollection", IndexCollection))).Count();
				Assert.IsTrue(NrReferences > 0 && NrReferences < 86, NrReferences.ToString() + " references left.");

				for (int i = 80; i >= 0; i -= 8)
				{
					await Database.Delete(this.objects1[i + 1]);
					this.objects1.RemoveAt(i + 1);

					this.objects1[i].Text = "Common changed" + i.ToString();
					await Database.Update(this.objects1[i]);
				}

				await this.InsertLast();

				Resumed.SetResult();
				await Reindexing.WaitAsync(timeout);
			}
			finally
			{
				Search.ObjectRemovedFromIndex -= Pause;
				Resumed.TrySetResult();
			}

			await this.WaitForIndex();

			Task Pause(object Sender, ObjectReferenceEventArgs e)
			{
				return e.Reference.IndexCollection == IndexCollection && Paused.TrySetResult() ? Resumed.Task : Task.CompletedTask;
			}
		}

		/// <summary>
		/// An object with a word that is too long for the database is deleted, before the index has been saved.
		/// </summary>
		[TestMethod]
		public async Task Test_15_LongWordDeleted()
		{
			string Text = "Before " + new string('x', 10000) + " after";

			await this.InsertWithoutEvents(1, (_) => new SharedIndexTestClass1() { Text = Text });
			await this.InsertWithoutEvents(1, (_) => new SharedIndexTestClass2() { Text = Text });

			await this.Reindex(Progress.Added, async (Objects) =>
			{
				await Database.Delete(Objects[3]);
				Objects.RemoveAt(3);
				await this.WaitForEvents(0, 0, 7);
			});

			Assert.AreEqual(1, (await Find("before")).Length);
			Assert.AreEqual(1, (await Find("after")).Length);

			List<ReindexTestClass> Objects = this.objects1.Count > 3 ? this.objects1 : this.objects2;

			this.ResetEvents();
			await Database.Delete(Objects[3]);
			Objects.RemoveAt(3);
			await this.WaitForEvents(0, 0, 1);
			await this.AssertIndex();
		}

		/// <summary>
		/// Inserts an object, and waits until it is found. As changes are processed in order, previous changes have then also been processed.
		/// </summary>
		private async Task InsertLast()
		{
			DateTime Limit = DateTime.UtcNow.Add(timeout);

			await Insert(this.objects1, new SharedIndexTestClass1() { Text = "Common last" });

			while ((await Find("last")).Length == 0)
			{
				Assert.IsTrue(DateTime.UtcNow < Limit, "Object not found.");
				await Task.Delay(10);
			}
		}

		/// <summary>
		/// Reindexes the collections, and calls a method before the reindexation has been completed.
		/// </summary>
		/// <param name="Progress">What should have been done with the objects provided in the call.</param>
		/// <param name="Method">Method to call, with the objects in one of the collections.</param>
		private async Task Reindex(Progress Progress, Func<List<ReindexTestClass>, Task> Method)
		{
			Type? First = null;
			int NrObjects = 0;

			using ReindexPause Pause = new((Object) =>
			{
				First ??= Object.GetType();
				NrObjects++;

				return Progress switch
				{
					Progress.NotRead => true,
					Progress.Read => NrObjects == 3,
					_ => Object.GetType() != First
				};
			});

			this.ResetEvents();

			Task Reindexing = Search.ReindexCollection(IndexCollection);
			bool SameCollection = Progress == Progress.Read;

			await Method((await Pause.Paused is SharedIndexTestClass1) == SameCollection ? this.objects1 : this.objects2);

			Pause.Resume();
			await Reindexing.WaitAsync(timeout);
		}

		private async Task InsertWithoutEvents(int Count, Func<int, ReindexTestClass> Create)
		{
			for (int i = 0; i < Count; i++)
			{
				ReindexTestClass Object = Create(i);
				await Database.Provider.Insert(Object);

				if (Object is SharedIndexTestClass1)
					this.objects1.Add(Object);
				else
					this.objects2.Add(Object);
			}
		}

		private static Task Insert(List<ReindexTestClass> Objects, ReindexTestClass Object, string Text)
		{
			Object.Text = Text;
			return Insert(Objects, Object);
		}

		private static async Task Insert(List<ReindexTestClass> Objects, ReindexTestClass Object)
		{
			await Database.Insert(Object);
			Objects.Add(Object);
		}

		private static Task<SharedIndexTestClass1[]> Find(string Query)
		{
			return Search.FullTextSearch<SharedIndexTestClass1>(IndexCollection, 0, int.MaxValue, FullTextSearchOrder.Relevance,
				Search.ParseKeywords(Query));
		}

		private Task ObjectAdded(object Sender, ObjectReferenceEventArgs e) => Count(ref this.nrAdded, e);
		private Task ObjectUpdated(object Sender, ObjectReferenceEventArgs e) => Count(ref this.nrUpdated, e);
		private Task ObjectRemoved(object Sender, ObjectReferenceEventArgs e) => Count(ref this.nrRemoved, e);

		private static Task Count(ref int Counter, ObjectReferenceEventArgs e)
		{
			if (e.Reference.IndexCollection == IndexCollection)
				Interlocked.Increment(ref Counter);

			return Task.CompletedTask;
		}

		private void ResetEvents()
		{
			this.nrAdded = 0;
			this.nrUpdated = 0;
			this.nrRemoved = 0;
		}

		private async Task WaitForEvents(int NrAdded, int NrUpdated, int NrRemoved)
		{
			DateTime Limit = DateTime.UtcNow.Add(timeout);

			while ((this.nrAdded < NrAdded || this.nrUpdated < NrUpdated || this.nrRemoved < NrRemoved) && DateTime.UtcNow < Limit)
				await Task.Delay(10);

			Assert.AreEqual(NrAdded, this.nrAdded, "Objects added.");
			Assert.AreEqual(NrUpdated, this.nrUpdated, "Objects updated.");
			Assert.AreEqual(NrRemoved, this.nrRemoved, "Objects removed.");
		}

		/// <summary>
		/// Waits until all changes have been processed.
		/// </summary>
		private async Task WaitForIndex()
		{
			DateTime Limit = DateTime.UtcNow.AddSeconds(20);

			while (true)
			{
				try
				{
					await this.AssertIndex();
					return;
				}
				catch (Exception) when (DateTime.UtcNow < Limit)
				{
					await Task.Delay(100);
				}
			}
		}

		/// <summary>
		/// Checks that the index refers to each word in each object once, and to nothing else.
		/// </summary>
		private async Task AssertIndex()
		{
			Dictionary<string, ReindexTestClass> Objects = this.objects1.Concat(this.objects2).ToDictionary((Object) => Object.ObjectID!);
			Dictionary<string, TokenReferences> Blocks = [];
			IPersistentDictionary Index = await Database.GetDictionary(IndexCollection);
			int NrReferences = 0;

			foreach (string Key in await Index.GetKeysAsync())
			{
				TokenReferences Block = (TokenReferences)(await Index.TryGetValueAsync(Key)).Value;

				Assert.IsTrue(Block.ObjectReferences.Length <= TokenReferences.MaxReferences, "Too many references in block " + Key);
				Blocks[Key] = Block;
			}

			ObjectReference[] References = [.. await Database.Find<ObjectReference>(new FilterFieldEqualTo("IndexCollection", IndexCollection))];

			CollectionAssert.AreEquivalent(Objects.Keys, References.Select((Reference) => Reference.ObjectInstanceId.ToString()).ToArray());

			foreach (ObjectReference Reference in References)
			{
				ReindexTestClass Object = Objects[Reference.ObjectInstanceId.ToString()!];

				CollectionAssert.AreEquivalent(Object.Text.ToLower().Split(' '), Reference.Tokens.Select((Token) => Token.Token).ToArray());

				foreach (TokenCount Token in Reference.Tokens)
				{
					if (!Blocks.TryGetValue(Token.Token + " " + Token.Block.ToString(), out TokenReferences? Block))
						Block = Blocks[Token.Token];

					int i = Array.IndexOf(Block.ObjectReferences, Reference.Index);

					Assert.IsTrue(i >= 0, "Reference not found in block.");
					Assert.AreEqual((uint)Object.Repetitions, Block.Counts[i]);
					NrReferences++;
				}
			}

			Assert.AreEqual(NrReferences, Blocks.Values.Sum((Block) => Block.ObjectReferences.Length), "References to objects that do not exist.");
		}
	}
}
