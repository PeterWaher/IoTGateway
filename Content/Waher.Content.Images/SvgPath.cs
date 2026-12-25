using SkiaSharp;

namespace Waher.Content.Images
{
	/// <summary>
	/// Processes SVG paths.
	/// </summary>
	public static class SvgPath
	{
		/// <summary>
		/// Parses an SVG Path and generates an image from it.
		/// </summary>
		/// <param name="SvgPath">SVG Path</param>
		/// <param name="Width">Width of image.</param>
		/// <param name="Height">Height of image.</param>
		/// <param name="Foreground">Foreground color.</param>
		/// <param name="Background">Background color.</param>
		/// <returns>Generated image.</returns>
		public static SKImage SvgPathToImage(string SvgPath, int Width, int Height,
			SKColor Foreground, SKColor Background)
		{
			return SvgPathToImage(SvgPath, Width, Height, Foreground, Background, 0, 0, 1, 1);
		}

		/// <summary>
		/// Parses an SVG Path and generates an image from it.
		/// </summary>
		/// <param name="SvgPath">SVG Path</param>
		/// <param name="Width">Width of image.</param>
		/// <param name="Height">Height of image.</param>
		/// <param name="Foreground">Foreground color.</param>
		/// <param name="Background">Background color.</param>
		/// <param name="OffsetX">X-offset of path in image.</param>
		/// <param name="OffsetY">Y-offset of path in image.</param>
		/// <param name="ScaleX">Scaling factor for x-coordinates of path in image.</param>
		/// <param name="ScaleY">Scaling factor for y-coordinates of path in image.</param>
		/// <returns>Generated image.</returns>
		public static SKImage SvgPathToImage(string SvgPath, int Width, int Height,
			SKColor Foreground, SKColor Background, float OffsetX, float OffsetY, float ScaleX, float ScaleY)
		{
			SKSurface Surface = SKSurface.Create(new SKImageInfo(Width, Height, SKImageInfo.PlatformColorType, SKAlphaType.Premul));
			try
			{
				SKCanvas Canvas = Surface.Canvas;
				Canvas.Clear(Background);

				using (SKPath Path = Parse(SvgPath, OffsetX, OffsetY, ScaleX, ScaleY))
				using (SKPaint IconFill = new SKPaint()
				{
					IsAntialias = true,
					Style = SKPaintStyle.Fill,
					Color = Foreground
				})
				{
					Canvas.DrawPath(Path, IconFill);
				}

				return Surface.Snapshot();
			}
			finally
			{
				Surface.Dispose();
			}
		}

		/// <summary>
		/// Parses an SVG Path and generates a bitmap image from it.
		/// </summary>
		/// <param name="SvgPath">SVG Path</param>
		/// <param name="Width">Width of bitmap image.</param>
		/// <param name="Height">Height of bitmap image.</param>
		/// <param name="Foreground">Foreground color.</param>
		/// <param name="Background">Background color.</param>
		/// <returns>Generated image.</returns>
		public static SKBitmap SvgPathToBitmap(string SvgPath, int Width, int Height,
			SKColor Foreground, SKColor Background)
		{
			return SvgPathToBitmap(SvgPath, Width, Height, Foreground, Background, 0, 0, 1, 1);
		}

		/// <summary>
		/// Parses an SVG Path and generates a bitmap image from it.
		/// </summary>
		/// <param name="SvgPath">SVG Path</param>
		/// <param name="Width">Width of bitmap image.</param>
		/// <param name="Height">Height of bitmap image.</param>
		/// <param name="Foreground">Foreground color.</param>
		/// <param name="Background">Background color.</param>
		/// <param name="OffsetX">X-offset of path in image.</param>
		/// <param name="OffsetY">Y-offset of path in image.</param>
		/// <param name="ScaleX">Scaling factor for x-coordinates of path in image.</param>
		/// <param name="ScaleY">Scaling factor for y-coordinates of path in image.</param>
		/// <returns>Generated image.</returns>
		public static SKBitmap SvgPathToBitmap(string SvgPath, int Width, int Height,
			SKColor Foreground, SKColor Background, float OffsetX, float OffsetY, float ScaleX, float ScaleY)
		{
			using (SKImage Image = SvgPathToImage(SvgPath, Width, Height, Foreground, Background, OffsetX, OffsetY, ScaleX, ScaleY))
			{
				return SKBitmap.FromImage(Image);
			}
		}

		/// <summary>
		/// Parses an SVG Path.
		/// 
		/// Reference:
		/// https://developer.mozilla.org/en-US/docs/Web/SVG/Tutorial/Paths
		/// </summary>
		/// <param name="Path">Path string.</param>
		/// <returns>Parsed path</returns>
		public static SKPath Parse(string Path)
		{
			return Parse(Path, 0, 0, 1, 1);
		}

		/// <summary>
		/// Parses an SVG Path.
		/// 
		/// Reference:
		/// https://developer.mozilla.org/en-US/docs/Web/SVG/Tutorial/Paths
		/// </summary>
		/// <param name="Path">Path string.</param>
		/// <param name="OffsetX">X-offset of path in image.</param>
		/// <param name="OffsetY">Y-offset of path in image.</param>
		/// <param name="ScaleX">Scaling factor for x-coordinates of path in image.</param>
		/// <param name="ScaleY">Scaling factor for y-coordinates of path in image.</param>
		/// <returns>Parsed path</returns>
		public static SKPath Parse(string Path, float OffsetX, float OffsetY, float ScaleX, float ScaleY)
		{
			using (SKPathBuilder Builder = new SKPathBuilder())
			{
				SvgPathParser Parser = new SvgPathParser(Path, Builder);
				Parser.Parse();

				SKPath Result = Builder.Detach();

				if (OffsetX != 0 || OffsetY != 0 || ScaleX != 1 || ScaleY != 1)
				{
					SKMatrix Matrix = SKMatrix.CreateScaleTranslation(ScaleX, ScaleY, OffsetX, OffsetY);
					Result.Transform(in Matrix);
				}

				return Result;
			}
		}

	}
}
