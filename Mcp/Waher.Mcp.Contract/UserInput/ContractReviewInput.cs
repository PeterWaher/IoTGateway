using Waher.Content.Html;
using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.UserInput
{
	/// <summary>
	/// Class containing user input parameters for a contract review procedure.
	/// </summary>
	internal class ContractReviewInput
	{
		/// <summary>
		/// Class containing user input parameters for a contract review procedure.
		/// </summary>
		/// <param name="Html">HTML rendered contract to review.</param>
		public ContractReviewInput(HtmlDocument Html)
		{
			this.Contract = Html;
			this.Approve = false;
			this.Feedback = string.Empty;
		}

		/// <summary>
		/// HTML rendered contract to review
		/// </summary>
		public HtmlDocument? Contract;

		[McpParameter("Approve", "If the current version is approved.")]
		public bool Approve;

		/// <summary>
		/// User feedback.
		/// </summary>
		[McpStringParameter("Feedback", "User feedback.")]
		public string Feedback;
	}
}
