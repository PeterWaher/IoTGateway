using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Networking.HTTP;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.HTTPX;
using Waher.Networking.XMPP.InBandBytestreams;
using Waher.Networking.XMPP.P2P;
using Waher.Networking.XMPP.P2P.SOCKS5;
using Waher.Networking.XMPP.Test.E2eTests;
using Waher.Persistence;
using Waher.Persistence.Files;
using Waher.Runtime.Temporary;
using Waher.Security.EllipticCurves.E2EE;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Large contents is sent over XMPP at the rate the recipient receives it. Only a small part of it is stored meanwhile, and the sender can
	/// process other stanzas. If the recipient leaves, the resource returning the contents is told.
	/// </summary>
	[TestClass]
	public class HttpxSlowRecipientTests
	{
		private const string Messages = "Messages";
		private const string InBand = "In-band";
		private const string Socks5 = "SOCKS5";
		private const string Posted = "Posted";
		private const string Asker = "asker@example.org/a";
		private const string Sender = "sender@example.org/s";
		private const string ProxyAddress = "proxy.example.org";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(20);
		private static readonly byte[] block = CreateBlock();

		private readonly TaskCompletionSource<bool> go = new(TaskCreationOptions.RunContinuationsAsynchronously);
		private readonly TaskCompletionSource<Exception> pageResult = new(TaskCreationOptions.RunContinuationsAsynchronously);
		private NestingTests.TestTransport askerTransport;
		private NestingTests.TestTransport senderTransport;
		private HttpxContentTests.TestProxy proxy;
		private XmppClient asker;
		private XmppClient sender;
		private HttpServer webServer;
		private HttpxServer httpxServer;
		private HttpxClient httpxClient;
		private Predicate<string> intercept = null;
		private long nrBytesWritten = 0;
		private int nrPages = 0;

		[TestInitialize]
		public void TestInitialize()
		{
			this.askerTransport = new();
			this.senderTransport = new();
			this.proxy = new HttpxContentTests.TestProxy();

			this.asker = HttpxContentTests.Connect(this.askerTransport, this.senderTransport, Asker, (_) => false);
			this.sender = HttpxContentTests.Connect(this.senderTransport, this.askerTransport, Sender, (Xml) =>
				HttpxContentTests.Activate(this.proxy, this.senderTransport, Xml) || (this.intercept?.Invoke(Xml) ?? false));

			this.webServer = new HttpServer([], [], null);
			this.webServer.Register("/big", this.Big, true, true, false);
			this.webServer.Register("/small", (Request, Response) => Write(Response, "Small."), true, true, false);

			this.httpxServer = new HttpxServer(this.sender, this.webServer, 4096);
			this.httpxClient = new HttpxClient(this.asker, 4096);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.go.TrySetResult(true);

			this.httpxClient.Dispose();
			this.httpxServer.Dispose();

			await this.webServer.DisposeAsync();
			await this.asker.DisposeAsync();
			await this.sender.DisposeAsync();

			this.proxy.Dispose();
		}

		/// <summary>
		/// The recipient does not receive anything for a while. The resource has to wait, and other requests are processed meanwhile.
		/// </summary>
		/// <param name="Transport">How contents is sent.</param>
		[TestMethod]
		[DataRow(Messages)]
		[DataRow(InBand)]
		[DataRow(Socks5)]
		public async Task Test_01_RecipientStops(string Transport)
		{
			const int Size = 30000000;

			this.Use(Transport);

			Download Download = await this.Get("/big/" + Size, true);

			await Download.Begun.Task.WaitAsync(timeout);
			await this.StopReceiving();

			long NrBytes = await this.WaitPaused();

			Assert.IsTrue(NrBytes < 10000000, NrBytes + " bytes have been written.");
			Assert.IsFalse(this.pageResult.Task.IsCompleted);

			TaskCompletionSource<bool> Other = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.webServer.Register("/other", (_, Response) =>
			{
				Other.TrySetResult(true);
				return Write(Response, "Other.");
			}, true, true, false);

			Download Download2 = await this.Get("/other", false);

			Assert.IsTrue(await Other.Task.WaitAsync(TimeSpan.FromSeconds(3)));

			this.go.TrySetResult(true);

			await Download.AssertReceived(Size);
			await Download2.AssertReceived(-1);
			Assert.IsNull(await this.pageResult.Task.WaitAsync(timeout));
		}

		/// <summary>
		/// The transfer cannot continue. The resource is told, and does not have to return the rest.
		/// </summary>
		/// <param name="Transport">How contents is sent.</param>
		/// <param name="Reason">Why the transfer cannot continue.</param>
		[TestMethod]
		[DataRow(Messages, "Recipient cancels")]
		[DataRow(Messages, "Recipient is gone")]
		[DataRow(Messages, "Recipient is silent")]
		[DataRow(Messages, "Server is disposed")]
		[DataRow(InBand, "Recipient cancels")]
		[DataRow(InBand, "Recipient closes the stream")]
		[DataRow(InBand, "Recipient is gone")]
		[DataRow(InBand, "Recipient is silent")]
		[DataRow(InBand, "Server is disposed")]
		[DataRow(Socks5, "Recipient cancels")]
		[DataRow(Socks5, "Recipient closes the stream")]
		[DataRow(Socks5, "Recipient is silent")]
		[DataRow(Socks5, "Server is disposed")]
		public async Task Test_02_TransferInterrupted(string Transport, string Reason)
		{
			this.Use(Transport);

			if (Reason == "Recipient is silent")
				this.httpxServer.RecipientTimeoutMs = 500;

			if (Transport == Socks5 && Reason == "Recipient closes the stream")
				this.proxy.MaxBytes = 3000000;

			// Blocks received, but not acknowledged, are only sent again after 15 seconds.
			bool Stop = Reason != "Recipient is gone" && this.proxy.MaxBytes == int.MaxValue;
			Download Download = await this.Get("/big/30000000", Stop);
			string StreamId = await Download.Begun.Task.WaitAsync(timeout);

			switch (Reason)
			{
				case "Recipient cancels":
					await this.StopReceiving();
					await this.httpxClient.CancelTransfer(Sender, StreamId);
					break;

				case "Recipient closes the stream":
					if (Transport == InBand)
						await this.asker.SendIqSet(Sender, "<close xmlns='" + IbbClient.Namespace + "' sid='" + StreamId + "'/>", Ignore, null);
					break;

				case "Recipient is gone":
					this.intercept = (Xml) =>
					{
						if (Xml.StartsWith("<iq "))
							this.ReplyWithError(Xml, "item-not-found");

						return true;
					};
					break;

				case "Recipient is silent":
					await this.StopReceiving();
					break;

				case "Server is disposed":
					await this.StopReceiving();
					this.httpxServer.Dispose();
					break;
			}

			Assert.IsInstanceOfType<IOException>(await this.pageResult.Task.WaitAsync(timeout));
			Assert.IsTrue(Interlocked.Read(ref this.nrBytesWritten) < 10000000);
		}

		/// <summary>
		/// Pings are used to see if messages are received. All contents is also sent to a recipient that does not support them.
		/// </summary>
		[TestMethod]
		public async Task Test_03_PingsNotSupported()
		{
			int NrPings = 0;

			this.intercept = (Xml) =>
			{
				if (!Xml.Contains("<ping "))
					return false;

				Interlocked.Increment(ref NrPings);
				this.ReplyWithError(Xml, "service-unavailable");

				return true;
			};

			Download Download = await this.Get("/big/3000000", false);

			await Download.AssertReceived(3000000);
			Assert.IsTrue(NrPings > 0);
		}

		/// <summary>
		/// A client sends many requests, and does not receive the responses. Some are processed, others have to wait, and the rest is refused.
		/// </summary>
		[TestMethod]
		public async Task Test_04_ManyRequests()
		{
			const int NrProcessed = 100;
			const int NrWaiting = 1000;

			List<Download> Downloads = [];

			this.Use(InBand);
			await this.StopReceiving();

			for (int i = 0; i < NrProcessed + NrWaiting + 1; i++)
				Downloads.Add(await this.Get("/big/10000", false));

			await this.WaitPaused();
			Assert.AreEqual(NrProcessed, this.nrPages);

			this.go.TrySetResult(true);

			for (int i = 0; i < NrProcessed + NrWaiting; i++)
				await Downloads[i].AssertReceived(10000);

			await Downloads.Last().Done.Task.WaitAsync(timeout);
			Assert.AreEqual(429, Downloads.Last().StatusCode);
			Assert.AreEqual(NrProcessed + NrWaiting, this.nrPages);
		}

		/// <summary>
		/// The number of requests processed at the same time is limited, per sender and in total. Every sender can have one processed.
		/// </summary>
		[TestMethod]
		public async Task Test_05_RequestLimiter()
		{
			RequestLimiter Limiter = new();
			List<Task> Waiting = [];
			Task Turn;

			for (int i = 0; i < 1000; i++)
			{
				Assert.IsTrue(Limiter.TryEnter("sender" + i / 100, 0, out Turn));
				Assert.IsNull(Turn);
			}

			Assert.IsTrue(Limiter.TryEnter("other", 0, out Turn));
			Assert.IsNull(Turn);

			for (int i = 0; i < 1000; i++)
			{
				Assert.IsTrue(Limiter.TryEnter("SENDER0", 0, out Turn));
				Assert.IsNotNull(Turn);
				Waiting.Add(Turn);
			}

			Assert.IsFalse(Limiter.TryEnter("sender0", 0, out _));

			for (int i = 0; i < 100; i++)
				Limiter.Leave("sender1");			// Others can use the room it leaves, but not a sender that has reached its own limit.

			Assert.IsTrue(Limiter.TryEnter("other", 0, out Turn));
			Assert.IsNull(Turn);
			Assert.IsFalse(Waiting[0].IsCompleted);

			for (int i = 0; i < 1000; i++)
			{
				Assert.IsFalse(Waiting[i].IsCompleted);
				Limiter.Leave("sender0");
				await Waiting[i].WaitAsync(timeout);		// In the order they were received.
			}

			for (int i = 0; i < 100; i++)
				Limiter.Leave("sender0");
		}

		/// <summary>
		/// Contents of requests that have to wait is kept. Its size is limited per sender.
		/// </summary>
		[TestMethod]
		public void Test_06_RequestLimiter_Contents()
		{
			RequestLimiter Limiter = new();
			int NrWaiting = 0;

			for (int i = 0; i < 100; i++)
				Assert.IsTrue(Limiter.TryEnter("sender", 10000000, out _));

			while (Limiter.TryEnter("sender", 10000000, out _))
				NrWaiting++;

			Assert.AreEqual(3, NrWaiting);

			for (int i = 0; i < 100 + NrWaiting; i++)
				Limiter.Leave("sender");

			Assert.IsTrue(Limiter.TryEnter("sender", 10000000, out Task Turn));
			Assert.IsNull(Turn);
		}

		/// <summary>
		/// A client sends the same request again, before it has received the response. It is only processed once.
		/// </summary>
		/// <param name="Post">If contents is posted to the client.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_07_RepeatedRequest(bool Post)
		{
			using PostServer PostServer = new();
			string Xml = "<iq type='set' id='1' from='" + Asker + "' to='" + Sender + "'>" + RequestXml("/big/1000000", Post ? PostServer.Url + "1" : null) + "</iq>";

			await this.StopReceiving();

			for (int i = 0; i < 3; i++)
				Assert.IsTrue(await this.senderTransport.Receive(Xml).WaitAsync(TimeSpan.FromSeconds(3)));

			await this.WaitPaused();
			Assert.AreEqual(1, this.nrPages);
		}

		/// <summary>
		/// Contents is posted to an address that does not answer. The sender can process other stanzas and requests meanwhile.
		/// </summary>
		[TestMethod]
		public async Task Test_08_PostNotAnswered()
		{
			using PostServer PostServer = new();
			Task<string> Digest = this.RequestPost("/big/100000", PostServer.Url + "1");

			await PostServer.Connected.Task.WaitAsync(timeout);

			Assert.IsTrue((await this.asker.IqGetAsync(Sender, "<ping xmlns='urn:xmpp:ping'/>").WaitAsync(TimeSpan.FromSeconds(3))) is not null);
			await (await this.Get("/small", false)).AssertReceived(-1);
			Assert.IsFalse(Digest.IsCompleted);

			PostServer.Go.TrySetResult(true);

			Assert.AreEqual(ExpectedDigest(100000), await Digest.WaitAsync(timeout));
			Assert.AreEqual(ExpectedDigest(100000), PostServer.Digests["/1"]);
		}

		/// <summary>
		/// Contents posted to the client is stored first. The size of what is stored is limited: 25 MB per client, apart from the response
		/// whose turn it is, which is always stored completely.
		/// </summary>
		[TestMethod]
		public async Task Test_09_PostLimited()
		{
			const int Size = 10000000;
			const int NrRequests = 8;

			using PostServer PostServer = new();
			List<Task<string>> Digests = [];

			for (int i = 0; i < NrRequests; i++)
				Digests.Add(this.RequestPost("/big/" + Size, PostServer.Url + i));

			long NrBytes = await this.WaitPaused();
			Assert.IsTrue(NrBytes < 40000000, NrBytes + " bytes have been written.");
			Assert.AreEqual(NrRequests, this.nrPages);

			PostServer.Go.TrySetResult(true);

			for (int i = 0; i < NrRequests; i++)
			{
				Assert.AreEqual(ExpectedDigest(Size), await Digests[i].WaitAsync(timeout));
				Assert.AreEqual(ExpectedDigest(Size), PostServer.Digests["/" + i]);
			}
		}

		/// <summary>
		/// Clients take turns, when there is no room for more contents to be posted. The one whose turn it is can store everything. What others
		/// store does not stop it.
		/// </summary>
		[TestMethod]
		public async Task Test_10_PostTurns()
		{
			const int MB = 1048576;
			byte[] Data = new byte[MB];
			List<PostBackContent> Contents = [];
			List<Task> Writing = [];

			async Task Write(PostBackContent Content, int NrMegaBytes)
			{
				for (int i = 0; i < NrMegaBytes; i++)
					await Content.Write(Data, 0, MB);
			}

			try
			{
				for (int i = 0; i < 6; i++)
					Contents.Add(new PostBackContent("client" + i, false));

				await Write(Contents[1], 24).WaitAsync(timeout);	// Four clients fill what can be stored.
				await Write(Contents[2], 25).WaitAsync(timeout);
				await Write(Contents[3], 25).WaitAsync(timeout);
				await Write(Contents[4], 25).WaitAsync(timeout);

				Writing.Add(Write(Contents[5], 5));					// 1 MB is left.
				Assert.IsTrue(await IsWaiting(Writing[0]));
				Assert.AreEqual(MB, Contents[5].Stream.Length);

				await Write(Contents[0], 30).WaitAsync(timeout);		// The first client can store everything.

				PostBackContent Content2 = new("CLIENT0", false);		// But only one response at a time.
				Contents.Add(Content2);
				Writing.Add(Write(Content2, 1));
				Assert.IsTrue(await IsWaiting(Writing[1]));

				Writing.Add(Write(Contents[1], 10));					// It is not yet the turn of the second client.
				Assert.IsTrue(await IsWaiting(Writing[2]));

				Contents[0].Dispose();									// Now it is.
				await Writing[2].WaitAsync(timeout);
				Assert.AreEqual(34 * MB, Contents[1].Stream.Length);

				for (int i = 1; i < 5; i++)
					Contents[i].Dispose();

				await Task.WhenAll(Writing).WaitAsync(timeout);
				Assert.AreEqual(5 * MB, Contents[5].Stream.Length);

				await Assert.ThrowsAsync<IOException>(() => Write(Contents[0], 1));
			}
			finally
			{
				foreach (PostBackContent Content in Contents)
					Content.Dispose();
			}
		}

		private static async Task<bool> IsWaiting(Task Task) => await Task.WhenAny(Task, Task.Delay(300)) != Task;

		/// <summary>
		/// A resource flushes contents, before all of it has been written. The client gets all of it.
		/// </summary>
		/// <param name="Size">Size of contents.</param>
		/// <param name="Post">If contents is posted to the client.</param>
		[TestMethod]
		[DataRow(1000, false)]
		[DataRow(20000, false)]
		[DataRow(20000, true)]
		public async Task Test_11_Flushed(int Size, bool Post)
		{
			this.webServer.Register("/flush", async (Request, Response) =>
			{
				Response.ContentType = "application/octet-stream";
				Response.ContentLength = Size;

				await Response.Write(true, block, 0, Size / 2);
				await Response.Flush(false);
				await Response.Write(true, block, Size / 2, Size - Size / 2);
			}, true, true, false);

			if (Post)
			{
				using PostServer PostServer = new();
				PostServer.Go.TrySetResult(true);

				Assert.AreEqual(ExpectedDigest(Size), await this.RequestPost("/flush", PostServer.Url + "1").WaitAsync(timeout));
				Assert.AreEqual(ExpectedDigest(Size), PostServer.Digests["/1"]);
			}
			else
				await (await this.Get("/flush", false)).AssertReceived(Size);
		}

		/// <summary>
		/// Sequence numbers of in-band streams start again at zero, after 65535.
		/// </summary>
		[TestMethod]
		public async Task Test_12_SequenceNumbers()
		{
			const int NrBlocks = 66000;

			using IbbClient Output = new(this.sender, 4);
			using IbbClient Input = new(this.asker, 4);
			TaskCompletionSource<CloseReason> Closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
			int NrReceived = 0;

			Input.OnOpen += (_, e) =>
			{
				e.AcceptStream((_, e2) =>
				{
					if (BitConverter.ToInt32(e2.Data, 0) == NrReceived)
						NrReceived++;

					return Task.CompletedTask;
				}, (_, e2) =>
				{
					Closed.TrySetResult(e2.Reason);
					return Task.CompletedTask;
				}, null);

				return Task.CompletedTask;
			};

			using InBandBytestreams.OutgoingStream Stream = await Output.OpenStream(Asker, 4, "wrap", null);

			for (int i = 0; i < NrBlocks; i++)
				await Stream.Write(BitConverter.GetBytes(i));

			await Stream.Close();

			Assert.IsTrue(await Stream.WaitClosed().WaitAsync(timeout));
			Assert.AreEqual(CloseReason.Done, await Closed.Task.WaitAsync(timeout));
			Assert.AreEqual(NrBlocks, NrReceived);
		}

		/// <summary>
		/// The blocks of an in-band stream are processed in order. The recipient can process other stanzas, also if the blocks take a long time
		/// to process. If a block is missing, the stream is closed.
		/// </summary>
		[TestMethod]
		public async Task Test_13_IncomingBlocks()
		{
			using IbbClient Input = new(this.asker, 4096);
			TaskCompletionSource<CloseReason> Closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
			List<int> Received = [];
			List<Task<XmlElement>> Results = [];

			Input.OnOpen += (_, e) =>
			{
				e.AcceptStream(async (_, e2) =>
				{
					await this.go.Task;
					Received.Add(e2.Data[0]);
				}, (_, e2) =>
				{
					Closed.TrySetResult(e2.Reason);
					return Task.CompletedTask;
				}, null);

				return Task.CompletedTask;
			};

			await this.sender.IqSetAsync(Asker, "<open xmlns='" + IbbClient.Namespace + "' block-size='4096' sid='in' stanza='iq'/>").WaitAsync(timeout);

			foreach (int Nr in new int[] { 0, 1, 2, 3, 5 })
			{
				Results.Add(this.sender.IqSetAsync(Asker, "<data xmlns='" + IbbClient.Namespace + "' sid='in' seq='" + Nr + "'>" +
					Convert.ToBase64String([(byte)Nr]) + "</data>"));
			}

			await this.sender.IqGetAsync(Asker, "<ping xmlns='urn:xmpp:ping'/>").WaitAsync(TimeSpan.FromSeconds(3));
			Assert.IsTrue(Results.All((Result) => !Result.IsCompleted));

			this.go.TrySetResult(true);

			for (int i = 0; i < 4; i++)
				await Results[i].WaitAsync(timeout);

			await Assert.ThrowsAsync<StanzaErrors.ItemNotFoundException>(() => Results[4].WaitAsync(timeout));
			Assert.AreEqual(CloseReason.Aborted, await Closed.Task.WaitAsync(timeout));
			CollectionAssert.AreEqual(new int[] { 0, 1, 2, 3 }, Received);
		}

		/// <summary>
		/// The response announces a stream. The request to open it can arrive before the recipient has processed the response. Older recipients
		/// refuse it then. They are asked again, for a while.
		/// </summary>
		/// <param name="Transport">How contents is sent.</param>
		/// <param name="NrRefused">Number of times the recipient refuses the stream.</param>
		[TestMethod]
		[DataRow(InBand, 3)]
		[DataRow(InBand, int.MaxValue)]
		[DataRow(Socks5, 3)]
		[DataRow(Socks5, int.MaxValue)]
		public async Task Test_14_StreamRefused(string Transport, int NrRefused)
		{
			int NrRequests = 0;

			this.Use(Transport);
			this.intercept = (Xml) =>
			{
				if (!Xml.Contains("<open ") && !Xml.Contains("<streamhost ") || Interlocked.Increment(ref NrRequests) > NrRefused)
					return false;

				this.ReplyWithError(Xml, "not-acceptable");
				return true;
			};

			Download Download = await this.Get("/big/3000000", false);

			if (NrRefused == int.MaxValue)
			{
				Assert.IsInstanceOfType<IOException>(await this.pageResult.Task.WaitAsync(timeout));
				Assert.IsTrue(NrRequests < 20);
			}
			else
			{
				await Download.AssertReceived(3000000);
				Assert.AreEqual(NrRefused + 1, NrRequests);
			}
		}

		/// <summary>
		/// Contents is encrypted end-to-end. All of it is received, and only a small part of it is stored, if the recipient stops.
		/// </summary>
		/// <param name="Transport">How contents is sent.</param>
		[TestMethod]
		[DataRow(Messages)]
		[DataRow(InBand)]
		[DataRow(Socks5)]
		[DataRow(Posted)]
		public async Task Test_15_Encrypted(string Transport)
		{
			string DataFolder = Path.Combine("Data", "HttpxSlowRecipientTests");
			FilesProvider Provider = await FilesProvider.CreateAsync(DataFolder, "Default", 8192, 1000, 8192, Encoding.UTF8, 10000, false);
			Database.Register(Provider, false);		// Encrypted stanzas are counted.

			using EndpointSecurity AskerKeys = new(this.asker, 128, new Curve25519Endpoint());
			using EndpointSecurity SenderKeys = new(this.sender, 128, new Curve25519Endpoint());
			HttpServer PostServer = null;
			bool SentInClear = false;
			int Size = 30000000;

			ExchangeKeys(AskerKeys, SenderKeys, Sender);
			ExchangeKeys(SenderKeys, AskerKeys, Asker);

			this.httpxClient.E2e = AskerKeys;
			this.Use(Transport);

			this.intercept = (Xml) =>
			{
				SentInClear |= Xml.Contains("<resp ") || Xml.Contains("<chunk ") || Xml.Contains("<data ");
				return false;
			};

			try
			{
				if (Transport == Posted)
				{
					PostBack PostBack = new();

					PostServer = new HttpServer(8083);
					PostServer.Register(PostBack);
					this.httpxClient.PostResource = PostBack;

					Size = 3000000;
				}

				Download Small = await this.Get("/small", false);
				await Small.AssertReceived(-1);

				Download Download = await this.Get("/big/" + Size, Transport != Posted);

				if (Transport != Posted)
				{
					await Download.Begun.Task.WaitAsync(timeout);
					await this.StopReceiving();

					long NrBytes = await this.WaitPaused();
					Assert.IsTrue(NrBytes < 10000000, NrBytes + " bytes have been written.");

					this.go.TrySetResult(true);
				}

				await Download.AssertReceived(Size);
				Assert.IsNull(await this.pageResult.Task.WaitAsync(timeout));
				Assert.IsFalse(SentInClear);
			}
			finally
			{
				if (PostServer is not null)
					await PostServer.DisposeAsync();

				Database.Register(new NullDatabaseProvider(), false);
				await Provider.DisposeAsync();
				Directory.Delete(DataFolder, true);
			}
		}

		private static void ExchangeKeys(EndpointSecurity To, EndpointSecurity From, string FromJid)
		{
			StringBuilder Xml = new();
			XmlDocument Doc = new();

			From.AppendE2eInfo(Xml);
			Doc.LoadXml(Xml.ToString());

			Assert.IsTrue(To.AddPeerPkiInfo(FromJid, Doc.DocumentElement));
		}

		/// <summary>
		/// A browser downloads contents through a proxy, which gets it over XMPP. When the browser stops receiving, the resource has to wait,
		/// and the proxy can process other stanzas. If the browser leaves, the resource is told.
		/// </summary>
		/// <param name="Transport">How contents is sent over XMPP.</param>
		/// <param name="Version">Version of HTTP the browser uses.</param>
		/// <param name="Leaves">If the browser leaves.</param>
		[TestMethod]
		[DataRow(InBand, "1.1", false)]
		[DataRow(InBand, "1.1", true)]
		[DataRow(InBand, "2.0", false)]
		[DataRow(InBand, "2.0", true)]
		[DataRow(Socks5, "1.1", false)]
		[DataRow(Socks5, "1.1", true)]
		[DataRow(Socks5, "2.0", false)]
		[DataRow(Socks5, "2.0", true)]
		public async Task Test_16_ThroughProxy(string Transport, string Version, bool Leaves)
		{
			const int Size = 30000000;

			await this.askerTransport.Receive("<iq type='set' id='1' to='" + Asker + "'><query xmlns='jabber:iq:roster'>" +
				"<item jid='sender@example.org' subscription='both'/></query></iq>");
			await this.askerTransport.Receive("<presence from='" + Sender + "' to='" + Asker + "'/>");

			HttpxProxy HttpxProxy = new("/HttpxProxy", this.asker, 4096);
			HttpServer ProxyServer = new(8083);

			ProxyServer.Register(HttpxProxy);

			this.httpxClient.Dispose();
			this.httpxClient = HttpxProxy.DefaultHttpxClient;
			this.Use(Transport);

			try
			{
				using HttpClient Browser = new();
				using HttpRequestMessage Request = new(HttpMethod.Get, "http://localhost:8083/HttpxProxy/httpx://sender@example.org/big/" + Size)
				{
					Version = System.Version.Parse(Version),
					VersionPolicy = HttpVersionPolicy.RequestVersionExact
				};
				using HttpResponseMessage Response = await Browser.SendAsync(Request, HttpCompletionOption.ResponseHeadersRead).WaitAsync(timeout);

				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);

				long NrBytes = await this.WaitPaused();

				Assert.IsTrue(NrBytes < 20000000, NrBytes + " bytes have been written.");
				Assert.IsFalse(this.pageResult.Task.IsCompleted);

				await this.sender.IqGetAsync(Asker, "<ping xmlns='urn:xmpp:ping'/>").WaitAsync(TimeSpan.FromSeconds(3));

				if (Leaves)
				{
					Response.Dispose();

					Assert.IsInstanceOfType<IOException>(await this.pageResult.Task.WaitAsync(timeout));
					Assert.IsTrue(Interlocked.Read(ref this.nrBytesWritten) < 20000000);
				}
				else
				{
					byte[] Contents = await Response.Content.ReadAsByteArrayAsync().WaitAsync(timeout);

					Assert.AreEqual(ExpectedDigest(Size), Convert.ToBase64String(SHA256.HashData(Contents)));
					Assert.IsNull(await this.pageResult.Task.WaitAsync(timeout));
				}
			}
			finally
			{
				await ProxyServer.DisposeAsync();
			}
		}

		/// <summary>
		/// Contents that will be encrypted, before it is posted, needs room for two copies, until it has been encrypted.
		/// </summary>
		[TestMethod]
		public async Task Test_17_PostEncrypted()
		{
			const int MB = 1048576;
			byte[] Data = new byte[13 * MB];

			using PostBackContent First = new("client0", false);
			using PostBackContent Encrypted = new("client1", true);
			using PostBackContent NotEncrypted = new("client1", false);

			Task Writing = Encrypted.Write(Data, 0, Data.Length);

			Assert.IsTrue(await IsWaiting(Writing));						// 25 MB per client, unless it is its turn.
			Assert.AreEqual(25 * MB / 2, Encrypted.Stream.Length);

			First.Dispose();
			await Writing.WaitAsync(timeout);
			Assert.AreEqual(13 * MB, Encrypted.Stream.Length);

			Writing = NotEncrypted.Write(Data, 0, Data.Length);

			Assert.IsTrue(await IsWaiting(Writing));
			Assert.AreEqual(0, NotEncrypted.Stream.Length);

			TemporaryStream Copy = new();
			Encrypted.SetEncrypted(Copy);
			Assert.AreSame(Copy, Encrypted.Stream);
			Assert.IsTrue(await IsWaiting(Writing));
			Assert.AreEqual(12 * MB, NotEncrypted.Stream.Length);

			Encrypted.Dispose();
			await Writing.WaitAsync(timeout);
			Assert.AreEqual(13 * MB, NotEncrypted.Stream.Length);
		}

		/// <summary>
		/// The resource whose turn it is never completes its response. Others do not have to wait forever.
		/// </summary>
		[TestMethod]
		public async Task Test_18_PostAbandoned()
		{
			byte[] Data = new byte[30000000];
			int MaxSilenceMs = PostBackContent.MaxSilenceMs;

			PostBackContent.MaxSilenceMs = 500;
			try
			{
				using PostBackContent Abandoned = new("client0", false);
				using PostBackContent Waiting = new("client1", false);

				await Abandoned.Write(Data, 0, 1000);
				await Waiting.Write(Data, 0, Data.Length).WaitAsync(timeout);

				await Assert.ThrowsAsync<IOException>(() => Abandoned.Write(Data, 0, 1000));
			}
			finally
			{
				PostBackContent.MaxSilenceMs = MaxSilenceMs;
			}
		}

		/// <summary>
		/// Contents has to wait for a long time, since another client stores contents. It can still be stored, when its turn comes.
		/// </summary>
		[TestMethod]
		public async Task Test_19_PostLongWait()
		{
			byte[] Data = new byte[30000000];
			int MaxSilenceMs = PostBackContent.MaxSilenceMs;

			PostBackContent.MaxSilenceMs = 1000;
			try
			{
				using PostBackContent First = new("client0", false);
				using PostBackContent Waiting = new("client1", false);
				Task Writing = Waiting.Write(Data, 0, Data.Length);

				for (int i = 0; i < 20; i++)
				{
					await First.Write(Data, 0, 1000);
					await Task.Delay(100);
				}

				Assert.IsFalse(Writing.IsCompleted);

				First.Dispose();
				await Writing.WaitAsync(timeout);
			}
			finally
			{
				PostBackContent.MaxSilenceMs = MaxSilenceMs;
			}
		}

		/// <summary>
		/// A resource fails, when it has returned a part of its contents. The client gets an error, and what has been stored is released.
		/// </summary>
		[TestMethod]
		public async Task Test_20_PostInterrupted()
		{
			this.webServer.Register("/fails", async (Request, Response) =>
			{
				Response.ContentType = "application/octet-stream";
				Response.ContentLength = 100000;

				await Response.Write(true, block);
				throw new Exception("Failed.");
			}, true, true, false);

			using PostServer PostServer = new();

			Assert.AreEqual("Response interrupted.", await this.RequestPost("/fails", PostServer.Url + "1").WaitAsync(timeout));
			Assert.IsFalse(PostServer.Connected.Task.IsCompleted);

			byte[] Data = new byte[30000000];
			using PostBackContent Other = new("other", false);

			await Other.Write(Data, 0, Data.Length).WaitAsync(timeout);		// More than there is room for, unless it is its turn.
		}

		/// <summary>
		/// Error pages can be large as well. The sender must process other stanzas, while it waits for the recipient to receive them.
		/// </summary>
		[TestMethod]
		public async Task Test_21_LargeErrorPage()
		{
			byte[] Contents = new byte[1000000];

			for (int i = 0; i < Contents.Length; i++)
				Contents[i] = block[i % block.Length];

			this.webServer.Register("/missing", (_, _) => throw new NotFoundException(Contents, "application/octet-stream"), true, true, false);

			Download Download = await this.Get("/missing", false);

			await Download.AssertReceived(Contents.Length, 404);
		}

		/// <summary>
		/// Requests can be received on additional clients, for instance from peers. The recipient might not be able to receive a stream opened by
		/// the main client. Contents is returned on the client the request was received on.
		/// </summary>
		[TestMethod]
		public async Task Test_22_AdditionalClient()
		{
			const int Size = 1000000;
			const string Asker2 = "asker2@example.org/a";
			const string Sender2 = "sender2@example.org/s";

			this.Use(InBand);

			NestingTests.TestTransport AskerTransport = new();
			NestingTests.TestTransport SenderTransport = new();
			XmppClient AskerClient = HttpxContentTests.Connect(AskerTransport, SenderTransport, Asker2, (_) => false);
			XmppClient SenderClient = HttpxContentTests.Connect(SenderTransport, AskerTransport, Sender2, (_) => false);
			HttpxClient Client = new(AskerClient, 4096)
			{
				IbbClient = new IbbClient(AskerClient, 4096)
			};

			this.httpxServer.RegisterHandlers(SenderClient);

			try
			{
				Download Download = await Get(Client, Sender2, "/big/" + Size, null);

				await Download.AssertReceived(Size);
			}
			finally
			{
				this.httpxServer.UnregisterHandlers(SenderClient);
				Client.Dispose();

				await AskerClient.DisposeAsync();
				await SenderClient.DisposeAsync();
			}
		}

		/// <summary>
		/// Selects how contents is sent.
		/// </summary>
		private void Use(string Transport)
		{
			if (Transport == InBand)
			{
				this.httpxServer.IbbClient = new IbbClient(this.sender, 4096);
				this.httpxClient.IbbClient = new IbbClient(this.asker, 4096);
			}

			if (Transport == Socks5)
			{
				this.httpxServer.Socks5Proxy = new Socks5Proxy(this.sender);
				this.httpxClient.Socks5Proxy = new Socks5Proxy(this.asker);

				this.httpxServer.Socks5Proxy.Use("127.0.0.1", this.proxy.Port, ProxyAddress);
				this.httpxClient.Socks5Proxy.Use("127.0.0.1", this.proxy.Port, ProxyAddress);
			}
		}

		/// <summary>
		/// The client asking for contents does not process any more stanzas, until <see cref="go"/> is set.
		/// </summary>
		private async Task StopReceiving()
		{
			TaskCompletionSource<bool> Stopped = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.asker.RegisterIqGetHandler("stop", "test", async (_, e) =>
			{
				Stopped.TrySetResult(true);
				await this.go.Task;
				await e.IqResult(string.Empty);
			}, false);

			await this.sender.SendIqGet(Asker, "<stop xmlns='test'/>", Ignore, null);
			await Stopped.Task.WaitAsync(timeout);
		}

		private static Task Ignore(object Sender, IqResultEventArgs e) => Task.CompletedTask;

		/// <summary>
		/// Waits until no more contents is written. Either all has been written, or the resources wait.
		/// </summary>
		/// <returns>Number of bytes written.</returns>
		private async Task<long> WaitPaused()
		{
			long NrBytes = -1;
			long Last;

			do
			{
				Last = NrBytes;
				await Task.Delay(400);
				NrBytes = Interlocked.Read(ref this.nrBytesWritten);
			}
			while (NrBytes != Last);

			return NrBytes;
		}

		/// <summary>
		/// Replies to a request sent by the gateway, instead of the client.
		/// </summary>
		private void ReplyWithError(string Xml, string Error)
		{
			string Id = Regex.Match(Xml, "<iq[^>]* id='(?'Id'[^']*)'").Groups["Id"].Value;

			Task.Run(() => this.senderTransport.Receive("<iq type='error' id='" + Id + "' from='" + Asker + "' to='" + Sender +
				"'><error type='cancel'><" + Error + " xmlns='urn:ietf:params:xml:ns:xmpp-stanzas'/></error></iq>"));
		}

		private static async Task Write(HttpResponse Response, string Text)
		{
			Response.ContentType = "text/plain";
			await Response.Write(Text);
		}

		/// <summary>
		/// Returns contents of a given size.
		/// </summary>
		private async Task Big(HttpRequest Request, HttpResponse Response)
		{
			int Size = int.Parse(Request.SubPath[1..]);

			Interlocked.Increment(ref this.nrPages);

			try
			{
				Response.ContentType = "application/octet-stream";
				Response.ContentLength = Size;

				for (int Pos = 0; Pos < Size; Pos += block.Length)
				{
					int NrBytes = Math.Min(block.Length, Size - Pos);

					await Response.Write(true, block, 0, NrBytes);
					Interlocked.Add(ref this.nrBytesWritten, NrBytes);
				}

				await Response.SendResponse();
				this.pageResult.TrySetResult(null);
			}
			catch (Exception ex)
			{
				this.pageResult.TrySetResult(ex);
				throw;
			}
		}

		private static byte[] CreateBlock()
		{
			byte[] Result = new byte[50021];
			new Random(1).NextBytes(Result);
			return Result;
		}

		private static string ExpectedDigest(int Size)
		{
			using IncrementalHash Hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

			for (int Pos = 0; Pos < Size; Pos += block.Length)
				Hash.AppendData(block, 0, Math.Min(block.Length, Size - Pos));

			return Convert.ToBase64String(Hash.GetHashAndReset());
		}

		private class Download
		{
			public TaskCompletionSource<string> Begun { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
			public TaskCompletionSource<bool> Done { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
			public int StatusCode { get; set; }

			private long nrBytes = 0;
			private bool correct = true;

			public void Received(byte[] Data)
			{
				foreach (byte b in Data)
				{
					if (b != block[this.nrBytes++ % block.Length])
						this.correct = false;
				}
			}

			/// <summary>
			/// Asserts that all contents has been received.
			/// </summary>
			/// <param name="Size">Size of contents, or negative, if it is not checked.</param>
			/// <param name="StatusCode">Expected status code.</param>
			public async Task AssertReceived(int Size, int StatusCode = 200)
			{
				Assert.IsTrue(await this.Done.Task.WaitAsync(timeout), "Not complete.");
				Assert.AreEqual(StatusCode, this.StatusCode);

				if (Size >= 0)
				{
					Assert.AreEqual(Size, this.nrBytes);
					Assert.IsTrue(this.correct);
				}
			}
		}

		/// <summary>
		/// Requests contents.
		/// </summary>
		/// <param name="Resource">Resource</param>
		/// <param name="Stop">If contents is not processed, until <see cref="go"/> is set.</param>
		private Task<Download> Get(string Resource, bool Stop) => Get(this.httpxClient, Sender, Resource, Stop ? this.go.Task : null);

		private static async Task<Download> Get(HttpxClient Client, string To, string Resource, Task Go)
		{
			Download Result = new();

			await Client.GET(To, Resource, (_, e) =>
			{
				Result.StatusCode = e.StatusCode;

				if (e.Data is not null)
					Result.Received(e.Data);

				if (!e.HasData || e.Data is not null)
					Result.Done.TrySetResult(true);

				return Task.CompletedTask;
			}, async (_, e) =>
			{
				Result.Begun.TrySetResult(e.StreamId);

				if (Go is not null)
					await Go;

				if (e.Data is not null)
					Result.Received(e.Data);

				if (e.Last)
					Result.Done.TrySetResult(e.Ok);
			}, null);

			return Result;
		}

		private static string RequestXml(string Resource, string PostUrl)
		{
			return "<req xmlns='" + HttpxClient.Namespace + "' method='GET' resource='" + Resource + "' version='1.1' maxChunkSize='4096'" +
				(PostUrl is null ? string.Empty : " post='" + PostUrl + "'") + " sipub='false' ibb='false' s5='false' jingle='false'><headers xmlns='" +
				HttpxClient.NamespaceHeaders + "'/></req>";
		}

		/// <summary>
		/// Requests contents that is to be posted.
		/// </summary>
		/// <returns>Digest of contents, according to the response.</returns>
		private async Task<string> RequestPost(string Resource, string PostUrl)
		{
			TaskCompletionSource<string> Result = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.asker.SendIqSet(Sender, RequestXml(Resource, PostUrl), (_, e) =>
			{
				Result.TrySetResult(e.Ok ? e.FirstElement["data"]?["sha256"]?.InnerText : e.ErrorText);
				return Task.CompletedTask;
			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Web server contents is posted to. It does not read it, until it is told to.
		/// </summary>
		private sealed class PostServer : IDisposable
		{
			private readonly TcpListener listener = new(IPAddress.Loopback, 0);

			public PostServer()
			{
				this.listener.Start();
				Task.Run(this.Accept);
			}

			public string Url => "http://127.0.0.1:" + ((IPEndPoint)this.listener.LocalEndpoint).Port + "/";
			public TaskCompletionSource<bool> Connected { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
			public TaskCompletionSource<bool> Go { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
			public ConcurrentDictionary<string, string> Digests { get; } = [];

			public void Dispose()
			{
				this.Go.TrySetResult(true);
				this.listener.Dispose();
			}

			private async Task Accept()
			{
				try
				{
					while (true)
					{
						TcpClient Client = await this.listener.AcceptTcpClientAsync();

						this.Connected.TrySetResult(true);
						_ = Task.Run(() => this.Receive(Client));
					}
				}
				catch (Exception)
				{
					// Closed.
				}
			}

			private async Task Receive(TcpClient Client)
			{
				try
				{
					using (Client)
					{
						await this.Go.Task;

						BufferedStream Stream = new(Client.GetStream());
						StringBuilder Header = new();

						while (!Header.ToString().EndsWith("\r\n\r\n"))
							Header.Append((char)Stream.ReadByte());

						string Resource = Header.ToString().Split(' ')[1];
						int Left = int.Parse(Regex.Match(Header.ToString(), "Content-Length: (\\d+)").Groups[1].Value);
						byte[] Buffer = new byte[65536];
						using IncrementalHash Hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

						while (Left > 0)
						{
							int NrRead = await Stream.ReadAsync(Buffer.AsMemory(0, Math.Min(Buffer.Length, Left)));
							Hash.AppendData(Buffer, 0, NrRead);
							Left -= NrRead;
						}

						this.Digests[Resource] = Convert.ToBase64String(Hash.GetHashAndReset());
						await Client.GetStream().WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Length: 0\r\nConnection: close\r\n\r\n"));
					}
				}
				catch (Exception)
				{
					// Closed.
				}
			}
		}
	}
}
