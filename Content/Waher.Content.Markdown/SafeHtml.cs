using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Waher.Content.Xml;

namespace Waher.Content.Markdown
{
	/// <summary>
	/// Makes sure HTML and links in Markdown written by others cannot execute JavaScript. Used if
	/// <see cref="MarkdownSettings.AllowJavaScript"/> is false.
	/// </summary>
	internal static class SafeHtml
	{
		private static readonly HashSet<string> elements = new HashSet<string>()
		{
			"a", "abbr", "acronym", "address", "article", "aside", "audio", "b", "bdi", "bdo", "big", "blockquote", "br",
			"caption", "center", "cite", "code", "col", "colgroup", "dd", "del", "details", "dfn", "dir", "div", "dl", "dt",
			"em", "figcaption", "figure", "font", "footer", "h1", "h2", "h3", "h4", "h5", "h6", "header", "hr", "i", "img",
			"ins", "kbd", "li", "main", "mark", "nav", "ol", "p", "picture", "pre", "q", "rp", "rt", "ruby", "s", "samp",
			"section", "small", "source", "span", "strike", "strong", "sub", "summary", "sup", "table", "tbody", "td",
			"tfoot", "th", "thead", "time", "tr", "tt", "u", "ul", "var", "video", "wbr"
		};

		private static readonly HashSet<string> omittedElements = new HashSet<string>()
		{
			"html", "head", "body"
		};

		private static readonly HashSet<string> attributes = new HashSet<string>()
		{
			"abbr", "align", "alt", "bgcolor", "border", "cellpadding", "cellspacing", "cite", "class", "clear", "color",
			"colspan", "compact", "controls", "datetime", "dir", "face", "height", "href", "hspace", "lang", "loop",
			"media", "muted", "noshade", "nowrap", "open", "poster", "preload", "reversed", "rowspan", "rules", "scope",
			"size", "sizes", "span", "src", "srcset", "start", "style", "summary", "target", "title", "type", "valign",
			"value", "vspace", "width"
		};

		private static readonly HashSet<string> styles = new HashSet<string>()
		{
			"background", "background-color", "border-collapse", "border-spacing", "caption-side", "clear", "color",
			"direction", "display", "float", "height", "letter-spacing", "line-height", "list-style", "list-style-type",
			"max-height", "max-width", "min-height", "min-width", "overflow-wrap", "table-layout", "vertical-align",
			"white-space", "width", "word-break", "word-spacing", "word-wrap"
		};

		private static readonly string[] stylePrefixes = new string[]
		{
			"border", "font", "margin", "padding", "text"
		};

		private static readonly HashSet<string> styleFunctions = new HashSet<string>()
		{
			"rgb", "rgba", "hsl", "hsla"
		};

		private static readonly char[] prohibitedInStyles = new char[] { '\\', '@', '<', '>', '{', '}' };

		/// <summary>
		/// Checks an HTML tag.
		/// </summary>
		/// <param name="Tag">HTML tag, including angle brackets.</param>
		/// <returns>HTML tag containing only permitted attributes, the empty string if the tag is to be omitted, or null if the
		/// element is not permitted.</returns>
		public static string Filter(string Tag)
		{
			bool Close = Tag.StartsWith("</", StringComparison.Ordinal);
			int Pos = Close ? 2 : 1;
			int End = Tag.EndsWith(">", StringComparison.Ordinal) ? Tag.Length - 1 : Tag.Length;
			string Name = NextToken(Tag, ref Pos, End, false).ToLowerInvariant();

			if (omittedElements.Contains(Name))
				return string.Empty;

			if (!elements.Contains(Name))
				return null;

			if (Close)
				return "</" + Name + ">";

			StringBuilder Result = new StringBuilder();

			Result.Append('<');
			Result.Append(Name);

			while (true)
			{
				while (Pos < End && (IsWhiteSpace(Tag[Pos]) || Tag[Pos] == '/'))
					Pos++;

				if (Pos >= End)
					break;

				string Attribute = NextToken(Tag, ref Pos, End, true).ToLowerInvariant();
				string Value = NextValue(Tag, ref Pos, End);

				if (!attributes.Contains(Attribute) || !CheckValue(Name, Attribute, ref Value))
					continue;

				Result.Append(' ');
				Result.Append(Attribute);

				if (!(Value is null))
				{
					Result.Append("=\"");
					Result.Append(XML.HtmlAttributeEncode(Value));
					Result.Append('"');
				}
			}

			if (Tag[End - 1] == '/')
				Result.Append('/');

			Result.Append('>');

			return Result.ToString();
		}

		private static bool IsWhiteSpace(char ch)
		{
			return ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n' || ch == '\f';
		}

		private static string NextToken(string Tag, ref int Pos, int End, bool Attribute)
		{
			int Start = Pos;

			if (Attribute)
				Pos++;  // First character is part of the attribute name, even if it is an equal sign.

			while (Pos < End && !IsWhiteSpace(Tag[Pos]) && Tag[Pos] != '/' && (!Attribute || Tag[Pos] != '='))
				Pos++;

			return Tag.Substring(Start, Pos - Start);
		}

		private static string NextValue(string Tag, ref int Pos, int End)
		{
			int Start = Pos;

			while (Start < End && IsWhiteSpace(Tag[Start]))
				Start++;

			if (Start >= End || Tag[Start] != '=')
				return null;

			do
			{
				Start++;
			}
			while (Start < End && IsWhiteSpace(Tag[Start]));

			char Quote = Start < End ? Tag[Start] : (char)0;

			if (Quote == '"' || Quote == '\'')
			{
				Pos = ++Start;

				while (Pos < End && Tag[Pos] != Quote)
					Pos++;

				string Result = Tag.Substring(Start, Pos - Start);

				if (Pos < End)
					Pos++;

				return WebUtility.HtmlDecode(Result);
			}
			else
			{
				Pos = Start;

				while (Pos < End && !IsWhiteSpace(Tag[Pos]))
					Pos++;

				return WebUtility.HtmlDecode(Tag.Substring(Start, Pos - Start));
			}
		}

		private static bool CheckValue(string Element, string Attribute, ref string Value)
		{
			if (Value is null)
				return true;

			switch (Attribute)
			{
				case "cite":
				case "href":
				case "poster":
				case "src":
					if (IsScriptUrl(Value))
						return false;

					string Scheme = GetScheme(Value);

					return Scheme != "data" || (Element == "img" && Value.Trim().StartsWith("data:image/", StringComparison.OrdinalIgnoreCase));

				case "style":
					Value = FilterStyle(Value);
					return !string.IsNullOrEmpty(Value);

				case "target":
					return string.Compare(Value, "_blank", StringComparison.OrdinalIgnoreCase) == 0;

				default:
					return true;
			}
		}

		private static string FilterStyle(string Style)
		{
			StringBuilder Result = new StringBuilder();

			foreach (string Part in Style.Split(';'))
			{
				int i = Part.IndexOf(':');
				if (i < 0)
					continue;

				string Name = Part.Substring(0, i).Trim().ToLowerInvariant();
				string Value = Part.Substring(i + 1).Trim();

				if (!IsStylePermitted(Name, Value))
					continue;

				if (Result.Length > 0)
					Result.Append(';');

				Result.Append(Name);
				Result.Append(':');
				Result.Append(Value);
			}

			return Result.ToString();
		}

		private static bool IsStylePermitted(string Name, string Value)
		{
			if (!styles.Contains(Name))
			{
				int i = Name.IndexOf('-');
				string Prefix = i < 0 ? Name : Name.Substring(0, i);

				if (Array.IndexOf(stylePrefixes, Prefix) < 0)
					return false;
			}

			if (Value.IndexOfAny(prohibitedInStyles) >= 0 || Value.IndexOf("/*", StringComparison.Ordinal) >= 0)
				return false;

			if (Name.StartsWith("margin", StringComparison.Ordinal) && Value.IndexOf('-') >= 0)
				return false;   // Can be used to cover other parts of a page.

			int j = -1;

			while ((j = Value.IndexOf('(', j + 1)) >= 0)
			{
				int k = j;

				while (k > 0 && char.IsLetterOrDigit(Value[k - 1]))
					k--;

				if (!styleFunctions.Contains(Value.Substring(k, j - k).ToLowerInvariant()))
					return false;
			}

			return true;
		}

		/// <summary>
		/// Checks if script is executed, if a URL is opened.
		/// </summary>
		/// <param name="Url">URL</param>
		/// <returns>If the URL contains script.</returns>
		public static bool IsScriptUrl(string Url)
		{
			string Scheme = GetScheme(Url);
			return Scheme == "javascript" || Scheme == "vbscript";
		}

		private static string GetScheme(string Url)
		{
			StringBuilder Scheme = new StringBuilder();

			foreach (char ch in Url)
			{
				if (ch == ':')
					return Scheme.ToString().ToLowerInvariant();

				if (ch <= ' ')
					continue;   // Ignored by browsers.

				if (Scheme.Length >= 20)
					break;

				Scheme.Append(ch);
			}

			return string.Empty;
		}

	}
}