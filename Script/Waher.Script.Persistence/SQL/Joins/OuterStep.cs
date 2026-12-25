using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Step that searches for matching objects in a part of a joined source. If there are none, the search continues without
	/// objects from that part.
	/// </summary>
	internal class OuterStep : JoinStep
	{
		private readonly JoinRow row;
		private readonly JoinPart searched;
		private readonly JoinCondition[] before;
		private readonly JoinStep next;
		private readonly MatchedObjects matchedObjects;
		private readonly MatchStep match;
		private JoinStep search = null;
		private bool hasMatch;

		/// <summary>
		/// Step that searches for matching objects in a part of a joined source. If there are none, the search continues without
		/// objects from that part.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="Searched">Part of the joined source to search.</param>
		/// <param name="Before">Conditions for joining objects that do not depend on the part to be searched.</param>
		/// <param name="Next">Next step</param>
		/// <param name="MatchedObjects">Remembers what objects have matched. Can be null, if not needed.</param>
		public OuterStep(JoinRow Row, JoinPart Searched, JoinCondition[] Before, JoinStep Next, MatchedObjects MatchedObjects)
		{
			this.row = Row;
			this.searched = Searched;
			this.before = Before;
			this.next = Next;
			this.matchedObjects = MatchedObjects;
			this.match = new MatchStep(this);
		}

		/// <summary>
		/// Step to execute when a matching object has been found.
		/// </summary>
		public JoinStep Match => this.match;

		/// <summary>
		/// Step that searches for matching objects.
		/// </summary>
		public JoinStep Search
		{
			get => this.search;
			set => this.search = value;
		}

		/// <inheritdoc/>
		public override async Task<bool> Execute()
		{
			this.hasMatch = false;

			if (await JoinCondition.AreFulfilled(this.before, this.row) && !await this.search.Execute())
				return false;

			if (this.hasMatch)
				return true;

			this.row.BindMissing(this.searched.Mask);
			try
			{
				return await this.next.Execute();
			}
			finally
			{
				this.row.Unbind(this.searched.Mask);
			}
		}

		private class MatchStep : JoinStep
		{
			private readonly OuterStep outer;

			public MatchStep(OuterStep Outer)
			{
				this.outer = Outer;
			}

			public override async Task<bool> Execute()
			{
				this.outer.hasMatch = true;

				if (!(this.outer.matchedObjects is null))
					await this.outer.matchedObjects.Add(this.outer.row);

				return await this.outer.next.Execute();
			}
		}
	}
}
