using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Script.Responses
{
	/// <summary>
	/// Names response to an MCP request.
	/// </summary>
	public class NamesResponse : GenericResponse
	{
		/// <summary>
		/// Names response to an MCP request.
		/// </summary>
		/// <param name="Success">Indicates if the operation was successful.</param>
		/// <param name="Message">Message associated with the response.</param>
		public NamesResponse(bool Success, string Message)
			: base(Success, Message)
		{
			this.Names = null;
		}

		/// <summary>
		/// Names response to an MCP request.
		/// </summary>
		/// <param name="Names">Names found.</param>
		public NamesResponse(string[] Names)
			: base(true, "Successful response.")
		{
			this.Names = Names;
		}

		/// <summary>
		/// Array of names matching the request.
		/// </summary>
		[McpParameter("Names", "Names matching request.")]
		public string[]? Names { get; set; }
	}
}
