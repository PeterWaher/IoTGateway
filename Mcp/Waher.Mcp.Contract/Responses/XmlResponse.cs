using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning XML.
	/// </summary>
	public class XmlResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning XML.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public XmlResponse(string Message)
			: base(false, Message)
		{
			this.Xml = null;
		}

		/// <summary>
		/// Response to an MCP request returning XML.
		/// </summary>
		/// <param name="Xml">XML to return.</param>
		/// <param name="Message">Message associated with the response.</param>
		public XmlResponse(string Xml, string Message)
			: base(true, Message)
		{
			this.Xml = Xml;
		}

		/// <summary>
		/// XML response.
		/// </summary>
		[McpParameter("Xml", "XML response.")]
		public string? Xml { get; set; }
	}
}
