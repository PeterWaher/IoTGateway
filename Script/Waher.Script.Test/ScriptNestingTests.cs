using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text;
using System.Threading.Tasks;
using Waher.Script.Exceptions;

namespace Waher.Script.Test
{
	/// <summary>
	/// The script parser is recursive, and script can be received from others. Without a limit, a short text with many nested
	/// levels exhausts the stack, which terminates the process.
	/// </summary>
	[TestClass]
	public class ScriptNestingTests
	{
		private static string Nest(string Before, string Inner, string After, int Levels)
		{
			StringBuilder sb = new();

			sb.Insert(0, Before, Levels);
			sb.Append(Inner);
			sb.Insert(sb.Length, After, Levels);

			return sb.ToString();
		}

		[TestMethod]
		[DataRow("", "(", "1", ")", "")]
		[DataRow("", "(1+", "1", ")", "")]
		[DataRow("", "[", "1", "]", "")]
		[DataRow("", "[[", "1", "]]", "")]
		[DataRow("", "{", "1", "}", "")]
		[DataRow("", "{a:", "1", "}", "")]
		[DataRow("", "{b:1,a:", "1", "}", "")]
		[DataRow("", "{x in ", "a", ":x>1}", "")]
		[DataRow("", "[x in ", "a", ":x>1]", "")]
		[DataRow("", "abs(", "1", ")", "")]
		[DataRow("", "min(1,", "1", ")", "")]
		[DataRow("", "1+abs(", "1", ")", "")]
		[DataRow("", "a.b(", "1", ")", "")]
		[DataRow("", "a.(", "b", ")", "")]
		[DataRow("", "a[", "1", "]", "")]
		[DataRow("", "a?[", "1", "]", "")]
		[DataRow("", "(x->", "1", ")", "")]
		[DataRow("", "(a:=", "1", ")", "")]
		[DataRow("", "-(", "a", ")", "")]
		[DataRow("", "!(", "a", ")", "")]
		[DataRow("", "- ", "a", "", "")]
		[DataRow("", "!", "a", "", "")]
		[DataRow("", "NOT ", "a", "", "")]
		[DataRow("", "~", "a", "", "")]
		[DataRow("", "a:=", "1", "", "")]
		[DataRow("", "a+=", "1", "", "")]
		[DataRow("", "a ? 1 : ", "1", "", "")]
		[DataRow("", "a ?? ", "1", "", "")]
		[DataRow("", "a ??? ", "1", "", "")]
		[DataRow("", "if a then ", "1", "", "")]
		[DataRow("", "if a then 1 else ", "1", "", "")]
		[DataRow("", "do ", "1", " while a", "")]
		[DataRow("", "while a do ", "1", "", "")]
		[DataRow("", "for x:=1 to 2 do ", "1", "", "")]
		[DataRow("", "foreach x in y do ", "1", "", "")]
		[DataRow("", "try ", "1", " catch 1", "")]
		[DataRow("", "try 1 finally ", "1", "", "")]
		[DataRow("1 ", "(", "m", ")", "")]
		[DataRow("1 m/", "(", "s", ")", "")]
		[DataRow("", "<a>", "1", "</a>", "")]
		[DataRow("", "<a><(", "1", ")></a>", "")]
		[DataRow("", "<a b=(", "1", ")/>", "")]
		[DataRow("", "select a from (", "b", ")", "")]
		[DataRow("", "select a from b where a in (", "c", ")", "")]
		[DataRow("SELECT ?a WHERE { ", "{ ", "?a ?b ?c .", " }", " }")]
		[DataRow("SELECT ?a WHERE { ?a ?b ?c . ", "OPTIONAL { ?a ?b ?c . ", "?a ?b ?c .", " }", " }")]
		[DataRow("SELECT ?a WHERE { ", "{ ?a ?b ?c } UNION { ", "?a ?b ?c .", " }", " }")]
		[DataRow("SELECT ?a WHERE { ", "{ SELECT ?a WHERE { ", "?a ?b ?c .", " } }", " }")]
		[DataRow("SELECT ?a WHERE { ?a ?b ?c . ", "FILTER EXISTS { ?a ?b ?c . ", "?a ?b ?c .", " }", " }")]
		[DataRow("SELECT ?a WHERE { ?a ?b ?c . FILTER(", "(", "?c > 1", ")", ") }")]
		[DataRow("SELECT ?a WHERE { ?a ?b ?c . FILTER(", "!", "?c", "", ") }")]
		[DataRow("SELECT ?a WHERE { ?a ?b ?c . FILTER(", "ABS(", "?c", ")", " > 1) }")]
		[DataRow("SELECT ?a WHERE { ?a ?b ", "[ ?b ", "?c", " ]", " . }")]
		[DataRow("SELECT ?a WHERE { ?a ?b ", "( ", "?c", " )", " . }")]
		public void Test_01_Nested(string Prefix, string Before, string Inner, string After, string Suffix)
		{
			_ = new Expression(Prefix + Nest(Before, Inner, After, 20) + Suffix);

			foreach (int Levels in new int[] { Expression.MaxNestingDepth + 1, 20000 })
			{
				SyntaxException ex = Assert.ThrowsExactly<SyntaxException>(() =>
					new Expression(Prefix + Nest(Before, Inner, After, Levels) + Suffix));

				Assert.Contains("nested too deeply", ex.Message);
			}
		}

		[TestMethod]
		public async Task Test_02_NotNested()
		{
			// Long scripts are not limited, only nested ones.

			Assert.AreEqual(1000d, await Expression.EvalAsync("1" + Nest("+1", string.Empty, string.Empty, 999)));
			Assert.AreEqual(501d, await Expression.EvalAsync(Nest("(((((1)))))+", "1", string.Empty, 500)));
			Assert.AreEqual(2000d, await Expression.EvalAsync("a:=0;" + Nest("a:=a+1;", "a", string.Empty, 2000)));
			Assert.AreEqual(5000d, await Expression.EvalAsync("Sum([" + Nest("1,", "1", string.Empty, 4999) + "])"));
		}

		[TestMethod]
		public async Task Test_03_ElseIf()
		{
			StringBuilder sb = new("a:=40;");

			for (int i = 1; i <= 50; i++)
				sb.Append("if a=" + i.ToString() + " then " + (10 * i).ToString() + " else ");

			sb.Append('0');

			Assert.AreEqual(400d, await Expression.EvalAsync(sb.ToString()));
		}

		[TestMethod]
		public void Test_04_SparqlNotNested()
		{
			_ = new Expression("SELECT ?a WHERE { ?a ?b ?c . " + Nest("FILTER(?c > 1) ", string.Empty, string.Empty, 500) + "}");
			_ = new Expression("SELECT ?a WHERE { " + Nest("{ ?a ?b ?c } UNION ", "{ ?a ?b ?c }", string.Empty, 50) + " }");
		}
	}
}
