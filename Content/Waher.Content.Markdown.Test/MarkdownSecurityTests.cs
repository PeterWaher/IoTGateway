using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Markdown.Contracts;
using Waher.Content.Markdown.JavaScript;
using Waher.Content.Markdown.Latex;
using Waher.Content.Markdown.Model;
using Waher.Content.Markdown.Model.BlockElements;
using Waher.Content.Markdown.Model.SpanElements;
using Waher.Content.Markdown.Wpf;
using Waher.Content.Markdown.Xamarin;
using Waher.Content.Markdown.Xml;
using Waher.Runtime.Console;
using Waher.Script;
using Waher.Script.Graphs;
using Waher.Script.Model;

namespace Waher.Content.Markdown.Test
{
	/// <summary>
	/// Tests with Markdown written by others, trying to execute script, or to end the process.
	/// </summary>
	[TestClass]
	public partial class MarkdownSecurityTests
	{
		private const int nrLevels = 5000;
		private const string guid1 = "a50e8400-e29b-41d4-a716-446655440000";
		private const string guid2 = "b50e8400-e29b-41d4-a716-446655440000";

		[TestMethod]
		[DataRow("*_", "")]
		[DataRow("**__", "")]
		[DataRow("[a", "")]
		[DataRow("[a", "](b)")]
		[DataRow("a^(", "")]
		[DataRow(">", "")]
		[DataRow("+>", "")]
		[DataRow("->", "")]
		[DataRow("<<", "")]
		[DataRow(">>", "<<")]
		[DataRow("* ", "")]
		[DataRow("1. ", "")]
		[DataRow("#. ", "")]
		[DataRow("[ ] ", "")]
		[DataRow("[^b]: ", "")]
		[DataRow("Text:\n* ", "")]
		[DataRow("> * ", "")]
		public async Task Test_01_DeepNesting(string Start, string End)
		{
			StringBuilder sb = new();
			int i;

			for (i = 0; i < nrLevels; i++)
				sb.Append(Start);

			sb.Append('x');

			for (i = 0; i < nrLevels; i++)
				sb.Append(End);

			await GenerateAllFormats(sb.ToString());
		}

		[TestMethod]
		[DataRow("# ![x](ToC)\n\ntext")]
		[DataRow("## a ![x][r]\n\ntext\n\n[r]: ToC")]
		[DataRow("## a\n\n![x ![y](ToC)](ToC)\n\ntext")]
		[DataRow("x[^a]\n\n[^a]: a[^a]")]
		[DataRow("x[^a]\n\n[^a]: a[^b]\n\n[^b]: b[^a]")]
		[DataRow("| [^a] | b |\n|---|---|\n\n[^a]:\t| [^a] | b |\n\t|---|---|")]
		[DataRow("| [^a] | b |\n|---|---|\n\n[^a]:\t| [^b] | b |\n\t|---|---|\n\n[^b]:\t| [^a] | [^b] |\n\t|---|---|")]
		[DataRow("x[^" + guid1 + "]\n\n[^" + guid1 + "]: a[^" + guid1 + "]")]
		[DataRow("x[^" + guid1 + "]\n\n[^" + guid1 + "]: a[^" + guid2 + "]\n\n[^" + guid2 + "]: b[^" + guid1 + "]")]
		[DataRow("[[a][b]][b]\n\n[b]: [a][b]")]
		public async Task Test_02_SelfReferences(string Markdown)
		{
			await GenerateAllFormats(Markdown);
		}

		private static async Task GenerateAllFormats(string Markdown)
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Protected());

			await Doc.GenerateHTML();
			await Doc.GeneratePlainText();
			await Doc.GenerateMarkdown(true);
			await Doc.GenerateMarkdown(false);
			await Doc.GenerateXAML();
			await Doc.GenerateXamarinForms();
			await Doc.GenerateLaTeX();
			await Doc.GenerateSmartContractXml();
			await Doc.GenerateJavaScript();
			await Doc.ExportXml();
		}

		/// <summary>
		/// The three settings used for texts written by others.
		/// </summary>
		private static MarkdownSettings Protected()
		{
			return new MarkdownSettings(null, false)
			{
				AllowHtml = false,
				AllowInlineScript = false,
				AllowScriptTag = false
			};
		}

		/// <summary>
		/// Settings for texts written by others that can contain HTML.
		/// </summary>
		private static MarkdownSettings NoJavaScript()
		{
			return new MarkdownSettings(null, false)
			{
				AllowInlineScript = false,
				AllowScriptTag = false,
				AllowJavaScript = false
			};
		}

		[TestMethod]
		[DataRow("[x](javascript:pw=1)")]
		[DataRow("[x](JavaScript:pw=1)")]
		[DataRow("[x][r]\n\n[r]: javascript:pw=1")]
		[DataRow("![x](javascript:pw=1//)")]
		[DataRow("![x](javascript:pw=1//.mp4)")]
		[DataRow("![x][r]\n\n[r]: javascript:pw=1//")]
		[DataRow("![x](a.png)(javascript:pw=1//)")]
		[DataRow("```image/png:x\" onerror=\"pw=1\nAAAA\n```")]
		[DataRow("```image/png:x onerror=pw=1//\nAAAA\n```")]
		[DataRow("<javascript:pw=1>")]
		[DataRow("https://x/\"onerror=pw=1//")]
		public async Task Test_03_JavaScript_ProtectedSettings(string Markdown)
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Protected());
			AssertNoJavaScript(await Doc.GenerateHTML());
		}

		[TestMethod]
		[DataRow("[x](javascript:pw=1)")]
		[DataRow("![x](javascript:pw=1//)")]
		[DataRow("<img src=x onerror=pw=1>")]
		[DataRow("a <img src=x onerror=pw=1>")]
		[DataRow("<img/src=x/onerror=pw=1>")]
		[DataRow("<svg onload=pw=1>")]
		[DataRow("<details open ontoggle=pw=1>x</details>")]
		[DataRow("<iframe srcdoc=\"&lt;script&gt;pw=1&lt;/script&gt;\"></iframe>")]
		[DataRow("<iframe src=\"javascript:pw=1\"></iframe>")]
		[DataRow("<a href=\"javascript:pw=1\">x</a>")]
		[DataRow("<a href=\"&#106;ava&Tab;script:pw=1\">x</a>")]
		[DataRow("<a href=\" java\tscript:pw=1\">x</a>")]
		[DataRow("<a title=\">\" onclick=\"pw=1\">x</a>")]
		[DataRow("<a title='x' onclick='pw=1'>x</a>")]
		[DataRow("<form action=\"javascript:pw=1\"><button>x</button></form>")]
		[DataRow("<math><a xlink:href=\"javascript:pw=1\">x</a></math>")]
		[DataRow("<object data=\"javascript:pw=1\"></object>")]
		[DataRow("<style>* { background: url(javascript:pw=1) }</style>")]
		[DataRow("<script>pw=1</script>")]
		[DataRow("a <script src=\"x.js\"></script>")]
		public async Task Test_04_JavaScript_HtmlAllowed(string Markdown)
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, NoJavaScript());
			AssertNoJavaScript(await Doc.GenerateHTML());
		}

		[TestMethod]
		[DataRow("<div class=\"meReference\">Peter</div>")]
		[DataRow("<b>x</b> <i>y</i> <u>z</u><br/>")]
		[DataRow("<img src=\"/Images/x.png\" alt=\"x\" width=\"10\" height=\"20\"/>")]
		[DataRow("<img src=\"data:image/png;base64,AAAA\"/>")]
		[DataRow("<a href=\"https://waher.se/\" target=\"_blank\">x</a>")]
		[DataRow("<a href=\"xmpp:x@example.com\">x</a>")]
		[DataRow("<span style=\"color:red;font-weight:bold\">x</span>")]
		[DataRow("<table><tr><td colspan=\"2\">x</td></tr></table>")]
		public async Task Test_05_HtmlWithoutJavaScript(string Html)
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Html, NoJavaScript());
			string Generated = await Doc.GenerateHTML();

			ConsoleOut.WriteLine(Generated);
			Assert.IsTrue(Generated.Contains(Html));
		}

		[TestMethod]
		public async Task Test_06_JavaScriptAllowed()
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(
				"<button onclick=\"Test()\">x</button>\n\n[x](javascript:Test())", new MarkdownSettings(null, false));
			string Html = await Doc.GenerateHTML();

			ConsoleOut.WriteLine(Html);
			Assert.IsTrue(Html.Contains("<button onclick=\"Test()\">"));
			Assert.IsTrue(Html.Contains("Test()", StringComparison.Ordinal));
			Assert.IsTrue(Html.Contains(">x</a>"));
		}

		private static void AssertNoJavaScript(string Html)
		{
			ConsoleOut.WriteLine(Html);

			foreach (Match Tag in HtmlTag().Matches(Html))
			{
				string Name = Tag.Groups["Name"].Value.ToLower();
				Assert.IsFalse(Array.IndexOf(prohibitedElements, Name) >= 0, "Element: " + Name);

				foreach (Match Attribute in HtmlAttribute().Matches(Tag.Groups["Attributes"].Value))
				{
					string AttributeName = Attribute.Groups["Name"].Value.ToLower();
					Assert.IsFalse(AttributeName.StartsWith("on"), "Attribute: " + AttributeName);
					Assert.AreNotEqual("srcdoc", AttributeName);

					string Value = WebUtility.HtmlDecode(Attribute.Groups["Value"].Value).Replace("\t", string.Empty).Trim();
					Assert.IsFalse(Value.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase), "Value: " + Value);
				}
			}
		}

		private static readonly string[] prohibitedElements =
		[
			"script", "svg", "math", "style", "object", "embed", "form", "base"
		];

		[GeneratedRegex(@"<(?'Name'[a-zA-Z][^\s/>]*)(?'Attributes'(?:""[^""]*""|'[^']*'|[^""'>])*)>")]
		private static partial Regex HtmlTag();

		[GeneratedRegex(@"(?'Name'[^\s/>=""']+)(?:\s*=\s*(?:""(?'Value'[^""]*)""|'(?'Value'[^']*)'|(?'Value'[^\s>""']+)))?")]
		private static partial Regex HtmlAttribute();

		[TestMethod]
		[DataRow("a <b>x</b> {6*7}")]
		[DataRow("`` ` <b>x</b> ``")]
		[DataRow("a ``b`` c `` d ` <b> ``")]
		[DataRow("[^1] and `a]: <b>x</b>`")]
		[DataRow("a\n: `<b>`\n```async\n<b>\n```")]
		[DataRow("a\n\n: ```async\n<b>\n```")]
		[DataRow("a ```\n<b>\n: x")]
		[DataRow("Text:\n[x] [x](y 'a\")<b>')")]
		[DataRow("[r]![](javascript:x)[x](y 'a\")<b>')")]
		[DataRow("[\n[x](y 'a\")<b>')]")]
		[DataRow("[x](y 'a\")<b>')")]
		[DataRow("[x](y \"a')<b>\")")]
		[DataRow("[x](<y<b>>)")]
		[DataRow("![x](javascript:x)(abbr:y 'a\")<b>')")]
		[DataRow("![x](y '<b>')(z '<b>')\n: x")]
		[DataRow("# ![x](y)(z '<b>')")]
		[DataRow("| ![x](y)(z '<b>') | b |\n|---|---|\n| `<b>` | &vert;<b> |")]
		[DataRow("![a](b \"<b>\")\n\nx\n: y")]
		[DataRow("* a\n\t: ![x](y)(z '<b>')")]
		[DataRow("* a\n\t: ![x][r]\n\t: b\n\n[r]: y 'c'\n    z '<b>'")]
		[DataRow("[^a]: a\n\t: ![x](y)(z '<b>')\n\nb[^a]")]
		[DataRow("![a[^b^(2)] [x](y 'a\")<b>')](z)")]
		[DataRow("![a[^^[&NewLine;] [x](y 'a\")<b>')](z)")]
		[DataRow("![a[^" + guid1 + "]](z)\n\n[^" + guid1 + "]: [x](y 'a\")<b>')")]
		[DataRow("https://x/><b>")]
		[DataRow("&lt;b&gt; &#60;b&#62; &LT;b&GT; &lcub;6*7&rcub; &#123;6*7&#125; &grave;")]
		[DataRow("\\<b\\> \\{6*7\\} \\`")]
		public async Task Test_07_CleanedText(string Markdown)
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Protected());

			await AssertClean(Markdown, await Doc.GenerateMarkdown(true));
			await AssertClean(Markdown, await Doc.GenerateMarkdown(false));
		}

		[TestMethod]
		public async Task Test_08_CleanedText_Random()
		{
			Random Random = new(4711);
			StringBuilder sb = new();

			for (int i = 0; i < 5000; i++)
			{
				sb.Clear();

				for (int j = Random.Next(2, 15); j > 0; j--)
					sb.Append(pieces[Random.Next(pieces.Length)]);

				string Markdown = sb.ToString();
				MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Protected());

				await AssertClean(Markdown, await Doc.GenerateMarkdown(true));
			}
		}

		private static readonly string[] pieces =
		[
			"<b>", "<b title=\">\">", "<script>x</script>", "<!--", "-->", "<https://x/", "https://x/", "javascript:x", "&lt;", "&#62;", "&lcub;",
			"&grave;", "{6*7}", "{", "}", "\\", "\\<", "\\`", "<", ">", "\"", "'", "`", "``", "```", "[", "]", "(", ")", "](", "][", "]: ", "![",
			"[x](y 'a\")<b>')", "![x](y)(z '<b>')", "![](javascript:x)", "[x][r]", "[r]: ", "^[", "^(", "[^", "[^a]", "[^a]: ", "[%x]", "(abbr:", "*",
			"_", "~~", "#", "# ", "\n", "\n\n", "\n===\n", "\n---\n", "> ", "* ", "1. ", "[x] ", ": ", ">>", "<<", "\t", " ", "  \n",
			"| a | b |\n|---|---|\n", " | ", "[<b>][id]\n", "\n```\n", "\n```async\n", "a", "x"
		];

		/// <summary>
		/// Markdown cleaned using protected settings must not contain anything else, if it is read again as part of a page where HTML
		/// and script is permitted.
		/// </summary>
		private static async Task AssertClean(string Markdown, string Cleaned)
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync("Text\n\n" + Cleaned, new MarkdownSettings(null, false));

			Doc.ForEach((Element, _) =>
			{
				if (Element is InlineHTML || Element is HtmlBlock || Element is InlineScript ||
					(Element is Link Link && Link.Url.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase)))
				{
					Assert.Fail(Element.GetType().Name + " in:\r\n" + Cleaned + "\r\n\r\ncreated from:\r\n" + Markdown);
				}

				return true;
			}, null);
		}

		[TestMethod]
		[DataRow("**a** b\n: ")]
		[DataRow("===\n: x")]
		[DataRow("//\nx\n>")]
		[DataRow("* a\n* //\n  x")]
		public async Task Test_09_IncompleteBlocks(string Markdown)
		{
			await GenerateAllFormats(Markdown);
		}

		[TestMethod]
		public async Task Test_10_ScriptAuthorization()
		{
			List<string> Checked = [];
			Variables Variables = [];
			MarkdownSettings Settings = new(null, false, Variables)
			{
				AuthorizeExpression = (Expression) =>
				{
					Expression.NestedScriptCheck = (Nested) =>
					{
						Checked.Add(Nested.Script);
						return FindAssignment(Nested);
					};

					return Task.FromResult(FindAssignment(Expression));
				}
			};

			MarkdownDocument Doc = await MarkdownDocument.CreateAsync("a {x:=1} b {Evaluate(\"y:=1\")} c {Evaluate(\"6*7\")} d", Settings);
			string Text = await Doc.GeneratePlainText();

			ConsoleOut.WriteLine(Text);

			Assert.IsFalse(Variables.ContainsVariable("x"));
			Assert.IsFalse(Variables.ContainsVariable("y"));
			Assert.IsTrue(Text.Contains("c 42 d"));
			CollectionAssert.AreEqual(new string[] { "y:=1", "6*7" }, Checked);
		}

		[TestMethod]
		[DataRow("X1:=[1,2,3]", true)]
		[DataRow("f:=Waher.Content.Markdown.Test.MarkdownSecurityTests.CountCall;f()", false)]
		[DataRow("f:=Evaluate;f('Waher.Content.Markdown.Test.MarkdownSecurityTests.CountCall()')", false)]
		[DataRow("X1:=[Waher.Content.Markdown.Test.MarkdownSecurityTests.NrCalls]", false)]
		public async Task Test_11_ScriptInGraph(string Script, bool Permitted)
		{
			Graph Graph = (Graph)await Expression.EvalAsync("plot2dline([1,2,3],[1,2,3])");
			string Xml = Graph.ToXml();
			string Xml2 = Xml.Replace("X1:=[1,2,3]", Script);

			Assert.AreEqual(Permitted, Xml == Xml2);

			MarkdownDocument Doc = await MarkdownDocument.CreateAsync("```graph\n" + Xml2 + "\n```", Protected());
			string Html = await Doc.GenerateHTML();

			ConsoleOut.WriteLine(Html);

			Assert.AreEqual(0, NrCalls);
			Assert.AreEqual(!Permitted, Html.Contains("<code class=\"language-graph\">"));
		}

		/// <summary>
		/// Number of times <see cref="CountCall"/> has been called.
		/// </summary>
		public static int NrCalls { get; private set; } = 0;

		/// <summary>
		/// Called from script.
		/// </summary>
		public static int CountCall()
		{
			return ++NrCalls;
		}

		[TestMethod]
		[DataRow("{{DateTime(X)}}")]
		[DataRow("{{TimeSpan(X)}}")]
		[DataRow("{{Error('Not found: '+X)}}")]
		[DataRow("{{System.Enum.Parse(System.DayOfWeek,X)}}")]
		[DataRow("{{Waher.Content.Markdown.Test.MarkdownSecurityTests.ThrowTwoErrors(X)}}")]
		[DataRow("{{OneError}}")]
		[DataRow("{{TwoErrors}}")]
		[DataRow("{{if true then ]]((OneError)) ((TwoErrors))[[}}")]
		public async Task Test_12_ScriptInErrorTexts(string Script)
		{
			string Text = "{Waher.Content.Markdown.Test.MarkdownSecurityTests.CountCall()}";
			Variables Variables = new()
			{
				{ "X", Text },
				{ "OneError", new Exception(Text) },
				{ "TwoErrors", new AggregateException(new Exception(Text), new Exception("a")) }
			};
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync("The value " + Script + " is shown.",
				new MarkdownSettings(null, true, Variables));
			string Html = await Doc.GenerateHTML();

			ConsoleOut.WriteLine(Html);

			Assert.AreEqual(0, NrCalls);
			Assert.IsTrue(Html.Contains(Text));
		}

		[TestMethod]
		[DataRow("The file \"C:\\Temp\\a_b_c.txt\" wasn't found. (Code: 0x80070002)")]
		[DataRow("1 < 2 & 3 > 2, [x](y), *a*, _b_, ~c~, `d`, ^e^, #f, g|h, 10%, i=j, k+l-m--n...!")]
		[DataRow("1. {a} - $b$ @c /d/ ;?, <b>e</b> &amp; https://example.org/f?g=h&i=j")]
		public async Task Test_13_LookOfErrorTexts(string Message)
		{
			Variables Variables = new()
			{
				{ "X", Message },
				{ "TwoErrors", new AggregateException(new Exception(Message), new Exception("a")) }
			};

			foreach (string Script in new string[] { "{{Error(X)}}", "{{TwoErrors}}" })
			{
				MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Script, new MarkdownSettings(null, true, Variables));
				string Html = await Doc.GenerateHTML();

				ConsoleOut.WriteLine(Html);

				Assert.IsTrue(WebUtility.HtmlDecode(Html).Contains(Message));
			}
		}

		[TestMethod]
		public async Task Test_14_ErrorTextInHeader()
		{
			Variables Variables = new()
			{
				{ "X", "a\r\nJavaScript: https://example.org/b.js\r\nMaster: c.md\r\n\r\nd" }
			};
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync("Title: {{Error(X)}}\r\n\r\nText",
				new MarkdownSettings(null, true, Variables));
			string Html = await Doc.GenerateHTML();

			ConsoleOut.WriteLine(Html);

			Assert.IsFalse(Doc.TryGetMetaData("JavaScript", out _));
			Assert.IsFalse(Doc.TryGetMetaData("Master", out _));
			AssertNoJavaScript(Html);
		}

		[TestMethod]
		[DataRow("a {ParseMarkdown(Text)}")]
		[DataRow("a {MarkdownToHtml(Text)}")]
		[DataRow("a {PreprocessMarkdown(Text)}")]
		[DataRow("a {{ParseMarkdown(Text)}}")]
		[DataRow("a {{MarkdownToHtml(Text)}}")]
		[DataRow("> > > > > > > > > > > > > > > > > > > > *a _b ~c {ParseMarkdown(Text)}~_*")]
		[DataRow("a {((((((((((((((((((((ParseMarkdown(Text)))))))))))))))))))))}")]
		public async Task Test_15_EndlessRecursion(string Markdown)
		{
			Variables Variables = new()
			{
				{ "Text", Markdown }
			};
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync("First\r\n\r\n" + Markdown + "\r\n\r\nLast",
				new MarkdownSettings(null, true, Variables));
			string Html = await Doc.GenerateHTML();

			Assert.IsTrue(Html.Contains("<p>First</p>"));
			Assert.IsTrue(Html.Contains("<p>Last</p>"));
		}

		[TestMethod]
		[DataRow("![a](https://example.org/)")]
		[DataRow("![a](/a/ 300 200)")]
		[DataRow("![a](b/)")]
		public async Task Test_16_Frames(string Markdown)
		{
			foreach (MarkdownSettings Settings in new MarkdownSettings[] { Protected(), NoJavaScript(), new() })
			{
				MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Settings);
				string Html = await Doc.GenerateHTML();

				ConsoleOut.WriteLine(Html);

				Assert.IsTrue(Html.Contains("<iframe src="));
				Assert.AreEqual(!Settings.AllowJavaScript || !Settings.AllowHtml, Html.Contains(" sandbox=\"allow-scripts\""));
			}
		}

		/// <summary>
		/// Footnotes that refer to each other several times must not make the output grow exponentially.
		/// </summary>
		[TestMethod]
		[DataRow("x[^a1]\n\n", "[^a{0}]: [^a{1}] [^a{1}]\n\n")]
		[DataRow("x[^a50e8400-e29b-41d4-a716-446655440001]\n\n", "[^a50e8400-e29b-41d4-a716-4466554400{0:D2}]: [^a50e8400-e29b-41d4-a716-4466554400{1:D2}] [^a50e8400-e29b-41d4-a716-4466554400{1:D2}]\n\n")]
		[DataRow("| [^a1] | b |\n|---|---|\n\n", "[^a{0}]:\t| [^a{1}] | [^a{1}] |\n\t|---|---|\n\n")]
		public async Task Test_17_FootnotesInFootnotes(string Start, string Footnote)
		{
			StringBuilder sb = new(Start);

			for (int i = 1; i < 60; i++)
				sb.AppendFormat(Footnote, i, i + 1);

			await GenerateAllFormats(sb.ToString());
		}

		[TestMethod]
		public async Task Test_18_FootnotesInTables()
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(
				"| [^a] | b |\n|---|---|\n\n[^a]:\t| [^b] | c |\n\t|---|---|\n\n[^b]:\t| [^c] | d |\n\t|---|---|\n\n[^c]:\tInnermost **text**", Protected());
			string Html = await Doc.GenerateHTML();

			Assert.AreEqual(3, Html.Split("<table>").Length - 1, Html);
			Assert.IsTrue(Html.Contains("Innermost <strong>text</strong>"), Html);
			Assert.IsFalse(Html.Contains("footnote"), Html);
		}

		/// <summary>
		/// Footnotes written where they are referenced must look the same after having been cleaned.
		/// </summary>
		[TestMethod]
		[DataRow("a[^see *this* text] b")]
		[DataRow("a[^see x^(23) here] b")]
		[DataRow("a[^the 1^st one] b[^the 2^nd one] c")]
		[DataRow("a[^see x^[n] here] b")]
		[DataRow("a[^&alpha;] b")]
		[DataRow("a[^ b] c")]
		[DataRow("a[^1] b")]
		[DataRow("a[^] b")]
		[DataRow("| [^see x^(23)] | b |\n|---|---|\n| c | d |")]
		public async Task Test_19_InlineFootnotes(string Markdown)
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Protected());
			string Cleaned = await Doc.GenerateMarkdown(true);
			MarkdownDocument Doc2 = await MarkdownDocument.CreateAsync(Cleaned, Protected());

			Assert.AreEqual(WebUtility.HtmlDecode(await Doc.GenerateHTML()), WebUtility.HtmlDecode(await Doc2.GenerateHTML()), Cleaned);
		}

		/// <summary>
		/// The ID of a header is calculated from its text. Generating documents must not wait forever, if it cannot be calculated.
		/// </summary>
		[TestMethod]
		[DataRow("# [%Details]\n\ntext")]
		[DataRow("# a [%Details] b [%Details]\n\ntext")]
		[DataRow("a *b* [%Details]\n==========\n\ntext")]
		[DataRow("> # [%Details]\n\ntext")]
		[DataRow("![x](ToC)\n\n# a [%Details] b\n\ntext")]
		[DataRow("x[^a]\n\n[^a]: # [%Details]")]
		public async Task Test_20_DetailsWithoutMaster(string Markdown)
		{
			await GenerateAllFormats(Markdown).WaitAsync(TimeSpan.FromSeconds(30));
		}

		[TestMethod]
		[DataRow("![a [%Details] b](c.png)")]
		[DataRow("# ![a [%Details] b](c.png)")]
		public async Task Test_21_DetailsInPictures(string Markdown)
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Protected());
			string Html = await Doc.GenerateHTML().WaitAsync(TimeSpan.FromSeconds(30));

			Assert.Contains("alt=\"a  b\"", Html);
		}

		/// <summary>
		/// Names of languages in code blocks can be any texts. They must not fill the memory.
		/// </summary>
		[TestMethod]
		[DataRow(100000, 300)]
		[DataRow(100, 50000)]
		public async Task Test_22_LanguagesOfCodeBlocks(int NameLength, int NrNames)
		{
			await Generate(0);

			long Before = GC.GetTotalMemory(true);

			for (int i = 1; i <= NrNames; i++)
				await Generate(i);

			Assert.IsLessThan(5000000, GC.GetTotalMemory(true) - Before);

			async Task Generate(int Index)
			{
				MarkdownDocument Doc = await MarkdownDocument.CreateAsync("```a" + Index.ToString() + new string('b', NameLength) + "\nx\n```", Protected());
				await Doc.GenerateHTML();
			}
		}

		/// <summary>
		/// Names of elements in XML can also be any texts.
		/// </summary>
		[TestMethod]
		[DataRow(100000, 300)]
		[DataRow(100, 50000)]
		public void Test_23_NamesOfXmlElements(int NameLength, int NrNames)
		{
			Find(0);

			long Before = GC.GetTotalMemory(true);

			for (int i = 1; i <= NrNames; i++)
				Find(i);

			Assert.IsLessThan(5000000, GC.GetTotalMemory(true) - Before);

			void Find(int Index)
			{
				XmlDocument Doc = new();
				Doc.LoadXml("<a" + Index.ToString() + new string('b', NameLength) + "/>");
				CodeBlock.GetXmlVisualizerHandler(Doc);
			}
		}

		/// <summary>
		/// Throws an exception containing two exceptions. Called from script.
		/// </summary>
		/// <param name="Message">Message of first exception.</param>
		public static void ThrowTwoErrors(string Message)
		{
			throw new AggregateException(new Exception(Message), new Exception("a"));
		}

		private static ScriptNode FindAssignment(Expression Expression)
		{
			ScriptNode Result = null;

			Expression.ForAll((ScriptNode Node, out ScriptNode NewNode, object _) =>
			{
				NewNode = null;

				if (Node is Script.Operators.Assignments.Assignment)
					Result = Node;

				return Result is null;
			}, null, SearchMethod.TreeOrder);

			return Result;
		}
	}
}
