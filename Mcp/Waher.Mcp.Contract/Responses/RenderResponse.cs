using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning rendered content.
	/// </summary>
	public class RenderResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning rendered content.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public RenderResponse(string Message)
			: base(false, Message)
		{
			this.RenderOutput = null;
			this.RenderFormat = null;
		}

		/// <summary>
		/// Response to an MCP request returning rendered content.
		/// </summary>
		/// <param name="RenderOutput">render to return.</param>
		/// <param name="RenderFormat">Type of render.</param>
		/// <param name="Message">Message associated with the response.</param>
		public RenderResponse(string RenderOutput, RenderFormat RenderFormat, string Message)
			: base(true, Message)
		{
			this.RenderOutput = RenderOutput;
			this.RenderFormat = RenderFormat;
		}

		/// <summary>
		/// Render output response.
		/// </summary>
		[McpParameter("Render Output", "Render output response.")]
		public string? RenderOutput { get; set; }

		/// <summary>
		/// Rendering format
		/// </summary>
		[McpParameter("Render Format", "The format used for the rendered output.")]
		[McpEnumValue(Contract.RenderFormat.Html, "Rendered output is in HTML format")]
		[McpEnumValue(Contract.RenderFormat.Markdown, "Rendered output is in Markdown format")]
		[McpEnumValue(Contract.RenderFormat.PlainText, "Rendered output is in plain text format")]
		public RenderFormat? RenderFormat { get; set; }
	}
}
