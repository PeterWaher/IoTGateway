using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning a list of parameter names.
	/// </summary>
	public class ParametersResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning a list of parameter names.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public ParametersResponse(string Message)
			: base(false, Message)
		{
			this.Parameters = null;
		}

		/// <summary>
		/// Response to an MCP request returning a list of parameter names.
		/// </summary>
		/// <param name="Parameters">Parameter names in contract.</param>
		/// <param name="Message">Message associated with the response.</param>
		public ParametersResponse(string[] Parameters, string Message)
			: base(true, Message)
		{
			this.Parameters = Parameters;
		}


		/// <summary>
		/// Name of the parameter.
		/// </summary>
		[McpParameter("Parameters", "Parameter names in contract.")]
		public string[]? Parameters { get; set; }
	}
}
