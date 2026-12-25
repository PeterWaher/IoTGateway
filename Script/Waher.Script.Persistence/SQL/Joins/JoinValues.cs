using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using Waher.Persistence;
using Waher.Runtime.Collections;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Abstraction.Sets;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Objects.Sets;
using Waher.Script.Objects.VectorSpaces;
using Waher.Script.Persistence.SQL.Groups;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Compares values of joined sources, the way the object database compares them.
	/// </summary>
	internal static class JoinValues
	{
		private static readonly Dictionary<Type, bool> flagTypes = new Dictionary<Type, bool>();

		/// <summary>
		/// Converts a value to a form that can be compared with other values: Dates are converted to universal time,
		/// enumeration values and GUIDs to text (or a number, if the enumeration value is a combination of flags), and
		/// case-insensitive strings to strings that are compared without regard to case.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <returns>Converted value.</returns>
		public static IElement Normalize(IElement Value)
		{
			if (Value is ObjectValue Object)
			{
				if (Object.Value is CaseInsensitiveString Text)
					return Text.Value is null ? ObjectValue.Null : (IElement)new StringValue(Text.Value, true);
				else if (Object.Value is Enum Enum)
				{
					if (IsFlags(Enum.GetType()))
						return new DoubleNumber(Convert.ToDouble(Enum, CultureInfo.InvariantCulture));
					else
						return new StringValue(Enum.ToString());
				}
				else if (Object.Value is Guid)
					return new StringValue(Object.Value.ToString());
			}
			else if (Value is ObjectVector || Value is FiniteSet)
			{
				ChunkedList<IElement> Elements = new ChunkedList<IElement>();
				bool Converted = false;

				foreach (IElement Element in Value.ChildElements)
				{
					IElement Element2 = Normalize(Element);
					Converted |= !ReferenceEquals(Element, Element2);
					Elements.Add(Element2);
				}

				return Converted ? Value.Encapsulate(Elements, null) : Value;
			}

			return SearchDates.ToUniversalTime(Value);
		}

		private static bool IsFlags(Type Type)
		{
			lock (flagTypes)
			{
				if (!flagTypes.TryGetValue(Type, out bool Result))
				{
					Result = Type.GetTypeInfo().IsDefined(typeof(FlagsAttribute), false);
					flagTypes[Type] = Result;
				}

				return Result;
			}
		}

		/// <summary>
		/// Variables contain ordinary text. This method makes sure case-insensitive text in a column remains case-insensitive,
		/// when it is used to sort or group rows.
		/// </summary>
		/// <param name="Node">Script evaluated on the row.</param>
		/// <param name="Row">Row</param>
		/// <param name="Value">Result of evaluating the script on the row.</param>
		/// <returns>Value to use when comparing rows.</returns>
		public static IElement KeepCaseInsensitive(ScriptNode Node, object Row, IElement Value)
		{
			if (Row is GroupObject WithColumns && !(WithColumns.Row is null))
				Row = WithColumns.Row;

			if (Node is VariableReference Reference &&
				Value is StringValue Text && !Text.CaseInsensitive &&
				ObjectMembers.TryGetColumn(Row, Reference.VariableName, out object Column) &&
				Column is CaseInsensitiveString Original && Original.Value == Text.Value)
			{
				return new StringValue(Text.Value, true);
			}
			else
				return Value;
		}

		/// <summary>
		/// Checks if two values are equal.
		/// </summary>
		/// <param name="Left">Left value, normalized.</param>
		/// <param name="Right">Right value, normalized.</param>
		/// <returns>If they are equal.</returns>
		public static bool AreEqual(IElement Left, IElement Right)
		{
			MakeText(ref Left, ref Right);

			if (Left.Equals(Right))
				return true;
			else if (Left.AssociatedObjectValue is byte[] Bin1)
				return Right.AssociatedObjectValue is byte[] Bin2 && Convert.ToBase64String(Bin1) == Convert.ToBase64String(Bin2);
			else
			{
				return Left.GetType() != Right.GetType() && TryGetNumber(Left, out double d1) &&
					TryGetNumber(Right, out double d2) && d1 == d2;
			}
		}

		/// <summary>
		/// Tries to determine the order of two values.
		/// </summary>
		/// <param name="Left">Left value, normalized, not null.</param>
		/// <param name="Right">Right value, normalized, not null.</param>
		/// <param name="Result">Negative, if the left value comes first, positive if the right does, zero if they are equal.</param>
		/// <returns>If the values can be ordered.</returns>
		public static bool TryCompare(IElement Left, IElement Right, out int Result)
		{
			MakeText(ref Left, ref Right);

			if (Left is StringValue s1 && Right is StringValue s2)
			{
				Result = string.Compare(s1.Value, s2.Value, s1.CaseInsensitive || s2.CaseInsensitive);
				return true;
			}
			else if (TryGetNumber(Left, out double d1) && TryGetNumber(Right, out double d2))
			{
				Result = d1.CompareTo(d2);
				return true;
			}

			object x = Left.AssociatedObjectValue;
			object y = Right.AssociatedObjectValue;

			if (x.GetType() == y.GetType() && x is IComparable Comparable)
			{
				Result = Comparable.CompareTo(y);
				return true;
			}
			else if (Left.GetType() == Right.GetType() && Left.AssociatedSet is IOrderedSet Set)
			{
				try
				{
					Result = Set.Compare(Left, Right);
					return true;
				}
				catch (ScriptException)
				{
					// Not comparable.
				}
			}

			Result = 0;
			return false;
		}

		/// <summary>
		/// Tries to get the value of a number.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Number">Number, if the value is a number.</param>
		/// <returns>If the value is a number.</returns>
		public static bool TryGetNumber(IElement Value, out double Number)
		{
			if (Value is DoubleNumber D)
			{
				Number = D.Value;
				return true;
			}
			else if (Value is Integer I)
			{
				Number = (double)I.Value;
				return true;
			}
			else
			{
				Number = double.NaN;
				return false;
			}
		}

		/// <summary>
		/// If only one of two values is text, the other is converted to text also, if it is a number, a date or a time.
		/// </summary>
		private static void MakeText(ref IElement Left, ref IElement Right)
		{
			if (Left is StringValue)
			{
				if (!(Right is StringValue) && TryGetText(Right, out string Text))
					Right = new StringValue(Text);
			}
			else if (Right is StringValue && TryGetText(Left, out string Text))
				Left = new StringValue(Text);
		}

		/// <summary>
		/// Tries to get the text used for a value, when it is compared with text.
		/// </summary>
		/// <param name="Value">Value, normalized.</param>
		/// <param name="Text">Text, if there is one.</param>
		/// <returns>If the value can be compared with text.</returns>
		public static bool TryGetText(IElement Value, out string Text)
		{
			object Object = Value.AssociatedObjectValue;

			if (Object is string s)
				Text = s;
			else if (Object is double d)
				Text = d.ToString(CultureInfo.InvariantCulture);
			else if (Object is DateTime TP)
				Text = TP.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture) + "z";
			else if (Object is TimeSpan || Object is BigInteger)
				Text = Object.ToString();
			else
				Text = null;

			return !(Text is null);
		}

		/// <summary>
		/// Tries to get a value that can be used in searches in the object database.
		/// </summary>
		/// <param name="Value">Value</param>
		/// <param name="Type">Type of comparison it is used in.</param>
		/// <param name="DatabaseValue">Corresponding value to use in the database.</param>
		/// <returns>If the database can compare its values with this value, and get the same result.</returns>
		public static bool TryGetDatabaseValue(IElement Value, ComparisonType Type, out object DatabaseValue)
		{
			if (Value is StringValue Text && Text.CaseInsensitive)
				DatabaseValue = new CaseInsensitiveString(Text.Value);
			else
				DatabaseValue = Value.AssociatedObjectValue;

			if (DatabaseValue is DateTimeOffset TP)
				DatabaseValue = TP.UtcDateTime;
			else if (DatabaseValue is char ch)
				DatabaseValue = new string(ch, 1);
			else if (DatabaseValue is BigInteger I)
				DatabaseValue = (double)I;

			if (DatabaseValue is double d)
				return Math.Abs(d) < 1e28;      // The database uses decimal numbers when comparing numbers of different types.

			if (DatabaseValue is string ||
				DatabaseValue is CaseInsensitiveString ||
				DatabaseValue is DateTime ||
				DatabaseValue is int ||
				DatabaseValue is long ||
				DatabaseValue is decimal ||
				DatabaseValue is short ||
				DatabaseValue is byte ||
				DatabaseValue is uint ||
				DatabaseValue is ulong ||
				DatabaseValue is ushort ||
				DatabaseValue is sbyte)
			{
				return true;
			}

			switch (Type)
			{
				case ComparisonType.Equal:
				case ComparisonType.NotEqual:
				case ComparisonType.Identical:
					return
						DatabaseValue is null ||
						DatabaseValue is bool ||
						DatabaseValue is TimeSpan ||
						DatabaseValue is Guid ||
						DatabaseValue is Enum ||
						DatabaseValue is byte[];

				default:
					return false;       // Databases can order such values differently.
			}
		}

		/// <summary>
		/// Tries to get the enumeration value to use, when searching for objects by a column with enumeration values. Databases can
		/// store them as text or as numbers. Such a column can only be compared with a value of the same enumeration.
		/// </summary>
		/// <param name="Enumeration">Type of the enumeration values in the column.</param>
		/// <param name="DatabaseValue">Value the column is compared with. Names are replaced by the corresponding values.</param>
		/// <returns>If the column can be compared with the value.</returns>
		public static bool TryGetEnumValue(Type Enumeration, ref object DatabaseValue)
		{
			if (DatabaseValue is null || DatabaseValue.GetType() == Enumeration)
				return true;

			if (IsFlags(Enumeration) || !(DatabaseValue is string || (DatabaseValue is Enum && !IsFlags(DatabaseValue.GetType()))))
				return false;

			string Name = DatabaseValue.ToString();
			if (!Enum.IsDefined(Enumeration, Name))
				return false;

			DatabaseValue = Enum.Parse(Enumeration, Name);
			return true;
		}
	}
}
