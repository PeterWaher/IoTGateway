using SkiaSharp;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Html.Css;
using Waher.IoTGateway.ScriptExtensions.Constants;
using Waher.IoTGateway.Setup;
using Waher.Networking.HTTP;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;
using Waher.Script;

namespace Waher.IoTGateway.Cssx
{
	/// <summary>
	/// Converts CSSX-files to CSS, by evaluating emebedded script and replacing it with results.
	/// </summary>
	public class CssxToCss : IContentConverter
	{
		/// <summary>
		/// Converts CSSX-files to CSS, by evaluating emebedded script and replacing it with results.
		/// </summary>
		public CssxToCss()
		{
		}

		/// <summary>
		/// Converts content from these content types.
		/// </summary>
		public string[] FromContentTypes => new string[] { CssxDecoder.DefaultContentType };

		/// <summary>
		/// Converts content to these content types. 
		/// </summary>
		public string[] ToContentTypes => new string[] { CssCodec.DefaultContentType };

		/// <summary>
		/// How well the content is converted.
		/// </summary>
		public Grade ConversionGrade => Grade.Perfect;

		/// <summary>
		/// Performs the actual conversion.
		/// </summary>
		/// <param name="State">State of the current conversion.</param>
		/// <returns>If the result is dynamic (true), or only depends on the source (false).</returns>
		public async Task<bool> ConvertAsync(ConversionState State)
		{
			string Cssx;

			using (StreamReader rd = new StreamReader(State.From))
			{
				Cssx = await rd.ReadToEndAsync();
			}

			string Css = await Convert(Cssx, State, State.FromFileName);
			if (State.HasError)
				return false;

			byte[] Data = Strings.Utf8WithBom.GetBytes(Css);
			await State.To.WriteAsync(Data, 0, Data.Length);
			State.ToContentType += "; charset=utf-8";

			return true;
		}

		/// <summary>
		/// Converts CSSX to CSS, using the current theme
		/// </summary>
		/// <param name="Cssx">CSSX</param>
		/// <param name="State">Conversion state.</param>
		/// <param name="FileName">Source file name.</param>
		/// <returns>CSS</returns>
		public static Task<string> Convert(string Cssx, ConversionState State, string FileName)
		{
			return Convert(Cssx, State, State.Session, FileName, true, null);
		}

		/// <summary>
		/// Converts CSSX to CSS, using the current theme
		/// </summary>
		/// <param name="Cssx">CSSX</param>
		/// <param name="Session">Current session</param>
		/// <param name="FileName">Source file name.</param>
		/// <returns>CSS</returns>
		public static Task<string> Convert(string Cssx, Variables Session, string FileName)
		{
			return Convert(Cssx, null, Session, FileName, true, null);
		}

		/// <summary>
		/// Converts CSSX to CSS, using the current theme
		/// </summary>
		/// <param name="Cssx">CSSX</param>
		/// <param name="State">Conversion state, if available.</param>
		/// <param name="Session">Current session</param>
		/// <param name="FileName">Source file name.</param>
		/// <param name="LockSession">If the session should be locked (true),
		/// or if the caller has already locked the session (false).</param>
		/// <param name="CheckScript">Optional method that is called before embedded script is evaluated. It throws an exception if
		/// the script is not permitted.</param>
		/// <returns>CSS</returns>
		internal static Task<string> Convert(string Cssx, ConversionState State, Variables Session, string FileName, bool LockSession,
			Func<Expression, Task> CheckScript)
		{
			return Convert(Cssx, "¤", "¤", State, Session, FileName, LockSession, CheckScript);
		}

		/// <summary>
		/// Converts CSSX to CSS, using the current theme
		/// </summary>
		/// <param name="WebContent">Web Content (CSSX/HTMLX, etc.)</param>
		/// <param name="StartDelimiter">Start delimiter</param>
		/// <param name="StopDelimiter">Stop delimiter</param>
		/// <param name="State">Conversion state, if available.</param>
		/// <param name="Session">Current session</param>
		/// <param name="FileName">Source file name.</param>
		/// <param name="PreserveVariables">If variables should be preserved.</param>
		/// <param name="CheckScript">Optional method that is called before embedded script is evaluated. It throws an exception if
		/// the script is not permitted.</param>
		/// <returns>CSS</returns>
		internal static async Task<string> Convert(string WebContent, string StartDelimiter, string StopDelimiter, ConversionState State, 
			Variables Session, string FileName, bool PreserveVariables, Func<Expression, Task> CheckScript)
		{
			if (Session is null)
			{
				Exception ex = new ArgumentNullException("No session defined.", nameof(Session));

				if (State is null)
					throw ex;
				else
				{
					State.Error = ex;
					return null;
				}
			}

			// The result depends on embedded script and on the current theme, and must not be cached.
			// Set before the script is evaluated, so that the script can choose another value.

			if (!(State is null) && Session is SessionVariables SessionVariables)
				SessionVariables.CurrentResponse?.SetHeader("Cache-Control", "max-age=0, no-cache, no-store");

			if (PreserveVariables)
				Session.Push();
			try
			{
				ThemeDefinition Def = Theme.GetCurrentTheme(Session as SessionVariables);
				Def?.Prepare(Session);

				StringBuilder Result = new StringBuilder();
				Expression Exp;
				int i = 0;
				int c = WebContent.Length;
				int j, k;
				string Script;
				object Value;

				while (i < c)
				{
					j = WebContent.IndexOf(StartDelimiter, i);
					if (j < 0)
						break;

					if (j > i)
					{
						Result.Append(WebContent[i..j]);
						i = j;
					}

					j += StartDelimiter.Length;
					k = WebContent.IndexOf(StopDelimiter, j);
					if (k < 0)
						break;

					Script = WebContent[j..k];
					Exp = new Expression(Script, FileName);

					if (!(CheckScript is null))
						await CheckScript(Exp);

					Value = await Exp.EvaluateAsync(Session);

					if (Value is SKColor Color)
						ColorToCss(Result, Color);
					else if (Value is string s)
						Result.Append(s);
					else
						Result.Append(Expression.ToExpressionString(Value));

					i = k + StopDelimiter.Length;
				}

				if (i < c)
					Result.Append(WebContent[i..]);

				return Result.ToString();
			}
			finally
			{
				if (PreserveVariables)
					Session.Pop();
			}
		}

		/// <summary>
		/// Converts a color to its CSS representation.
		/// </summary>
		/// <param name="Color">Color</param>
		/// <returns>CSS representation.</returns>
		public static string ColorToCss(SKColor Color)
		{
			StringBuilder sb = new StringBuilder();
			ColorToCss(sb, Color);
			return sb.ToString();
		}

		/// <summary>
		/// Converts a color to its CSS representation.
		/// </summary>
		/// <param name="Result">Result will be output here.</param>
		/// <param name="Color">Color</param>
		/// <returns>CSS representation.</returns>
		public static void ColorToCss(StringBuilder Result, SKColor Color)
		{
			if (Color.Alpha == 255)
			{
				Result.Append('#');
				Result.Append(Color.Red.ToString("X2"));
				Result.Append(Color.Green.ToString("X2"));
				Result.Append(Color.Blue.ToString("X2"));
			}
			else
			{
				Result.Append("rgba(");
				Result.Append(Color.Red.ToString());
				Result.Append(',');
				Result.Append(Color.Green.ToString());
				Result.Append(',');
				Result.Append(Color.Blue.ToString());
				Result.Append(',');
				Result.Append(Expression.ToString(Color.Alpha / 255.0));
				Result.Append(')');
			}
		}

	}
}
