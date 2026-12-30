using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Responses that cannot be completed, when the client has already received the header. It is then too late to return an error. The client
	/// must not mistake what it has received for being complete, and must not have to wait for the rest.
	/// </summary>
	[TestClass]
	public class InterruptedResponseTests : HttpServerTestsBase
	{
		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private HttpClient client;
		private int nrConnections;
		private int nrResources;

		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			this.Setup(false, "Interrupted_" + this.TestContext.TestName + ".xml", false, false, true, false);
			this.server.Register("/hello", (_, Response) => Response.Return("Hello"));

			this.client = new HttpClient(new SocketsHttpHandler()
			{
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
		public Task TestCleanup()
		{
			this.client.Dispose();
			return this.Cleanup();
		}

		private async Task<HttpResponseMessage> Send(string Version, string Resource)
		{
			using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8081" + Resource)
			{
				Version = new Version(Version),
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			return await this.client.SendAsync(Request, HttpCompletionOption.ResponseHeadersRead);
		}

		private async Task AssertResponse(string Version, string Resource, int StatusCode, string Content)
		{
			using HttpResponseMessage Response = await this.Send(Version, Resource);
			string Received = await Response.Content.ReadAsStringAsync().WaitAsync(timeout);

			Assert.AreEqual(StatusCode, (int)Response.StatusCode, Received);

			if (Content is not null)
				Assert.AreEqual(Content, Received);
		}

		/// <summary>
		/// Registers a resource that returns half of its content.
		/// </summary>
		/// <param name="Size">Size of all content.</param>
		/// <param name="SizeKnown">If the client is told how much content to expect.</param>
		/// <param name="Synchronous">If the resource processes the request before the method returns.</param>
		/// <param name="Stop">Is called when half of the content has been written.</param>
		/// <returns>Name of resource.</returns>
		private string RegisterHalf(int Size, bool SizeKnown, bool Synchronous, Func<HttpResponse, Task> Stop)
		{
			string Name = "/half" + (++this.nrResources).ToString();

			async Task Process(HttpResponse Response)
			{
				Response.ContentType = "application/octet-stream";

				if (SizeKnown)
					Response.ContentLength = Size;

				await Response.Write(true, new byte[Size / 2]);
				await Stop(Response);
			}

			this.server.Register(Name, (_, Response) =>
			{
				if (Synchronous)
					return Process(Response);

				Task.Run(() => Process(Response));
				return Task.CompletedTask;
			}, Synchronous);

			return Name;
		}

		private async Task AssertInterrupted(string Version, string Resource, bool SizeKnown, string Case)
		{
			bool HeaderReceived = false;

			try
			{
				using HttpResponseMessage Response = await this.Send(Version, Resource);

				Assert.AreEqual(200, (int)Response.StatusCode, Case);
				HeaderReceived = true;

				byte[] Content = await Response.Content.ReadAsByteArrayAsync().WaitAsync(timeout);
				Assert.Fail(Case + ": Seems to be complete, " + Content.Length.ToString() + " bytes.");
			}
			catch (HttpRequestException)
			{
				// If only the end of the connection tells where the content ends, the connection must be reset. What has been sent can be lost.

				Assert.IsTrue(HeaderReceived || (Version == "1.0" && !SizeKnown), Case);
			}
			catch (TimeoutException)
			{
				Assert.Fail(Case + ": The client is not told.");
			}
		}

		/// <summary>
		/// A resource stops, when it has written half of the content.
		/// </summary>
		[TestMethod]
		[DataRow("1.0", true)]
		[DataRow("1.0", false)]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_01_Interrupted(string Version, bool SizeKnown)
		{
			foreach (int Size in new int[] { 2000, 2000000 })
			{
				async Task Test(string Case, bool Synchronous, Func<HttpResponse, Task> Stop)
				{
					string Resource = this.RegisterHalf(Size, SizeKnown, Synchronous, Stop);

					await this.AssertInterrupted(Version, Resource, SizeKnown, Size.ToString() + " bytes, " + Case);
					await this.AssertResponse(Version, "/hello", 200, "Hello");
				}

				await Test("I/O exception", true, _ => throw new IOException("Failed."));
				await Test("HTTP exception", true, _ => throw new BadRequestException("Failed."));
				await Test("other exception", true, _ => throw new Exception("Failed."));
				await Test("exception returned", true, Response => Response.SendResponse(new Exception("Failed.")));
				await Test("exception returned, asynchronous", false, Response => Response.SendResponse(new Exception("Failed.")));

				if (SizeKnown)
				{
					await Test("too little content", true, _ => Task.CompletedTask);
					await Test("too little content, asynchronous", false, Response => Response.SendResponse());
				}

				if (SizeKnown || Version != "1.0")
					await Test("disposed, asynchronous", false, Response => Response.DisposeAsync());
			}

			if (Version == "2.0")
				Assert.AreEqual(1, this.nrConnections);
		}

		/// <summary>
		/// Over HTTP/2, only the request that fails is interrupted. Other requests on the same connection are answered.
		/// </summary>
		[TestMethod]
		public async Task Test_02_OtherRequests()
		{
			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.server.Register("/wait", async (_, Response) =>
			{
				Response.ContentType = "text/plain";
				await Response.Write("Hello ");
				await Response.Flush(false);
				await Continue.Task;
				await Response.Write("again");
			});

			using HttpResponseMessage Response = await this.Send("2.0", "/wait");
			Task<string> Content = Response.Content.ReadAsStringAsync();

			string Resource = this.RegisterHalf(2000000, true, true, _ => throw new Exception("Failed."));
			await this.AssertInterrupted("2.0", Resource, true, "While another request is processed");

			Continue.SetResult();

			Assert.AreEqual("Hello again", await Content.WaitAsync(timeout));
			Assert.AreEqual(1, this.nrConnections);
		}

		/// <summary>
		/// A resource fails, when the client already has the entire response. The client is not affected, and can continue to use the
		/// connection.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_03_FailsAfterResponse(string Version, bool SizeKnown)
		{
			this.server.Register("/complete", async (_, Response) =>
			{
				Response.ContentType = "text/plain";

				if (SizeKnown)
				{
					Response.ContentLength = 5;
					await Response.Write("Hello");
				}
				else
				{
					await Response.Write("Hello");
					await Response.SendResponse();
				}

				throw new Exception("Failed.");
			});

			for (int i = 0; i < 5; i++)
				await this.AssertResponse(Version, "/complete", 200, "Hello");

			Assert.AreEqual(1, this.nrConnections);
		}

		/// <summary>
		/// More content than announced is not sent. The client would mistake it for the next response.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", 0)]
		[DataRow("1.1", 3)]
		[DataRow("2.0", 0)]
		[DataRow("2.0", 3)]
		public async Task Test_04_TooMuchContent(string Version, int ContentLength)
		{
			this.server.Register("/more", async (_, Response) =>
			{
				Response.ContentType = "text/plain";
				Response.ContentLength = ContentLength;
				await Response.Write("Hello");
			});

			for (int i = 0; i < 5; i++)
			{
				await this.AssertResponse(Version, "/more", 200, "Hello"[..ContentLength]);
				await this.AssertResponse(Version, "/hello", 200, "Hello");
			}
		}

		/// <summary>
		/// Some status codes do not permit any content. An error can still be returned instead.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task Test_05_ContentNotAllowed(string Version, bool SizeKnown)
		{
			this.server.Register("/nocontent", async (_, Response) =>
			{
				Response.StatusCode = 204;
				Response.StatusMessage = "No Content";
				Response.ContentType = "text/plain";

				if (SizeKnown)
					Response.ContentLength = 5;

				await Response.Write("Hello");
			});

			await this.AssertResponse(Version, "/nocontent", 500, null);
			await this.AssertResponse(Version, "/hello", 200, "Hello");
		}

		/// <summary>
		/// A file becomes shorter, while it is being returned.
		/// </summary>
		[TestMethod]
		[DataRow("1.0")]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_06_ShorterFile(string Version)
		{
			const int Size = 30000000;

			DirectoryInfo Folder = Directory.CreateTempSubdirectory();
			try
			{
				string FileName = Path.Combine(Folder.FullName, "Test.bin");
				await File.WriteAllBytesAsync(FileName, new byte[Size]);

				this.server.Register(new HttpFolderResource("/files", Folder.FullName, false, false, true, false));

				using HttpResponseMessage Response = await this.Send(Version, "/files/Test.bin");

				Assert.AreEqual(200, (int)Response.StatusCode);
				Assert.AreEqual(Size, Response.Content.Headers.ContentLength);

				using (FileStream File = new(FileName, FileMode.Open, FileAccess.Write, FileShare.ReadWrite))
				{
					File.SetLength(Size / 2);
				}

				await Assert.ThrowsAsync<HttpRequestException>(() => Response.Content.ReadAsByteArrayAsync().WaitAsync(timeout));
			}
			finally
			{
				Folder.Delete(true);		// Fails, if the file has not been closed.
			}
		}

		/// <summary>
		/// The server itself requests a resource, which fails when it has written a part of the content.
		/// </summary>
		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task Test_07_InternalRequest(bool Synchronous)
		{
			string Resource = this.RegisterHalf(2000, true, Synchronous, async Response =>
			{
				await Task.Delay(100);
				await Response.SendResponse(new Exception("Failed."));
				await Response.DisposeAsync();
			});

			await Assert.ThrowsAsync<IOException>(() => this.server.GET(Resource, null).WaitAsync(timeout / 2));
		}

		/// <summary>
		/// A response that has begun can be silent for longer than the time limit of requests, for instance if it consists of events. It is
		/// not interrupted.
		/// </summary>
		[TestMethod]
		public async Task Test_08_SilentResponse()
		{
			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);
			int NrTimedOut = 0;

			this.server.RequestTimeout = TimeSpan.FromSeconds(1);
			this.server.Register("/silent", async (_, Response) =>
			{
				Response.ContentType = "text/plain";
				await Response.Write("Hello ");
				await Response.Flush(false);
				await Continue.Task;
				await Response.Write("again");
			});

			// Requests without a response time out. They show when the time limit has been applied.

			this.server.Register("/noresponse", (_, _) => Task.CompletedTask, false);

			async Task Wait(string Version)
			{
				await this.AssertResponse(Version, "/noresponse", 429, null);

				if (Interlocked.Increment(ref NrTimedOut) == 2)
					Continue.SetResult();
			}

			await Task.WhenAll(this.AssertResponse("1.1", "/silent", 200, "Hello again"), this.AssertResponse("2.0", "/silent", 200, "Hello again"),
				Wait("1.1"), Wait("2.0"));
		}
	}
}
