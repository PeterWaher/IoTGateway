using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Markdown.Rendering;

namespace Waher.Content.Markdown.Test
{
	/// <summary>
	/// Tests of PlantUML diagrams. PlantUML and Java need to be installed.
	/// </summary>
	[TestClass]
	public partial class PlantUmlTests
	{
		private const string secret = "Text4711";

		private static string rootFolder;
		private static bool installed;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			PlantUml.PlantUml.SearchForInstallationFolder(out string JarPath, out string JavaPath);
			installed = !string.IsNullOrEmpty(JarPath) && !string.IsNullOrEmpty(JavaPath);

			rootFolder = Directory.GetCurrentDirectory();

			if (installed)
				PlantUml.PlantUml.Init(rootFolder);
		}

		[TestInitialize]
		public void TestInitialize()
		{
			if (!installed)
				Assert.Inconclusive("PlantUML or Java not installed.");
		}

		[TestMethod]
		[DataRow("Alice -> Bob: Hello", "Hello")]
		[DataRow("class Alice\nclass Bob\nAlice <|-- Bob", "Alice")]
		[DataRow("!include <C4/C4_Context>\nPerson(a, \"Alice\")", "Alice")]
		public async Task Test_01_Diagrams(string Diagram, string ExpectedText)
		{
			Assert.Contains(ExpectedText, await Draw(Diagram));
		}

		[TestMethod]
		[DataRow("Alice -> Bob: Hello\nnote left\n!include $File\nend note")]
		[DataRow("Alice -> Bob: Hello\nnote left\n!include file:///$File\nend note")]
		[DataRow("Alice -> Bob: Hello\nnote left\n!include ../PlantUmlSecret.json\nend note")]
		[DataRow("!$x = %load_json(\"$File\")\nAlice -> Bob: $x.Value")]
		public async Task Test_02_LocalFiles(string Diagram)
		{
			string FileName = Path.Combine(rootFolder, "PlantUmlSecret.json");
			await File.WriteAllTextAsync(FileName, "{\"Value\":\"" + secret + "\"}");

			Assert.DoesNotContain(secret, await Draw(Diagram.Replace("$File", FileName.Replace('\\', '/'))));
		}

		/// <summary>
		/// The first row of a diagram can contain the name of the file to generate. Names of files are chosen by the library.
		/// </summary>
		[TestMethod]
		[DataRow("@startuml ../PlantUmlOutside", "Hello")]
		[DataRow("@startuml \"../PlantUmlOutside\"", "Hello")]
		[DataRow("\\startuml ../PlantUmlOutside", "Hello")]
		[DataRow("<b>@startuml ../PlantUmlOutside", "Hello")]
		[DataRow("' @startuml ../PlantUmlOutside", "")]	// Contains errors, but PlantUML generates a picture showing them.
		[DataRow("@startuml PlantUmlInside", "Hello")]
		public async Task Test_03_NamesOfFiles(string FirstRow, string ExpectedText)
		{
			Assert.Contains(ExpectedText, await Draw(FirstRow, "Alice -> Bob: Hello"));

			Assert.IsEmpty(Directory.GetFiles(rootFolder, "PlantUmlOutside*"));
			Assert.IsEmpty(Directory.GetFiles(Path.Combine(rootFolder, "PlantUML"), "PlantUmlInside*"));
		}

		/// <summary>
		/// Draws a diagram, and returns the text in it. If the diagram contains errors, the text describes them.
		/// </summary>
		private static Task<string> Draw(string Diagram)
		{
			return Draw("@startuml", Diagram);
		}

		/// <summary>
		/// Draws a diagram, and returns the text in it. If the diagram contains errors, the text describes them.
		/// </summary>
		private static async Task<string> Draw(string FirstRow, string Diagram)
		{
			PlantUml.PlantUml Content = new();
			string[] Rows = (FirstRow + "\n" + Diagram + "\n' " + Guid.NewGuid().ToString() + "\n@enduml").Split('\n');
			string Html;

			using (HtmlRenderer Renderer = new(new HtmlSettings()))
			{
				MarkdownDocument Doc = await MarkdownDocument.CreateAsync(string.Empty);

				try
				{
					Assert.IsTrue(await Content.RenderHtml(Renderer, Rows, "uml", 0, Doc));
				}
				catch (Exception ex)
				{
					return ex.Message;
				}

				Html = Renderer.ToString();
			}

			Match M = ImageSource().Match(Html);
			Assert.IsTrue(M.Success, Html);

			XmlDocument Svg = new();
			Svg.LoadXml(await File.ReadAllTextAsync(Path.Combine(rootFolder, "PlantUML", M.Groups["FileName"].Value)));

			return Svg.DocumentElement.InnerText;
		}

		[GeneratedRegex("PlantUML[/\\\\](?'FileName'[0-9a-f]+[.]svg)")]
		private static partial Regex ImageSource();
	}
}
