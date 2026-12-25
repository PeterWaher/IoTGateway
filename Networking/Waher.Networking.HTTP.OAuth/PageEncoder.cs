using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Waher.Content.Markdown;
using Waher.Content.Xml;

namespace Waher.Networking.HTTP.OAuth
{
	/// <summary>
	/// Encodes values presented on web pages that are generated using Markdown. Script is evaluated
	/// on such pages. Values that come from a request, or from a client that has registered itself,
	/// can be chosen by anyone. If not encoded, they can contain script that is executed on the server,
	/// or by the browser.
	/// </summary>
	public static class PageEncoder
	{
		/// <summary>
		/// Encodes a value that is presented as text.
		/// </summary>
		/// <param name="Value">Value to encode.</param>
		/// <returns>Markdown that presents the value.</returns>
		public static string EncodeText(string Value)
		{
			StringBuilder sb = new StringBuilder(Value.Length);

			foreach (char ch in Value)
				sb.Append(char.IsControl(ch) ? ' ' : ch);	// Line breaks can end the current block, and start a new.

			return MarkdownDocument.Encode(sb.ToString());
		}

		/// <summary>
		/// Encodes a value used in an attribute of an HTML element.
		/// </summary>
		/// <param name="Value">Value to encode.</param>
		/// <returns>Encoded value, that can be placed between single or double quotes.</returns>
		public static string EncodeAttribute(string Value)
		{
			return XML.HtmlAttributeEncode(Value).
				Replace("'", "&#39;").
				Replace("{", "&#123;").
				Replace("}", "&#125;");
		}

		/// <summary>
		/// Tries to encode a link.
		/// </summary>
		/// <param name="Link">Link to encode.</param>
		/// <param name="Encoded">Encoded link, that can be placed between the parentheses of a
		/// Markdown link.</param>
		/// <param name="Schemes">URI schemes permitted.</param>
		/// <returns>If the link uses one of the permitted URI schemes.</returns>
		public static bool TryEncodeLink(string? Link, [NotNullWhen(true)] out string? Encoded,
			params string[] Schemes)
		{
			Encoded = null;

			if (string.IsNullOrEmpty(Link))
				return false;

			int i = Link.IndexOf(':');
			if (i < 0)
				return false;

			string Scheme = Link[..i];
			if (!Array.Exists(Schemes, (s) => string.Equals(s, Scheme, StringComparison.OrdinalIgnoreCase)))
				return false;

			StringBuilder sb = new StringBuilder(Link.Length);

			foreach (byte b in Encoding.UTF8.GetBytes(Link))
			{
				char ch = (char)b;

				// Quotes and parentheses are part of the Markdown syntax for links.

				if (IsUriCharacter(ch) && ch != '\'' && ch != '(' && ch != ')')
					sb.Append(ch);
				else
				{
					sb.Append('%');
					sb.Append(b.ToString("X2"));
				}
			}

			Encoded = sb.ToString();
			return true;
		}

		/// <summary>
		/// Checks if a character can be part of a URI, as defined in RFC 3986, §2.
		/// </summary>
		/// <param name="ch">Character to check.</param>
		/// <returns>If the character can be part of a URI.</returns>
		internal static bool IsUriCharacter(char ch)
		{
			return (ch >= 'a' && ch <= 'z') ||
				(ch >= 'A' && ch <= 'Z') ||
				(ch >= '0' && ch <= '9') ||
				"-._~:/?#[]@!$&'()*+,;=%".IndexOf(ch) >= 0;
		}
	}
}
