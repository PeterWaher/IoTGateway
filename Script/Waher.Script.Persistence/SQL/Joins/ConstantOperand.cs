using System.Threading.Tasks;
using Waher.Script.Abstraction.Elements;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// A constant value.
	/// </summary>
	internal class ConstantOperand : JoinOperand
	{
		private readonly Task<IElement> value;

		/// <summary>
		/// A constant value.
		/// </summary>
		/// <param name="Value">Value</param>
		public ConstantOperand(IElement Value)
		{
			this.value = Task.FromResult(Value);
		}

		/// <inheritdoc/>
		public override long References => 0;

		/// <inheritdoc/>
		public override Task<IElement> Evaluate(JoinRow Row) => this.value;
	}
}
