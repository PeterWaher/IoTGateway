using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// A form is normally posted to the page that contains it. The client is then redirected to the page, and the page processes the form when it
	/// is shown. This way, the page can be reloaded without processing the form again (the PRG pattern). Other content, for instance posted when
	/// the user clicks on something, is processed directly.
	///
	/// All tabs of a browser use the same session, and load pages and files at the same time. What has been posted must still be processed
	/// exactly once, by the page it was posted to.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class PostedContentTests
	{
		private const string Url = "http://localhost:8081";
		private const string Page = "/Page.scriptpage";
		private const string OtherPage = "/Other.scriptpage";
		private const string Script = "if exists(Posted) then Posted.Text else \"Nothing\"";
		private const string Nothing = "Nothing";
		private const int LargeFileSize = 20000000;		// More than can be buffered between the server and the client.

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(20);

		private static TaskCompletionSource scriptStarted;
		private static TaskCompletionSource fileSent;

		private HttpServer server;
		private HttpClient client;
		private string folder;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			HttpFolderResource.ProtectContentType(ScriptPage.ContentType);
		}

		[TestInitialize]
		public void TestInitialize()
		{
			scriptStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			fileSent = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

			this.folder = Path.Combine(Path.GetTempPath(), "PostedContentTests " + Guid.NewGuid().ToString());
			Directory.CreateDirectory(this.folder);

			this.CreateFile(Page, Script);
			this.CreateFile(OtherPage, Script);
			this.CreateFile("/Redirect.scriptpage", "SeeOther(\"" + OtherPage + "\")");
			this.CreateFile("/File.txt", "Contents of file.");

			this.server = new HttpServer(8081);
			this.server.Register(new HttpFolderResource(string.Empty, this.folder, false, false, true, true));
			this.server.Register("/SignIn", async (Request, Response) =>
			{
				Request.Session["User"] = new User("User", "Password", []);
				await Response.Return("Logged in.");
			}, true, false, true);

			this.client = new HttpClient(new HttpClientHandler()
			{
				AllowAutoRedirect = false
			})
			{
				Timeout = timeout
			};
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			fileSent.TrySetResult();

			this.client?.Dispose();
			this.client = null;

			if (this.server is not null)
			{
				await this.server.DisposeAsync();
				this.server = null;
			}

			Directory.Delete(this.folder, true);
		}

		/// <summary>
		/// The form is posted while a file is being sent to the same browser.
		/// </summary>
		[TestMethod]
		[DataRow(0)]
		[DataRow(1000)]
		public async Task Test_01_Form_WhileFileIsSent(int Offset)
		{
			using Stream Download = await this.StartDownload(Offset);

			await this.PostForm(Page, "A");
			await this.FinishDownload(Download);

			Assert.AreEqual("A", await this.Get(Page));
			Assert.AreEqual(Nothing, await this.Get(Page));
		}

		/// <summary>
		/// Script processes a click while a file is being sent to the same browser.
		/// </summary>
		[TestMethod]
		[DataRow(0)]
		[DataRow(1000)]
		public async Task Test_02_Click_WhileFileIsSent(int Offset)
		{
			this.CreateFile("/Click.scriptpage", typeof(PostedContentTests).FullName + ".WaitUntilFileSent();" + Script);

			using Stream Download = await this.StartDownload(Offset);
			Task<HttpResponseMessage> Click = this.Post("/Click.scriptpage", "A", Page);

			await scriptStarted.Task.WaitAsync(timeout);
			await this.FinishDownload(Download);
			fileSent.SetResult();

			using HttpResponseMessage Response = await Click;

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual("A", await Response.Content.ReadAsStringAsync());
		}

		/// <summary>
		/// Is called from script.
		/// </summary>
		public static async Task<bool> WaitUntilFileSent()
		{
			scriptStarted.TrySetResult();
			await fileSent.Task.WaitAsync(timeout);
			return true;
		}

		/// <summary>
		/// The form is not processed again when the page is reloaded, even if the page did not use the form the first time.
		/// </summary>
		[TestMethod]
		[DataRow(Script, "A")]
		[DataRow("\"Page\"", "Page")]
		public async Task Test_03_Reload(string FirstScript, string Expected)
		{
			this.CreateFile(Page, FirstScript);
			await this.PostForm(Page, "A");
			Assert.AreEqual(Expected, await this.Get(Page));

			this.CreateFile(Page, Script);
			Assert.AreEqual(Nothing, await this.Get(Page));
			Assert.AreEqual(Nothing, await this.Get(Page));
		}

		/// <summary>
		/// Something else is requested after the form has been posted, before the page is shown.
		/// </summary>
		[TestMethod]
		[DataRow("GET", "/File.txt", HttpStatusCode.OK, "Contents of file.")]
		[DataRow("GET", OtherPage, HttpStatusCode.OK, Nothing)]
		[DataRow("GET", Page + "?Id=2", HttpStatusCode.OK, Nothing)]
		[DataRow("GET", "/Redirect.scriptpage", HttpStatusCode.SeeOther, null)]
		[DataRow("GET", "/Missing.scriptpage", HttpStatusCode.NotFound, null)]
		[DataRow("HEAD", Page, HttpStatusCode.OK, null)]
		[DataRow("POST", OtherPage, HttpStatusCode.OK, "B")]
		public async Task Test_04_OtherTab(string Method, string Address, HttpStatusCode ExpectedStatusCode, string Expected)
		{
			await this.PostForm(Page, "A");

			using (HttpResponseMessage Response = Method == "POST" ? await this.Post(Address, "B", Page) : await this.Send(new HttpMethod(Method), Address))
			{
				Assert.AreEqual(ExpectedStatusCode, Response.StatusCode);

				if (Expected is not null)
					Assert.AreEqual(Expected, await Response.Content.ReadAsStringAsync());
			}

			Assert.AreEqual("A", await this.Get(Page));
			Assert.AreEqual(Nothing, await this.Get(Page));
		}

		/// <summary>
		/// Two forms are posted before any of the pages are shown. Parameters often define what a page changes. A form posted on a page with other
		/// parameters must not be used.
		/// </summary>
		[TestMethod]
		[DataRow(Page, OtherPage, false)]
		[DataRow(Page, OtherPage, true)]
		[DataRow(Page + "?Id=1", Page + "?Id=2", false)]
		[DataRow(Page + "?Id=1", Page + "?Id=2", true)]
		[DataRow(Page, Page + "?Id=1", false)]
		[DataRow(Page, Page + "?Id=1", true)]
		public async Task Test_05_TwoForms(string Address1, string Address2, bool LastShownFirst)
		{
			await this.PostForm(Address1, "A");
			await this.PostForm(Address2, "B");

			if (LastShownFirst)
			{
				Assert.AreEqual("B", await this.Get(Address2));
				Assert.AreEqual("A", await this.Get(Address1));
			}
			else
			{
				Assert.AreEqual("A", await this.Get(Address1));
				Assert.AreEqual("B", await this.Get(Address2));
			}

			Assert.AreEqual(Nothing, await this.Get(Address1));
			Assert.AreEqual(Nothing, await this.Get(Address2));
		}

		/// <summary>
		/// If the user clicks twice on the button, the browser posts the form twice, but only shows the page once.
		/// </summary>
		[TestMethod]
		public async Task Test_06_PostedTwice()
		{
			await this.PostForm(Page, "A");
			await this.PostForm(Page, "B");

			Assert.AreEqual("B", await this.Get(Page));
			Assert.AreEqual(Nothing, await this.Get(Page));
		}

		/// <summary>
		/// Content that is not posted from the page itself is processed directly, and only then.
		/// </summary>
		[TestMethod]
		[DataRow(null)]
		[DataRow("/")]
		[DataRow(OtherPage)]
		public async Task Test_07_NotRedirected(string Referer)
		{
			using HttpResponseMessage Response = await this.Post(Page, "A", Referer);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual("A", await Response.Content.ReadAsStringAsync());
			Assert.AreEqual(Nothing, await this.Get(Page));
		}

		/// <summary>
		/// Clients can encode the address differently when they are redirected, and do not send its fragment.
		/// </summary>
		[TestMethod]
		[DataRow("", "")]
		[DataRow("#Form", "")]
		[DataRow("?", "")]
		[DataRow("?Id=1&Add=true", "?Id=1&Add=true")]
		[DataRow("?Id=1#Form?Id=2", "?Id=1")]
		[DataRow("?Id=%41%c3%a5", "?Id=A%C3%A5")]
		[DataRow("?Id=a+b%26c", "?Id=a%20b%26c")]
		public async Task Test_08_SameAddress(string Posted, string Requested)
		{
			await this.PostForm(Page + Posted, "A");
			Assert.AreEqual("A", await this.Get(Page + Requested));
		}

		/// <summary>
		/// The form is not given to a page with other parameters.
		/// </summary>
		[TestMethod]
		[DataRow("", "?Id=1")]
		[DataRow("?Id=1", "")]
		[DataRow("?Id=1", "?Id=2")]
		[DataRow("?Id=a", "?Id=A")]
		[DataRow("?Id=1", "?Id=1&Add=true")]
		[DataRow("?Id=1%26Add=true", "?Id=1&Add=true")]
		public async Task Test_09_OtherAddress(string Posted, string Requested)
		{
			await this.PostForm(Page + Posted, "A");
			Assert.AreEqual(Nothing, await this.Get(Page + Requested));
			Assert.AreEqual("A", await this.Get(Page + Posted));
		}

		/// <summary>
		/// A form is only processed with the rights of a user, if the user had logged in when it was posted.
		/// </summary>
		[TestMethod]
		[DataRow(true, "A")]
		[DataRow(false, Nothing)]
		public async Task Test_10_Login(bool BeforePost, string Expected)
		{
			if (BeforePost)
				await this.Get("/SignIn");

			await this.PostForm(Page, "A");

			if (!BeforePost)
				await this.Get("/SignIn");

			Assert.AreEqual(Expected, await this.Get(Page));
			Assert.AreEqual(Nothing, await this.Get(Page));
		}

		/// <summary>
		/// A form that has been refused, as the user had not logged in, is not processed after the login.
		/// </summary>
		[TestMethod]
		public async Task Test_11_LoginRequired()
		{
			this.CreateFile(Page, "if !exists(User) then Forbidden(\"Log in first.\");" + Script);
			await this.PostForm(Page, "A");

			using HttpResponseMessage Response = await this.Send(HttpMethod.Get, Page);
			Assert.AreEqual(HttpStatusCode.Forbidden, Response.StatusCode);

			await this.Get("/SignIn");
			Assert.AreEqual(Nothing, await this.Get(Page));
		}

		/// <summary>
		/// Clients do not have to request the pages they are redirected to. Only the last forms are kept.
		/// </summary>
		[TestMethod]
		public async Task Test_12_ManyForms()
		{
			for (int i = 1; i <= 12; i++)
				await this.PostForm(Page + "?Id=" + i, i.ToString());

			for (int i = 1; i <= 12; i++)
				Assert.AreEqual(i <= 2 ? Nothing : i.ToString(), await this.Get(Page + "?Id=" + i));
		}

		private void CreateFile(string Resource, string Contents)
		{
			File.WriteAllText(this.GetFileName(Resource), Contents);
		}

		private string GetFileName(string Resource)
		{
			return Path.Combine(this.folder, Resource[1..]);
		}

		/// <summary>
		/// Posts the form of a page, which the client must then be redirected to.
		/// </summary>
		private async Task PostForm(string Address, string Text)
		{
			using HttpResponseMessage Response = await this.Post(GetResource(Address), Text, Address);

			Assert.AreEqual(HttpStatusCode.SeeOther, Response.StatusCode);
			Assert.AreEqual(Url + Address, Response.Headers.NonValidated["Location"].ToString());
		}

		private static string GetResource(string Address)
		{
			return Address.Split('?', '#')[0];
		}

		private async Task<HttpResponseMessage> Post(string Resource, string Text, string Referer)
		{
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Post, Resource);
			Request.Content = new FormUrlEncodedContent([new KeyValuePair<string, string>("Text", Text)]);

			if (Referer is not null)
				Request.Headers.TryAddWithoutValidation("Referer", Url + Referer);

			return await this.client.SendAsync(Request);
		}

		private async Task<string> Get(string Address)
		{
			using HttpResponseMessage Response = await this.Send(HttpMethod.Get, Address);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			return await Response.Content.ReadAsStringAsync();
		}

		private async Task<HttpResponseMessage> Send(HttpMethod Method, string Address)
		{
			using HttpRequestMessage Request = CreateRequest(Method, Address);
			return await this.client.SendAsync(Request);
		}

		private static HttpRequestMessage CreateRequest(HttpMethod Method, string Address)
		{
			// The address must be sent exactly as written.

			return new HttpRequestMessage(Method, new Uri(Url + Address.Split('#')[0], new UriCreationOptions()
			{
				DangerousDisablePathAndQueryCanonicalization = true
			}));
		}

		/// <summary>
		/// Starts to download a file, which is then being sent until <see cref="FinishDownload(Stream)"/> is called.
		/// </summary>
		private async Task<Stream> StartDownload(int Offset)
		{
			File.WriteAllBytes(this.GetFileName("/Large.bin"), new byte[LargeFileSize]);

			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, "/Large.bin");

			if (Offset > 0)
				Request.Headers.Range = new RangeHeaderValue(Offset, null);

			HttpResponseMessage Response = await this.client.SendAsync(Request, HttpCompletionOption.ResponseHeadersRead);

			Assert.AreEqual(Offset > 0 ? HttpStatusCode.PartialContent : HttpStatusCode.OK, Response.StatusCode);
			Assert.IsTrue(this.IsLargeFileOpen(), "File is not being sent any more.");

			return await Response.Content.ReadAsStreamAsync();
		}

		private async Task FinishDownload(Stream Download)
		{
			await Download.CopyToAsync(Stream.Null);

			// The file is closed after the response has been sent.

			for (int i = 0; i < 250 && this.IsLargeFileOpen(); i++)
				await Task.Delay(20);

			Assert.IsFalse(this.IsLargeFileOpen(), "File is still open.");
		}

		private bool IsLargeFileOpen()
		{
			try
			{
				using FileStream f = File.Open(this.GetFileName("/Large.bin"), FileMode.Open, FileAccess.Read, FileShare.None);
				return false;
			}
			catch (IOException)
			{
				return true;
			}
		}
	}
}
