using System.Threading.Tasks;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Operators.Comparisons;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition consisting of an operand with a Boolean value.
	/// </summary>
	internal class OperandCondition : JoinCondition
	{
		private readonly JoinOperand operand;
		private readonly ScriptNode node;

		/// <summary>
		/// Condition consisting of an operand with a Boolean value.
		/// </summary>
		/// <param name="Operand">Operand</param>
		/// <param name="Node">Script node</param>
		public OperandCondition(JoinOperand Operand, ScriptNode Node)
		{
			this.operand = Operand;
			this.node = Node;
		}

		/// <inheritdoc/>
		public override long References => this.operand.References;

		/// <inheritdoc/>
		public override async Task<bool?> Evaluate(JoinRow Row)
		{
			return await this.operand.Evaluate(Row) is BooleanValue Value ? Value.Value : (bool?)null;
		}

		/// <inheritdoc/>
		public override Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, bool Negated)
		{
			if (!(this.operand is ColumnOperand Column) || Column.Source != Source || !Column.IsStored || Column.IsObjectId)
				return base.Preselect(Row, Source, Negated);

			int Start = this.node.Start;
			int Length = this.node.Length;
			Expression Expression = this.node.Expression;
			ScriptNode Left = new VariableReference(Column.Name, Start, Length, Expression);
			ScriptNode Right = new ConstantElement(Negated ? BooleanValue.False : BooleanValue.True, Start, Length, Expression);

			return Task.FromResult(new Preselection(new EqualTo(Left, Right, Start, Length, Expression), false, false));
		}
	}
}
