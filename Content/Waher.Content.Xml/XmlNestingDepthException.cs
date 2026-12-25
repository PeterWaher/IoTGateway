using System.Xml;
using Waher.Script;

namespace Waher.Content.Xml
{
	/// <summary>
	/// Exception raised when elements in XML are nested in more than <see cref="Expression.MaxNestingDepth"/> levels.
	/// </summary>
	public class XmlNestingDepthException : XmlException
	{
		/// <summary>
		/// Exception raised when elements in XML are nested in more than <see cref="Expression.MaxNestingDepth"/> levels.
		/// </summary>
		public XmlNestingDepthException()
			: base("XML nested too deeply.")
		{
		}
	}
}
