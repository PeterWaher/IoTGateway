using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Tests that files published on the web can only be accessed using their proper names. The file system
	/// can accept other names for the same file, with another file extension. As the file extension defines
	/// how the file is processed, such names could give access to the source of protected files.
	///
	/// Also tests that files can be replaced and deleted while they are being downloaded. Clients must get
	/// complete versions of files, also when they are downloaded in parts.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class FolderResourceTests
	{
		private const string FileContents = "Contents of file.";
		private const int LargeFileSize = 20000000;		// More than can be buffered between the server and the client.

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

		[TestMethod]
		[DataRow(0)]
		[DataRow(1000)]
		public async Task Test_05_Replace_DuringDownload(int Offset)
		{
			string FileName = Path.Combine(this.folder, "Large.bin");
			byte[] Version1 = RandomNumberGenerator.GetBytes(LargeFileSize);
			byte[] Version2 = RandomNumberGenerator.GetBytes(1000);

			File.WriteAllBytes(FileName, Version1);

			byte[] Received = await this.Download(FileName, Offset, () =>
			{
				Replace(FileName, Version2);
				return Task.CompletedTask;
			});

			Assert.IsTrue(Version1.AsSpan(Offset).SequenceEqual(Received), "Previous version not received correctly.");

			using HttpResponseMessage Response = await this.Send(HttpMethod.Get, "/Large.bin");

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			CollectionAssert.AreEqual(Version2, await Response.Content.ReadAsByteArrayAsync());
		}

		[TestMethod]
		public async Task Test_06_Delete_DuringDownload()
		{
			string FileName = Path.Combine(this.folder, "Large.bin");
			byte[] Contents = RandomNumberGenerator.GetBytes(LargeFileSize);

			File.WriteAllBytes(FileName, Contents);

			byte[] Received = await this.Download(FileName, 0, async () =>
			{
				using HttpResponseMessage Response = await this.Send(HttpMethod.Delete, "/Large.bin");
				Assert.IsTrue(Response.IsSuccessStatusCode, Response.StatusCode.ToString());
			});

			Assert.IsTrue(Contents.AsSpan().SequenceEqual(Received), "Deleted file not received correctly.");

			using HttpResponseMessage Response = await this.Send(HttpMethod.Get, "/Large.bin");
			Assert.AreEqual(HttpStatusCode.NotFound, Response.StatusCode);
		}

		[TestMethod]
		[DataRow("If-Range", "ETag", "{0}", HttpStatusCode.OK)]
		[DataRow("If-Range", "ETag", "\"{0}\"", HttpStatusCode.OK)]
		[DataRow("If-Range", "Last-Modified", "{0}", HttpStatusCode.OK)]
		[DataRow("If-Match", "ETag", "{0}", HttpStatusCode.PreconditionFailed)]
		[DataRow("If-Match", "ETag", "\"Other\", \"{0}\"", HttpStatusCode.PreconditionFailed)]
		public async Task Test_07_Replace_BetweenParts(string Condition, string Header, string Format, HttpStatusCode ExpectedStatusCode)
		{
			string FileName = Path.Combine(this.folder, "Parts.bin");
			byte[] Version1 = RandomNumberGenerator.GetBytes(1000);
			byte[] Version2 = RandomNumberGenerator.GetBytes(1000);

			File.WriteAllBytes(FileName, Version1);
			File.SetLastWriteTimeUtc(FileName, DateTime.UtcNow.AddMinutes(-1));	// Timestamps are sent without fractions of seconds.

			using HttpResponseMessage Response1 = await this.GetPart("/Parts.bin", 0, 399);
			Assert.AreEqual(HttpStatusCode.PartialContent, Response1.StatusCode);
			CollectionAssert.AreEqual(Version1[..400], await Response1.Content.ReadAsByteArrayAsync());

			string Value = Format.Replace("{0}", GetHeader(Response1, Header));

			using HttpResponseMessage Response2 = await this.GetPart("/Parts.bin", 400, null, Condition, Value);
			Assert.AreEqual(HttpStatusCode.PartialContent, Response2.StatusCode);
			CollectionAssert.AreEqual(Version1[400..], await Response2.Content.ReadAsByteArrayAsync());

			Replace(FileName, Version2);

			// The rest of the new version does not belong together with the first part of the previous version.

			using HttpResponseMessage Response3 = await this.GetPart("/Parts.bin", 400, null, Condition, Value);
			Assert.AreEqual(ExpectedStatusCode, Response3.StatusCode);

			if (Response3.IsSuccessStatusCode)
				CollectionAssert.AreEqual(Version2, await Response3.Content.ReadAsByteArrayAsync());
		}

		/// <summary>
		/// If the client requests more bytes than the file contains, or too many ranges, it gets the entire file instead. A small request
		/// must not make the server send much more than the file.
		/// </summary>
		[TestMethod]
		[DataRow("0-99,200-299", 2)]
		[DataRow("0-499,500-999", 2)]
		[DataRow("0-499,499-999", null)]
		[DataRow("0-,-1000", null)]
		[DataRow("200 ranges", 200)]
		[DataRow("201 ranges", null)]
		public async Task Test_08_SeveralRanges(string Ranges, int? ExpectedNrRanges)
		{
			byte[] Contents = RandomNumberGenerator.GetBytes(1000);
			File.WriteAllBytes(Path.Combine(this.folder, "Parts.bin"), Contents);

			if (Ranges.EndsWith(" ranges"))
				Ranges = string.Join(",", Enumerable.Range(0, int.Parse(Ranges[..^7])).Select(i => i + "-" + i));

			using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8081/Files/Parts.bin");
			Request.Headers.TryAddWithoutValidation("Range", "bytes=" + Ranges);

			using HttpResponseMessage Response = await this.client.SendAsync(Request);

			if (ExpectedNrRanges.HasValue)
			{
				Assert.AreEqual(HttpStatusCode.PartialContent, Response.StatusCode);
				Assert.AreEqual("multipart/byteranges", Response.Content.Headers.ContentType?.MediaType);

				string Content = await Response.Content.ReadAsStringAsync();
				Assert.HasCount(ExpectedNrRanges.Value + 1, Content.Split("Content-Range: bytes "));
			}
			else
			{
				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
				Assert.IsNull(Response.Content.Headers.ContentRange);
				CollectionAssert.AreEqual(Contents, await Response.Content.ReadAsByteArrayAsync());
			}
		}

		/// <summary>
		/// Replaces a file, without having to wait for clients downloading it.
		/// </summary>
		private static void Replace(string FileName, byte[] NewVersion)
		{
			File.WriteAllBytes(FileName + ".new", NewVersion);
			File.Move(FileName, FileName + ".previous");
			File.Move(FileName + ".new", FileName);
			File.Delete(FileName + ".previous");
		}

		/// <summary>
		/// Downloads a file, and performs an action when the client has received the first part of it.
		/// </summary>
		private async Task<byte[]> Download(string FileName, int Offset, Func<Task> Action)
		{
			using HttpResponseMessage Response = await this.GetPart("/" + Path.GetFileName(FileName), Offset);
			Assert.IsTrue(Response.IsSuccessStatusCode, Response.StatusCode.ToString());

			using Stream Input = await Response.Content.ReadAsStreamAsync();
			using MemoryStream Result = new();
			byte[] Start = new byte[1000];

			await Input.ReadExactlyAsync(Start);
			Result.Write(Start);

			Assert.ThrowsExactly<IOException>(() =>
			{
				using FileStream f = File.Open(FileName, FileMode.Open, FileAccess.Read, FileShare.None);
			}, "File is not being sent any more.");

			await Action();
			await Input.CopyToAsync(Result);

			return Result.ToArray();
		}

		private async Task<HttpResponseMessage> GetPart(string Resource, int From, int? To = null, string Condition = null, string Value = null)
		{
			using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8081/Files" + Resource);

			if (From > 0 || To.HasValue)
				Request.Headers.Range = new RangeHeaderValue(From, To);

			if (Condition is not null)
				Request.Headers.TryAddWithoutValidation(Condition, Value);

			return await this.client.SendAsync(Request, HttpCompletionOption.ResponseHeadersRead);
		}

		private static string GetHeader(HttpResponseMessage Response, string Name)
		{
			if (!Response.Headers.NonValidated.TryGetValues(Name, out HeaderStringValues Values))
				Assert.IsTrue(Response.Content.Headers.NonValidated.TryGetValues(Name, out Values), Name + " header missing.");

			return Values.ToString();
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
