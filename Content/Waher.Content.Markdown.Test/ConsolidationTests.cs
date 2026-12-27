using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Markdown.Consolidation;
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
			{
				Graph G = (Graph)await new Expression("plot2dline(1..10,(1..10)*" + i.ToString() + ")").EvaluateAsync([]);
				StringBuilder sb = new();

				sb.AppendLine("```Graph");
				G.ToXml(sb);
				sb.AppendLine();
				sb.AppendLine("```");

				await Consolidator.Add("S" + i.ToString(), sb.ToString());
			}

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

		private static async Task Add(Consolidator Consolidator, int From, int To)
		{
			for (int i = From; i <= To; i++)
				await Consolidator.Add("S" + i.ToString(), "Response " + i.ToString());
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
			{
				this.Variables.OnPreview += async (_, e) =>
				{
					lock (this.previews)
					{
						this.previews.Add(GetSources(e.Preview));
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
