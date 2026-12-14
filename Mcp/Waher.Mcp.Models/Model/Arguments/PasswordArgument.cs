using System.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents an e-mail-valued input argument.
	/// </summary>
	public class PasswordArgument : StringArgument
	{
		/// <summary>
		/// Represents an e-mail-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public PasswordArgument(XmlElement Xml)
			: base(Xml)
		{
		}
	}
}
