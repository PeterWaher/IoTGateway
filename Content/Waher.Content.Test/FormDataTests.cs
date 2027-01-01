using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Multipart;

namespace Waher.Content.Test
{
	/// <summary>
	/// Names and text fields in forms use the encoding of the form. Browsers do not specify it in each part.
	/// </summary>
	[TestClass]
	public class FormDataTests
	{
		private const string Boundary = "----WebKitFormBoundary7MA4YWxkTrZu0gW";
		private const string Text = "Räksmörgås";

		private static byte[] Encode(Encoding Encoding, string Headers, string Value)
		{
			return Encoding.GetBytes("--" + Boundary + "\r\n" + Headers + "\r\n\r\n" + Value + "\r\n--" + Boundary + "--\r\n");
		}

		private static async Task<Dictionary<string, object>> Decode(string Parameters, byte[] Data)
		{
			ContentResponse Response = await InternetContent.DecodeAsync(FormDataDecoder.ContentType + "; boundary=" + Boundary + Parameters, Data, null);
			Response.AssertOk();

			return (Dictionary<string, object>)Response.Decoded;
		}

		[TestMethod]
		[DataRow("", "utf-8")]
		[DataRow("; charset=utf-8", "utf-8")]
		[DataRow("; charset=iso-8859-1", "iso-8859-1")]
		public async Task Test_01_Field(string Parameters, string EncodingName)
		{
			Encoding Encoding = Encoding.GetEncoding(EncodingName);
			Dictionary<string, object> Form = await Decode(Parameters,
				Encode(Encoding, "Content-Disposition: form-data; name=\"" + Text + "\"", Text + "\r\n" + Text));

			Assert.AreEqual(Text + "\r\n" + Text, Form[Text]);
			CollectionAssert.AreEqual(Encoding.GetBytes(Text + "\r\n" + Text), (byte[])Form[Text + "_Binary"]);
		}

		/// <summary>
		/// Used if the decoder is called with an encoding, as is done for forms posted to a web server.
		/// </summary>
		[TestMethod]
		[DataRow("utf-8")]
		[DataRow("iso-8859-1")]
		public async Task Test_02_Field_Encoding_Provided(string EncodingName)
		{
			Encoding Encoding = Encoding.GetEncoding(EncodingName);
			ContentResponse Response = await InternetContent.DecodeAsync(FormDataDecoder.ContentType,
				Encode(Encoding, "Content-Disposition: form-data; name=\"Text\"", Text), Encoding,
				[new KeyValuePair<string, string>("boundary", Boundary)], null);

			Response.AssertOk();
			Assert.AreEqual(Text, ((Dictionary<string, object>)Response.Decoded)["Text"]);
		}

		[TestMethod]
		[DataRow("", "iso-8859-1")]
		[DataRow("; charset=iso-8859-1", "utf-8")]
		public async Task Test_03_Field_With_Its_Own_Encoding(string Parameters, string EncodingName)
		{
			Dictionary<string, object> Form = await Decode(Parameters, Encode(Encoding.GetEncoding(EncodingName),
				"Content-Disposition: form-data; name=\"Text\"\r\nContent-Type: text/plain; charset=" + EncodingName, Text));

			Assert.AreEqual(Text, Form["Text"]);
		}

		[TestMethod]
		[DataRow("text/plain")]
		[DataRow("application/octet-stream")]
		public async Task Test_04_File(string ContentType)
		{
			Dictionary<string, object> Form = await Decode(string.Empty, Encode(Encoding.UTF8,
				"Content-Disposition: form-data; name=\"File\"; filename=\"" + Text + ".txt\"\r\nContent-Type: " + ContentType, Text));

			Assert.AreEqual(Text + ".txt", Form["File_FileName"]);
			Assert.AreEqual(ContentType, Form["File_ContentType"]);
			CollectionAssert.AreEqual(Encoding.UTF8.GetBytes(Text), (byte[])Form["File_Binary"]);
		}

		/// <summary>
		/// Other types of content can specify the encoding themselves.
		/// </summary>
		[TestMethod]
		public async Task Test_05_Xml()
		{
			Dictionary<string, object> Form = await Decode(string.Empty, Encode(Encoding.GetEncoding("iso-8859-1"),
				"Content-Disposition: form-data; name=\"Xml\"\r\nContent-Type: text/xml",
				"<?xml version=\"1.0\" encoding=\"iso-8859-1\"?><a>" + Text + "</a>"));

			Assert.AreEqual(Text, ((XmlDocument)Form["Xml"]).DocumentElement.InnerText);
		}

		/// <summary>
		/// The same method decodes the parts of mail messages, where UTF-8 is not the default encoding.
		/// </summary>
		[TestMethod]
		public async Task Test_06_Mail()
		{
			ContentResponse Response = await InternetContent.DecodeAsync(MixedCodec.ContentType + "; boundary=" + Boundary,
				Encode(Encoding.GetEncoding("iso-8859-1"), "Content-Type: text/plain", Text), null);

			Response.AssertOk();
			Assert.AreEqual(Text, ((MixedContent)Response.Decoded).Content[0].Decoded);
		}
	}
}
