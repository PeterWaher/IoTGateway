using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Script.Exceptions;
using Waher.Script.Model;

namespace Waher.Mcp.Script.Responses
{
	/// <summary>
	/// Script execution response to an MCP request.
	/// </summary>
	public class ExecutionResponse : SyntaxResponse 
	{
		/// <summary>
		/// Script execution response to an MCP request.
		/// </summary>
		/// <param name="Success">Indicates if the operation was successful.</param>
		/// <param name="Message">Message associated with the response.</param>
		public ExecutionResponse(bool Success, string Message)
			: base(Success, Message)
		{
			this.NodeName = null;
			this.Subexpression = null;
			this.Start = null;
			this.Length = null;
		}

		/// <summary>
		/// Script execution response to an MCP request.
		/// </summary>
		/// <param name="Exception">Exception object.</param>
		public ExecutionResponse(ScriptRuntimeException Exception)
			: base(Exception)
		{
		}

		/// <summary>
		/// Script execution response to an MCP request.
		/// </summary>
		/// <param name="Exception">Exception object.</param>
		public ExecutionResponse(ScriptException Exception)
			: base(Exception)
		{
		}

		/// <summary>
		/// Script execution response to an MCP request.
		/// </summary>
		/// <param name="Node">Referenced script node.</param>
		/// <param name="Message">Message associated with the response.</param>
		public ExecutionResponse(ScriptNode? Node, string Message)
			: base(Node, Message)
		{
		}

		/// <summary>
		/// Script execution response to an MCP request.
		/// </summary>
		/// <param name="Result">Execution result.</param>
		public ExecutionResponse(object? Result)
			: base(true, "Script successfully executed.")
		{
			this.Result = Result;
		}

		/// <summary>
		/// Length of script subexpression.
		/// </summary>
		[McpParameter("Result", "Execution result.")]
		public object? Result { get; set; }
	}
}
