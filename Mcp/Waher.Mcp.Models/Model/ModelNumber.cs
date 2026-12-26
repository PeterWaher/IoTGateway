using System;
using System.Globalization;
using System.Numerics;
using Waher.Content;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Converts numbers between the types used by clients, script and JSON.
	/// </summary>
	internal static class ModelNumber
	{
		private const int MaxDigits = 100;

		/// <summary>
		/// Tries to get an integer, without losing digits.
		/// </summary>
		/// <param name="Value">Number, or string representation of a number.</param>
		/// <param name="Integer">Integer</param>
		/// <returns>If the value is an integer.</returns>
		public static bool TryGetInteger(object Value, out BigInteger Integer)
		{
			switch (Type.GetTypeCode(Value.GetType()))
			{
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
					Integer = Convert.ToInt64(Value);
					return true;

				case TypeCode.UInt64:
					Integer = Convert.ToUInt64(Value);
					return true;

				case TypeCode.Single:
				case TypeCode.Double:
					double d = Convert.ToDouble(Value);

					if (double.IsNaN(d) || double.IsInfinity(d) || Math.Floor(d) != d)
						break;

					Integer = new BigInteger(d);
					return true;

				case TypeCode.Decimal:
					decimal m = (decimal)Value;

					if (decimal.Floor(m) != m)
						break;

					Integer = new BigInteger(m);
					return true;

				case TypeCode.String:
					string s = ((string)Value).Trim();

					if (s.Length > MaxDigits)
						break;

					return BigInteger.TryParse(s, NumberStyles.AllowLeadingSign,
						CultureInfo.InvariantCulture, out Integer);

				default:
					if (!(Value is BigInteger i))
						break;

					Integer = i;
					return true;
			}

			Integer = BigInteger.Zero;
			return false;
		}

		/// <summary>
		/// Tries to get a floating-point number.
		/// </summary>
		/// <param name="Value">Number, or string representation of a number.</param>
		/// <param name="Number">Floating-point number</param>
		/// <returns>If the value is a (finite) number.</returns>
		public static bool TryGetDouble(object Value, out double Number)
		{
			if (Value is string s)
			{
				if (!CommonTypes.TryParse(s.Trim(), out Number))
					return false;
			}
			else if (Value is BigInteger i)
				Number = (double)i;
			else
			{
				switch (Type.GetTypeCode(Value.GetType()))
				{
					case TypeCode.SByte:
					case TypeCode.Byte:
					case TypeCode.Int16:
					case TypeCode.UInt16:
					case TypeCode.Int32:
					case TypeCode.UInt32:
					case TypeCode.Int64:
					case TypeCode.UInt64:
					case TypeCode.Single:
					case TypeCode.Double:
					case TypeCode.Decimal:
						Number = Convert.ToDouble(Value);
						break;

					default:
						Number = double.NaN;
						return false;
				}
			}

			return !double.IsNaN(Number) && !double.IsInfinity(Number);
		}

		/// <summary>
		/// Converts an integer to a number that can be encoded as JSON.
		/// </summary>
		/// <param name="Value">Integer</param>
		/// <returns>Number</returns>
		public static object ToJson(BigInteger Value)
		{
			if (Value >= long.MinValue && Value <= long.MaxValue)
				return (long)Value;
			else if (Value >= new BigInteger(decimal.MinValue) && Value <= new BigInteger(decimal.MaxValue))
				return (decimal)Value;
			else
				return (double)Value;
		}
	}
}
