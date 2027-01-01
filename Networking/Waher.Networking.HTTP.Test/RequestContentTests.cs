using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP.Authentication;
using Waher.Script;
using Waher.Security;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Large content of requests is stored in files while it is received, but only if the request can be accepted. Otherwise, clients could
	/// fill the disk without logging in.
	/// </summary>
	[TestClass]
	public class RequestContentTests : HttpServerTestsBase
	{
		private const int MaxSizeInMemory = 1024 * 1024;
		private const int LargeSize = 3000000;
		private const string Login = "User:Password";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(20);

		private readonly List<string> filesCreated = [];
		private FileSystemWatcher watcher;
		private HttpClient client;
		private string folder;
		private string previousFolder;
		private int nrConnections;
		private int nrExecuted;

		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			this.Setup(false, "RequestContent_" + this.TestContext.TestName + ".xml", false, false, false, false);

			this.server.Register("/open", null, this.ReturnHash);
			this.server.Register("/protected", null, this.ReturnHash, new BasicAuthentication("Test", this));
			this.server.Register("/digest", null, this.ReturnHash, new DigestAuthentication("Test", this));
			this.server.Register("/session", null, this.ReturnHash, new SessionLogin());
			this.server.Register(new HttpRedirectionResource("/moved", "/open", false, false));

			// Temporary files are created in a folder of their own.

			this.folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
			Directory.CreateDirectory(this.folder);

			this.watcher = new FileSystemWatcher(this.folder);
			this.watcher.Created += (_, e) =>
			{
				lock (this.filesCreated)
				{
					this.filesCreated.Add(e.Name);
				}
			};
			this.watcher.EnableRaisingEvents = true;

			this.previousFolder = Environment.GetEnvironmentVariable(FolderVariable);
			Environment.SetEnvironmentVariable(FolderVariable, this.folder);

			this.client = this.CreateClient(null);
		}

		private HttpClient CreateClient(ICredentials Credentials)
		{
			return new HttpClient(new SocketsHttpHandler()
			{
				AllowAutoRedirect = false,
				UseCookies = false,
				Credentials = Credentials,
				Expect100ContinueTimeout = timeout,
				ConnectCallback = async (e, Cancel) =>
				{
					Socket Socket = new(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
					await Socket.ConnectAsync(e.DnsEndPoint, Cancel);
					Interlocked.Increment(ref this.nrConnections);

					return new NetworkStream(Socket, true);
				}
			})
			{
				Timeout = timeout
			};
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.client.Dispose();
			await this.Cleanup();

			Environment.SetEnvironmentVariable(FolderVariable, this.previousFolder);
			this.watcher.Dispose();
			Directory.Delete(this.folder, true);		// Fails, if a file has not been closed.
		}

		private static string FolderVariable => OperatingSystem.IsWindows() ? "TMP" : "TMPDIR";

		/// <summary>
		/// Content is received correctly, regardless of its size and how it is sent. Files are only used for large content.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_01_Received(string Version, bool SizeKnown)
		{
			int NrFiles = 0;

			foreach (int Size in new int[] { 1, 65536, 65537, MaxSizeInMemory, MaxSizeInMemory + 1, LargeSize })
			{
				foreach (string Resource in new string[] { "/open", "/protected" })
				{
					Upload Upload = new(Size, SizeKnown);

					await this.AssertReceived(Upload, this.Post(Version, Resource, Upload, Resource == "/protected" ? Login : null));

					if (Size > MaxSizeInMemory)
						NrFiles++;

					Assert.AreEqual(NrFiles, await this.GetNrFilesCreated(), Size.ToString() + " bytes");
				}
			}

			await this.AssertNothingLeft();
		}

		/// <summary>
		/// Content is not stored, if the request is refused. The client gets the error when it has sent the content, and can use the connection
		/// for other requests.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_02_Refused(string Version, bool SizeKnown)
		{
			this.server.MaxAnonymousContentSize = MaxSizeInMemory;

			foreach ((string Resource, string Login, int StatusCode) in new (string, string, int)[]
			{
				("/missing", null, 404),
				("/missing", Login, 404),
				("/protected", null, 401),
				("/protected", "User:Wrong", 401),
				("/open", null, 413),
				("/moved", null, 307)
			})
			{
				using HttpResponseMessage Refused = await this.Post(Version, Resource, new Upload(LargeSize, SizeKnown), Login);

				Assert.AreEqual(StatusCode, (int)Refused.StatusCode, Resource);
				Assert.AreEqual(StatusCode == 401, Refused.Headers.WwwAuthenticate.Count > 0);

				Upload Upload = new(1000, SizeKnown);
				await this.AssertReceived(Upload, this.Post(Version, "/open", Upload));
			}

			Assert.AreEqual(0, await this.GetNrFilesCreated());
			Assert.AreEqual(1, this.nrConnections);
			await this.AssertNothingLeft();
		}

		/// <summary>
		/// If the client waits for 100 (Continue), it does not have to send content that will be refused.
		/// </summary>
		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task Test_03_Expect(bool SizeKnown)
		{
			this.server.MaxAnonymousContentSize = MaxSizeInMemory;

			foreach ((string Resource, string Login, int StatusCode) in new (string, string, int)[]
			{
				("/missing", null, 404),
				("/protected", null, 401),
				("/protected", "User:Wrong", 401),
				("/protected", Login, 200),
				("/open", null, 413),
				("/moved", null, 307)
			})
			{
				Upload Upload = new(LargeSize, SizeKnown);
				using HttpResponseMessage Response = await this.Post("1.1", Resource, Upload, Login, "Expect: 100-continue");

				Assert.AreEqual(StatusCode, (int)Response.StatusCode, Resource);

				if (StatusCode == 200)
					Assert.AreEqual(Upload.Hash, await Response.Content.ReadAsStringAsync());
				else if (SizeKnown || StatusCode != 413)
					Assert.AreEqual(0, Upload.NrSent, Resource);
			}

			await this.AssertNothingLeft();
		}

		/// <summary>
		/// Digests can only be used once. They must be accepted, although the request is checked before the content is received, and afterwards.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true, true)]
		[DataRow("1.1", true, false)]
		[DataRow("1.1", false, true)]
		[DataRow("1.1", false, false)]
		[DataRow("2.0", false, true)]
		[DataRow("2.0", false, false)]
		public async Task Test_04_Digest(string Version, bool Expect, bool SizeKnown)
		{
			this.client.Dispose();
			this.client = this.CreateClient(new NetworkCredential("User", "Password"));

			foreach (int Size in new int[] { 2000, LargeSize })		// Up to 1 kB is sent by the client, also if the request has been refused.
			{
				Upload Upload = new(Size, SizeKnown);

				await this.AssertReceived(Upload, this.Post(Version, "/digest", Upload, null, Expect ? "Expect: 100-continue" : null));
				Assert.AreEqual(Expect ? 1 : 2, Upload.NrSent);		// The first request is refused, as it has no digest.
			}

			Assert.AreEqual(1, await this.GetNrFilesCreated());
			await this.AssertNothingLeft();
		}

		/// <summary>
		/// The size is only limited, if the client has not logged in.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_05_MaxSize(string Version, bool SizeKnown)
		{
			this.server.GetSession("LoggedIn")["AnyName"] = new User("User", "Password", []);
			this.server.GetSession("NotLoggedIn")["AnyName"] = "User";

			foreach (int Max in new int[] { 1000, 100000, 2000000 })
			{
				this.server.MaxAnonymousContentSize = Max;

				Upload Upload = new(Max, SizeKnown);
				await this.AssertReceived(Upload, this.Post(Version, "/open", Upload));

				Upload = new Upload(Max + 1, SizeKnown);
				await this.AssertReceived(Upload, this.Post(Version, "/protected", Upload, Login));
				await this.AssertReceived(Upload, this.Post(Version, "/open", Upload, null, "Cookie: HttpSessionID=LoggedIn"));

				foreach (string Cookie in new string[] { null, "Cookie: HttpSessionID=NotLoggedIn", "Cookie: HttpSessionID=Unknown" })
				{
					using HttpResponseMessage Response = await this.Post(Version, "/open", Upload, null, Cookie);

					Assert.AreEqual(413, (int)Response.StatusCode, Cookie);
					Assert.Contains("At most " + Max.ToString() + " bytes can be sent without logging in.", await Response.Content.ReadAsStringAsync());
				}
			}

			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => this.server.MaxAnonymousContentSize = -1);
			await this.AssertNothingLeft();
		}

		/// <summary>
		/// Resources can have limits of their own, and identify clients in other ways.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_06_OwnLimits(string Version, bool SizeKnown)
		{
			this.server.Register(new KeyResource("/key", this.ReturnHash));
			this.server.MaxAnonymousContentSize = 1000;
			this.server.MaxAnonymousContentStored = 0;

			Upload Upload = new(LargeSize, SizeKnown);
			await this.AssertReceived(Upload, this.Post(Version, "/key", Upload, null, "X-Key: Right"));
			Assert.AreEqual(1, await this.GetNrFilesCreated());

			using HttpResponseMessage Refused = await this.Post(Version, "/key", Upload, null, "X-Key: Wrong");
			Assert.AreEqual(403, (int)Refused.StatusCode);
			Assert.AreEqual(1, await this.GetNrFilesCreated());

			using HttpResponseMessage TooLarge = await this.Post(Version, "/key", new Upload(LargeSize + 1, SizeKnown), null, "X-Key: Right");
			Assert.AreEqual(413, (int)TooLarge.StatusCode);
			Assert.EndsWith("At most " + LargeSize.ToString() + " bytes can be sent.", await TooLarge.Content.ReadAsStringAsync());

			await this.AssertNothingLeft();
		}

		/// <summary>
		/// The number of bytes stored at the same time is also limited, for clients that have not logged in. Clients can try again later.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_07_MaxStored(string Version, bool SizeKnown)
		{
			this.server.MaxAnonymousContentStored = LargeSize + 100000;

			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);
			Upload First = new(LargeSize, SizeKnown) { WaitFor = Continue.Task };
			Task<HttpResponseMessage> FirstResponse = this.Post(Version, "/open", First);

			await this.WaitForStored(LargeSize - Upload.LastPartSize);

			using (HttpResponseMessage Refused = await this.Post(Version, "/open", new Upload(LargeSize, SizeKnown)))
			{
				Assert.AreEqual(503, (int)Refused.StatusCode);
				Assert.AreEqual(TimeSpan.FromMinutes(1), Refused.Headers.RetryAfter?.Delta);
			}

			// Small content, and clients that have logged in, are not affected.

			foreach ((string Resource, int Size) in new (string, int)[] { ("/open", MaxSizeInMemory), ("/protected", LargeSize) })
			{
				Upload Other = new(Size, SizeKnown);
				await this.AssertReceived(Other, this.Post(Version, Resource, Other, Login));
			}

			await this.WaitForStored(LargeSize - Upload.LastPartSize);
			Continue.SetResult();
			await this.AssertReceived(First, FirstResponse);
			await this.AssertNothingLeft();

			Upload Again = new(LargeSize, SizeKnown);
			await this.AssertReceived(Again, this.Post(Version, "/open", Again));

			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => this.server.MaxAnonymousContentStored = -1);
			await this.AssertNothingLeft();
		}

		/// <summary>
		/// Content is removed, if the client does not send all of it.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_08_Interrupted(string Version, bool SizeKnown)
		{
			foreach (string Resource in new string[] { "/open", "/protected", "/missing" })
			{
				using CancellationTokenSource Cancel = new();
				Upload Upload = new(LargeSize, SizeKnown) { WaitFor = Task.Delay(Timeout.Infinite, Cancel.Token) };
				Task<HttpResponseMessage> Response = this.Post(Version, Resource, Upload, Resource == "/protected" ? Login : null, null, Cancel.Token);

				await Upload.PartSent.Task.WaitAsync(timeout);

				if (Resource != "/missing")
					await this.WaitForFiles(1);

				if (Resource == "/open")
					await this.WaitForStored(LargeSize - Upload.LastPartSize);

				Cancel.Cancel();

				await Assert.ThrowsAsync<OperationCanceledException>(() => Response);
				await this.AssertNothingLeft();
			}

			Assert.AreEqual(0, this.nrExecuted);
			Assert.AreEqual(2, await this.GetNrFilesCreated());
		}

		/// <summary>
		/// If many clients send content at the same time, it is moved from memory to files, also if it is small.
		/// </summary>
		[TestMethod]
		public async Task Test_09_ManyClients()
		{
			const int NrClients = 150;

			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);
			Upload[] Uploads = [.. Enumerable.Range(1, NrClients).Select(_ => new Upload(1000000, true) { WaitFor = Continue.Task })];
			Task<HttpResponseMessage>[] Responses = [.. Uploads.Select(Upload => this.Post("1.1", "/open", Upload))];

			// 128 MB can be kept in memory.

			for (DateTime Start = DateTime.UtcNow; this.NrFiles < NrClients - 135; await Task.Delay(50))
				Assert.IsLessThan(timeout, DateTime.UtcNow - Start, "Files: " + this.NrFiles.ToString());

			Assert.IsLessThan(NrClients - 100, this.NrFiles);
			Assert.IsGreaterThan(0, this.server.AnonymousContentStored);

			Continue.SetResult();

			for (int i = 0; i < NrClients; i++)
				await this.AssertReceived(Uploads[i], Responses[i]);

			await this.AssertNothingLeft();
		}

		/// <summary>
		/// The size of files is not limited, if a folder accepts them. If it does not, their content is not stored.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_10_Folders(string Version, bool SizeKnown)
		{
			string Files = Path.Combine(this.folder, "Files");
			Directory.CreateDirectory(Files);

			this.server.Register(new HttpFolderResource("/accepts", Files, true, false, true, false));
			this.server.Register(new HttpFolderResource("/refuses", Files, false, false, true, false));
			this.server.MaxAnonymousContentSize = 1000;

			int NrFiles = await this.GetNrFilesCreated();
			Upload Upload = new(LargeSize, SizeKnown);

			using HttpResponseMessage Refused = await this.Send(HttpMethod.Put, Version, "/refuses/File.bin", Upload);
			Assert.AreEqual(405, (int)Refused.StatusCode);
			Assert.AreEqual(NrFiles, await this.GetNrFilesCreated());

			using HttpResponseMessage Accepted = await this.Send(HttpMethod.Put, Version, "/accepts/File.bin", Upload);
			Assert.AreEqual(201, (int)Accepted.StatusCode);
			Assert.AreEqual(Upload.Hash, Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(Path.Combine(Files, "File.bin")))));

			await this.AssertNothingLeft();
		}

		/// <summary>
		/// If the user logs out while the content is received, the request is not executed.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_11_LoggedOut(string Version, bool SizeKnown)
		{
			foreach (bool LogOut in new bool[] { false, true })
			{
				this.server.GetSession("1")["User"] = new User("User", "Password", []);

				TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);
				Upload Upload = new(LargeSize, SizeKnown) { WaitFor = Continue.Task };
				Task<HttpResponseMessage> Response = this.Post(Version, "/session", Upload, null, "Cookie: HttpSessionID=1");

				await this.WaitForFiles(1);
				Assert.AreEqual(0, this.server.AnonymousContentStored);

				if (LogOut)
					this.server.GetSession("1").Remove("User");

				Continue.SetResult();

				if (LogOut)
					Assert.AreEqual(401, (int)(await Response).StatusCode);
				else
					await this.AssertReceived(Upload, Response);

				Assert.AreEqual(1, this.nrExecuted);
				await this.AssertNothingLeft();
			}
		}

		/// <summary>
		/// A request with large content and an Idempotency-Key is executed once. The content is included in the comparison.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_12_IdempotencyKey(string Version, bool SizeKnown)
		{
			const string Key = "Idempotency-Key: \"1\"";

			Upload Upload = new(LargeSize, SizeKnown);

			for (int i = 0; i < 2; i++)
				await this.AssertReceived(Upload, this.Post(Version, "/protected", Upload, Login, Key));

			Assert.AreEqual(1, this.nrExecuted);

			using HttpResponseMessage Other = await this.Post(Version, "/protected", new Upload(LargeSize, SizeKnown), Login, Key);

			Assert.AreEqual(422, (int)Other.StatusCode);
			Assert.AreEqual(1, this.nrExecuted);
			await this.AssertNothingLeft();
		}

		/// <summary>
		/// Large content can be sent through a proxy. The other server decides, if it is accepted.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_13_Proxy(string Version, bool SizeKnown)
		{
			this.server.Register(new KeyResource("/key", this.ReturnHash));
			this.server.Register(new HttpReverseProxyResource("/proxy", "localhost", 8081, "/key", false, timeout));
			this.server.MaxAnonymousContentSize = 1000;

			Upload Upload = new(LargeSize, SizeKnown);
			await this.AssertReceived(Upload, this.Post(Version, "/proxy", Upload, null, "X-Key: Right"));

			using HttpResponseMessage Refused = await this.Post(Version, "/proxy", Upload, null, "X-Key: Wrong");
			Assert.AreEqual(403, (int)Refused.StatusCode);

			await this.AssertNothingLeft();
		}

		/// <summary>
		/// The size of a chunk must not be mistaken for another one, if it is larger than what the server can handle.
		/// </summary>
		[TestMethod]
		[DataRow("80000000")]
		[DataRow("100000000")]
		[DataRow("100000005")]
		[DataRow("FFFFFFFFFFFFFFFFFFFF")]
		public async Task Test_14_ChunkSize(string Size)
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send("POST /open HTTP/1.1\r\nHost: localhost\r\nTransfer-Encoding: chunked\r\n\r\n" + Size + "\r\nHello\r\n0\r\n\r\n");

			Assert.AreEqual(400, (await Connection.ReadResponse()).Key);
			await Connection.AssertClosed();
			Assert.AreEqual(0, this.nrExecuted);
		}

		/// <summary>
		/// Content posted to a page is kept in the session, until the page uses it. What clients that have not logged in have left there, is
		/// removed when enough has been posted after it.
		/// </summary>
		[TestMethod]
		[DataRow(null, 3)]
		[DataRow(Login, 5)]
		public async Task Test_15_PostedToPages(string Login, int NrKept)
		{
			string Folder = Path.Combine(this.folder, "Pages");
			List<(string, Upload)> Posted = [];

			Directory.CreateDirectory(Folder);
			await File.WriteAllTextAsync(Path.Combine(Folder, "Page." + ScriptPage.FileExtension), "Posted");
			HttpFolderResource.ProtectContentType(ScriptPage.ContentType);
			this.server.Register(new HttpFolderResource(string.Empty, Folder, false, false, true, true, Login is null ? [] : [new BasicAuthentication("Test", this)]));

			for (int i = 0; i < 5; i++)
			{
				Upload Upload = new(20 * MaxSizeInMemory, true);
				using HttpResponseMessage Response = await this.Post("1.1", "/Page.scriptpage", Upload, Login, "Referer: http://localhost:8081/Page.scriptpage");

				Assert.AreEqual(303, (int)Response.StatusCode);

				Posted.Add((Response.Headers.GetValues("Set-Cookie").First().Split(';')[0], Upload));
			}

			for (int i = 0; i < 5; i++)
			{
				(string Cookie, Upload Upload) = Posted[i];
				using HttpResponseMessage Response = await this.Send(HttpMethod.Get, "1.1", "/Page.scriptpage", null, Login, "Cookie: " + Cookie);
				byte[] Content = await Response.Content.ReadAsByteArrayAsync();

				Assert.AreEqual(200, (int)Response.StatusCode);

				if (i < 5 - NrKept)
					Assert.IsEmpty(Content);
				else
					Assert.AreEqual(Upload.Hash, Convert.ToHexString(SHA256.HashData(Content)));
			}

			await this.AssertNothingLeft();
		}

		private async Task ReturnHash(HttpRequest Request, HttpResponse Response)
		{
			Interlocked.Increment(ref this.nrExecuted);

			Assert.AreEqual(Request.ContentSize, Request.DataStream.Length);
			Assert.IsNull(Request.ContentError);

			await Response.Return(Convert.ToHexString(await SHA256.HashDataAsync(Request.DataStream)));
		}

		private Task<HttpResponseMessage> Post(string Version, string Resource, Upload Upload, string Login = null, string HeaderField = null,
			CancellationToken Cancel = default)
		{
			return this.Send(HttpMethod.Post, Version, Resource, Upload, Login, HeaderField, Cancel);
		}

		private async Task<HttpResponseMessage> Send(HttpMethod Method, string Version, string Resource, Upload Upload, string Login = null,
			string HeaderField = null, CancellationToken Cancel = default)
		{
			using HttpRequestMessage Request = new(Method, "http://localhost:8081" + Resource)
			{
				Version = new Version(Version),
				VersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Content = Upload
			};

			if (Login is not null)
				Request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(Login)));

			if (HeaderField is not null)
			{
				int i = HeaderField.IndexOf(": ");
				Request.Headers.Add(HeaderField[..i], HeaderField[(i + 2)..]);
			}

			return await this.client.SendAsync(Request, Cancel);
		}

		private async Task AssertReceived(Upload Upload, Task<HttpResponseMessage> ResponseTask)
		{
			using HttpResponseMessage Response = await ResponseTask;
			string Text = await Response.Content.ReadAsStringAsync();

			Assert.AreEqual(200, (int)Response.StatusCode, Text);
			Assert.AreEqual(Upload.Hash, Text);
		}

		private int NrFiles => Directory.GetFiles(this.folder).Length;

		private async Task WaitForFiles(int NrFiles)
		{
			for (int i = 0; i < 100 && this.NrFiles != NrFiles; i++)
				await Task.Delay(50);

			Assert.AreEqual(NrFiles, this.NrFiles);
		}

		private async Task WaitForStored(long NrBytes)
		{
			for (int i = 0; i < 100 && this.server.AnonymousContentStored != NrBytes; i++)
				await Task.Delay(50);

			Assert.AreEqual(NrBytes, this.server.AnonymousContentStored);
		}

		private async Task AssertNothingLeft()
		{
			await this.WaitForFiles(0);
			await this.WaitForStored(0);
		}

		/// <summary>
		/// Gets the number of temporary files that have been created, including the ones that have been deleted.
		/// </summary>
		private async Task<int> GetNrFilesCreated()
		{
			// Events are received in the order the files were created.

			string Last = Path.Combine(this.folder, Guid.NewGuid().ToString() + ".last");
			await File.WriteAllTextAsync(Last, string.Empty);

			for (DateTime Start = DateTime.UtcNow; ; await Task.Delay(5))
			{
				lock (this.filesCreated)
				{
					if (this.filesCreated.Contains(Path.GetFileName(Last)))
					{
						File.Delete(Last);
						return this.filesCreated.Count(FileName => !FileName.EndsWith(".last"));
					}
				}

				Assert.IsLessThan(timeout, DateTime.UtcNow - Start);
			}
		}

		/// <summary>
		/// Content sent in two parts. The same content can be sent several times.
		/// </summary>
		private class Upload : HttpContent
		{
			public const int LastPartSize = 1000;

			private static int nrCreated = 0;

			private readonly byte[] data;
			private readonly bool sizeKnown;

			public Upload(int Size, bool SizeKnown)
			{
				this.data = new byte[Size];
				new Random(Interlocked.Increment(ref nrCreated)).NextBytes(this.data);
				this.sizeKnown = SizeKnown;
				this.Hash = Convert.ToHexString(SHA256.HashData(this.data));
				this.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
			}

			public string Hash { get; }

			/// <summary>
			/// Completed, when all but the last part has been sent.
			/// </summary>
			public TaskCompletionSource PartSent { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

			/// <summary>
			/// The last part is sent, when this task has been completed.
			/// </summary>
			public Task WaitFor { get; set; } = Task.CompletedTask;

			/// <summary>
			/// Number of times the client has started to send the content.
			/// </summary>
			public int NrSent { get; private set; }

			protected override async Task SerializeToStreamAsync(Stream Stream, TransportContext Context)
			{
				int Split = Math.Max(0, this.data.Length - LastPartSize);

				this.NrSent++;

				await Stream.WriteAsync(this.data.AsMemory(0, Split));
				await Stream.FlushAsync();
				this.PartSent.TrySetResult();

				await this.WaitFor;
				await Stream.WriteAsync(this.data.AsMemory(Split));
			}

			protected override bool TryComputeLength(out long Length)
			{
				Length = this.data.Length;
				return this.sizeKnown;
			}

			protected override void Dispose(bool Disposing)
			{
				// The content can be sent again.
			}
		}

		/// <summary>
		/// Resource that identifies clients by a key.
		/// </summary>
		private class KeyResource(string ResourceName, HttpMethodHandler Handler) : HttpSynchronousResource(ResourceName), IHttpPostMethod
		{
			public override bool HandlesSubPaths => false;
			public override bool UserSessions => false;
			public bool AllowsPOST => true;

			public override long GetMaxContentSize(HttpRequest Request, ref bool KnownClient)
			{
				if (Request.Header["X-Key"] != "Right")
					throw new ForbiddenException(Request, "Wrong key.");

				KnownClient = true;
				return LargeSize;
			}

			public Task POST(HttpRequest Request, HttpResponse Response)
			{
				return Handler(Request, Response);
			}
		}

		/// <summary>
		/// Requires that the user has logged in, in the session.
		/// </summary>
		private class SessionLogin : HttpAuthenticationScheme
		{
			public override string DisplayName => "Session";
			public override bool UserSessions => true;

			public override string[] GetChallenges(HttpRequest Request)
			{
				return ["Session"];
			}

			public override Task<IUser> IsAuthenticated(HttpRequest Request)
			{
				return Task.FromResult(Request.Session.TryGetVariable("User", out Variable v) ? v.ValueObject as IUser : null);
			}
		}
	}
}
