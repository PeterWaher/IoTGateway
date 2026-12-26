using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Layout.Layout2D.Exceptions;
using Waher.Layout.Layout2D.Functions;
using Waher.Script;

namespace Waher.Layout.Layout2D.Test
{
	/// <summary>
	/// Tests with layouts written by others, trying to end the process, or to avoid checks of what is permitted.
	/// </summary>
	[TestClass]
	public class SecurityTests
	{
		private const string start = "<Layout2D xmlns=\"http://waher.se/Schema/Layout2D.xsd\" background=\"B\" pen=\"P\" font=\"F\" textColor=\"Black\">" +
			"<SolidPen id=\"P\" color=\"Black\" width=\"1px\"/><SolidBackground id=\"B\" color=\"White\"/><Font id=\"F\" name=\"Arial\" size=\"12pt\" color=\"Black\"/>" +
			"<Rectangle x=\"0%\" y=\"0%\" x2=\"100%\" y2=\"100%\" pen=\"P\" fill=\"B\"/>";
		private const string end = "</Layout2D>";

		[TestMethod]
		[DataRow("<Vertical>", "</Vertical>")]
		[DataRow("<Overlays>", "</Overlays>")]
		[DataRow("<Cell>", "</Cell>")]
		[DataRow("<Rotate degrees=\"1\">", "</Rotate>")]
		public async Task Test_01_DeepNesting(string Start, string End)
		{
			string Xml = Nest(Start, End, 5000);

			await Assert.ThrowsExactlyAsync<XmlNestingDepthException>(() => Layout2DDocument.FromXml(Xml, false, new Variables()));

			XmlDocument Doc = new();
			Doc.LoadXml(Xml);

			await Assert.ThrowsExactlyAsync<LayoutSyntaxException>(() => Layout2DDocument.FromXml(Doc, new Variables()));

			// Elements in the layout are nested in one level more than the elements added.
			await Render(Nest(Start, End, Expression.MaxNestingDepth - 1)[start.Length..^end.Length], null);
		}

		private static string Nest(string Start, string End, int Levels)
		{
			StringBuilder sb = new(start);

			sb.Insert(sb.Length, Start, Levels);
			sb.Insert(sb.Length, End, Levels);
			sb.Append(end);

			return sb.ToString();
		}

		[TestMethod]
		[DataRow("<Copy id=\"A\" ref=\"A\"/>")]
		[DataRow("<Vertical id=\"A\"><Copy ref=\"A\"/><Copy ref=\"A\"/></Vertical>")]
		[DataRow("<Vertical id=\"A\"><Copy ref=\"B\"/></Vertical><Vertical id=\"B\"><Copy ref=\"A\"/></Vertical>")]
		public async Task Test_02_SelfReferences(string Content)
		{
			Layout2DDocument Doc = await Layout2DDocument.FromXml(start + Content + end, false, new Variables());
			RenderSettings Settings = await Doc.GetRenderSettings([]);

			await Assert.ThrowsExactlyAsync<LayoutException>(() => Doc.Render(Settings));
		}

		[TestMethod]
		public async Task Test_03_SelfReferences_Path()
		{
			await Render("<Path pen=\"P\"><MoveTo x=\"0px\" y=\"0px\"/><Replay id=\"R\" ref=\"R\"/><LineTo x=\"10px\" y=\"10px\"/></Path>", null);
		}

		[TestMethod]
		[DataRow("<Rectangle x=\"0%\" y=\"0%\" x2=\"100%\" y2=\"100%\" pen=\"P\" fill=\"{x:=1;'B'}\"/>", false)]
		[DataRow("<Script x=\"0%\" y=\"0%\" expression=\"x:=1\" halign=\"Left\" valign=\"Top\"/>", false)]
		[DataRow("<ForEach variable=\"i\" expression=\"x:=1;[1,2]\"><Label x=\"0%\" y=\"0%\" text=\"a\" halign=\"Left\" valign=\"Top\"/></ForEach>", false)]
		[DataRow("<Cell width=\"100%\" height=\"100%\"><Paragraph font=\"F\" halign=\"Left\" valign=\"Top\"><InlineScript expression=\"x:=1\"/></Paragraph></Cell>", false)]
		[DataRow("<Label x=\"0%\" y=\"0%\" text=\"{{x:=1}}\" halign=\"Left\" valign=\"Top\"/>", true)]
		public async Task Test_04_ScriptIsChecked(string Content, bool Preprocess)
		{
			List<string> Checked = [];
			Variables Variables = [];

			await Render(Content, Variables, Preprocess, (Exp) =>
			{
				Checked.Add(Exp.Script);
				return Task.CompletedTask;
			});

			Assert.IsTrue(Variables.ContainsVariable("x"), "Script not evaluated.");
			Assert.IsTrue(Checked.Exists((s) => s.StartsWith("x:=1")), "Script not checked.");

			Variables = [];

			try
			{
				await Render(Content, Variables, Preprocess, (_) => throw new UnauthorizedAccessException());
			}
			catch (Exception)
			{
				// Depending on where the script is, the layout cannot be rendered.
			}

			Assert.IsFalse(Variables.ContainsVariable("x"), "Script evaluated.");
		}

		private static Task Render(string Content, Variables Variables)
		{
			return Render(Content, Variables ?? [], false, null);
		}

		private static async Task Render(string Content, Variables Variables, bool Preprocess, Func<Expression, Task> CheckScript)
		{
			Layout2DDocument Doc = await Layout2DDocument.FromXml(start + Content + end, Preprocess, Variables, CheckScript);
			RenderSettings Settings = await Doc.GetRenderSettings(Variables);

			(await Doc.Render(Settings)).Key.Dispose();
		}

		[TestMethod]
		[DataRow("{x:=1}")]
		[DataRow("{{x:=1}}")]
		[DataRow("a{{x:=1}}")]
		public async Task Test_05_LegendLabels(string Label)
		{
			Variables Variables = [];

			await Legend.CreateAsync([Label, "Label"], [SKColors.Red, SKColors.Blue], SKColors.Black, 2, Variables);

			Assert.IsFalse(Variables.ContainsVariable("x"));
		}
	}
}