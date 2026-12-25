using SkiaSharp;
using System;
using System.Globalization;

namespace Waher.Content.Images
{
	/// <summary>
	/// Parses the data of an SVG path.
	/// 
	/// Reference:
	/// https://www.w3.org/TR/SVG2/paths.html#PathDataBNF
	/// </summary>
	internal class SvgPathParser
	{
		private readonly string path;
		private readonly int len;
		private readonly SKPathBuilder builder;
		private int pos = 0;
		private float x = 0;            // Current point.
		private float y = 0;
		private float startX = 0;       // Start of the current sub-path.
		private float startY = 0;
		private float controlX = 0;     // Last control point of the current curve.
		private float controlY = 0;

		/// <summary>
		/// Parses the data of an SVG path.
		/// </summary>
		/// <param name="Path">Path string.</param>
		/// <param name="Builder">Receives the parsed path.</param>
		public SvgPathParser(string Path, SKPathBuilder Builder)
		{
			this.path = Path;
			this.len = Path.Length;
			this.builder = Builder;
		}

		/// <summary>
		/// Parses the path.
		/// </summary>
		/// <exception cref="Exception">If the path is not valid.</exception>
		public void Parse()
		{
			char Previous = (char)0;

			this.SkipSeparators();

			while (this.pos < this.len)
			{
				char Command = this.NextCommand(Previous);
				this.AddCommand(Command, Previous);
				Previous = Command;
			}
		}

		private void AddCommand(char Command, char Previous)
		{
			// Lower case commands are relative to the current point.

			float RefX = char.IsLower(Command) ? this.x : 0;
			float RefY = char.IsLower(Command) ? this.y : 0;

			switch (Command)
			{
				case 'M':   // Move-to Absolute
				case 'm':   // Move-to Relative
					this.x = RefX + this.NextNumber();
					this.y = RefY + this.NextNumber();
					this.startX = this.x;
					this.startY = this.y;
					this.builder.MoveTo(this.x, this.y);
					break;

				case 'L':   // Line-to Absolute
				case 'l':   // Line-to Relative
					this.x = RefX + this.NextNumber();
					this.y = RefY + this.NextNumber();
					this.builder.LineTo(this.x, this.y);
					break;

				case 'H':   // Horizontal Line-to Absolute
				case 'h':   // Horizontal Line-to Relative
					this.x = RefX + this.NextNumber();
					this.builder.LineTo(this.x, this.y);
					break;

				case 'V':   // Vertical Line-to Absolute
				case 'v':   // Vertical Line-to Relative
					this.y = RefY + this.NextNumber();
					this.builder.LineTo(this.x, this.y);
					break;

				case 'Z':   // Close loop
				case 'z':
					this.x = this.startX;
					this.y = this.startY;
					this.builder.Close();
					break;

				case 'C':   // Bezier curve Absolute
				case 'c':   // Bezier curve Relative
					this.controlX = RefX + this.NextNumber();
					this.controlY = RefY + this.NextNumber();
					this.AddBezierCurve(RefX, RefY);
					break;

				case 'S':   // Short-hand Bezier curve Absolute
				case 's':   // Short-hand Bezier curve Relative
					this.ReflectControlPoint(Previous, "CcSs");
					this.AddBezierCurve(RefX, RefY);
					break;

				case 'Q':   // Quadratic curve Absolute
				case 'q':   // Quadratic curve Relative
					this.controlX = RefX + this.NextNumber();
					this.controlY = RefY + this.NextNumber();
					this.AddQuadraticCurve(RefX, RefY);
					break;

				case 'T':   // Short-hand Quadratic curve Absolute
				case 't':   // Short-hand Quadratic curve Relative
					this.ReflectControlPoint(Previous, "QqTt");
					this.AddQuadraticCurve(RefX, RefY);
					break;

				case 'A':   // Arc Absolute
				case 'a':   // Arc Relative
					float RadiusX = this.NextNumber();
					float RadiusY = this.NextNumber();
					float Rotation = this.NextNumber();
					bool Large = this.NextFlag();
					bool Clockwise = this.NextFlag();

					this.x = RefX + this.NextNumber();
					this.y = RefY + this.NextNumber();
					this.builder.ArcTo(RadiusX, RadiusY, Rotation,
						Large ? SKPathArcSize.Large : SKPathArcSize.Small,
						Clockwise ? SKPathDirection.Clockwise : SKPathDirection.CounterClockwise,
						this.x, this.y);
					break;

				default:
					throw new Exception("Unexpected draw command: " + Command);
			}
		}

		/// <summary>
		/// Adds a Bezier curve. The first control point has already been set.
		/// </summary>
		private void AddBezierCurve(float RefX, float RefY)
		{
			float X1 = this.controlX;
			float Y1 = this.controlY;

			this.controlX = RefX + this.NextNumber();
			this.controlY = RefY + this.NextNumber();
			this.x = RefX + this.NextNumber();
			this.y = RefY + this.NextNumber();
			this.builder.CubicTo(X1, Y1, this.controlX, this.controlY, this.x, this.y);
		}

		/// <summary>
		/// Adds a quadratic curve. The control point has already been set.
		/// </summary>
		private void AddQuadraticCurve(float RefX, float RefY)
		{
			this.x = RefX + this.NextNumber();
			this.y = RefY + this.NextNumber();
			this.builder.QuadTo(this.controlX, this.controlY, this.x, this.y);
		}

		/// <summary>
		/// Sets the control point of a short-hand curve. It mirrors the last control point of the previous command, if that is a curve
		/// of the same type. Otherwise, it is the current point.
		/// </summary>
		private void ReflectControlPoint(char Previous, string SameType)
		{
			if (SameType.IndexOf(Previous) >= 0)
			{
				this.controlX = 2 * this.x - this.controlX;
				this.controlY = 2 * this.y - this.controlY;
			}
			else
			{
				this.controlX = this.x;
				this.controlY = this.y;
			}
		}

		/// <summary>
		/// Gets the next command. If a number follows instead of a command, the previous command is repeated. A repeated move-to is a line-to.
		/// </summary>
		private char NextCommand(char Previous)
		{
			char Command = this.path[this.pos];

			if (IsDigit(Command) || IsSign(Command) || Command == '.')
			{
				switch (Previous)
				{
					case 'M':
						return 'L';

					case 'm':
						return 'l';

					case (char)0:   // There is no command to repeat.
					case 'Z':
					case 'z':
						break;

					default:
						return Previous;
				}
			}

			this.pos++;

			if (Command == 'Z' || Command == 'z')
				this.SkipSeparators();
			else
				this.SkipWhiteSpace();

			return Command;
		}

		/// <summary>
		/// Gets the next number. Numbers only need a separator between them, if they cannot be told apart otherwise: 1-2 and .5.5 are two numbers.
		/// </summary>
		private float NextNumber()
		{
			int Start = this.pos;

			this.SkipSign();
			this.SkipDigits();

			if (this.pos < this.len && this.path[this.pos] == '.')
			{
				this.pos++;
				this.SkipDigits();
			}

			if (this.pos < this.len && (this.path[this.pos] == 'e' || this.path[this.pos] == 'E'))
			{
				this.pos++;
				this.SkipSign();
				this.SkipDigits();
			}

			string s = this.path.Substring(Start, this.pos - Start);

			if (!float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float Result))
				throw new Exception("Invalid number at position " + Start.ToString() + ": " + s);

			this.SkipSeparators();

			return Result;
		}

		/// <summary>
		/// Gets the next flag of an arc. Flags consist of one digit, and do not need a separator after them.
		/// </summary>
		private bool NextFlag()
		{
			char Flag = this.pos < this.len ? this.path[this.pos] : (char)0;

			if (Flag != '0' && Flag != '1')
				throw new Exception("Invalid flag at position " + this.pos.ToString() + ".");

			this.pos++;
			this.SkipSeparators();

			return Flag == '1';
		}

		private void SkipSign()
		{
			if (this.pos < this.len && IsSign(this.path[this.pos]))
				this.pos++;
		}

		private void SkipDigits()
		{
			while (this.pos < this.len && IsDigit(this.path[this.pos]))
				this.pos++;
		}

		/// <summary>
		/// Skips white space, containing at most one comma.
		/// </summary>
		private void SkipSeparators()
		{
			this.SkipWhiteSpace();

			if (this.pos < this.len && this.path[this.pos] == ',')
			{
				this.pos++;
				this.SkipWhiteSpace();
			}
		}

		private void SkipWhiteSpace()
		{
			while (this.pos < this.len && " \t\a\b\v\f\r\n".IndexOf(this.path[this.pos]) >= 0)
				this.pos++;
		}

		private static bool IsDigit(char ch)
		{
			return ch >= '0' && ch <= '9';
		}

		private static bool IsSign(char ch)
		{
			return ch == '+' || ch == '-';
		}
	}
}
