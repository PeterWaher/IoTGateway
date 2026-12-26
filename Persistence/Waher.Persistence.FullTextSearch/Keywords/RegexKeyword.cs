using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Persistence.Filters;
using Waher.Runtime.Collections;

namespace Waher.Persistence.FullTextSearch.Keywords
{
	/// <summary>
	/// Represents a wildcard keyword.
	/// </summary>
	public class RegexKeyword : Keyword
	{
		/// <summary>
		/// Maximum time spent on matching one token. Expressions can come from users, and it can take a very long time to evaluate some of
		/// them, even for short tokens.
		/// </summary>
		private const int maxTokenTimeMs = 1000;

		/// <summary>
		/// Represents a wildcard keyword.
		/// </summary>
		/// <param name="Expression">Keyword, as a regular expression.</param>
		public RegexKeyword(string Expression)
		{
			this.Expression = Expression;
			this.Parsed = new Regex(Expression, RegexOptions.IgnoreCase | RegexOptions.Singleline,
				TimeSpan.FromMilliseconds(maxTokenTimeMs));

			if (Expression.EndsWith(".*"))
			{
				string s = Expression.Substring(0, Expression.Length - 2);

				this.Ignore = string.IsNullOrEmpty(s) || FullTextSearchModule.IsStopWord(s);
			}
			else
				this.Ignore = false;

		}

		/// <summary>
		/// String representation of regex expression.
		/// </summary>
		public string Expression { get; }

		/// <summary>
		/// Keyword
		/// </summary>
		public Regex Parsed { get; }

		/// <summary>
		/// Order complexity (within category) of keyword
		/// </summary>
		public override int OrderComplexity => this.Expression.Length;

		/// <summary>
		/// If keyword should be ignored.
		/// </summary>
		public override bool Ignore { get; }

		/// <inheritdoc/>
		public override bool Equals(object obj)
		{
			return obj is RegexKeyword k && this.Expression == k.Expression;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return this.Expression;
		}

		/// <summary>
		/// Gets available token references.
		/// </summary>
		/// <param name="Process">Current search process.</param>
		/// <returns>Enumerable set of token references.</returns>
		public override async Task<IEnumerable<KeyValuePair<string, TokenReferences>>> GetTokenReferences(SearchProcess Process)
		{
			string Preamble = FilterFieldLikeRegEx.GetRegExConstantPrefix(this.Expression, this.Parsed);
			ChunkedList<KeyValuePair<string, TokenReferences>> Result = new ChunkedList<KeyValuePair<string, TokenReferences>>();

			if (string.IsNullOrEmpty(Preamble))
			{
				string[] Keys = await Process.Index.GetKeysAsync();

				foreach (string Key in Keys)
				{
					if (GetToken(Key) != Key)
						continue;	// Older blocks are loaded together with the newest block of the token.

					if (Process.IsMatch(Key, this.Parsed))
					{
						foreach (KeyValuePair<string, object> P in await Process.Index.GetEntriesAsync(Key, Key + "!"))
						{
							if (P.Value is TokenReferences References && GetToken(P.Key) == Key)
								Result.Add(new KeyValuePair<string, TokenReferences>(Key, References));
						}
					}
				}
			}
			else
			{
				KeyValuePair<string, object>[] Records = await Process.Index.GetEntriesAsync(Preamble, GetUpperLimit(Preamble));

				foreach (KeyValuePair<string, object> Rec in Records)
				{
					string Token = GetToken(Rec.Key);
					if (Process.IsMatch(Token, this.Parsed) && Rec.Value is TokenReferences References)
						Result.Add(new KeyValuePair<string, TokenReferences>(Token, References));
				}
			}

			return Result;
		}

		/// <summary>
		/// Gets the token of a record in the index. References to a token are stored in multiple blocks, if there are many. The key of the
		/// newest block is the token itself. The keys of older blocks consist of the token, a space and the number of the block.
		/// </summary>
		/// <param name="Key">Key of record in the index.</param>
		/// <returns>Token</returns>
		internal static string GetToken(string Key)
		{
			int i = Key.LastIndexOf(' ');

			if (i > 0 && uint.TryParse(Key.Substring(i + 1), out uint _))
				return Key.Substring(0, i);
			else
				return Key;
		}

		/// <summary>
		/// Gets an upper limit for all tokens that begin with a given prefix.
		/// </summary>
		/// <param name="Prefix">Prefix. Cannot be empty.</param>
		/// <returns>Exclusive upper limit, or null if there is none.</returns>
		internal static string GetUpperLimit(string Prefix)
		{
			// Tokens are sorted by the rules of the current culture, not by character codes. ({ is sorted before a, for example,
			// even though it follows z in Unicode.) U+FFFF is defined to be sorted after all other characters. On UWP, U+FA6C is.

			string Limit = Prefix + "\uFFFF\uFA6C";

			// Some cultures sort pairs of characters as separate letters, after all other strings beginning with the first of them.
			// (Examples: aa in Danish and Norwegian, ch in Czech.) If the prefix can end inside such a pair, the limit of a shorter
			// prefix is used.

			foreach (char ch in "abcdefghijklmnopqrstuvwxyz'ħž")
			{
				if (string.Compare(Prefix + ch, Limit, StringComparison.CurrentCulture) >= 0)
					return Prefix.Length == 1 ? null : GetUpperLimit(Prefix.Substring(0, Prefix.Length - 1));
			}

			return Limit;
		}
	}
}
