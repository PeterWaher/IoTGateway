using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Script.Responses
{
	/// <summary>
	/// Find response to an MCP request.
	/// </summary>
	public class FindResponse : GenericResponse
	{
		/// <summary>
		/// Find response to an MCP request.
		/// </summary>
		/// <param name="Success">Indicates if the operation was successful.</param>
		/// <param name="Message">Message associated with the response.</param>
		public FindResponse(bool Success, string Message)
			: base(Success, Message)
		{
			this.FunctionNames = null;
			this.ConstantNames = null;
			this.KeyWords = null;
		}

		/// <summary>
		/// Find response to an MCP request.
		/// </summary>
		/// <param name="FunctionNames">Function names found.</param>
		/// <param name="ConstantNames">Constant names found.</param>
		/// <param name="KeyWords">Key words found.</param>
		public FindResponse(string[] FunctionNames, string[]? ConstantNames,
			string[]? KeyWords)
			: base(true, "Successful response.")
		{
			this.FunctionNames = FunctionNames;
			this.ConstantNames = ConstantNames;
			this.KeyWords = KeyWords;
		}

		/// <summary>
		/// Array of function names matching the request.
		/// </summary>
		[McpParameter("FunctionNames", "Function names matching request.")]
		public string[]? FunctionNames { get; set; }

		/// <summary>
		/// Array of constant names matching the request.
		/// </summary>
		[McpParameter("ConstantNames", "Constant names matching request.")]
		public string[]? ConstantNames { get; set; }

		/// <summary>
		/// Array of key words matching the request.
		/// </summary>
		[McpParameter("KeyWords", "Key words matching request.")]
		public string[]? KeyWords { get; set; }
	}
}
