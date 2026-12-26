using System;
using System.Text;

namespace Waher.Networking.XMPP.Contracts.HumanReadable
{
	/// <summary>
	/// Builds Markdown
	/// </summary>
	public class MarkdownOutput
	{
		private readonly StringBuilder output = new StringBuilder();
		private int indentation = 0;
		private bool emptyRow = true;

		/// <summary>
		/// Current indentation.
		/// </summary>
		public int Indentation => this.indentation;

		/// <summary>
		/// If current row is empty.
		/// </summary>
		public bool EmptyRow => this.emptyRow;

		/// <summary>
		/// Appends text to the Markdown output.
		/// </summary>
		/// <param name="s">Text to append.</param>
		public void Append(string s)
		{
			this.output.Append(s);
			this.emptyRow = false;
		}

		/// <summary>
		/// Appends a character to the Markdown output.
		/// </summary>
		/// <param name="ch">Character to append.</param>
		public void Append(char ch)
		{
			this.output.Append(ch);
			this.emptyRow = false;
		}

		/// <summary>
		/// Appends text, shown as code, to the Markdown output. The text can come from the author of the contract. Characters that would
		/// end the code are therefore replaced, so that the text cannot be interpreted as Markdown.
		/// </summary>
		/// <param name="s">Text to append.</param>
		public void AppendCode(string s)
		{
			if (string.IsNullOrEmpty(s))
				return;

			char Last = '\0';

			this.Append('`');

			foreach (char ch in s)
			{
				switch (ch)
				{
					case '`':
						this.Append('\'');
						break;

					case '{':
						if (Last == ch)	// Would begin script, if the Markdown is preprocessed.
							this.Append(' ');

						this.Append(ch);
						break;

					case '|':	// Would end the cell, in a table.
						this.Append('\u00a6');
						break;

					case '\r':
						break;

					case '\n':
						this.Append(' ');
						break;

					default:
						this.Append(ch);
						break;
				}

				Last = ch;
			}

			this.Append('`');
		}

		/// <summary>
		/// Appends a URL, or a part of a URL, to the Markdown output. The URL can come from the author of the contract. Characters that
		/// would end the URL are therefore encoded, so that nothing in it can be interpreted as Markdown.
		/// </summary>
		/// <param name="Url">URL to append.</param>
		public void AppendUrl(string Url)
		{
			if (string.IsNullOrEmpty(Url))
				return;

			foreach (char ch in Url)
			{
				if (ch <= ' ' || ch == '<' || ch == '>' || ch == '(' || ch == ')' || ch == '{' || ch == '}' || ch == '|')
					this.Append(Uri.HexEscape(ch));
				else if (ch == 160)	// Is interpreted as a space.
					this.Append("%C2%A0");
				else
					this.Append(ch);
			}
		}

		/// <summary>
		/// Appends a new line.
		/// </summary>
		public void AppendLine()
		{
			this.output.AppendLine();
			this.indentation = 0;
			this.emptyRow = true;
		}

		/// <summary>
		/// Indents the coming row.
		/// </summary>
		/// <param name="Indentation">Indentation</param>
		public void Indent(int Indentation)
		{
			if (this.emptyRow && Indentation > this.indentation)
			{
				int i = Indentation - this.indentation;
				this.indentation = Indentation;

				while (i-- > 0)
					this.output.Append('\t');
			}
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return this.output.ToString();
		}
	}
}
