using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Xsl;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Content.Multipart;
using Waher.Content.Xml;
using Waher.Content.Xsl;
using Waher.Content.Xsl.Text;
using Waher.Script;

namespace Waher.Content.Test
{
	/// <summary>
	/// Decoders are recursive, and content is received from others. Without a limit, short content with many nested levels
	/// exhausts the stack, which terminates the process.
	/// </summary>
	[TestClass]
	public class NestingTests
	{
		private const int Many = 50000;

		private static string Nest(string Before, string Inner, string After, int Levels)
		{
			StringBuilder sb = new();

			sb.Insert(0, Before, Levels);
			sb.Append(Inner);
			sb.Insert(sb.Length, After, Levels);

			return sb.ToString();
		}

		private static string Xml(int Levels)
		{
			return Nest("<a>", string.Empty, "</a>", Levels);
		}

		private static XmlDocument Load(string Xml)
		{
			XmlDocument Doc = new();
			Doc.LoadXml(Xml);   // Does not check nesting.
			return Doc;
		}

		private static string Xslt(string Body, string Templates)
		{
			return "<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\">" +
				"<xsl:output method=\"text\"/><xsl:template match=\"/\">" + Body + "</xsl:template>" + Templates + "</xsl:stylesheet>";
		}

		private static async Task<XslCompiledTransform> DecodeXslt(string Xslt)
		{
			ContentResponse Response = await new XsltDecoder().DecodeAsync("application/xslt+xml", Encoding.UTF8.GetBytes(Xslt),
				Encoding.UTF8, [], null, null);
			Response.AssertOk();

			return (XslCompiledTransform)Response.Decoded;
		}

		[TestMethod]
		[DataRow("[", "", "]", 1)]
		[DataRow("{\"a\":", "1", "}", 1)]
		[DataRow("[{\"a\":", "1", "}]", 2)]
		public void Test_01_JSON(string Before, string Inner, string After, int LevelsPerItem)
		{
			int Max = Expression.MaxNestingDepth / LevelsPerItem;

			Assert.IsNotNull(JSON.Parse(Nest(Before, Inner, After, Max)));

			foreach (int Levels in new int[] { Max + 1, Many })
			{
				Exception ex = Assert.ThrowsExactly<Exception>(() => JSON.Parse(Nest(Before, Inner, After, Levels)));
				Assert.Contains("nested too deeply", ex.Message);
			}
		}

		[TestMethod]
		public void Test_02_JSON_MemberNames()
		{
			Exception ex = Assert.ThrowsExactly<Exception>(() => JSON.Parse(new string('{', Many)));
			Assert.Contains("nested too deeply", ex.Message);
		}

		[TestMethod]
		public void Test_03_JSON_NotNested()
		{
			Array A = JSON.Parse("[" + Nest("[[1],{\"a\":[2]}],", "1", string.Empty, 5000) + "]") as Array;

			Assert.IsNotNull(A);
			Assert.AreEqual(5001, A.Length);
		}

		[TestMethod]
		public void Test_04_XML()
		{
			string Max = Xml(Expression.MaxNestingDepth);
			string TooDeep = Xml(Expression.MaxNestingDepth + 1);
			string VeryDeep = Xml(Many);

			Assert.AreEqual(string.Empty, XML.ParseXml(Max, true).InnerText);
			Assert.IsTrue(XML.IsValidXml(Max));

			Assert.ThrowsExactly<XmlNestingDepthException>(() => XML.ParseXml(TooDeep, true));
			Assert.ThrowsExactly<XmlNestingDepthException>(() => XML.ParseXml(TooDeep, false));
			Assert.ThrowsExactly<XmlNestingDepthException>(() => XML.ParseXml(VeryDeep));
			Assert.IsFalse(XML.IsValidXml(TooDeep));
			Assert.IsFalse(XML.IsValidXml(VeryDeep));
		}

		[TestMethod]
		public void Test_05_XML_AllBranches()
		{
			string Branch = Xml(Expression.MaxNestingDepth - 1);
			string Text = Nest("<b>", "x<!-- y -->", "</b>", Expression.MaxNestingDepth - 1);
			string TooDeep = Xml(Expression.MaxNestingDepth);

			XmlDocument Doc = XML.ParseXml("<?xml version='1.0'?>\r\n<!-- z -->\r\n<r c='1'>\r\n" + Branch + Text +
				Nest("<c/>", Branch, string.Empty, 1000) + "</r>", true);
			Assert.AreEqual(1003, Doc.DocumentElement.SelectNodes("*").Count);

			Assert.ThrowsExactly<XmlNestingDepthException>(() => XML.ParseXml("<r>" + TooDeep + "</r>", true));
			Assert.ThrowsExactly<XmlNestingDepthException>(() => XML.ParseXml("<r>" + Branch + Text + TooDeep + "</r>", true));
			Assert.ThrowsExactly<XmlNestingDepthException>(() => XML.ParseXml("<r>" + TooDeep + Branch + "</r>", true));

			XML.AssertNestingDepth(new XmlDocument());  // Empty document
		}

		[TestMethod]
		[DataRow("text/xml")]
		[DataRow("application/atom+xml")]
		public async Task Test_06_XML_Decoder(string ContentType)
		{
			ContentResponse Response = await InternetContent.DecodeAsync(ContentType,
				Encoding.UTF8.GetBytes(Xml(Expression.MaxNestingDepth)), null);

			Response.AssertOk();
			Assert.IsInstanceOfType<XmlDocument>(Response.Decoded);

			await Assert.ThrowsExactlyAsync<XmlNestingDepthException>(() => InternetContent.DecodeAsync(ContentType,
				Encoding.UTF8.GetBytes(Xml(Many)), null));
			await Assert.ThrowsExactlyAsync<XmlNestingDepthException>(() => InternetContent.DecodeAsync(ContentType + "; charset=utf-16",
				Encoding.Unicode.GetBytes(Xml(Many)), null));
		}

		[TestMethod]
		public void Test_07_XML_Normalize()
		{
			string Max = Xml(Expression.MaxNestingDepth);
			string Expected = XML.NormalizeXml(Load(Max).DocumentElement);

			Assert.ThrowsExactly<XmlNestingDepthException>(() => XML.NormalizeXml(Load(Xml(Expression.MaxNestingDepth + 1)).DocumentElement));
			Assert.ThrowsExactly<XmlNestingDepthException>(() => XML.NormalizeXml(Load(Xml(Many)).DocumentElement));

			Assert.AreEqual(Expected, XML.NormalizeXml(Load(Max).DocumentElement));
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public void Test_08_XML_To_JSON(bool Indent)
		{
			string Json = JSON.Encode(Load(Xml(50)).DocumentElement, Indent);
			Assert.IsNotNull(JSON.Parse(Json));

			Assert.ThrowsExactly<XmlNestingDepthException>(() => JSON.Encode(Load(Xml(Expression.MaxNestingDepth + 1)).DocumentElement, Indent));
			Assert.ThrowsExactly<XmlNestingDepthException>(() => JSON.Encode(Load(Xml(Many)).DocumentElement, Indent));
		}

		[TestMethod]
		public async Task Test_09_Multipart()
		{
			StringBuilder sb = new();
			int i;

			for (i = 1; i <= 5000; i++)
			{
				sb.Append("--b" + i.ToString() + "_\r\nContent-Disposition: form-data; name=\"a\"\r\n");
				sb.Append("Content-Type: " + FormDataDecoder.ContentType + "; boundary=\"b" + (i + 1).ToString() + "_\"\r\n\r\n");
			}

			sb.Append('x');

			for (i = 5000; i >= 1; i--)
				sb.Append("\r\n--b" + i.ToString() + "_--\r\n");

			byte[] Data = Encoding.ASCII.GetBytes(sb.ToString());

			for (i = 0; i < 2; i++)     // Levels are counted for each item decoded.
			{
				ContentResponse Response = await InternetContent.DecodeAsync(FormDataDecoder.ContentType + "; boundary=\"b1_\"", Data, null);
				Response.AssertOk();

				object Content = Response.Decoded;
				int Levels = 0;

				while (Content is Dictionary<string, object> Form)
				{
					Assert.IsTrue(Form.TryGetValue("a", out Content));
					Levels++;
				}

				Assert.AreEqual(Expression.MaxNestingDepth, Levels);
			}
		}

		[TestMethod]
		[DataRow("<a>", "</a>")]
		[DataRow("<xsl:if test=\"a\">", "</xsl:if>")]
		public async Task Test_10_XSLT_Nested(string Before, string After)
		{
			await DecodeXslt(Xslt(Nest(Before, "x", After, 50), string.Empty));

			foreach (int Levels in new int[] { Expression.MaxNestingDepth + 1, Many })
			{
				Exception ex = await Assert.ThrowsAsync<Exception>(() => DecodeXslt(Xslt(Nest(Before, "x", After, Levels), string.Empty)));
				Assert.Contains("nested too deeply", ex.Message);
			}
		}

		[TestMethod]
		[DataRow("not(", ")")]
		[DataRow("a[", "]")]
		[DataRow("1+", "")]
		[DataRow("a/b|", "")]
		[DataRow("a and ", "")]
		public async Task Test_11_XSLT_Expressions(string Before, string After)
		{
			await DecodeXslt(Xslt("<xsl:if test=\"" + Nest(Before, "a", After, 20) + "\"/>", string.Empty));

			Exception ex = await Assert.ThrowsAsync<Exception>(() =>
				DecodeXslt(Xslt("<xsl:if test=\"" + Nest(Before, "a", After, Many) + "\"/>", string.Empty)));
			Assert.Contains("too complex", ex.Message);
		}

		[TestMethod]
		public async Task Test_12_XSLT_ManyInstructions()
		{
			StringBuilder sb = new();

			for (int i = 1; i <= 2000; i++)
				sb.Append("<xsl:template name=\"t" + i.ToString() + "\"><xsl:call-template name=\"t" + (i + 1).ToString() + "\"/></xsl:template>");

			sb.Append("<xsl:template name=\"t2001\"/>");

			Exception ex = await Assert.ThrowsAsync<Exception>(() => DecodeXslt(Xslt("<xsl:call-template name=\"t1\"/>", sb.ToString())));
			Assert.Contains("too many instructions", ex.Message);
		}

		[TestMethod]
		public async Task Test_13_XSLT_Transform()
		{
			XslCompiledTransform Transform = await DecodeXslt(Xslt(
				"<xsl:for-each select=\"r/a[@b &gt; 1 and @b &lt; 4]\"><xsl:sort select=\"@b\" order=\"descending\"/>" +
				"<xsl:value-of select=\"concat(@b, '-', .)\"/>;</xsl:for-each>", string.Empty));
			using StringWriter Output = new();

			Transform.Transform(Load("<r><a b='1'>x</a><a b='2'>y</a><a b='3'>z</a><a b='4'>w</a></r>"), null, Output);

			Assert.AreEqual("3-z;2-y;", Output.ToString());
		}

		[TestMethod]
		[DataRow("application/atom+xml", "atom")]
		[DataRow("application/vnd.example.a_b-1+xml", "vnd.example.a_b-1")]
		[DataRow("application/geo+json", "geo")]
		[DataRow("application/vnd.example.a_b-1+json", "vnd.example.a_b-1")]
		[DataRow("application/x/../../a.html+xml", null)]
		[DataRow("application/x/../../a.html+json", null)]
		[DataRow("application/x\\..\\..\\a.html+xml", null)]
		[DataRow("application/x\\..\\..\\a.html+json", null)]
		[DataRow("application/a:b+xml", null)]
		[DataRow("application/a:b+json", null)]
		public void Test_14_FileExtension(string ContentType, string Expected)
		{
			// The extension becomes part of a file name.

			bool Result = InternetContent.TryGetFileExtension(ContentType, out string FileExtension);

			if (Expected is null)
				Assert.IsTrue(!Result || FileExtension.IndexOfAny(['/', '\\', ':']) < 0, FileExtension);
			else
			{
				Assert.IsTrue(Result);
				Assert.AreEqual(Expected, FileExtension);
			}
		}

		[TestMethod]
		public void Test_15_XML_Element()
		{
			XmlElement Root = Load("<r>" + Xml(Expression.MaxNestingDepth) + Xml(Many) + "</r>").DocumentElement;

			Assert.IsTrue(XML.IsNestedTooDeeply(Root));
			Assert.IsFalse(XML.IsNestedTooDeeply((XmlElement)Root.FirstChild));		// Siblings are not included.
			Assert.IsTrue(XML.IsNestedTooDeeply((XmlElement)Root.LastChild));

			Root.RemoveChild(Root.LastChild);
			Assert.IsTrue(XML.IsNestedTooDeeply(Root));		// The element itself is the first level.
			Assert.IsFalse(XML.IsNestedTooDeeply(Load("<r>" + Xml(Expression.MaxNestingDepth - 1) + "</r>").DocumentElement));
		}

		[TestMethod]
		public void Test_16_XML_Validate()
		{
			using StringReader Reader = new("<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:element name='a'><xs:complexType>" +
				"<xs:sequence><xs:element ref='a' minOccurs='0'/></xs:sequence></xs:complexType></xs:element></xs:schema>");
			XmlSchema Schema = XmlSchema.Read(Reader, null);

			XSL.Validate(string.Empty, Load(Xml(Expression.MaxNestingDepth)), "a", string.Empty, Schema);
			Assert.ThrowsExactly<XmlSchemaValidationException>(() => XSL.Validate(string.Empty, Load("<a><b/></a>"), Schema));

			foreach (int Levels in new int[] { Expression.MaxNestingDepth + 1, Many })
			{
				Assert.ThrowsExactly<XmlNestingDepthException>(() => XSL.Validate(string.Empty, Load(Xml(Levels)), Schema));
				Assert.ThrowsExactly<XmlNestingDepthException>(() => XSL.Validate(string.Empty, Load(Xml(Levels)), "a", string.Empty, Schema));
			}
		}

		/// <summary>
		/// Objects created by script can be nested to any depth, and contain themselves.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public void Test_17_JSON_Encode(bool Indent)
		{
			object Nested = 1;

			for (int i = 0; i < Expression.MaxNestingDepth; i++)
				Nested = new Dictionary<string, object>() { { "a", Nested } };

			Assert.IsNotNull(JSON.Parse(JSON.Encode(Nested, Indent)));

			for (int i = 0; i < Many; i++)
				Nested = new object[] { Nested };

			Dictionary<string, object> Object = new() { { "a", 1 } };
			Object["b"] = Object;

			Assert.ThrowsExactly<InsufficientExecutionStackException>(() => JSON.Encode(Nested, Indent));
			Assert.ThrowsExactly<InsufficientExecutionStackException>(() => JSON.Encode(Object, Indent));
		}

		[TestMethod]
		public void Test_18_JSON_Indentation()
		{
			foreach (int NrTabs in new int[] { 0, 1, 5000, 99, 100, 101, 2 })
			{
				StringBuilder sb = new();
				JSON.Indent(sb, NrTabs);

				Assert.AreEqual(new string('\t', NrTabs), sb.ToString());
				Assert.AreEqual(new string('\t', NrTabs), JSON.IndentString(NrTabs));
			}
		}
	}
}
