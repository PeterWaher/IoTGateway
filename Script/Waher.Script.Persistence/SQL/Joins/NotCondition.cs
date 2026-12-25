using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition that requires another condition not to be fulfilled.
	/// </summary>
	internal class NotCondition : JoinCondition
	{
		private readonly JoinCondition condition;

		/// <summary>
		/// Condition that requires another condition not to be fulfilled.
		/// </summary>
		/// <param name="Condition">Condition that must not be fulfilled.</param>
		public NotCondition(JoinCondition Condition)
		{
			this.condition = Condition;
		}

		/// <inheritdoc/>
		public override long References => this.condition.References;

		/// <inheritdoc/>
		public override async Task<bool?> Evaluate(JoinRow Row)
		{
			return !await this.condition.Evaluate(Row);
		}

		/// <inheritdoc/>
		public override Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, bool Negated)
		{
			return this.condition.Preselect(Row, Source, !Negated);
		}
	}
}
