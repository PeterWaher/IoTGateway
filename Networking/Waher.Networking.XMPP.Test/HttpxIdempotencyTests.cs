using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP;
using Waher.Networking.XMPP.HTTPX;
using Waher.Networking.XMPP.InBandBytestreams;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// A request with an Idempotency-Key is executed once, also if it is sent over XMPP. If the client sends it again, it gets the same
	/// response. Clients are identified by their XMPP addresses, and do not need an Authorization header.
	/// </summary>
	[TestClass]
	public class HttpxIdempotencyTests
	{
		private const string Server = "server@example.org/s";
		private const string SameServer = "server@example.org/s2";      // Another connection to the same web server.
		private const string Client = "client@example.org/a";
		private const string SameClient = "client@example.org/b";       // The same account, for instance after having reconnected.
		private const string OtherClient = "other@example.org/a";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private readonly Dictionary<string, Recipient> recipients = [];
		private readonly Dictionary<string, HttpxClient> clients = [];
		private readonly List<XmppClient> connections = [];
		private readonly List<HttpxServer> servers = [];
		private HttpServer webServer;
		private int nrOrders = 0;

		[TestInitialize]
		public void TestInitialize()
		{
			this.webServer = new HttpServer([], [], null);
			this.webServer.Register(new OrderResource(this, "/Order", false));
			this.webServer.Register(new OrderResource(this, "/OwnHandling", true));

			this.ConnectServer(Server);
			this.ConnectServer(SameServer);

			foreach (string FullJid in new string[] { Client, SameClient, OtherClient })
				this.clients[FullJid] = new HttpxClient(this.Connect(FullJid), 4096);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			foreach (HttpxClient HttpxClient in this.clients.Values)
				HttpxClient.Dispose();

			foreach (HttpxServer HttpxServer in this.servers)
				HttpxServer.Dispose();

			await this.webServer.DisposeAsync();

			foreach (XmppClient Connection in this.connections)
				await Connection.DisposeAsync();
		}

		/// <summary>
		/// The response is the same, regardless of its size and how it is sent.
		/// </summary>
		/// <param name="InBand">If large contents is sent in-band, instead of in messages.</param>
		/// <param name="Size">Size of the response.</param>
		[TestMethod]
		[DataRow(false, 10)]
		[DataRow(false, 60000)]
		[DataRow(true, 60000)]
		public async Task Test_01_Repeated(bool InBand, int Size)
		{
			if (InBand)
			{
				this.servers[0].IbbClient = new IbbClient(this.connections[0], 4096);

				foreach (HttpxClient HttpxClient in this.clients.Values)
					HttpxClient.IbbClient = new IbbClient(HttpxClient.Client, 4096);
			}

			AssertOrder(1, Size, await this.Order(Client, "1", Size));
			AssertOrder(1, Size, await this.Order(Client, "1", Size));
			AssertOrder(1, Size, await this.Order(SameClient, "1", Size));
			AssertOrder(2, Size, await this.Order(Client, "2", Size));
			AssertOrder(3, Size, await this.Order(Client, null, Size));
			AssertOrder(4, Size, await this.Order(Client, null, Size));
		}

		/// <summary>
		/// Clients do not receive responses to others, if they use the same key.
		/// </summary>
		[TestMethod]
		public async Task Test_02_OtherClients()
		{
			for (int i = 0; i < 2; i++)
			{
				AssertOrder(1, 10, await this.Order(Client, "1", 10));
				AssertOrder(2, 10, await this.Order(OtherClient, "1", 10));
			}
		}

		/// <summary>
		/// If the client is a proxy, it can send requests for several users.
		/// </summary>
		[TestMethod]
		public async Task Test_03_SeveralUsers()
		{
			HttpField User1 = new("Authorization", "Bearer 1");
			HttpField User2 = new("Authorization", "Bearer 2");

			for (int i = 0; i < 2; i++)
			{
				AssertOrder(1, 10, await this.Order(Client, "1", 10, User1));
				AssertOrder(2, 10, await this.Order(Client, "1", 10, User2));
				AssertOrder(3, 10, await this.Order(Client, "1", 10));
			}
		}

		/// <summary>
		/// The XMPP connection is lost while the response is being sent. When the client sends the request again, it gets the entire
		/// response.
		/// </summary>
		[TestMethod]
		public async Task Test_04_ConnectionLost()
		{
			await Assert.ThrowsExactlyAsync<TimeoutException>(() => this.Order(Client, "1", 60000, "?disconnect=1", TimeSpan.FromSeconds(1)));
			Assert.AreEqual(1, this.nrOrders);

			this.ConnectServer(Server);

			AssertOrder(1, 60000, await this.Order(Client, "1", 60000, "?disconnect=1", timeout));
		}

		/// <summary>
		/// The client sends the request twice at the same time. Requests received on the same connection are executed one at a time.
		/// </summary>
		/// <param name="To">Connection the second request is sent to.</param>
		/// <param name="ExpectedStatusCode">Expected status code of the response to the request that is not executed.</param>
		[TestMethod]
		[DataRow(Server, 200)]
		[DataRow(SameServer, 409)]
		public async Task Test_05_SameTime(string To, int ExpectedStatusCode)
		{
			const string Resource = "/Order/10?ms=300";

			Answer[] Answers = await Task.WhenAll(
				this.Send(Client, Server, "1", Resource, timeout),
				this.Send(SameClient, To, "1", Resource, timeout));

			Array.Sort(Answers, (a1, a2) => a1.StatusCode - a2.StatusCode);

			AssertOrder(1, 10, Answers[0]);
			Assert.AreEqual(ExpectedStatusCode, Answers[1].StatusCode);
			Assert.AreEqual(1, this.nrOrders);

			AssertOrder(1, 10, await this.Send(Client, To, "1", Resource, timeout));
		}

		/// <summary>
		/// The same key cannot be used for another request.
		/// </summary>
		[TestMethod]
		public async Task Test_06_OtherRequest()
		{
			AssertOrder(1, 10, await this.Order(Client, "1", 10));

			Answer Answer = await this.Order(Client, "1", 10, "?ms=1", timeout);

			Assert.AreEqual(422, Answer.StatusCode, Encoding.UTF8.GetString(Answer.Contents));
			Assert.AreEqual(1, this.nrOrders);
		}

		[TestMethod]
		public async Task Test_07_RangesNotSupported()
		{
			Answer Answer = await this.Order(Client, "1", 10, new HttpField("Content-Range", "bytes 0-1/2"));

			Assert.AreEqual(501, Answer.StatusCode, Encoding.UTF8.GetString(Answer.Contents));
			StringAssert.Contains(Encoding.UTF8.GetString(Answer.Contents), "not supported for ranged requests");
			Assert.AreEqual(0, this.nrOrders);
		}

		/// <summary>
		/// The server does not check the header, if the resource handles it.
		/// </summary>
		[TestMethod]
		public async Task Test_08_HandledByResource()
		{
			for (int i = 1; i <= 2; i++)
				AssertOrder(i, 10, await this.Send(Client, Server, "1", "/OwnHandling/10", timeout));
		}

		private class Answer
		{
			public int StatusCode;
			public string OrderNr;
			public byte[] Contents;
		}

		private static void AssertOrder(int Nr, int Size, Answer Answer)
		{
			Assert.AreEqual(200, Answer.StatusCode, Encoding.UTF8.GetString(Answer.Contents));
			Assert.AreEqual(Nr.ToString(), Answer.OrderNr);
			CollectionAssert.AreEqual(Contents(Nr, Size), Answer.Contents);
		}

		private static byte[] Contents(int Nr, int Size)
		{
			byte[] Result = new byte[Size];
			new Random(Nr).NextBytes(Result);
			return Result;
		}

		private Task<Answer> Order(string From, string Key, int Size, params HttpField[] Headers)
		{
			return this.Send(From, Server, Key, "/Order/" + Size, timeout, Headers);
		}

		private Task<Answer> Order(string From, string Key, int Size, string Query, TimeSpan Timeout)
		{
			return this.Send(From, Server, Key, "/Order/" + Size + Query, Timeout);
		}

		private async Task<Answer> Send(string From, string To, string Key, string Resource, TimeSpan Timeout, params HttpField[] Headers)
		{
			TaskCompletionSource<bool> Done = new(TaskCreationOptions.RunContinuationsAsynchronously);
			MemoryStream Received = new();
			Answer Result = new();

			if (Key is not null)
				Headers = [.. Headers, new HttpField("Idempotency-Key", "\"" + Key + "\"")];

			await this.clients[From].POST(To, Resource, Encoding.UTF8.GetBytes("{}"), "application/json", (_, e) =>
			{
				Result.StatusCode = e.StatusCode;

				if (e.HttpResponse is not null)
				{
					foreach (KeyValuePair<string, string> P in e.HttpResponse.GetHeaders())
					{
						if (P.Key == "X-Order")
							Result.OrderNr = P.Value;
					}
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

			Assert.IsTrue(await Done.Task.WaitAsync(Timeout));
			Result.Contents = Received.ToArray();

			return Result;
		}

		/// <summary>
		/// Resource that places an order each time it is executed.
		/// </summary>
		private class OrderResource(HttpxIdempotencyTests Tests, string ResourceName, bool OwnHandling) :
			HttpSynchronousResource(ResourceName), IHttpPostMethod
		{
			public override bool HandlesIdempotency => OwnHandling;
			public override bool HandlesSubPaths => true;
			public override bool UserSessions => false;
			public bool AllowsPOST => true;

			public async Task POST(HttpRequest Request, HttpResponse Response)
			{
				int Nr = Interlocked.Increment(ref Tests.nrOrders);
				byte[] Bin = Contents(Nr, int.Parse(Request.SubPath[1..]));
				int Half = Bin.Length / 2;

				if (Request.Header.TryGetQueryParameter("ms", out string s))
					await Task.Delay(int.Parse(s));

				Response.ContentType = "application/octet-stream";
				Response.SetHeader("X-Order", Nr.ToString());

				await Response.Write(true, Bin, 0, Half);

				if (Request.Header.TryGetQueryParameter("disconnect", out _))
					await Tests.connections[0].HardOffline();

				await Response.Write(true, Bin, Half, Bin.Length - Half);
			}
		}

		/// <summary>
		/// Receives stanzas, and processes them one at a time.
		/// </summary>
		private class Recipient(NestingTests.TestTransport Transport)
		{
			private readonly object synchObj = new();
			private Task last = Task.CompletedTask;

			public void Receive(string Xml)
			{
				lock (this.synchObj)
				{
					this.last = this.last.ContinueWith((_) => Transport.Receive(Xml), TaskScheduler.Default).Unwrap();
				}
			}
		}

		/// <summary>
		/// Connects the web server to the XMPP network. The first connection made is the first one in the list of connections.
		/// </summary>
		private void ConnectServer(string FullJid)
		{
			this.servers.Add(new HttpxServer(this.Connect(FullJid), this.webServer, 4096));
		}

		/// <summary>
		/// Connects a client.
		/// </summary>
		private XmppClient Connect(string FullJid)
		{
			NestingTests.TestTransport Transport = new();

			Transport.OnTextSent += (_, Xml) =>
			{
				string To = Regex.Match(Xml, "^<\\w+[^>]* to='(?'To'[^']*)'").Groups["To"].Value;

				if (this.recipients.TryGetValue(To, out Recipient Recipient))
					Recipient.Receive(Xml);

				return Task.FromResult(true);
			};

			XmppClient Result = new(Transport, XmppState.Connected, "<stream:stream xmlns='jabber:client' xmlns:stream='http://etherx.jabber.org/streams'>",
				"</stream:stream>", FullJid, typeof(HttpxIdempotencyTests).Assembly)
			{
				SendFromAddress = true
			};

			this.recipients[FullJid] = new Recipient(Transport);
			this.connections.Add(Result);

			return Result;
		}
	}
}
