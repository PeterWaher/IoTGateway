using System.Text.RegularExpressions;
using System.Xml;
using Waher.Networking.Sniffers;
using Waher.Networking.Sniffers.Model;

namespace Waher.Networking.Test
{
	/// <summary>
	/// Text received from others can contain control characters. XML does not permit them. If they are not encoded, a text event
	/// containing them can neither be sent to a remote sniffer, nor written to an XML file.
	/// </summary>
	[TestClass]
	public sealed partial class ControlCharacterTests
	{
		[GeneratedRegex(@"^A<([A-Z][A-Z1-4]{1,2}|U\+[0-9A-F]{4})>B$")]
		private static partial Regex Encoded();

		[TestMethod]
		public void Test_01_Encode()
		{
			AssertEncoded(null, null);
			AssertEncoded(string.Empty, string.Empty);
			AssertEncoded("Text", "Text");
			AssertEncoded("\tA\r\nB & <C>", "\tA\r\nB & <C>");
			AssertEncoded("<SOH>", "\u0001");
			AssertEncoded("<NUL>A<EOT><SUB>B<US>C<DEL>", "\0A\u0004\u001aB\u001fC\u007f");
			AssertEncoded("<U+0085>A<U+FFFE>B<U+FFFF>", "\u0085A\ufffeB\uffff");
			AssertEncoded("åäö漢\U0001F600", "åäö漢\U0001F600");
			AssertEncoded("<U+D83D>A<U+DE00><U+D83D>", "\ud83dA\ude00\ud83d");   // Surrogates that do not form pairs.
		}

		private static void AssertEncoded(string? Expected, string? Text)
		{
			Assert.AreEqual(Expected, CommunicationLayer.EncodeControlCharacters(Text));
		}

		[TestMethod]
		public void Test_02_AllCharacters()
		{
			HashSet<string> Different = [];

			for (int i = 0; i <= char.MaxValue; i++)
			{
				char ch = (char)i;
				string Text = "A" + ch + "B";
				string Result = CommunicationLayer.EncodeControlCharacters(Text);

				if (ch == '\t' || ch == '\r' || ch == '\n' || (XmlConvert.IsXmlChar(ch) && !char.IsControl(ch)))
					Assert.AreEqual(Text, Result);
				else
					Assert.MatchesRegex(Encoded(), Result);

				XmlConvert.VerifyXmlChars(Result);  // Throws an exception, if the result cannot be included in XML.
				Assert.IsTrue(Different.Add(Result), Result);
			}
		}

		[TestMethod]
		public async Task Test_03_TextEvents()
		{
			InMemorySniffer Sniffer = new("Test");

			try
			{
				Sniffer.ReceiveText("A\u0001B");
				Sniffer.TransmitText("A\u0001B");
				Sniffer.Information("A\u0001B");
				Sniffer.Warning("A\u0001B");
				Sniffer.Error("A\u0001B");
				Sniffer.Exception("A\u0001B");

				await Sniffer.FlushAsync();

				SnifferEvent[] Events = Sniffer.ToArray();
				Assert.HasCount(6, Events);

				foreach (SnifferEvent Event in Events)
					Assert.AreEqual("A<SOH>B", ((SnifferTextEvent)Event).Text, Event.GetType().Name);
			}
			finally
			{
				await Sniffer.DisposeAsync();
			}
		}
	}
}
