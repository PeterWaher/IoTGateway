using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents a String-valued input argument.
	/// </summary>
	public class StringArgument : Argument
	{
		/// <summary>
		/// Represents a String-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public StringArgument(XmlElement Xml)
			: base(Xml)
		{
			this.Default = Xml.HasAttribute("default") 
				? XML.Attribute(Xml, "default")
				: (string?)null;

			this.Pattern = Xml.HasAttribute("pattern")
				? XML.Attribute(Xml, "pattern")
				: (string?)null;

			this.MinLength = Xml.HasAttribute("minLength")
				? XML.Attribute(Xml, "minLength", 0)
				: (int?)null;

			this.MaxLength = Xml.HasAttribute("maxLength")
				? XML.Attribute(Xml, "maxLength", 0)
				: (int?)null;
		}

		/// <summary>
		/// Default value.
		/// </summary>
		public string? Default { get; }

		/// <summary>
		/// Regular expression pattern.
		/// </summary>
		public string? Pattern { get; }

		/// <summary>
		/// Minimum length of string value.
		/// </summary>
		public int? MinLength { get; }

		/// <summary>
		/// Maximum length of string value.
		/// </summary>
		public int? MaxLength { get; }
	}
}
