using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Networking.HTTP.Authentication;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Tests of proxy resources where the client selects the web server to forward requests to.
	/// </summary>
	[TestClass]
	public class HttpReverseProxyTests : HttpServerTestsBase
	{
		private const string BaseUrl = "http://localhost:8081";
		private const string ProxyResource = "/Proxy";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private readonly List<HttpRequest> received = [];
		private string receivedContent;

		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			this.Setup(true, "HttpReverseProxy." + this.TestContext.TestName + ".xml", false, false, false, false);

			// This resource takes the role of the remote web server.

			this.server.Register("/Remote", this.Remote, this.Remote, false, true);
		}

		[TestCleanup]
		public Task TestCleanup()
		{
			return this.Cleanup();
		}

		private async Task Remote(HttpRequest Request, HttpResponse Response)
		{
			string Content = null;

			if (Request.HasData)
			{
				ContentResponse Decoded = await Request.DecodeDataAsync();
				Decoded.AssertOk();
				Content = Decoded.Decoded as string;
			}

			lock (this.received)
			{
				this.received.Add(Request);
				this.receivedContent = Content;
			}

			Response.SetCookie(new HTTP.Cookie("HttpSessionID", "Replaced", null, "/"));
			Response.SetCookie(new HTTP.Cookie("Remote", "1", null, "/"));

			await Response.Return("Hello");
		}

		private HttpReverseProxyResource RegisterProxy(bool AllowLocalAddresses, bool RequireLogin)
		{
			HttpReverseProxyResource Result = new(ProxyResource, TimeSpan.FromSeconds(10), false,
				RequireLogin ? [new BasicAuthentication("Test", this)] : null, null)
			{
				AllowLocalAddresses = AllowLocalAddresses
			};

			this.server.Register(Result);

			return Result;
		}

		private static HttpClient CreateClient()
		{
			return new HttpClient(new HttpClientHandler()
			{
				AllowAutoRedirect = false,
				UseCookies = false
			}, true);
		}

		private static HttpRequestMessage CreateRequest(HttpMethod Method, string RemoteUri, bool Login)
		{
			HttpRequestMessage Result = new(Method, BaseUrl + ProxyResource + "/" + WebUtility.UrlEncode(RemoteUri));

			if (Login)
			{
				Result.Headers.Authorization = new AuthenticationHeaderValue("Basic",
					Convert.ToBase64String(Encoding.UTF8.GetBytes("User:Password")));
			}

			return Result;
		}

		private HttpRequest AssertOneReceived()
		{
			lock (this.received)
			{
				Assert.HasCount(1, this.received);
				return this.received[0];
			}
		}

		private void AssertNoneReceived()
		{
			lock (this.received)
			{
				Assert.IsEmpty(this.received);
			}
		}

		[TestMethod]
		[DataRow("1.1.1.1", true)]
		[DataRow("8.8.8.8", true)]
		[DataRow("100.63.255.255", true)]
		[DataRow("100.128.0.0", true)]
		[DataRow("168.63.129.17", true)]
		[DataRow("172.15.255.255", true)]
		[DataRow("172.32.0.0", true)]
		[DataRow("192.0.1.1", true)]
		[DataRow("192.167.255.255", true)]
		[DataRow("192.169.0.0", true)]
		[DataRow("198.17.255.255", true)]
		[DataRow("198.20.0.0", true)]
		[DataRow("223.255.255.255", true)]
		[DataRow("0.0.0.0", false)]
		[DataRow("10.0.0.1", false)]
		[DataRow("100.64.0.0", false)]
		[DataRow("100.127.255.255", false)]
		[DataRow("127.0.0.1", false)]
		[DataRow("127.255.255.255", false)]
		[DataRow("168.63.129.16", false)]
		[DataRow("169.254.169.254", false)]
		[DataRow("172.16.0.0", false)]
		[DataRow("172.31.255.255", false)]
		[DataRow("192.0.0.1", false)]
		[DataRow("192.0.2.1", false)]
		[DataRow("192.88.99.1", false)]
		[DataRow("192.168.1.1", false)]
		[DataRow("198.18.0.0", false)]
		[DataRow("198.19.255.255", false)]
		[DataRow("198.51.100.1", false)]
		[DataRow("203.0.113.1", false)]
		[DataRow("224.0.0.1", false)]
		[DataRow("240.0.0.1", false)]
		[DataRow("255.255.255.255", false)]
		[DataRow("2001:4860:4860::8888", true)]
		[DataRow("2606:4700:4700::1111", true)]
		[DataRow("::ffff:8.8.8.8", true)]
		[DataRow("64:ff9b::8.8.8.8", true)]
		[DataRow("2002:808:808::1", true)]
		[DataRow("::", false)]
		[DataRow("::1", false)]
		[DataRow("::127.0.0.1", false)]
		[DataRow("::ffff:127.0.0.1", false)]
		[DataRow("::ffff:192.168.1.1", false)]
		[DataRow("64:ff9b::127.0.0.1", false)]
		[DataRow("64:ff9b:1::1", false)]
		[DataRow("100::1", false)]
		[DataRow("2001::1", false)]
		[DataRow("2001:db8::1", false)]
		[DataRow("2002:7f00:1::1", false)]
		[DataRow("2002:c0a8:101::1", false)]
		[DataRow("3fff::1", false)]
		[DataRow("fc00::1", false)]
		[DataRow("fd12:3456:789a::1", false)]
		[DataRow("fe80::1", false)]
		[DataRow("fec0::1", false)]
		[DataRow("ff02::1", false)]
		public void ReverseProxy_Test_01_PublicAddresses(string Address, bool Expected)
		{
			Assert.AreEqual(Expected, HttpReverseProxyResource.IsPublicAddress(IPAddress.Parse(Address)));
		}

		[TestMethod]
		[DataRow("http://localhost:8081/Remote")]
		[DataRow("http://127.0.0.1:8081/Remote")]
		[DataRow("http://127.1:8081/Remote")]
		[DataRow("http://2130706433:8081/Remote")]
		[DataRow("http://0x7f000001:8081/Remote")]
		[DataRow("http://0.0.0.0:8081/Remote")]
		[DataRow("http://[::1]:8081/Remote")]
		[DataRow("http://[::ffff:127.0.0.1]:8081/Remote")]
		[DataRow("https://localhost:8088/Remote")]
		public async Task ReverseProxy_Test_02_LocalAddresses(string RemoteUri)
		{
			this.RegisterProxy(false, true);

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, RemoteUri, true);
			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.AreEqual(HttpStatusCode.Forbidden, Response.StatusCode);
			this.AssertNoneReceived();
		}

		[TestMethod]
		public async Task ReverseProxy_Test_03_OwnAddresses()
		{
			this.RegisterProxy(false, true);

			using HttpClient Client = CreateClient();

			foreach (IPAddress Address in await Dns.GetHostAddressesAsync(Dns.GetHostName()))
			{
				string Host = Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6 ?
					"[" + new IPAddress(Address.GetAddressBytes()).ToString() + "]" : Address.ToString();

				using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, "http://" + Host + ":8081/Remote", true);
				using HttpResponseMessage Response = await Client.SendAsync(Request);

				Assert.AreEqual(HttpStatusCode.Forbidden, Response.StatusCode, Host);
			}

			this.AssertNoneReceived();
		}

		[TestMethod]
		[DataRow("ftp://example.org/")]
		[DataRow("file:///C:/Test.txt")]
		[DataRow("Remote")]
		public async Task ReverseProxy_Test_04_InvalidUris(string RemoteUri)
		{
			this.RegisterProxy(false, true);

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, RemoteUri, true);
			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.AreEqual(HttpStatusCode.BadRequest, Response.StatusCode);
		}

		[TestMethod]
		public async Task ReverseProxy_Test_05_RequiresLogin()
		{
			this.RegisterProxy(true, true);

			using HttpClient Client = CreateClient();

			foreach (HttpMethod Method in new HttpMethod[] { HttpMethod.Get, HttpMethod.Head, HttpMethod.Post, HttpMethod.Put,
				HttpMethod.Patch, HttpMethod.Delete, HttpMethod.Trace })
			{
				using HttpRequestMessage Request = CreateRequest(Method, BaseUrl + "/Remote", false);
				using HttpResponseMessage Response = await Client.SendAsync(Request);

				Assert.AreEqual(HttpStatusCode.Unauthorized, Response.StatusCode, Method.Method);
			}

			this.AssertNoneReceived();
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task ReverseProxy_Test_06_Options(bool Login)
		{
			this.RegisterProxy(true, true);

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Options, BaseUrl + "/Remote", Login);
			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.IsTrue(Response.IsSuccessStatusCode);
			this.AssertNoneReceived();
		}

		[TestMethod]
		public async Task ReverseProxy_Test_07_LoginIsNotForwarded()
		{
			this.RegisterProxy(true, true);

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, BaseUrl + "/Remote", true);
			Request.Headers.Add("Cookie", "HttpSessionID=Secret; Other=1");
			Request.Headers.Add("Proxy-Authorization", "Basic Secret");
			Request.Headers.Add("X-Test", "2");

			using HttpResponseMessage Response = await Client.SendAsync(Request);
			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual("Hello", await Response.Content.ReadAsStringAsync());

			HttpRequest Received = this.AssertOneReceived();
			Assert.IsNull(Received.Header.Authorization);
			Assert.IsFalse(Received.Header.TryGetHeaderField("Proxy-Authorization", out _));
			Assert.AreEqual("Other=1", Received.Header.Cookie?.Value);
			Assert.IsTrue(Received.Header.TryGetHeaderField("X-Test", out HttpField Field));
			Assert.AreEqual("2", Field.Value);

			string[] Cookies = [.. Response.Headers.GetValues("Set-Cookie")];
			Assert.HasCount(1, Cookies);
			Assert.StartsWith("Remote=1", Cookies[0]);
		}

		/// <summary>
		/// Names of headers are case insensitive.
		/// </summary>
		[TestMethod]
		public async Task ReverseProxy_Test_08_LowerCaseHeaders()
		{
			this.RegisterProxy(true, true);

			using RawConnection Connection = await RawConnection.Connect(8081);
			await Connection.Send("POST " + ProxyResource + "/" + WebUtility.UrlEncode(BaseUrl + "/Remote") + " HTTP/1.1\r\n" +
				"host: localhost:8081\r\n" +
				"authorization: Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("User:Password")) + "\r\n" +
				"cookie: HttpSessionID=Secret; Other=1\r\n" +
				"accept: text/plain\r\n" +
				"content-type: text/plain\r\n" +
				"content-length: 4\r\n" +
				"\r\n" +
				"Test");

			KeyValuePair<int, string> Response = await Connection.ReadResponse();
			Assert.AreEqual(200, Response.Key, Response.Value);
			Assert.AreEqual("Hello", Response.Value);

			HttpRequest Received = this.AssertOneReceived();
			Assert.IsNull(Received.Header.Authorization);
			Assert.AreEqual("Other=1", Received.Header.Cookie?.Value);
			Assert.AreEqual("text/plain", Received.Header.ContentType?.Value);
			Assert.AreEqual("text/plain", Received.Header.Accept?.Value);
			Assert.AreEqual("Test", this.receivedContent);
		}

		/// <summary>
		/// If the proxy does not require a login, the login belongs to the remote web server.
		/// </summary>
		[TestMethod]
		public async Task ReverseProxy_Test_09_LoginToRemoteServer()
		{
			this.RegisterProxy(true, false);

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, BaseUrl + "/Remote", true);
			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.IsNotNull(this.AssertOneReceived().Header.Authorization);
		}

		/// <summary>
		/// Proxy resources that forward requests to one web server, selected by the operator, can use local addresses.
		/// </summary>
		[TestMethod]
		public async Task ReverseProxy_Test_10_FixedServer()
		{
			this.server.Register(new HttpReverseProxyResource("/Fixed", "localhost", 8081, "/Remote", false, TimeSpan.FromSeconds(10)));

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = new(HttpMethod.Get, BaseUrl + "/Fixed/Test?A=1");
			Request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "Token");

			using HttpResponseMessage Response = await Client.SendAsync(Request);
			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);

			HttpRequest Received = this.AssertOneReceived();
			Assert.AreEqual("/Test", Received.SubPath);
			Assert.AreEqual("A=1", Received.Header.QueryString);
			Assert.IsNotNull(Received.Header.Authorization);
		}

		[TestMethod]
		[DataRow("http://example.org/", "Example Domain")]
		[DataRow("https://example.org/", "Example Domain")]
		public async Task ReverseProxy_Test_11_PublicServers(string RemoteUri, string ExpectedContent)
		{
			this.RegisterProxy(false, true);

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, RemoteUri, true);
			Request.Headers.Add("User-Agent", "Mozilla/5.0");
			Request.Headers.Add("Accept", "text/html");

			using HttpResponseMessage Response = await Client.SendAsync(Request);
			string Content = await Response.Content.ReadAsStringAsync();

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode, Content);
			Assert.Contains(ExpectedContent, Content);
		}

		[TestMethod]
		public async Task ReverseProxy_Test_12_Timeout()
		{
			TaskCompletionSource<bool> Release = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.server.Register("/Slow", async (Request, Response) =>
			{
				await Release.Task;
				await Response.Return("Hello");
			});

			this.server.Register(new HttpReverseProxyResource(ProxyResource, TimeSpan.FromMilliseconds(500))
			{
				AllowLocalAddresses = true
			});

			try
			{
				using HttpClient Client = CreateClient();
				using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, BaseUrl + "/Slow", false);
				using HttpResponseMessage Response = await Client.SendAsync(Request);

				Assert.IsGreaterThanOrEqualTo(500, (int)Response.StatusCode);
			}
			finally
			{
				Release.TrySetResult(true);
			}
		}

		/// <summary>
		/// Registers a proxy that considers one of the loopback addresses to be public, to make it possible to test the processing
		/// of public web servers locally.
		/// </summary>
		private void RegisterTestProxy()
		{
			this.server.Register(new TestProxyResource(new BasicAuthentication("Test", this)));
		}

		private class TestProxyResource(HttpAuthenticationScheme Authentication)
			: HttpReverseProxyResource(ProxyResource, TimeSpan.FromSeconds(10), false, [Authentication], null)
		{
			protected override bool IsAddressAllowed(IPAddress Address)
			{
				return Address.Equals(IPAddress.Loopback);
			}
		}

		private class AnyMethodResource(string ResourceName, HttpMethodHandler Handler, bool HandlesKey = false)
			: HttpAsynchronousResource(ResourceName), IHttpGetMethod, IHttpPostMethod, IHttpPutMethod
		{
			public override bool HandlesSubPaths => false;
			public override bool UserSessions => false;
			public override bool HandlesIdempotency => HandlesKey;
			public bool AllowsGET => true;
			public bool AllowsPOST => true;
			public bool AllowsPUT => true;

			public Task GET(HttpRequest Request, HttpResponse Response) => Handler(Request, Response);
			public Task POST(HttpRequest Request, HttpResponse Response) => Handler(Request, Response);
			public Task PUT(HttpRequest Request, HttpResponse Response) => Handler(Request, Response);
		}

		/// <summary>
		/// Registers a resource that redirects requests.
		/// </summary>
		private void RegisterRedirection(int StatusCode, string Location)
		{
			Task Redirect(HttpRequest Request, HttpResponse Response)
			{
				lock (this.received)
				{
					this.received.Add(Request);
				}

				Response.StatusCode = StatusCode;
				Response.StatusMessage = "Redirected";
				Response.SetHeader("Location", Location);
				Response.SetCookie(new HTTP.Cookie("First", "2", null, "/"));

				return Response.SendResponse();
			}

			this.server.Register(new AnyMethodResource("/Redirect", Redirect));
		}

		[TestMethod]
		[DataRow(301, "GET", "GET", false)]
		[DataRow(301, "POST", "GET", false)]
		[DataRow(302, "POST", "GET", false)]
		[DataRow(302, "PUT", "PUT", true)]
		[DataRow(303, "PUT", "GET", false)]
		[DataRow(307, "POST", "POST", true)]
		[DataRow(308, "PUT", "PUT", true)]
		public async Task ReverseProxy_Test_13_Redirections(int StatusCode, string Method, string ExpectedMethod, bool ExpectContent)
		{
			this.RegisterTestProxy();
			this.RegisterRedirection(StatusCode, "/Remote2");
			this.server.Register(new AnyMethodResource("/Remote2", this.Remote));

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(new HttpMethod(Method), BaseUrl + "/Redirect", true);
			Request.Headers.Add("Cookie", "Other=1");
			Request.Headers.Add("X-Test", "2");

			if (Method != "GET")
				Request.Content = new StringContent("Test", Encoding.UTF8, "text/plain");

			using HttpResponseMessage Response = await Client.SendAsync(Request);
			string Content = await Response.Content.ReadAsStringAsync();
			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode, Content);
			Assert.AreEqual("Hello", Content);

			Assert.HasCount(2, this.received);
			Assert.AreEqual(Method, this.received[0].Header.Method);
			Assert.AreEqual("localhost:8081", this.received[0].Header.Host.Value);
			Assert.AreEqual("Other=1", this.received[0].Header.Cookie?.Value);

			HttpRequest Received = this.received[1];
			Assert.AreEqual(ExpectedMethod, Received.Header.Method);
			Assert.AreEqual("localhost:8081", Received.Header.Host.Value);
			Assert.IsNull(Received.Header.Authorization);
			Assert.AreEqual("Other=1; First=2", Received.Header.Cookie?.Value);
			Assert.IsTrue(Received.Header.TryGetHeaderField("X-Test", out HttpField Field));
			Assert.AreEqual("2", Field.Value);
			Assert.AreEqual(ExpectContent ? "Test" : null, this.receivedContent);
		}

		/// <summary>
		/// A public web server must not be able to redirect a request to an address that the client cannot use directly.
		/// </summary>
		[TestMethod]
		[DataRow("http://127.0.0.2:8081/Remote")]
		[DataRow("http://[::1]:8081/Remote")]
		[DataRow("http://192.168.0.1/")]
		[DataRow("//127.0.0.2:8081/Remote")]
		public async Task ReverseProxy_Test_14_RedirectionToLocalAddress(string Location)
		{
			this.RegisterTestProxy();
			this.RegisterRedirection(302, Location);

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, BaseUrl + "/Redirect", true);
			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.AreEqual(HttpStatusCode.Forbidden, Response.StatusCode);
			Assert.AreEqual("/Redirect", this.AssertOneReceived().Header.Resource);
		}

		[TestMethod]
		public async Task ReverseProxy_Test_15_EndlessRedirections()
		{
			this.RegisterTestProxy();
			this.RegisterRedirection(302, "/Redirect");

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, BaseUrl + "/Redirect", true);
			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.AreEqual(HttpStatusCode.Found, Response.StatusCode);
			Assert.HasCount(51, this.received);
		}

		/// <summary>
		/// Redirections that are not followed are returned to the client.
		/// </summary>
		[TestMethod]
		public async Task ReverseProxy_Test_16_RedirectionToOtherScheme()
		{
			this.RegisterTestProxy();
			this.RegisterRedirection(302, "file:///C:/Test.txt");

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = CreateRequest(HttpMethod.Get, BaseUrl + "/Redirect", true);
			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.AreEqual(HttpStatusCode.Found, Response.StatusCode);
			this.AssertOneReceived();
		}

		/// <summary>
		/// The proxy does not check the Idempotency-Key, but forwards it to the remote web server.
		/// </summary>
		[TestMethod]
		public async Task ReverseProxy_Test_17_IdempotencyKey()
		{
			this.server.Register(new AnyMethodResource("/Remote3", this.Remote, true));
			this.server.Register(new HttpReverseProxyResource("/Fixed", "localhost", 8081, "/Remote3", false, TimeSpan.FromSeconds(10)));

			using HttpClient Client = CreateClient();

			for (int i = 0; i < 2; i++)
			{
				using HttpRequestMessage Request = new(HttpMethod.Post, BaseUrl + "/Fixed")
				{
					Content = new StringContent("Test")
				};
				Request.Headers.Add("Idempotency-Key", "\"1\"");

				using HttpResponseMessage Response = await Client.SendAsync(Request);
				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			}

			Assert.HasCount(2, this.received);

			foreach (HttpRequest Received in this.received)
				Assert.AreEqual("\"1\"", Received.Header.IdempotencyField?.Value);
		}

		/// <summary>
		/// Registers a proxy that forwards requests to one web server.
		/// </summary>
		private HttpReverseProxyResource RegisterFixedProxy(int Port, string RemoteFolder = "", int TimeoutMs = 10000)
		{
			HttpReverseProxyResource Result = new("/Fixed", "127.0.0.1", Port, RemoteFolder, false, TimeSpan.FromMilliseconds(TimeoutMs));

			this.server.Register(Result);

			return Result;
		}

		private static async Task<HttpResponseMessage> SendToFixedProxy(HttpClient Client, string Version, HttpMethod Method,
			HttpContent Content = null)
		{
			using HttpRequestMessage Request = new(Method, BaseUrl + "/Fixed")
			{
				Version = new Version(Version),
				VersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Content = Content
			};

			return await Client.SendAsync(Request, HttpCompletionOption.ResponseHeadersRead).WaitAsync(timeout);
		}

		private static byte[] CreateContent(int Size)
		{
			byte[] Result = new byte[Size];
			new Random(Size).NextBytes(Result);
			return Result;
		}

		private class ContentOfUnknownSize(byte[] Content) : ByteArrayContent(Content)
		{
			protected override bool TryComputeLength(out long Length)
			{
				Length = 0;
				return false;
			}
		}

		/// <summary>
		/// Registers a resource that returns the content it receives.
		/// </summary>
		private void RegisterEcho(string ResourceName, bool SizeKnown, Func<Task> Received = null)
		{
			this.server.Register(new AnyMethodResource(ResourceName, async (Request, Response) =>
			{
				if (Received is not null)
					await Received();

				Response.ContentType = "application/octet-stream";

				if (SizeKnown)
					Response.ContentLength = Request.DataStream?.Length ?? 0;

				if (Request.HasData)
				{
					byte[] Buffer = new byte[10000];
					int NrRead;

					while ((NrRead = await Request.DataStream.ReadAsync(Buffer)) > 0)
						await Response.Write(false, Buffer, 0, NrRead);
				}

				await Response.SendResponse();
			}));
		}

		/// <summary>
		/// Content is forwarded in blocks, in both directions.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task ReverseProxy_Test_18_Content(string Version, bool SizeKnown)
		{
			this.RegisterEcho("/Echo", SizeKnown);
			this.RegisterFixedProxy(8081, "/Echo");

			using HttpClient Client = CreateClient();

			foreach (int Size in new int[] { 1, 65536, 65537, 1048576, 1048577, 3000000 })
			{
				byte[] Content = CreateContent(Size);

				using HttpResponseMessage Response = await SendToFixedProxy(Client, Version, HttpMethod.Post,
					SizeKnown ? new ByteArrayContent(Content) : new ContentOfUnknownSize(Content));

				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
				Assert.AreEqual(SizeKnown ? Size : null, Response.Content.Headers.ContentLength);
				Assert.IsTrue(Content.SequenceEqual(await Response.Content.ReadAsByteArrayAsync()), Size.ToString() + " bytes");
			}
		}

		/// <summary>
		/// Content is forwarded when it arrives, for instance events. The client does not have to wait for the entire response.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task ReverseProxy_Test_19_Events(string Version)
		{
			using SemaphoreSlim Received = new(0);
			using RawWebServer WebServer = new(async (_, Stream) =>
			{
				await RawWebServer.Send(Stream, "HTTP/1.1 200 OK\r\nContent-Type: text/event-stream\r\nConnection: close\r\n\r\n");

				for (int i = 0; i < 3; i++)
				{
					await RawWebServer.Send(Stream, "data: " + i.ToString() + "\n\n");
					await Received.WaitAsync(timeout);
				}
			});

			this.RegisterFixedProxy(WebServer.Port);

			using HttpClient Client = CreateClient();
			using HttpResponseMessage Response = await SendToFixedProxy(Client, Version, HttpMethod.Get);
			using StreamReader Reader = new(await Response.Content.ReadAsStreamAsync());

			for (int i = 0; i < 3; i++)
			{
				Assert.AreEqual("data: " + i.ToString(), await Reader.ReadLineAsync().WaitAsync(timeout));
				Assert.AreEqual(string.Empty, await Reader.ReadLineAsync().WaitAsync(timeout));
				Received.Release();
			}

			Assert.IsNull(await Reader.ReadLineAsync().WaitAsync(timeout));
		}

		/// <summary>
		/// The proxy waits for the client. Otherwise, large responses would be kept in memory. If the client leaves, the web server is told.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task ReverseProxy_Test_20_ClientDoesNotRead(string Version)
		{
			const int Size = 100000000;
			TaskCompletionSource<bool> Done = new(TaskCreationOptions.RunContinuationsAsynchronously);
			long NrSent = 0;

			using RawWebServer WebServer = new(async (_, Stream) =>
			{
				await RawWebServer.Send(Stream, "HTTP/1.1 200 OK\r\nContent-Length: " + Size.ToString() + "\r\n\r\n");

				try
				{
					byte[] Block = new byte[100000];

					while (NrSent < Size)
					{
						await Stream.WriteAsync(Block);
						Interlocked.Add(ref NrSent, Block.Length);
					}

					Done.TrySetResult(true);
				}
				catch (IOException)
				{
					Done.TrySetResult(false);
				}
			});

			this.RegisterFixedProxy(WebServer.Port);

			using HttpClient Client = CreateClient();

			using (HttpResponseMessage Response = await SendToFixedProxy(Client, Version, HttpMethod.Get))
			{
				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);

				await Task.Delay(1000);
				Assert.IsLessThan(Size / 2, Interlocked.Read(ref NrSent));
			}

			Assert.IsFalse(await Done.Task.WaitAsync(timeout));
		}

		/// <summary>
		/// The web server breaks off, when the client has already received a part of the content. The client must not mistake it for the entire
		/// content.
		/// </summary>
		[TestMethod]
		[DataRow("1.0", true)]
		[DataRow("1.0", false)]
		[DataRow("1.1", true)]
		[DataRow("1.1", false)]
		[DataRow("2.0", true)]
		[DataRow("2.0", false)]
		public async Task ReverseProxy_Test_21_WebServerBreaksOff(string Version, bool SizeKnown)
		{
			TaskCompletionSource Received = new(TaskCreationOptions.RunContinuationsAsynchronously);

			using RawWebServer WebServer = new(async (_, Stream) =>
			{
				await RawWebServer.Send(Stream, "HTTP/1.1 200 OK\r\n" + (SizeKnown ? "Content-Length: 20\r\n\r\n" : "Transfer-Encoding: chunked\r\n\r\n14\r\n"));
				await RawWebServer.Send(Stream, "0123456789");
				await Received.Task.WaitAsync(timeout);
			});

			this.RegisterFixedProxy(WebServer.Port);

			using HttpClient Client = CreateClient();
			using HttpResponseMessage Response = await SendToFixedProxy(Client, Version, HttpMethod.Get);
			using Stream Content = await Response.Content.ReadAsStreamAsync();
			byte[] Buffer = new byte[20];

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);

			await Content.ReadExactlyAsync(Buffer, 0, 10).AsTask().WaitAsync(timeout);
			Assert.AreEqual("0123456789", Encoding.ASCII.GetString(Buffer, 0, 10));
			Received.SetResult();

			await Assert.ThrowsAsync<IOException>(() => Content.ReadAsync(Buffer).AsTask().WaitAsync(timeout));
		}

		/// <summary>
		/// The time limit is the longest time without any data from the web server. An entire response can take longer.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task ReverseProxy_Test_22_LongResponse(string Version)
		{
			using RawWebServer WebServer = new(async (_, Stream) =>
			{
				await RawWebServer.Send(Stream, "HTTP/1.1 200 OK\r\nContent-Length: 10\r\n\r\n");

				for (int i = 0; i < 10; i++)
				{
					await RawWebServer.Send(Stream, i.ToString());
					await Task.Delay(300);
				}
			});

			this.RegisterFixedProxy(WebServer.Port, TimeoutMs: 1500);

			using HttpClient Client = CreateClient();
			using HttpResponseMessage Response = await SendToFixedProxy(Client, Version, HttpMethod.Get);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual("0123456789", await Response.Content.ReadAsStringAsync());
		}

		/// <summary>
		/// The web server stops sending, without closing the connection.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task ReverseProxy_Test_23_SilentWebServer(string Version)
		{
			TaskCompletionSource<int> Closed = new(TaskCreationOptions.RunContinuationsAsynchronously);

			using RawWebServer WebServer = new(async (_, Stream) =>
			{
				await RawWebServer.Send(Stream, "HTTP/1.1 200 OK\r\nContent-Length: 10\r\n\r\n01234");

				try
				{
					Closed.TrySetResult(await Stream.ReadAsync(new byte[1]));
				}
				catch (IOException)
				{
					Closed.TrySetResult(0);
				}
			});

			this.RegisterFixedProxy(WebServer.Port, TimeoutMs: 500);

			using HttpClient Client = CreateClient();
			using HttpResponseMessage Response = await SendToFixedProxy(Client, Version, HttpMethod.Get);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			await Assert.ThrowsAsync<HttpRequestException>(() => Response.Content.ReadAsStringAsync().WaitAsync(timeout));
			Assert.AreEqual(0, await Closed.Task.WaitAsync(timeout));
		}

		/// <summary>
		/// If the number of simultaneous requests is limited, the others wait for their turn.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task ReverseProxy_Test_24_RateLimit(string Version)
		{
			int NrNow = 0;
			int MaxNr = 0;

			this.RegisterEcho("/Echo", true, async () =>
			{
				lock (this.received)
				{
					MaxNr = Math.Max(MaxNr, ++NrNow);
				}

				await Task.Delay(100);

				lock (this.received)
				{
					NrNow--;
				}
			});

			HttpReverseProxyResource Proxy = this.RegisterFixedProxy(8081, "/Echo");
			await Proxy.EnableRateLimit(2);

			using HttpClient Client = CreateClient();

			async Task Send(int Size)
			{
				byte[] Content = CreateContent(Size);
				using HttpResponseMessage Response = await SendToFixedProxy(Client, Version, HttpMethod.Post, new ByteArrayContent(Content));

				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
				Assert.IsTrue(Content.SequenceEqual(await Response.Content.ReadAsByteArrayAsync()));
			}

			await Task.WhenAll(Enumerable.Range(1, 8).Select(i => Send(i * 300000))).WaitAsync(timeout);
			Assert.AreEqual(2, MaxNr);

			await Proxy.DisableRateLimit().WaitAsync(timeout);
			await Send(1000);
		}

		/// <summary>
		/// Responses without content.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", "GET", "204 No Content", null)]
		[DataRow("1.1", "DELETE", "204 No Content", null)]
		[DataRow("1.1", "GET", "304 Not Modified", "ETag: \"1\"\r\n")]
		[DataRow("1.1", "GET", "200 OK", "Content-Length: 0\r\n")]
		[DataRow("1.1", "HEAD", "200 OK", "Content-Length: 1000\r\n")]
		[DataRow("2.0", "GET", "204 No Content", null)]
		[DataRow("2.0", "DELETE", "204 No Content", null)]
		[DataRow("2.0", "GET", "304 Not Modified", "ETag: \"1\"\r\n")]
		[DataRow("2.0", "GET", "200 OK", "Content-Length: 0\r\n")]
		[DataRow("2.0", "HEAD", "200 OK", "Content-Length: 1000\r\n")]
		public async Task ReverseProxy_Test_25_NoContent(string Version, string Method, string Status, string HeaderField)
		{
			using RawWebServer WebServer = new((_, Stream) => RawWebServer.Send(Stream, "HTTP/1.1 " + Status + "\r\n" + HeaderField + "\r\n"));

			this.RegisterFixedProxy(WebServer.Port);

			using HttpClient Client = CreateClient();

			for (int i = 0; i < 3; i++)
			{
				using HttpResponseMessage Response = await SendToFixedProxy(Client, Version, new HttpMethod(Method));

				Assert.AreEqual(int.Parse(Status[..3]), (int)Response.StatusCode);
				Assert.IsEmpty(await Response.Content.ReadAsByteArrayAsync().WaitAsync(timeout));

				if (Method == "HEAD")
					Assert.AreEqual(1000, Response.Content.Headers.ContentLength);
			}
		}

		/// <summary>
		/// The proxy does not support changes of protocol, for instance to web sockets. The client is told at once.
		/// </summary>
		[TestMethod]
		public async Task ReverseProxy_Test_26_ProtocolUpgrade()
		{
			TaskCompletionSource Done = new(TaskCreationOptions.RunContinuationsAsynchronously);

			using RawWebServer WebServer = new(async (_, Stream) =>
			{
				await RawWebServer.Send(Stream, "HTTP/1.1 101 Switching Protocols\r\nConnection: Upgrade\r\nUpgrade: websocket\r\n\r\n");
				await Done.Task;
			});

			this.RegisterFixedProxy(WebServer.Port);

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send("GET /Fixed HTTP/1.1\r\nHost: localhost:8081\r\nConnection: Upgrade\r\nUpgrade: websocket\r\n\r\n");
			KeyValuePair<int, string> Response = await Connection.ReadResponse();
			Done.SetResult();

			Assert.AreEqual(501, Response.Key);
		}

		/// <summary>
		/// Large content is sent again, if the web server redirects the request.
		/// </summary>
		[TestMethod]
		[DataRow(307)]
		[DataRow(308)]
		public async Task ReverseProxy_Test_27_RedirectedContent(int StatusCode)
		{
			this.RegisterRedirection(StatusCode, "/Echo");
			this.RegisterEcho("/Echo", true);
			this.RegisterFixedProxy(8081, "/Redirect");

			using HttpClient Client = CreateClient();
			byte[] Content = CreateContent(3000000);
			using HttpResponseMessage Response = await SendToFixedProxy(Client, "1.1", HttpMethod.Post, new ByteArrayContent(Content));

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.IsTrue(Content.SequenceEqual(await Response.Content.ReadAsByteArrayAsync()));
			Assert.AreEqual(3000000, this.AssertOneReceived().ContentSize);
		}

		/// <summary>
		/// Event handlers can read the content of requests and responses. They can replace the content of requests, and add header fields.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task ReverseProxy_Test_28_EventHandlers(bool Replace)
		{
			byte[] Content = CreateContent(3000000);
			byte[] ForwardedContent = Replace ? CreateContent(2000000) : Content;
			byte[] RequestContent = null;
			byte[] ResponseContent = null;

			this.RegisterRedirection(307, "/Echo");
			this.RegisterEcho("/Echo", true);
			HttpReverseProxyResource Proxy = this.RegisterFixedProxy(8081, "/Redirect");

			Proxy.BeforeForwardRequest += async (_, e) =>
			{
				RequestContent = await e.Message.Content.ReadAsByteArrayAsync();

				if (Replace)
					e.Message.Content = new ByteArrayContent(ForwardedContent);

				e.Message.Headers.Add("X-Request", "1");
			};

			Proxy.BeforeForwardResponse += async (_, e) =>
			{
				ResponseContent = await e.Message.Content.ReadAsByteArrayAsync();
				e.Response.SetHeader("X-Response", "2");
			};

			using HttpClient Client = CreateClient();
			using HttpResponseMessage Response = await SendToFixedProxy(Client, "1.1", HttpMethod.Post, new ByteArrayContent(Content));

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual("2", Response.Headers.GetValues("X-Response").Single());
			Assert.IsTrue(ForwardedContent.SequenceEqual(await Response.Content.ReadAsByteArrayAsync()));
			Assert.IsTrue(Content.SequenceEqual(RequestContent));
			Assert.IsTrue(ForwardedContent.SequenceEqual(ResponseContent));
			Assert.IsTrue(this.received.Single().Header.TryGetHeaderField("X-Request", out HttpField Field));
			Assert.AreEqual("1", Field.Value);
		}

		/// <summary>
		/// The proxy decompresses content. The length given by the web server is then not the length of what is forwarded.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task ReverseProxy_Test_29_CompressedContent(string Version)
		{
			byte[] Content = new byte[500000];
			using MemoryStream Compressed = new();

			using (GZipStream Compressor = new(Compressed, CompressionLevel.Fastest))
			{
				Compressor.Write(Content);
			}

			byte[] CompressedContent = Compressed.ToArray();

			using RawWebServer WebServer = new(async (_, Stream) =>
			{
				await RawWebServer.Send(Stream, "HTTP/1.1 200 OK\r\nContent-Encoding: gzip\r\nContent-Length: " + CompressedContent.Length.ToString() + "\r\n\r\n");
				await Stream.WriteAsync(CompressedContent);
			});

			this.RegisterFixedProxy(WebServer.Port);

			using HttpClient Client = CreateClient();
			using HttpResponseMessage Response = await SendToFixedProxy(Client, Version, HttpMethod.Get);

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.IsEmpty(Response.Content.Headers.ContentEncoding);
			Assert.IsNull(Response.Content.Headers.ContentLength);
			Assert.IsTrue(Content.SequenceEqual(await Response.Content.ReadAsByteArrayAsync()));
		}

		/// <summary>
		/// When the proxy is closed, it does not wait for responses that are being forwarded. They are interrupted.
		/// </summary>
		[TestMethod]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task ReverseProxy_Test_30_Closed(string Version)
		{
			TaskCompletionSource Done = new(TaskCreationOptions.RunContinuationsAsynchronously);

			using RawWebServer WebServer = new(async (_, Stream) =>
			{
				await RawWebServer.Send(Stream, "HTTP/1.1 200 OK\r\nContent-Length: 10\r\n\r\n01234");
				await Done.Task;
			});

			HttpReverseProxyResource Proxy = this.RegisterFixedProxy(WebServer.Port);

			using HttpClient Client = CreateClient();
			using HttpResponseMessage Response = await SendToFixedProxy(Client, Version, HttpMethod.Get);
			Stopwatch Watch = Stopwatch.StartNew();

			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);

			await Proxy.DisposeAsync();
			await Assert.ThrowsAsync<HttpRequestException>(() => Response.Content.ReadAsStringAsync().WaitAsync(timeout));
			Done.SetResult();

			Assert.IsLessThan(5, Watch.Elapsed.TotalSeconds);

			using HttpResponseMessage Response2 = await SendToFixedProxy(Client, Version, HttpMethod.Get);
			Assert.AreEqual(HttpStatusCode.ServiceUnavailable, Response2.StatusCode);
		}
	}
}