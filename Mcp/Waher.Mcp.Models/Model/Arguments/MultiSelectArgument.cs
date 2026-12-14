using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents a multi-select input argument.
	/// </summary>
	public class MultiSelectArgument : Argument
	{
		/// <summary>
		/// Represents a multi-select input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public MultiSelectArgument(XmlElement Xml)
			: base(Xml)
		{
			this.MinItems = Xml.HasAttribute("minItems")
				? XML.Attribute(Xml, "minItems", 0)
				: (int?)null;

			this.MaxItems = Xml.HasAttribute("maxItems")
				? XML.Attribute(Xml, "maxItems", 0)
				: (int?)null;
		}

		/// <summary>
		/// Minimum length of string value.
		/// </summary>
		public int? MinItems { get; }

		/// <summary>
		/// Maximum length of string value.
		/// </summary>
		public int? MaxItems { get; }
	}
}
