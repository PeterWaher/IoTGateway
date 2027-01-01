using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP.Brotli;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Static content is only compressed once. The compressed content is saved, and used in other responses. Clients must always receive all of
	/// the content, also when it is requested by several clients at the same time, when a response is interrupted, or when the compressed content
	/// cannot be saved.
	/// </summary>
	[TestClass]
	public class PrecompressedContentTests : HttpServerTestsBase
	{
		private const string ETag = "TestETag";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);
		private static readonly string content = CreateContent(0);
		private static readonly byte[] binaryContent = Encoding.UTF8.GetBytes(content);

		private DirectoryInfo folder;
		private string filesFolder;
		private string compressedFolder;
		private HttpClient client;

		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			this.Setup(false, "Precompressed_" + this.TestContext.TestName + ".xml", false, false, false, true);

			this.folder = Directory.CreateTempSubdirectory();
			this.filesFolder = this.folder.CreateSubdirectory("Files").FullName;
			this.compressedFolder = Path.Combine(this.folder.FullName, "Brotli");

			BrotliContentEncoding.Init(this.folder.FullName);

			this.server.Register(new HttpFolderResource("/files", this.filesFolder, false, false, true, false));
			this.client = new HttpClient();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.client.Dispose();
			await this.Cleanup();

			// Other tests do not save compressed content.

			typeof(BrotliContentEncoding).GetField("brotliFolder", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, null);

			this.folder.Delete(true);
		}

		private static string CreateContent(int Seed)
		{
			Random Random = new(Seed);
			StringBuilder Result = new();

			for (int i = 0; i < 2000; i++)
				Result.Append("Value ").Append(i).Append(": ").Append(Random.Next()).Append('\n');

			return Result.ToString();
		}

		private async Task<HttpResponseMessage> Send(string Version, string Resource, RangeHeaderValue Range = null, HttpMethod Method = null)
		{
			using HttpRequestMessage Request = new(Method ?? HttpMethod.Get, "http://localhost:8081" + Resource)
			{
				Version = new Version(Version),
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			Request.Headers.AcceptEncoding.ParseAdd("br");
			Request.Headers.Range = Range;

			return await this.client.SendAsync(Request).WaitAsync(timeout);
		}

		private async Task AssertContent(string Version, string Resource, string Expected, string Case)
		{
			using HttpResponseMessage Response = await this.Send(Version, Resource);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode, Case);
			Assert.AreEqual("br", Response.Content.Headers.ContentEncoding.Single(), Case);

			using BrotliStream Decoder = new(await Response.Content.ReadAsStreamAsync(), CompressionMode.Decompress);
			using StreamReader Reader = new(Decoder);
			string Received = await Reader.ReadToEndAsync();

			if (Received != Expected)
				Assert.Fail(Case + ": Received " + Received.Length.ToString() + " of " + Expected.Length.ToString() + " characters.");
		}

		/// <summary>
		/// Registers a resource with static content.
		/// </summary>
		/// <param name="ETag">ETag of content, or null if none.</param>
		/// <param name="BeforeContent">Is called before anything has been written.</param>
		/// <param name="HalfWay">Is called when the client has received half of the content.</param>
		private void Register(string ETag, Action BeforeContent = null, Action HalfWay = null)
		{
			this.server.Register("/static", async (_, Response) =>
			{
				Response.ContentType = "text/plain";
				Response.ContentLength = binaryContent.Length;

				if (ETag is not null)
					Response.SetHeader("ETag", ETag);

				BeforeContent?.Invoke();

				int Half = binaryContent.Length / 2;

				await Response.Write(true, binaryContent, 0, Half);
				await Response.Flush(false);

				HalfWay?.Invoke();

				await Response.Write(true, binaryContent, Half, binaryContent.Length - Half);
			});
		}

		/// <summary>
		/// Several clients request files that have not been compressed yet, at the same time.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_01_SameTime(string Version)
		{
			const int NrFiles = 100;

			for (int i = 0; i < NrFiles; i++)
			{
				string Resource = "/files/" + i.ToString() + ".txt";
				string Content = CreateContent(i);

				File.WriteAllText(Path.Combine(this.filesFolder, i.ToString() + ".txt"), Content);

				for (int Round = 1; Round <= 2; Round++)
				{
					string Case = Resource + ", round " + Round.ToString();

					await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => this.AssertContent(Version, Resource, Content, Case)));
				}
			}

			Assert.HasCount(NrFiles, Directory.GetFiles(this.compressedFolder));
		}

		/// <summary>
		/// A response is interrupted, when a part of the content has been compressed and sent.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_02_Interrupted(string Version)
		{
			bool Fail = true;

			this.Register(ETag, null, () =>
			{
				if (Fail)
					throw new Exception("Failed.");
			});

			await Assert.ThrowsAsync<HttpRequestException>(() => this.Send(Version, "/static"));

			Fail = false;

			await this.AssertContent(Version, "/static", content, "After interrupted response");
			await this.AssertContent(Version, "/static", content, "After complete response");
		}

		/// <summary>
		/// An error is returned, instead of the content.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_03_Error(string Version)
		{
			bool Fail = true;

			this.Register(ETag, () =>
			{
				if (Fail)
					throw new Exception(new string('x', 1000));
			});

			using HttpResponseMessage Response = await this.Send(Version, "/static");
			Assert.AreEqual(HttpStatusCode.InternalServerError, Response.StatusCode);

			Fail = false;

			await this.AssertContent(Version, "/static", content, "After error");
		}

		/// <summary>
		/// Parts of a file are requested, before and after it has been compressed.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_04_Parts(string Version)
		{
			File.WriteAllText(Path.Combine(this.filesFolder, "Parts.txt"), content);

			for (int Round = 1; Round <= 2; Round++)
			{
				string Case = "Round " + Round.ToString();

				using HttpResponseMessage Response = await this.Send(Version, "/files/Parts.txt", new RangeHeaderValue(1000, 2999));

				Assert.AreEqual(HttpStatusCode.PartialContent, Response.StatusCode, Case);
				Assert.IsEmpty(Response.Content.Headers.ContentEncoding, Case);
				Assert.AreEqual(2000, Response.Content.Headers.ContentLength, Case);
				Assert.AreEqual(content.Substring(1000, 2000), await Response.Content.ReadAsStringAsync(), Case);

				await this.AssertContent(Version, "/files/Parts.txt", content, Case);
			}
		}

		/// <summary>
		/// The compressed content cannot be saved.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", "TestETag", true)]
		[DataRow("1.1", "W/\"TestETag\"", false)]
		[DataRow("2.0", "TestETag", true)]
		[DataRow("2.0", "W/\"TestETag\"", false)]
		public async Task Test_05_NotSaved(string Version, string ETag, bool FolderDeleted)
		{
			if (FolderDeleted)
				Directory.Delete(this.compressedFolder);

			this.Register(ETag);

			await this.AssertContent(Version, "/static", content, "First");
			await this.AssertContent(Version, "/static", content, "Second");
		}

		/// <summary>
		/// Content that cannot be identified is not saved. Responses must not disturb each other.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_06_NoETag(string Version)
		{
			this.Register(null);

			for (int i = 0; i < 20; i++)
				await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => this.AssertContent(Version, "/static", content, "Without ETag")));

			Assert.IsEmpty(Directory.GetFiles(this.compressedFolder));
		}

		/// <summary>
		/// Compressed content is deleted, for being old, while it is being requested.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_07_Deleted(string Version)
		{
			using CancellationTokenSource Done = new();
			int NrDeleted = 0;

			this.Register(ETag);

			Task Deletion = Task.Run(() =>
			{
				while (!Done.IsCancellationRequested)
				{
					foreach (string FileName in Directory.GetFiles(this.compressedFolder, ETag + ".brotli"))
					{
						try
						{
							File.Delete(FileName);
							NrDeleted++;
						}
						catch (IOException)
						{
							// Another response is just saving the content.
						}
					}
				}
			});

			try
			{
				for (int i = 0; i < 100; i++)
					await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => this.AssertContent(Version, "/static", content, "While deleting")));
			}
			finally
			{
				Done.Cancel();
				await Deletion;
			}

			Assert.IsGreaterThan(0, NrDeleted);
		}

		/// <summary>
		/// Earlier versions could leave incomplete files. They are not used.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_08_EarlierVersions(string Version)
		{
			File.WriteAllBytes(Path.Combine(this.compressedFolder, ETag + ".br"), []);

			this.Register(ETag);

			await this.AssertContent(Version, "/static", content, "First");
			await this.AssertContent(Version, "/static", content, "Second");
		}

		/// <summary>
		/// The client only requests the header. The file with the compressed content must not be kept open.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_09_Head(string Version)
		{
			this.Register(ETag);
			await this.AssertContent(Version, "/static", content, "GET");

			string FileName = Directory.GetFiles(this.compressedFolder).Single();

			using HttpResponseMessage Response = await this.Send(Version, "/static", null, HttpMethod.Head);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual(new FileInfo(FileName).Length, Response.Content.Headers.ContentLength);

			for (int i = 0; i < 50 && IsOpen(FileName); i++)
				await Task.Delay(20);

			Assert.IsFalse(IsOpen(FileName), "File is still open.");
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
	}
}
