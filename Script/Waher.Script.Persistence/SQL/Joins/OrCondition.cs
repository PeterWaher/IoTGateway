using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition that requires at least one of two conditions to be fulfilled.
	/// </summary>
	internal class OrCondition : JoinCondition
	{
		private readonly JoinCondition left;
		private readonly JoinCondition right;

		/// <summary>
		/// Condition that requires at least one of two conditions to be fulfilled.
		/// </summary>
		/// <param name="Left">Left condition</param>
		/// <param name="Right">Right condition</param>
		public OrCondition(JoinCondition Left, JoinCondition Right)
		{
			this.left = Left;
			this.right = Right;
		}

		/// <inheritdoc/>
		public override long References => this.left.References | this.right.References;

		/// <inheritdoc/>
		public override async Task<bool?> Evaluate(JoinRow Row)
		{
			bool? Left = await this.left.Evaluate(Row);
			if (Left == true)
				return true;

			bool? Right = await this.right.Evaluate(Row);
			if (Right == true)
				return true;

			return Left.HasValue ? Right : null;
		}

		/// <inheritdoc/>
		public override async Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, bool Negated)
		{
			Preselection Left = await this.left.Preselect(Row, Source, Negated);
			if (Left == (Negated ? Preselection.None : Preselection.All))
				return Left;

			Preselection Right = await this.right.Preselect(Row, Source, Negated);

			return Negated ? Preselection.And(Left, Right) : Preselection.Or(Left, Right);
		}
	}
}
