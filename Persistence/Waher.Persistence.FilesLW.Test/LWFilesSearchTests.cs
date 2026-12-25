using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Waher.Persistence.Files.Statistics;
using Waher.Persistence.Filters;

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
	/// Tests that searches find the expected objects in both directions, regardless of where in a block they start, and how much
	/// space is left in the block.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesSearchTests
	{
		private const string Folder = "DataSearch";

		private FilesProvider provider;

		[TestInitialize]
		public void TestInitialize()
		{
			DeleteFolder();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.provider is not null)
				await this.provider.DisposeAsync();

			DeleteFolder();
		}

		private static void DeleteFolder()
		{
			if (Directory.Exists(Folder))
				Directory.Delete(Folder, true);
		}

		/// <summary>
		/// Searches for texts of varying length, some of which are the same. With these seeds, one block in the index has 0, 2, 3 and 1
		/// bytes left, respectively. Texts only contain digits, so they are sorted in the same way in all cultures.
		/// </summary>
		/// <param name="Seed">Identifies the sequence of texts.</param>
		[TestMethod]
		[DataRow(34)]
		[DataRow(88)]
		[DataRow(193)]
		[DataRow(511)]
		public async Task DBFiles_Search_01_TextsOfVaryingLength(int Seed)
		{
			Random Random = new(Seed);
			List<SizedObject> Objects = [];

			await this.CreateProvider(1024);
			await this.CreateTextIndex();

			for (int i = 0; i < 100; i++)
			{
				SizedObject Object = new()
				{
					Text = i % 10 == 9 ? Objects[Random.Next(i)].Text : CreateText()
				};

				Objects.Add(Object);
				await this.provider.Insert(Object);
			}

			foreach (string Text in Objects.Select(Object => Object.Text).Distinct())
			{
				await this.SearchText(Objects, Text);
				await this.SearchText(Objects, Text + "0");
			}

			string CreateText()
			{
				StringBuilder sb = new();
				int Length = Random.Next(1, 41);

				while (sb.Length < Length)
					sb.Append(Random.Next(10));

				return sb.ToString();
			}
		}

		/// <summary>
		/// Searches for texts in an index consisting of one block, with a given number of bytes left after the last object. A link to
		/// another block requires four bytes.
		/// </summary>
		/// <param name="BytesLeft">Number of bytes left.</param>
		[TestMethod]
		[DataRow(0)]
		[DataRow(1)]
		[DataRow(2)]
		[DataRow(3)]
		[DataRow(4)]
		[DataRow(5)]
		public async Task DBFiles_Search_02_BytesLeftInIndex(int BytesLeft)
		{
			SizedObject[] Objects = await this.FillBlock(true, BytesLeft);

			foreach (SizedObject Object in Objects)
			{
				await this.SearchText(Objects, Object.Text);
				await this.SearchText(Objects, Object.Text + "0");
			}
		}

		/// <summary>
		/// Searches for Object IDs in a file consisting of one block, with a given number of bytes left after the last object.
		/// </summary>
		/// <param name="BytesLeft">Number of bytes left.</param>
		[TestMethod]
		[DataRow(0)]
		[DataRow(1)]
		[DataRow(2)]
		[DataRow(3)]
		[DataRow(4)]
		[DataRow(5)]
		public async Task DBFiles_Search_03_BytesLeftInFile(int BytesLeft)
		{
			SizedObject[] Objects = await this.FillBlock(false, BytesLeft);

			for (int i = 1; i <= 2 * Objects.Length + 1; i++)
				await this.SearchObjectId(Objects, CreateId(i));
		}

		/// <summary>
		/// Searches for values that have been saved in increasing order.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Search_04_IncreasingValues()
		{
			SlowObject[] Objects = await this.CreateIncreasingValues();

			for (int Value = -1; Value <= 2 * Objects.Length; Value++)
				await this.SearchValue(Objects, "Value", Object => Object.Value, Object => Object.ObjectId, Value, 2);
		}

		/// <summary>
		/// Searches for ranges of values that have been saved in increasing order.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Search_05_Ranges()
		{
			SlowObject[] Objects = await this.CreateIncreasingValues();

			for (int To = -1; To <= 2 * Objects.Length; To++)
			{
				int From = To - 3;
				SlowObject[] Expected = [.. Objects.Where(Object => Object.Value >= From && Object.Value <= To)];
				FilterAnd Filter = new(new FilterFieldGreaterOrEqualTo("Value", From), new FilterFieldLesserOrEqualTo("Value", To));

				await this.AssertFound(Expected, Object => Object.Value, Object => Object.ObjectId, int.MaxValue, Filter, "Value");
				await this.AssertFound([.. Expected.Reverse()], Object => Object.Value, Object => Object.ObjectId, int.MaxValue, Filter, "-Value");
			}
		}

		/// <summary>
		/// Finds all objects, one page at a time. Each page starts where the previous one ended.
		/// </summary>
		/// <param name="SortOrder">Sort order.</param>
		/// <param name="PageSize">Number of objects in each page.</param>
		[TestMethod]
		[DataRow("Value", 1)]
		[DataRow("Value", 73)]
		[DataRow("-Value", 1)]
		[DataRow("-Value", 73)]     // The second page starts with the last object in the first block.
		public async Task DBFiles_Search_06_Pages(string SortOrder, int PageSize)
		{
			SlowObject[] Objects = await this.CreateIncreasingValues();

			await this.AssertPagesFound(Objects, Object => Object.Value, PageSize, null, SortOrder);
		}

		/// <summary>
		/// Searches for Object IDs in a file consisting of several blocks.
		/// </summary>
		/// <param name="BlockSize">Block size</param>
		[TestMethod]
		[DataRow(1024)]
		[DataRow(8192)]
		public async Task DBFiles_Search_07_ObjectIds(int BlockSize)
		{
			SizedObject[] Objects = await this.CreateObjects(BlockSize, 100);

			for (int i = 1; i <= 2 * Objects.Length + 1; i++)
				await this.SearchObjectId(Objects, CreateId(i));

			await this.SearchObjectId(Objects, Guid.Empty);
			await this.SearchObjectId(Objects, new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"));
		}

		/// <summary>
		/// Searches for ranges of Object IDs, combined with a condition on another field.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Search_08_ObjectIdAndOtherField()
		{
			SizedObject[] Objects = await this.CreateObjects(1024, 50);
			FilterFieldGreaterThan Other = new("Text", Objects[10].Text);

			for (int i = 1; i <= 2 * Objects.Length + 1; i++)
			{
				Guid ObjectId = CreateId(i);

				await Search(Object => Object.ObjectId.CompareTo(ObjectId) < 0, new FilterFieldLesserThan("ObjectId", ObjectId));
				await Search(Object => Object.ObjectId.CompareTo(ObjectId) <= 0, new FilterFieldLesserOrEqualTo("ObjectId", ObjectId));
				await Search(Object => Object.ObjectId.CompareTo(ObjectId) >= 0, new FilterFieldGreaterOrEqualTo("ObjectId", ObjectId));
				await Search(Object => Object.ObjectId.CompareTo(ObjectId) > 0, new FilterFieldGreaterThan("ObjectId", ObjectId));
			}

			async Task Search(Func<SizedObject, bool> InRange, Filter Range)
			{
				SizedObject[] Expected = [.. Objects.Skip(11).Where(InRange)];

				foreach (Filter Filter in new Filter[] { new FilterAnd(Range, Other), new FilterAnd(Other, Range) })
				{
					await this.AssertFound(Expected, Object => Object.ObjectId, Object => Object.ObjectId, int.MaxValue, Filter, "ObjectId");
					await this.AssertFound([.. Expected.Reverse()], Object => Object.ObjectId, Object => Object.ObjectId, int.MaxValue, Filter, "-ObjectId");
				}
			}
		}

		/// <summary>
		/// Finds ranges of Object IDs, one page at a time.
		/// </summary>
		/// <param name="SortOrder">Sort order.</param>
		/// <param name="PageSize">Number of objects in each page.</param>
		[TestMethod]
		[DataRow("ObjectId", 1)]
		[DataRow("ObjectId", 7)]
		[DataRow("-ObjectId", 1)]
		[DataRow("-ObjectId", 7)]
		public async Task DBFiles_Search_09_ObjectIdPages(string SortOrder, int PageSize)
		{
			SizedObject[] Objects = await this.CreateObjects(1024, 50);
			Guid ObjectId = Objects[30].ObjectId;

			await Search(Objects, null);
			await Search(Objects[..30], new FilterFieldLesserThan("ObjectId", ObjectId));
			await Search(Objects[..31], new FilterFieldLesserOrEqualTo("ObjectId", ObjectId));
			await Search(Objects[30..], new FilterFieldGreaterOrEqualTo("ObjectId", ObjectId));
			await Search(Objects[31..], new FilterFieldGreaterThan("ObjectId", ObjectId));

			Task Search(SizedObject[] Expected, Filter Filter)
			{
				return this.AssertPagesFound(Expected, Object => Object.ObjectId, PageSize, Filter, SortOrder);
			}
		}

		/// <summary>
		/// Searches for objects, when there is an empty block that is not the last one of its parent block. Deleted objects can leave
		/// such blocks behind.
		/// </summary>
		/// <param name="Lengths">Lengths of the texts of the objects created.</param>
		/// <param name="Deleted">Numbers of objects to delete, in order.</param>
		[TestMethod]
		[DataRow(new int[] { 250, 300, 450, 250, 450, 450, 300, 350, 450 }, new int[] { 3, 8, 6, 1, 5, 9, 4, 7 })]
		[DataRow(new int[] { 400, 450, 350, 350, 450, 200, 200, 200, 250, 300, 200, 400, 350, 400 }, new int[] { 8, 5, 9, 12, 13, 10, 3, 7 })]
		public async Task DBFiles_Search_10_EmptyBlocks(int[] Lengths, int[] Deleted)
		{
			await this.CreateProvider(1024);

			ObjectBTreeFile File = await this.provider.GetFile("SizedObjects");
			IndexBTreeFile Index = await this.CreateTextIndex();
			SizedObject[] Objects = CreateObjects(Lengths);

			foreach (SizedObject Object in Objects)
				await this.provider.Insert(Object);

			foreach (int Nr in Deleted)
				await this.provider.Delete(Objects[Nr - 1]);

			await File.BeginRead();
			try
			{
				KeyValuePair<FileStatistics, Dictionary<Guid, bool>> P = await File.ComputeStatisticsLocked();
				FileStatistics IndexStatistics = await Index.ComputeStatisticsLocked(P.Value);

				Assert.AreEqual(0u, P.Key.MinObjectsPerBlock, "No empty block in file.");
				Assert.AreEqual(0u, IndexStatistics.MinObjectsPerBlock, "No empty block in index.");
			}
			finally
			{
				await File.EndRead();
			}

			SizedObject[] Left = [.. Objects.Where((_, i) => !Deleted.Contains(i + 1))];

			await this.SearchAll(Left);

			foreach (SizedObject Object in Objects)
			{
				await this.SearchObjectId(Left, Object.ObjectId);
				await this.SearchText(Left, Object.Text);
			}
		}

		/// <summary>
		/// Deletes random objects, one at a time, and searches for the objects that are left.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Search_11_RandomDeletes()
		{
			await this.CreateProvider(1024);

			ObjectBTreeFile File = await this.provider.GetFile("SizedObjects");
			await this.CreateTextIndex();

			for (int Seed = 1; Seed <= 50; Seed++)
			{
				Random Random = new(Seed);
				List<SizedObject> Objects = [.. CreateObjects([.. Enumerable.Range(0, Random.Next(9, 36)).Select(_ => Random.Next(200, 451))])];

				await File.ClearAsync();
				await this.provider.Insert(Objects);

				while (Objects.Count > 0)
				{
					SizedObject Object = Objects[Random.Next(Objects.Count)];

					Objects.Remove(Object);
					await this.provider.Delete(Object);

					await this.SearchAll(Objects);
				}
			}
		}

		private async Task CreateProvider(int BlockSize)
		{
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", BlockSize, 10000, 8192, Encoding.UTF8, 10000);
		}

		private async Task<IndexBTreeFile> CreateTextIndex()
		{
			ObjectBTreeFile File = await this.provider.GetFile("SizedObjects");
			return await this.provider.GetIndexFile(File, RegenerationOptions.DontRegenerate, "Text");
		}

		/// <summary>
		/// Creates an Object ID. Object IDs are sorted in the same order as the numbers.
		/// </summary>
		/// <param name="Nr">Object number.</param>
		/// <returns>Object ID</returns>
		private static Guid CreateId(int Nr)
		{
			return new Guid(1, (short)(Nr >> 16), (short)Nr, 0, 0, 0, 0, 0, 0, 0, 1);
		}

		/// <summary>
		/// Creates objects with even numbers, in increasing order. Blocks have the same size as in the gateway. The first block in the
		/// index is filled completely with 327 objects, and has three bytes left. The remaining 73 objects follow after it.
		/// </summary>
		/// <returns>Objects, in order.</returns>
		private async Task<SlowObject[]> CreateIncreasingValues()
		{
			SlowObject[] Objects = [.. Enumerable.Range(0, 400).Select(i => new SlowObject() { Value = 2 * i })];

			await this.CreateProvider(8192);

			foreach (SlowObject Object in Objects)
				await this.provider.Insert(Object);

			return Objects;
		}

		/// <summary>
		/// Creates objects of different sizes, and stores them in random order.
		/// </summary>
		/// <param name="BlockSize">Block size</param>
		/// <param name="NrObjects">Number of objects</param>
		/// <returns>Objects, in order. Their Object IDs have even numbers.</returns>
		private async Task<SizedObject[]> CreateObjects(int BlockSize, int NrObjects)
		{
			Random Random = new(1);
			SizedObject[] Objects = CreateObjects([.. Enumerable.Range(0, NrObjects).Select(_ => Random.Next(3, 400))]);

			await this.CreateProvider(BlockSize);
			await this.provider.Insert(Objects.OrderBy(_ => Random.Next()).ToArray());

			return Objects;
		}

		/// <summary>
		/// Creates objects of given sizes.
		/// </summary>
		/// <param name="Lengths">Lengths of the texts of the objects.</param>
		/// <returns>Objects. Both texts and Object IDs are in order. Object IDs have even numbers.</returns>
		private static SizedObject[] CreateObjects(int[] Lengths)
		{
			return [.. Lengths.Select((Length, i) => new SizedObject()
			{
				ObjectId = CreateId(2 * i + 2),
				Text = i.ToString("D3").PadRight(Length, '1')
			})];
		}

		/// <summary>
		/// Fills a block with objects.
		/// </summary>
		/// <param name="InIndex">If the block is in the index (true) or in the object file (false).</param>
		/// <param name="BytesLeft">Number of bytes to leave after the last object.</param>
		/// <returns>Objects, in order. Their Object IDs have even numbers.</returns>
		private async Task<SizedObject[]> FillBlock(bool InIndex, int BytesLeft)
		{
			const int DefaultLength = 40;

			await this.CreateProvider(1024);

			ObjectBTreeFile File = await this.provider.GetFile("SizedObjects");
			IndexBTreeFile Index = await this.CreateTextIndex();
			List<SizedObject> Objects = [];
			int Empty = await GetBytesLeft();

			await Insert(DefaultLength);

			int Left = await GetBytesLeft();
			int ObjectSize = Empty - Left;

			while (Left > 2 * ObjectSize)
			{
				await Insert(DefaultLength);
				Left = await GetBytesLeft();
			}

			await Insert(DefaultLength + Left - ObjectSize - BytesLeft);
			Assert.AreEqual(BytesLeft, await GetBytesLeft());

			return [.. Objects];

			async Task Insert(int Length)
			{
				SizedObject Object = new()
				{
					ObjectId = CreateId(2 * Objects.Count + 2),
					Text = Objects.Count.ToString("D3").PadRight(Length, '1')
				};

				Objects.Add(Object);
				await this.provider.Insert(Object);
			}

			async Task<int> GetBytesLeft()
			{
				await File.BeginRead();
				try
				{
					KeyValuePair<FileStatistics, Dictionary<Guid, bool>> P = await File.ComputeStatisticsLocked();
					FileStatistics Statistics = InIndex ? await Index.ComputeStatisticsLocked(P.Value) : P.Key;

					Assert.AreEqual(1u, Statistics.NrBlocks);
					return (int)Statistics.NrBytesUnused;
				}
				finally
				{
					await File.EndRead();
				}
			}
		}

		private Task SearchText(IEnumerable<SizedObject> Objects, string Text)
		{
			return this.SearchValue(Objects, "Text", Object => Object.Text, Object => Object.ObjectId, Text, int.MaxValue);
		}

		private Task SearchObjectId(IEnumerable<SizedObject> Objects, Guid ObjectId)
		{
			return this.SearchValue(Objects, "ObjectId", Object => Object.ObjectId, Object => Object.ObjectId, ObjectId, int.MaxValue);
		}

		/// <summary>
		/// Searches for all objects, sorted by Object ID and by text, in both directions.
		/// </summary>
		/// <param name="Objects">All objects in the collection. Both texts and Object IDs are in order.</param>
		private async Task SearchAll(IEnumerable<SizedObject> Objects)
		{
			SizedObject[] Expected = [.. Objects];
			SizedObject[] Reversed = [.. Expected.Reverse()];

			await this.AssertFound(Expected, Object => Object.ObjectId, Object => Object.ObjectId, int.MaxValue, null, "ObjectId");
			await this.AssertFound(Reversed, Object => Object.ObjectId, Object => Object.ObjectId, int.MaxValue, null, "-ObjectId");
			await this.AssertFound(Expected, Object => Object.Text, Object => Object.ObjectId, int.MaxValue, null, "Text");
			await this.AssertFound(Reversed, Object => Object.Text, Object => Object.ObjectId, int.MaxValue, null, "-Text");
		}

		/// <summary>
		/// Searches for a value using all comparison operators, in both directions, and without a sort order.
		/// </summary>
		/// <typeparam name="T">Type of objects to search for.</typeparam>
		/// <param name="Objects">All objects in the collection.</param>
		/// <param name="FieldName">Name of field.</param>
		/// <param name="GetField">Gets the value of the field.</param>
		/// <param name="GetId">Gets the Object ID.</param>
		/// <param name="Value">Value to search for.</param>
		/// <param name="MaxCount">Maximum number of objects to find.</param>
		private async Task SearchValue<T>(IEnumerable<T> Objects, string FieldName, Func<T, IComparable> GetField, Func<T, Guid> GetId,
			IComparable Value, int MaxCount)
			where T : class
		{
			T[] Sorted = [.. Objects.OrderBy(GetField)];

			await Search(new FilterFieldLesserThan(FieldName, Value), i => i < 0);
			await Search(new FilterFieldLesserOrEqualTo(FieldName, Value), i => i <= 0);
			await Search(new FilterFieldEqualTo(FieldName, Value), i => i == 0);
			await Search(new FilterFieldGreaterOrEqualTo(FieldName, Value), i => i >= 0);
			await Search(new FilterFieldGreaterThan(FieldName, Value), i => i > 0);

			async Task Search(Filter Filter, Predicate<int> Matches)
			{
				T[] Expected = [.. Sorted.Where(Object => Matches(GetField(Object).CompareTo(Value)))];

				await this.AssertFound(Expected, GetField, GetId, MaxCount, Filter, FieldName);
				await this.AssertFound([.. Expected.Reverse()], GetField, GetId, MaxCount, Filter, "-" + FieldName);
				await this.AssertFound(Expected, GetField, GetId, MaxCount, Filter);
			}
		}

		/// <summary>
		/// Performs a search, and checks the result.
		/// </summary>
		/// <typeparam name="T">Type of objects to search for.</typeparam>
		/// <param name="Expected">All objects matching the filter, in the expected order.</param>
		/// <param name="GetField">Gets the value objects are sorted by. Objects with the same value can be found in any order.</param>
		/// <param name="GetId">Gets the Object ID.</param>
		/// <param name="MaxCount">Maximum number of objects to find.</param>
		/// <param name="Filter">Filter</param>
		/// <param name="SortOrder">Sort order. If empty, objects can be found in any order.</param>
		private async Task AssertFound<T>(T[] Expected, Func<T, IComparable> GetField, Func<T, Guid> GetId, int MaxCount, Filter Filter,
			params string[] SortOrder)
			where T : class
		{
			int Limit = Math.Min(MaxCount, Expected.Length + 1);    // Stops searches that would never end.
			T[] Found = [.. await this.provider.Find<T>(0, Limit, Filter, SortOrder)];
			string Message = "Filter: " + Filter + ", sort order: " + string.Join(", ", SortOrder);

			Assert.HasCount(Math.Min(MaxCount, Expected.Length), Found, Message);

			if (SortOrder.Length > 0)
				CollectionAssert.AreEqual(Expected.Take(Found.Length).Select(GetField).ToArray(), Found.Select(GetField).ToArray(), Message);

			Guid[] ObjectIds = [.. Found.Select(GetId)];

			CollectionAssert.AllItemsAreUnique(ObjectIds, Message);
			CollectionAssert.IsSubsetOf(ObjectIds, Expected.Select(GetId).ToArray(), Message);
		}

		/// <summary>
		/// Finds objects one page at a time, and checks the result. Each page starts where the previous one ended.
		/// </summary>
		/// <typeparam name="T">Type of objects to search for.</typeparam>
		/// <param name="Expected">All objects matching the filter, in ascending order.</param>
		/// <param name="GetField">Gets the value objects are sorted by. All values are different.</param>
		/// <param name="PageSize">Number of objects in each page.</param>
		/// <param name="Filter">Filter. Can be null.</param>
		/// <param name="SortOrder">Sort order.</param>
		private async Task AssertPagesFound<T>(T[] Expected, Func<T, IComparable> GetField, int PageSize, Filter Filter, string SortOrder)
			where T : class
		{
			List<T> Found = [];
			IPage<T> Page = await this.provider.FindFirst<T>(PageSize, Filter, SortOrder);

			Found.AddRange(Page.Items);

			while (Page.More && Found.Count <= Expected.Length)
			{
				Page = await this.provider.FindNext(Page);
				Found.AddRange(Page.Items);
			}

			if (SortOrder.StartsWith('-'))
				Found.Reverse();

			CollectionAssert.AreEqual(Expected.Select(GetField).ToArray(), Found.Select(GetField).ToArray(), "Filter: " + Filter);
		}
	}
}
