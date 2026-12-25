using System;
using System.Globalization;

namespace Waher.Networking.XMPP.DataForms.DataTypes
{
	/// <summary>
	/// Time Data Type (xs:time)
	/// </summary>
	public class TimeDataType : DataType
	{
		/// <summary>
		/// Public instance of data type.
		/// </summary>
		public static readonly TimeDataType Instance = new TimeDataType();

		/// <summary>
		/// Time Data Type (xs:time)
		/// </summary>
		public TimeDataType()
			: this("xs:time")
		{
		}

		/// <summary>
		/// Time Data Type (xs:time)
		/// </summary>
		/// <param name="DataType">Data Type</param>
		public TimeDataType(string DataType)
			: base(DataType)
		{
		}

		/// <summary>
		/// Parses a string.
		/// </summary>
		/// <param name="Value">String value.</param>
		/// <returns>Parsed value, if possible, null otherwise.</returns>
		public override object Parse(string Value)
		{
			TimeSpan? TS = ParseTime(Value);

			if (TS.HasValue)
				return TS.Value;
			else
				return null;
		}

		internal static TimeSpan? ParseTime(string Value)
		{
			// TimeSpan.TryParse interprets a number without colons, and hours above 23, as days. Here, the number is an hour, and days
			// have to be written as such, as in 1.12:30:00.

			if (int.TryParse(Value, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out int Hour))
				Value = Hour + ":00";

			if (TimeSpan.TryParse(Value, out TimeSpan TS) &&
				(TS.Days == 0 || Value.IndexOf('.') >= 0 || Value.Split(':').Length > 3))
			{
				return TS;
			}
			else
				return null;
		}
	}
}
