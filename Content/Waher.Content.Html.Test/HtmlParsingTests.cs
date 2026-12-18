using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Html.Elements;
using Waher.Content.Xml;
using Waher.Runtime.Collections;
using Waher.Runtime.Console;
using Waher.Runtime.Inventory;

namespace Waher.Content.Html.Test
{
	[TestClass]
	public class HtmlParsingTests
	{
		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			Types.Initialize(typeof(InternetContent).Assembly,
				typeof(HtmlDocument).Assembly);
		}

		private static async Task LoadAndParse(string Url)
		{
			using HttpClient Client = new();
			Client.Timeout = TimeSpan.FromMilliseconds(30000);
			Client.DefaultRequestVersion = HttpVersion.Version20;
			Client.DefaultRequestHeaders.ExpectContinue = false;
			Client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/146.0.0.0 Safari/537.36 Edg/146.0.0.0");
			//Client.DefaultRequestHeaders.Add("Referer", "https://www.science.org/");
			Client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
			//Client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br, zstd");
			Client.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.5");
			Client.DefaultRequestHeaders.Add("Cache-Control", "no-cache");
			//Client.DefaultRequestHeaders.Add("Pragma", "no-cache");
			//Client.DefaultRequestHeaders.Add("Priority", "u=0,i");
			Client.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Chromium\";v=\"146\", \"Not-A.Brand\";v=\"24\", \"Microsoft Edge\";v=\"146\"");
			Client.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
			Client.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
			Client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
			Client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
			Client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "none");
			Client.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");
			Client.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");
			//Client.DefaultRequestHeaders.Add("Connection", "keep-alive");

			HttpResponseMessage Response = await Client.GetAsync(Url);
			if (!Response.IsSuccessStatusCode)
			{
				ContentResponse Temp = await Getters.WebGetter.ProcessResponse(Response, new Uri(Url));
				Temp.AssertOk();
			}

			byte[] Data = await Response.Content.ReadAsByteArrayAsync();
			string ContentType = Response.Content.Headers.ContentType.ToString();

			ContentResponse Content = await InternetContent.DecodeAsync(ContentType, Data, new Uri(Url));
			Content.AssertOk();

			HtmlDocument Doc = Content.Decoded as HtmlDocument;
			Assert.IsNotNull(Doc);

			Assert.IsNotNull(Doc.Root, "No document root");
			Assert.IsNotNull(Doc.Html, "No HTML tag");
			Assert.IsNotNull(Doc.Head, "No HEAD tag");
			Assert.IsNotNull(Doc.Body, "No BODY tag");
			Assert.IsNotNull(Doc.Title, "No title");

			ChunkedList<HtmlNode> Todo =
			[
				Doc.Root
			];

			string s;
			HtmlNode N;
			int i = 0;
			int Last = -1;

			while (i < Todo.Count)
			{
				N = Todo[i++];

				if (Last >= 0)
					s = "\r\n\r\n" + Doc.HtmlText[(Last + 1)..];
				else
					s = string.Empty;

				Assert.IsTrue(N.StartPosition > Last, "Start position not set properly. Start=" + N.StartPosition.ToString() + ", Last=" + Last.ToString() + s);
				Assert.IsTrue(N.EndPosition >= N.StartPosition, "End position not set.\r\n\r\n" + Doc.HtmlText[N.StartPosition..]);
				Assert.IsTrue(!string.IsNullOrEmpty(N.OuterHtml), "OuterHTML not set properly.\r\n\r\n" + Doc.HtmlText[N.StartPosition..]);

				if (N is HtmlElement E)
				{
					Last = E.EndPositionOfStartTag;

					if (E.HasChildren)
						Todo.InsertRange(i, E.Children);

					Assert.IsTrue(E.InnerHtml is not null, "InnerHTML not set properly.\r\n\r\n" + Doc.HtmlText[N.StartPosition..]);
				}
				else
					Last = N.EndPosition;
			}

			PageMetaData MetaData = Doc.GetMetaData();

			if (Doc.Meta is not null)
			{
				foreach (Meta Meta in Doc.Meta)
					ConsoleOut.WriteLine(Meta.OuterHtml);
			}

			XmlWriterSettings Settings = XML.WriterSettings(true, true);
			using XmlWriter Output = XmlWriter.Create(ConsoleOut.Writer, Settings);

			Doc.Export(Output);
			Output.Flush();
		}

		[TestMethod]
		public async Task HtmlParseTest_01_Google()
		{
			await LoadAndParse("http://google.com/");
		}

		[TestMethod]
		public async Task HtmlParseTest_02_Trocadero()
		{
			await LoadAndParse("http://www.kristianstadsbladet.se/tt-ekonomi/folkstorm-nar-trocadero-forsvinner/");
		}

		[TestMethod]
		public async Task HtmlParseTest_03_TheGuardian()
		{
			await LoadAndParse("https://www.theguardian.com/technology/2018/mar/04/has-dopamine-got-us-hooked-on-tech-facebook-apps-addiction");
		}

		[TestMethod]
		public async Task HtmlParseTest_04_Cnbc()
		{
			await LoadAndParse("https://www.cnbc.com/2021/09/10/epic-games-v-apple-judge-reaches-decision-.html");
		}

		[TestMethod]
		public async Task HtmlParseTest_05_Amgreatness()
		{
			await LoadAndParse("https://amgreatness.com/2021/09/24/over-3000-doctors-and-scientists-sign-declaration-accusing-covid-policy-makers-of-crimes-against-humanity/");
		}

		[TestMethod]
		[Ignore("Blocked by host.")]
		public async Task HtmlParseTest_06_Science()
		{
			await LoadAndParse("https://www.science.org/content/article/astronomers-searching-planet-nine-find-possible-hints-different-planet");
		}

		[TestMethod]
		[Ignore("Blocked by host.")]
		public async Task HtmlParseTest_07_Telegraph()
		{
			await LoadAndParse("https://www.telegraph.co.uk/world-news/2026/04/04/german-men-must-apply-army-booking-holidays-conscription/");
		}

	}
}
