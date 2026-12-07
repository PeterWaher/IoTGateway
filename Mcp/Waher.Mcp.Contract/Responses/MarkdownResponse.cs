using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Publish.Contract
{
	/// <summary>
	/// Response to an MCP request returning Markdown.
	/// </summary>
	public class MarkdownResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning Markdown.
		/// </summary>
		/// <param name="Success">Indicates if the operation was successful.</param>
		/// <param name="Message">Message associated with the response.</param>
		public MarkdownResponse(bool Success, string Message)
			: base(Success, Message)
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
