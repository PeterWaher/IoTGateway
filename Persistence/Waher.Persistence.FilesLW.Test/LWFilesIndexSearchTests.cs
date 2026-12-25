using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;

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
	/// Tests that searches find the same objects with an index as without. The same objects are stored in two collections, of
	/// which one has an index. Fields are named A, B, C and so on.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesIndexSearchTests
	{
		private const string Folder = "DataIndexSearch";
		private const string Indexed = "Indexed";
		private const string NotIndexed = "NotIndexed";

		private FilesProvider provider;

		[TestInitialize]
		public async Task TestInitialize()
		{
			DeleteFolder();

			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 1024, 10000, 8192, Encoding.UTF8, 10000);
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

		/// <summary>
		/// Objects are not included in an index, if their values are too long. With this block size, there is room for 501 bytes.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		[TestMethod]
		[DataRow("A")]
		[DataRow("-A")]
		public async Task DBFiles_IndexSearch_01_TextTooLong(string Index)
		{
			string Stored = new('b', 600);
			string NotStored = new('c', 600);

			await this.CreateObjects(Index, [["a"], ["b"], [Stored], ["c"], ["d"]]);

			foreach (string Text in new string[] { Stored, NotStored })
			{
				foreach (Filter Filter in Comparisons("A", Text))
				{
					await this.AssertSame(Filter);
					await this.AssertSame(Filter, "A");
					await this.AssertSame(Filter, "-A");
					await this.AssertSame(new FilterNot(Filter));
					await this.AssertSame(new FilterOr(Filter, new FilterFieldEqualTo("A", "a")));
				}

				await this.AssertSame(new FilterFieldLikeRegEx("A", Text + ".*"));
			}

			Assert.HasCount(1, await this.Find(Indexed, new FilterFieldEqualTo("A", Stored)));
			Assert.IsEmpty(await this.Find(Indexed, new FilterFieldEqualTo("A", NotStored)));
		}

		/// <summary>
		/// All objects are in the index, but the value to search for is too long for it.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		[TestMethod]
		[DataRow("A")]
		[DataRow("-A")]
		public async Task DBFiles_IndexSearch_02_TextTooLong_NoSuchObject(string Index)
		{
			await this.CreateObjects(Index, [["a"], ["b"], ["c"], ["d"]]);

			foreach (Filter Filter in Comparisons("A", new string('b', 600)))
			{
				await this.AssertSame(Filter);
				await this.AssertSame(Filter, "A");
				await this.AssertSame(Filter, "-A");
			}
		}

		/// <summary>
		/// Each value fits in the index, but not both.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_IndexSearch_03_CombinedValuesTooLong()
		{
			string Text = new('a', 300);

			await this.CreateObjects("A B", [["a", "a"], ["a", Text], [Text, "a"], [Text, Text]]);

			FilterAnd Filter = new(new FilterFieldEqualTo("A", Text), new FilterFieldEqualTo("B", Text));

			await this.AssertSame(Filter);
			await this.AssertSame(Filter, "A", "-B");
			Assert.HasCount(1, await this.Find(Indexed, Filter));
		}

		[TestMethod]
		public async Task DBFiles_IndexSearch_04_DeleteTextTooLong()
		{
			string Text = new('b', 600);

			await this.CreateObjects("A", [["a"], [Text], ["b"], [Text], ["c"]]);

			Assert.HasCount(2, await this.provider.FindDelete(Indexed, 0, int.MaxValue, new FilterFieldEqualTo("A", Text)));
			Assert.HasCount(3, await this.Find(Indexed, null));
			Assert.IsEmpty(await this.provider.FindDelete(Indexed, 0, int.MaxValue, new FilterFieldEqualTo("A", Text)));
		}

		/// <summary>
		/// Compares fields to values, in all combinations of up to three fields.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		[TestMethod]
		[DataRow("A")]
		[DataRow("-A")]
		[DataRow("A B C")]
		[DataRow("-A B C")]
		[DataRow("A -B C")]
		[DataRow("-A -B -C")]
		public async Task DBFiles_IndexSearch_05_Ranges(string Index)
		{
			await this.CreateObjects(Index,
				from A in Enumerable.Range(0, 5)
				from B in Enumerable.Range(0, 4)
				from C in Enumerable.Range(0, 3)
				select new object[] { A, B, C });

			foreach (Filter A in Comparisons("A", 2))
			{
				await this.AssertSame(A);
				await this.AssertSame(A, "A");
				await this.AssertSame(A, "-A");

				foreach (Filter A2 in Comparisons("A", 3))
					await this.AssertSame(new FilterAnd(A, A2));

				foreach (Filter B in Comparisons("B", 1))
				{
					await this.AssertSame(new FilterAnd(A, B));
					await this.AssertSame(new FilterAnd(A, B), "A", "B");
					await this.AssertSame(new FilterAnd(A, B), "-A", "B");
					await this.AssertSame(new FilterOr(A, B));

					foreach (Filter C in Comparisons("C", 1))
						await this.AssertSame(new FilterAnd(A, B, C));
				}
			}
		}

		/// <summary>
		/// Finds texts beginning with a prefix. Some characters are sorted last, or together with the character that follows.
		/// </summary>
		/// <param name="Culture">Texts are sorted differently in different cultures.</param>
		[TestMethod]
		[DataRow("en-US")]
		[DataRow("sv-SE")]
		[DataRow("da-DK")]
		[DataRow("cs-CZ")]
		[DataRow("hu-HU")]
		public async Task DBFiles_IndexSearch_06_Prefixes(string Culture)
		{
			string[] Prefixes = ["0", "9", "a", "A", "z", "Z", "å", "ä", "ö", "Ö", "é", "ü", "ß", "$", "~", ":", " ", "c", "aa", "ch", "dz"];
			string[] Suffixes = [string.Empty, "0", "9", "a", "h", "s", "z", "zs", "ö"];
			CultureInfo Bak = CultureInfo.CurrentCulture;

			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(Culture);
			try
			{
				await this.CreateObjects("A",
					from Prefix in Prefixes
					from Suffix in Suffixes
					select new object[] { "x" + Prefix + Suffix });

				foreach (string Prefix in Prefixes)
				{
					FilterFieldLikeRegEx Filter = new("A", Regex.Escape("x" + Prefix) + ".*");

					Assert.IsGreaterThanOrEqualTo(Suffixes.Length, (await this.Find(Indexed, Filter)).Length, Prefix);

					await this.AssertSame(Filter);
					await this.AssertSame(Filter, "A");
					await this.AssertSame(Filter, "-A");
					await this.AssertSame(Filter, "Nr");
					await this.AssertSame(new FilterAnd(Filter, new FilterFieldGreaterThan("Nr", 20)));
				}
			}
			finally
			{
				CultureInfo.CurrentCulture = Bak;
			}
		}

		/// <summary>
		/// Some objects lack a value, which is the same as having the value null.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		[TestMethod]
		[DataRow("A")]
		[DataRow("-A")]
		[DataRow("A B")]
		[DataRow("-A -B")]
		public async Task DBFiles_IndexSearch_07_MissingValues(string Index)
		{
			await this.CreateObjects(Index, [[1, 1], [null, 1], [2, null], [null, null], [1, 2], [3, 1]]);

			foreach (Filter A in Comparisons("A", null).Concat(Comparisons("A", 2)))
			{
				await this.AssertSame(A);
				await this.AssertSame(A, "A");
				await this.AssertSame(A, "-A");

				foreach (Filter B in Comparisons("B", null).Concat(Comparisons("B", 1)))
					await this.AssertSame(new FilterAnd(A, B));
			}
		}

		/// <summary>
		/// A condition that cannot use the index is combined with one that can.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		[TestMethod]
		[DataRow("A")]
		[DataRow("B")]
		[DataRow("A B")]
		[DataRow("B A")]
		public async Task DBFiles_IndexSearch_08_NotLike(string Index)
		{
			await this.CreateObjects(Index, [["abc", 1], ["bcd", 1], ["abd", 2], ["bce", 2]]);

			FilterNot NotLike = new(new FilterFieldLikeRegEx("A", "ab.*"));
			FilterAnd Filter = new(NotLike, new FilterFieldEqualTo("B", 1));

			await this.AssertSame(NotLike);
			await this.AssertSame(Filter);
			Assert.HasCount(1, await this.Find(Indexed, Filter));
		}

		/// <summary>
		/// Enumerations are sorted by name in an index, but compared by value in searches.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_IndexSearch_09_Enumerations()
		{
			Priority[] Priorities = Enum.GetValues<Priority>();

			await this.provider.AddIndex("PrioritizedObjects", ["Priority"]);

			foreach (Priority Priority in Priorities)
				await this.provider.Insert(new PrioritizedObject() { Priority = Priority });

			foreach (Priority Priority in Priorities)
			{
				await Search(new FilterFieldEqualTo("Priority", Priority), Found => Found == Priority);
				await Search(new FilterFieldLesserThan("Priority", Priority), Found => Found < Priority);
				await Search(new FilterFieldLesserOrEqualTo("Priority", Priority), Found => Found <= Priority);
				await Search(new FilterFieldGreaterThan("Priority", Priority), Found => Found > Priority);
				await Search(new FilterFieldGreaterOrEqualTo("Priority", Priority), Found => Found >= Priority);
			}

			async Task Search(Filter Filter, Func<Priority, bool> Matches)
			{
				IEnumerable<PrioritizedObject> Found = await this.provider.Find<PrioritizedObject>(0, int.MaxValue, Filter);
				CollectionAssert.AreEquivalent(Priorities.Where(Matches).ToArray(), Found.Select(Object => Object.Priority).ToArray(),
					Filter.ToString());
			}
		}

		/// <summary>
		/// Finds objects one page at a time. Many objects have the same values, and pages can end between them.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		/// <param name="SortOrder">Sort order</param>
		/// <param name="PageSize">Number of objects in each page.</param>
		[TestMethod]
		[DataRow("A", "A", 1)]
		[DataRow("A", "A", 7)]
		[DataRow("A", "-A", 1)]
		[DataRow("A", "-A", 7)]
		[DataRow("-A", "A", 7)]
		[DataRow("-A", "-A", 7)]
		[DataRow("A", "ObjectId", 7)]
		[DataRow("A", "-ObjectId", 7)]
		public async Task DBFiles_IndexSearch_10_Pages(string Index, string SortOrder, int PageSize)
		{
			await this.CreateObjects(Index, Enumerable.Range(0, 60).Select(i => new object[] { i % 4, i % 3 }));

			await this.AssertSamePages(PageSize, null, SortOrder);

			if (SortOrder.EndsWith("ObjectId"))
				return;

			foreach (Filter A in Comparisons("A", 2))
			{
				if (A is FilterFieldNotEqualTo)
					continue;   // Does not use the index. Objects are sorted after they have been found, which cannot be done in pages.

				await this.AssertSamePages(PageSize, A, SortOrder);
				await this.AssertSamePages(PageSize, new FilterAnd(A, new FilterFieldEqualTo("B", 1)), SortOrder);
			}
		}

		/// <summary>
		/// Finds objects one page at a time, using an index on both fields in the filter.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		/// <param name="SortOrder">Sort order</param>
		[TestMethod]
		[DataRow("B A", "A")]
		[DataRow("B A", "-A")]
		[DataRow("-B A", "A")]
		[DataRow("B -A", "-A")]
		public async Task DBFiles_IndexSearch_11_Pages_TwoFields(string Index, string SortOrder)
		{
			await this.CreateObjects(Index, Enumerable.Range(0, 60).Select(i => new object[] { i % 4, i % 3 }));

			FilterFieldEqualTo B = new("B", 1);

			await this.AssertSamePages(3, B, SortOrder);

			foreach (Filter A in Comparisons("A", 2))
				await this.AssertSamePages(3, new FilterAnd(A, B), SortOrder);
		}

		/// <summary>
		/// Performs random searches, using a random index.
		/// </summary>
		/// <param name="Seed">Identifies the sequence of searches.</param>
		[TestMethod]
		[DataRow(1)]
		[DataRow(2)]
		[DataRow(3)]
		[DataRow(4)]
		[DataRow(5)]
		[DataRow(6)]
		[DataRow(7)]
		[DataRow(8)]
		[DataRow(9)]
		[DataRow(10)]
		public async Task DBFiles_IndexSearch_12_RandomSearches(int Seed)
		{
			Random Random = new(Seed);
			string[] FieldNames = ["A", "B", "C"];
			string[] Index = CreateSortOrder(Random.Next(1, 4));

			await this.CreateObjects(string.Join(" ", Index), Enumerable.Range(0, 100).Select(_ => new object[]
			{
				CreateValue("A"),
				CreateValue("B"),
				CreateValue("C")
			}));

			for (int i = 0; i < 200; i++)
				await this.AssertSame(CreateFilter(2), CreateSortOrder(Random.Next(0, 3)));

			string[] CreateSortOrder(int NrFields)
			{
				return [.. FieldNames.
					OrderBy(_ => Random.Next()).
					Take(NrFields).
					Select(FieldName => Random.Next(2) == 0 ? FieldName : "-" + FieldName)];
			}

			object CreateValue(string FieldName)
			{
				if (Random.Next(20) == 0)
					return null;
				else if (FieldName == "B")
					return new string([.. Enumerable.Range(0, Random.Next(1, 4)).Select(_ => "aåz"[Random.Next(3)])]);
				else
					return Random.Next(6);
			}

			Filter CreateFilter(int Depth)
			{
				int Type = Random.Next(Depth == 0 ? 6 : 10);

				if (Type < 6)
				{
					string FieldName = FieldNames[Random.Next(3)];

					if (FieldName == "B" && Random.Next(3) == 0)
						return new FilterFieldLikeRegEx(FieldName, CreateValue(FieldName) + ".*");
					else
						return Comparisons(FieldName, CreateValue(FieldName))[Type];
				}
				else if (Type == 6)
					return new FilterNot(CreateFilter(Depth - 1));
				else if (Type == 7)
					return new FilterOr(CreateFilter(Depth - 1), CreateFilter(Depth - 1));
				else
					return new FilterAnd(CreateFilter(Depth - 1), CreateFilter(Depth - 1));
			}
		}

		/// <summary>
		/// Searches in an empty index, before and after it has contained objects.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_IndexSearch_13_NoObjects()
		{
			await this.CreateObjects("A -B", []);
			await AssertNothingFound();

			await this.CreateObjects("A -B", Enumerable.Range(0, 200).Select(i => new object[] { i, i }));
			Assert.HasCount(200, await this.provider.FindDelete(Indexed, 0, int.MaxValue, (Filter)null));
			await AssertNothingFound();

			async Task AssertNothingFound()
			{
				foreach (Filter A in Comparisons("A", 1))
				{
					Assert.IsEmpty(await this.Find(Indexed, A));
					Assert.IsEmpty(await this.Find(Indexed, A, "-A"));
					Assert.IsEmpty(await this.Find(Indexed, new FilterAnd(A, new FilterFieldGreaterThan("B", 1))));
				}
			}
		}

		/// <summary>
		/// Several indices begin with the fields in the filter, but only one of them has the requested sort order.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_IndexSearch_14_Pages_SeveralIndices()
		{
			await this.provider.AddIndex(Indexed, ["A", "B", "Nr"]);
			await this.CreateObjects("A B C", Enumerable.Range(0, 60).Select(i => new object[] { i % 2, i % 3, i % 5 }));

			await this.AssertSamePages(3, new FilterAnd(new FilterFieldEqualTo("A", 1), new FilterFieldEqualTo("B", 1)), "C");
		}

		/// <summary>
		/// Dates are compared by the points in time they represent. Dates without a time zone are in local time.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		[TestMethod]
		[DataRow("A")]
		[DataRow("-A")]
		[DataRow("A B")]
		public async Task DBFiles_IndexSearch_15_Dates(string Index)
		{
			const int NrDates = 60;
			object[] Dates = [.. Enumerable.Range(0, NrDates).Select(i => CreateDate(i, i % 4))];

			await this.CreateObjects(Index, Dates.Select((Date, i) => new object[] { Date, i % 3 }));

			for (int Kind = 0; Kind < 4; Kind++)
			{
				for (int i = 0; i < NrDates; i += 7)
				{
					Filter[] Filters = Comparisons("A", CreateDate(i, Kind));
					Predicate<int>[] Matches = [Nr => Nr == i, Nr => Nr != i, Nr => Nr < i, Nr => Nr <= i, Nr => Nr > i, Nr => Nr >= i];

					for (int j = 0; j < Filters.Length; j++)
					{
						int[] Expected = [.. Enumerable.Range(0, NrDates).Where(Nr => Matches[j](Nr)).Select(Nr => Nr + 1)];

						foreach (string Collection in new string[] { NotIndexed, Indexed })
						{
							CollectionAssert.AreEqual(Expected, GetValues(await this.Find(Collection, Filters[j], "A"), "Nr"),
								Collection + ", filter: " + Filters[j]);

							CollectionAssert.AreEqual(Expected.Reverse().ToArray(), GetValues(await this.Find(Collection, Filters[j], "-A"), "Nr"),
								Collection + ", filter: " + Filters[j] + ", descending");
						}

						for (int Nr = 0; Nr < NrDates; Nr++)
							Assert.AreEqual(Matches[j](Nr), ((FilterFieldValue)Filters[j]).Compare(Dates[Nr]), Filters[j] + ", value: " + Dates[Nr]);
					}
				}
			}
		}

		/// <summary>
		/// Creates a date.
		/// </summary>
		/// <param name="Nr">Number of half hours after midnight, universal time.</param>
		/// <param name="Kind">0 = universal time, 1 = local time, 2 = local time without time zone, 3 = with offset.</param>
		/// <returns>Date</returns>
		private static object CreateDate(int Nr, int Kind)
		{
			DateTime TP = new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc).AddMinutes(30 * Nr);

			return Kind switch
			{
				0 => (object)TP,
				1 => TP.ToLocalTime(),
				2 => DateTime.SpecifyKind(TP.ToLocalTime(), DateTimeKind.Unspecified),
				_ => new DateTimeOffset(TP).ToOffset(TimeSpan.FromHours(5))
			};
		}

		/// <summary>
		/// Creates the two collections.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		/// <param name="Objects">Values of the fields of each object. Null values are not stored.</param>
		private async Task CreateObjects(string Index, IEnumerable<object[]> Objects)
		{
			int Nr = 0;

			await this.provider.AddIndex(Indexed, Index.Split(' '));

			foreach (object[] Values in Objects)
			{
				List<KeyValuePair<string, object>> Properties = [new("Nr", ++Nr)];

				for (int i = 0; i < Values.Length; i++)
				{
					if (Values[i] is not null)
						Properties.Add(new(((char)('A' + i)).ToString(), Values[i]));
				}

				await this.provider.Insert(new GenericObject(Indexed, string.Empty, Guid.Empty, Properties));
				await this.provider.Insert(new GenericObject(NotIndexed, string.Empty, Guid.Empty, Properties));
			}
		}

		private static Filter[] Comparisons(string FieldName, object Value)
		{
			return
			[
				new FilterFieldEqualTo(FieldName, Value),
				new FilterFieldNotEqualTo(FieldName, Value),
				new FilterFieldLesserThan(FieldName, Value),
				new FilterFieldLesserOrEqualTo(FieldName, Value),
				new FilterFieldGreaterThan(FieldName, Value),
				new FilterFieldGreaterOrEqualTo(FieldName, Value)
			];
		}

		private async Task<GenericObject[]> Find(string Collection, Filter Filter, params string[] SortOrder)
		{
			return [.. await this.provider.Find<GenericObject>(Collection, 0, int.MaxValue, Filter, SortOrder)];
		}

		/// <summary>
		/// Checks that a search finds the same objects in both collections. If sorted, the values they are sorted by must have the
		/// same order. Objects with the same values can be found in any order.
		/// </summary>
		/// <param name="Filter">Filter</param>
		/// <param name="SortOrder">Sort order</param>
		private async Task AssertSame(Filter Filter, params string[] SortOrder)
		{
			GenericObject[] Expected = await this.Find(NotIndexed, Filter, SortOrder);
			GenericObject[] Found = await this.Find(Indexed, Filter, SortOrder);
			string Message = "Filter: " + Filter + ", sort order: " + string.Join(", ", SortOrder);

			CollectionAssert.AreEquivalent(GetValues(Expected, "Nr"), GetValues(Found, "Nr"), Message);

			foreach (string FieldName in SortOrder)
				CollectionAssert.AreEqual(GetValues(Expected, FieldName), GetValues(Found, FieldName), Message);
		}

		/// <summary>
		/// Checks that the same objects are found in the same order, when searching for them one page at a time.
		/// </summary>
		/// <param name="PageSize">Number of objects in each page.</param>
		/// <param name="Filter">Filter</param>
		/// <param name="SortOrder">Sort order</param>
		private async Task AssertSamePages(int PageSize, Filter Filter, params string[] SortOrder)
		{
			GenericObject[] Expected = await this.Find(Indexed, Filter, SortOrder);
			IPage<GenericObject> Page = await this.provider.FindFirst<GenericObject>(Indexed, PageSize, Filter, SortOrder);
			List<GenericObject> Found = [.. Page.Items];

			while (Page.More && Found.Count <= Expected.Length)
			{
				Page = await this.provider.FindNext(Page);
				Found.AddRange(Page.Items);
			}

			CollectionAssert.AreEqual(GetValues(Expected, "Nr"), GetValues(Found, "Nr"),
				"Filter: " + Filter + ", sort order: " + string.Join(", ", SortOrder));
		}

		private static object[] GetValues(IEnumerable<GenericObject> Objects, string FieldName)
		{
			return [.. Objects.Select(Object => Object[FieldName.TrimStart('-')])];
		}
	}
}
