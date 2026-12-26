using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Waher.Content.Markdown;
using Waher.Content.Xml;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Set of values to choose from.
	/// </summary>
	internal class EnumValues
	{
		private readonly KeyValuePair<string, string>[] values;

		/// <summary>
		/// Set of values to choose from.
		/// </summary>
		/// <param name="Xml">XML definition containing the values.</param>
		public EnumValues(XmlElement Xml)
		{
			ChunkedList<KeyValuePair<string, string>> Values = new ChunkedList<KeyValuePair<string, string>>();
			HashSet<string> Unique = new HashSet<string>();

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E) || E.LocalName != "EnumValue")
					continue;

				string Value = XML.Attribute(E, "value");
				string Title = XML.Attribute(E, "title");

				if (!Unique.Add(Value))
					throw new Exception("Value defined more than once: " + Value);

				Values.Add(new KeyValuePair<string, string>(Value, Title));
			}

			this.values = Values.ToArray();
		}

		/// <summary>
		/// Values (keys), together with their titles.
		/// </summary>
		public KeyValuePair<string, string>[] Values => this.values;

		/// <summary>
		/// If there are no values.
		/// </summary>
		public bool Empty => this.values.Length == 0;

		/// <summary>
		/// Checks if a value belongs to the set.
		/// </summary>
		/// <param name="Value">Value to check.</param>
		/// <returns>If the value belongs to the set.</returns>
		public bool Contains(string Value)
		{
			foreach (KeyValuePair<string, string> P in this.values)
			{
				if (P.Key == Value)
					return true;
			}

			return false;
		}

		/// <summary>
		/// Generates JSON schemas for the values.
		/// </summary>
		/// <returns>JSON schemas, one for each value.</returns>
		public Dictionary<string, object?>[] ToSchemas()
		{
			int i, c = this.values.Length;
			Dictionary<string, object?>[] Result = new Dictionary<string, object?>[c];

			for (i = 0; i < c; i++)
			{
				Result[i] = new Dictionary<string, object?>()
				{
					{ "const", this.values[i].Key },
					{ "title", this.values[i].Value }
				};
			}

			return Result;
		}

		/// <summary>
		/// Appends a list of the values, as Markdown.
		/// </summary>
		/// <param name="Markdown">Markdown is appended here.</param>
		public void AppendMarkdown(StringBuilder Markdown)
		{
			Markdown.AppendLine();
			Markdown.AppendLine();
			Markdown.AppendLine("Possible values:");

			foreach (KeyValuePair<string, string> P in this.values)
			{
				Markdown.AppendLine();
				Markdown.Append("* ");
				Markdown.Append(MarkdownDocument.Encode("\"" + P.Key + "\""));
				Markdown.Append(" - ");
				Markdown.Append(MarkdownDocument.Encode(P.Value));
			}
		}

		/// <summary>
		/// Lists the values.
		/// </summary>
		/// <returns>List of values, as text.</returns>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();

			foreach (KeyValuePair<string, string> P in this.values)
			{
				if (sb.Length > 0)
					sb.Append(", ");

				sb.Append('"');
				sb.Append(P.Key);
				sb.Append('"');
			}

			return sb.ToString();
		}
	}
}
