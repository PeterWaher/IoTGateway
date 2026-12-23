using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Images;
using Waher.Runtime.Text;
using Waher.Script;

namespace Waher.Layout.Layout2D.Test
{
	[TestClass]
	public class RenderingTests : ParsingTests
	{
		protected override async Task Test(string FileName, Variables Variables, params KeyValuePair<string, object>[] ContentAttachments)
		{
			Layout2DDocument Doc = await Layout2DDocument.FromFile(Path.Combine("Xml", FileName + ".xml"), true, Variables, ContentAttachments);
			RenderSettings Settings = await Doc.GetRenderSettings([]);
			string PrevDimXml = null;
			string PrevPosXml = null;
			int DimIndex = 1;
			int PosIndex = 1;

			EmptyFolder(Path.Combine("Output", "Dimensions", FileName));
			EmptyFolder(Path.Combine("Output", "Positions", FileName));

			Doc.OnMeasuringDimensions += (Sender, e) =>
			{
				string Xml = Doc.ExportState();
				NewXml(Path.Combine("Output", "Dimensions", FileName, DimIndex++.ToString() + ".xml"), Xml, ref PrevDimXml);
			};

			Doc.OnMeasuringPositions += (Sender, e) =>
			{
				string Xml = Doc.ExportState();
				NewXml(Path.Combine("Output", "Positions", FileName, PosIndex++.ToString() + ".xml"), Xml, ref PrevPosXml);
			};

			KeyValuePair<SKImage, Map[]> Result = await Doc.Render(Settings);
			using SKImage Image = Result.Key;
			using SKData Data = Image.Encode(SKEncodedImageFormat.Png, 100);

			if (!Directory.Exists("Output"))
				Directory.CreateDirectory("Output");

			File.WriteAllBytes(Path.Combine("Output", FileName + "." + ImageCodec.FileExtensionPng), Data.ToArray());
		}

		private static void NewXml(string Path, string Xml, ref string PrevXml)
		{
			File.WriteAllText(Path, Xml);

			if (!string.IsNullOrEmpty(PrevXml))
			{
				EditScript<string> Changes = Difference.AnalyzeRows(PrevXml, Xml);
				StringBuilder Diff = new();

				foreach (Step<string> Segment in Changes)
				{
					foreach (string Row in Segment.Symbols)
					{
						switch (Segment.Operation)
						{
							case EditOperation.Keep:
							default:
								break;

							case EditOperation.Insert:
								Diff.Append('+');
								break;

							case EditOperation.Delete:
								Diff.Append('-');
								break;
						}

						Diff.Append('\t');
						Diff.AppendLine(Row);
					}
				}

				File.WriteAllText(Path + ".diff", Diff.ToString());
			}

			PrevXml = Xml;
		}

		private static void EmptyFolder(string Path)
		{
			if (Directory.Exists(Path))
			{
				foreach (string FileName in Directory.GetFiles(Path, "*.*"))
					File.Delete(FileName);
			}
			else
				Directory.CreateDirectory(Path);
		}

		[TestMethod]
		public override async Task Test_57_HeightUndefined()
		{
			await Assert.ThrowsAsync<InvalidOperationException>(async () => await base.Test_57_HeightUndefined());
		}

		[TestMethod]
		public override async Task Test_61_ClippedImages()
		{
			await base.Test_61_ClippedImages();

			using SKBitmap Rendered = SKBitmap.Decode(Path.Combine("Output", "Test_61_ClippedImages." + ImageCodec.FileExtensionPng));

			AssertColor(Rendered, SKColors.Red, (60, 30), (90, 110));			// 50-150 x 20-120, sides clipped
			AssertColor(Rendered, SKColors.Blue, (110, 30), (140, 110));
			AssertColor(Rendered, SKColors.Blue, (210, 30), (240, 110));		// 200-300 x 20-120, mirrored
			AssertColor(Rendered, SKColors.Red, (260, 30), (290, 110));
			AssertColor(Rendered, SKColors.Red, (360, 30), (440, 60));			// 350-550 x 20-70, top and bottom clipped
			AssertColor(Rendered, SKColors.Blue, (460, 30), (540, 60));
			AssertColor(Rendered, SKColors.WhiteSmoke, (40, 70), (175, 70), (325, 45), (450, 90), (560, 45));
		}

		private static void AssertColor(SKBitmap Bitmap, SKColor Expected, params (int X, int Y)[] Points)
		{
			foreach ((int X, int Y) in Points)
				Assert.AreEqual(Expected, Bitmap.GetPixel(X, Y), "Wrong color at (" + X.ToString() + ", " + Y.ToString() + ").");
		}

	}
}
