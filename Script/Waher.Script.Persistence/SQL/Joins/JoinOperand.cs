using System.Threading.Tasks;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Objects;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Operand in a condition of a joined source.
	/// </summary>
	internal abstract class JoinOperand
	{
		/// <summary>
		/// Result of evaluating an operand without a value.
		/// </summary>
		protected static readonly Task<IElement> Missing = Task.FromResult<IElement>(ObjectValue.Null);

		/// <summary>
		/// Result of evaluating an operand that cannot be evaluated.
		/// </summary>
		protected static readonly Task<IElement> Unknown = Task.FromResult<IElement>(null);

		/// <summary>
		/// Sources needed to evaluate the operand, one bit per source.
		/// </summary>
		public abstract long References { get; }

		/// <summary>
		/// Evaluates the operand.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <returns>Value, or null if the operand cannot be evaluated. (A missing value is represented by an element
		/// that contains null.)</returns>
		public abstract Task<IElement> Evaluate(JoinRow Row);
	}
}
