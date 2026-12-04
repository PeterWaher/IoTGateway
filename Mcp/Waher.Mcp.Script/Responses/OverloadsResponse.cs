using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Script.Responses
{
	/// <summary>
	/// Overloads response to an MCP request.
	/// </summary>
	public class OverloadsResponse : GenericResponse
	{
		/// <summary>
		/// Overloads response to an MCP request.
		/// </summary>
		/// <param name="Success">Indicates if the operation was successful.</param>
		/// <param name="Message">Message associated with the response.</param>
		public OverloadsResponse(bool Success, string Message)
			: base(Success, Message)
		{
			this.Overloads = null;
		}

		/// <summary>
		/// Overloads response to an MCP request.
		/// </summary>
		/// <param name="Overloads">Function overloads</param>
		public OverloadsResponse(string[] Overloads)
			: base(true, "Successful response.")
		{
			this.Overloads = Overloads;
		}

		/// <summary>
		/// Array of function overloads matching the request.
		/// </summary>
		[McpParameter("Overloads", "Overloads available for the associated function.")]
		public string[]? Overloads { get; set; }
	}
}
