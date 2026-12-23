using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;
using Waher.Script.Model;

namespace Waher.Mcp.Publish.Validation
{
	/// <summary>
	/// XML authenticator. XML files do not have to authenticate users. But they can contain 2D
	/// layouts, whose script is evaluated on the server, when the layout is requested as an image.
	/// </summary>
	public class XmlAuthenticator : ScriptAuthenticator
	{
		private const string LayoutLocalName = "Layout2D";
		private const string LayoutNamespace = "http://waher.se/Schema/Layout2D.xsd";

		private string? unknownScript = null;

		/// <summary>
		/// XML authenticator
		/// </summary>
		public XmlAuthenticator()
		{
		}

		/// <summary>
		/// If script is valid
		/// </summary>
		public override bool Valid => true;

		/// <summary>
		/// Any error message
		/// </summary>
		public override string? Message => null;

		/// <summary>
		/// Describes what in the contents can run script that is not known when the contents
		/// are published, or null, if there is no such thing.
		/// </summary>
		public override string? UnknownScript => this.unknownScript;

		/// <summary>
		/// Processes a script node.
		/// </summary>
		/// <param name="Node">Script node.</param>
		/// <param name="NewNode">If the node should be replaced by a new node.</param>
		/// <param name="State">State object.</param>
		/// <returns>If processing should continue.</returns>
		public override bool Process(ScriptNode Node, out ScriptNode? NewNode, object State)
		{
			NewNode = null;
			return true;
		}

		/// <summary>
		/// Analyzes the full contents.
		/// </summary>
		/// <param name="Contents">Contents, without script that has already been processed.</param>
		/// <param name="HasScript">If script has already been processed.</param>
		/// <returns>Script found in the contents, that remains to be processed.</returns>
		public override Task<Expression[]> AnalyzeContents(string Contents, bool HasScript)
		{
			try
			{
				XmlElement Root = XML.ParseXml(Contents).DocumentElement;

				if (Root?.LocalName == LayoutLocalName && Root.NamespaceURI == LayoutNamespace)
					this.unknownScript = "a 2D layout";
			}
			catch (XmlException)
			{
				// Not valid XML, and therefore not a layout.
			}

			return base.AnalyzeContents(Contents, HasScript);
		}
	}
}