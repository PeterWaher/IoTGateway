using System;
using System.IO;
using System.Threading.Tasks;
using Waher.Content.Images;
using Waher.Content.Markdown;
using Waher.Content.Markdown.GraphViz;
using Waher.Content.Markdown.Rendering;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;
using Waher.Script;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Transforms a report from Markdown to HTML that can be viewed without a web server. Graphs and diagrams are embedded in the HTML, as
	/// well as a style sheet, unless the report refers to other style sheets.
	/// </summary>
	public class HtmlReport : HtmlRenderer
	{
		private static readonly string cssResource = typeof(HtmlReport).Namespace + ".Styles.Report.css";

		/// <summary>
		/// Transforms a report from Markdown to HTML that can be viewed without a web server.
		/// </summary>
		private HtmlReport()
			: base(new HtmlSettings())
		{
		}

		/// <summary>
		/// Transforms a report to HTML.
		/// </summary>
		/// <param name="Report">Report to transform.</param>
		/// <param name="FileName">File name of the report. References to master files are relative to this file.</param>
		/// <returns>HTML</returns>
		public static async Task<string> ToHtml(Report Report, string FileName)
		{
			string Folder = Directory.CreateTempSubdirectory("CodeStat").FullName;

			try
			{
				GraphViz.Init(Folder);

				bool HasGraphViz = new GraphViz().Supports("dot") != Grade.NotAtAll;
				if (!HasGraphViz)
					Program.Warning("GraphViz was not found. The HTML file will not contain the diagram showing the largest solutions and projects.");

				MarkdownDocument Document = await MarkdownDocument.CreateAsync(Report.ToMarkdown(false, HasGraphViz),
					new MarkdownSettings(null, true, new Variables()), FileName, null, null);

				using HtmlReport Renderer = new();

				await Document.RenderDocument(Renderer);
				await Renderer.EmbedDiagrams(Folder);

				return Renderer.ToString();
			}
			finally
			{
				await GraphViz.Terminate();
				DeleteFolder(Folder);
			}
		}

		/// <summary>
		/// Renders the document header.
		/// </summary>
		public override async Task RenderDocumentHeader()
		{
			await base.RenderDocumentHeader();

			// Nothing but the header has been rendered at this point.

			this.Output.Replace("<head>", "<head>" + Environment.NewLine + "<meta charset=\"utf-8\"/>");

			if (!this.Document.TryGetMetaData("CSS", out _))
			{
				string Css = Resources.LoadResourceAsText(cssResource, typeof(HtmlReport).Assembly);

				this.Output.Replace("</head>", "<style>" + Environment.NewLine + Css + "</style>" + Environment.NewLine + "</head>");
			}
		}

		/// <summary>
		/// Replaces references to diagrams, as they would be published on a web server, with the diagrams themselves.
		/// </summary>
		/// <param name="Folder">Folder corresponding to the root folder of the web server.</param>
		private async Task EmbedDiagrams(string Folder)
		{
			foreach (string FileName in Directory.GetFiles(Folder, "*." + ImageCodec.FileExtensionSvg, SearchOption.AllDirectories))
			{
				string Reference = "/" + Path.GetRelativePath(Folder, FileName).Replace(Path.DirectorySeparatorChar, '/');
				byte[] Svg = await Files.ReadAllBytesAsync(FileName);

				this.Output.Replace("\"" + Reference + "\"", "\"data:" + ImageCodec.ContentTypeSvg + ";base64," + Convert.ToBase64String(Svg) + "\"");
			}
		}

		/// <summary>
		/// Deletes a temporary folder. A warning is shown, if not able to delete the folder.
		/// </summary>
		/// <param name="Folder">Folder to delete.</param>
		private static void DeleteFolder(string Folder)
		{
			try
			{
				Directory.Delete(Folder, true);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				Program.Warning("Unable to delete temporary folder " + Folder + ": " + ex.Message);
			}
		}
	}
}
