using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Waher.Content.Markdown.Web;
using Waher.Networking.HTTP;
using Waher.Runtime.Console;
using Waher.Script;
using Waher.Security;

namespace Waher.Content.Markdown.Test
{
	/// <summary>
	/// Tests access to Markdown pages on a web server. The header of a page can require a user, with certain privileges.
	/// Until access has been authorized, the contents of the page must not be returned, and script in the contents must not
	/// be executed. Script in the header is executed first, as it can be needed to authorize access. Authorizing access must
	/// not affect how pages are shown.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class MarkdownAuthorizationTests
	{
		private const int port = 8093;
		private const string url = "http://localhost:8093";
		private const string contents = "Contents of the page.";
		private const string execute = "Waher.Content.Markdown.Test.MarkdownAuthorizationTests.Execute";
		private const string bodyScript = "{{" + execute + "(\"BodyScript\")}}";
		private const string userRequired = "UserVariable: User\r\nLogin: /Login.md\r\n";
		private const string privilegeRequired = userRequired + "Privilege: Pages.Test\r\n";

		private static readonly List<string> executed = [];

		private HttpServer server;
		private HttpClient client;
		private string folder;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			HttpFolderResource.ProtectContentType(MarkdownCodec.ContentType);
		}

		[TestInitialize]
		public void TestInitialize()
		{
			this.folder = Path.Combine(Path.GetTempPath(), "MarkdownAuthorizationTests " + Guid.NewGuid().ToString());
			this.CreateFile("Login.md", "Title: Login\r\n\r\nLog in here.");

			MarkdownToHtmlConverter.RootFolder = this.folder;

			this.server = new HttpServer(port);
			this.server.Register(new HttpFolderResource(string.Empty, this.folder, false, false, true, true));
			this.server.Register(new HttpFolderResource("/NoSessions", this.folder, false, false, true, false));
			this.server.Register("/SignIn", SignIn, true, false, true);

			this.client = new HttpClient(new HttpClientHandler()
			{
				AllowAutoRedirect = false
			});

			ClearExecuted();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.client?.Dispose();
			this.client = null;

			if (this.server is not null)
			{
				await this.server.DisposeAsync();
				this.server = null;
			}

			MarkdownToHtmlConverter.RootFolder = string.Empty;
			Directory.Delete(this.folder, true);
		}

		[TestMethod]
		[DataRow("GET", bodyScript)]
		[DataRow("GET", "{" + execute + "(\"BodyScript\")}")]
		[DataRow("GET", "{{SeeOther(" + execute + "(\"/Other.md\"))}}")]
		[DataRow("HEAD", bodyScript)]
		[DataRow("POST", "{{" + execute + "(Posted.UserName)}}")]
		[DataRow("POST", "{" + execute + "(Posted.UserName)}")]
		[DataRow("POST", "{{if exists(Posted) then SeeOther(" + execute + "(\"/Other.md\"))}}")]
		public async Task Test_01_NotLoggedIn(string Method, string Body)
		{
			this.CreatePage("Page.md", privilegeRequired, Body);

			using HttpResponseMessage Response = await this.Send(Method, "/Page.md?UserId=x&Add=true");

			await AssertLoginPage(Response, "/Page.md?UserId=x&Add=true");
			AssertExecuted();
		}

		[TestMethod]
		[DataRow("GET")]
		[DataRow("HEAD")]
		[DataRow("POST")]
		public async Task Test_02_NotLoggedIn_NoLoginPage(string Method)
		{
			this.CreatePage("Page.md", "UserVariable: User\r\n", bodyScript);

			using HttpResponseMessage Response = await this.Send(Method, "/Page.md");

			await AssertForbidden(Response);
			AssertExecuted();
		}

		[TestMethod]
		[DataRow("GET", "", privilegeRequired)]
		[DataRow("GET", "Pages.Other", privilegeRequired)]
		[DataRow("HEAD", "Pages.Other", privilegeRequired)]
		[DataRow("POST", "Pages.Other", privilegeRequired)]
		[DataRow("GET", "Pages.Test", privilegeRequired + "Privilege: Pages.Other\r\n")]
		[DataRow("GET", "Pages.Other", privilegeRequired + "Privilege: Pages.Other\r\n")]
		public async Task Test_03_PrivilegeMissing(string Method, string Privilege, string Header)
		{
			this.CreatePage("Page.md", Header, bodyScript);
			await this.SignIn(Privilege);

			using HttpResponseMessage Response = await this.Send(Method, "/Page.md");

			await AssertForbidden(Response);
			AssertExecuted();
		}

		[TestMethod]
		[DataRow("GET", bodyScript, "BodyScript")]
		[DataRow("GET", "{" + execute + "(\"BodyScript\")}", "BodyScript")]
		[DataRow("POST", "{{" + execute + "(Posted.UserName)}}", "PostedName")]
		[DataRow("POST", "{" + execute + "(Posted.UserName)}", "PostedName")]
		public async Task Test_04_Authorized(string Method, string Body, string Expected)
		{
			this.CreatePage("Page.md", privilegeRequired, Body);
			await this.SignIn("Pages.Test");

			using HttpResponseMessage Response = await this.Send(Method, "/Page.md");

			await AssertPage(Response, contents, Expected);
			AssertExecuted(Expected);
		}

		[TestMethod]
		public async Task Test_05_Authorized_Redirection()
		{
			this.CreatePage("Page.md", privilegeRequired, "{{if exists(Posted) then SeeOther(" + execute + "(\"/Other.md\"))}}");
			await this.SignIn("Pages.Test");

			using HttpResponseMessage Response = await this.Send("POST", "/Page.md");

			Assert.AreEqual(HttpStatusCode.SeeOther, Response.StatusCode);
			Assert.AreEqual("/Other.md", Response.Headers.Location?.OriginalString);
			AssertExecuted("/Other.md");
		}

		[TestMethod]
		[DataRow(userRequired + "\r\n")]
		[DataRow("UserVariable: User\nLogin: /Login.md\n\n")]
		[DataRow("uservariable : User\r\nLOGIN : /Login.md\r\n \t\r\n")]
		[DataRow("Description: First row,\r\n\tsecond row.\r\n" + userRequired + "\r\n")]
		[DataRow(userRequired + "Description: First row,\r\n\tsecond row.\r\n\r\n")]
		[DataRow("Title: {{A:=1;\r\nA+1}}\r\n" + userRequired + "\r\n")]
		[DataRow("Title: {{A:=1;\r\n\r\nA+1}}\r\n" + userRequired + "\r\n")]
		[DataRow("\r\n\r\n" + userRequired + "\r\n")]
		[DataRow("Title: {{Error(\"Message\")}}\r\n" + userRequired + "\r\n")]
		[DataRow("Title: {{\"First row.\\r\\n\\r\\nSecond row.\"}}\r\n" + userRequired + "\r\n")]
		[DataRow("{{A:=1;null}}\r\n" + userRequired + "\r\n")]
		[DataRow("{{A:=1;null}}\r\n\r\n" + userRequired + "\r\n")]
		public async Task Test_06_FormsOfHeaders(string Header)
		{
			// All forms of headers, accepted when the page is shown, must be accepted when access is authorized. Script in a
			// header should not contain empty rows. If it does, the page must still be protected.

			this.CreateFile("Page.md", Header + contents + "\r\n\r\n" + bodyScript);

			using HttpResponseMessage Response = await this.Send("GET", "/Page.md");

			await AssertLoginPage(Response, "/Page.md");
			AssertExecuted();
		}

		[TestMethod]
		public async Task Test_07_OnlyHeader()
		{
			this.CreatePage("Master.md", "Title: Master\r\n", bodyScript + "\r\n\r\n[%Details]");
			this.CreateFile("Page.md", "Master: /Master.md\r\n" + userRequired);

			using HttpResponseMessage Response = await this.Send("GET", "/Page.md");

			await AssertLoginPage(Response, "/Page.md");
			AssertExecuted();
		}

		[TestMethod]
		[DataRow("application/xhtml+xml")]
		[DataRow("application/xaml+xml")]
		[DataRow("application/xamarin+xml")]
		[DataRow("application/javascript")]
		[DataRow("application/iotsc+xml")]
		[DataRow("application/x-tex")]
		[DataRow("text/plain")]
		[DataRow("*/*")]
		[DataRow(null)]
		public async Task Test_08_OtherFormats(string Accept)
		{
			this.CreatePage("Page.md", privilegeRequired, bodyScript);

			using HttpResponseMessage Response = await this.Send("GET", "/Page.md", Accept);

			await AssertLoginPage(Response, "/Page.md");
			AssertExecuted();
		}

		[TestMethod]
		public async Task Test_09_ScriptInHeader()
		{
			this.CreatePage("Page.md",
				"Title: {{" + execute + "(\"PageTitle\")}}\r\n" +
				"UserVariable: {{" + execute + "(\"User\")}}\r\n" +
				"Login: {{" + execute + "(\"/Login.md\")}}\r\n" +
				"Privilege: {{" + execute + "(\"Pages.Test\")}}\r\n", bodyScript);

			using (HttpResponseMessage Response = await this.Send("GET", "/Page.md"))
			{
				await AssertLoginPage(Response, "/Page.md");
				AssertNotExecuted("BodyScript");
			}

			ClearExecuted();
			await this.SignIn("Pages.Other");

			using (HttpResponseMessage Response = await this.Send("GET", "/Page.md"))
			{
				await AssertForbidden(Response);
				AssertNotExecuted("BodyScript");
			}

			ClearExecuted();
			await this.SignIn("Pages.Test");

			using (HttpResponseMessage Response = await this.Send("GET", "/Page.md"))
			{
				await AssertPage(Response, "<title>PageTitle</title>", contents, "BodyScript");
				AssertExecuted("PageTitle", "User", "/Login.md", "Pages.Test", "BodyScript");
			}
		}

		[TestMethod]
		[DataRow("Script: Page.script")]
		[DataRow("Script: /Page.script")]
		[DataRow("Init: Page.script")]
		public async Task Test_10_ScriptFiles(string Row)
		{
			this.CreateFile("Page.script", "FromFile:=" + execute + "(\"ScriptFile\")");
			this.CreatePage("Page.md", Row + "\r\n" + userRequired, "{{FromFile}} " + bodyScript);
			await this.SignIn(string.Empty);

			using HttpResponseMessage Response = await this.Send("GET", "/Page.md");

			await AssertPage(Response, contents, "ScriptFile BodyScript");
			AssertExecuted("ScriptFile", "BodyScript");
		}

		[TestMethod]
		[DataRow("/Master.md")]
		[DataRow("Master.md")]
		[DataRow("{{(Configuring:=false) ? \"Other.md\" : \"/Master.md\"}}")]
		public async Task Test_11_MasterPages(string Master)
		{
			this.CreateFile("Master.md", "Title: Master\r\n\r\nStart of master.\r\n\r\n[%Details]\r\n\r\nEnd of master.");
			this.CreatePage("Page.md", "Master: " + Master + "\r\n" + userRequired, bodyScript);
			await this.SignIn(string.Empty);

			using HttpResponseMessage Response = await this.Send("GET", "/Page.md");

			await AssertPage(Response, "Start of master.", contents, "BodyScript", "End of master.");
			AssertExecuted("BodyScript");
		}

		[TestMethod]
		[DataRow("Title: Page\r\n", "Text.", true)]
		[DataRow("Title: {{" + execute + "(\"PageTitle\")}}\r\n", "Text.", false)]
		[DataRow("Script: Page.script\r\n", "Text.", false)]
		[DataRow("Title: Page\r\n", bodyScript, false)]
		[DataRow(userRequired, "Text.", false)]
		[DataRow("UserVariable: User\r\n", "Text.", false)]
		[DataRow("Title: Page\r\n", "![Included](/Static.md)", true)]
		[DataRow("Title: Page\r\n", "![Included](/Dynamic.md)", false)]
		public async Task Test_12_Caching(string Header, string Body, bool CanBeCached)
		{
			this.CreateFile("Page.script", execute + "(\"PageTitle\")");
			this.CreateFile("Static.md", "Title: Static\r\n\r\nText.");
			this.CreateFile("Dynamic.md", "Title: Dynamic\r\n\r\n" + bodyScript);
			this.CreatePage("Page.md", Header, Body);
			await this.SignIn(string.Empty);

			using HttpResponseMessage Response = await this.Send("GET", "/Page.md");

			await AssertPage(Response, contents);
			Assert.AreEqual(!CanBeCached, Response.Headers.CacheControl?.NoStore);
			Assert.AreEqual(CanBeCached, Response.Headers.CacheControl?.Public);
		}

		[TestMethod]
		[DataRow("GET")]
		[DataRow("HEAD")]
		[DataRow("POST")]
		public async Task Test_13_NoSessions(string Method)
		{
			this.CreatePage("Page.md", userRequired, bodyScript);

			using HttpResponseMessage Response = await this.Send(Method, "/NoSessions/Page.md");

			Assert.IsTrue(Response.StatusCode == HttpStatusCode.TemporaryRedirect || Response.StatusCode == HttpStatusCode.Forbidden,
				"Status code: " + Response.StatusCode.ToString());
			Assert.DoesNotContain(contents, await Response.Content.ReadAsStringAsync());
			AssertExecuted();
		}

		[TestMethod]
		[DataRow(userRequired, HttpStatusCode.TemporaryRedirect)]
		[DataRow("UserVariable: User\r\n", HttpStatusCode.Forbidden)]
		public async Task Test_14_RefusedPost(string Header, HttpStatusCode Expected)
		{
			// Data posted before access was authorized, for example from another web site, must not be used later.

			this.CreatePage("Page.md", Header, "{{if exists(Posted) then " + execute + "(Posted.UserName)}}");

			using (HttpResponseMessage Response = await this.Send("POST", "/Page.md"))
			{
				Assert.AreEqual(Expected, Response.StatusCode);
				AssertExecuted();
			}

			await this.SignIn(string.Empty);

			using (HttpResponseMessage Response = await this.Send("GET", "/Page.md"))
			{
				await AssertPage(Response, contents);
			}

			AssertExecuted();
		}

		[TestMethod]
		[DataRow("GET", "/Page.md")]
		[DataRow("GET", "Page.md")]
		[DataRow("POST", "/Page.md")]
		public async Task Test_15_ProtectedPageInOpenPage(string Method, string Included)
		{
			// Only the protected page is left out. Data posted to the open page is still available there.

			this.CreatePage("Page.md", userRequired, bodyScript);
			this.CreateFile("Open.md", "Title: Open\r\n\r\nBefore.\r\n\r\n![Included](" + Included + ")\r\n\r\nAfter. {if exists(Posted) then " +
				execute + "(Posted.UserName)}");

			using HttpResponseMessage Response = await this.Send(Method, "/Open.md");

			await AssertPage(Response, "Before.", "After.");
			Assert.DoesNotContain(contents, await Response.Content.ReadAsStringAsync());
			AssertExecuted(Method == "POST" ? ["PostedName"] : []);
		}

		[TestMethod]
		public async Task Test_16_IncludedPages()
		{
			// Addresses in an included page are relative to that page.

			this.CreateFile("Page.md", "Title: Page\r\n\r\n![Part](Parts/First.md)");
			this.CreateFile("Parts/First.md", "Script: First.script\r\n\r\nFirst part.\r\n\r\n![Part](Second.md)");
			this.CreateFile("Parts/First.script", execute + "(\"FirstScript\")");
			this.CreateFile("Parts/Second.md", "Title: Second\r\n\r\nSecond part.");

			using HttpResponseMessage Response = await this.Send("GET", "/Page.md");

			await AssertPage(Response, "First part.", "Second part.");
			AssertExecuted("FirstScript");
		}

		[TestMethod]
		public async Task Test_17_CircularReferences()
		{
			// The included page includes itself. The script makes sure the test ends, also if this is not detected.

			this.CreateFile("Page.md", "Title: Page\r\n\r\n![Part](/Part.md)");
			this.CreateFile("Part.md", "Title: Part\r\n\r\nPart.\r\n\r\n{{" + execute + "(\"Part\");" +
				"Waher.Content.Markdown.Test.MarkdownAuthorizationTests.NrExecuted<10 ? \"![Part](/Part.md)\" : \"\"}}");

			using HttpResponseMessage Response = await this.Send("GET", "/Page.md");

			Assert.IsLessThanOrEqualTo(2, NrExecuted);
			Assert.Contains("Circular reference", await Response.Content.ReadAsStringAsync());
		}

		[TestMethod]
		public async Task Test_18_DocumentProperties()
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(contents, new MarkdownSettings(),
				"C:\\Folder\\Page.md", "/Page.md", url + "/Page.md");

			Assert.AreEqual("C:\\Folder\\Page.md", Doc.FileName);
			Assert.AreEqual("/Page.md", Doc.ResourceName);
			Assert.AreEqual(url + "/Page.md", Doc.URL);
		}

		[TestMethod]
		public async Task Test_19_ProtectedMaster()
		{
			this.CreatePage("Master.md", userRequired, bodyScript + "\r\n\r\n[%Details]");
			this.CreateFile("Page.md", "Title: Page\r\nMaster: /Master.md\r\n\r\nText.");

			using (HttpResponseMessage Response = await this.Send("GET", "/Page.md"))
			{
				await AssertLoginPage(Response, "/Page.md");
				AssertExecuted();
			}

			await this.SignIn(string.Empty);

			using (HttpResponseMessage Response = await this.Send("GET", "/Page.md"))
			{
				await AssertPage(Response, contents, "BodyScript", "Text.");
				AssertExecuted("BodyScript");
			}
		}

		[TestMethod]
		[DataRow(null, false)]
		[DataRow("Pages.Other", false)]
		[DataRow("Pages.Test", true)]
		public async Task Test_20_IncludedPageRequiringPrivilege(string Privilege, bool Shown)
		{
			// What is shown depends on the user, and must not be cached.

			this.CreatePage("Page.md", privilegeRequired, bodyScript);
			this.CreateFile("Middle.md", "Title: Middle\r\n\r\n![Included](Page.md)");
			this.CreateFile("Open.md", "Title: Open\r\n\r\nBefore.\r\n\r\n![Included](Middle.md)\r\n\r\nAfter.");

			if (Privilege is not null)
				await this.SignIn(Privilege);

			using HttpResponseMessage Response = await this.Send("GET", "/Open.md");

			await AssertPage(Response, "Before.", "After.");
			Assert.AreEqual(Shown, (await Response.Content.ReadAsStringAsync()).Contains(contents));
			Assert.IsTrue(Response.Headers.CacheControl?.NoStore);
			AssertExecuted(Shown ? ["BodyScript"] : []);
		}

		[TestMethod]
		[DataRow("")]
		[DataRow(userRequired)]
		public async Task Test_21_ScriptInValues(string Header)
		{
			// Values from the client can be shown in the header. Script in them must never be executed.

			this.CreatePage("Page.md", "Title: {{Tag}}\r\nParameter: Tag\r\n" + Header, "Text.");

			string Resource = "/Page.md?Tag=" + WebUtility.UrlEncode("{{" + execute + "(\"Injected\")}}");

			(await this.Send("GET", Resource)).Dispose();
			AssertExecuted();

			await this.SignIn(string.Empty);

			using HttpResponseMessage Response = await this.Send("GET", Resource);

			await AssertPage(Response, contents);
			AssertExecuted();
		}

		[TestMethod]
		public async Task Test_22_FunctionsInHeader()
		{
			// Functions defined in the header can be used in the body, also if they print Markdown.

			this.CreatePage("Page.md", "Functions: {{PrintItem(x):=]]Item **((x))**.[[}}\r\n" + userRequired, "{{PrintItem(5)}}");
			await this.SignIn(string.Empty);

			using HttpResponseMessage Response = await this.Send("GET", "/Page.md");

			await AssertPage(Response, contents, "Item <strong>5</strong>.");
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task Test_23_AuthorizeDocument(bool Authorized)
		{
			// The method is called when the header has been processed, and before the body is processed.

			MarkdownSettings Settings = new(null, true, new Variables());
			int NrCalls = 0;

			MarkdownDocument Doc = await MarkdownDocument.CreateAsync("Title: {{" + execute + "(\"PageTitle\")}}\r\n\r\n" + contents + " " + bodyScript,
				Settings, string.Empty, string.Empty, string.Empty, (Document) =>
				{
					Assert.IsTrue(Document.TryGetMetaData("Title", out KeyValuePair<string, bool>[] Title));
					Assert.AreEqual("PageTitle", Title[0].Key);
					AssertExecuted("PageTitle");
					NrCalls++;

					return Task.FromResult(Authorized);
				});

			Assert.AreEqual(1, NrCalls);
			Assert.AreEqual(Authorized ? contents + " BodyScript" : string.Empty, (await Doc.GeneratePlainText()).Trim());

			if (Authorized)
				AssertExecuted("PageTitle", "BodyScript");
			else
				AssertExecuted("PageTitle");
		}

		private void CreateFile(string FileName, string Contents)
		{
			FileName = Path.Combine(this.folder, FileName);
			Directory.CreateDirectory(Path.GetDirectoryName(FileName));
			File.WriteAllText(FileName, Contents);
		}

		private void CreatePage(string FileName, string Header, string Body)
		{
			this.CreateFile(FileName, Header + "\r\n" + contents + "\r\n\r\n" + Body + "\r\n");
		}

		private static async Task SignIn(HttpRequest Request, HttpResponse Response)
		{
			Request.Header.TryGetQueryParameter("Privilege", out string Privilege);
			Request.Session["User"] = new TestUser(Privilege);

			Response.ContentType = "text/plain";
			await Response.Write("Signed in.");
		}

		private async Task SignIn(string Privilege)
		{
			using HttpResponseMessage Response = await this.Send("GET", "/SignIn?Privilege=" + Privilege);
			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
		}

		private Task<HttpResponseMessage> Send(string Method, string Resource)
		{
			return this.Send(Method, Resource, "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
		}

		private async Task<HttpResponseMessage> Send(string Method, string Resource, string Accept)
		{
			using HttpRequestMessage Request = new(new HttpMethod(Method), url + Resource);

			if (Accept is not null)
				Request.Headers.TryAddWithoutValidation("Accept", Accept);

			if (Method == "POST")
				Request.Content = new FormUrlEncodedContent([new KeyValuePair<string, string>("UserName", "PostedName")]);

			HttpResponseMessage Response = await this.client.SendAsync(Request);

			ConsoleOut.WriteLine(Method + " " + Resource + ": " + ((int)Response.StatusCode).ToString() + " " +
				Response.Headers.Location?.OriginalString);
			ConsoleOut.WriteLine(await Response.Content.ReadAsStringAsync());

			return Response;
		}

		private static async Task AssertLoginPage(HttpResponseMessage Response, string Resource)
		{
			Assert.AreEqual(HttpStatusCode.TemporaryRedirect, Response.StatusCode);
			Assert.AreEqual("/Login.md?from=" + WebUtility.UrlEncode(url + Resource), Response.Headers.Location?.OriginalString);
			Assert.DoesNotContain(contents, await Response.Content.ReadAsStringAsync());
		}

		private static async Task AssertForbidden(HttpResponseMessage Response)
		{
			Assert.AreEqual(HttpStatusCode.Forbidden, Response.StatusCode);
			Assert.DoesNotContain(contents, await Response.Content.ReadAsStringAsync());
		}

		private static async Task AssertPage(HttpResponseMessage Response, params string[] Expected)
		{
			string Html = await Response.Content.ReadAsStringAsync();

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);

			foreach (string s in Expected)
				Assert.Contains(s, Html);
		}

		/// <summary>
		/// Called from script on the pages, to show which script has been executed.
		/// </summary>
		/// <param name="Name">Name of script.</param>
		/// <returns>Name of script.</returns>
		public static string Execute(string Name)
		{
			lock (executed)
			{
				executed.Add(Name);
			}

			return Name;
		}

		/// <summary>
		/// Number of times <see cref="Execute(string)"/> has been called.
		/// </summary>
		public static int NrExecuted
		{
			get
			{
				lock (executed)
				{
					return executed.Count;
				}
			}
		}

		private static void ClearExecuted()
		{
			lock (executed)
			{
				executed.Clear();
			}
		}

		/// <summary>
		/// Checks which script has been executed. Each script is only executed once. The order is not important.
		/// </summary>
		/// <param name="Expected">Names of script expected to have been executed.</param>
		private static void AssertExecuted(params string[] Expected)
		{
			Array.Sort(Expected);

			lock (executed)
			{
				executed.Sort();
				Assert.AreEqual(string.Join(", ", Expected), string.Join(", ", executed));
			}
		}

		private static void AssertNotExecuted(string Name)
		{
			lock (executed)
			{
				Assert.DoesNotContain(Name, executed);
			}
		}

		/// <summary>
		/// User with one privilege.
		/// </summary>
		/// <param name="Privilege">Privilege</param>
		private class TestUser(string Privilege) : IUser
		{
			private readonly string privilege = Privilege;

			public string UserName => "Test";
			public string FederatedUserName => "Test@localhost";
			public string FriendlyName => "Test User";
			public string PasswordHash => string.Empty;
			public string PasswordHashType => string.Empty;
			public bool HasPrivilege(string Privilege) => Privilege == this.privilege;
		}
	}
}
