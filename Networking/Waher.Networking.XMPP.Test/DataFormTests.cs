using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Threading.Tasks;
using Waher.Networking.XMPP.DataForms;
using Waher.Networking.XMPP.DataForms.DataTypes;
using Waher.Networking.XMPP.DataForms.FieldTypes;
using Waher.Networking.XMPP.DataForms.ValidationMethods;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Values are entered in forms as text. .NET reads numbers without colons, and hours above 23, as days.
	/// </summary>
	[TestClass]
	public class DataFormTests
	{
		[TestMethod]
		[DataRow("9", "09:00:00")]
		[DataRow("09", "09:00:00")]
		[DataRow(" 9 ", "09:00:00")]
		[DataRow("0", "00:00:00")]
		[DataRow("23", "23:00:00")]
		[DataRow("9:30", "09:30:00")]
		[DataRow("09:30:15", "09:30:15")]
		[DataRow("09:30:15.5", "09:30:15.5000000")]
		[DataRow("-3:00", "-03:00:00")]
		[DataRow("9.00:00:00", "9.00:00:00")]
		[DataRow("1.12:30", "1.12:30:00")]
		[DataRow("1:12:30:00", "1.12:30:00")]
		public void Test_01_Time(string Text, string Expected)
		{
			Assert.AreEqual(TimeSpan.ParseExact(Expected, "c", CultureInfo.InvariantCulture), TimeDataType.Instance.Parse(Text));
		}

		[TestMethod]
		[DataRow("24")]
		[DataRow("930")]
		[DataRow("-9")]
		[DataRow("24:00")]
		[DataRow("24:00:00")]
		[DataRow("36:15:00")]
		[DataRow("9.30")]
		[DataRow("x")]
		[DataRow("")]
		[DataRow(null)]
		public void Test_02_NotATime(string Text)
		{
			Assert.IsNull(TimeDataType.Instance.Parse(Text));
		}

		[TestMethod]
		[DataRow("2026-12-24T9", "2026-12-24T09:00:00")]
		[DataRow("2026-12-24T09", "2026-12-24T09:00:00")]
		[DataRow("2026-12-24T23", "2026-12-24T23:00:00")]
		[DataRow("2026-12-24T9:30", "2026-12-24T09:30:00")]
		[DataRow("2026-12-24T09:30:15", "2026-12-24T09:30:15")]
		[DataRow("2026-12-24 09:30:15", "2026-12-24T09:30:15")]
		[DataRow("2026-12-24", "2026-12-24T00:00:00")]
		public void Test_03_DateTime(string Text, string Expected)
		{
			Assert.AreEqual(DateTime.ParseExact(Expected, "s", CultureInfo.InvariantCulture), DateTimeDataType.Instance.Parse(Text));
		}

		[TestMethod]
		public void Test_04_DateTime_WithTimeZone()
		{
			DateTime TP = (DateTime)DateTimeDataType.Instance.Parse("2026-12-24T09:30:15Z");

			Assert.AreEqual(new DateTime(2026, 12, 24, 9, 30, 15, DateTimeKind.Utc), TP.ToUniversalTime());
		}

		[TestMethod]
		[DataRow("2026-12-24T24")]
		[DataRow("2026-12-24T930")]
		[DataRow("2026-12-24T24:00:00")]
		[DataRow("2026-12-24T1.12:30:00")]
		[DataRow("2026-12-24T-3:00")]
		[DataRow("2026-12-24Tx")]
		public void Test_05_NotADateTime(string Text)
		{
			Assert.IsNull(DateTimeDataType.Instance.Parse(Text));
		}

		[TestMethod]
		public async Task Test_06_Range()
		{
			Field Field = new TextSingleField(null, "Time", "Time:", true, null, null, string.Empty, TimeDataType.Instance,
				new RangeValidation("08:00:00", "17:00:00"), string.Empty, false, false, false);

			Assert.AreEqual(TimeSpan.FromHours(9), await Field.SetValue("9"));
			Assert.IsFalse(Field.HasError, Field.Error);

			Assert.AreEqual(TimeSpan.FromHours(18), await Field.SetValue("18"));
			Assert.IsTrue(Field.HasError);

			Assert.IsNull(await Field.SetValue("24"));
			Assert.IsTrue(Field.HasError);
		}
	}
}
