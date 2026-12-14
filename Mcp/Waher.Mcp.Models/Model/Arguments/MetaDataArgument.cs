using System.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents a meta-data input argument.
	/// </summary>
	public class MetaDataArgument : Argument
	{
		/// <summary>
		/// Represents a meta-data input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public MetaDataArgument(XmlElement Xml)
			: base(Xml)
		{
		}
	}
}
