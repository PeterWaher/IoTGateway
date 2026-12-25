using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using Waher.Script.Graphs;

namespace Waher.Script.Test
{
	/// <summary>
	/// Tests the script elements permitted in exported graphs. Anyone can write such a graph in a Markdown text, and it
	/// is shown even if script is not allowed in the text. Only values are therefore permitted.
	/// </summary>
	[TestClass]
	public partial class GraphElementTests
	{
		[TestMethod]
		[DataRow("Evaluate(\"6007*7\")")]
		[DataRow("[Evaluate(\"6007*7\")]")]
		[DataRow("DateTime(Evaluate(\"6007*7\"))")]
		[DataRow("Color(Evaluate(\"6007*7\"))")]
		[DataRow("f:=Evaluate")]
		[DataRow("f:=Evaluate;f(\"6007*7\")")]
		[DataRow("x->x+1")]
		[DataRow("i:=0;while i<10 do i:=i+1")]
		[DataRow("i:=0;do i:=i+1 while i<10")]
		[DataRow("for i:=1 to 10 do i")]
		[DataRow("foreach i in [1,2] do i")]
		[DataRow("[foreach i in [1,2] do i]")]
		[DataRow("return(1)")]
		public async Task Test_01_Execution_Prohibited(string Script)
		{
			await AssertProhibited(Script, new Variables());
		}

		[TestMethod]
		[DataRow("System.Environment.MachineName")]
		[DataRow("[System.Environment.MachineName,\"B\"]")]
		[DataRow("[System.Environment.MachineName.Length]")]
		[DataRow("[1,2,3].Length")]
		[DataRow("[1,2,3].(\"Length\")")]
		[DataRow("{\"a\":1}")]
		[DataRow("System.Environment.ExitCode:=1")]
		[DataRow("System.DayOfWeek")]
		[DataRow("System.DayOfWeek.Monday.GetType()")]
		[DataRow("System.DayOfWeek.Monday.HasFlag")]
		[DataRow("System.DayOfWeek.NoSuchDay")]
		[DataRow("[1,2,3][1]")]
		public async Task Test_02_Members_Prohibited(string Script)
		{
			await AssertProhibited(Script, new Variables());
		}

		[TestMethod]
		[DataRow("X2")]
		[DataRow("Global")]
		[DataRow("Variables")]
		[DataRow("Now")]
		[DataRow("[X1,X1]")]
		[DataRow("X2:=X1")]
		[DataRow("X2:=[X1]")]
		[DataRow("X1+X1")]
		[DataRow("-X1")]
		[DataRow("X1 m")]
		[DataRow("[X2:=1]")]
		[DataRow("X2:=X3:=1")]
		public async Task Test_03_Variables_Prohibited(string Script)
		{
			Variables v = new();
			await Graph.ParseAsync("X1:=[1,2,3]", v);

			await AssertProhibited(Script, v);
		}

		[TestMethod]
		[DataRow("1..1000000000")]
		[DataRow("170!")]
		[DataRow("10^10")]
		[DataRow("\"a\"+\"b\"")]
		[DataRow("2*3")]
		[DataRow("1/2/3")]
		[DataRow("[1,2]/[1,2,3]")]
		[DataRow("[1,2] ± [1,2,3]")]
		public async Task Test_04_Calculations_Prohibited(string Script)
		{
			await AssertProhibited(Script, new Variables());
		}

		private static async Task AssertProhibited(string Script, Variables Variables)
		{
			await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => Graph.ParseAsync(Script, Variables));
		}

		[TestMethod]
		[DataRow("plot2dline([1,2,3],[-1,2.5E-05,3E+20],'Red',5)")]
		[DataRow("plot2dline([1,2],[Infinity,1])")]
		[DataRow("plot2dcurve([1,2,3],[1,3,2],Color('Blue'))")]
		[DataRow("plot2darea([1,2,3],[1,2,3],Alpha('Red',128))")]
		[DataRow("plot2dline([DateTime(2026,12,24),DateTime(2026,12,25,1,2,3)],[1,2])")]
		[DataRow("plot2dline([DateTimeUtc(2026,12,24),DateTimeUtc(2026,12,25,1,2,3)],[1,2])")]
		[DataRow("plot2dline([TimeSpan(1,0,0),TimeSpan(1,2,0,0)],[1,2])")]
		[DataRow("plot2dline([1 s,2 s],[20.5 °C,21 °C])")]
		[DataRow("plot2dline([1 s,2 s],[1 m/s^2,2 m/s^2])")]
		[DataRow("plot2dline([1,2],[45 °,90 °])")]
		[DataRow("plot2dline([1,2],[45 %,90 %])")]
		[DataRow("plot2dline([1,2],[45 ‰,90 ‰])")]
		[DataRow("plot2dline([1,2],[45 ‱,90 ‱])")]
		[DataRow("plot2dline([1,2,3],[1±0.1,2±0.1,-3±0.1])")]
		[DataRow("plot2dline([1,2,3],[1 m ± 0.1 m,2 m ± 0.1 m,3 m ± 0.1 m])")]
		[DataRow("x:=1..10;scatter2d(x,x.^2)")]
		[DataRow("x:=[1,2,3];y:=[1,2,3];plot2dline(x,y)+scatter2d(x,y,'Red',4)")]
		[DataRow("G:=plot2dline([1,2,3],[1,2,3]);G.MinX:=0;G.MaxX:=5;G.Title:='T';G")]
		[DataRow("verticalbars(['a\"b','c\\\\d'],[1,2])")]
		[DataRow("verticalbars([null,'x'],[1,2])")]
		[DataRow("verticalbars([#1/#3,#-2/#3],[1,2])")]
		[DataRow("verticalbars([System.DayOfWeek.Friday,System.DayOfWeek.Monday],[1,2])")]
		[DataRow("horizontalbars(['A','B'],[1,2])")]
		public async Task Test_05_Exported_Graphs_Can_Be_Imported(string Script)
		{
			Graph Graph = await Expression.EvalAsync(Script) as Graph;
			Assert.IsNotNull(Graph);

			string Xml = Graph.ToXml();
			Graph Imported = await Import(Xml);

			Assert.IsNotNull(Imported.CreatePixels());
			Assert.AreEqual(GetValues(Xml), GetValues(Imported.ToXml()));
		}

		private static string GetValues(string Xml)
		{
			XmlDocument Doc = new();
			Doc.LoadXml(Xml);

			return Doc.DocumentElement.FirstChild.InnerXml;
		}

		private static Task<Graph> Import(string Xml)
		{
			XmlDocument Doc = new();
			Doc.LoadXml(Xml);

			return Graph.Import(Doc.DocumentElement);
		}

		/// <summary>
		/// Class that is neither a graph nor a painter.
		/// </summary>
		public class NotPartOfGraph
		{
			internal static int nrCreated = 0;

			public NotPartOfGraph()
			{
				nrCreated++;
			}
		}

		[TestMethod]
		[DataRow("plot2dline([1,2],[1,2])")]
		[DataRow("x:=Columns(1..2);z:=Rows(1..2);linemesh3d(x,x,z)")]
		public async Task Test_06_Other_Types_Are_Not_Created(string Script)
		{
			Graph Graph = (Graph)await Expression.EvalAsync(Script);
			string Xml = NormalsElement().Replace(Graph.ToXml(), string.Empty);	// Checked before the painter.
			string TypeName = typeof(NotPartOfGraph).FullName;

			Assert.IsNotNull(Waher.Runtime.Inventory.Types.GetType(TypeName));

			await Assert.ThrowsAsync<Exception>(() => Import(Xml.Replace(
				"type=\"" + Graph.GetType().FullName + "\"", "type=\"" + TypeName + "\"")));

			int i = Xml.IndexOf("<Painter>") + 9;
			Assert.IsGreaterThan(9, i);

			await Assert.ThrowsAsync<Exception>(() => Import(Xml[..i] + TypeName + Xml[Xml.IndexOf('<', i)..]));

			Assert.AreEqual(0, NotPartOfGraph.nrCreated);
		}

		[GeneratedRegex("<Normals>.*?</Normals>", RegexOptions.Singleline)]
		private static partial Regex NormalsElement();

		private const string graph = "<Graph xmlns=\"http://waher.se/Schema/Graph.xsd\" type=\"Waher.Script.Graphs.Graph2D\"><Graph2D/>";
		private const string graph3D = "<Graph xmlns=\"http://waher.se/Schema/Graph.xsd\" type=\"Waher.Script.Graphs3D.Graph3D\">";
		private const string canvas = "<Graph xmlns=\"http://waher.se/Schema/Graph.xsd\" type=\"Waher.Script.Graphs.Canvas2D.CanvasGraph\">";
		private const string canvas3D = "<Graph xmlns=\"http://waher.se/Schema/Graph.xsd\" type=\"Waher.Script.Graphs3D.Canvas3D\">";

		[TestMethod]
		[DataRow(graph + "<Settings width=\"7680\" height=\"4320\"/></Graph>")]
		[DataRow(graph3D + "<Graph3D overSampling=\"2\"/><Settings width=\"3840\" height=\"2160\"/></Graph>")]
		[DataRow(canvas + "<CanvasGraph width=\"7680\" height=\"4320\"/></Graph>")]
		[DataRow(canvas3D + "<Canvas3D width=\"640\" height=\"480\" overSampling=\"3\"/></Graph>")]
		public async Task Test_07_Normal_Sizes_Permitted(string Xml)
		{
			Assert.IsNotNull(await Import(Xml));
		}

		[TestMethod]
		[DataRow(graph + "<Settings width=\"8192\" height=\"8192\"/></Graph>")]
		[DataRow(graph + "<Settings width=\"2147483647\" height=\"2147483647\"/></Graph>")]
		[DataRow(graph + "<Settings width=\"0\" height=\"480\"/></Graph>")]
		[DataRow(graph + "<Settings width=\"640\" height=\"-1\"/></Graph>")]
		[DataRow(graph3D + "<Graph3D overSampling=\"100\"/></Graph>")]
		[DataRow(graph3D + "<Graph3D overSampling=\"0\"/></Graph>")]
		[DataRow(graph3D + "<Graph3D overSampling=\"2\"/><Settings width=\"7680\" height=\"4320\"/></Graph>")]
		[DataRow(canvas + "<CanvasGraph width=\"8192\" height=\"8192\"/></Graph>")]
		[DataRow(canvas3D + "<Canvas3D width=\"8192\" height=\"8192\" overSampling=\"1\"/></Graph>")]
		[DataRow(canvas3D + "<Canvas3D width=\"640\" height=\"480\" overSampling=\"100\"/></Graph>")]
		public async Task Test_08_Other_Sizes_Prohibited(string Xml)
		{
			await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => Import(Xml));
		}

		[TestMethod]
		[DataRow("20", 20)]
		[DataRow("1000", 1000)]
		[DataRow("1001", null)]
		[DataRow("2147483647", null)]
		[DataRow("0", null)]
		[DataRow("-1", null)]
		public async Task Test_09_Number_Of_Labels(string Value, int? Expected)
		{
			GraphSettings Default = new();
			Graph Graph = await Import(graph + "<Settings approxNrLabelsX=\"" + Value + "\" approxNrLabelsY=\"" + Value + "\"/></Graph>");

			Assert.AreEqual(Expected ?? Default.ApproxNrLabelsX, Graph.Settings.ApproxNrLabelsX);
			Assert.AreEqual(Expected ?? Default.ApproxNrLabelsY, Graph.Settings.ApproxNrLabelsY);
		}
	}
}
