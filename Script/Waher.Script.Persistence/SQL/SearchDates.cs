using System;
using System.Collections.Generic;
using Waher.Runtime.Collections;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Objects.Sets;
using Waher.Script.Objects.VectorSpaces;
using Waher.Script.Operators.Comparisons;
using Waher.Script.Operators.Membership;

namespace Waher.Script.Persistence.SQL
{
	/// <summary>
	/// Conditions and sort orders that the database cannot process itself are evaluated using script. This class makes sure dates
	/// are then compared the way the database compares them: by the points in time they represent, where dates without a time zone
	/// are in local time. (Script in general compares the dates and times of day, regardless of time zones.)
	/// </summary>
	internal static class SearchDates
	{
		private delegate ScriptNode CreateOperator(ScriptNode Left, ScriptNode Right, int Start, int Length, Expression Expression);

		private static readonly Dictionary<Type, CreateOperator> logicalOperators = new Dictionary<Type, CreateOperator>()
		{
			{ typeof(Operators.Logical.And), (L, R, Start, Len, Exp) => new Operators.Logical.And(L, R, Start, Len, Exp) },
			{ typeof(Operators.Logical.Or), (L, R, Start, Len, Exp) => new Operators.Logical.Or(L, R, Start, Len, Exp) },
			{ typeof(Operators.Logical.Equivalence), (L, R, Start, Len, Exp) => new Operators.Logical.Equivalence(L, R, Start, Len, Exp) },
			{ typeof(Operators.Logical.Implication), (L, R, Start, Len, Exp) => new Operators.Logical.Implication(L, R, Start, Len, Exp) },
			{ typeof(Operators.Dual.And), (L, R, Start, Len, Exp) => new Operators.Dual.And(L, R, Start, Len, Exp) },
			{ typeof(Operators.Dual.Nand), (L, R, Start, Len, Exp) => new Operators.Dual.Nand(L, R, Start, Len, Exp) },
			{ typeof(Operators.Dual.Nor), (L, R, Start, Len, Exp) => new Operators.Dual.Nor(L, R, Start, Len, Exp) },
			{ typeof(Operators.Dual.Or), (L, R, Start, Len, Exp) => new Operators.Dual.Or(L, R, Start, Len, Exp) },
			{ typeof(Operators.Dual.Xnor), (L, R, Start, Len, Exp) => new Operators.Dual.Xnor(L, R, Start, Len, Exp) },
			{ typeof(Operators.Dual.Xor), (L, R, Start, Len, Exp) => new Operators.Dual.Xor(L, R, Start, Len, Exp) }
		};

		private static readonly Dictionary<Type, CreateOperator> comparisons = new Dictionary<Type, CreateOperator>()
		{
			{ typeof(EqualTo), (L, R, Start, Len, Exp) => new EqualTo(L, R, Start, Len, Exp) },
			{ typeof(EqualToElementWise), (L, R, Start, Len, Exp) => new EqualToElementWise(L, R, Start, Len, Exp) },
			{ typeof(IdenticalTo), (L, R, Start, Len, Exp) => new IdenticalTo(L, R, Start, Len, Exp) },
			{ typeof(IdenticalToElementWise), (L, R, Start, Len, Exp) => new IdenticalToElementWise(L, R, Start, Len, Exp) },
			{ typeof(NotEqualTo), (L, R, Start, Len, Exp) => new NotEqualTo(L, R, Start, Len, Exp) },
			{ typeof(NotEqualToElementWise), (L, R, Start, Len, Exp) => new NotEqualToElementWise(L, R, Start, Len, Exp) },
			{ typeof(LesserThan), (L, R, Start, Len, Exp) => new LesserThan(L, R, Start, Len, Exp) },
			{ typeof(LesserThanOrEqualTo), (L, R, Start, Len, Exp) => new LesserThanOrEqualTo(L, R, Start, Len, Exp) },
			{ typeof(GreaterThan), (L, R, Start, Len, Exp) => new GreaterThan(L, R, Start, Len, Exp) },
			{ typeof(GreaterThanOrEqualTo), (L, R, Start, Len, Exp) => new GreaterThanOrEqualTo(L, R, Start, Len, Exp) },
			{ typeof(In), (L, R, Start, Len, Exp) => new In(L, R, Start, Len, Exp) },
			{ typeof(NotIn), (L, R, Start, Len, Exp) => new NotIn(L, R, Start, Len, Exp) }
		};

		/// <summary>
		/// Prepares a condition for being evaluated using script. The original condition is not changed.
		/// </summary>
		/// <param name="Condition">Condition, or null if none.</param>
		/// <returns>Condition to evaluate, or null if none.</returns>
		public static ScriptNode Prepare(ScriptNode Condition)
		{
			if (Condition is Range Range)
			{
				if (CanBeDate(Range.LeftOperand) && CanBeDate(Range.RightOperand))
				{
					return new Range(new Operand(Range.LeftOperand), new Operand(Range.MiddleOperand), new Operand(Range.RightOperand),
						Range.LeftInclusive, Range.RightInclusive, Range.Start, Range.Length, Range.Expression);
				}
			}
			else if (Condition is BinaryOperator Operator)
			{
				if (logicalOperators.TryGetValue(Operator.GetType(), out CreateOperator Create))
				{
					return Create(Prepare(Operator.LeftOperand), Prepare(Operator.RightOperand),
						Operator.Start, Operator.Length, Operator.Expression);
				}
				else if (CanBeDate(Operator.LeftOperand) && CanBeDate(Operator.RightOperand) &&
					comparisons.TryGetValue(Operator.GetType(), out Create))
				{
					return Create(new Operand(Operator.LeftOperand), new Operand(Operator.RightOperand),
						Operator.Start, Operator.Length, Operator.Expression);
				}
			}
			else if (Condition is Operators.Logical.Not Not)
				return new Operators.Logical.Not(Prepare(Not.Operand), Not.Start, Not.Length, Not.Expression);

			return Condition;
		}

		private static bool CanBeDate(ScriptNode Node)
		{
			return !(Node is ConstantElement Constant) ||
				!(Constant.Constant is DoubleNumber || Constant.Constant is StringValue || Constant.Constant is BooleanValue);
		}

		/// <summary>
		/// Converts dates to universal time. Other values are returned as they are.
		/// </summary>
		/// <param name="Value">Value: Can be a date, or a vector or set containing dates.</param>
		/// <returns>Value, with any dates in universal time.</returns>
		public static IElement ToUniversalTime(IElement Value)
		{
			if (Value is DateTimeValue Date)
			{
				if (Date.Value.Kind == DateTimeKind.Utc)
					return Value;
				else
					return new DateTimeValue(Date.Value.ToUniversalTime());
			}
			else if (Value is ObjectValue Object)
			{
				if (Object.Value is DateTimeOffset TPO)
					return new DateTimeValue(TPO.UtcDateTime);
				else if (Object.Value is DateTime TP)
					return new DateTimeValue(TP.ToUniversalTime());
			}
			else if (Value is DateTimeVector || Value is ObjectVector || Value is FiniteSet)
			{
				ChunkedList<IElement> Elements = new ChunkedList<IElement>();
				bool Converted = false;

				foreach (IElement Element in Value.ChildElements)
				{
					IElement Element2 = ToUniversalTime(Element);
					Converted |= !ReferenceEquals(Element, Element2);
					Elements.Add(Element2);
				}

				if (Converted)
					return Value.Encapsulate(Elements, null);
			}

			return Value;
		}

		/// <summary>
		/// Operand in a comparison. Dates are converted to universal time before they are compared.
		/// </summary>
		private class Operand : UnaryOperator
		{
			public Operand(ScriptNode Node)
				: base(Node, Node.Start, Node.Length, Node.Expression)
			{
			}

			public override IElement Evaluate(IElement Operand, Variables Variables)
			{
				return ToUniversalTime(Operand);
			}
		}
	}
}
