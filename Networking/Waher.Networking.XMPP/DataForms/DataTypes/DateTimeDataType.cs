using System;

namespace Waher.Networking.XMPP.DataForms.DataTypes
{
	/// <summary>
	/// DateTime Data Type (xs:dateTime)
	/// </summary>
	public class DateTimeDataType : DataType
	{
		/// <summary>
		/// Public instance of data type.
		/// </summary>
		public static readonly DateTimeDataType Instance = new DateTimeDataType();

		/// <summary>
		/// DateTime Data Type (xs:dateTime)
		/// </summary>
		public DateTimeDataType()
			: this("xs:dateTime")
		{
		}

		/// <summary>
		/// DateTime Data Type (xs:dateTime)
		/// </summary>
		/// <param name="DataType">Data Type</param>
		public DateTimeDataType(string DataType)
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
			int i = Value.IndexOf('T');

			if (i == 10)
			{
				DateTime? DT = DateDataType.ParseDate(Value.Substring(0, 10));
				TimeSpan? TS = TimeDataType.ParseTime(Value.Substring(11));

				if (DT.HasValue && TS.HasValue && TS.Value >= TimeSpan.Zero && TS.Value.Days == 0)
					return DT.Value + TS.Value;
			}

			if (DateTime.TryParse(Value, out DateTime DT2))
				return DT2;
			else
				return null;
		}
	}
}
