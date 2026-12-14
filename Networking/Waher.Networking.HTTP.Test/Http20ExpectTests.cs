using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// HTTP/2 requests with "Expect: 100-continue" (RFC 9110, §10.1.1), and requests with header blocks continued in
	/// CONTINUATION frames (RFC 9113, §6.10).
	/// </summary>
	[TestClass]
	public class Http20ExpectTests : HttpServerTestsBase
	{
		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			this.Setup(true, this.TestContext.TestName + ".xml", false, false, false, false);

			this.server.Register("/echo", (req, resp) => resp.Return(string.Empty), async (req, resp) =>
			{
				byte[] Content = req.HasData ? await req.ReadDataAsync() : [];
				await resp.Return(Encoding.ASCII.GetString(Content));
			});
		}

		[TestCleanup]
		public Task TestCleanup()
		{
			return this.Cleanup();
		}

		private static HttpClient CreateClient()
		{
			return CreateClient(TimeSpan.FromSeconds(1));	// Default time to wait for 100 (Continue).
		}

		/// <summary>
		/// Creates an HTTP client.
		/// </summary>
		/// <param name="Expect100ContinueTimeout">Time the client waits for 100 (Continue), before it sends the content anyway.</param>
		private static HttpClient CreateClient(TimeSpan Expect100ContinueTimeout)
		{
			return new HttpClient(new SocketsHttpHandler()
			{
				Expect100ContinueTimeout = Expect100ContinueTimeout
			})
			{
				Timeout = TimeSpan.FromSeconds(10)
			};
		}

		/// <summary>
		/// Posts content to the echo resource, and checks that it is returned. The content is sent after the header block
		/// has been received.
		/// </summary>
		/// <param name="Expect100ContinueTimeout">Time the client waits for 100 (Continue), before it sends the content anyway.</param>
		/// <param name="ExpectContinue">If the request has "Expect: 100-continue".</param>
		/// <param name="LargeHeader">If the header block is larger than the maximum frame size (16384 bytes), so it is
		/// sent in a HEADERS frame and a CONTINUATION frame.</param>
		private static async Task PostEcho(TimeSpan Expect100ContinueTimeout, bool ExpectContinue, bool LargeHeader)
		{
			using HttpClient Client = CreateClient(Expect100ContinueTimeout);
			using HttpRequestMessage Request = new(HttpMethod.Post, "http://localhost:8081/echo")
			{
				Version = HttpVersion.Version20,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Content = new DelayedContent("hello=world")
			};

			if (ExpectContinue)
				Request.Headers.ExpectContinue = true;

			if (LargeHeader)
				Request.Headers.Add("X-Large", new string('a', 20000));

			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.AreEqual(HttpVersion.Version20, Response.Version);
			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual("hello=world", await Response.Content.ReadAsStringAsync());
		}

		/// <summary>
		/// Content sent some time after the header, so the server receives the header block before the content.
		/// </summary>
		private sealed class DelayedContent : HttpContent
		{
			private readonly byte[] content;

			public DelayedContent(string Text)
			{
				this.content = Encoding.ASCII.GetBytes(Text);
			}

			protected override async Task SerializeToStreamAsync(Stream stream, TransportContext context)
			{
				await stream.FlushAsync();	// Sends the header block.
				await Task.Delay(500);
				await stream.WriteAsync(this.content);
			}

			protected override bool TryComputeLength(out long length)
			{
				length = this.content.Length;
				return true;
			}
		}

		[TestMethod]
		public async Task Test_01_No_Content()
		{
			// The stream ends with the header, so no content is to come, and the request is answered directly.

			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8081/echo")
			{
				Version = HttpVersion.Version20,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};
			Request.Headers.ExpectContinue = true;

			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.AreEqual(HttpVersion.Version20, Response.Version);
			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual(string.Empty, await Response.Content.ReadAsStringAsync());
		}

		[TestMethod]
		public async Task Test_02_Content()
		{
			using HttpClient Client = CreateClient();
			using HttpRequestMessage Request = new(HttpMethod.Post, "http://localhost:8081/echo")
			{
				Version = HttpVersion.Version20,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact,
				Content = new StringContent("hello=world")
			};
			Request.Headers.ExpectContinue = true;

			using HttpResponseMessage Response = await Client.SendAsync(Request);

			Assert.AreEqual(HttpVersion.Version20, Response.Version);
			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
			Assert.AreEqual("hello=world", await Response.Content.ReadAsStringAsync());
		}

		[TestMethod]
		public Task Test_03_Continue_Before_Content()
		{
			// The client waits for 100 (Continue) longer than the request timeout, so the content is sent only after 100
			// (Continue). The stream remains open after it, for the content and the final response (RFC 9113, §8.1).

			return PostEcho(TimeSpan.FromSeconds(30), true, false);
		}

		[TestMethod]
		public Task Test_04_Header_In_Continuation_Frame()
		{
			// The request is processed once, when its content has been received, and not already when the header block
			// ends.

			return PostEcho(TimeSpan.FromSeconds(1), false, true);
		}

		[TestMethod]
		public Task Test_05_Continue_After_Continuation_Frame()
		{
			return PostEcho(TimeSpan.FromSeconds(30), true, true);
		}
	}
}
