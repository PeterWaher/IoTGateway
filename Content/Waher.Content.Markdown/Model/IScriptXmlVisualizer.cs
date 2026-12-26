using System.Threading.Tasks;
using System.Xml;
using Waher.Script;

namespace Waher.Content.Markdown.Model
{
	/// <summary>
	/// Interface for XML visualizers that evaluate script in the XML.
	/// </summary>
	public interface IScriptXmlVisualizer : IXmlVisualizer
	{
		/// <summary>
		/// Transforms the XML document before visualizing it.
		/// </summary>
		/// <param name="Xml">XML Document.</param>
		/// <param name="Variables">Current variables.</param>
		/// <param name="Settings">Settings of the document showing the XML. They control what script is permitted.</param>
		/// <returns>Transformed object.</returns>
		Task<object> TransformXml(XmlDocument Xml, Variables Variables, MarkdownSettings Settings);
	}
}
