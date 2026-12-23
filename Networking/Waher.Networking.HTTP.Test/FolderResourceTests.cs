using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Tests that files published on the web can only be accessed using their proper names. The file system
	/// can accept other names for the same file, with another file extension. As the file extension defines
	/// how the file is processed, such names could give access to the source of protected files.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class FolderResourceTests
	{
		private const string FileContents = "Contents of file.";

		private HttpServer server;
		private HttpClient client;
		private string folder;

		[TestInitialize]
		public void TestInitialize()
		{
			this.folder = Path.Combine(Path.GetTempPath(), "FolderResourceTests " + Guid.NewGuid().ToString());
			Directory.CreateDirectory(Path.Combine(this.folder, "Sub"));

			foreach (string FileName in new string[]
			{
				"Page.txt",
				"My page.txt",
				"a~b.txt",
				"Draft~1.txt",
				"Long file name.text",
				Path.Combine("Sub", "Page.txt")
			})
			{
				File.WriteAllText(Path.Combine(this.folder, FileName), FileContents);
			}

			this.server = new HttpServer(8081);
			this.server.Register(new HttpFolderResource("/Files", this.folder, true, true, true, false));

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
		[DataRow("/Page.txt")]
		[DataRow("/My%20page.txt")]
		[DataRow("/My+page.txt")]
		[DataRow("/a~b.txt")]
		[DataRow("/Draft~1.txt")]
		[DataRow("/Sub/Page.txt")]
		[DataRow("//Sub//Page.txt")]
		public async Task Test_01_Get(string Resource)
		{
			using HttpResponseMessage Response = await this.Send(HttpMethod.Get, Resource);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual(FileContents, await Response.Content.ReadAsStringAsync());
		}

		[TestMethod]
		[DataRow("/Page.txt.")]
		[DataRow("/Page.txt%2E")]
		[DataRow("/Page.txt%20")]
		[DataRow("/Page.txt+")]
		[DataRow("/Page.txt%20.")]
		[DataRow("/Sub/Page.txt.")]
		[DataRow("/Sub./Page.txt")]
		[DataRow("/Sub%20/Page.txt")]
		[DataRow("/LONGFI~1.TEX")]
		public async Task Test_02_Get_OtherName(string Resource)
		{
			using HttpResponseMessage Response = await this.Send(HttpMethod.Get, Resource);

			Assert.DoesNotContain(FileContents, await Response.Content.ReadAsStringAsync());
			Assert.AreEqual(HttpStatusCode.NotFound, Response.StatusCode);
		}

		[TestMethod]
		public async Task Test_03_Put_And_Delete()
		{
			string FileName = Path.Combine(this.folder, "New file.txt");

			using HttpResponseMessage Response = await this.Send(HttpMethod.Put, "/New%20file.txt");
			Assert.IsTrue(Response.IsSuccessStatusCode, Response.StatusCode.ToString());
			Assert.AreEqual("New contents.", File.ReadAllText(FileName));

			using HttpResponseMessage Response2 = await this.Send(HttpMethod.Delete, "/New%20file.txt");
			Assert.IsTrue(Response2.IsSuccessStatusCode, Response2.StatusCode.ToString());
			Assert.IsFalse(File.Exists(FileName));
		}

		[TestMethod]
		[DataRow("PUT", "/Page.txt.", "Page.txt")]
		[DataRow("PUT", "/Page.txt%20", "Page.txt")]
		[DataRow("PUT", "/LONGFI~1.TEX", "Long file name.text")]
		[DataRow("DELETE", "/Page.txt.", "Page.txt")]
		[DataRow("DELETE", "/Page.txt%20", "Page.txt")]
		[DataRow("DELETE", "/LONGFI~1.TEX", "Long file name.text")]
		public async Task Test_04_Put_And_Delete_OtherName(string Method, string Resource, string FileName)
		{
			using HttpResponseMessage Response = await this.Send(new HttpMethod(Method), Resource);

			FileName = Path.Combine(this.folder, FileName);

			Assert.IsTrue(File.Exists(FileName), "File was deleted.");
			Assert.AreEqual(FileContents, File.ReadAllText(FileName));
			Assert.HasCount(5, Directory.GetFiles(this.folder));
			Assert.IsFalse(Response.IsSuccessStatusCode, Response.StatusCode.ToString());
		}

		private async Task<HttpResponseMessage> Send(HttpMethod Method, string Resource)
		{
			// The address must be sent exactly as written.

			Uri Uri = new("http://localhost:8081/Files" + Resource, new UriCreationOptions()
			{
				DangerousDisablePathAndQueryCanonicalization = true
			});
			using HttpRequestMessage Request = new(Method, Uri);

			if (Method == HttpMethod.Put)
				Request.Content = new StringContent("New contents.");

			return await this.client.SendAsync(Request);
		}
	}
}
