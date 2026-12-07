using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.Attributes;
using Waher.Persistence.Filters;
using Waher.Persistence.Processors;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[DoNotParallelize]
	public class RegularExpressionTests : MongoDBTestBase
	{
		[TestMethod]
		public async Task Test_01_MatchesUseTheEntireFirstDotNetMatch()
		{
			string[] Values = ["", "a", "ab", "aa", "b", "ab\nb", "ab\n", "é", "😀", "abb", "aaabbb", "i", "İ", "ı", null];
			Record[] Rows = Values.Select((Value, Rank) => new Record { Rank = Rank, Group = Value, Title = Value }).ToArray();
			await this.provider.Insert(Rows);

			string[] Patterns = [@"\Aab\z", "a", "a.*", "a|ab", "a+?", ".", "..", @"\p{Ll}+", "(?i)I",
				"[a-z-[b]]+", @"(?<open>a)+(?<-open>b)+(?(open)(?!))", "^ab$", ".*b.*", ".*", "(?s:.*)", "i.*", "[A-Z].*", ""];
			foreach (string Pattern in Patterns)
			{
				foreach (bool IgnoreCase in new bool[] { false, true })
				{
					string Field = IgnoreCase ? nameof(Record.Title) : nameof(Record.Group);
					Regex Expression = new(Pattern, RegexOptions.Singleline | (IgnoreCase ? RegexOptions.IgnoreCase : RegexOptions.None));
					int[] Expected = Rows.Where(Row =>
					{
						if (Row.Group is null)
							return false;

						Match Match = Expression.Match(Row.Group);
						return Match.Success && Match.Index == 0 && Match.Length == Row.Group.Length;
					}).Select(Row => Row.Rank).ToArray();

					IEnumerable<Record> Found = await this.provider.Find<Record>(0, int.MaxValue, new FilterFieldLikeRegEx(Field, Pattern), "Rank");
					CollectionAssert.AreEqual(Expected, Found.Select(Row => Row.Rank).ToArray(), Field + " LIKE " + Pattern);
				}
			}
		}

		[TestMethod]
		public async Task Test_02_FilteringPrecedesOffsetsPagingProcessingAndDeletion()
		{
			Record[] Rows = new[] { "ab", "a", "aba", "a", "ab", "a", "aa", "a" }.Select((Value, Rank) => Row(Rank, Value)).ToArray();
			await this.provider.Insert(Rows);
			Filter Like = new FilterFieldLikeRegEx(nameof(Record.Group), "a|ab");
			Filter IncludeZero = new FilterOr(Like, new FilterFieldEqualTo(nameof(Record.Rank), 0));
			Filter ExcludeLast = new FilterAnd(IncludeZero, new FilterNot(new FilterFieldEqualTo(nameof(Record.Rank), 7)));

			CollectionAssert.AreEqual(new[] { 3, 5 }, (await this.provider.Find<Record>(2, 2, ExcludeLast, "Rank")).Select(Row => Row.Rank).ToArray());
			CollectionAssert.AreEqual(new[] { 0, 2, 4, 6 }, (await this.provider.Find<Record>(0, 10, new FilterNot(Like), "Rank")).Select(Row => Row.Rank).ToArray());

			IPage<Record> Page = await this.provider.FindFirst<Record>(2, Like, "Rank");
			CollectionAssert.AreEqual(new[] { 1, 3 }, Page.Items.Select(Row => Row.Rank).ToArray());
			Assert.IsTrue(Page.More);
			Page = await this.provider.FindNext(Page);
			CollectionAssert.AreEqual(new[] { 5, 7 }, Page.Items.Select(Row => Row.Rank).ToArray());
			Assert.IsFalse(Page.More);

			List<int> Processed = [];
			Assert.IsTrue(await this.provider.Process(new PredicateProcessor<Record>(Row =>
			{
				Processed.Add(Row.Rank);
				return true;
			}), 1, 2, Like, "Rank"));
			CollectionAssert.AreEqual(new[] { 3, 5 }, Processed.ToArray());

			IEnumerable<Record> Deleted = await this.provider.FindDelete<Record>(1, 2, Like, "Rank");
			CollectionAssert.AreEqual(new[] { 3, 5 }, Deleted.Select(Row => Row.Rank).ToArray());
			CollectionAssert.AreEqual(new[] { 0, 1, 2, 4, 6, 7 }, (await this.provider.Find<Record>(0, 10, "Rank")).Select(Row => Row.Rank).ToArray());
		}

		[TestMethod]
		public async Task Test_03_NestedAliasedAndUntypedValues()
		{
			Record[] Rows = [Row(10, "ab"), Row(11, "a")];
			Rows[0].Detail = new Detail { Value = "ab" };
			Rows[1].Detail = new Detail { Value = "a" };
			await this.provider.Insert(Rows);

			foreach (string FieldName in new[] { "Group", "g", "Detail.Value", "d.v" })
			{
				IEnumerable<Record> Found = await this.provider.Find<Record>(0, 10, new FilterFieldLikeRegEx(FieldName, "a|ab"));
				Assert.AreEqual(11, Found.Single().Rank, FieldName);
			}

			IEnumerable<object> Named = await this.provider.Find(Records, 0, 10, new FilterFieldLikeRegEx("g", "a|ab"));
			Assert.AreEqual(11, ((Record)Named.Single()).Rank);
			IEnumerable<GenericObject> Generic = await this.provider.Find<GenericObject>(Records, 0, 10, new FilterFieldLikeRegEx("g", "a|ab"));
			Assert.AreEqual(11, Generic.Single()["Rank"]);
			Assert.AreEqual(10, (await this.provider.Find<Record>(0, 10, new FilterFieldLikeRegEx("Rank", @"1[0]"))).Single().Rank);
		}
		public class CountedRecord
		{
			[ObjectId]
			public Guid Id;
			private string text;
			internal static int reads;

			public string Text
			{
				get
				{
					reads++;
					return this.text;
				}
				set => this.text = value;
			}
		}

		[TestMethod]
		public async Task Test_04_OnlyInexactCandidatesReadTheFieldAgain()
		{
			await this.provider.Insert(new[] { "a", "ab", "aa", "b" }.Select(Text => new CountedRecord { Text = Text }).ToArray());

			CountedRecord.reads = 0;
			Assert.HasCount(1, await this.provider.Find<CountedRecord>(0, 10, new FilterFieldLikeRegEx("Text", @"\Aa\z")));
			Assert.HasCount(3, await this.provider.Find<CountedRecord>(0, 10, new FilterFieldLikeRegEx("Text", "a.*")));
			Assert.AreEqual(0, CountedRecord.reads);

			Assert.HasCount(2, await this.provider.Find<CountedRecord>(0, 10, new FilterFieldLikeRegEx("Text", "a.+?")));
			Assert.AreEqual(3, CountedRecord.reads);
		}
		public class DefaultLabel
		{
			[ObjectId]
			public Guid Id;
			public long Sequence;
			[ShortName("label"), DefaultValue("Ab")]
			public CaseInsensitiveString Label = "Ab";
		}

		[TestMethod]
		public async Task Test_05_CompoundFiltersPreserveDefaultsAliasesAndIntegerPrecision()
		{
			const long First = 9007199254740992L;
			await this.provider.Insert(new DefaultLabel { Sequence = First, Label = "ab" },
				new DefaultLabel { Sequence = First + 1 }, new DefaultLabel { Sequence = First + 2, Label = "x" });

			foreach (string Field in new[] { "Label", "label" })
			{
				IEnumerable<DefaultLabel> Matches = await this.provider.Find<DefaultLabel>(0, 10, new FilterFieldLikeRegEx(Field, "ab|unused"), "Sequence");
				CollectionAssert.AreEqual(new[] { "ab", "Ab" }, Matches.Select(Item => Item.Label.Value).ToArray());
			}

			Filter One = new FilterOr(new FilterFieldEqualTo("Sequence", First + 1), new FilterFieldLikeRegEx("Label", "a(?!)"));
			Assert.AreEqual(First + 1, (await this.provider.Find<DefaultLabel>(0, 10, One)).Single().Sequence);
		}
	}
}
