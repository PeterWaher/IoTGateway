using System;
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
	}
}
