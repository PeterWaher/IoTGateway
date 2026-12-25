using System.Threading.Tasks;
using Waher.Script.Abstraction.Elements;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition that requires a value to be within a range.
	/// </summary>
	internal class RangeCondition : JoinCondition
	{
		private readonly JoinOperand left;
		private readonly JoinOperand middle;
		private readonly JoinOperand right;
		private readonly ValueComparison leftComparison;
		private readonly ValueComparison rightComparison;

		/// <summary>
		/// Condition that requires a value to be within a range.
		/// </summary>
		/// <param name="Left">Left operand, start of range.</param>
		/// <param name="Middle">Middle operand, the value.</param>
		/// <param name="Right">Right operand, end of range.</param>
		/// <param name="LeftComparison">Compares the left and middle operands.</param>
		/// <param name="RightComparison">Compares the middle and right operands.</param>
		public RangeCondition(JoinOperand Left, JoinOperand Middle, JoinOperand Right,
			ValueComparison LeftComparison, ValueComparison RightComparison)
		{
			this.left = Left;
			this.middle = Middle;
			this.right = Right;
			this.leftComparison = LeftComparison;
			this.rightComparison = RightComparison;
		}

		/// <inheritdoc/>
		public override long References => this.left.References | this.middle.References | this.right.References;

		/// <inheritdoc/>
		public override async Task<bool?> Evaluate(JoinRow Row)
		{
			IElement Left = await this.left.Evaluate(Row);
			IElement Middle = await this.middle.Evaluate(Row);
			bool? AfterStart = this.leftComparison.Compare(Left, Middle, Row);

			if (AfterStart == false)
				return false;

			IElement Right = await this.right.Evaluate(Row);
			bool? BeforeEnd = this.rightComparison.Compare(Middle, Right, Row);

			if (BeforeEnd == false)
				return false;

			return AfterStart.HasValue ? BeforeEnd : null;
		}

		/// <inheritdoc/>
		public override async Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, bool Negated)
		{
			Preselection AfterStart = await this.leftComparison.Preselect(Row, Source, this.left, this.middle, Negated);
			if (AfterStart == (Negated ? Preselection.All : Preselection.None))
				return AfterStart;

			Preselection BeforeEnd = await this.rightComparison.Preselect(Row, Source, this.middle, this.right, Negated);

			return Negated ? Preselection.Or(AfterStart, BeforeEnd) : Preselection.And(AfterStart, BeforeEnd);
		}
	}
}
