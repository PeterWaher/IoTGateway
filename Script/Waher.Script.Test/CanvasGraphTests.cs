using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System.Threading.Tasks;
using System.Xml;
using Waher.Script.Graphs;
using Waher.Script.Graphs.Canvas2D;

namespace Waher.Script.Test
{
	[TestClass]
	public class CanvasGraphTests
	{
		[TestMethod]
		[DataRow("C.Line(20,30,80,50)")]
		[DataRow("C.MoveTo(20,30);C.LineTo(80,50)")]
		[DataRow("C.Rectangle(20,30,80,50)")]
		[DataRow("C.FillRectangle(20,30,80,50)")]
		[DataRow("C.Ellipse(20,30,80,50)")]
		[DataRow("C.FillEllipse(20,30,80,50)")]
		[DataRow("C.Plot(20,30)")]
		[DataRow("C.PenWidth(5);C.Line(20,30,80,50)")]
		[DataRow("C.Color('Blue');C.Line(20,30,80,50)")]
		[DataRow("C.Color(Alpha('Blue',100));C.FillEllipse(20,30,80,50)")]
		[DataRow("C.Color('Green');C.Clear()")]
		public async Task Test_01_Exported_Graphs_Can_Be_Imported(string Operations)
		{
			CanvasGraph G = await Evaluate("C:=Canvas(100,80,'Red','White');" + Operations + ";C");
			XmlDocument Doc = new();

			Doc.LoadXml(G.ToXml());
			Graph Imported = await Graph.Import(Doc.DocumentElement);

			Assert.AreEqual(G, Imported);
			AssertSamePicture(G, Imported);
		}

		[TestMethod]
		public async Task Test_02_Different_Operations_Are_Not_Equal()
		{
			string[] Operations = ["Line", "Rectangle", "FillRectangle", "Ellipse", "FillEllipse"];

			foreach (string Operation1 in Operations)
			{
				foreach (string Operation2 in Operations)
				{
					CanvasGraph G1 = await Evaluate("C:=Canvas(100,80);C." + Operation1 + "(20,30,80,50);C");
					CanvasGraph G2 = await Evaluate("C:=Canvas(100,80);C." + Operation2 + "(20,30,80,50);C");

					Assert.AreEqual(Operation1 == Operation2, G1.Equals(G2), Operation1 + ", " + Operation2);
				}
			}
		}

		/// <summary>
		/// Each graph is drawn with its own pen, on the background of the first graph.
		/// </summary>
		[TestMethod]
		public async Task Test_03_Added_Graphs_Keep_Their_Pens()
		{
			const string Graphs =
				"C1:=Canvas(100,80,'Blue','Yellow');C1.Line(10,10,90,10);C1.Color('Black');C1.PenWidth(5);C1.Line(10,20,90,20);" +
				"C2:=Canvas(100,80,'Blue','White');C2.Line(10,30,90,30);C2.PenWidth(3);C2.Line(10,40,90,40);" +
				"C3:=Canvas(100,80);C3.Line(10,50,90,50);";

			CanvasGraph Expected = await Evaluate(
				"C:=Canvas(100,80,'Blue','Yellow');C.Line(10,10,90,10);C.Color('Black');C.PenWidth(5);C.Line(10,20,90,20);" +
				"C.Color('Blue');C.PenWidth(1);C.Line(10,30,90,30);C.PenWidth(3);C.Line(10,40,90,40);" +
				"C.Color('Red');C.PenWidth(1);C.Line(10,50,90,50);C");

			AssertSamePicture(Expected, await Evaluate(Graphs + "C1+C2+C3"));
			AssertSamePicture(Expected, await Evaluate(Graphs + "C1+(C2+C3)"));

			CanvasGraph G1 = await Evaluate(Graphs + "C1");
			CanvasGraph G2 = await Evaluate(Graphs + "C2");

			Assert.AreEqual(G1.AddRight(G2), G2.AddLeft(G1));
		}

		/// <summary>
		/// Graphs with the same default color share it also after they have been added.
		/// </summary>
		[TestMethod]
		public async Task Test_04_Default_Color_Of_Added_Graphs()
		{
			CanvasGraph Sum = await Evaluate("C1:=Canvas(100,80);C1.Line(10,10,90,10);C2:=Canvas(100,80);C2.Line(10,30,90,30);C1+C2");
			CanvasGraph Expected = await Evaluate("C:=Canvas(100,80,'Blue');C.Line(10,10,90,10);C.Line(10,30,90,30);C");

			Assert.IsTrue(Sum.TrySetDefaultColor(SKColors.Blue));
			AssertSamePicture(Expected, Sum);
		}

		private static async Task<CanvasGraph> Evaluate(string Script)
		{
			return (CanvasGraph)await Expression.EvalAsync(Script);
		}

		private static void AssertSamePicture(Graph Expected, Graph Actual)
		{
			CollectionAssert.AreEqual(Expected.CreatePixels().Binary, Actual.CreatePixels().Binary);
		}
	}
}
