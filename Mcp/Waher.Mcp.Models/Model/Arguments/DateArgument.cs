using System;
using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents a Date-valued input argument.
	/// </summary>
	public class DateArgument : Argument
	{
		/// <summary>
		/// Represents a Date-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public DateArgument(XmlElement Xml)
			: base(Xml)
		{
			this.Default = Xml.HasAttribute("default") 
				? XML.Attribute(Xml, "default", DateTime.MinValue).Date
				: (DateTime?)null;

			this.Min = Xml.HasAttribute("min")
				? XML.Attribute(Xml, "min", DateTime.MinValue).Date
				: (DateTime?)null;

			this.Max = Xml.HasAttribute("max")
				? XML.Attribute(Xml, "max", DateTime.MinValue).Date
				: (DateTime?)null;
		}

		/// <summary>
		/// Default value.
		/// </summary>
		public DateTime? Default { get; }

		/// <summary>
		/// Minimum value.
		/// </summary>
		public DateTime? Min { get; }

		/// <summary>
		/// Maximum value.
		/// </summary>
		public DateTime? Max { get; }
	}
}
