using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Threading;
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

			using HttpResponseMessage Response = await this.GetRanges("/Parts.bin", Ranges);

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
		/// Ranges are limited to the contents of the file, and ranges after the end of the file are left out. (RFC 9110, §14.1.2)
		/// </summary>
		[TestMethod]
		[DataRow("0-99", "0-16", "Contents of file.")]
		[DataRow("0-17", "0-16", "Contents of file.")]
		[DataRow("12-99", "12-16", "file.")]
		[DataRow("16-17", "16-16", ".")]
		[DataRow("0-9223372036854775807", "0-16", "Contents of file.")]
		[DataRow("12-99999999999999999999", "12-16", "file.")]
		[DataRow("-5", "12-16", "file.")]
		[DataRow("-99", "0-16", "Contents of file.")]
		[DataRow("0-7,17-99", "0-7", "Contents")]
		[DataRow("17-,-5,20-30", "12-16", "file.")]
		[DataRow("0-7,12-99", "0-7,12-16", "Contents,file.")]
		[DataRow("20-30,0-7,17-,-5,-0", "0-7,12-16", "Contents,file.")]
		public async Task Test_09_RangesPastEnd(string Ranges, string ExpectedRanges, string ExpectedContents)
		{
			using HttpResponseMessage Response = await this.GetRanges("/Page.txt", Ranges);
			Assert.AreEqual(HttpStatusCode.PartialContent, Response.StatusCode);

			string Received = await Response.Content.ReadAsStringAsync();
			string[] Intervals = ExpectedRanges.Split(',');

			if (Intervals.Length == 1)
			{
				Assert.AreEqual("bytes " + ExpectedRanges + "/17", Response.Content.Headers.ContentRange?.ToString());
				Assert.AreEqual(ExpectedContents, Received);
			}
			else
			{
				string[] Contents = ExpectedContents.Split(',');
				string[] Parts = Received.Split("Content-Range: bytes ");

				Assert.AreEqual("multipart/byteranges", Response.Content.Headers.ContentType?.MediaType);
				Assert.HasCount(Intervals.Length + 1, Parts);

				for (int i = 0; i < Intervals.Length; i++)
					Assert.StartsWith(Intervals[i] + "/17\r\n\r\n" + Contents[i] + "\r\n--", Parts[i + 1]);

				Assert.EndsWith("--\r\n", Received);
			}
		}

		/// <summary>
		/// If no part of the file is requested, the client is told how long the file is. (RFC 9110, §15.5.17)
		/// </summary>
		[TestMethod]
		[DataRow("17-", "bytes */17")]
		[DataRow("17-17", "bytes */17")]
		[DataRow("20-30", "bytes */17")]
		[DataRow("99999999999999999999-", "bytes */17")]
		[DataRow("-0", "bytes */17")]
		[DataRow("17-,20-30", "bytes */17")]
		[DataRow("-", null)]
		[DataRow("--5", null)]
		[DataRow("+5-", null)]
		[DataRow("5-3", null)]
		[DataRow("0-7,-", null)]
		public async Task Test_10_RangesNotSatisfiable(string Ranges, string ExpectedContentRange)
		{
			using HttpResponseMessage Response = await this.GetRanges("/Page.txt", Ranges);

			Assert.AreEqual(HttpStatusCode.RequestedRangeNotSatisfiable, Response.StatusCode);
			Assert.AreEqual(ExpectedContentRange, Response.Content.Headers.ContentRange?.ToString());

			// The file is closed after the response has been sent.

			string FileName = Path.Combine(this.folder, "Page.txt");

			for (int i = 0; i < 50 && IsOpen(FileName); i++)
				await Task.Delay(20);

			Assert.IsFalse(IsOpen(FileName), "File is still open.");
		}

		/// <summary>
		/// No range can describe the contents of an empty file. The range is ignored.
		/// </summary>
		[TestMethod]
		[DataRow("0-")]
		[DataRow("0-99")]
		[DataRow("-5")]
		[DataRow("0-1,3-4")]
		public async Task Test_11_RangesOfEmptyFile(string Ranges)
		{
			File.WriteAllBytes(Path.Combine(this.folder, "Empty.txt"), []);

			using HttpResponseMessage Response = await this.GetRanges("/Empty.txt", Ranges);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.IsNull(Response.Content.Headers.ContentRange);
			Assert.AreEqual(string.Empty, await Response.Content.ReadAsStringAsync());
		}

		/// <summary>
		/// Clients specify if they accept the type of the file. They do not have to accept the container used to send several ranges of it.
		/// </summary>
		[TestMethod]
		[DataRow("0-7", "text/plain", HttpStatusCode.PartialContent)]
		[DataRow("0-7,12-16", "text/plain", HttpStatusCode.PartialContent)]
		[DataRow("0-7", "image/png", HttpStatusCode.NotAcceptable)]
		[DataRow("0-7,12-16", "image/png", HttpStatusCode.NotAcceptable)]
		public async Task Test_12_Ranges_Accept(string Ranges, string Accept, HttpStatusCode ExpectedStatusCode)
		{
			using HttpResponseMessage Response = await this.GetRanges("/Page.txt", Ranges, Accept);
			Assert.AreEqual(ExpectedStatusCode, Response.StatusCode);
		}

		private static bool IsOpen(string FileName)
		{
			try
			{
				using FileStream f = File.Open(FileName, FileMode.Open, FileAccess.Read, FileShare.None);
				return false;
			}
			catch (IOException)
			{
				return true;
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

		/// <summary>
		/// Requests ranges of a file. If the server announces more bytes than it sends, the request is canceled.
		/// </summary>
		private async Task<HttpResponseMessage> GetRanges(string Resource, string Ranges, string Accept = null)
		{
			using CancellationTokenSource TimeLimit = new(10000);
			using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8081/Files" + Resource);

			Request.Headers.TryAddWithoutValidation("Range", "bytes=" + Ranges);

			if (Accept is not null)
				Request.Headers.TryAddWithoutValidation("Accept", Accept);

			return await this.client.SendAsync(Request, TimeLimit.Token);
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
