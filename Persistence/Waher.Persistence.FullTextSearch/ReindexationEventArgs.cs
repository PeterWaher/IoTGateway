using System;

namespace Waher.Persistence.FullTextSearch
{
	/// <summary>
	/// Event arguments for reindexation events.
	/// </summary>
	public class ReindexationEventArgs : EventArgs
	{
		/// <summary>
		/// Event arguments for reindexation events.
		/// </summary>
		/// <param name="Ongoing">If a reindexation is underway.</param>
		/// <param name="Completed">If the reindexation was completed.</param>
		public ReindexationEventArgs(bool Ongoing, bool Completed)
		{
			this.Ongoing = Ongoing;
			this.Completed = Completed;
		}

		/// <summary>
		/// If a reindexation is underway.
		/// </summary>
		public bool Ongoing { get; }

		/// <summary>
		/// If the reindexation was completed. It was not, if it is still underway, if it failed, or if the module was stopped.
		/// </summary>
		public bool Completed { get; }
	}
}
