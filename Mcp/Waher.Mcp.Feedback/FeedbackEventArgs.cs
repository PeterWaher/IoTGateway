using System;
using System.Collections.Generic;

namespace Waher.Mcp.Feedback
{
	/// <summary>
	/// Event arguments for feedback events.
	/// </summary>
	public class FeedbackEventArgs : EventArgs
	{
		private readonly string markdown;
		private readonly KeyValuePair<string, object>[] tags;
		private bool handled = false;

		/// <summary>
		/// Event arguments for feedback events.
		/// </summary>
		/// <param name="Markdown">Markdown document containing the feedback.</param>
		/// <param name="Tags">Meta-data tags associated with the feedback.</param>
		public FeedbackEventArgs(string Markdown, KeyValuePair<string, object>[] Tags)
		{
			this.markdown = Markdown;
			this.tags = Tags;
		}

		/// <summary>
		/// Markdown document containing the feedback.
		/// </summary>
		public string Markdown => this.markdown;

		/// <summary>
		/// Meta-data tags associated with the feedback.
		/// </summary>
		public KeyValuePair<string, object>[] Tags => this.tags;

		/// <summary>
		/// If the feedback has been handled by the event handler.
		/// </summary>
		public bool Handled
		{
			get => this.handled;
			set => this.handled = value;
		}
	}
}
