using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Content.Binary;
using Waher.Content.Xml;
using Waher.Content.Xml.TypeConversion;
using Waher.Runtime.IO;
using Waher.Script.Abstraction.Elements;

namespace Waher.Content.Test
{
	[TestClass]
	public class XmlTests
	{
		private static Task<string> Load(string FileName)
		{
			return Files.ReadAllTextAsync("Data\\" + FileName);
		}

		[TestMethod]
		public async Task Test_01_OfflineMessage()
		{
			string Xml = await Load("Offline.xml");
			Assert.IsTrue(XML.IsValidXml(Xml, true, true, true, true, false, false));
		}

		[TestMethod]
		public void Test_02_DateTimeOffset()
		{
			Assert.IsTrue(XML.TryParse("2023-03-26T16:21:06.462-03:00", out DateTimeOffset DTO));
			Assert.AreEqual(2023, DTO.Year);
			Assert.AreEqual(3, DTO.Month);
			Assert.AreEqual(26, DTO.Day);
			Assert.AreEqual(16, DTO.Hour);
			Assert.AreEqual(21, DTO.Minute);
			Assert.AreEqual(6, DTO.Second);
			Assert.AreEqual(462, DTO.Millisecond);
			Assert.AreEqual(-3, DTO.Offset.Hours);
			Assert.AreEqual(0, DTO.Offset.Minutes);
		}

		[TestMethod]
		[DataRow("This is a &lt;Test&gt;.", "This is a <Test>.")]
		[DataRow("This is a &apos;Test&apos;.", "This is a 'Test'.")]
		[DataRow("This is a &quot;Test&quot;.", "This is a \"Test\".")]
		[DataRow("This is a &amp;Test&amp;.", "This is a &Test&.")]
		[DataRow("It&apos;s a &quot;Test&quot; of &lt;multiple&gt; entities &amp; such.", "It's a \"Test\" of <multiple> entities & such.")]
		public void Test_03_DecodeString(string Encoded, string Decoded)
		{
			string s = XML.DecodeString(Encoded);
			Assert.AreEqual(Decoded, s);
		}

		[TestMethod]
		[DataRow("IllegalCharacters.xml")]
		[DataRow("IllegalCharacters2.xml")]
		public async Task Test_04_RepairXml(string FileName)
		{
			string Xml = await Load(FileName);
			Assert.Throws<XmlException>(() => XML.ParseXml(Xml));

			string RepairedXml = XML.RepairXml(Xml);
			XmlDocument Doc = XML.ParseXml(RepairedXml);
			Console.Out.WriteLine(Doc.OuterXml);
		}

		[TestMethod]
		[DataRow("2026-12-24T12:30:00Z", 12, 0)]
		[DataRow("2026-12-24T12:30:00+02:00", 10, 2)]
		[DataRow("2026-12-24T12:30:00-03:00", 15, -3)]
		[DataRow("2026-12-24T12:30:00+0200", 10, 2)]
		[DataRow("2026-12-24T12:30:00-03", 15, -3)]
		public void Test_05_TimeZones(string Text, int UtcHour, int OffsetHours)
		{
			DateTime Expected = new(2026, 12, 24, UtcHour, 30, 0, DateTimeKind.Utc);

			Assert.IsTrue(XML.TryParse(Text, out DateTime TP));
			Assert.AreEqual(Expected, TP);
			Assert.AreEqual(DateTimeKind.Utc, TP.Kind);

			Assert.IsTrue(XML.TryParse(Text, out DateTimeOffset TPO));
			Assert.AreEqual(Expected, TPO.UtcDateTime);
			Assert.AreEqual(TimeSpan.FromHours(OffsetHours), TPO.Offset);
		}

		[TestMethod]
		[DataRow("2026-12-24T12:30:00+15:00")]
		[DataRow("2026-12-24T12:30:00+2000")]
		[DataRow("2026-12-24T12:30:00+0260")]
		[DataRow("2026-12-24T12:30:00+x")]
		public void Test_06_InvalidTimeZones(string Text)
		{
			Assert.IsFalse(XML.TryParse(Text, out DateTime _));
			Assert.IsFalse(XML.TryParse(Text, out DateTimeOffset _));
		}

		[TestMethod]
		[DataRow("2026-12-24T12:30:00+02:00", 10)]
		[DataRow("2026-12-24 12:30:00Z", 12)]
		[DataRow("2026-12-24 12:30:00 +02:00", 10)]
		[DataRow("Thu, 24 Dec 2026 12:30:00 GMT", 12)]
		[DataRow("Thu, 24 Dec 2026 12:30:00 +0200", 10)]
		public void Test_07_StringToDateTime(string Text, int UtcHour)
		{
			DateTime Expected = new(2026, 12, 24, UtcHour, 30, 0, DateTimeKind.Utc);
			StringToDateTime Converter = new();

			Assert.IsTrue(Converter.TryConvert(Text, out object Value));
			Assert.IsTrue(Converter.TryConvertToElement(Text, out IElement Element));

			foreach (object Result in new object[] { Value, Element.AssociatedObjectValue })
			{
				DateTime TP = Assert.IsInstanceOfType<DateTime>(Result);

				Assert.AreEqual(Expected, TP);
				Assert.AreEqual(DateTimeKind.Utc, TP.Kind);
			}
		}

		[TestMethod]
		[DataRow("2026-12-24T", "2026-12-24 00:00:00.0000000")]
		[DataRow("2026-12-24T9", "2026-12-24 09:00:00.0000000")]
		[DataRow("2026-12-24T09", "2026-12-24 09:00:00.0000000")]
		[DataRow("2026-12-24T9:30", "2026-12-24 09:30:00.0000000")]
		[DataRow("2026-12-24T23:59:59.9999999", "2026-12-24 23:59:59.9999999")]
		[DataRow("2026-12-24T12:30:45,5", "2026-12-24 12:30:45.5000000")]
		[DataRow("2026-12-24T12:30:45.123456789", "2026-12-24 12:30:45.1234568")]
		[DataRow("2026-12-24T24", "2026-12-25 00:00:00.0000000")]
		[DataRow("2026-12-24T24:00:00.000", "2026-12-25 00:00:00.0000000")]
		[DataRow("2026-12-31T24:00", "2027-01-01 00:00:00.0000000")]
		public void Test_08_Times(string Text, string ExpectedTime)
		{
			DateTime Expected = DateTime.ParseExact(ExpectedTime, "yyyy-MM-dd HH:mm:ss.fffffff", CultureInfo.InvariantCulture);

			Assert.IsTrue(XML.TryParse(Text, out DateTime TP));
			Assert.AreEqual(Expected, TP);
			Assert.AreEqual(DateTimeKind.Unspecified, TP.Kind);

			Assert.IsTrue(XML.TryParse(Text + "Z", out TP));
			Assert.AreEqual(Expected, TP);
			Assert.AreEqual(DateTimeKind.Utc, TP.Kind);

			Assert.IsTrue(XML.TryParse(Text + "-03:00", out DateTimeOffset TPO));
			Assert.AreEqual(Expected, TPO.DateTime);
			Assert.AreEqual(TimeSpan.FromHours(-3), TPO.Offset);
		}

		[TestMethod]
		[DataRow("2026-12-24T24:00:01")]
		[DataRow("2026-12-24T25")]
		[DataRow("2026-12-24T23:60")]
		[DataRow("2026-12-24T12:30:60")]
		[DataRow("2026-12-24T1.02:03")]
		[DataRow("2026-12-24T1:2:3:4")]
		[DataRow("2026-12-24T0930")]
		[DataRow("2026-12-24T12.30")]
		[DataRow("2026-12-24Tx")]
		[DataRow("9999-12-31T24:00:00")]
		public void Test_09_InvalidTimes(string Text)
		{
			foreach (string s in new string[] { Text, Text + "Z", Text + "-03:00" })
			{
				Assert.IsFalse(XML.TryParse(s, out DateTime _), s);
				Assert.IsFalse(XML.TryParse(s, out DateTimeOffset _), s);
			}
		}

		[TestMethod]
		[DataRow("0001-01-01T00:00:00+01:00")]
		[DataRow("9999-12-31T23:59:59-01:00")]
		[DataRow("2026-12-24T12:00:00+15:00")]
		public void Test_10_OutOfRange(string Text)
		{
			Assert.IsFalse(XML.TryParse(Text, out DateTime _));
			Assert.IsFalse(XML.TryParse(Text, out DateTimeOffset _));
		}

		[TestMethod]
		public void Test_11_OffsetWithSeconds()
		{
			Assert.IsTrue(XML.TryParse("2026-12-24T12:00:00+01:00:30", out DateTime TP));
			Assert.AreEqual(new DateTime(2026, 12, 24, 10, 59, 30, DateTimeKind.Utc), TP);

			// DateTimeOffset only supports whole minutes.
			Assert.IsFalse(XML.TryParse("2026-12-24T12:00:00+01:00:30", out DateTimeOffset _));
		}
	}
}
