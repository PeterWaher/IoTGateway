using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP;
using Waher.Networking.HTTP.Authentication;
using Waher.Networking.XMPP.HTTPX;
using Waher.Security;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Large content of requests is sent in chunks over XMPP. It is stored in files while it is received, but only if the request can be
	/// accepted. Chunks can arrive in any order, also before the request.
	/// </summary>
	[TestClass]
	public class HttpxRequestContentTests : IUserSource
	{
		private const string Server = "server@example.org/s";
		private const string Client = "client@example.org/a";
		private const int ChunkSize = 50000;
		private const int MaxSizeInMemory = 1024 * 1024;
		private const int LargeSize = 3000000;

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(20);

		private readonly NestingTests.TestTransport serverTransport = new();
		private readonly NestingTests.TestTransport clientTransport = new();
		private readonly List<string> filesCreated = [];
		private readonly List<string> sent = [];        // Stanzas sent by the client.
		private readonly object synchObj = new();
		private Task lastResponse = Task.CompletedTask;
		private XmppClient serverConnection;
		private XmppClient clientConnection;
		private HttpServer webServer;
		private HttpxServer httpxServer;
		private HttpxClient httpxClient;
		private FileSystemWatcher watcher;
		private string folder;
		private string previousFolder;
		private int nrExecuted;

		[TestInitialize]
		public void TestInitialize()
		{
			this.serverTransport.OnTextSent += (_, Xml) =>
			{
				lock (this.synchObj)
				{
					this.lastResponse = this.lastResponse.ContinueWith((_) => this.clientTransport.Receive(Xml), TaskScheduler.Default).Unwrap();
				}

				return Task.FromResult(true);
			};

			this.clientTransport.OnTextSent += (_, Xml) =>
			{
				this.sent.Add(Xml);
				return Task.FromResult(true);
			};

			this.serverConnection = Connect(this.serverTransport, Server);
			this.clientConnection = Connect(this.clientTransport, Client);

			this.webServer = new HttpServer([], [], null);
			this.webServer.Register("/open", null, this.ReturnHash);
			this.webServer.Register("/protected", null, this.ReturnHash, new BasicAuthentication("Test", this));
			this.webServer.Register(new HttpRedirectionResource("/moved", "/open", false, false));

			this.httpxServer = new HttpxServer(this.serverConnection, this.webServer, 4096);
			this.httpxClient = new HttpxClient(this.clientConnection, ChunkSize);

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
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.httpxClient.Dispose();
			this.httpxServer.Dispose();

			await this.webServer.DisposeAsync();
			await this.clientConnection.DisposeAsync();
			await this.serverConnection.DisposeAsync();

			Environment.SetEnvironmentVariable(FolderVariable, this.previousFolder);
			this.watcher.Dispose();
			Directory.Delete(this.folder, true);        // Fails, if a file has not been closed.
		}

		private static string FolderVariable => OperatingSystem.IsWindows() ? "TMP" : "TMPDIR";

		/// <summary>
		/// Content is received correctly, regardless of its size. Files are only used for large content. The size is only limited, if the
		/// client has not logged in.
		/// </summary>
		[TestMethod]
		public async Task Test_01_Received()
		{
			int NrFiles = 0;

			foreach (int Size in new int[] { 1, ChunkSize - 1, ChunkSize, ChunkSize + 1, MaxSizeInMemory, MaxSizeInMemory + 1, LargeSize })
			{
				byte[] Content = Create(Size);

				this.webServer.MaxAnonymousContentSize = Size;
				AssertReceived(Content, await this.Post("/open", Content));

				this.webServer.MaxAnonymousContentSize = 0;
				AssertReceived(Content, await this.Post("/protected", Content, null, Login("Password")));

				if (Size > MaxSizeInMemory)
					NrFiles += 2;

				Assert.AreEqual(NrFiles, await this.GetNrFilesCreated(), Size.ToString() + " bytes");
			}

			await this.AssertNothingLeft();
		}

		/// <summary>
		/// Content is not stored, if the request is refused. The client gets the error when it has sent the content.
		/// </summary>
		[TestMethod]
		public async Task Test_02_Refused()
		{
			byte[] Content = Create(LargeSize);
			this.webServer.MaxAnonymousContentSize = MaxSizeInMemory;

			foreach ((string Resource, string Password, int StatusCode, string Text) in new (string, string, int, string)[]
			{
				("/missing", null, 404, null),
				("/protected", null, 401, null),
				("/protected", "Wrong", 401, null),
				("/open", null, 413, "At most 1 MB can be sent without logging in."),
				("/moved", null, 307, null)
			})
			{
				Answer Answer = await this.Post(Resource, Content, null, Password is null ? [] : [Login(Password)]);

				Assert.AreEqual(StatusCode, Answer.StatusCode, Resource);
				Assert.AreEqual(StatusCode == 401, Answer.Headers.ContainsKey("WWW-Authenticate"));

				if (Text is not null)
					Assert.Contains(Text, Encoding.UTF8.GetString(Answer.Content));
			}

			Assert.AreEqual(0, this.nrExecuted);
			Assert.AreEqual(0, await this.GetNrFilesCreated());
			await this.AssertNothingLeft();
		}

		/// <summary>
		/// The content is correct, regardless of the order in which the request and the chunks are received.
		/// </summary>
		[TestMethod]
		[DataRow("Last chunk first")]
		[DataRow("First chunk last")]
		[DataRow("Reversed")]
		[DataRow("Request last")]
		[DataRow("Request in the middle")]
		[DataRow("Request last, chunks reversed")]
		[DataRow("Every chunk twice")]
		[DataRow("Random")]
		public async Task Test_03_Order(string Order)
		{
			foreach (int Size in new int[] { 120000, LargeSize })
			{
				byte[] Content = Create(Size);

				AssertReceived(Content, await this.Post("/open", Content, (Stanzas) =>
				{
					string Request = Stanzas[0];
					string[] Chunks = Stanzas[1..];

					return Order switch
					{
						"Last chunk first" => [Request, Chunks[^1], .. Chunks[..^1]],
						"First chunk last" => [Request, .. Chunks[1..], Chunks[0]],
						"Reversed" => [Request, .. Chunks.Reverse()],
						"Request last" => [.. Chunks, Request],
						"Request in the middle" => [.. Chunks[..(Chunks.Length / 2)], Request, .. Chunks[(Chunks.Length / 2)..]],
						"Request last, chunks reversed" => [.. Chunks.Reverse(), Request],
						"Every chunk twice" => [Request, .. Chunks.SelectMany(Chunk => new string[] { Chunk, Chunk })],
						_ => [.. Stanzas.OrderBy(_ => Random.Shared.Next())]
					};
				}));
			}

			Assert.AreEqual(2, this.nrExecuted);
			await this.AssertNothingLeft();
		}

		/// <summary>
		/// Chunks that cannot be processed yet, are kept in memory. If there are too many, the request is refused. Afterwards, their memory is
		/// available for other requests.
		/// </summary>
		[TestMethod]
		[DataRow(true, "Chunks are missing.")]
		[DataRow(false, "Too much content was received in advance.")]
		public async Task Test_04_TooManyWaiting(bool RequestFirst, string Text)
		{
			this.httpxClient.Dispose();
			this.httpxClient = new HttpxClient(this.clientConnection, 1000000);

			for (int i = 0; i < 5; i++)     // 32 MB can wait in every stream, 128 MB in total.
			{
				Answer Answer = await this.Post("/open", Create(1500000), (Stanzas) =>
				{
					IEnumerable<string> Chunks = Enumerable.Range(1, 34).Select(Nr => Stanzas[1].Replace(" nr='0'", " nr='" + Nr.ToString() + "'"));

					return RequestFirst ? Chunks.Prepend(Stanzas[0]) : Chunks.Append(Stanzas[0]);
				});

				Assert.AreEqual(400, Answer.StatusCode);
				Assert.Contains(Text, Encoding.UTF8.GetString(Answer.Content));
			}

			Assert.AreEqual(0, this.nrExecuted);

			byte[] Content = Create(LargeSize);
			AssertReceived(Content, await this.Post("/open", Content, (Stanzas) => Stanzas.Reverse()));
			await this.AssertNothingLeft();
		}

		/// <summary>
		/// If the client starts again, the content it sent before is removed.
		/// </summary>
		[TestMethod]
		public async Task Test_05_Restarted()
		{
			byte[] Content = Create(LargeSize);

			AssertReceived(Content, await this.Post("/open", Content, (Stanzas) => [.. Stanzas[..^1], .. Stanzas]));

			Assert.AreEqual(1, this.nrExecuted);
			Assert.AreEqual(2, await this.GetNrFilesCreated());
			await this.AssertNothingLeft();
		}

		/// <summary>
		/// The number of bytes stored at the same time is limited, for clients that have not logged in. Clients can try again later.
		/// </summary>
		[TestMethod]
		public async Task Test_06_MaxStored()
		{
			byte[] Content = Create(LargeSize);

			for (int i = 0; i < 2; i++)
			{
				this.webServer.MaxAnonymousContentStored = LargeSize - 1;

				Answer Answer = await this.Post("/open", Content);
				Assert.AreEqual(503, Answer.StatusCode);
				Assert.AreEqual("60", Answer.Headers["Retry-After"]);
				AssertReceived(Content, await this.Post("/protected", Content, null, Login("Password")));

				this.webServer.MaxAnonymousContentStored = LargeSize;
				AssertReceived(Content, await this.Post("/open", Content));
			}

			await this.AssertNothingLeft();
		}

		/// <summary>
		/// A request with large content and an Idempotency-Key is executed once. The content is included in the comparison.
		/// </summary>
		[TestMethod]
		public async Task Test_07_IdempotencyKey()
		{
			HttpField Key = new("Idempotency-Key", "\"1\"");
			byte[] Content = Create(LargeSize);

			for (int i = 0; i < 2; i++)
				AssertReceived(Content, await this.Post("/open", Content, null, Key));

			Content[^1]++;
			Assert.AreEqual(422, (await this.Post("/open", Content, null, Key)).StatusCode);
			Assert.AreEqual(1, this.nrExecuted);
			await this.AssertNothingLeft();
		}

		public Task<IUser> TryGetUser(string UserName)
		{
			return Task.FromResult<IUser>(UserName == "User" ? new TestUser() : null);
		}

		private class TestUser : IUser
		{
			public string UserName => "User";
			public string FederatedUserName => "User";
			public string FriendlyName => "User";
			public string PasswordHash => "Password";
			public string PasswordHashType => string.Empty;
			public bool HasPrivilege(string Privilege) => false;
		}

		private static HttpField Login(string Password)
		{
			return new HttpField("Authorization", "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("User:" + Password)));
		}

		private async Task ReturnHash(HttpRequest Request, HttpResponse Response)
		{
			Interlocked.Increment(ref this.nrExecuted);

			Assert.AreEqual(Request.ContentSize, Request.DataStream.Length);
			Assert.IsNull(Request.ContentError);

			await Response.Return(Convert.ToHexString(await SHA256.HashDataAsync(Request.DataStream)));
		}

		private static byte[] Create(int Size)
		{
			byte[] Result = new byte[Size];
			Random.Shared.NextBytes(Result);
			return Result;
		}

		private class Answer
		{
			public int StatusCode;
			public Dictionary<string, string> Headers = [];
			public byte[] Content;
		}

		private static void AssertReceived(byte[] Content, Answer Answer)
		{
			string Text = Encoding.UTF8.GetString(Answer.Content);

			Assert.AreEqual(200, Answer.StatusCode, Text);
			Assert.AreEqual(Convert.ToHexString(SHA256.HashData(Content)), Text);
		}

		/// <summary>
		/// Sends a request, and waits for the response.
		/// </summary>
		/// <param name="Resource">Resource</param>
		/// <param name="Content">Content</param>
		/// <param name="Order">Changes the stanzas received by the server. The first is the request, the others are the chunks.</param>
		/// <param name="Headers">Header fields</param>
		private async Task<Answer> Post(string Resource, byte[] Content, Func<string[], IEnumerable<string>> Order = null, params HttpField[] Headers)
		{
			TaskCompletionSource<bool> Done = new(TaskCreationOptions.RunContinuationsAsynchronously);
			MemoryStream Received = new();
			Answer Result = new();

			this.sent.Clear();

			await this.httpxClient.POST(Server, Resource, Content, "application/octet-stream", (_, e) =>
			{
				Result.StatusCode = e.StatusCode;

				if (e.HttpResponse is not null)
				{
					foreach (KeyValuePair<string, string> P in e.HttpResponse.GetHeaders())
						Result.Headers[P.Key] = P.Value;
				}

				if (e.Data is not null)
					Received.Write(e.Data, 0, e.Data.Length);

				if (!e.HasData || e.Data is not null)
					Done.TrySetResult(true);

				return Task.CompletedTask;
			}, (_, e) =>
			{
				Received.Write(e.Data, 0, e.Data.Length);

				if (e.Last)
					Done.TrySetResult(e.Ok);

				return Task.CompletedTask;
			}, null, Headers);

			string[] Stanzas = [.. this.sent];

			foreach (string Xml in Order?.Invoke(Stanzas) ?? Stanzas)
				await this.serverTransport.Receive(Xml);

			Assert.IsTrue(await Done.Task.WaitAsync(timeout));
			Result.Content = Received.ToArray();

			return Result;
		}

		private async Task AssertNothingLeft()
		{
			for (int i = 0; i < 100 && (Directory.GetFiles(this.folder).Length > 0 || this.webServer.AnonymousContentStored > 0); i++)
				await Task.Delay(50);

			Assert.IsEmpty(Directory.GetFiles(this.folder));
			Assert.AreEqual(0, this.webServer.AnonymousContentStored);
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

		private static XmppClient Connect(NestingTests.TestTransport Transport, string FullJid)
		{
			return new XmppClient(Transport, XmppState.Connected, "<stream:stream xmlns='jabber:client' xmlns:stream='http://etherx.jabber.org/streams'>",
				"</stream:stream>", FullJid, typeof(HttpxRequestContentTests).Assembly)
			{
				SendFromAddress = true
			};
		}
	}
}
