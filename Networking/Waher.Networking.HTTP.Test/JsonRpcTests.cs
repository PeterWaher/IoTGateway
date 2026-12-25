using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Events.Console;
using Waher.Networking.HTTP.JsonRpc;
using Waher.Networking.HTTP.JsonRpc.Exceptions;
using Waher.Networking.Sniffers;
using Waher.Security;

namespace Waher.Networking.HTTP.Test
{
	[TestClass]
	public class JsonRpcTests : IUserSource
	{
		private HttpServer server;
		private ConsoleEventSink sink = null;
		private XmlFileSniffer xmlSniffer = null;
		private JsonRpcWebService jsonRpcWebService;
		private JsonRpcClient client;

		/// <summary>
		/// Test context
		/// </summary>
		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			string SnifferFileName = this.TestContext.TestName;
			if (string.IsNullOrEmpty(SnifferFileName))
				SnifferFileName = "JsonRpc";

			SnifferFileName = "Sniffers" + Path.DirectorySeparatorChar + SnifferFileName + ".xml";

			this.sink = new ConsoleEventSink();
			Log.Register(this.sink);

			File.Delete(SnifferFileName);
			this.xmlSniffer = new XmlFileSniffer(SnifferFileName,
				@"..\..\..\..\..\Waher.IoTGateway.Resources\Transforms\SnifferXmlToHtml.xslt",
				int.MaxValue, BinaryPresentationMethod.ByteCount);

			this.server = new HttpServer(8081);

			this.jsonRpcWebService = new JsonRpcTestWebService("/endpoint", true, true);
			this.server.Register(this.jsonRpcWebService);

			this.client = new JsonRpcClient("http://localhost:8081/endpoint",
				new ConsoleOutSniffer(BinaryPresentationMethod.ByteCount, LineEnding.NewLine),
				this.xmlSniffer);
		}

		private class JsonRpcTestWebService(string ResourceName, bool UserSessions, bool CaseSensitive) 
			: JsonRpcWebService(ResourceName, UserSessions, CaseSensitive)
		{
			public override string Title => "Test WS";
			public override string ShortDescription => "Test Web Service";
			public override string MarkdownDescription => "This web service is used for testing JSON-RPC functionality.";
			
			[JsonRpcMethod]
			protected static int Add(int a = 1, int b = 2)
			{
				return a + b;
			}

			[JsonRpcMethod]
			protected static int Sub(int a = 1, int b = 2)
			{
				return a - b;
			}

			[JsonRpcMethod]
			protected static int Refuse()
			{
				throw new ForbiddenException("Refused.");
			}
		}

		private class DocumentedWebService()
			: JsonRpcWebService("/documented", false, true)
		{
			public override string Title => "Documented WS";
			public override string ShortDescription => "Web Service with a documentation page";
			public override string MarkdownDescription => "This web service is used for testing the documentation page.";
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.jsonRpcWebService is not null)
			{
				this.server.Unregister(this.jsonRpcWebService);
				this.jsonRpcWebService = null;
			}

			if (this.server is not null)
			{
				await this.server.DisposeAsync();
				this.server = null;
			}

			if (this.xmlSniffer is not null)
			{
				await this.xmlSniffer.DisposeAsync();
				this.xmlSniffer = null;
			}

			if (this.sink is not null)
			{
				Log.Unregister(this.sink);
				await this.sink.DisposeAsync();
				this.sink = null;
			}
		}

		public Task<IUser> TryGetUser(string UserName)
		{
			if (UserName == "User")
				return Task.FromResult<IUser>(new User("User", "Password", []));
			else
				return Task.FromResult<IUser>(null);
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", 3, 4, 7)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", 3, 4, 7)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", 3, 4, 7)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", 3, 4, 7)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", 4, 3, 7)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", 4, 3, 7)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", 4, 3, 7)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", 4, 3, 7)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Sub", 3, 4, -1)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Sub", 3, 4, -1)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Sub", 3, 4, -1)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Sub", 3, 4, -1)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Sub", 4, 3, 1)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Sub", 4, 3, 1)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Sub", 4, 3, 1)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Sub", 4, 3, 1)]
		public async Task Test_01_RequestDictionaryParameters(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, int A, int B, int ExpectedResult)
		{
			object Result = await this.client.Request(Method, Version, MethodName,
				new Dictionary<string, object>()
				{
					{ "a", A },
					{ "b", B }
				});

			Assert.AreEqual(ExpectedResult, Result);
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", 3, 4, 7)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", 3, 4, 7)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", 3, 4, 7)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", 3, 4, 7)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", 4, 3, 7)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", 4, 3, 7)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", 4, 3, 7)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", 4, 3, 7)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Sub", 3, 4, -1)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Sub", 3, 4, -1)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Sub", 3, 4, -1)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Sub", 3, 4, -1)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Sub", 4, 3, 1)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Sub", 4, 3, 1)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Sub", 4, 3, 1)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Sub", 4, 3, 1)]
		public async Task Test_02_RequestArrayParameters(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, int A, int B, int ExpectedResult)
		{
			object Result = await this.client.Request(Method, Version, MethodName,
				new object[] { A, B });

			Assert.AreEqual(ExpectedResult, Result);
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", 3, 4)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", 3, 4)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", 3, 4)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", 3, 4)]
		public async Task Test_03_NotifyDictionaryParameters(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, int A, int B)
		{
			await this.client.Notify(Method, Version, MethodName,
				new Dictionary<string, object>()
				{
					{ "a", A },
					{ "b", B }
				});
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", 3, 4)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", 3, 4)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", 3, 4)]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", 3, 4)]
		public async Task Test_04_NotifyArrayParameters(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, int A, int B)
		{
			await this.client.Notify(Method, Version, MethodName,
				new object[] { A, B });
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		public async Task Test_05_RequestDictionaryParameters_Error(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, object A, object B,
			Type ExpectedException)
		{
			Exception Exception = null;

			try
			{
				await this.client.Request(Method, Version, MethodName,
					new Dictionary<string, object>()
					{
						{ "a", A },
						{ "b", B }
					});
			}
			catch (Exception ex)
			{
				Exception = ex;
			}

			Assert.IsNotNull(Exception, "Exception expected.");
			Assert.AreEqual(ExpectedException, Exception.GetType());
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		public async Task Test_06_RequestArrayParameters_Error(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, object A, object B,
			Type ExpectedException)
		{
			Exception Exception = null;

			try
			{
				await this.client.Request(Method, Version, MethodName,
					new object[] { A, B });
			}
			catch (Exception ex)
			{
				Exception = ex;
			}

			Assert.IsNotNull(Exception, "Exception expected.");
			Assert.AreEqual(ExpectedException, Exception.GetType());
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		public async Task Test_07_NotifyDictionaryParameters_Error(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, object A, object B,
			Type ExpectedException)
		{
			Exception Exception = null;

			try
			{
				await this.client.Notify(Method, Version, MethodName,
					new Dictionary<string, object>()
					{
						{ "a", A },
						{ "b", B }
					});
			}
			catch (Exception ex)
			{
				Exception = ex;
			}

			Assert.IsNotNull(Exception, "Exception expected.");
			Assert.AreEqual(ExpectedException, Exception.GetType());
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "X", 3, 4, typeof(JsonRpcMethodNotFoundError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV2, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV1, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		[DataRow(JsonRpcHttpMethod.POST, JsonRpcVersion.JsonRpcV2, "Add", "a", "b", typeof(JsonRpcInvalidParametersError))]
		public async Task Test_08_NotifyArrayParameters_Error(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, object A, object B,
			Type ExpectedException)
		{
			Exception Exception = null;

			try
			{
				await this.client.Notify(Method, Version, MethodName,
					new object[] { A, B });
			}
			catch (Exception ex)
			{
				Exception = ex;
			}

			Assert.IsNotNull(Exception, "Exception expected.");
			Assert.AreEqual(ExpectedException, Exception.GetType());
		}

		[TestMethod]
		public async Task Test_09_BatchRequests()
		{
			JsonRpcResult[] Results = await this.client.BatchProcess(
				new JsonRpcRequest("Add", 3, 4),
				new JsonRpcRequest("Sub", 3, 4));

			Assert.HasCount(2, Results);
			
			Assert.IsTrue(Results[0].HasResult);
			Assert.AreEqual(7, Results[0].Result);
			
			Assert.IsTrue(Results[1].HasResult);
			Assert.AreEqual(-1, Results[1].Result);
		}

		[TestMethod]
		public async Task Test_10_EmptyBatch()
		{
			await Assert.ThrowsAsync<JsonRpcInvalidRequestError>(async () =>
				await this.client.BatchProcess());
		}

		[TestMethod]
		public async Task Test_11_BatchNotifications()
		{
			JsonRpcResult[] Results = await this.client.BatchProcess(
				new JsonRpcNotification("Add", 3, 4),
				new JsonRpcNotification("Sub", 3, 4));

			Assert.IsEmpty(Results);
		}

		[TestMethod]
		public async Task Test_12_BatchMixed()
		{
			JsonRpcResult[] Results = await this.client.BatchProcess(
				new JsonRpcNotification("Add", 3, 4),
				new JsonRpcRequest("Sub", 3, 4));

			Assert.HasCount(1, Results);

			Assert.IsTrue(Results[0].HasResult);
			Assert.AreEqual(-1, Results[0].Result);
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", 3, 5)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", 4, 6)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Sub", 3, 1)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Sub", 4, 2)]
		public async Task Test_13_RequestDefaultArgumentValues(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, int A, int ExpectedResult)
		{
			object Result = await this.client.Request(Method, Version, MethodName,
				new Dictionary<string, object>()
				{
					{ "a", A }
				});

			Assert.AreEqual(ExpectedResult, Result);
		}

		[TestMethod]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Add", 3)]
		[DataRow(JsonRpcHttpMethod.GET, JsonRpcVersion.JsonRpcV1, "Sub", -1)]
		public async Task Test_14_RequestAllDefaultArgumentValues(JsonRpcHttpMethod Method,
			JsonRpcVersion Version, string MethodName, int ExpectedResult)
		{
			object Result = await this.client.Request(Method, Version, MethodName);

			Assert.AreEqual(ExpectedResult, Result);
		}

		[TestMethod]
		[DataRow("Add", "[3,4]", false)]
		[DataRow("Add", "[\"a\",\"b\"]", true)]
		[DataRow("X", "[3,4]", true)]
		[DataRow("Refuse", "[]", true)]
		public async Task Test_15_Connection_Can_Be_Used_After_Error(string MethodName, string Parameters,
			bool ExpectError)
		{
			int NrConnections = 0;

			using SocketsHttpHandler Handler = new()
			{
				ConnectCallback = async (Context, Cancel) =>
				{
					Socket Socket = new(SocketType.Stream, ProtocolType.Tcp);
					NrConnections++;
					await Socket.ConnectAsync(Context.DnsEndPoint, Cancel);
					return new NetworkStream(Socket, true);
				}
			};
			using HttpClient Client = new(Handler);
			Client.DefaultRequestHeaders.Accept.ParseAdd("application/json");

			string Response = await Post(Client, MethodName, Parameters);
			Assert.AreEqual(ExpectError, Response.Contains("\"error\""), Response);

			// If the server responds twice, or closes the connection, it does so directly after the response.

			await Task.Delay(100);

			Response = await Post(Client, "Add", "[5,6]");
			Assert.Contains("11", Response);
			Assert.AreEqual(1, NrConnections, "The server closed the connection.");
		}

		private static async Task<string> Post(HttpClient Client, string MethodName, string Parameters)
		{
			using StringContent Content = new("{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"" + MethodName +
				"\",\"params\":" + Parameters + "}", Encoding.UTF8, "application/json");
			using HttpResponseMessage Response = await Client.PostAsync("http://localhost:8081/endpoint", Content);

			return await Response.Content.ReadAsStringAsync();
		}

		[TestMethod]
		[DataRow("GET /documented HTTP/1.1\r\nHost: a{{6007*7}}b\r\n\r\n")]
		[DataRow("GET http://a{{6007*7}}b/documented HTTP/1.1\r\n\r\n")]
		[DataRow("GET /documented HTTP/1.1\r\nHost: a<b>c\r\n\r\n")]
		[DataRow("GET /documented HTTP/1.1\r\nHost: a`b\r\n\r\n")]
		[DataRow("GET /documented HTTP/1.1\r\nHost: a'b\r\n\r\n")]
		[DataRow("GET /documented HTTP/1.1\r\nHost: a/b\r\n\r\n")]
		public async Task Test_16_Invalid_Host_Is_Refused(string Request)
		{
			this.server.Register(new DocumentedWebService());

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send(Request);
			KeyValuePair<int, string> Response = await Connection.ReadResponse();

			Assert.DoesNotContain("42049", Response.Value);
			Assert.AreEqual(400, Response.Key);

			// The connection can be used for other requests.

			await Connection.Send("GET /documented HTTP/1.1\r\nHost: localhost\r\n\r\n");
			Response = await Connection.ReadResponse();

			Assert.AreEqual(200, Response.Key, Response.Value);
		}

		[TestMethod]
		[DataRow("localhost:8081")]
		[DataRow("127.0.0.1")]
		[DataRow("[::1]:8081")]
		[DataRow("my_host-1.example.org")]
		[DataRow("xn--bcher-kva.example")]
		[DataRow("")]
		[DataRow(null)]
		public async Task Test_17_Valid_Host_Is_Accepted(string Host)
		{
			this.server.Register(new DocumentedWebService());

			using RawConnection Connection = await RawConnection.Connect(8081);

			await Connection.Send("GET /documented HTTP/1.1\r\n" +
				(Host is null ? string.Empty : "Host: " + Host + "\r\n") + "\r\n");
			KeyValuePair<int, string> Response = await Connection.ReadResponse();

			Assert.AreEqual(200, Response.Key, Response.Value);
			Assert.Contains("http://" + Host + "/documented", WebUtility.HtmlDecode(Response.Value));
		}

		/// <summary>
		/// Requests received over XMPP are not checked by the web server. They are only checked by the resource.
		/// </summary>
		[TestMethod]
		[DataRow("httpx", "gateway@example.org", true)]
		[DataRow("httpx", "gateway@example.org/a1b2c3", true)]
		[DataRow("httpx", "a{{6007*7}}b@example.org", false)]
		[DataRow("httpx", "gateway@example.org/<b>", false)]
		[DataRow("http", "localhost:8081", true)]
		[DataRow("http", "gateway@example.org", false)]
		public void Test_18_Host_Is_Checked_By_Resource(string UriScheme, string Host, bool Valid)
		{
			HttpRequestHeader Header = new("GET", "/endpoint", "1.1", UriScheme, null,
				new KeyValuePair<string, string>("Host", Host));
			using HttpRequest Request = new(this.server, Header, null, "client@example.org/1", "gateway@example.org/2");

			if (Valid)
				this.jsonRpcWebService.Validate(Request);
			else
				Assert.ThrowsExactly<BadRequestException>(() => this.jsonRpcWebService.Validate(Request));
		}

		// TODO: Server-sent Events (SSE) over HTTP/1
		// TODO: Server-sent Events (SSE) over HTTP/2

	}
}
