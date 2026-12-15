using SkiaSharp;
using System;

namespace Waher.Script.Graphs.Functions.Plots
{
	/// <summary>
	/// Plots a two-dimensional horizontal line graph.
	/// </summary>
	public class Plot2DHorizontalLinePainter : SingleColorGraphPainter, IPainter2D
	{
		/// <summary>
		/// Draws the graph on a canvas.
		/// </summary>
		/// <param name="Canvas">Canvas to draw on.</param>
		/// <param name="Points">Points to draw.</param>
		/// <param name="Parameters">Graph-specific parameters.</param>
		/// <param name="PrevPoints">Points of previous graph of same type (if available), null (if not available).</param>
		/// <param name="PrevParameters">Parameters of previous graph of same type (if available), null (if not available).</param>
		/// <param name="DrawingArea">Current drawing area.</param>
		public void DrawGraph(SKCanvas Canvas, SKPoint[] Points, object[] Parameters, SKPoint[] PrevPoints, object[] PrevParameters,
			DrawingArea DrawingArea)
		{
			SKPaint Pen = null;
			SKPathBuilder Builder = null;
			SKPoint Last = default;
			bool First = true;
			int Mode = Math.Sign(Expression.ToDouble(Parameters[0]));

			try
			{
				Pen = Graph.ToPen(Parameters[1], Parameters[2]);
				Builder = new SKPathBuilder();

				foreach (SKPoint Point in Points)
				{
					if (First)
					{
						First = false;
						Builder.MoveTo(Point);
					}
					else if (Point.Y == Last.Y || Point.X == Last.X)
						Builder.LineTo(Point);
					else
					{
						switch (Mode)
						{
							case -1:
								Builder.LineTo(Last.X, Point.Y);
								Builder.LineTo(Point);
								break;

							case 0:
								float xm = (Last.X + Point.X) / 2;
								Builder.LineTo(xm, Last.Y);
								Builder.LineTo(xm, Point.Y);
								Builder.LineTo(Point);
								break;

							case 1:
								Builder.LineTo(Point.X, Last.Y);
								Builder.LineTo(Point);
								break;
						}

						Builder.LineTo(Point);
					}

					Last = Point;
				}

				using (SKPath Path = Builder.Detach())
					Canvas.DrawPath(Path, Pen);
			}
			finally
			{
				Pen?.Dispose();
				Builder?.Dispose();
			}
		}

	}
}
