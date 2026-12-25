using System.Globalization;
using Waher.Persistence.FullTextSearch.Keywords;
using Waher.Persistence.FullTextSearch.Test.Classes;

namespace Waher.Persistence.FullTextSearch.Test
{
	/// <summary>
	/// Tests that all words beginning with a prefix are found.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class PrefixTests
	{
		private const string Collection = "Prefixes";

		[ClassInitialize]
		public static async Task ClassInitialize(TestContext _)
		{
			await Database.Clear(Collection);
			await Database.Clear("FullTextSearchObjects");

			await (await Database.GetDictionary(Collection)).ClearAsync();

			await Insert("Perez", "Perezoso", "Pereira", "2019", "20190131", "2020", "Jazz", "Zz");
		}

		/// <summary>
		/// Finds words in the index. Words are sorted differently in different cultures: Some letters are sorted last, or together with
		/// the letter that follows.
		/// </summary>
		/// <param name="Culture">Culture</param>
		[TestMethod]
		[DataRow("en-US")]
		[DataRow("sv-SE")]
		[DataRow("es-CL")]
		[DataRow("da-DK")]
		[DataRow("cs-CZ")]
		[DataRow("hu-HU")]
		[DataRow("et-EE")]
		public async Task Test_01_Words(string Culture)
		{
			const string IndexCollection = "PrefixWords";
			string[] Letters = [.. "abcdefghijklmnopqrstuvwxyz0123456789æðøþß".Select(ch => ch.ToString())];
			string[] Words = [.. from Letter in Letters
				from Suffix in new string[] { string.Empty, "a", "h", "s", "z", "zs", "9" }
				select Letter + Suffix];
			CultureInfo Bak = CultureInfo.CurrentCulture;

			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(Culture);
			try
			{
				IPersistentDictionary Index = await Database.GetDictionary(IndexCollection);
				await Index.ClearAsync();

				foreach (string Word in Words)
					await Index.AddAsync(Word, new TokenReferences());

				foreach (string Prefix in Words)
				{
					string[] Expected = [.. Words.Where(Word => Word.StartsWith(Prefix, StringComparison.Ordinal))];

					await AssertFound(Expected, new WildcardKeyword(Prefix));
					await AssertFound(Expected, new RegexKeyword(Prefix + ".*"));
				}

				async Task AssertFound(string[] Expected, Keyword Keyword)
				{
					IEnumerable<KeyValuePair<string, TokenReferences>> Found =
						await Keyword.GetTokenReferences(new SearchProcess(Index, IndexCollection));

					CollectionAssert.AreEquivalent(Expected, Found.Select(P => P.Key).ToArray(), "Keyword: " + Keyword.ToString());
				}
			}
			finally
			{
				CultureInfo.CurrentCulture = Bak;
			}
		}

		/// <summary>
		/// Finds objects containing words that begin with a text.
		/// </summary>
		/// <param name="Search">Text to search for.</param>
		/// <param name="Expected">Texts of objects expected to be found.</param>
		[TestMethod]
		[DataRow("Per", new string[] { "Perez", "Perezoso", "Pereira" })]
		[DataRow("Perez", new string[] { "Perez", "Perezoso" })]
		[DataRow("/perez.*/", new string[] { "Perez", "Perezoso" })]
		[DataRow("Perezo", new string[] { "Perezoso" })]
		[DataRow("201", new string[] { "2019", "20190131" })]
		[DataRow("2019", new string[] { "2019", "20190131" })]
		[DataRow("Jazz", new string[] { "Jazz" })]
		[DataRow("Z", new string[] { "Zz" })]
		[DataRow("Perezz", new string[0])]
		public async Task Test_02_Objects(string Search, string[] Expected)
		{
			PrefixTestClass[] Found = await FullTextSearch.Search.FullTextSearch<PrefixTestClass>(Collection, 0, 10,
				FullTextSearchOrder.Relevance, FullTextSearch.Search.ParseKeywords(Search, true));

			CollectionAssert.AreEquivalent(Expected, Found.Select(Object => Object.Text).ToArray());
		}

		private static async Task Insert(params string[] Texts)
		{
			TaskCompletionSource<bool> Result = new();
			int NrLeft = Texts.Length;

			Task ObjectIndexed(object Sender, ObjectReferenceEventArgs e)
			{
				if (Interlocked.Decrement(ref NrLeft) == 0)
					Result.TrySetResult(true);

				return Task.CompletedTask;
			}

			Search.ObjectAddedToIndex += ObjectIndexed;
			try
			{
				foreach (string Text in Texts)
					await Database.Insert(new PrefixTestClass() { Text = Text });

				Task _ = Task.Delay(5000).ContinueWith((_) => Result.TrySetResult(false));

				Assert.IsTrue(await Result.Task, "Objects not indexed.");
			}
			finally
			{
				Search.ObjectAddedToIndex -= ObjectIndexed;
			}
		}
	}
}
