using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition that requires exactly one of two conditions to be fulfilled.
	/// </summary>
	internal class XorCondition : JoinCondition
	{
		private readonly JoinCondition left;
		private readonly JoinCondition right;

		/// <summary>
		/// Condition that requires exactly one of two conditions to be fulfilled.
		/// </summary>
		/// <param name="Left">Left condition</param>
		/// <param name="Right">Right condition</param>
		public XorCondition(JoinCondition Left, JoinCondition Right)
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
			bool? Right = await this.right.Evaluate(Row);

			return Left.HasValue && Right.HasValue ? Left.Value != Right.Value : (bool?)null;
		}

		/// <inheritdoc/>
		public override async Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, bool Negated)
		{
			bool LeftIsBound = Row.IsBound(this.left.References);
			bool RightIsBound = Row.IsBound(this.right.References);

			if (LeftIsBound == RightIsBound)
				return await base.Preselect(Row, Source, Negated);

			bool? Known = await (LeftIsBound ? this.left : this.right).Evaluate(Row);
			if (!Known.HasValue)
				return Preselection.None;

			return await (LeftIsBound ? this.right : this.left).Preselect(Row, Source, Negated != Known.Value);
		}
	}
}
