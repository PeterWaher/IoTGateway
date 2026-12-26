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
	/// Tests that files that come from others, for example uploaded files, are returned as they are. If the server
	/// executed them, as it does with its own pages, anyone who can upload a file could execute script on the server.
	/// If browsers could not tell them apart from the pages of the web site, JavaScript in them would get access to it.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class UserContentTests
	{
		private const string BrowserAccept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8";
		private const string Contents = "<html><body>Contents</body></html>";

		private HttpServer server;
		private HttpClient client;
		private string folder;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			HttpFolderResource.ProtectContentType(TestPage.ContentType);
		}

		[TestInitialize]
		public void TestInitialize()
		{
			this.folder = Path.Combine(Path.GetTempPath(), "UserContentTests " + Guid.NewGuid().ToString());

			string Root = Path.Combine(this.folder, "Root");
			string Uploaded = Path.Combine(Root, "Uploaded");
			string Backup = Path.Combine(this.folder, "Backup");

			foreach (string Folder in new string[]
			{
				Root,
				Path.Combine(Root, "Uploaded files"),
				Uploaded,
				Path.Combine(Uploaded, "2026"),
				Backup,
				Path.Combine(Backup, "user@example.com")
			})
			{
				Directory.CreateDirectory(Folder);

				foreach (string Extension in new string[] { TestPage.FileExtension, "html", "svg", "txt", "png" })
					File.WriteAllText(Path.Combine(Folder, "File." + Extension), Contents);
			}

			HttpFolderResource.AddUserContentFolder(Uploaded);
			HttpFolderResource.AddUserContentFolder(Backup, true);

			HttpFolderResource RootResource = new(string.Empty, Root, false, false, true, true);
			HttpFolderResource PolicyResource = new("/Policy", Root, false, false, true, true);

			PolicyResource.AddDefaultResponseHeader("Content-Security-Policy", "default-src 'self'");

			this.server = new HttpServer(8081);
			this.server.Register(RootResource);
			this.server.Register(PolicyResource);
			this.server.Register(new HttpFolderResource("/Export", Backup, false, false, true, true));
			this.server.Register(new HttpFolderResource("/Files", Uploaded, false, false, true, false));

			this.client = new HttpClient();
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

			Directory.Delete(this.folder, true);
		}

		[TestMethod]
		[DataRow("/File.testpage", BrowserAccept)]
		[DataRow("/File.testpage", "*/*")]
		[DataRow("/File.testpage", null)]
		[DataRow("/File.testpage.html", BrowserAccept)]
		[DataRow("/Uploaded%20files/File.testpage", BrowserAccept)]
		[DataRow("/Export/File.testpage", BrowserAccept)]
		public async Task Test_01_OwnPages(string Resource, string Accept)
		{
			using HttpResponseMessage Response = await this.Get(Resource, Accept);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual("text/html", Response.Content.Headers.ContentType?.MediaType);
			Assert.AreEqual(TestPage.Executed + Contents, await Response.Content.ReadAsStringAsync());
			Assert.IsNull(GetPolicy(Response));
		}

		[TestMethod]
		[DataRow("/Uploaded/File.testpage", BrowserAccept)]
		[DataRow("/Uploaded/File.testpage", "*/*")]
		[DataRow("/Uploaded/File.testpage", null)]
		[DataRow("/Uploaded/2026/File.testpage", BrowserAccept)]
		[DataRow("/%55ploaded/File.testpage", BrowserAccept)]
		[DataRow("/Uploaded%2FFile.testpage", BrowserAccept)]
		[DataRow("//Uploaded//2026//File.testpage", BrowserAccept)]
		[DataRow("/Files/File.testpage", BrowserAccept)]
		[DataRow("/Files/2026/File.testpage", BrowserAccept)]
		[DataRow("/Export/user@example.com/File.testpage", BrowserAccept)]
		public async Task Test_02_FilesFromOthers(string Resource, string Accept)
		{
			using HttpResponseMessage Response = await this.Get(Resource, Accept);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual(TestPage.ContentType, Response.Content.Headers.ContentType?.MediaType);
			Assert.AreEqual(Contents, await Response.Content.ReadAsStringAsync());
			Assert.AreEqual("sandbox", GetPolicy(Response));
		}

		[TestMethod]
		[DataRow("/uPLOADED/file.TESTPAGE")]
		[DataRow("/uPLOADED/2026/file.TestPage")]
		public async Task Test_03_FilesFromOthers_OtherCase(string Resource)
		{
			using HttpResponseMessage Response = await this.Get(Resource, BrowserAccept);

			// File names are case sensitive on some file systems. If so, the file is not found.

			if (Response.StatusCode != HttpStatusCode.NotFound)
			{
				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
				Assert.AreEqual(Contents, await Response.Content.ReadAsStringAsync());
				Assert.AreEqual("sandbox", GetPolicy(Response));
			}
		}

		[TestMethod]
		[DataRow("/Uploaded/File.testpage", "text/html")]
		[DataRow("/Uploaded/File.testpage.html", BrowserAccept)]
		public async Task Test_04_FilesFromOthers_NotConverted(string Resource, string Accept)
		{
			using HttpResponseMessage Response = await this.Get(Resource, Accept);

			Assert.AreEqual(HttpStatusCode.NotAcceptable, Response.StatusCode);
			Assert.DoesNotContain(TestPage.Executed, await Response.Content.ReadAsStringAsync());
		}

		[TestMethod]
		[DataRow("/File.testpage", TestPage.Executed + Contents)]
		[DataRow("/Uploaded/File.testpage", Contents)]
		public async Task Test_05_Post(string Resource, string Expected)
		{
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Post, Resource, BrowserAccept);
			Request.Content = new FormUrlEncodedContent([new KeyValuePair<string, string>("A", "B")]);

			using HttpResponseMessage Response = await this.client.SendAsync(Request);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual(Expected, await Response.Content.ReadAsStringAsync());
		}

		[TestMethod]
		[DataRow("/File.testpage", false, null)]
		[DataRow("/File.testpage", true, null)]
		[DataRow("/Uploaded/File.testpage", false, "sandbox")]
		[DataRow("/Uploaded/File.testpage", true, "sandbox")]
		[DataRow("/Uploaded/File.html", false, "sandbox")]
		[DataRow("/Uploaded/File.html", true, "sandbox")]
		[DataRow("/Uploaded/File.png", false, null)]
		[DataRow("/Uploaded/File.png", true, null)]
		public async Task Test_06_Parts(string Resource, bool SeveralParts, string Policy)
		{
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, Resource, BrowserAccept);
			Request.Headers.Range = new RangeHeaderValue(0, 5);

			if (SeveralParts)
				Request.Headers.Range.Ranges.Add(new RangeItemHeaderValue(7, 9));

			using HttpResponseMessage Response = await this.client.SendAsync(Request);
			string Received = await Response.Content.ReadAsStringAsync();

			Assert.AreEqual(HttpStatusCode.PartialContent, Response.StatusCode);
			Assert.AreEqual(Policy, GetPolicy(Response));

			if (Resource.StartsWith("/Uploaded"))
				Assert.Contains(Contents[..6], Received);
			else
				Assert.Contains(TestPage.Executed[..6], Received);
		}

		[TestMethod]
		[DataRow("/File.html", null)]
		[DataRow("/File.svg", null)]
		[DataRow("/Export/File.html", null)]
		[DataRow("/Uploaded/File.html", "sandbox")]
		[DataRow("/Uploaded/File.svg", "sandbox")]
		[DataRow("/Uploaded/File.txt", null)]
		[DataRow("/Uploaded/File.png", null)]
		[DataRow("/Export/user@example.com/File.html", "sandbox")]
		[DataRow("/Policy/File.html", "default-src 'self'")]
		[DataRow("/Policy/Uploaded/File.html", "default-src 'self', sandbox")]
		[DataRow("/Policy/Uploaded/File.png", "default-src 'self'")]
		public async Task Test_07_JavaScript(string Resource, string Policy)
		{
			using HttpResponseMessage Response = await this.Get(Resource, BrowserAccept);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual(Contents, await Response.Content.ReadAsStringAsync());
			Assert.AreEqual(Policy, GetPolicy(Response));
		}

		[TestMethod]
		[DataRow("text/plain", false)]
		[DataRow("text/plain; charset=utf-8", false)]
		[DataRow("image/png", false)]
		[DataRow("IMAGE/PNG", false)]
		[DataRow("image/vnd.microsoft.icon", false)]
		[DataRow("audio/mpeg", false)]
		[DataRow("video/mp4", false)]
		[DataRow("application/pdf", false)]
		[DataRow("application/octet-stream", false)]
		[DataRow("text/html", true)]
		[DataRow("text/html; charset=utf-8", true)]
		[DataRow("Text/HTML", true)]
		[DataRow("application/xhtml+xml", true)]
		[DataRow("image/svg+xml", true)]
		[DataRow("image/svg+XML", true)]
		[DataRow("text/xml", true)]
		[DataRow("text/markdown", true)]
		[DataRow("application/unknown", true)]
		[DataRow("image", true)]
		[DataRow("image/*", true)]
		[DataRow("image /png", true)]
		[DataRow("image/png\ttext/html", true)]
		[DataRow("image/png, text/html", true)]
		[DataRow("image/png; a=b, text/html", true)]
		[DataRow("text/html;image/png", true)]
		public async Task Test_08_ContentTypes(string ContentType, bool Sandbox)
		{
			this.server.Register("/Content", async (Request, Response) =>
			{
				Response.ContentType = ContentType;
				HttpFolderResource.SetUserContentHeaders(Response, ContentType);
				await Response.Write(Contents);
			});

			using HttpResponseMessage Response = await this.Get("/Content", null);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual(Contents, await Response.Content.ReadAsStringAsync());
			Assert.AreEqual(Sandbox ? "sandbox" : null, GetPolicy(Response));
		}

		[TestMethod]
		[DataRow("text/plain\r\nX-Injected: 1")]
		[DataRow("text/plain\nX-Injected: 1")]
		[DataRow("text/plain\r\n\r\nInjected")]
		public async Task Test_09_ContentType_LineBreaks(string ContentType)
		{
			this.server.Register("/Content", async (Request, Response) =>
			{
				Response.ContentType = ContentType;
				await Response.Write(Contents);
			});

			using HttpResponseMessage Response = await this.Get("/Content", null);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.IsFalse(Response.Headers.Contains("X-Injected"));
			Assert.IsFalse(Response.Content.Headers.Contains("X-Injected"));
			Assert.AreEqual(Contents, await Response.Content.ReadAsStringAsync());
		}

		[TestMethod]
		public void Test_10_Folders()
		{
			string Folder = Path.Combine(this.folder, "Folder");

			Assert.IsFalse(HttpFolderResource.IsUserContent(Path.Combine(Folder, "a.txt")));

			HttpFolderResource.AddUserContentFolder(Folder + Path.DirectorySeparatorChar, true);

			Assert.IsFalse(HttpFolderResource.IsUserContent(Path.Combine(Folder, "a.txt")));
			Assert.IsTrue(HttpFolderResource.IsUserContent(Path.Combine(Folder, "Sub", "a.txt")));

			HttpFolderResource.AddUserContentFolder(Folder);

			Assert.IsTrue(HttpFolderResource.IsUserContent(Path.Combine(Folder, "a.txt")));
			Assert.IsTrue(HttpFolderResource.IsUserContent(Path.Combine(Folder, "Sub", "a.txt")));

			HttpFolderResource.AddUserContentFolder(Folder, true);	// All files in the folder still come from others.

			Assert.IsTrue(HttpFolderResource.IsUserContent(Path.Combine(Folder, "a.txt")));
			Assert.IsTrue(HttpFolderResource.IsUserContent(Path.Combine(Folder, "Sub", "a.txt")));
			Assert.IsTrue(HttpFolderResource.IsUserContent(Path.Combine(this.folder, "Other", "..", "Folder", "a.txt")));
			Assert.IsFalse(HttpFolderResource.IsUserContent(Path.Combine(Folder, "..", "a.txt")));
			Assert.IsFalse(HttpFolderResource.IsUserContent(Folder + "2" + Path.DirectorySeparatorChar + "a.txt"));
		}

		private Task<HttpResponseMessage> Get(string Resource, string Accept)
		{
			return this.client.SendAsync(CreateRequest(HttpMethod.Get, Resource, Accept));
		}

		private static HttpRequestMessage CreateRequest(HttpMethod Method, string Resource, string Accept)
		{
			// The address must be sent exactly as written.

			Uri Uri = new("http://localhost:8081" + Resource, new UriCreationOptions()
			{
				DangerousDisablePathAndQueryCanonicalization = true
			});
			HttpRequestMessage Request = new(Method, Uri);

			if (Accept is not null)
				Request.Headers.TryAddWithoutValidation("Accept", Accept);

			return Request;
		}

		private static string GetPolicy(HttpResponseMessage Response)
		{
			return Response.Headers.TryGetValues("Content-Security-Policy", out IEnumerable<string> Values) ? string.Join("; ", Values) : null;
		}
	}
}
