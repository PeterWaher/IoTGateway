using System;
using System.Threading.Tasks;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Objects;
using Waher.Script.Operators.Comparisons;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition that requires a text to match a regular expression.
	/// </summary>
	internal class PatternCondition : JoinCondition
	{
		private readonly JoinOperand left;
		private readonly JoinOperand right;
		private readonly Like node;

		/// <summary>
		/// Condition that requires a text to match a regular expression.
		/// </summary>
		/// <param name="Left">Left operand, the text.</param>
		/// <param name="Right">Right operand, the regular expression.</param>
		/// <param name="Node">Script node</param>
		public PatternCondition(JoinOperand Left, JoinOperand Right, Like Node)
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
				if (this.node.Evaluate(JoinValues.Normalize(Left), JoinValues.Normalize(Right), Row) is BooleanValue Result)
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
