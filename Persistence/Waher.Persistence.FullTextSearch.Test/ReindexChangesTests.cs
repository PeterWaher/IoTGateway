using Waher.Persistence.Filters;
using Waher.Persistence.FullTextSearch.Test.Classes;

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
		/// Objects are changed in one collection, while the other is being read.
		/// </summary>
		/// <param name="AlreadyRead">If the objects changed have already been read, or if they have not been read yet.</param>
		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task Test_01_ObjectsChanged(bool AlreadyRead)
		{
			await this.Reindex(AlreadyRead, async (Objects) =>
			{
				await Database.Delete(Objects[0]);

				Objects[1].Text = "Common changed";
				await Database.Update(Objects[1]);

				await Insert(Objects, (ReindexTestClass)Activator.CreateInstance(Objects[0].GetType())!, "Common inserted");
				Objects.RemoveAt(0);
			});

			// Changes are processed in order. When this object has been indexed, all previous changes have been processed.

			await Insert(this.objects1, new SharedIndexTestClass1() { Text = "Common last" });

			if (AlreadyRead)
				await this.WaitForEvents(8, 1, 7);
			else
				await this.WaitForEvents(7, 0, 6);

			await this.AssertIndex();
		}

		/// <summary>
		/// A collection is cleared, after its objects have been read. Collections that are not being reindexed are cleared immediately.
		/// </summary>
		[TestMethod]
		public async Task Test_02_CollectionCleared()
		{
			Task? Cleared = null;

			await this.Reindex(true, async (Objects) =>
			{
				string Collection = Objects == this.objects1 ? Collection1 : Collection2;

				await Database.Clear("NotIndexed").WaitAsync(timeout);

				Cleared = Database.Clear(Collection);
				Objects.Clear();

				while ((await Database.Find(Collection)).Any())
					await Task.Delay(10);
			});

			await Cleared!.WaitAsync(timeout);
			await this.AssertIndex();
		}

		/// <summary>
		/// Searches do not have to wait for the index to be complete.
		/// </summary>
		[TestMethod]
		public async Task Test_03_SearchWhileReindexing()
		{
			await this.Reindex(true, async (_) =>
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
		/// Reindexes the collections, and calls a method while one of the collections is being read.
		/// </summary>
		/// <param name="AlreadyRead">If the collection provided in the call should have been read already, or if it should not have been read yet.</param>
		/// <param name="Method">Method to call, with the objects in the collection that is not being read.</param>
		private async Task Reindex(bool AlreadyRead, Func<List<ReindexTestClass>, Task> Method)
		{
			TaskCompletionSource<Type> Paused = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);
			Type? First = null;

			ReindexTokenizer.BeforeTokenize = (Object) =>
			{
				Type Type = Object.GetType();
				First ??= Type;

				if ((Type != First) == AlreadyRead && Paused.TrySetResult(Type))
					return Continue.Task;
				else
					return Task.CompletedTask;
			};

			this.ResetEvents();
			try
			{
				Task Reindexing = Search.ReindexCollection(IndexCollection);
				Type Type = await Paused.Task.WaitAsync(timeout);

				await Method(Type == typeof(SharedIndexTestClass1) ? this.objects2 : this.objects1);

				Continue.SetResult();
				await Reindexing.WaitAsync(timeout);
			}
			finally
			{
				ReindexTokenizer.BeforeTokenize = null;
				Continue.TrySetResult();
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
