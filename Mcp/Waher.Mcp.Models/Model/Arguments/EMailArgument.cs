using System.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents an e-mail-valued input argument.
	/// </summary>
	public class EMailArgument : StringArgument
	{
		/// <summary>
		/// Represents an e-mail-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public EMailArgument(XmlElement Xml)
			: base(Xml)
		{
		}
	}
}
