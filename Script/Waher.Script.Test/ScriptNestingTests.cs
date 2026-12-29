using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Script.Abstraction.Elements;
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

		/// <summary>
		/// Values can contain other values, to any depth. They can also contain themselves, as elements and members can be
		/// assigned. Processing them must not exhaust the stack.
		/// </summary>
		[TestMethod]
		[Timeout(60000)]
		[DataRow("A:=[['a','b'],['c','d']];A[0,0]:=A")]
		[DataRow("A:=['a','b'];A[0]:=A")]
		[DataRow("A:=['a','b'];B:=[A,'c'];A[0]:=B")]
		[DataRow("A:={'a':1};A.b:=A")]
		[DataRow("A:={'a':1};A['b']:=[A,A]")]
		[DataRow("A:=[1];foreach i in 1..20000 do A:=[A]")]
		[DataRow("A:=['a'];foreach i in 1..20000 do A:=[A,'b']")]
		[DataRow("A:=[['a','b'],['c','d']];foreach i in 1..20000 do A:=[[A,'b'],['c','d']]")]
		[DataRow("A:={'a':1};foreach i in 1..20000 do A:={'a':A}")]
		[DataRow("A:=[1];foreach i in 1..20000 do A:=[{'a':A},2]")]
		[DataRow("A:={1,2};foreach i in 1..20000 do A:={A,3}")]
		[DataRow("A:={1,2};foreach i in 1..20000 do A:=A union {i}")]
		[DataRow("A:={1,2};foreach i in 1..20000 do A:=A intersect {1,2}")]
		[DataRow("A:={1,2};foreach i in 1..20000 do A:=A\\{i}")]
		[DataRow("A:={x in R:x>0};foreach i in 1..20000 do A:={x in A:x>0}")]
		public async Task Test_05_NestedValues(string Definition)
		{
			Variables Variables = [];

			// Some values are processed already when they are created, such as the elements of sets.

			foreach (string Script in new string[] { Definition, "Str(A)", "Abs(A)", "-A", "A+'x'", "'x'+A", "A+1", "A=A", "[A,1]=[A,1]", "A.x",
				"1 in A", "Count(A)", "{A}", "foreach x in A do Str(x)", "<a b=(A)><(A)></a>", "Print(A)" })
			{
				try
				{
					await new Expression(Script).EvaluateAsync(Variables);
				}
				catch (Exception)
				{
					// The script can fail. It must not terminate the process.
				}
			}
		}

		/// <summary>
		/// Values leaving script, to be stored for instance, are checked, as methods processing them are often recursive.
		/// </summary>
		[TestMethod]
		[DataRow("A:=['a','b']", "A:=[A,'b']")]
		[DataRow("A:=[['a','b'],['c','d']]", "A:=[[A,'b'],['c','d']]")]
		[DataRow("A:={'a':1}", "A:={'a':A}")]
		[DataRow("A:={1}", "A:={A}")]
		public async Task Test_06_CheckNesting(string First, string Next)
		{
			Variables Variables = [];
			await new Expression(First).EvaluateAsync(Variables);

			for (int i = 1; i < Expression.MaxNestingDepth; i++)
				await new Expression(Next).EvaluateAsync(Variables);

			Expression.CheckNesting(Variables["A"]);

			await new Expression(Next).EvaluateAsync(Variables);

			ScriptException ex = Assert.ThrowsExactly<ScriptException>(() => Expression.CheckNesting(Variables["A"]));
			Assert.Contains("nested too deeply", ex.Message);
		}

		[TestMethod]
		[DataRow("A:=['a','b'];A[0]:=A;A", false)]
		[DataRow("A:=[['a','b'],['c','d']];A[1,1]:=A;A", false)]
		[DataRow("A:={'a':1};A.b:=A;A", false)]
		[DataRow("A:={'a':1};A.b:=[1,{'c':A}];A", false)]
		[DataRow("A:={'a':1};{A,2}", true)]
		[DataRow("A:={'a':1};[A,A,A]", true)]
		[DataRow("[foreach i in 1..10000 do {'a':i,'b':[i,'c']}]", true)]
		[DataRow("1..10000", true)]
		[DataRow("'Text'", true)]
		[DataRow("null", true)]
		public async Task Test_07_CheckNesting_Values(string Script, bool Permitted)
		{
			IElement Value = await new Expression(Script).Root.EvaluateAsync([]);

			if (Permitted)
				Expression.CheckNesting(Value);
			else
				Assert.ThrowsExactly<ScriptException>(() => Expression.CheckNesting(Value));
		}

		/// <summary>
		/// How much of the stack a level of nested script uses, varies. Functions calling themselves, from inside script that is
		/// nested as deeply as permitted, must not exhaust the stack.
		/// </summary>
		[TestMethod]
		[Timeout(60000)]
		[DataRow("for i:=1 to 1 do ", "")]
		[DataRow("foreach i in [1] do ", "")]
		[DataRow("[for i:=1 to 1 do ", "]")]
		[DataRow("[foreach i in [1] do ", "]")]
		[DataRow("{for i:=1 to 1 do ", "}")]
		[DataRow("{foreach i in [1] do ", "}")]
		[DataRow("[[for i:=1 to 1 do ", "]]")]
		[DataRow("true AND ", "")]
		[DataRow("true XOR ", "")]
		[DataRow("true && ", "")]
		[DataRow("false || ", "")]
		[DataRow("'a'.Substring(", ")")]
		[DataRow("(1).x ??? ", "")]
		[DataRow("try (1).x catch ", "")]
		[DataRow("try (1).x catch ", " finally 1")]
		[DataRow("try (1).x finally ", "")]
		[DataRow("if true then ", "")]
		[DataRow("[1,", "]")]
		[DataRow("{'a':", "}")]
		[DataRow("Max(1,", ")")]
		public async Task Test_08_RecursionInNestedScript(string Before, string After)
		{
			// Asynchronous, as the function is called from inside the nested script.

			await AssertExhaustsStack(Levels => "f(x):=" + Nest(Before, "f(x+1)", After, Levels) + ";f(1)");

			// Synchronous, as the nested script does not call any function. It is evaluated each time the function calls itself.

			await AssertExhaustsStack(Levels => "f(x):=((" + Nest(Before, "1", After, Levels) + ") ??? 1;f(x+1));f(1)");
		}

		private static async Task AssertExhaustsStack(Func<int, string> GetScript)
		{
			Expression Exp = null;
			int Levels = Expression.MaxNestingDepth;

			while (Exp is null)
			{
				try
				{
					Exp = new Expression(GetScript(Levels));

					if (Exp.Depth > Expression.MaxNestingDepth)
						Exp = null;
				}
				catch (SyntaxException)
				{
					// Script nested too deeply.
				}

				Levels--;
			}

			Assert.IsGreaterThan(10, Levels);

			Exception ex = await Assert.ThrowsAsync<Exception>(() => Exp.EvaluateAsync([]));
			Assert.IsInstanceOfType<InsufficientExecutionStackException>(Log.UnnestException(ex));
		}
	}
}
