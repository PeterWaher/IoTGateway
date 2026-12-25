using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Runtime.Collections;
using Waher.Script.Model;
using Waher.Script.Operators.Comparisons;
using Waher.Script.Operators.Membership;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Converts script to conditions of a joined source.
	/// </summary>
	internal class ConditionBuilder
	{
		private readonly Dictionary<string, JoinLeaf[]> columns = new Dictionary<string, JoinLeaf[]>();
		private readonly Dictionary<string, JoinName> others = new Dictionary<string, JoinName>();
		private readonly ChunkedList<JoinCondition> conditions = new ChunkedList<JoinCondition>();
		private readonly JoinScope scope;

		private ConditionBuilder(JoinScope Scope)
		{
			this.scope = Scope;
		}

		/// <summary>
		/// Converts script to conditions of a joined source. All conditions have to be fulfilled.
		/// </summary>
		/// <param name="Conditions">Script containing the conditions. Can be null.</param>
		/// <param name="Scope">Defines what names in the script refer to.</param>
		/// <returns>Conditions, in the order they are written.</returns>
		public static async Task<JoinCondition[]> Build(ScriptNode Conditions, JoinScope Scope)
		{
			ConditionBuilder Builder = new ConditionBuilder(Scope);

			if (!(Conditions is null))
				await Builder.Add(Conditions);

			return Builder.conditions.ToArray();
		}

		private async Task Add(ScriptNode Node)
		{
			if (Node is Operators.Logical.And || Node is Operators.Dual.And)
			{
				BinaryOperator And = (BinaryOperator)Node;

				await this.Add(And.LeftOperand);
				await this.Add(And.RightOperand);
				return;
			}

			NameCollector Collected = new NameCollector(Node, this.scope);
			Dictionary<string, JoinName> Names = new Dictionary<string, JoinName>();
			ChunkedList<string> Shared = null;
			long SharedBy = 0;

			foreach (KeyValuePair<string, JoinLeaf> P in Collected.Sources)
				Names[P.Key] = new JoinName(JoinNameKind.Source, P.Value);

			foreach (KeyValuePair<string, VariableReference> P in Collected.Names)
			{
				JoinLeaf[] Columns = await this.FindColumn(P.Key);

				if (Columns.Length == 0)
					Names[P.Key] = await this.FindOther(P.Value);
				else if (Columns.Length == 1 || Columns[0].IsObjectId(P.Key))
					Names[P.Key] = new JoinName(JoinNameKind.Column, Columns[0]);
				else
				{
					if (Shared is null)
						Shared = new ChunkedList<string>();

					Shared.Add(P.Key);

					foreach (JoinLeaf Source in Columns)
						SharedBy |= Source.Mask;
				}
			}

			if (Shared is null)
			{
				this.conditions.Add(this.CreateCondition(Node, Names));
				return;
			}

			bool IsFirst = true;

			foreach (JoinLeaf Source in this.scope.Sources)
			{
				if ((Source.Mask & SharedBy) == 0)
					continue;

				Dictionary<string, JoinName> SourceNames = new Dictionary<string, JoinName>();

				foreach (KeyValuePair<string, JoinName> P in Names)
					SourceNames[P.Key] = P.Value;

				foreach (string Name in Shared)
				{
					JoinLeaf[] Columns = await this.FindColumn(Name);
					JoinLeaf Column = Columns[0];

					foreach (JoinLeaf Leaf in Columns)
					{
						if (Leaf == Source)
							Column = Leaf;
					}

					SourceNames[Name] = new JoinName(JoinNameKind.Column, Column);
				}

				this.conditions.Add(new VariantCondition(this.CreateCondition(Node, SourceNames), Source, SharedBy, IsFirst));
				IsFirst = false;
			}
		}

		private async Task<JoinLeaf[]> FindColumn(string Name)
		{
			if (!this.columns.TryGetValue(Name, out JoinLeaf[] Result))
			{
				Result = await this.scope.FindColumn(Name);
				this.columns[Name] = Result;
			}

			return Result;
		}

		private async Task<JoinName> FindOther(VariableReference Reference)
		{
			string Name = Reference.VariableName;

			if (!this.others.TryGetValue(Name, out JoinName Result))
			{
				if (string.Compare(Name, "this", true) == 0)
					Result = JoinName.Row;
				else
				{
					JoinLeaf Source = this.scope.FindSource(Name);

					if (!(Source is null))
						Result = new JoinName(JoinNameKind.Source, Source);
					else if (await this.scope.IsDefined(Reference))
						Result = JoinName.Context;
					else
						Result = JoinName.Row;
				}

				this.others[Name] = Result;
			}

			return Result;
		}

		private JoinCondition CreateCondition(ScriptNode Node, Dictionary<string, JoinName> Names)
		{
			if (Node is Operators.Comparisons.Range Range)  // Is a kind of binary operator, and has to be checked first.
			{
				return new RangeCondition(
					this.CreateOperand(Range.LeftOperand, Names),
					this.CreateOperand(Range.MiddleOperand, Names),
					this.CreateOperand(Range.RightOperand, Names),
					new ValueComparison(Range.LeftInclusive ? ComparisonType.LesserOrEqual : ComparisonType.Lesser, Node, false),
					new ValueComparison(Range.RightInclusive ? ComparisonType.LesserOrEqual : ComparisonType.Lesser, Node, false));
			}
			else if (Node is BinaryOperator Binary)
			{
				if (Node is Operators.Logical.And || Node is Operators.Dual.And)
					return new AndCondition(this.CreateCondition(Binary.LeftOperand, Names), this.CreateCondition(Binary.RightOperand, Names));
				else if (Node is Operators.Logical.Or || Node is Operators.Dual.Or)
					return new OrCondition(this.CreateCondition(Binary.LeftOperand, Names), this.CreateCondition(Binary.RightOperand, Names));
				else if (Node is Operators.Dual.Xor)
					return new XorCondition(this.CreateCondition(Binary.LeftOperand, Names), this.CreateCondition(Binary.RightOperand, Names));
				else if (Node is Operators.Dual.Nand)
				{
					return new NotCondition(new AndCondition(this.CreateCondition(Binary.LeftOperand, Names),
						this.CreateCondition(Binary.RightOperand, Names)));
				}
				else if (Node is Operators.Dual.Nor)
				{
					return new NotCondition(new OrCondition(this.CreateCondition(Binary.LeftOperand, Names),
						this.CreateCondition(Binary.RightOperand, Names)));
				}
				else if (Node is Operators.Dual.Xnor || Node is Operators.Logical.Equivalence)
				{
					return new NotCondition(new XorCondition(this.CreateCondition(Binary.LeftOperand, Names),
						this.CreateCondition(Binary.RightOperand, Names)));
				}
				else if (Node is Operators.Logical.Implication)
				{
					return new OrCondition(new NotCondition(this.CreateCondition(Binary.LeftOperand, Names)),
						this.CreateCondition(Binary.RightOperand, Names));
				}
				else if (Node is In In)
				{
					return new MembershipCondition(this.CreateOperand(Binary.LeftOperand, Names),
						this.CreateOperand(Binary.RightOperand, Names), In);
				}
				else if (Node is Like Like)
				{
					JoinOperand Left = this.CreateOperand(Binary.LeftOperand, Names);
					JoinOperand Right = this.CreateOperand(Binary.RightOperand, Names);

					if (!(Left is ColumnOperand Column) || !Column.Source.IsDatabase)
						return new PatternCondition(Left, Right, Like);

					JoinCondition Result = new WildcardCondition(Column, Right, Node);

					return Node is NotLike ? new NotCondition(Result) : Result;
				}
				else if (TryGetComparison(Node, out ComparisonType Type, out bool ElementWise))
				{
					JoinOperand Left = this.CreateOperand(Binary.LeftOperand, Names);
					JoinOperand Right;

					if (Binary.LeftOperand is VariableReference LeftReference &&
						Binary.RightOperand is VariableReference RightReference &&
						LeftReference.VariableName == RightReference.VariableName &&
						Left is ColumnOperand &&
						this.scope.IsVariable(RightReference.VariableName))
					{
						// As in other searches, a column is compared with a variable with the same name.

						Dictionary<string, JoinName> VariableName = new Dictionary<string, JoinName>()
						{
							{ RightReference.VariableName, JoinName.Context }
						};

						Right = new ScriptOperand(Binary.RightOperand, VariableName, this.scope.Part, 0);
					}
					else
						Right = this.CreateOperand(Binary.RightOperand, Names);

					return new ComparisonCondition(Left, Right, new ValueComparison(Type, Node, ElementWise));
				}
			}
			else if (Node is Operators.Logical.Not Not)
				return new NotCondition(this.CreateCondition(Not.Operand, Names));

			return new OperandCondition(this.CreateOperand(Node, Names), Node);
		}

		private JoinOperand CreateOperand(ScriptNode Node, Dictionary<string, JoinName> Names)
		{
			JoinName Name;

			if (Node is ConstantElement Constant)
				return new ConstantOperand(Constant.Constant);
			else if (Node is VariableReference Reference)
			{
				if (Names.TryGetValue(Reference.VariableName, out Name) && Name.Kind == JoinNameKind.Column)
					return new ColumnOperand(Name.Source, Reference.VariableName, true);
			}
			else if (Node is NamedMember Member && Member.Operand is VariableReference Operand)
			{
				if (Names.TryGetValue(Operand.VariableName, out Name) && Name.Kind == JoinNameKind.Source)
					return new ColumnOperand(Name.Source, Member.Name, false);
			}

			NameCollector Collected = new NameCollector(Node, this.scope);
			Dictionary<string, JoinName> Used = new Dictionary<string, JoinName>();
			long References = Collected.ContainsSearch ? this.scope.Part.Mask : 0;

			foreach (string Key in Collected.Names.Keys)
				References |= this.Use(Key, Names, Used);

			foreach (string Key in Collected.Sources.Keys)
				References |= this.Use(Key, Names, Used);

			return new ScriptOperand(Node, Used, this.scope.Part, References);
		}

		private long Use(string Key, Dictionary<string, JoinName> Names, Dictionary<string, JoinName> Used)
		{
			if (!Names.TryGetValue(Key, out JoinName Name))
				return 0;

			Used[Key] = Name;

			switch (Name.Kind)
			{
				case JoinNameKind.Column:
				case JoinNameKind.Source:
					return Name.Source.Mask;

				case JoinNameKind.Row:
					return this.scope.Part.Mask;

				default:
					return 0;
			}
		}

		private static bool TryGetComparison(ScriptNode Node, out ComparisonType Type, out bool ElementWise)
		{
			ElementWise = false;

			if (Node is EqualTo)
				Type = ComparisonType.Equal;
			else if (Node is NotEqualTo)
				Type = ComparisonType.NotEqual;
			else if (Node is IdenticalTo)
				Type = ComparisonType.Identical;
			else if (Node is LesserThan)
				Type = ComparisonType.Lesser;
			else if (Node is LesserThanOrEqualTo)
				Type = ComparisonType.LesserOrEqual;
			else if (Node is GreaterThan)
				Type = ComparisonType.Greater;
			else if (Node is GreaterThanOrEqualTo)
				Type = ComparisonType.GreaterOrEqual;
			else
			{
				ElementWise = true;

				if (Node is EqualToElementWise)
					Type = ComparisonType.Equal;
				else if (Node is NotEqualToElementWise)
					Type = ComparisonType.NotEqual;
				else if (Node is IdenticalToElementWise)
					Type = ComparisonType.Identical;
				else
				{
					Type = ComparisonType.Equal;
					return false;
				}
			}

			return true;
		}
	}
}
