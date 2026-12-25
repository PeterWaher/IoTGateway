using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Step that only continues if conditions are fulfilled.
	/// </summary>
	internal class FilterStep : JoinStep
	{
		private readonly JoinRow row;
		private readonly JoinCondition[] conditions;
		private readonly JoinStep next;

		/// <summary>
		/// Step that only continues if conditions are fulfilled.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="Conditions">Conditions</param>
		/// <param name="Next">Next step</param>
		public FilterStep(JoinRow Row, JoinCondition[] Conditions, JoinStep Next)
		{
			this.row = Row;
			this.conditions = Conditions;
			this.next = Next;
		}

		/// <inheritdoc/>
		public override async Task<bool> Execute()
		{
			return !await JoinCondition.AreFulfilled(this.conditions, this.row) || await this.next.Execute();
		}
	}
}
