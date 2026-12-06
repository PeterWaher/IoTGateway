using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Persistence.MongoDB.Test
{
	public static class AssertEx
	{
		private static void MakeCompatible(ref object Left, ref object Right)
		{
			if (Left is null || Right is null || Left.GetType() == Right.GetType())
				return;

			if (IsIntegralOrDecimal(Left) && IsIntegralOrDecimal(Right))
			{
				Left = Convert.ToDecimal(Left);
				Right = Convert.ToDecimal(Right);
			}
			else if (Left is float or double && Right is float or double)
			{
				Left = Convert.ToDouble(Left);
				Right = Convert.ToDouble(Right);
			}
			else if (Left is string or char && Right is string or char)
			{
				Left = Left.ToString();
				Right = Right.ToString();
			}
		}

		private static bool IsIntegralOrDecimal(object Value)
		{
			return Value is sbyte or byte or short or ushort or int or uint or long or ulong or decimal;
		}

		public static void Same(object Expected, object Value)
		{
			if (Expected is null && Value is null)
				return;

			Assert.IsNotNull(Expected);
			Assert.IsNotNull(Value);

			MakeCompatible(ref Expected, ref Value);
			if (Expected is DateTime Time1 && Value is DateTime Time2)
				Assert.IsTrue(Time1 == Time2, $"Expected {Time1:O}, but was {Time2:O}.");
			else if (Expected is DateTimeOffset Offset1 && Value is DateTimeOffset Offset2)
				Assert.IsTrue(Offset1 == Offset2, $"Expected {Offset1:O}, but was {Offset2:O}.");
			else if ((Expected is Array) != (Value is Array))
				Assert.Fail("Cannot compare " + Expected.GetType().FullName + " with " + Value.GetType().FullName + ".");
			else if (Expected is IComparable l)
				Assert.IsTrue(l.CompareTo(Value) == 0, "Expected " + Expected + ", but was " + Value);
			else if (Value is IComparable r)
				Assert.IsTrue(r.CompareTo(Expected) == 0, "Expected " + Expected + ", but was " + Value);
			else if (Expected is Array al && Value is Array ar)
			{
				int i, c;
				Assert.AreEqual(c = al.Length, ar.Length, "Array lengths differ.");

				for (i = 0; i < c; i++)
					Same(al.GetValue(i), ar.GetValue(i));
			}
			else
			{
				Assert.AreEqual(Expected, Value, "Values differ: " +
					Expected.ToString() + "(" + Expected.GetType().FullName + "), " +
					Value.ToString() + "(" + Value.GetType().FullName + ")");
			}
		}

		public static void NotSame(object Left, object Right)
		{
			MakeCompatible(ref Left, ref Right);
			if (Left is IComparable l)
				Assert.IsTrue(l.CompareTo(Right) != 0);
			else if (Right is IComparable r)
				Assert.IsTrue(r.CompareTo(Left) != 0);
			else
				Assert.AreNotEqual(Left, Right);
		}

		public static void Less(object Left, object Right)
		{
			MakeCompatible(ref Left, ref Right);

			if (Left is IComparable l)
				Assert.IsTrue(l.CompareTo(Right) < 0);
			else if (Right is IComparable r)
				Assert.IsTrue(r.CompareTo(Left) > 0);
			else
				Assert.Fail("Values not comparable.");
		}

		public static void Greater(object Left, object Right)
		{
			MakeCompatible(ref Left, ref Right);

			if (Left is IComparable l)
				Assert.IsTrue(l.CompareTo(Right) > 0);
			else if (Right is IComparable r)
				Assert.IsTrue(r.CompareTo(Left) < 0);
			else
				Assert.Fail("Values not comparable.");
		}

		public static void LessOrEqual(object Left, object Right)
		{
			MakeCompatible(ref Left, ref Right);

			if (Left is IComparable l)
				Assert.IsTrue(l.CompareTo(Right) <= 0);
			else if (Right is IComparable r)
				Assert.IsTrue(r.CompareTo(Left) >= 0);
			else
				Assert.Fail("Values not comparable.");
		}

		public static void GreaterOrEqual(object Left, object Right)
		{
			MakeCompatible(ref Left, ref Right);

			if (Left is IComparable l)
				Assert.IsTrue(l.CompareTo(Right) >= 0);
			else if (Right is IComparable r)
				Assert.IsTrue(r.CompareTo(Left) <= 0);
			else
				Assert.Fail("Values not comparable.");
		}
	}
}
