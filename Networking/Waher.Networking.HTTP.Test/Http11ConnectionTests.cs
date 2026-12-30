using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP.Authentication;
using Waher.Networking.Sniffers;
using Waher.Networking.Sniffers.Model;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// When HTTP/1.x connections are closed, and when they are kept open (RFC 9112, §9.3 and §9.6).
	/// </summary>
	[TestClass]
	public class Http11ConnectionTests : HttpServerTestsBase
	{
		private static readonly string text = string.Join(string.Empty, Enumerable.Range(1, 1000).Select(i => "Row " + i.ToString() + "\r\n"));
		private int nrProcessed = 0;

		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			this.Setup(true, this.TestContext.TestName + ".xml", false, false, true, false);

			this.server.Register("/hello", (req, resp) =>
			{
				Interlocked.Increment(ref this.nrProcessed);
				return resp.Return("Hello");
			});

			// Asynchronous resource: responds later, and does not dispose of the response.

			this.server.Register("/later", (req, resp) =>
			{
				Task.Run(async () =>
				{
					await Task.Delay(100);
					await resp.Return("Later");
				});

				return Task.CompletedTask;
			}, false);

			this.server.Register("/echo", null, async (req, resp) =>
			{
				byte[] Content = req.HasData ? await req.ReadDataAsync() : [];
				await resp.Return(Encoding.ASCII.GetString(Content));
			});

			this.server.Register("/bad", (req, resp) => throw new BadRequestException("Bad request."));
			this.server.Register("/exception", (req, resp) => throw new Exception("Unexpected."));
			this.server.Register("/protected", (req, resp) => resp.Return("Protected"), new BasicAuthentication("Test", this));

			this.server.Register("/header", (req, resp) =>
			{
				resp.SetHeader("Connection", "close");
				return resp.Return("Header");
			});

			this.server.Register("/property", (req, resp) =>
			{
				resp.CloseAfterResponse = true;
				return resp.Return("Property");
			});

			// Content of unknown, and of known length.

			this.server.Register("/unknown", async (req, resp) =>
			{
				resp.ContentType = "text/plain";
				await resp.Write(text[..100]);
				await resp.Write(text[100..]);
			});

			this.server.Register("/known", async (req, resp) =>
			{
				resp.ContentType = "text/plain";
				resp.ContentLength = text.Length;
				await resp.Write(text);
			});
		}

		[TestCleanup]
		public Task TestCleanup()
		{
			return this.Cleanup();
		}

		private static string Request(string Method, string Resource, string Version, params string[] Headers)
		{
			StringBuilder sb = new();

			sb.Append(Method);
			sb.Append(' ');
			sb.Append(Resource);
			sb.Append(" HTTP/");
			sb.Append(Version);
			sb.Append("\r\nHost: localhost:8081\r\n");

			foreach (string Header in Headers)
			{
				if (Header is not null)
				{
					sb.Append(Header);
					sb.Append("\r\n");
				}
			}

			sb.Append("\r\n");

			return sb.ToString();
		}

		/// <summary>
		/// Reads a response, and checks the Connection header field.
		/// </summary>
		/// <param name="Connection">Connection</param>
		/// <param name="StatusCode">Expected status code.</param>
		/// <param name="Content">Expected content, or null if not checked.</param>
		/// <param name="ConnectionHeader">Expected value of the Connection header field, or null if there should be none.</param>
		private static async Task AssertResponse(RawConnection Connection, int StatusCode, string Content, string ConnectionHeader)
		{
			KeyValuePair<int, string> Response = await Connection.ReadResponse();

			Assert.AreEqual(StatusCode, Response.Key);

			if (Content is not null)
				Assert.AreEqual(Content, Response.Value);

			string[] Values = [.. Connection.LastHeader.Split("\r\n")
				.Where(Row => Row.StartsWith("Connection:", StringComparison.OrdinalIgnoreCase))
				.Select(Row => Row[11..].Trim())];

			CollectionAssert.AreEqual(ConnectionHeader is null ? [] : new string[] { ConnectionHeader }, Values,
				"Connection: " + string.Join(" | ", Values));
		}

		private static async Task AssertClosesAfterResponse(RawConnection Connection, int StatusCode, string Content)
		{
			await AssertResponse(Connection, StatusCode, Content, "close");
			await Connection.AssertClosed();
		}

		private static async Task AssertOpenAfterResponse(RawConnection Connection, int StatusCode, string Content)
		{
			await AssertResponse(Connection, StatusCode, Content, null);

			await Connection.Send(Request("GET", "/hello", "1.1"));
			await AssertResponse(Connection, 200, "Hello", null);
		}

		[TestMethod]
		[DataRow("Connection: close")]
		[DataRow("Connection: Close")]
		[DataRow("connection: CLOSE")]
		[DataRow("Connection: TE, close")]
		[DataRow("Connection: close,TE")]
		[DataRow("Connection: TE\r\nConnection: close")]
		[DataRow("Connection: close\r\nConnection: TE")]
		public async Task Test_01_Closed_On_Request(string Header)
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", "/hello", "1.1", Header));
			await AssertClosesAfterResponse(Connection, 200, "Hello");
		}

		[TestMethod]
		[DataRow(null)]
		[DataRow("Connection: keep-alive")]
		[DataRow("Connection: TE")]
		[DataRow("Connection: closed")]		// Another option.
		public async Task Test_02_Kept_Open(string Header)
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", "/hello", "1.1", Header));
			await AssertOpenAfterResponse(Connection, 200, "Hello");
		}

		[TestMethod]
		public async Task Test_03_Http10_Closed()
		{
			// In HTTP/1.0, the end of the connection is the end of the response, unless the client asks for something else.

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", "/hello", "1.0"));
			await AssertClosesAfterResponse(Connection, 200, "Hello");
		}

		[TestMethod]
		public async Task Test_04_Http10_Kept_Open_On_Request()
		{
			// The client waits for the connection to be closed, if it is not told that it is kept open.

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", "/hello", "1.0", "Connection: Keep-Alive"));
			await AssertResponse(Connection, 200, "Hello", "keep-alive");

			await Connection.Send(Request("GET", "/hello", "1.0"));
			await AssertClosesAfterResponse(Connection, 200, "Hello");
		}

		[TestMethod]
		public async Task Test_05_Asynchronous_Resource()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", "/later", "1.1"));
			await AssertOpenAfterResponse(Connection, 200, "Later");

			await Connection.Send(Request("GET", "/later", "1.1", "Connection: close"));
			await AssertClosesAfterResponse(Connection, 200, "Later");
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_06_Closed_After_Content(bool Expect)
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("POST", "/echo", "1.1", "Connection: close", "Content-Length: 11", Expect ? "Expect: 100-continue" : null));

			if (Expect)
				await AssertResponse(Connection, 100, null, null);	// Not closed: the content follows.

			await Connection.Send("hello=world");
			await AssertClosesAfterResponse(Connection, 200, "hello=world");
		}

		[TestMethod]
		[DataRow("/missing", 404)]
		[DataRow("/protected", 401)]
		[DataRow("/bad", 400)]
		public async Task Test_07_Errors(string Resource, int StatusCode)
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", Resource, "1.1"));
			await AssertOpenAfterResponse(Connection, StatusCode, null);

			await Connection.Send(Request("GET", Resource, "1.1", "Connection: close"));
			await AssertClosesAfterResponse(Connection, StatusCode, null);
		}

		[TestMethod]
		[DataRow("/exception", 500, null)]
		[DataRow("/header", 200, "Header")]
		[DataRow("/property", 200, "Property")]
		public async Task Test_08_Closed_By_Server(string Resource, int StatusCode, string Content)
		{
			// The server closes the connection, if it says so in the response, also when the client has not asked for it.

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", Resource, "1.1"));
			await AssertClosesAfterResponse(Connection, StatusCode, Content);
		}

		[TestMethod]
		public async Task Test_09_No_Request_After_Close()
		{
			// Requests that follow a request with "Connection: close" are not processed (RFC 9112, §9.6).

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", "/hello", "1.1") + Request("GET", "/hello", "1.1", "Connection: close") +
				Request("GET", "/hello", "1.1"));

			await AssertResponse(Connection, 200, "Hello", null);
			await AssertClosesAfterResponse(Connection, 200, "Hello");

			Assert.AreEqual(2, this.nrProcessed);
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_10_Everything_Sent_Before_Closing(bool Tls)
		{
			byte[] Data = new byte[5000000];
			Array.Fill(Data, (byte)'x');

			this.server.Register("/large", (req, resp) => resp.Return("application/octet-stream", true, Data));

			using RawConnection Connection = await RawConnection.Connect(Tls ? 8088 : 8081, Tls);

			await Connection.Send(Request("GET", "/large", "1.1", "Connection: close"));
			await Task.Delay(500);		// The server has to wait for the client.

			KeyValuePair<int, string> Response = await Connection.ReadResponse();

			Assert.AreEqual(200, Response.Key);
			Assert.AreEqual(Data.Length, Response.Value.Length);

			await Connection.AssertClosed();
		}

		[TestMethod]
		public async Task Test_11_Encoded_Content()
		{
			// The content is read before the error is returned. The connection can be used afterwards.

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("POST", "/echo", "1.1", "Content-Encoding: gzip", "Content-Length: 6") + "abc");
			await Connection.AssertNothingReceived(200);
			await Connection.Send("def");
			await AssertOpenAfterResponse(Connection, 415, null);

			await Connection.Send(Request("POST", "/echo", "1.1", "Content-Encoding: gzip", "Content-Length: 3", "Connection: close") + "abc");
			await AssertClosesAfterResponse(Connection, 415, null);
		}

		[TestMethod]
		[DataRow("Transfer-Encoding: gzip", "abc", 501)]
		[DataRow("Transfer-Encoding: chunked", "xyz\r\nabc\r\n0\r\n\r\n", 400)]
		[DataRow("Content-Length: -3", "abc", 400)]
		public async Task Test_12_Content_Without_Known_End(string Header, string Content, int StatusCode)
		{
			// It is not possible to know where the next request starts (RFC 9112, §6.3).

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("POST", "/echo", "1.1", Header) + Content);
			await AssertClosesAfterResponse(Connection, StatusCode, null);
		}

		private async Task StopServer()
		{
			await this.server.DisposeAsync();
			this.server = null;
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_13_Server_Stopped(bool Tls)
		{
			int Port = Tls ? 8088 : 8081;
			using RawConnection Unused = await RawConnection.Connect(Port, Tls);
			using RawConnection Used = await RawConnection.Connect(Port, Tls);

			await Used.Send(Request("GET", "/hello", "1.1"));
			await AssertResponse(Used, 200, "Hello", null);

			await this.StopServer();

			await Unused.AssertClosed();
			await Used.AssertClosed();
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_14_Server_Stopped_While_Connecting(bool Tls)
		{
			// The server is stopped after it has accepted the connection, but before it starts to receive requests on it.

			TaskCompletionSource Accepted = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Stopped = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.server.GetCustomSniffers += (sender, e) =>
			{
				Accepted.TrySetResult();
				return Stopped.Task;
			};

			using RawConnection Connection = await RawConnection.Connect(Tls ? 8088 : 8081, Tls);

			await Accepted.Task.WaitAsync(TimeSpan.FromSeconds(10));
			await this.StopServer();
			Stopped.TrySetResult();

			await Connection.AssertClosed();
		}

		[TestMethod]
		public async Task Test_15_Server_Stopped_During_TLS_Handshake()
		{
			using RawConnection Connection = await RawConnection.Connect(8088);

			await Task.Delay(500);		// The server waits for the client to start the handshake.
			await this.StopServer();

			await Connection.AssertClosed();
		}

		[TestMethod]
		public async Task Test_16_Server_Restarted()
		{
			// Clients connect, while the server is stopped. No client can be left with a connection to a server that no longer exists.
			// Requests on such a connection are never answered.

			using HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(5) };

			for (int i = 1; i <= 40; i++)
			{
				string Expected = "Server " + i.ToString();

				await this.StopServer();

				this.server = new HttpServer(8081);
				this.server.Register("/server", (req, resp) => resp.Return(Expected));

				Assert.AreEqual(Expected, await GetString(Client, "http://127.0.0.1:8081/server"));

				await Task.WhenAll(Enumerable.Range(0, 24).Select(_ => GetString(Client, "http://127.0.0.1:8081/server")));
			}
		}

		private static async Task<string> GetString(HttpClient Client, string Uri)
		{
			for (int Attempt = 1; ; Attempt++)
			{
				try
				{
					return await Client.GetStringAsync(Uri);
				}
				catch (HttpRequestException ex) when (ex.StatusCode is null && Attempt < 10)
				{
					// The connection was used before, and was closed by the previous server when the request was sent. A client can handle
					// this, but not a request that is never answered.
				}
			}
		}

		[TestMethod]
		[DataRow("/unknown", null, null)]
		[DataRow("/unknown", "Connection: keep-alive", null)]
		[DataRow("/unknown", null, "Accept-Encoding: gzip")]
		[DataRow("/unknown", "Connection: keep-alive", "Accept-Encoding: gzip")]
		[DataRow("/known", "Connection: keep-alive", "Accept-Encoding: gzip")]		// The compressed length is not known.
		public async Task Test_17_Http10_Unknown_Length(string Resource, string ConnectionHeader, string AcceptEncoding)
		{
			// HTTP/1.0 has no chunks (RFC 9112, §6.1). The content ends when the connection is closed, also if the client has asked for
			// the connection to be kept open.

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", Resource, "1.0", ConnectionHeader, AcceptEncoding));
			byte[] Content = await Connection.ReadUntilClosed();

			Assert.DoesNotContain("Transfer-Encoding", Connection.LastHeader);
			Assert.DoesNotContain("Content-Length", Connection.LastHeader);
			Assert.Contains("\r\nConnection: close", Connection.LastHeader);

			if (AcceptEncoding is not null)
			{
				Assert.Contains("\r\nContent-Encoding: gzip", Connection.LastHeader);

				using GZipStream Compressed = new(new MemoryStream(Content), CompressionMode.Decompress);
				using MemoryStream Decompressed = new();
				await Compressed.CopyToAsync(Decompressed);
				Content = Decompressed.ToArray();
			}

			Assert.AreEqual(text, Encoding.UTF8.GetString(Content));
		}

		[TestMethod]
		[DataRow("GET", "/known", null)]
		[DataRow("GET", "/hello", "Accept-Encoding: gzip")]		// Too short to be compressed.
		[DataRow("HEAD", "/known", null)]
		[DataRow("HEAD", "/unknown", null)]
		public async Task Test_18_Http10_Kept_Open(string Method, string Resource, string AcceptEncoding)
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request(Method, Resource, "1.0", "Connection: keep-alive", AcceptEncoding) +
				Request("GET", "/hello", "1.0"));

			if (Method == "GET")
				await AssertResponse(Connection, 200, Resource == "/known" ? text : "Hello", "keep-alive");
			else
				await Connection.AssertHeaderReceived(200);

			Assert.DoesNotContain("Transfer-Encoding", Connection.LastHeader);
			Assert.DoesNotContain("Content-Encoding", Connection.LastHeader);

			await AssertClosesAfterResponse(Connection, 200, "Hello");
		}

		[TestMethod]
		public async Task Test_19_Http10_Large_Content_In_Sniffers()
		{
			// Sniffers only show short content as text. Content of unknown length must therefore be collected before it is sent, also
			// when it is not sent in chunks. Otherwise, each piece that is written is shown as text, however long the content is.

			const int NrPieces = 1000;
			string Piece = new('a', 1000);

			this.server.Register("/large", async (req, resp) =>
			{
				resp.ContentType = "text/plain";

				for (int i = 0; i < NrPieces; i++)
					await resp.Write(Piece);
			});

			InMemorySniffer Sniffer = new("Test");
			this.server.Add(Sniffer);

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", "/large", "1.0"));
			byte[] Content = await Connection.ReadUntilClosed();

			Assert.HasCount(NrPieces * Piece.Length, Content);
			Assert.IsTrue(Array.TrueForAll(Content, b => b == 'a'));

			await Sniffer.FlushAsync();

			int NrCharacters = Sniffer.ToArray().OfType<SnifferTxText>().Sum(Event => Event.Text.Length);
			Assert.IsLessThan(5000, NrCharacters);
		}

		[TestMethod]
		[DataRow("1.0")]
		[DataRow("1.1")]
		public async Task Test_20_Flushed_Content(string Version)
		{
			// Content that is flushed is sent at once, and not when the response is complete.

			TaskCompletionSource Received = new(TaskCreationOptions.RunContinuationsAsynchronously);
			using CancellationTokenSource Timeout = new(10000);

			this.server.Register("/flushed", async (req, resp) =>
			{
				resp.ContentType = "text/plain";
				await resp.Write("First");
				await resp.Flush(false);
				await Received.Task.WaitAsync(Timeout.Token);
				await resp.Write("Second");
			});

			using HttpClient Client = new();
			using HttpRequestMessage Message = new(HttpMethod.Get, "http://127.0.0.1:8081/flushed") { Version = new Version(Version) };
			using HttpResponseMessage Response = await Client.SendAsync(Message, HttpCompletionOption.ResponseHeadersRead, Timeout.Token);
			using StreamReader Reader = new(await Response.Content.ReadAsStreamAsync(Timeout.Token));
			char[] First = new char[5];

			Assert.AreEqual(5, await Reader.ReadBlockAsync(First, Timeout.Token));
			Assert.AreEqual("First", new string(First));

			Received.SetResult();
			Assert.AreEqual("Second", await Reader.ReadToEndAsync(Timeout.Token));
		}

		[TestMethod]
		[DataRow("1.0")]
		[DataRow("1.1")]
		public async Task Test_21_Direct_Transfer(string Version)
		{
			// Content is sent without chunks, for instance events. As the client is not told the length, the content ends when the connection
			// is closed.

			this.server.Register("/direct", async (req, resp) =>
			{
				resp.ContentType = "text/event-stream";
				resp.EnableDirectTransfer();

				for (int i = 1; i <= 2; i++)
				{
					await resp.Write("data: " + i.ToString() + "\n\n");
					await resp.Flush(false);
				}
			});

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request("GET", "/direct", Version));
			byte[] Content = await Connection.ReadUntilClosed();

			Assert.Contains("\r\nConnection: close", Connection.LastHeader);
			Assert.AreEqual("data: 1\n\ndata: 2\n\n", Encoding.UTF8.GetString(Content));
		}
	}
}
