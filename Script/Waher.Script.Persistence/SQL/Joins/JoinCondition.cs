using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition of a joined source. The result is unknown (null) if the condition cannot be evaluated, for instance because
	/// it depends on a missing value.
	/// </summary>
	internal abstract class JoinCondition
	{
		/// <summary>
		/// Condition is fulfilled.
		/// </summary>
		protected static readonly Task<bool?> True = Task.FromResult<bool?>(true);

		/// <summary>
		/// Sources needed to evaluate the condition, one bit per source.
		/// </summary>
		public abstract long References { get; }

		/// <summary>
		/// Evaluates the condition.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <returns>If the condition is fulfilled. Null if unknown.</returns>
		public abstract Task<bool?> Evaluate(JoinRow Row);

		/// <summary>
		/// Determines what the condition requires of the objects in a source that is about to be searched. Objects from other
		/// sources may already have been found.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="Source">Source to be searched.</param>
		/// <param name="Negated">If it is the opposite of the condition that has to be fulfilled.</param>
		/// <returns>Requirements</returns>
		public virtual async Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, bool Negated)
		{
			if (!Row.IsBound(this.References))
				return Preselection.Any;

			bool? Result = await this.Evaluate(Row);

			if (Result.HasValue && Result.Value != Negated)
				return Preselection.All;
			else
				return Preselection.None;
		}

		/// <summary>
		/// Checks if all conditions in a set are fulfilled.
		/// </summary>
		/// <param name="Conditions">Conditions</param>
		/// <param name="Row">Row</param>
		/// <returns>If all are fulfilled.</returns>
		public static async Task<bool> AreFulfilled(JoinCondition[] Conditions, JoinRow Row)
		{
			foreach (JoinCondition Condition in Conditions)
			{
				bool? Result = await Condition.Evaluate(Row);

				if (!Result.HasValue || !Result.Value)
					return false;
			}

			return true;
		}

		/// <summary>
		/// Takes into account that some sources never lack an object.
		/// </summary>
		/// <param name="Optional">Sources that lack an object in some rows, one bit per source.</param>
		public virtual void SetOptional(long Optional)
		{
		}
	}
}
