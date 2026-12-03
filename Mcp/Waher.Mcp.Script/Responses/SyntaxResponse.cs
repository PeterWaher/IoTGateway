using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Script.Exceptions;
using Waher.Script.Model;

namespace Waher.Mcp.Script.Responses
{
	/// <summary>
	/// Script syntax response to an MCP request.
	/// </summary>
	public class SyntaxResponse : GenericResponse
	{
		/// <summary>
		/// Script syntax response to an MCP request.
		/// </summary>
		/// <param name="Success">Indicates if the operation was successful.</param>
		/// <param name="Message">Message associated with the response.</param>
		public SyntaxResponse(bool Success, string Message)
			: base(Success, Message)
		{
			this.NodeName = null;
			this.Subexpression = null;
			this.Start = null;
			this.Length = null;
		}

		/// <summary>
		/// Script syntax response to an MCP request.
		/// </summary>
		/// <param name="Exception">Exception object.</param>
		public SyntaxResponse(ScriptRuntimeException Exception)
			: this(Exception.Node, Exception.Message)
		{
		}

		/// <summary>
		/// Script syntax response to an MCP request.
		/// </summary>
		/// <param name="Exception">Exception object.</param>
		public SyntaxResponse(ScriptException Exception)
			: this(null, Exception.Message)
		{
		}

		/// <summary>
		/// Script syntax response to an MCP request.
		/// </summary>
		/// <param name="Node">Referenced script node.</param>
		/// <param name="Message">Message associated with the response.</param>
		public SyntaxResponse(ScriptNode? Node, string Message)
			: base(false, Message)
		{
			this.NodeName = Node?.GetType().FullName;
			this.Subexpression = Node?.SubExpression;
			this.Start = Node?.Start;
			this.Length = Node?.Length;
		}

		/// <summary>
		/// Full type name of script node reporting the error.
		/// </summary>
		[McpParameter("NodeName", "Full type name of script node reporting the error.")]
		public string? NodeName { get; set; }

		/// <summary>
		/// Script subexpression reporting the error.
		/// </summary>
		[McpParameter("Subexpression", "Script subexpression reporting the error.")]
		public string? Subexpression { get; set; }

		/// <summary>
		/// Start position of script subexpression in main script expression.
		/// </summary>
		[McpParameter("Start", "Start position of script subexpression in main script expression.")]
		public int? Start { get; set; }

		/// <summary>
		/// Length of script subexpression.
		/// </summary>
		[McpParameter("Length", "Length of script subexpression.")]
		public int? Length { get; set; }
	}
}
