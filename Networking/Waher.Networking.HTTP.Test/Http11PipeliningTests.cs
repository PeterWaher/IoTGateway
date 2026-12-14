using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Text;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// HTTP/1.1 requests sent in one write, without waiting for responses (pipelining, RFC 9112, §9.3.2), over a raw
	/// connection. Responses must be sent in the order the requests were received.
	/// </summary>
	[TestClass]
	public class Http11PipeliningTests : HttpServerTestsBase
	{
		private const string Get = "GET /empty HTTP/1.1\r\nHost: localhost:8081\r\n\r\n";
		private const string GetSlow = "GET /slow HTTP/1.1\r\nHost: localhost:8081\r\n\r\n";

		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			this.Setup(true, this.TestContext.TestName + ".xml", false, false, false, false);

			this.server.Register("/empty", (req, resp) => resp.Return(string.Empty), async (req, resp) =>
			{
				string Content = Encoding.ASCII.GetString(await req.ReadDataAsync());

				if (Content != "abc")
					throw new BadRequestException("Unexpected content: " + Content);

				await resp.Return(string.Empty);
			});

			this.server.Register("/slow", async (req, resp) =>
			{
				await Task.Delay(500);	// The requests that follow are received before the response.
				await resp.Return("slow");
			});
		}

		[TestCleanup]
		public Task TestCleanup()
		{
			return this.Cleanup();
		}

		[TestMethod]
		public async Task Test_01_Requests_Without_Content()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Get + Get + Get);

			for (int i = 0; i < 3; i++)
				Assert.AreEqual(string.Empty, await Connection.ReadFinalContent());
		}

		[TestMethod]
		public async Task Test_02_Requests_After_Content()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send("POST /empty HTTP/1.1\r\nHost: localhost:8081\r\nContent-Length: 3\r\n\r\nabc" + Get + Get);

			for (int i = 0; i < 3; i++)
				Assert.AreEqual(string.Empty, await Connection.ReadFinalContent());
		}

		[TestMethod]
		public async Task Test_03_Responses_In_Order()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(GetSlow + Get);

			Assert.AreEqual("slow", await Connection.ReadFinalContent());
			Assert.AreEqual(string.Empty, await Connection.ReadFinalContent());
		}

		[TestMethod]
		public async Task Test_04_Error_Responses_In_Order()
		{
			// A request for a resource that does not exist is responded to without being processed.

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(GetSlow + "GET /missing HTTP/1.1\r\nHost: localhost:8081\r\n\r\n");

			Assert.AreEqual("slow", await Connection.ReadFinalContent());
			Assert.AreEqual(404, (await Connection.ReadResponse()).Key);
		}

		[TestMethod]
		public async Task Test_05_Invalid_Request_After_Responses()
		{
			// An invalid request closes the connection, after the responses to the requests before it.

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(GetSlow + "BAD! /empty HTTP/1.1\r\nHost: localhost:8081\r\n\r\n");

			Assert.AreEqual("slow", await Connection.ReadFinalContent());
			Assert.AreEqual(405, (await Connection.ReadResponse()).Key);

			await Connection.AssertClosed();
		}

		[TestMethod]
		public async Task Test_06_Request_After_Last_Content_Byte()
		{
			// The client has the complete response when it has received the last Content-Length byte, and can send the
			// next request, even if the resource has not finished processing the first request.

			TaskCompletionSource Finish = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Finished = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.server.Register("/unfinished", async (req, resp) =>
			{
				try
				{
					resp.ContentType = PlainTextCodec.DefaultContentType;
					resp.ContentLength = 2;
					await resp.Write("OK");
					await resp.Flush(false);
					await Finish.Task;
					await resp.SendResponse();
				}
				finally
				{
					Finished.TrySetResult();
				}
			});

			try
			{
				using RawConnection Connection = await RawConnection.Connect(8081);

				await Connection.Send("GET /unfinished HTTP/1.1\r\nHost: localhost:8081\r\n\r\n");
				Assert.AreEqual("OK", await Connection.ReadFinalContent());

				await Connection.Send(Get);
				Assert.AreEqual(string.Empty, await Connection.ReadFinalContent());
			}
			finally
			{
				Finish.TrySetResult();
				await Finished.Task.WaitAsync(TimeSpan.FromSeconds(10));
			}
		}
	}
}
