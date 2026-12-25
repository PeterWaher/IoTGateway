using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Step that only continues with objects that lack matching objects in another part of the joined source.
	/// </summary>
	internal class UnmatchedStep : JoinStep
	{
		private readonly JoinRow row;
		private readonly JoinPart other;
		private readonly MatchedObjects matchedObjects;
		private readonly JoinStep search;
		private readonly ExistsStep exists;
		private readonly JoinStep next;

		/// <summary>
		/// Step that only continues with objects that lack matching objects in another part of the joined source.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="Other">The other part of the joined source.</param>
		/// <param name="MatchedObjects">Objects known to have matching objects in the other part.</param>
		/// <param name="Search">Step that searches for matching objects in the other part. Used if it is not known if there are
		/// any.</param>
		/// <param name="Exists">Last step of that search.</param>
		/// <param name="Next">Next step</param>
		public UnmatchedStep(JoinRow Row, JoinPart Other, MatchedObjects MatchedObjects, JoinStep Search, ExistsStep Exists, JoinStep Next)
		{
			this.row = Row;
			this.other = Other;
			this.matchedObjects = MatchedObjects;
			this.search = Search;
			this.exists = Exists;
			this.next = Next;
		}

		/// <inheritdoc/>
		public override async Task<bool> Execute()
		{
			bool? HasMatch = await this.matchedObjects.Contains(this.row);

			if (!HasMatch.HasValue)
			{
				this.exists.Found = false;
				this.row.Unbind(this.other.Mask);
				try
				{
					await this.search.Execute();
				}
				finally
				{
					this.row.BindMissing(this.other.Mask);
				}

				HasMatch = this.exists.Found;
			}

			return HasMatch.Value || await this.next.Execute();
		}
	}
}
