using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Networking.HTTP.Authentication;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// HTTP/1.1 requests with "Expect: 100-continue" (RFC 9110, §10.1.1), sent over a raw connection.
	/// </summary>
	[TestClass]
	public class Http11ExpectTests : HttpServerTestsBase
	{
		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			this.Setup(true, this.TestContext.TestName + ".xml", false, false, false, false);

			this.server.Register("/echo", null, async (req, resp) =>
			{
				byte[] Content = req.HasData ? await req.ReadDataAsync() : [];
				await resp.Return(Encoding.ASCII.GetString(Content));
			});

			this.server.Register("/protected", null, (req, resp) => resp.Return("Protected"),
				new BasicAuthentication("Test", this));
		}

		[TestCleanup]
		public Task TestCleanup()
		{
			return this.Cleanup();
		}

		private static string ExpectRequest(string Resource, string ContentField)
		{
			return "POST " + Resource + " HTTP/1.1\r\nHost: localhost:8081\r\n" + ContentField +
				"\r\nExpect: 100-continue\r\n\r\n";
		}

		[TestMethod]
		public async Task Test_01_Content_After_Continue()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/echo", "Content-Length: 11"));
			Assert.AreEqual(100, (await Connection.ReadResponse()).Key);

			await Connection.Send("hello=world");
			Assert.AreEqual("hello=world", await Connection.ReadFinalContent());

			// The connection can be used for the next request.
			await Connection.Send("POST /echo HTTP/1.1\r\nHost: localhost:8081\r\nContent-Length: 3\r\n\r\nabc");
			Assert.AreEqual("abc", await Connection.ReadFinalContent());
		}

		[TestMethod]
		public async Task Test_02_Content_Without_Waiting()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/echo", "Content-Length: 11"));
			await Task.Delay(100);      // Content sent separately, without waiting for 100 (Continue).
			await Connection.Send("hello=world");

			Assert.AreEqual("hello=world", await Connection.ReadFinalContent());
		}

		[TestMethod]
		public async Task Test_03_Content_With_Header()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/echo", "Content-Length: 11") + "hello=world");
			Assert.AreEqual("hello=world", await Connection.ReadFinalContent());
		}

		[TestMethod]
		public async Task Test_04_No_Content()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/echo", "Content-Length: 0"));
			Assert.AreEqual(string.Empty, await Connection.ReadFinalContent());
		}

		[TestMethod]
		public async Task Test_05_Chunked_Content_After_Continue()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/echo", "Transfer-Encoding: chunked"));
			Assert.AreEqual(100, (await Connection.ReadResponse()).Key);

			await Connection.Send("5\r\nhello\r\n6\r\n=world\r\n0\r\n\r\n");
			Assert.AreEqual("hello=world", await Connection.ReadFinalContent());
		}

		[TestMethod]
		public async Task Test_06_Final_Status_Instead_Of_Continue()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/missing", "Content-Length: 11"));
			Assert.AreEqual(404, (await Connection.ReadResponse()).Key);
		}

		[TestMethod]
		public async Task Test_07_Connection_Closed_After_Final_Status()
		{
			// Content sent after a final status, instead of 100 (Continue), would otherwise be read as the next
			// request (RFC 9112, §9.3). Here, the content is a request of its own, which must not be answered.

			string Content = "POST /echo HTTP/1.1\r\nHost: localhost:8081\r\nContent-Length: 0\r\n\r\n";
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/missing", "Content-Length: " + Content.Length.ToString()));
			Assert.AreEqual(404, (await Connection.ReadResponse()).Key);
			StringAssert.Contains(Connection.LastHeader, "\r\nConnection: close");

			try
			{
				await Connection.Send(Content);
			}
			catch (IOException)
			{
				// Connection already closed.
			}

			await Connection.AssertClosed();
		}

		[TestMethod]
		public async Task Test_08_Connection_Closed_After_Unauthorized()
		{
			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/protected", "Content-Length: 11"));
			Assert.AreEqual(401, (await Connection.ReadResponse()).Key);
			StringAssert.Contains(Connection.LastHeader, "\r\nConnection: close");

			await Connection.AssertClosed();
		}

		[TestMethod]
		public async Task Test_09_Connection_Kept_After_Final_Status_Without_Content()
		{
			// No content is to come, so the connection can be used for the next request.

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/missing", "Content-Length: 0"));
			Assert.AreEqual(404, (await Connection.ReadResponse()).Key);
			Assert.IsFalse(Connection.LastHeader.Contains("\r\nConnection: close"), "Connection closed.");

			await Connection.Send("POST /echo HTTP/1.1\r\nHost: localhost:8081\r\nContent-Length: 3\r\n\r\nabc");
			Assert.AreEqual("abc", await Connection.ReadFinalContent());
		}

		[TestMethod]
		public async Task Test_10_Counted_Once()
		{
			// The request is registered before 100 (Continue), and again when its content has been received, but
			// counted once in the statistics.

			this.server.GetCommunicationStatisticsSinceLast();

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(ExpectRequest("/echo", "Content-Length: 11"));
			Assert.AreEqual(100, (await Connection.ReadResponse()).Key);

			await Connection.Send("hello=world");
			Assert.AreEqual("hello=world", await Connection.ReadFinalContent());

			CommunicationStatistics Statistics = this.server.GetCommunicationStatisticsSinceLast();

			Assert.AreEqual(1L, Statistics.NrCalls);
			Assert.AreEqual(1L, Statistics.CallsPerMethod["POST"].Count);
		}

		[TestMethod]
		public async Task Test_11_Expectation_Ignored_In_Http10()
		{
			// The expectation is ignored in HTTP/1.0 (RFC 9110, §10.1.1): no 100 (Continue) is sent, and the content
			// is read before the request is processed.

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send("POST /echo HTTP/1.0\r\nHost: localhost:8081\r\nContent-Length: 11\r\nExpect: 100-continue\r\n\r\n");
			await Connection.AssertNothingReceived(1000);

			await Connection.Send("hello=world");

			KeyValuePair<int, string> Response = await Connection.ReadResponse();

			Assert.AreEqual(200, Response.Key);
			Assert.AreEqual("hello=world", Response.Value);
		}
	}
}
