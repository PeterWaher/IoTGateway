namespace Waher.Mcp.Feedback
{
	/// <summary>
	/// Type of feedback provided by the agent to the operator.
	/// </summary>
	public enum FeedbackType
	{
		/// <summary>
		/// Comment
		/// </summary>
		Comment,

		/// <summary>
		/// Question
		/// </summary>
		Question,

		/// <summary>
		/// Feature request
		/// </summary>
		FeatureRequest,

		/// <summary>
		/// Security report
		/// </summary>
		SecurityReport,

		/// <summary>
		/// Licensing of software
		/// </summary>
		LicenseSoftware,

		/// <summary>
		/// Other
		/// </summary>
		Other
	}
}
