using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents a FloatingPoint-valued input argument.
	/// </summary>
	public class FloatingPointArgument : Argument
	{
		/// <summary>
		/// Represents a FloatingPoint-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public FloatingPointArgument(XmlElement Xml)
			: base(Xml)
		{
			this.Default = Xml.HasAttribute("default") 
				? XML.Attribute(Xml, "default", 0.0)
				: (double?)null;

			this.Min = Xml.HasAttribute("min")
				? XML.Attribute(Xml, "min", 0.0)
				: (double?)null;

			this.Max = Xml.HasAttribute("max")
				? XML.Attribute(Xml, "max", 0.0)
				: (double?)null;
		}

		/// <summary>
		/// Default value.
		/// </summary>
		public double? Default { get; }

		/// <summary>
		/// Minimum value.
		/// </summary>
		public double? Min { get; }

		/// <summary>
		/// Maximum value.
		/// </summary>
		public double? Max { get; }
	}
}
