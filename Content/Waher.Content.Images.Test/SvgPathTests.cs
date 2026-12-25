using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System;

namespace Waher.Content.Images.Test
{
	[TestClass]
	public class SvgPathTests
	{
		[TestMethod]
		[DataRow("M1 2L3 4L5 9Z", "M1 2L3 4L5 9L1 2Z")]
		[DataRow("M1 2L3 4L5 9z", "M1 2L3 4L5 9L1 2Z")]
		[DataRow("m1 2l3 4l5 9z", "M1 2L4 6L9 15L1 2Z")]
		[DataRow("M1 2H5V7h3v4", "M1 2L5 2L5 7L8 7L8 11")]
		[DataRow("M1 2C3 4 5 6 7 8", "M1 2C3 4 5 6 7 8")]
		[DataRow("M1 2c3 4 5 6 7 8", "M1 2C4 6 6 8 8 10")]
		[DataRow("M1 2Q3 4 5 6", "M1 2Q3 4 5 6")]
		[DataRow("M1 2q3 4 5 6", "M1 2Q4 6 6 8")]
		[DataRow("", "")]
		[DataRow(" ", "")]
		public void Test_01_Commands(string Path, string Expected)
		{
			AssertPath(Expected, Path);
		}

		[TestMethod]
		[DataRow("M1 2 3 4 5 6", "M1 2L3 4L5 6")]
		[DataRow("m1 2 3 4 5 6", "M1 2L4 6L9 12")]
		[DataRow("M1 2L3 4 5 6", "M1 2L3 4L5 6")]
		[DataRow("M1 2h3 4", "M1 2L4 2L8 2")]
		[DataRow("M1 2C3 4 5 6 7 8 9 10 11 12 13 14", "M1 2C3 4 5 6 7 8C9 10 11 12 13 14")]
		public void Test_02_RepeatedCommands(string Path, string Expected)
		{
			AssertPath(Expected, Path);
		}

		[TestMethod]
		[DataRow("M 0 0 L 16 0 L 8 16 Z", "M0 0L16 0L8 16L0 0Z")]
		[DataRow(" M 1 , 2 L 3 , 4 ", "M1 2L3 4")]
		[DataRow("M1, 2\r\n\tL3,\t4\r\n", "M1 2L3 4")]
		[DataRow("M1-2L-3-4", "M1 -2L-3 -4")]
		[DataRow("M.5.25L1.5.75", "M0.5 0.25L1.5 0.75")]
		[DataRow("M1e1 25E-2L+3+4", "M10 0.25L3 4")]
		public void Test_03_Separators(string Path, string Expected)
		{
			AssertPath(Expected, Path);
		}

		[TestMethod]
		[DataRow("M0 0C1 2 3 4 5 6S7 8 9 10", "M0 0C1 2 3 4 5 6C7 8 7 8 9 10")]
		[DataRow("M1 1c1 2 3 4 5 6s7 8 9 10", "M1 1C2 3 4 5 6 7C8 9 13 15 15 17")]
		[DataRow("M1 1c1 2 3 4 5 6S7 8 9 10", "M1 1C2 3 4 5 6 7C8 9 7 8 9 10")]
		[DataRow("M1 1L5 5s1 2 3 4", "M1 1L5 5C5 5 6 7 8 9")]
		[DataRow("M0 0Q1 2 3 4T5 6 9 9", "M0 0Q1 2 3 4Q5 6 5 6Q5 6 9 9")]
		[DataRow("M1 1q1 2 3 4t5 6", "M1 1Q2 3 4 5Q6 7 9 11")]
		[DataRow("M1 1C1 2 3 4 5 6T9 9", "M1 1C1 2 3 4 5 6Q5 6 9 9")]
		public void Test_04_ShortHandCurves(string Path, string Expected)
		{
			AssertPath(Expected, Path);
		}

		[TestMethod]
		[DataRow("M1 2l5 0l0 5zl1 1", "M1 2L6 2L6 7L1 2ZM1 2L2 3")]
		[DataRow("M1 2l5 0l0 5zm1 1l1 1", "M1 2L6 2L6 7L1 2ZM2 3L3 4")]
		public void Test_05_AfterClosing(string Path, string Expected)
		{
			AssertPath(Expected, Path);
		}

		/// <summary>
		/// Two circles with radius 10 go through (10,10) and (20,20). Their centers are (20,10) and (10,20).
		/// </summary>
		[TestMethod]
		[DataRow(0, 0, 14, 16, 10, 10, 20, 20)]
		[DataRow(0, 1, 16, 14, 10, 10, 20, 20)]
		[DataRow(1, 0, 10, 20, 0, 10, 20, 30)]
		[DataRow(1, 1, 20, 10, 10, 0, 30, 20)]
		public void Test_06_Arcs(int Large, int Clockwise, int InsideX, int InsideY, int Left, int Top, int Right, int Bottom)
		{
			foreach (string Path in new string[]
			{
				"M10 10A10 10 0 " + Large + " " + Clockwise + " 20 20Z",
				"M10 10a10 10 0 " + Large + "," + Clockwise + " 10,10z",
				"M10 10a10 10 0 " + Large + Clockwise + "10 10z"
			})
			{
				using SKPath Parsed = SvgPath.Parse(Path);

				AssertBounds(Left, Top, Right, Bottom, Parsed, Path);
				Assert.IsTrue(Parsed.Contains(InsideX, InsideY), Path);
			}
		}

		[TestMethod]
		public void Test_07_RepeatedArcs()
		{
			const string Path = "M0 0a5 5 0 0 1 10 0 5 5 0 0 1 10 0";

			using SKPath Parsed = SvgPath.Parse(Path);
			AssertBounds(0, -5, 20, 0, Parsed, Path);
		}

		[TestMethod]
		[DataRow("M1 2L3 4l5 6", "M12 26L16 32L26 50")]
		[DataRow("m1 2l3 4", "M12 26L18 38")]
		[DataRow("M1 2H3v4", "M12 26L16 26L16 38")]
		public void Test_08_OffsetAndScale(string Path, string Expected)
		{
			using SKPath Parsed = SvgPath.Parse(Path, 10, 20, 2, 3);
			Assert.AreEqual(Expected, Parsed.ToSvgPathData());
		}

		[TestMethod]
		[DataRow(0)]
		[DataRow(45)]
		public void Test_09_ScaledCircle(int Rotation)
		{
			string Path = "M-10 0A10 10 " + Rotation + " 0 1 10 0A10 10 " + Rotation + " 0 1 -10 0Z";

			using SKPath Parsed = SvgPath.Parse(Path, 100, 50, 2, 1);
			AssertBounds(80, 40, 120, 60, Parsed, Path);
		}

		[TestMethod]
		public void Test_10_Bitmap()
		{
			using SKBitmap Bitmap = SvgPath.SvgPathToBitmap("m0 0h1v1h-1z", 4, 4, SKColors.Red, SKColors.White, 1, 1, 2, 2);

			for (int y = 0; y < 4; y++)
			{
				for (int x = 0; x < 4; x++)
				{
					bool Inside = x == 1 || x == 2;
					Inside &= y == 1 || y == 2;

					Assert.AreEqual(Inside ? SKColors.Red : SKColors.White, Bitmap.GetPixel(x, y), "(" + x + "," + y + ")");
				}
			}
		}

		[TestMethod]
		[DataRow("1 2")]
		[DataRow("M1")]
		[DataRow("M1 2 3")]
		[DataRow("M1 2L")]
		[DataRow("M1 2X3 4")]
		[DataRow("M1 2La b")]
		[DataRow("M1,,2")]
		[DataRow("M1.2.L3 4")]
		[DataRow("M1 2e")]
		[DataRow("M1 2Z3 4")]
		[DataRow("M0 0a5 5 0 2 1 10 2")]
		[DataRow("M0 0a5 5 0 1")]
		public void Test_11_InvalidPaths(string Path)
		{
			Assert.ThrowsExactly<Exception>(() => SvgPath.Parse(Path));
		}

		private static void AssertPath(string Expected, string Path)
		{
			using SKPath Parsed = SvgPath.Parse(Path);
			Assert.AreEqual(Expected, Parsed.ToSvgPathData());
		}

		private static void AssertBounds(float Left, float Top, float Right, float Bottom, SKPath Parsed, string Path)
		{
			SKRect Bounds = Parsed.TightBounds;

			Assert.AreEqual(Left, Bounds.Left, 0.01f, Path);
			Assert.AreEqual(Top, Bounds.Top, 0.01f, Path);
			Assert.AreEqual(Right, Bounds.Right, 0.01f, Path);
			Assert.AreEqual(Bottom, Bounds.Bottom, 0.01f, Path);
		}
	}
}
