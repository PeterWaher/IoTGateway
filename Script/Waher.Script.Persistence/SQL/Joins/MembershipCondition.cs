using System;
using System.Threading.Tasks;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Objects;
using Waher.Script.Operators.Membership;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition that requires a value to be a member of a vector or a set.
	/// </summary>
	internal class MembershipCondition : JoinCondition
	{
		private readonly JoinOperand left;
		private readonly JoinOperand right;
		private readonly In node;

		/// <summary>
		/// Condition that requires a value to be a member of a vector or a set.
		/// </summary>
		/// <param name="Left">Left operand, the value.</param>
		/// <param name="Right">Right operand, the vector or set.</param>
		/// <param name="Node">Script node</param>
		public MembershipCondition(JoinOperand Left, JoinOperand Right, In Node)
		{
			this.left = Left;
			this.right = Right;
			this.node = Node;
		}

		/// <inheritdoc/>
		public override long References => this.left.References | this.right.References;

		/// <inheritdoc/>
		public override async Task<bool?> Evaluate(JoinRow Row)
		{
			IElement Left = await this.left.Evaluate(Row);
			if (Left is null)
				return null;

			IElement Right = await this.right.Evaluate(Row);
			if (Right is null)
				return null;

			try
			{
				if (this.node.Evaluate(JoinValues.Normalize(Left), JoinValues.Normalize(Right)) is BooleanValue Result)
					return Result.Value;
			}
			catch (ScriptAbortedException)
			{
				throw;
			}
			catch (Exception)
			{
				// Unknown
			}

			return null;
		}
	}
}
