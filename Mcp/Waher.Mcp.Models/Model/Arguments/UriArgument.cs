using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents a URI-valued input argument.
	/// </summary>
	public class UriArgument : StringArgument 
	{
		/// <summary>
		/// Represents a URI-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public UriArgument(XmlElement Xml)
			: base(Xml)
		{
			this.ContentType = Xml.HasAttribute("contentType") 
				? XML.Attribute(Xml, "contentType")
				: (string?)null;
		}

		/// <summary>
		/// Content-Type of resource.
		/// </summary>
		public string? ContentType { get; }
	}
}
