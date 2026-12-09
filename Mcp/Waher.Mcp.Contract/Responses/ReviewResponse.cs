using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning user review.
	/// </summary>
	public class ReviewResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning user review.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public ReviewResponse(string Message)
			: base(false, Message)
		{
			this.Feedback = null;
			this.Approve = null;
		}

		/// <summary>
		/// Response to an MCP request returning user review.
		/// </summary>
		/// <param name="Feedback">user feedback.</param>
		/// <param name="Approve">If user approved the contract.</param>
		/// <param name="Message">Message associated with the response.</param>
		public ReviewResponse(string Feedback, bool Approve, string Message)
			: base(true, Message)
		{
			this.Feedback = Feedback;
			this.Approve = Approve;
		}

		/// <summary>
		/// User feedback
		/// </summary>
		[McpParameter("Feedback", "User feedback.")]
		public string? Feedback { get; set; }

		/// <summary>
		/// If user has approved the contract. The Feedback property contains detailed 
		/// information.
		/// </summary>
		[McpParameter("Approve", "If user has approved the contract. The Feedback property contains detailed information.")]
		public bool? Approve { get; set; }
	}
}
