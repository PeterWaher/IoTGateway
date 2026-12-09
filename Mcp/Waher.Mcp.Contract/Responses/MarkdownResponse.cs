using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning Markdown.
	/// </summary>
	public class MarkdownResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning Markdown.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public MarkdownResponse(string Message)
			: base(false, Message)
		{
			this.Markdown = null;
		}

		/// <summary>
		/// Response to an MCP request returning Markdown.
		/// </summary>
		/// <param name="Markdown">Markdown to return.</param>
		/// <param name="Message">Message associated with the response.</param>
		public MarkdownResponse(string Markdown, string Message)
			: base(true, Message)
		{
			this.Markdown = Markdown;
		}

		/// <summary>
		/// Markdown response.
		/// </summary>
		[McpParameter("Markdown", "Markdown response.")]
		public string? Markdown { get; set; }
	}
}
