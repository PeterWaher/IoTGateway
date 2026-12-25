using Waher.Persistence.FullTextSearch.Keywords;
using Waher.Persistence.FullTextSearch.Test.Classes;

namespace Waher.Persistence.FullTextSearch.Test
{
	/// <summary>
	/// Tests words used in so many objects, that references to the objects are stored in multiple blocks in the index.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class BlockTests
	{
		private const string Collection = "Blocks";
		private const int NrObjects = 250;  // Two full blocks, and one that is not.

		[ClassInitialize]
		public static async Task ClassInitialize(TestContext _)
		{
			await Database.Clear(Collection);
			await Database.Clear("FullTextSearchObjects");

			await (await Database.GetDictionary(Collection)).ClearAsync();

			await Insert("Common thing", NrObjects);
		}

		/// <summary>
		/// Finds objects, regardless of in which block their references are stored.
		/// </summary>
		/// <param name="Query">Text to search for.</param>
		[TestMethod]
		[DataRow("common")]
		[DataRow("com*")]
		[DataRow("com*on")]
		[DataRow("*mmon")]
		[DataRow("/common/")]
		[DataRow("/com+on/")]
		[DataRow("/.*omm.*/")]
		[DataRow("+c*n +t*g")]
		[DataRow("'common thing'")]
		[DataRow("'com*on thing'")]
		[DataRow("'common t*g'")]
		public async Task Test_01_Found(string Query)
		{
			Assert.AreEqual(NrObjects, (await Find(Query)).Length);
		}

		/// <summary>
		/// Block numbers are not part of the words.
		/// </summary>
		/// <param name="Query">Text to search for.</param>
		[TestMethod]
		[DataRow("c*1")]
		[DataRow("*1")]
		[DataRow("/common.+/")]
		public async Task Test_02_NotFound(string Query)
		{
			Assert.AreEqual(0, (await Find(Query)).Length);
		}

		/// <summary>
		/// References are only counted once.
		/// </summary>
		/// <param name="Query">Text to search for.</param>
		[TestMethod]
		[DataRow("common")]
		[DataRow("com*")]
		[DataRow("com*on")]
		[DataRow("*mmon")]
		[DataRow("/.*omm.*/")]
		public async Task Test_03_CountedOnce(string Query)
		{
			Keyword Keyword = Search.ParseKeywords(Query)[0];
			IPersistentDictionary Index = await Database.GetDictionary(Collection);
			int NrReferences = 0;

			foreach (KeyValuePair<string, TokenReferences> P in await Keyword.GetTokenReferences(new SearchProcess(Index, Collection)))
			{
				Assert.AreEqual("common", P.Key);
				NrReferences += P.Value.ObjectReferences.Length;
			}

			Assert.AreEqual(NrObjects, NrReferences);
		}

		/// <summary>
		/// Saves an object with its reference in the oldest block, without having changed the object.
		/// </summary>
		[TestMethod]
		public async Task Test_04_SaveUnchanged()
		{
			List<BlockTestClass> Objects = await Insert("Unchanged", NrObjects);

			await Update(Objects[30]);
			await AssertFound("unchanged", Objects);

			Objects.AddRange(await Insert("Unchanged", 200));
			await AssertFound("unchanged", Objects);
		}

		/// <summary>
		/// Objects are not indexed again, if their texts have not been changed.
		/// </summary>
		[TestMethod]
		public async Task Test_05_SaveUnchanged_NotReindexed()
		{
			List<BlockTestClass> Objects = await Insert("Same", 1);
			TokenReferences Before = await GetNewestBlock("same");

			await Update(Objects[0]);

			TokenReferences After = await GetNewestBlock("same");

			CollectionAssert.AreEqual(Before.ObjectReferences, After.ObjectReferences);
			CollectionAssert.AreEqual(Before.Timestamps, After.Timestamps);
		}

		/// <summary>
		/// Changes the text of an object with its reference in the oldest block.
		/// </summary>
		[TestMethod]
		public async Task Test_06_SaveChanged()
		{
			List<BlockTestClass> Objects = await Insert("Before", NrObjects);
			BlockTestClass Object = Objects[30];

			Object.Text = "After";
			Objects.RemoveAt(30);

			await Update(Object);
			await AssertFound("before", Objects);
			await AssertFound("after", [Object]);

			Objects.AddRange(await Insert("Before", 200));
			await AssertFound("before", Objects);
			await AssertFound("after", [Object]);
		}

		/// <summary>
		/// Deletes objects with their references in the two oldest blocks. The oldest block becomes empty.
		/// </summary>
		[TestMethod]
		public async Task Test_07_Delete()
		{
			List<BlockTestClass> Objects = await Insert("Deleted", NrObjects);

			await Delete(Objects[130]);
			Objects.RemoveAt(130);
			await AssertFound("deleted", Objects);

			foreach (BlockTestClass Object in Objects.GetRange(0, 100))
				await Delete(Object);

			Objects.RemoveRange(0, 100);
			await AssertFound("deleted", Objects);

			IPersistentDictionary Index = await Database.GetDictionary(Collection);
			Assert.IsFalse(await Index.ContainsKeyAsync("deleted 1"), "Empty block not removed.");
			Assert.IsTrue(await Index.ContainsKeyAsync("deleted 2"));

			Objects.AddRange(await Insert("Deleted", 200));
			await AssertFound("deleted", Objects);
		}

		/// <summary>
		/// Earlier versions could forget the number of the last block. Existing blocks must not be overwritten, if that has happened.
		/// </summary>
		[TestMethod]
		public async Task Test_08_ForgottenBlocks()
		{
			List<BlockTestClass> Objects = await Insert("Forgotten", NrObjects);
			TokenReferences References = await GetNewestBlock("forgotten");

			Assert.AreEqual(2U, References.LastBlock);
			References.LastBlock = 0;

			await (await Database.GetDictionary(Collection)).AddAsync("forgotten", References, true);

			Objects.AddRange(await Insert("Forgotten", 200));
			await AssertFound("forgotten", Objects);
		}

		private static Task<BlockTestClass[]> Find(string Query)
		{
			return Search.FullTextSearch<BlockTestClass>(Collection, 0, int.MaxValue, FullTextSearchOrder.Relevance,
				Search.ParseKeywords(Query));
		}

		private static async Task AssertFound(string Query, List<BlockTestClass> Expected)
		{
			BlockTestClass[] Found = await Find(Query);

			CollectionAssert.AreEquivalent(
				Expected.Select(Object => Object.ObjectID).ToArray(),
				Found.Select(Object => Object?.ObjectID).ToArray());
		}

		private static async Task<TokenReferences> GetNewestBlock(string Token)
		{
			IPersistentDictionary Index = await Database.GetDictionary(Collection);
			return (TokenReferences)(await Index.TryGetValueAsync(Token)).Value;
		}

		/// <summary>
		/// Inserts objects. References to them are added to the index in the same order.
		/// </summary>
		private static async Task<List<BlockTestClass>> Insert(string Text, int NrObjects)
		{
			List<BlockTestClass> Result = [];
			TaskCompletionSource Indexed = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Task ObjectIndexed(object Sender, ObjectReferenceEventArgs e)
			{
				Indexed.TrySetResult();
				return Task.CompletedTask;
			}

			Search.ObjectAddedToIndex += ObjectIndexed;
			try
			{
				while (Result.Count < NrObjects)
				{
					BlockTestClass Object = new() { Text = Text };

					await Database.Insert(Object);
					await Indexed.Task.WaitAsync(TimeSpan.FromSeconds(60));

					Indexed = new(TaskCreationOptions.RunContinuationsAsynchronously);
					Result.Add(Object);
				}
			}
			finally
			{
				Search.ObjectAddedToIndex -= ObjectIndexed;
			}

			return Result;
		}

		private static async Task Update(BlockTestClass Object)
		{
			await Database.Update(Object);
			await FullTextSearchModule.ProcessObjectUpdate(Object); // No event is raised, if the text has not been changed.
		}

		private static async Task Delete(BlockTestClass Object)
		{
			TaskCompletionSource Removed = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Task ObjectRemoved(object Sender, ObjectReferenceEventArgs e)
			{
				Removed.TrySetResult();
				return Task.CompletedTask;
			}

			Search.ObjectRemovedFromIndex += ObjectRemoved;
			try
			{
				await Database.Delete(Object);
				await Removed.Task.WaitAsync(TimeSpan.FromSeconds(60));
			}
			finally
			{
				Search.ObjectRemovedFromIndex -= ObjectRemoved;
			}
		}
	}
}