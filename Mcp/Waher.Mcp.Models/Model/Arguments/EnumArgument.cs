using System.Collections.Generic;
using System.Xml;
using Waher.Content.Xml;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents an enumeration-valued input argument.
	/// </summary>
	public class EnumArgument : Argument
	{
		private readonly KeyValuePair<string, string>[] values;

		/// <summary>
		/// Represents an enumeration-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public EnumArgument(XmlElement Xml)
			: base(Xml)
		{
			this.Default = Xml.HasAttribute("default")
				? XML.Attribute(Xml, "default")
				: (string?)null;

			ChunkedList<KeyValuePair<string, string>> Values = new ChunkedList<KeyValuePair<string, string>>();

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				if (E.LocalName == "EnumValue")
				{
					string Value = XML.Attribute(E, "value");
					string Title = XML.Attribute(E, "title");

					Values.Add(new KeyValuePair<string, string>(Value, Title));
				}
			}

			this.values = Values.ToArray();
		}

		/// <summary>
		/// Default value.
		/// </summary>
		public string? Default { get; }
	}
}
