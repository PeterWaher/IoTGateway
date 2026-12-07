using Waher.Mcp.Contract;
using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Publish.Contract
{
	/// <summary>
	/// Response to an MCP request returning text.
	/// </summary>
	public class TextResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning text.
		/// </summary>
		/// <param name="Success">Indicates if the operation was successful.</param>
		/// <param name="Message">Message associated with the response.</param>
		public TextResponse(bool Success, string Message)
			: base(Success, Message)
		{
			this.Text = null;
			this.TextType = null;
		}

		/// <summary>
		/// Response to an MCP request returning text.
		/// </summary>
		/// <param name="Text">text to return.</param>
		/// <param name="TextType">Type of text.</param>
		/// <param name="Message">Message associated with the response.</param>
		public TextResponse(string Text, TextType TextType, string Message)
			: base(true, Message)
		{
			this.Text = Text;
			this.TextType = TextType;
		}

		/// <summary>
		/// text response.
		/// </summary>
		[McpParameter("Text", "text response.")]
		public string? Text { get; set; }

		/// <summary>
		/// Type of text
		/// </summary>
		[McpParameter("Text Type", "If the text is Markdown, or XML.")]
		[McpEnumValue(Mcp.Contract.TextType.Markdown, "Text is in Markdown format")]
		[McpEnumValue(Mcp.Contract.TextType.Xml, "Text is in XML format")]
		public TextType? TextType { get; set; }
	}
}
