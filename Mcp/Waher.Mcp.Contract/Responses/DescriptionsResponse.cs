using Waher.Mcp.Contract;
using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning a set of localized descriptions.
	/// </summary>
	public class DescriptionsResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning a set of localized descriptions.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public DescriptionsResponse(string Message)
			: base(false, Message)
		{
			this.Descriptions = null;
			this.TextType = null;
		}

		/// <summary>
		/// Response to an MCP request returning a set of localized descriptions.
		/// </summary>
		/// <param name="Descriptions">Localized descriptions</param>
		/// <param name="TextType">If the descriptions are Markdown, or XML.</param>
		/// <param name="Message">Message associated with the response.</param>
		public DescriptionsResponse(string[] Descriptions, TextType TextType, 
			string Message)
			: base(true, Message)
		{
			this.Descriptions = Descriptions;
			this.TextType = TextType;
		}

		/// <summary>
		/// XML response.
		/// </summary>
		[McpParameter("Descriptions", "Human-readable descriptions.")]
		public string[]? Descriptions { get; set; }

		/// <summary>
		/// Type of text
		/// </summary>
		[McpParameter("Text Type", "If the descriptions are Markdown, or XML.")]
		[McpEnumValue(Mcp.Contract.TextType.Markdown, "Descriptions are in Markdown format")]
		[McpEnumValue(Mcp.Contract.TextType.Xml, "Descriptions are in XML format")]
		public TextType? TextType { get; set; }
	}
}
