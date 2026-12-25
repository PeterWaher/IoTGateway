using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Step that first searches for the objects in one part of a joined source, with matching objects in another part, and
	/// then for the objects in the other part that have not matched.
	/// </summary>
	internal class FullOuterStep : JoinStep
	{
		private readonly JoinRow row;
		private readonly JoinPart first;
		private readonly JoinStep searchFirst;
		private readonly JoinStep searchSecond;
		private readonly JoinCondition[] beforeSecond;
		private readonly MatchedObjects matchedObjects;

		/// <summary>
		/// Step that first searches for the objects in one part of a joined source, with matching objects in another part, and
		/// then for the objects in the other part that have not matched.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="First">First part</param>
		/// <param name="SearchFirst">Searches for objects in the first part, with matching objects in the second.</param>
		/// <param name="SearchSecond">Searches for objects in the second part, that have not matched.</param>
		/// <param name="BeforeSecond">Conditions that have to be fulfilled for the second search to be necessary.</param>
		/// <param name="MatchedObjects">Remembers what objects in the second part have matched.</param>
		public FullOuterStep(JoinRow Row, JoinPart First, JoinStep SearchFirst, JoinStep SearchSecond,
			JoinCondition[] BeforeSecond, MatchedObjects MatchedObjects)
		{
			this.row = Row;
			this.first = First;
			this.searchFirst = SearchFirst;
			this.searchSecond = SearchSecond;
			this.beforeSecond = BeforeSecond;
			this.matchedObjects = MatchedObjects;
		}

		/// <inheritdoc/>
		public override async Task<bool> Execute()
		{
			this.matchedObjects.Clear();

			if (!await this.searchFirst.Execute())
				return false;

			this.row.BindMissing(this.first.Mask);
			try
			{
				return !await JoinCondition.AreFulfilled(this.beforeSecond, this.row) || await this.searchSecond.Execute();
			}
			finally
			{
				this.row.Unbind(this.first.Mask);
			}
		}
	}
}
