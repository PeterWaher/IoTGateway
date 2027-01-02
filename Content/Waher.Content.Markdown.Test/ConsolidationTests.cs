using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Markdown.Consolidation;
using Waher.Content.Markdown.Functions;
using Waher.Script;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Graphs;
using Waher.Script.Objects.Matrices;

namespace Waher.Content.Markdown.Test
{
	[TestClass]
	public class ConsolidationTests
	{
		private const int testTimeout = 30000;

		private const string lines = "plot2dline(1..20,(1..20)*{0})";
		private const string linesWithColor = "plot2dline(1..20,(1..20)*{0},\"Red\")";
		private const string linesWithDates = "plot2dline([DateTime(2026,12,24,h,0,0):h in 1..20],(1..20)*{0})";
		private const string linesWithUnits = "plot2dline(1..20,[x*{0} W:x in 1..20])";
		private const string linesAndAreas = "polygon2d(1..20,(1..20)*{0},Alpha(\"Blue\",32))+plot2dline(1..20,(1..20)*{0})";
		private const string verticalBars = "verticalbars([\"All\",\"Only {0}\"],[{0}/10,0.2])";
		private const string horizontalBars = "horizontalbars([\"All\",\"Only {0}\"],[{0}/10,0.2])";
		private const string canvas = "C:=Canvas(90,30);C.FillRectangle({0}*30-30,0,{0}*30,30);C";

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_01_AllSourcesReported(bool Preview)
		{
			Consolidator Consolidator = new("Test", 12);
			PreviewRecorder Recorder = new();
			ConsolidationReporter Reporter = new(Consolidator, 9, Preview, null, Recorder.Variables);

			Recorder.Continue();

			await Task.WhenAll(Enumerable.Range(1, 9).Select(i => Task.Run(() => Add(Consolidator, i, i))));

			Assert.AreEqual("S1, S2, S3, S4, S5, S6, S7, S8, S9", await GetResult(Reporter));

			if (!Preview)
				Assert.IsEmpty(Recorder.Previews);
		}

		[TestMethod]
		public async Task Test_02_OutdatedPreviewsIgnored()
		{
			Consolidator Consolidator = new("Test", 12);
			PreviewRecorder Recorder = new();
			ConsolidationReporter Reporter = new(Consolidator, 9, true, null, Recorder.Variables);

			await Add(Consolidator, 1, 1);
			await Recorder.WaitForPreviews(1);

			await Add(Consolidator, 2, 7);  // The first preview is still being presented.
			Assert.HasCount(1, Recorder.Previews);

			Recorder.Continue();
			await Recorder.WaitForPreviews(2);

			await Add(Consolidator, 8, 9);

			Assert.AreEqual("S1, S2, S3, S4, S5, S6, S7, S8, S9", await GetResult(Reporter));
			Assert.AreEqual("S1", Recorder.Previews[0]);
			Assert.AreEqual("S1, S2, S3, S4, S5, S6, S7", Recorder.Previews[1]);
			Assert.IsLessThanOrEqualTo(3, Recorder.Previews.Length);
		}

		[TestMethod]
		public async Task Test_03_FinalResultFollowsPreview()
		{
			Consolidator Consolidator = new("Test", 12);
			PreviewRecorder Recorder = new();
			ConsolidationReporter Reporter = new(Consolidator, 5, true, null, Recorder.Variables);

			await Add(Consolidator, 1, 1);
			await Recorder.WaitForPreviews(1);

			await Add(Consolidator, 2, 5);  // The first preview is still being presented.

			Task<string> Result = GetResult(Reporter);

			await Task.Delay(100);
			Assert.IsFalse(Result.IsCompleted);

			Recorder.Continue();

			Assert.AreEqual("S1, S2, S3, S4, S5", await Result);
			Assert.HasCount(1, Recorder.Previews);
		}

		[TestMethod]
		public async Task Test_04_AllPreviewsIfTimePermits()
		{
			Consolidator Consolidator = new("Test", 12);
			PreviewRecorder Recorder = new();
			ConsolidationReporter Reporter = new(Consolidator, 4, true, null, Recorder.Variables);

			Recorder.Continue();

			for (int i = 1; i <= 3; i++)
			{
				await Add(Consolidator, i, i);
				await Recorder.WaitForPreviews(i);
			}

			await Add(Consolidator, 4, 4);

			Assert.AreEqual("S1, S2, S3, S4", await GetResult(Reporter));
			Assert.AreEqual("S1|S1, S2|S1, S2, S3", string.Join('|', Recorder.Previews));
		}

		[TestMethod]
		public async Task Test_05_DefaultContent()
		{
			Consolidator Consolidator = new("Test", 12);
			PreviewRecorder Recorder = new();

			await Consolidator.AddDefault("S1", "N/A");
			await Consolidator.AddDefault("S2", "N/A");

			ConsolidationReporter Reporter = new(Consolidator, 1, false, null, Recorder.Variables);

			Recorder.Continue();
			Reporter.PreviewContent();
			await Recorder.WaitForPreviews(1);

			await Add(Consolidator, 2, 2);

			Assert.AreEqual("S1: N/A, S2", await GetResult(Reporter));
			Assert.AreEqual("S1: N/A, S2: N/A", string.Join('|', Recorder.Previews));
		}

		[TestMethod]
		[DataRow(2)]    // One source does not respond.
		[DataRow(0)]    // The number of sources is not known.
		public async Task Test_06_Timeout(int NrSources)
		{
			Consolidator Consolidator = new("Test", 12);
			ConsolidationReporter Reporter = new(Consolidator, NrSources, false, null, []);
			Task<string> Result = GetResult(Reporter, 500);

			await Add(Consolidator, 1, 1);

			Assert.AreEqual("S1", await Result);
		}

		[TestMethod]
		public async Task Test_07_Disposed()
		{
			Consolidator Consolidator = new("Test", 12);
			ConsolidationReporter Reporter = new(Consolidator, 2, false, null, []);

			await Add(Consolidator, 1, 1);
			await Consolidator.DisposeAsync();

			Assert.AreEqual("S1", await GetResult(Reporter));
		}

		[TestMethod]
		public async Task Test_08_MoreSourcesThanExpected()
		{
			Consolidator Consolidator = new("Test", 12);

			await Add(Consolidator, 1, 2);

			ConsolidationReporter Reporter = new(Consolidator, 2, false, null, []);

			await Add(Consolidator, 3, 3);

			Assert.AreEqual("S1, S2, S3", await GetResult(Reporter));
		}

		[TestMethod]
		public async Task Test_09_InvalidContent()
		{
			const string InvalidGraph = "```Graph\r\n<NotAGraph/>\r\n```";

			Consolidator Consolidator = new("Test", 12);
			ConsolidationReporter Reporter = new(Consolidator, 1, false, null, []);

			await Consolidator.Add("S1", InvalidGraph);
			await Assert.ThrowsAsync<Exception>(() => Reporter.WaitForResult(testTimeout));

			// Errors in previews are ignored.

			PreviewRecorder Recorder = new();

			Consolidator = new Consolidator("Test", 12);
			Reporter = new ConsolidationReporter(Consolidator, 2, true, null, Recorder.Variables);
			Recorder.Continue();

			await Consolidator.Add("S1", InvalidGraph);
			await Task.Delay(100);
			await Consolidator.Add("S2", InvalidGraph);

			Assert.IsNotNull(await Reporter.WaitForResult(testTimeout));
			Assert.IsEmpty(Recorder.Previews);
		}

		[TestMethod]
		public async Task Test_10_GraphsGeneratedInParallel()
		{
			const int NrSources = 26;
			Consolidator Consolidator = new("Test", NrSources);

			for (int i = 1; i <= NrSources; i++)
				await AddGraph(Consolidator, i, lines);

			string[] Results = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => Task.Run(Consolidator.GenerateMarkdownAsync)));

			foreach (string Result in Results)
			{
				Assert.StartsWith("```Graph", Result);
				Assert.AreEqual(Results[0], Result);

				for (int i = 1; i <= NrSources; i++)
					Assert.Contains("\"S" + i.ToString() + "\"", Result);
			}
		}

		[TestMethod]
		public async Task Test_11_NamedSources()
		{
			Consolidator Consolidator = new("Test", 12);
			ConsolidationReporter Reporter = new(Consolidator, ["S1", "S2"], false, null, []);
			Task<string> Result = GetResult(Reporter);

			await Add(Consolidator, 2, 4);  // Sources that are not expected to report anything are included, but not counted.

			await Task.Delay(100);
			Assert.IsFalse(Result.IsCompleted);

			await Add(Consolidator, 1, 1);

			Assert.AreEqual("S1, S2, S3, S4", await Result);
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_12_SourceUnavailable(bool LastSourceReports)
		{
			Consolidator Consolidator = new("Test", 12);

			for (int i = 1; i <= 3; i++)
				await Consolidator.AddDefault("S" + i.ToString(), "N/A");

			ConsolidationReporter Reporter = new(Consolidator, ["S1", "S2", "S3"], false, null, []);
			Task<string> Result = GetResult(Reporter);

			await Add(Consolidator, 1, 1);
			Reporter.SourceUnavailable("S1");   // Has already reported its content.
			Reporter.SourceUnavailable("S2");
			Reporter.SourceUnavailable("S2");
			Reporter.SourceUnavailable("S4");   // Not expected to report anything.

			await Task.Delay(100);
			Assert.IsFalse(Result.IsCompleted);

			if (LastSourceReports)
			{
				await Add(Consolidator, 3, 3);
				Assert.AreEqual("S1, S2: N/A, S3", await Result);
			}
			else
			{
				Reporter.SourceUnavailable("S3");
				Assert.AreEqual("S1, S2: N/A, S3: N/A", await Result);
			}
		}

		[TestMethod]
		[DataRow(0)]    // No source is available.
		[DataRow(2)]    // All sources have already reported their content.
		public async Task Test_13_NothingToWaitFor(int NrSources)
		{
			Consolidator Consolidator = new("Test", 12);

			await Consolidator.AddDefault("S3", "N/A");
			await Add(Consolidator, 1, NrSources);

			ConsolidationReporter Reporter = new(Consolidator, Enumerable.Range(1, NrSources).Select(i => "S" + i.ToString()), false, null, []);

			Assert.AreEqual(NrSources == 0 ? "S3: N/A" : "S1, S2, S3: N/A", await GetResult(Reporter));
		}

		[TestMethod]
		public async Task Test_14_SourceUnavailable_NamesNotKnown()
		{
			Consolidator Consolidator = new("Test", 12);
			ConsolidationReporter Reporter = new(Consolidator, 2, false, null, []);
			Task<string> Result = GetResult(Reporter);

			await Add(Consolidator, 1, 1);
			Reporter.SourceUnavailable("S2");

			await Task.Delay(100);
			Assert.IsFalse(Result.IsCompleted);

			await Add(Consolidator, 2, 2);

			Assert.AreEqual("S1, S2", await Result);
		}

		[TestMethod]
		[DataRow(lines)]
		[DataRow(linesWithColor)]
		[DataRow(linesWithDates)]
		[DataRow(linesWithUnits)]
		[DataRow(linesAndAreas)]
		[DataRow(verticalBars)]
		[DataRow(horizontalBars)]
		public async Task Test_15_GraphResults(string Script)
		{
			Consolidator Consolidator = new("Test", 12);

			for (int i = 1; i <= 3; i++)
			{
				await AddGraph(Consolidator, i, Script);
				await CheckResult(Consolidator, 1);
			}

			await Consolidator.Add("S4", "<font class=\"error\">Not available.</font>");
			await CheckResult(Consolidator, 1);
		}

		[TestMethod]
		public async Task Test_16_GraphsNotConvertedToText()
		{
			Consolidator Consolidator = new("Test", 12);
			PreviewRecorder Recorder = new(GetFirstValues);
			ConsolidationReporter Reporter = new(Consolidator, 3, true, null, Recorder.Variables);

			Recorder.Continue();

			for (int i = 1; i <= 3; i++)
			{
				string Markdown = GetMarkdown(await GetGraph("plot2dline([1,2],[{0}.5,9])", i));

				// Graphs are converted to text with fewer digits.

				await Consolidator.Add("S" + i.ToString(), Markdown.Replace(".5", ".123456789"));

				if (i < 3)
					await Recorder.WaitForPreviews(i);
			}

			Assert.AreEqual("1.123456789, 2.123456789, 3.123456789", GetFirstValues(await Reporter.WaitForResult(testTimeout)));
			Assert.AreEqual("1.123456789, 2.123456789", Recorder.Previews[1]);
		}

		[TestMethod]
		public async Task Test_17_Bitmaps()
		{
			Consolidator Consolidator = new("Test", 12);

			for (int i = 1; i <= 2; i++)
			{
				Graph G = await GetGraph(lines, i);

				await Consolidator.Add("S" + i.ToString(), GetMarkdown(new GraphBitmap([], G.CreatePixels())));
				await CheckResult(Consolidator, 1);
			}
		}

		[TestMethod]
		public async Task Test_18_IncompatibleGraphs()
		{
			Consolidator Consolidator = new("Test", 12);

			await AddGraph(Consolidator, 1, lines);
			await AddGraph(Consolidator, 2, linesWithDates);

			await CheckResult(Consolidator, 0);  // The graphs are presented separately, in a list.
		}

		[TestMethod]
		public async Task Test_19_OnlyOneSourceHasGraph()
		{
			Consolidator Consolidator = new("Test", 12);

			await Consolidator.Add("S1", string.Empty);
			await AddGraph(Consolidator, 2, lines);

			await CheckResult(Consolidator, 1);
		}

		[TestMethod]
		[DataRow("", "S3,S1,S2", "S3=0, S1=1, S2=2")]               // Names not known: In the order in which graphs are reported.
		[DataRow("S1,S2,S3,S4", "S3,S1", "S1=0, S3=2")]             // Only depends on the names.
		[DataRow("S1,S2,S3,S4", "S1,S3,S4", "S1=0, S3=2, S4=3")]
		[DataRow("S4,S2,S1,S3,S1", "S3,S1", "S1=0, S3=2")]          // Regardless of the order of the names.
		[DataRow("b,A,C,a", "C,b,a,A", "A=0, a=1, b=2, C=3")]
		[DataRow("S1,S2", "S3,S2", "S2=1, S3=2")]                   // S3 is not one of the possible sources.
		[DataRow("a,b,c,d,e,f,g,h,i,j,k,l", "m,b", "b=1, m=0")]     // All colors are taken: m shares color with a.
		public async Task Test_20_ColorsOfSources(string PossibleSources, string ReportingSources, string Expected)
		{
			Consolidator Consolidator = string.IsNullOrEmpty(PossibleSources) ? new("Test", 12) : new("Test", PossibleSources.Split(','));
			SKColor[] Palette = Consolidator.CreatePalette(12);

			foreach (string Source in ReportingSources.Split(','))
			{
				await Consolidator.Add(Source, GetMarkdown(await GetGraph(lines, 1)));
				await Consolidator.GenerateResultAsync();
			}

			Assert.AreEqual(Expected, string.Join(", ", (await GetLegend(Consolidator)).
				Select(P => P.Key + "=" + Array.IndexOf(Palette, P.Value).ToString())));
		}

		/// <summary>
		/// The same sources have the same colors in different graphs, even if not all sources report a graph.
		/// </summary>
		[TestMethod]
		[DataRow(lines)]
		[DataRow(verticalBars)]
		[DataRow(horizontalBars)]
		public async Task Test_21_SameColorsInDifferentGraphs(string Script)
		{
			const int NrSources = 28;
			string[] Sources = [.. Enumerable.Range(1, NrSources).Select(i => "S" + i.ToString())];
			Consolidator First = new("Test1", Sources);
			Consolidator Second = new("Test2", Sources.Reverse());

			for (int i = 1; i <= NrSources; i++)
				await AddGraph(First, i, lines);

			Dictionary<string, SKColor> Colors = new(await GetLegend(First));
			Assert.HasCount(NrSources, Colors.Values.Distinct());

			foreach (int i in new int[] { 17, 5, 28, 3 })
			{
				await AddGraph(Second, i, Script);

				Graph2D G = (Graph2D)GetGraphs(await Second.GenerateResultAsync())[0];
				KeyValuePair<string, SKColor>[] Legend = await GetLegend(Second);

				foreach (KeyValuePair<string, SKColor> P in Legend)
					Assert.AreEqual(Colors[P.Key], P.Value, P.Key);

				Assert.AreEqual(string.Join(", ", Legend.Select(P => P.Value)), string.Join(", ", G.Parameters.Select(P => P[0])));
			}

			Assert.AreEqual("S17, S28, S3, S5", string.Join(", ", (await GetLegend(Second)).Select(P => P.Key)));
		}

		[TestMethod]
		public async Task Test_22_CanvasGraphs()
		{
			Consolidator Consolidator = new("Test", 12);

			for (int i = 1; i <= 3; i++)
			{
				await AddGraph(Consolidator, i, canvas);

				Graph G = GetGraphs(await Consolidator.GenerateResultAsync())[0];
				KeyValuePair<string, SKColor>[] Legend = await GetLegend(Consolidator);
				using SKBitmap Bitmap = SKBitmap.Decode(G.CreatePixels().EncodeAsPng());

				Assert.HasCount(i, Legend.Select(P => P.Value).Distinct());

				for (int j = 1; j <= 3; j++)
					Assert.AreEqual(j <= i ? Legend[j - 1].Value : SKColors.White, Bitmap.GetPixel(j * 30 - 15, 15));
			}
		}

		[TestMethod]
		[DataRow(lines)]
		[DataRow(canvas)]
		public async Task Test_23_UpdatedGraphKeepsColor(string Script)
		{
			Consolidator Consolidator = new("Test", 12);

			await Consolidator.Add("S1", GetMarkdown(await GetGraph(Script, 1)), "Id1");
			await AddGraph(Consolidator, 2, Script);

			KeyValuePair<string, SKColor>[] Legend = await GetLegend(Consolidator);

			await Consolidator.Update("S1", GetMarkdown(await GetGraph(Script, 3)), "Id1");

			CollectionAssert.AreEqual(Legend, await GetLegend(Consolidator));
		}

		/// <summary>
		/// Graphs with their own colors are not in the legend, and do not use up the colors of the others.
		/// </summary>
		[TestMethod]
		public async Task Test_24_GraphsWithOwnColor()
		{
			Consolidator Consolidator = new("Test", 12);

			await AddGraph(Consolidator, 1, linesWithColor);
			await AddGraph(Consolidator, 2, lines);
			await AddGraph(Consolidator, 3, lines);
			await AddGraph(Consolidator, 4, linesWithColor);

			KeyValuePair<string, SKColor>[] Legend = await GetLegend(Consolidator);
			SKColor[] Palette = Consolidator.CreatePalette(12);

			CollectionAssert.AreEqual(new KeyValuePair<string, SKColor>[] { new("S2", Palette[0]), new("S3", Palette[1]) }, Legend);
		}

		/// <summary>
		/// Chat messages have no headers. The first paragraph is part of the response, also if it looks like a header.
		/// </summary>
		[TestMethod]
		public async Task Test_25_ResponsesLookingLikeHeaders()
		{
			Consolidator Consolidator = new("Test", 12);

			await Consolidator.AddDefault("S1", "Status: Unknown");
			await Consolidator.Add("S2", "Status: Running");
			await Consolidator.Add("S3", "Status: Starting", "Id");
			await Consolidator.Update("S3", "Status: Started", "Id");

			Assert.AreEqual("S1: Status: Unknown, S2: Status: Running, S3: Status: Started", GetSources(await Consolidator.GenerateResultAsync()));
		}

		private static async Task Add(Consolidator Consolidator, int From, int To)
		{
			for (int i = From; i <= To; i++)
				await Consolidator.Add("S" + i.ToString(), "Response " + i.ToString());
		}

		private static async Task AddGraph(Consolidator Consolidator, int Source, string Script)
		{
			await Consolidator.Add("S" + Source.ToString(), GetMarkdown(await GetGraph(Script, Source)));
		}

		/// <summary>
		/// Gets the graph of a source. {0} in the script is replaced by the number of the source.
		/// </summary>
		private static async Task<Graph> GetGraph(string Script, int Source)
		{
			return (Graph)await new Expression(Script.Replace("{0}", Source.ToString())).EvaluateAsync([]);
		}

		private static string GetMarkdown(Graph Graph)
		{
			StringBuilder sb = new();

			sb.AppendLine("```Graph");
			Graph.ToXml(sb);
			sb.AppendLine();
			sb.AppendLine("```");

			return sb.ToString();
		}

		/// <summary>
		/// Checks that the result is the same as when the consolidated Markdown is converted to a script element, and that the
		/// result can be changed, without affecting the content of the consolidator.
		/// </summary>
		private static async Task CheckResult(Consolidator Consolidator, int ExpectedNrGraphs)
		{
			string Markdown = await Consolidator.GenerateMarkdownAsync();
			string Expected = Describe(await FromMarkdown.Evaluate(Markdown, null));
			IElement Result = await Consolidator.GenerateResultAsync();
			Graph[] Graphs = GetGraphs(Result);

			Assert.HasCount(ExpectedNrGraphs, Graphs);
			Assert.AreEqual(Expected, Describe(Result));

			foreach (Graph2D G in Graphs.OfType<Graph2D>())
			{
				foreach (IVector Vector in G.X.Concat(G.Y))
					Vector.SetElement(0, Vector.GetElement(1));

				foreach (object[] Parameters in G.Parameters)
					Array.Clear(Parameters);

				G.X.Clear();
				G.Y.Clear();
				G.Parameters.Clear();
				G.Title = "Changed";
			}

			Assert.AreEqual(Expected, Describe(await Consolidator.GenerateResultAsync()), "Next result affected.");
			Assert.AreEqual(Markdown, await Consolidator.GenerateMarkdownAsync(), "Markdown affected.");
		}

		/// <summary>
		/// Gets the graphs in a result, which is either a graph, or a vector containing graphs, legends, tables, etc.
		/// </summary>
		private static Graph[] GetGraphs(IElement Result)
		{
			return [.. (Result is IVector V ? V.VectorElements : [Result]).OfType<Graph>()];
		}

		/// <summary>
		/// Gets the first value of each series in a graph.
		/// </summary>
		private static string GetFirstValues(IElement Result)
		{
			return string.Join(", ", ((Graph2D)GetGraphs(Result)[0]).Y.Select(Values => Values.GetElement(0).ToString()));
		}

		/// <summary>
		/// Gets the names and colors in the legend of a consolidated graph.
		/// </summary>
		private static async Task<KeyValuePair<string, SKColor>[]> GetLegend(Consolidator Consolidator)
		{
			string Markdown = await Consolidator.GenerateMarkdownAsync();
			string Layout = Markdown[(Markdown.IndexOf("```layout") + 9)..];
			XmlDocument Doc = new();

			Doc.LoadXml(Layout[..Layout.IndexOf("```")]);

			IEnumerable<string> Names = Doc.GetElementsByTagName("Label").Cast<XmlElement>().Select(E => E.GetAttribute("text"));
			IEnumerable<SKColor> Colors = Doc.GetElementsByTagName("SolidBackground").Cast<XmlElement>().Select(E => SKColor.Parse(E.GetAttribute("color")));

			return [.. Names.Zip(Colors, KeyValuePair.Create)];
		}

		/// <summary>
		/// Describes the type and content of a result, including how graphs are drawn.
		/// </summary>
		private static string Describe(IElement Result)
		{
			if (Result is Graph G)
			{
				StringBuilder sb = new();

				G.ToXml(sb);
				sb.Append(Convert.ToHexString(SHA256.HashData(G.CreatePixels().Binary)));

				return sb.ToString();
			}
			else if (Result is IVector V)
				return Result.GetType().Name + "[" + string.Join(", ", V.VectorElements.Select(Describe)) + "]";
			else
				return Result.GetType().Name + "(" + Result.ToString() + ")";
		}

		/// <summary>
		/// Gets the consolidated result. If no maximum time is given, a result is only available if the reporter detects by itself
		/// that the content is complete.
		/// </summary>
		private static async Task<string> GetResult(ConsolidationReporter Reporter, int TimeoutMilliseconds = int.MaxValue)
		{
			return GetSources(await Reporter.WaitForResult(TimeoutMilliseconds).WaitAsync(TimeSpan.FromMilliseconds(testTimeout)));
		}

		/// <summary>
		/// Gets the sources in a consolidated table, together with their responses, if not the expected ones.
		/// </summary>
		private static string GetSources(IElement Result)
		{
			ObjectMatrix M = Result as ObjectMatrix ?? throw new Exception("Unexpected result: " + Result?.GetType().FullName);
			StringBuilder sb = new();

			for (int Row = 0; Row < M.Rows; Row++)
			{
				string Source = M.GetElement(1, Row).AssociatedObjectValue.ToString().Trim('`');
				string Response = M.GetElement(2, Row).AssociatedObjectValue.ToString();

				if (Row > 0)
					sb.Append(", ");

				sb.Append(Source);

				if (Response != "Response " + Source[1..])
				{
					sb.Append(": ");
					sb.Append(Response);
				}
			}

			return sb.ToString();
		}

		/// <summary>
		/// Records previews. It takes until <see cref="Continue"/> is called to present them.
		/// </summary>
		private class PreviewRecorder
		{
			private readonly TaskCompletionSource<bool> canContinue = new(TaskCreationOptions.RunContinuationsAsynchronously);
			private readonly List<string> previews = [];

			public PreviewRecorder()
				: this(GetSources)
			{
			}

			public PreviewRecorder(Func<IElement, string> Describe)
			{
				this.Variables.OnPreview += async (_, e) =>
				{
					lock (this.previews)
					{
						this.previews.Add(Describe(e.Preview));
					}

					await this.canContinue.Task;
				};
			}

			public Variables Variables { get; } = [];

			public string[] Previews
			{
				get
				{
					lock (this.previews)
					{
						return [.. this.previews];
					}
				}
			}

			public void Continue()
			{
				this.canContinue.TrySetResult(true);
			}

			public async Task WaitForPreviews(int Count)
			{
				DateTime End = DateTime.UtcNow.AddMilliseconds(testTimeout);

				while (this.Previews.Length < Count)
				{
					Assert.IsLessThan(End, DateTime.UtcNow, "Expected " + Count.ToString() + " previews, got " + this.Previews.Length.ToString());
					await Task.Delay(5);
				}
			}
		}
	}
}
