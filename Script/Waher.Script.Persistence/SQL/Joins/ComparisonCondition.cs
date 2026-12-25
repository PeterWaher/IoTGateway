using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition that compares two operands.
	/// </summary>
	internal class ComparisonCondition : JoinCondition
	{
		private readonly JoinOperand left;
		private readonly JoinOperand right;
		private readonly ValueComparison comparison;

		/// <summary>
		/// Condition that compares two operands.
		/// </summary>
		/// <param name="Left">Left operand</param>
		/// <param name="Right">Right operand</param>
		/// <param name="Comparison">Comparison to perform.</param>
		public ComparisonCondition(JoinOperand Left, JoinOperand Right, ValueComparison Comparison)
		{
			this.left = Left;
			this.right = Right;
			this.comparison = Comparison;
		}

		/// <inheritdoc/>
		public override long References => this.left.References | this.right.References;

		/// <inheritdoc/>
		public override async Task<bool?> Evaluate(JoinRow Row)
		{
			return this.comparison.Compare(await this.left.Evaluate(Row), await this.right.Evaluate(Row), Row);
		}

		/// <inheritdoc/>
		public override Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, bool Negated)
		{
			return this.comparison.Preselect(Row, Source, this.left, this.right, Negated);
		}
	}
}
