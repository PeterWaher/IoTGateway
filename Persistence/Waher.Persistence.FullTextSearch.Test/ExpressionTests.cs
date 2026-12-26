using Waher.Persistence.FullTextSearch.Keywords;

namespace Waher.Persistence.FullTextSearch.Test
{
	/// <summary>
	/// Tests searches with regular expressions and wildcards. They can come from users, and some of them take a very long time to evaluate.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class ExpressionTests
	{
		private const string IndexCollection = "Expressions";

		private static IPersistentDictionary? index;

		[ClassInitialize]
		public static async Task ClassInitialize(TestContext _)
		{
			index = await Database.GetDictionary(IndexCollection);
			await index.ClearAsync();

			foreach (string Token in new string[] { "kilroy", "fitzroy", "roy", "royal", new('a', 64) })
				await index.AddAsync(Token, new TokenReferences());
		}

		[TestMethod]
		[DataRow("[a-z]*roy", "fitzroy, kilroy, roy")]
		[DataRow("roy[a-z]*", "roy, royal")]
		[DataRow("[a-z]{3}", "roy")]
		[DataRow("(a+)+", "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
		[DataRow("x+", "")]
		public async Task Test_01_Expressions(string Expression, string Expected)
		{
			Assert.AreEqual(Expected, await GetTokens(new RegexKeyword(Expression)));
		}

		[TestMethod]
		[DataRow("*roy", "fitzroy, kilroy, roy")]
		[DataRow("roy*", "roy, royal")]
		[DataRow("*l*", "kilroy, royal")]
		public async Task Test_02_Wildcards(string Keyword, string Expected)
		{
			Assert.AreEqual(Expected, await GetTokens(new WildcardKeyword(Keyword, "*")));
		}

		[TestMethod]
		[DataRow("([a-z]+)+!")]
		[DataRow("a(a+)+!")]
		[DataRow("(.*)*(.*)*(.*)*!")]
		[Timeout(30000)]
		public async Task Test_03_SlowExpressions(string Expression)
		{
			TimeoutException ex = await Assert.ThrowsExactlyAsync<TimeoutException>(() => GetTokens(new RegexKeyword(Expression)));

			Assert.AreEqual("Expression takes too long to evaluate: " + Expression, ex.Message);
		}

		private static async Task<string> GetTokens(Keyword Keyword)
		{
			IEnumerable<KeyValuePair<string, TokenReferences>> Found = await Keyword.GetTokenReferences(new SearchProcess(index, IndexCollection));

			return string.Join(", ", Found.Select(P => P.Key).Order(StringComparer.Ordinal));
		}
	}
}
