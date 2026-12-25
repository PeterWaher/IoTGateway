using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Markdown.Latex;
using Waher.Content.Markdown.Model.Multimedia;

namespace Waher.Content.Markdown.Test
{
	/// <summary>
	/// The parser is recursive, and Markdown is received from others. Without a limit, a short text with many nested levels
	/// exhausts the stack, which terminates the process. Levels nested too deeply are shown as plain text.
	/// </summary>
	[TestClass]
	public class MarkdownNestingTests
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
		[DataRow(">", " Text", "")]
		[DataRow(">>", "Text", "<<")]
		[DataRow("<<", "Text", "")]
		[DataRow("+>", "Text", "")]
		[DataRow("*\t", "Text", "")]
		[DataRow("1.\t", "Text", "")]
		[DataRow("[ ]\t", "Text", "")]
		[DataRow("*_", "Text", "")]
		[DataRow("**a __b ", "Text", "")]
		[DataRow("__a ~~b ", "Text", "")]
		[DataRow("[", "Text", "](b)")]
		[DataRow("a^(", "Text", ")")]
		[DataRow("a^[", "Text", "]")]
		public async Task Test_01_Nested(string Before, string Inner, string After)
		{
			foreach (int Levels in new int[] { 10, 101, 2000 })
			{
				MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Nest(Before, Inner, After, Levels));

				Assert.Contains("Text", await Doc.GenerateHTML());
				Assert.IsFalse(string.IsNullOrWhiteSpace(await Doc.GeneratePlainText()));
			}
		}

		[TestMethod]
		public async Task Test_02_NormalNesting()
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Nest(">", " Text", string.Empty, 40));
			string Html = await Doc.GenerateHTML();

			Assert.AreEqual(41, Html.Split("<blockquote>").Length);
			Assert.AreEqual(41, Html.Split("</blockquote>").Length);
		}

		[TestMethod]
		public async Task Test_03_NotNested()
		{
			// The number of levels is counted correctly, also after constructs that are not accepted.

			StringBuilder sb = new();

			for (int i = 0; i < 200; i++)
				sb.Append("> *a* __b__ [c](d) *e ^(f\r\n\r\n");

			sb.Append("> **Last**");

			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(sb.ToString());

			Assert.Contains("<strong>Last</strong>", await Doc.GenerateHTML());
		}

		[TestMethod]
		[DataRow("a/b")]
		[DataRow("a\\b")]
		[DataRow("/../b.html")]
		[DataRow("\\..\\b.html")]
		[DataRow("a:b")]
		public async Task Test_04_TemporaryFile_InvalidExtension(string FileExtension)
		{
			await Assert.ThrowsExactlyAsync<ArgumentException>(() => ImageContent.GetTemporaryFile([1, 2, 3], FileExtension));
		}

		[TestMethod]
		[DataRow("png")]
		[DataRow(".png")]
		[DataRow("")]
		public async Task Test_05_TemporaryFile_ValidExtension(string FileExtension)
		{
			string FileName = await ImageContent.GetTemporaryFile([1, 2, 3], FileExtension);

			Assert.AreEqual(Path.GetFullPath(Path.GetTempPath()), Path.GetFullPath(Path.GetDirectoryName(FileName) + Path.DirectorySeparatorChar));
			Assert.AreEqual(3, new FileInfo(FileName).Length);
		}

		[TestMethod]
		public async Task Test_06_LaTeX_ContentTypeOfImage()
		{
			// The Content-Type of an embedded image must not affect where its temporary file is created.

			string Folder = "MarkdownNestingTests" + Guid.NewGuid().ToString("N");
			string FullPath = Path.Combine(Path.GetTempPath(), Folder);

			Directory.CreateDirectory(FullPath);
			try
			{
				string Data = Convert.ToBase64String(Encoding.UTF8.GetBytes("{\"a\":1}"));

				foreach (char Separator in new char[] { '/', '\\' })
				{
					MarkdownDocument Doc = await MarkdownDocument.CreateAsync("![Picture](data:application/x" + Separator + ".." + Separator +
						Folder + Separator + "Test.txt+json;base64," + Data + ")");

					await Doc.GenerateLaTeX();
				}

				Assert.IsEmpty(Directory.GetFiles(FullPath));
			}
			finally
			{
				Directory.Delete(FullPath, true);
			}
		}
	}
}
