using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Markdown.GraphViz;
using Waher.Content.Markdown.Rendering;
using Waher.Script;
using Waher.Script.Graphs;

namespace Waher.Content.Markdown.Test
{
	[TestClass]
	public class GraphVizTests
	{
		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			GraphViz.GraphViz.Init(Directory.GetCurrentDirectory());
		}

		[TestMethod]
		[DataRow("digraph G { a -> b; }", "a: none, #e6e6e6; b: none, #e6e6e6; a->b: #e6e6e6")]
		[DataRow("graph { a -- b }", "a: none, #e6e6e6; b: none, #e6e6e6; a--b: #e6e6e6")]
		[DataRow("digraph G { a [shape=point]; }", "a: #e6e6e6, #e6e6e6")]
		public async Task Test_01_DefaultLineColor(string GraphText, string ExpectedColors)
		{
			await Test(GraphText, "#e6e6e6", ExpectedColors);
		}

		[TestMethod]
		[DataRow("digraph G { node [color=blue]; edge [color=red]; a -> b; }", "a: none, blue; b: none, blue; a->b: red")]
		[DataRow("digraph G { a [color=blue]; a -> b [color=red]; b -> a; }", "a: none, blue; b: none, #e6e6e6; a->b: red; b->a: #e6e6e6")]
		public async Task Test_02_ColorsInGraph(string GraphText, string ExpectedColors)
		{
			await Test(GraphText, "#e6e6e6", ExpectedColors);
		}

		[TestMethod]
		[DataRow("digraph G { a [style=filled, color=red]; b [style=filled, fillcolor=red]; }", "a: red, red; b: red, #e6e6e6")]
		[DataRow("digraph G { node [style=\"rounded,filled\", fillcolor=red]; a; b [style=\"filled,dashed\"]; }", "a: red, #e6e6e6; b: red, #e6e6e6")]
		[DataRow("digraph G { a [style=filled]; b [style=filled, color=red]; a -> c; }", "a: lightgrey, black; b: red, red; c: none, black; a->c: #e6e6e6")]
		[DataRow("digraph G { node [style=filled]; a [color=red]; b [color=\"\"]; }", "a: red, red; b: lightgrey, black")]
		[DataRow("digraph G { { node [color=red]; a [style=filled]; } b [style=filled]; }", "a: red, red; b: lightgrey, black")]
		public async Task Test_03_FilledNodes(string GraphText, string ExpectedColors)
		{
			await Test(GraphText, "#e6e6e6", ExpectedColors);
		}

		[TestMethod]
		[DataRow("// {\n# {\n/* { */ digraph \"\\\"{\" { a; }", "a: none, #e6e6e6")]
		[DataRow("digraph <{<b>{</b>> { a; }", "a: none, #e6e6e6")]
		[DataRow("digraph G { // [style=filled]\n a; # [style=filled]\n b; /* [style=filled] */ }", "a: none, #e6e6e6; b: none, #e6e6e6")]
		[DataRow("digraph G { a [label=\"[style=filled]\"]; b [label=<<i>[style=filled]</i>>]; }", "a: none, #e6e6e6; b: none, #e6e6e6")]
		public async Task Test_04_CommentsAndStrings(string GraphText, string ExpectedColors)
		{
			await Test(GraphText, "#e6e6e6", ExpectedColors);
		}

		[TestMethod]
		public async Task Test_05_NoForegroundColor()
		{
			await Test("digraph G { a -> b; }", null, "a: none, black; b: none, black; a->b: black");
		}

		[TestMethod]
		[DataRow("digraph G { a -> b [label=x]; }", "a: #e6e6e6; b: #e6e6e6; a->b: #e6e6e6")]
		[DataRow("digraph G { a [style=filled]; b [style=\"rounded,filled\", fillcolor=lightskyblue]; c [style=filled, color=navy]; d [fillcolor=yellow]; }", "a: black; b: black; c: white; d: #e6e6e6")]
		[DataRow("digraph G { node [style=filled, fillcolor=yellow]; a; b [style=\"\"]; c [fillcolor=navy]; { node [style=dashed]; d; } e; }", "a: black; b: #e6e6e6; c: white; d: #e6e6e6; e: black")]
		[DataRow("digraph G { a -> b; node [style=filled]; a [label=x]; c; b [style=filled]; b [style=bold]; }", "a: #e6e6e6; b: #e6e6e6; c: black")]
		[DataRow("digraph G { a [style=filled, fillcolor=\"#ffffff40\"]; b [style=filled, fillcolor=\"#ffffffc0\"]; c [style=filled, fillcolor=\"0.6 1.0 1.0\"]; }", "a: white; b: black; c: black")]
		public async Task Test_06_TextInNodes(string GraphText, string ExpectedColors)
		{
			await TestText("dot", GraphText, ExpectedColors);
		}

		[TestMethod]
		[DataRow("digraph G { a [style=filled, fontcolor=red]; b [fontcolor=red]; b [style=filled]; c [fontcolor=\"\", style=filled]; }", "a: red; b: red; c: black")]
		[DataRow("digraph G { node [fontcolor=red]; a [style=filled]; b; }", "a: red; b: red")]
		[DataRow("digraph G { node [style=filled]; edge [fontcolor=red]; a -> b [label=x, style=dashed]; a -> { c; d } [label=x, style=dashed]; a:n -> e:s [label=x, style=dashed]; }", "a: black; b: black; c: black; d: black; e: black; a->b: red; a->c: red; a->d: red; a:n->e:s: red")]
		[DataRow("digraph G { graph [fontcolor=red]; node [fontcolor=green]; edge [fontcolor=blue]; subgraph cluster_a { label=A; style=filled; color=yellow; a -> b [label=x]; } }", "cluster_a: red; a: green; b: green; a->b: blue")]
		public async Task Test_07_TextColorsInGraph(string GraphText, string ExpectedColors)
		{
			await TestText("dot", GraphText, ExpectedColors);
		}

		[TestMethod]
		[DataRow("digraph G { label=G; subgraph cluster_a { label=A; a; } }", "G: #e6e6e6; cluster_a: #e6e6e6; a: #e6e6e6")]
		[DataRow("digraph G { subgraph cluster_a { a -> b [label=x]; label=A; style=filled; fillcolor=lightgrey; } b -> c [label=x]; }", "cluster_a: black; a: black; b: black; c: #e6e6e6; a->b: black; b->c: #e6e6e6")]
		[DataRow("digraph G { subgraph cluster_a { label=A; style=filled; color=yellow; a; subgraph cluster_b { label=B; style=dashed; b; } } }", "cluster_a: black; cluster_b: #e6e6e6; a: black; b: #e6e6e6")]
		[DataRow("digraph G { bgcolor=yellow; subgraph cluster_a { label=A; bgcolor=navy; a; { rank=same; b; c [style=filled]; } } d; }", "cluster_a: white; a: white; b: white; c: black; d: #e6e6e6")]
		[DataRow("digraph G { a -> b; subgraph cluster_a { label=A; style=filled; color=yellow; b; c; } b [shape=box]; }", "cluster_a: black; a: #e6e6e6; b: black; c: black")]
		[DataRow("digraph G { node [style=filled, fillcolor=yellow]; subgraph cluster_a { label=A; a; b [style=\"\"]; } }", "cluster_a: #e6e6e6; a: black; b: #e6e6e6")]
		public async Task Test_08_TextInGroups(string GraphText, string ExpectedColors)
		{
			await TestText("dot", GraphText, ExpectedColors);
		}

		[TestMethod]
		public async Task Test_09_ProgramsWithoutGroups()
		{
			const string GraphText = "digraph G { subgraph cluster_a { style=filled; color=yellow; a; } }";

			await TestText("fdp", GraphText, "a: black");
			await TestText("twopi", GraphText, "a: #e6e6e6");
		}

		[TestMethod]
		[DataRow("digraph G { a -> b; subgraph cluster_a { style=filled; fillcolor=lightgrey; b; } }", "#e6e6e6", "#1a1a1a", "cluster_a: lightgrey, #6c6c6c; a: none, #6c6c6c; b: none, #6c6c6c; a->b: #6c6c6c")]
		[DataRow("digraph G { a -> b; subgraph cluster_a { style=filled; fillcolor=navy; b; } }", "#e6e6e6", "#1a1a1a", "cluster_a: navy, #e6e6e6; a: none, #e6e6e6; b: none, #e6e6e6; a->b: #e6e6e6")]
		[DataRow("digraph G { a -> b; subgraph cluster_a { style=filled; fillcolor=red; b; } }", "#e6e6e6", "#1a1a1a", "cluster_a: red, #e6e6e6; a: none, #e6e6e6; b: none, #e6e6e6; a->b: #e6e6e6")]
		[DataRow("digraph G { a -> b; subgraph cluster_a { style=filled; fillcolor=lightgrey; b; } }", "#202020", "#ffffff", "cluster_a: lightgrey, #202020; a: none, #202020; b: none, #202020; a->b: #202020")]
		[DataRow("digraph G { subgraph cluster_a { style=filled; a; } subgraph cluster_b { style=filled; bgcolor=yellow; b; } }", "#202020", "#ffffff", "cluster_a: lightgrey, lightgrey; cluster_b: yellow, yellow; a: none, #202020; b: none, #202020")]
		public async Task Test_10_GroupColors(string GraphText, string FgColor, string BgColor, string ExpectedColors)
		{
			await Test(GraphText, FgColor, BgColor, ExpectedColors);
		}

		[TestMethod]
		[DataRow("{ = a }")]
		[DataRow("digraph G { a [style=filled, subgraph cluster_a { ] }")]
		public async Task Test_11_InvalidGraphs(string GraphText)
		{
			Exception ex = await Assert.ThrowsExactlyAsync<Exception>(() => Draw("dot", GraphText, ResultType.Svg, "#e6e6e6", "#1a1a1a"));

			StringAssert.Contains(ex.Message, "syntax error");	// Reported by GraphViz.
		}

		[TestMethod]
		public async Task Test_12_GreenInImages()
		{
			await TestText("dot", "digraph G { a [style=filled, fillcolor=green]; }", "a: white");	// #008000 in web browsers

			byte[] Image = await Draw("dot", "digraph G { a [style=filled, fillcolor=green]; }", ResultType.Png, "#e6e6e6", "#1a1a1a");
			byte[] Expected = await Draw("dot", "digraph G { a [style=filled, fillcolor=green, fontcolor=black]; }", ResultType.Png, "#e6e6e6", "#1a1a1a");

			CollectionAssert.AreEqual(Expected, Image);	// #00FF00 in images
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task Test_13_Links(bool AllowJavaScript)
		{
			MarkdownSettings Settings = new(null, false, [])
			{
				AllowJavaScript = AllowJavaScript
			};
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(string.Empty, Settings);
			StringBuilder Output = new();

			using HtmlRenderer Renderer = new(Output, new HtmlSettings(), Doc);
			Assert.IsTrue(await new GraphViz.GraphViz().RenderHtml(Renderer,
				["digraph G { a [URL=\"javascript:Test()\"]; b [URL=\"https://example.com/\"]; }"], "dot", 0, Doc));

			string Html = Output.ToString();

			Assert.IsTrue(Html.Contains("href=\"https://example.com/\""), Html);
			Assert.AreEqual(AllowJavaScript, Html.Contains("href=\"javascript:Test()\""), Html);
		}

		[TestMethod]
		[DataRow("digraph G { a [shape=none, label=\"\", image=\"%FILE%\"]; }")]
		[DataRow("digraph G { a [label=<<TABLE><TR><TD><IMG SRC=\"%FILE%\"/></TD></TR></TABLE>>]; }")]
		public async Task Test_14_ImageFiles(string GraphText)
		{
			// Graphs can be written by users, who are not permitted to read files on the computer that draws them.

			string FileName = Path.Combine(Path.GetTempPath(), "GraphVizTests" + Guid.NewGuid().ToString("N") + ".png");

			await File.WriteAllBytesAsync(FileName, Convert.FromBase64String(
				"iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg=="));
			try
			{
				XmlDocument Doc = await DrawSvg("dot", GraphText.Replace("%FILE%", FileName.Replace('\\', '/')), null, null);

				Assert.IsEmpty(Doc.GetElementsByTagName("image"));
			}
			catch (Exception ex) when (ex.Message.Contains(Path.GetFileName(FileName)))
			{
				// GraphViz reports that the file cannot be used.
			}
			finally
			{
				File.Delete(FileName);
			}
		}

		private static Task Test(string GraphText, string FgColor, string ExpectedColors)
		{
			return Test(GraphText, FgColor, null, ExpectedColors);
		}

		private static async Task Test(string GraphText, string FgColor, string BgColor, string ExpectedColors)
		{
			XmlDocument Doc = await DrawSvg("dot", GraphText, FgColor, BgColor);

			AssertColors(GraphText, ExpectedColors, Doc, (Class, Group) =>
			{
				foreach (XmlNode N in Group.ChildNodes)
				{
					if (Class != "graph" && N is XmlElement Shape && Shape.HasAttribute("stroke"))
						return (Class == "edge" ? string.Empty : Shape.GetAttribute("fill") + ", ") + Shape.GetAttribute("stroke");
				}

				return null;
			});
		}

		private static async Task TestText(string Language, string GraphText, string ExpectedColors)
		{
			XmlDocument Doc = await DrawSvg(Language, GraphText, "#e6e6e6", "#1a1a1a");

			AssertColors(GraphText, ExpectedColors, Doc, (Class, Group) =>
			{
				if (Group["text"] is not XmlElement Text)
					return null;

				return Text.HasAttribute("fill") ? Text.GetAttribute("fill") : "black";
			});
		}

		private static async Task<XmlDocument> DrawSvg(string Language, string GraphText, string FgColor, string BgColor)
		{
			byte[] Bin = await Draw(Language, GraphText, ResultType.Svg, FgColor, BgColor);
			XmlDocument Doc = new();

			using MemoryStream ms = new(Bin);
			Doc.Load(ms);

			return Doc;
		}

		private static async Task<byte[]> Draw(string Language, string GraphText, ResultType Type, string FgColor, string BgColor)
		{
			Variables Variables = new();

			if (FgColor is not null)
				Variables[Graph.GraphFgColorVariableName] = FgColor;

			if (BgColor is not null)
				Variables[Graph.GraphBgColorVariableName] = BgColor;

			return await GraphVizUtilities.GraphVizToImage(Language, GraphText, Type, Variables);
		}

		private static void AssertColors(string GraphText, string ExpectedColors, XmlDocument Doc, Func<string, XmlElement, string> GetColors)
		{
			List<string> Colors = [];

			foreach (string Class in new string[] { "graph", "cluster", "node", "edge" })
			{
				List<string> ColorsInClass = [];

				foreach (XmlElement Group in Doc.GetElementsByTagName("g"))
				{
					if (Group.GetAttribute("class") == Class && GetColors(Class, Group) is string s)
						ColorsInClass.Add(Group["title"].InnerText + ": " + s);
				}

				ColorsInClass.Sort(StringComparer.Ordinal);
				Colors.AddRange(ColorsInClass);
			}

			Assert.AreEqual(ExpectedColors, string.Join("; ", Colors), GraphText);
		}
	}
}
