using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Markdown.Layout2D;
using Waher.Content.Markdown.Model.CodeContent;
using Waher.Content.Markdown.Rendering;

namespace Waher.Content.Markdown.Test
{
	/// <summary>
	/// Plain text contains the titles of diagrams. The diagrams themselves do not need to be generated, which can take several seconds
	/// each. Plain text is used when documents are indexed, for instance.
	/// </summary>
	[TestClass]
	public class DiagramTitleTests
	{
		private const string layout = "<Layout2D xmlns=\"http://waher.se/Schema/Layout2D.xsd\"><Rectangle id=\"$Id\" width=\"10\" height=\"10\"/></Layout2D>";

		[TestMethod]
		[DataRow("dot: Some title", "digraph G { a -> b; } // $Id", "Some title")]
		[DataRow("dot : Some title: Subtitle ", "digraph G { a -> b; } // $Id", "Some title: Subtitle")]
		[DataRow("dot", "digraph G { a -> b; } // $Id", "")]
		[DataRow("dot: Some title", "This is not a graph. // $Id", "Some title")]
		public async Task Test_01_GraphViz(string Language, string Diagram, string ExpectedText)
		{
			await Test(new GraphViz.GraphViz(), Language, Diagram, ExpectedText);
		}

		[TestMethod]
		[DataRow("uml: Some title", "@startuml\nAlice -> Bob: Hello\n' $Id\n@enduml", "Some title")]
		[DataRow("uml", "@startuml\nAlice -> Bob: Hello\n' $Id\n@enduml", "")]
		[DataRow("uml: Some title", "This is not a diagram. $Id", "Some title")]
		public async Task Test_02_PlantUml(string Language, string Diagram, string ExpectedText)
		{
			await Test(new PlantUml.PlantUml(), Language, Diagram, ExpectedText);
		}

		[TestMethod]
		[DataRow("layout: Some title", "Some title")]
		[DataRow("layout", "")]
		public async Task Test_03_Layout(string Language, string ExpectedText)
		{
			await Test(new XmlLayout(), Language, layout, ExpectedText);
		}

		[TestMethod]
		public async Task Test_04_NotALayout()
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(string.Empty);
			StringBuilder Output = new();

			using TextRenderer Renderer = new(Output);

			Assert.IsFalse(await new XmlLayout().RenderText(Renderer, ["<Other/>"], "layout: Some title", 0, Doc));
			Assert.AreEqual(string.Empty, Output.ToString());
		}

		private static async Task Test(ICodeContentTextRenderer Content, string Language, string Diagram, string ExpectedText)
		{
			string[] Rows = Diagram.Replace("$Id", "Id" + Guid.NewGuid().ToString("N")).Split('\n');
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(string.Empty);
			StringBuilder Output = new();
			int NrFiles = CountFiles();

			using TextRenderer Renderer = new(Output);

			Assert.IsTrue(await Content.RenderText(Renderer, Rows, Language, 0, Doc));
			Assert.AreEqual(ExpectedText + Environment.NewLine, Output.ToString());
			Assert.AreEqual(NrFiles, CountFiles(), "Files have been generated.");
		}

		private static int CountFiles()
		{
			int Result = 0;

			foreach (string Folder in new string[] { "GraphViz", "PlantUML", "Layout" })
			{
				if (Directory.Exists(Folder))
					Result += Directory.GetFiles(Folder).Length;
			}

			return Result;
		}
	}
}
