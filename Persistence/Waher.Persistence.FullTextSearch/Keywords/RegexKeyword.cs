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
		/// Represents a wildcard keyword.
		/// </summary>
		/// <param name="Expression">Keyword, as a regular expression.</param>
		public RegexKeyword(string Expression)
		{
			this.Expression = Expression;
			this.Parsed = new Regex(Expression, RegexOptions.IgnoreCase | RegexOptions.Singleline);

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
					Match M = this.Parsed.Match(Key);
					if (M.Success && M.Index == 0 && M.Length == Key.Length)
					{
						foreach (KeyValuePair<string, object> P in await Process.Index.GetEntriesAsync(Key, Key + "!"))
						{
							if (P.Value is TokenReferences References)
								Result.Add(new KeyValuePair<string, TokenReferences>(P.Key, References));
						}
					}
				}
			}
			else
			{
				KeyValuePair<string, object>[] Records = await Process.Index.GetEntriesAsync(Preamble, GetUpperLimit(Preamble));

				foreach (KeyValuePair<string, object> Rec in Records)
				{
					Match M = this.Parsed.Match(Rec.Key);
					if (M.Success && M.Index == 0 && M.Length == Rec.Key.Length && Rec.Value is TokenReferences References)
						Result.Add(new KeyValuePair<string, TokenReferences>(Rec.Key, References));
				}
			}

			return Result;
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
