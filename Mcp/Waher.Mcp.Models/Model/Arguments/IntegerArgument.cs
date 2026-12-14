using System.Numerics;
using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents an Integer-valued input argument.
	/// </summary>
	public class IntegerArgument : Argument
	{
		/// <summary>
		/// Represents an Integer-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public IntegerArgument(XmlElement Xml)
			: base(Xml)
		{
			this.Default = Xml.HasAttribute("default") 
				? XML.Attribute(Xml, "default", BigInteger.Zero)
				: (BigInteger?)null;

			this.Min = Xml.HasAttribute("min")
				? XML.Attribute(Xml, "min", BigInteger.Zero)
				: (BigInteger?)null;

			this.Max = Xml.HasAttribute("max")
				? XML.Attribute(Xml, "max", BigInteger.Zero)
				: (BigInteger?)null;
		}

		/// <summary>
		/// Default value.
		/// </summary>
		public BigInteger? Default { get; }

		/// <summary>
		/// Minimum value.
		/// </summary>
		public BigInteger? Min { get; }

		/// <summary>
		/// Maximum value.
		/// </summary>
		public BigInteger? Max { get; }
	}
}
