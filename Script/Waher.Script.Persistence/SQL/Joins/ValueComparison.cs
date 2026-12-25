using System;
using System.Threading.Tasks;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Operators.Comparisons;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Compares the values of two operands.
	/// </summary>
	internal class ValueComparison
	{
		private readonly ComparisonType type;
		private readonly BinaryScalarOperator comparison;
		private readonly ScriptNode node;
		private readonly bool elementWise;

		/// <summary>
		/// Compares the values of two operands.
		/// </summary>
		/// <param name="Type">Type of comparison.</param>
		/// <param name="Node">Script node containing the comparison.</param>
		/// <param name="ElementWise">If vectors are compared element by element.</param>
		public ValueComparison(ComparisonType Type, ScriptNode Node, bool ElementWise)
		{
			this.type = Type;
			this.node = Node;
			this.elementWise = ElementWise;

			// The operator only compares values. Its operands are never evaluated.

			ScriptNode Left = new ConstantElement(ObjectValue.Null, Node.Start, Node.Length, Node.Expression);
			ScriptNode Right = new ConstantElement(ObjectValue.Null, Node.Start, Node.Length, Node.Expression);

			switch (Type)
			{
				case ComparisonType.Lesser:
					this.comparison = new LesserThan(Left, Right, Node.Start, Node.Length, Node.Expression);
					break;

				case ComparisonType.LesserOrEqual:
					this.comparison = new LesserThanOrEqualTo(Left, Right, Node.Start, Node.Length, Node.Expression);
					break;

				case ComparisonType.Greater:
					this.comparison = new GreaterThan(Left, Right, Node.Start, Node.Length, Node.Expression);
					break;

				case ComparisonType.GreaterOrEqual:
					this.comparison = new GreaterThanOrEqualTo(Left, Right, Node.Start, Node.Length, Node.Expression);
					break;
			}
		}

		/// <summary>
		/// Compares two values.
		/// </summary>
		/// <param name="Left">Left value. Null if unknown.</param>
		/// <param name="Right">Right value. Null if unknown.</param>
		/// <param name="Row">Row</param>
		/// <returns>Result of comparison, or null if unknown.</returns>
		public bool? Compare(IElement Left, IElement Right, JoinRow Row)
		{
			if (Left is null || Right is null || (this.elementWise && !(Left.IsScalar && Right.IsScalar)))
				return null;

			Left = JoinValues.Normalize(Left);
			Right = JoinValues.Normalize(Right);

			bool LeftMissing = Left.AssociatedObjectValue is null;
			bool RightMissing = Right.AssociatedObjectValue is null;

			switch (this.type)
			{
				case ComparisonType.Equal:
				case ComparisonType.NotEqual:
					bool Equal = LeftMissing || RightMissing ? LeftMissing && RightMissing : JoinValues.AreEqual(Left, Right);
					return Equal == (this.type == ComparisonType.Equal);

				case ComparisonType.Identical:
					return Left.GetType() == Right.GetType() && Left.Equals(Right);
			}

			if (LeftMissing || RightMissing)
				return null;

			if (!JoinValues.TryCompare(Left, Right, out int Result))
			{
				try
				{
					return this.comparison.Evaluate(Left, Right, Row) is BooleanValue B ? B.Value : (bool?)null;
				}
				catch (ScriptAbortedException)
				{
					throw;
				}
				catch (Exception)
				{
					return null;
				}
			}

			switch (this.type)
			{
				case ComparisonType.Lesser:
					return Result < 0;

				case ComparisonType.LesserOrEqual:
					return Result <= 0;

				case ComparisonType.Greater:
					return Result > 0;

				default:
					return Result >= 0;
			}
		}

		/// <summary>
		/// Determines what the comparison requires of the objects in a source that is about to be searched.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="Source">Source to be searched.</param>
		/// <param name="Left">Left operand</param>
		/// <param name="Right">Right operand</param>
		/// <param name="Negated">If it is the opposite of the comparison that has to be fulfilled.</param>
		/// <returns>Requirements</returns>
		public async Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, JoinOperand Left, JoinOperand Right, bool Negated)
		{
			if (Row.IsBound(Left.References | Right.References))
			{
				bool? Result = this.Compare(await Left.Evaluate(Row), await Right.Evaluate(Row), Row);

				if (Result.HasValue && Result.Value != Negated)
					return Preselection.All;
				else
					return Preselection.None;
			}

			ComparisonType Type = this.type;
			ColumnOperand Column;
			JoinOperand Other;

			if (Left is ColumnOperand LeftColumn && LeftColumn.Source == Source)
			{
				Column = LeftColumn;
				Other = Right;
			}
			else if (Right is ColumnOperand RightColumn && RightColumn.Source == Source)
			{
				Column = RightColumn;
				Other = Left;
				Type = Mirror(Type);
			}
			else
				return Preselection.Any;

			if (!Row.IsBound(Other.References))
				return Preselection.Any;

			IElement Value = await Other.Evaluate(Row);
			if (Value is null || (this.elementWise && !Value.IsScalar))
				return Preselection.None;

			bool IsOrder = Type != ComparisonType.Equal && Type != ComparisonType.NotEqual && Type != ComparisonType.Identical;

			if (IsOrder && JoinValues.Normalize(Value).AssociatedObjectValue is null)
				return Preselection.None;

			if (Negated)
			{
				if (Type == ComparisonType.Identical)
					return Preselection.Any;

				Type = Negate(Type);
			}

			if (!Column.IsStored || !JoinValues.TryGetDatabaseValue(Value, Type, out object DatabaseValue))
				return Preselection.Any;

			Type Enumeration = Column.Enumeration;

			if (!(Enumeration is null) && (IsOrder || !JoinValues.TryGetEnumValue(Enumeration, ref DatabaseValue)))
				return Preselection.Any;

			// Databases can return too many objects when searching for values that are not equal to another, if a type of value can be
			// stored in different ways.

			bool IsExact = Type == ComparisonType.Equal;

			if (Column.IsObjectId)
			{
				if (!(DatabaseValue is Guid))
				{
					if (!(DatabaseValue is string) && !(DatabaseValue is Waher.Persistence.CaseInsensitiveString) ||
						!Guid.TryParse(DatabaseValue.ToString(), out Guid Id))
					{
						return Preselection.Any;
					}

					DatabaseValue = Id;
					IsExact = false;
				}

				if (Type != ComparisonType.Equal && Type != ComparisonType.Identical)
					return Preselection.Any;
			}

			return new Preselection(this.CreateFilter(Column.Name, Type, DatabaseValue), IsExact, Column.IsObjectId);
		}

		private ScriptNode CreateFilter(string Column, ComparisonType Type, object Value)
		{
			int Start = this.node.Start;
			int Length = this.node.Length;
			Expression Expression = this.node.Expression;
			ScriptNode Left = new VariableReference(Column, Start, Length, Expression);
			ScriptNode Right = new ConstantElement(Expression.Encapsulate(Value), Start, Length, Expression);

			switch (Type)
			{
				case ComparisonType.NotEqual:
					return new NotEqualTo(Left, Right, Start, Length, Expression);

				case ComparisonType.Lesser:
					return new LesserThan(Left, Right, Start, Length, Expression);

				case ComparisonType.LesserOrEqual:
					return new LesserThanOrEqualTo(Left, Right, Start, Length, Expression);

				case ComparisonType.Greater:
					return new GreaterThan(Left, Right, Start, Length, Expression);

				case ComparisonType.GreaterOrEqual:
					return new GreaterThanOrEqualTo(Left, Right, Start, Length, Expression);

				default:
					return new EqualTo(Left, Right, Start, Length, Expression);
			}
		}

		/// <summary>
		/// Gets the comparison that gives the same result, if the operands change place.
		/// </summary>
		private static ComparisonType Mirror(ComparisonType Type)
		{
			switch (Type)
			{
				case ComparisonType.Lesser:
					return ComparisonType.Greater;

				case ComparisonType.LesserOrEqual:
					return ComparisonType.GreaterOrEqual;

				case ComparisonType.Greater:
					return ComparisonType.Lesser;

				case ComparisonType.GreaterOrEqual:
					return ComparisonType.LesserOrEqual;

				default:
					return Type;
			}
		}

		/// <summary>
		/// Gets the comparison that gives the opposite result.
		/// </summary>
		private static ComparisonType Negate(ComparisonType Type)
		{
			switch (Type)
			{
				case ComparisonType.Equal:
					return ComparisonType.NotEqual;

				case ComparisonType.NotEqual:
					return ComparisonType.Equal;

				case ComparisonType.Lesser:
					return ComparisonType.GreaterOrEqual;

				case ComparisonType.LesserOrEqual:
					return ComparisonType.Greater;

				case ComparisonType.Greater:
					return ComparisonType.LesserOrEqual;

				case ComparisonType.GreaterOrEqual:
					return ComparisonType.Lesser;

				default:
					return Type;
			}
		}
	}
}
