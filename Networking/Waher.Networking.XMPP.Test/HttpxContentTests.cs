using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Networking.HTTP;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.HTTPX;
using Waher.Networking.XMPP.InBandBytestreams;
using Waher.Networking.XMPP.P2P.SOCKS5;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Contents is sent separately from the response, if it is large, or if its size is not known: in messages, in-band streams or SOCKS5
	/// streams. All contents must be received, also if it arrives before the response has been processed. Interrupted transfers must be
	/// reported.
	/// </summary>
	[TestClass]
	public class HttpxContentTests
	{
		private const string Messages = "Messages";
		private const string InBand = "In-band";
		private const string Socks5 = "SOCKS5";
		private const string Asker = "asker@example.org/a";
		private const string Sender = "sender@example.org/s";
		private const string ProxyAddress = "proxy.example.org";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private TestProxy proxy;
		private XmppClient asker;
		private XmppClient sender;
		private HttpServer webServer;
		private HttpxServer httpxServer;
		private HttpxClient httpxClient;

		[TestInitialize]
		public void TestInitialize()
		{
			NestingTests.TestTransport Transport1 = new();
			NestingTests.TestTransport Transport2 = new();

			this.proxy = new TestProxy();
			this.asker = Connect(Transport1, Transport2, Asker, (_) => false);
			this.sender = Connect(Transport2, Transport1, Sender, (Xml) => Activate(this.proxy, Transport2, Xml));

			this.webServer = new HttpServer([], [], null);
			this.webServer.Register("/data", Data, true, true, false);
			this.httpxServer = new HttpxServer(this.sender, this.webServer, 4096);
			this.httpxClient = new HttpxClient(this.asker, 4096);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.httpxClient.Dispose();
			this.httpxServer.Dispose();

			await this.webServer.DisposeAsync();
			await this.asker.DisposeAsync();
			await this.sender.DisposeAsync();

			this.proxy.Dispose();
		}

		/// <summary>
		/// All contents is received, whatever its size, and whether its size is known in advance or not.
		/// </summary>
		/// <param name="Transport">How contents is sent.</param>
		/// <param name="CallbackMs">Time it takes to process the response. Contents arrives in the meantime.</param>
		[TestMethod]
		[DataRow(Messages, 0)]
		[DataRow(Messages, 250)]
		[DataRow(InBand, 0)]
		[DataRow(InBand, 250)]
		[DataRow(Socks5, 0)]
		[DataRow(Socks5, 250)]
		public async Task Test_01_AllContentsReceived(string Transport, int CallbackMs)
		{
			this.Use(Transport);

			foreach (int Size in new int[] { 0, 1, 4095, 4096, 4097, 60000, 200000 })
			{
				foreach (bool SizeKnown in new bool[] { false, true })
				{
					string Case = Size + " bytes, size known: " + SizeKnown;
					Result Result = await this.Get(Size, SizeKnown, CallbackMs);

					Assert.IsNotNull(Result, "No response, or contents not received: " + Case);
					Assert.AreEqual(200, Result.StatusCode, Case);
					Assert.IsTrue(Result.Complete, Case);
					CollectionAssert.AreEqual(Contents(Size), Result.Contents, Case);
				}
			}
		}

		/// <summary>
		/// Only the headers are requested. The size of the contents is returned, but no contents.
		/// </summary>
		/// <param name="Size">Size of contents.</param>
		[TestMethod]
		[DataRow(0)]
		[DataRow(100)]
		[DataRow(60000)]
		public async Task Test_02_OnlyHeaders(int Size)
		{
			TaskCompletionSource<HttpxResponseEventArgs> Response = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.httpxClient.Request(Sender, "HEAD", "/data/" + Size + "/True", (_, e) =>
			{
				Response.TrySetResult(e);
				return Task.CompletedTask;
			}, (_, e) => Task.CompletedTask, null);

			HttpxResponseEventArgs e = await Response.Task.WaitAsync(timeout);

			Assert.AreEqual(200, e.StatusCode);
			Assert.AreEqual(Size, e.HttpResponse.ContentLength);
			Assert.IsFalse(e.HasData);
		}

		/// <summary>
		/// The sender has not found a SOCKS5 proxy. Contents is sent in an in-band stream instead, if both support it, or else in messages.
		/// </summary>
		/// <param name="InBandSupported">If both support in-band streams.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_03_NoProxy(bool InBandSupported)
		{
			bool InBandUsed = false;

			this.Use(Socks5);
			this.httpxServer.Socks5Proxy.Use(null, 0, null);

			if (InBandSupported)
			{
				this.Use(InBand);
				this.httpxClient.IbbClient.OnOpen += (_, e) =>
				{
					InBandUsed = true;
					return Task.CompletedTask;
				};
			}

			Result Result = await this.Get(60000, true, 0);

			Assert.IsNotNull(Result);
			Assert.IsTrue(Result.Complete);
			CollectionAssert.AreEqual(Contents(60000), Result.Contents);
			Assert.AreEqual(InBandSupported, InBandUsed);
		}

		/// <summary>
		/// The connection to the proxy is lost. The contents received must not be mistaken for being complete.
		/// </summary>
		/// <param name="SizeKnown">If the size is known in advance.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_04_Interrupted(bool SizeKnown)
		{
			this.Use(Socks5);
			this.proxy.MaxBytes = 100000;

			Result Result = await this.Get(200000, SizeKnown, 0);

			Assert.IsNotNull(Result);
			Assert.AreEqual(200, Result.StatusCode);
			Assert.IsFalse(Result.Complete);
			Assert.IsTrue(Result.Contents.Length < 200000);
		}

		/// <summary>
		/// Streams nobody has asked for are refused, and do not delay other requests.
		/// </summary>
		/// <param name="Xml">Request to open a stream.</param>
		[TestMethod]
		[DataRow("<open xmlns='http://jabber.org/protocol/ibb' block-size='4096' sid='unknown' stanza='iq'/>")]
		[DataRow("<query xmlns='http://jabber.org/protocol/bytestreams' sid='unknown'><streamhost host='127.0.0.1' jid='proxy.example.org' port='1080'/></query>")]
		public async Task Test_05_UnexpectedStream(string Xml)
		{
			this.Use(Socks5);
			this.httpxClient.IbbClient = new IbbClient(this.asker, 4096);

			TaskCompletionSource<bool> Response = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource<bool> PingResponse = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.sender.SendIqSet(Asker, Xml, (_, e) =>
			{
				Response.TrySetResult(e.Ok);
				return Task.CompletedTask;
			}, null);

			await this.sender.SendPing(Asker, (_, e) =>
			{
				PingResponse.TrySetResult(e.Ok);
				return Task.CompletedTask;
			}, null);

			Assert.IsTrue(await PingResponse.Task.WaitAsync(TimeSpan.FromSeconds(2)));
			Assert.IsFalse(await Response.Task.WaitAsync(timeout));
			Assert.AreEqual(0, this.proxy.NrConnections);
		}

		/// <summary>
		/// A reverse proxy returns contents from another web server. All contents is received, whatever its size, and whether its size is
		/// known in advance or not. Short contents is part of the response.
		/// </summary>
		/// <param name="Transport">How contents is sent.</param>
		[TestMethod]
		[DataRow(Messages)]
		[DataRow(InBand)]
		[DataRow(Socks5)]
		public async Task Test_06_ReverseProxy(string Transport)
		{
			using TestWebServer WebServer = new();

			this.Use(Transport);
			this.webServer.Register(new HttpReverseProxyResource("/proxy", "127.0.0.1", WebServer.Port, string.Empty, false, timeout, false));

			foreach (int Size in new int[] { 0, 1, 4095, 4096, 4097, 60000, 200000 })
			{
				foreach (bool SizeKnown in new bool[] { false, true })
				{
					string Case = Size + " bytes, size known: " + SizeKnown;
					Result Result = await this.Get(Size, SizeKnown, 0, "/proxy/");

					Assert.IsNotNull(Result, "No response, or contents not received: " + Case);
					Assert.AreEqual(200, Result.StatusCode, Case);
					Assert.IsTrue(Result.Complete, Case);
					CollectionAssert.AreEqual(Contents(Size), Result.Contents, Case);

					if (Size > 0)
						Assert.AreEqual(Size <= 4096, Result.InResponse, Case);
				}
			}
		}

		/// <summary>
		/// The other web server breaks off early. The reverse proxy returns an error.
		/// </summary>
		/// <param name="Transport">How contents is sent.</param>
		/// <param name="SizeKnown">If the size is known in advance.</param>
		[TestMethod]
		[DataRow(Messages, false)]
		[DataRow(Messages, true)]
		[DataRow(InBand, false)]
		[DataRow(InBand, true)]
		[DataRow(Socks5, false)]
		[DataRow(Socks5, true)]
		public async Task Test_07_ReverseProxyError(string Transport, bool SizeKnown)
		{
			using TestWebServer WebServer = new() { MaxBytes = 100000 };

			this.Use(Transport);
			this.webServer.Register(new HttpReverseProxyResource("/proxy", "127.0.0.1", WebServer.Port, string.Empty, false, timeout, false));

			Result Result = await this.Get(200000, SizeKnown, 0, "/proxy/");

			Assert.IsNotNull(Result);
			Assert.AreEqual(500, Result.StatusCode);
			Assert.IsTrue(Result.Complete);
		}

		/// <summary>
		/// The other web server breaks off, when contents has already been returned. The contents received must not be mistaken for being
		/// complete. The client is told at once, instead of having to wait.
		/// </summary>
		/// <param name="SizeKnown">If the size is known in advance.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_08_ReverseProxyInterrupted(bool SizeKnown)
		{
			using TestWebServer WebServer = new() { MaxBytes = 2000000 };

			this.Use(Socks5);
			this.webServer.Register(new HttpReverseProxyResource("/proxy", "127.0.0.1", WebServer.Port, string.Empty, false, timeout, false));

			Result Result = await this.Get(3000000, SizeKnown, 0, "/proxy/");

			Assert.IsNotNull(Result);
			Assert.AreEqual(200, Result.StatusCode);
			Assert.IsFalse(Result.Complete);
			Assert.IsTrue(Result.Contents.Length <= 2000000);
		}

		/// <summary>
		/// A resource fails, when it has begun to return contents. The client is told at once.
		/// </summary>
		/// <param name="Size">Size of contents. Small contents is part of the response, which is then replaced by an error.</param>
		/// <param name="ThrowsException">If the resource throws an exception, or returns it.</param>
		[TestMethod]
		[DataRow(1000, false)]
		[DataRow(1000, true)]
		[DataRow(200000, false)]
		[DataRow(200000, true)]
		public async Task Test_09_ResourceFails(int Size, bool ThrowsException)
		{
			this.Use(Socks5);
			this.webServer.Register("/fails", async (Request, Response) =>
			{
				Response.ContentType = "application/octet-stream";
				Response.ContentLength = Size;

				await Response.Write(true, Contents(Size), 0, Size / 2);

				if (ThrowsException)
					throw new IOException("Failed.");

				await Response.SendResponse(new IOException("Failed."));
			}, true, true, false);

			Result Result = await this.Get(Size, true, 0, "/fails/");

			Assert.IsNotNull(Result);

			if (Size <= 4096)
				Assert.AreEqual(503, Result.StatusCode);
			else
			{
				Assert.AreEqual(200, Result.StatusCode);
				Assert.IsFalse(Result.Complete);
			}
		}

		/// <summary>
		/// The other web server is never silent, but it is too slow. While the sender waits for it, it cannot see if the client is still there.
		/// The time to wait for the entire response is therefore limited.
		/// </summary>
		/// <param name="SizeKnown">If the size is known in advance.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_10_ReverseProxyTooSlow(bool SizeKnown)
		{
			using TestWebServer WebServer = new() { PauseMs = 50 };
			Stopwatch Watch = Stopwatch.StartNew();

			this.webServer.Register(new HttpReverseProxyResource("/proxy", "127.0.0.1", WebServer.Port, string.Empty, false,
				TimeSpan.FromSeconds(1), false));

			Result Result = await this.Get(10000, SizeKnown, 0, "/proxy/");		// Takes at least 5 seconds.

			Assert.IsNotNull(Result);
			Assert.AreEqual(500, Result.StatusCode);
			Assert.IsTrue(Watch.Elapsed.TotalSeconds < 4);
		}

		/// <summary>
		/// The other web server returns more contents than can be returned over XMPP.
		/// </summary>
		[TestMethod]
		public async Task Test_11_ReverseProxyTooLarge()
		{
			using TestWebServer WebServer = new() { AnnouncedSize = 3000000000 };

			this.webServer.Register(new HttpReverseProxyResource("/proxy", "127.0.0.1", WebServer.Port, string.Empty, false, timeout, false));

			Result Result = await this.Get(100, true, 0, "/proxy/");

			Assert.IsNotNull(Result);
			Assert.AreEqual(500, Result.StatusCode);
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

		private class Result
		{
			public int StatusCode;
			public bool Complete;
			public bool InResponse;
			public byte[] Contents;
		}

		private async Task<Result> Get(int Size, bool SizeKnown, int CallbackMs, string Resource = "/data/")
		{
			TaskCompletionSource<bool> Done = new(TaskCreationOptions.RunContinuationsAsynchronously);
			MemoryStream Received = null;
			bool InResponse = false;
			int StatusCode = 0;

			await this.httpxClient.GET(Sender, Resource + Size + "/" + SizeKnown, async (_, e) =>
			{
				if (CallbackMs > 0)
					await Task.Delay(CallbackMs);

				Received = new MemoryStream();
				StatusCode = e.StatusCode;

				InResponse = e.Data is not null;

				if (InResponse)
					Received.Write(e.Data, 0, e.Data.Length);

				if (!e.HasData || e.Data is not null)
					Done.TrySetResult(true);
			}, (_, e) =>
			{
				Received?.Write(e.Data, 0, e.Data.Length);

				if (e.Last)
					Done.TrySetResult(e.Ok);

				return Task.CompletedTask;
			}, null);

			if (await Task.WhenAny(Done.Task, Task.Delay(timeout)) != Done.Task)
				return null;

			return new Result()
			{
				StatusCode = StatusCode,
				Complete = await Done.Task,
				InResponse = InResponse,
				Contents = Received?.ToArray() ?? []
			};
		}

		private static async Task Data(HttpRequest Request, HttpResponse Response)
		{
			string[] Parts = Request.SubPath.Split('/');
			byte[] Bin = Contents(int.Parse(Parts[1]));

			Response.ContentType = "application/octet-stream";

			if (bool.Parse(Parts[2]))
				Response.ContentLength = Bin.Length;

			if (!Response.OnlyHeader)
			{
				for (int i = 0; i < Bin.Length; i += 50000)
					await Response.Write(true, Bin, i, Math.Min(50000, Bin.Length - i));
			}

			await Response.SendResponse();
		}

		private static byte[] Contents(int Size)
		{
			byte[] Result = new byte[Size];
			new Random(Size).NextBytes(Result);
			return Result;
		}

		/// <summary>
		/// Connects a client to another. Stanzas are processed one at a time, in the order they are sent.
		/// </summary>
		/// <param name="From">Transport of the client.</param>
		/// <param name="To">Transport of the other client.</param>
		/// <param name="FullJid">Full address of the client.</param>
		/// <param name="Intercept">Is called for each stanza sent. If it returns true, the stanza is not forwarded.</param>
		internal static XmppClient Connect(NestingTests.TestTransport From, NestingTests.TestTransport To, string FullJid, Predicate<string> Intercept)
		{
			object SynchObj = new();
			Task Last = Task.CompletedTask;

			From.OnTextSent += (_, Xml) =>
			{
				if (!Intercept(Xml))
				{
					lock (SynchObj)
					{
						Last = Last.ContinueWith((_) => To.Receive(Xml), TaskScheduler.Default).Unwrap();
					}
				}

				return Task.FromResult(true);
			};

			return new XmppClient(From, XmppState.Connected, "<stream:stream xmlns='jabber:client' xmlns:stream='http://etherx.jabber.org/streams'>",
				"</stream:stream>", FullJid, typeof(HttpxContentTests).Assembly)
			{
				SendFromAddress = true
			};
		}

		/// <summary>
		/// The sender asks the proxy to activate a stream.
		/// </summary>
		internal static bool Activate(TestProxy Proxy, NestingTests.TestTransport Transport, string Xml)
		{
			if (!Xml.Contains("<activate>"))
				return false;

			string Id = Regex.Match(Xml, "<iq[^>]* id='(?'Id'[^']*)'").Groups["Id"].Value;

			Proxy.Activate();
			Task.Run(() => Transport.Receive("<iq type='result' id='" + Id + "' from='" + ProxyAddress + "' to='" + Sender + "'/>"));

			return true;
		}

		/// <summary>
		/// Web server. Requests contain the size of the contents, and if the size is returned in advance.
		/// </summary>
		private sealed class TestWebServer : IDisposable
		{
			private readonly TcpListener listener = new(IPAddress.Loopback, 0);

			public TestWebServer()
			{
				this.listener.Start();
				Task.Run(this.Accept);
			}

			public int Port => ((IPEndPoint)this.listener.LocalEndpoint).Port;

			/// <summary>
			/// Connections are closed after this number of bytes.
			/// </summary>
			public int MaxBytes { get; set; } = int.MaxValue;

			/// <summary>
			/// If larger than zero, contents is sent in pieces of 100 bytes, with a pause after each one.
			/// </summary>
			public int PauseMs { get; set; } = 0;

			/// <summary>
			/// Size returned in advance, if it is not the size of the contents.
			/// </summary>
			public long? AnnouncedSize { get; set; } = null;

			public void Dispose() => this.listener.Dispose();

			private async Task Accept()
			{
				try
				{
					while (true)
					{
						using TcpClient Client = await this.listener.AcceptTcpClientAsync();
						using StreamReader Reader = new(Client.GetStream(), Encoding.ASCII);
						string[] Parts = (await Reader.ReadLineAsync()).Split(' ')[1].Split('/');

						while (!string.IsNullOrEmpty(await Reader.ReadLineAsync()))
							;

						byte[] Bin = Contents(int.Parse(Parts[1]));
						bool SizeKnown = bool.Parse(Parts[2]);
						StringBuilder Header = new("HTTP/1.1 200 OK\r\nConnection: close\r\nContent-Type: application/octet-stream\r\n");

						if (SizeKnown)
							Header.Append("Content-Length: ").Append(this.AnnouncedSize ?? Bin.Length);
						else
							Header.Append("Transfer-Encoding: chunked");

						Header.Append("\r\n\r\n");

						if (!SizeKnown && Bin.Length > 0)
							Header.Append(Bin.Length.ToString("x")).Append("\r\n");

						await Client.GetStream().WriteAsync(Encoding.ASCII.GetBytes(Header.ToString()));

						int NrBytes = Math.Min(Bin.Length, this.MaxBytes);
						int BlockSize = this.PauseMs > 0 ? 100 : Math.Max(1, NrBytes);

						for (int i = 0; i < NrBytes; i += BlockSize)
						{
							await Client.GetStream().WriteAsync(Bin.AsMemory(i, Math.Min(BlockSize, NrBytes - i)));
							await Task.Delay(this.PauseMs);
						}

						if (!SizeKnown && Bin.Length <= this.MaxBytes)
							await Client.GetStream().WriteAsync(Encoding.ASCII.GetBytes((Bin.Length > 0 ? "\r\n" : string.Empty) + "0\r\n\r\n"));
					}
				}
				catch (Exception)
				{
					// Closed.
				}
			}
		}

		/// <summary>
		/// SOCKS5 proxy, which connects two connections with each other when activated.
		/// </summary>
		internal sealed class TestProxy : IDisposable
		{
			private readonly TcpListener listener = new(IPAddress.Loopback, 0);
			private readonly Dictionary<string, NetworkStream> waiting = [];
			private TaskCompletionSource<bool> activated = new(TaskCreationOptions.RunContinuationsAsynchronously);

			public TestProxy()
			{
				this.listener.Start();
				Task.Run(this.Accept);
			}

			public int Port => ((IPEndPoint)this.listener.LocalEndpoint).Port;

			/// <summary>
			/// Number of connections made to the proxy.
			/// </summary>
			public int NrConnections { get; private set; } = 0;

			/// <summary>
			/// Connections are closed after this number of bytes.
			/// </summary>
			public int MaxBytes { get; set; } = int.MaxValue;

			public void Dispose() => this.listener.Dispose();

			public void Activate() => this.activated.TrySetResult(true);

			private async Task Accept()
			{
				try
				{
					while (true)
					{
						TcpClient Client = await this.listener.AcceptTcpClientAsync();
						this.NrConnections++;
						await this.Connected(Client.GetStream());
					}
				}
				catch (Exception)
				{
					// Closed.
				}
			}

			private async Task Connected(NetworkStream Stream)
			{
				await Read(Stream, 3);                              // Version, number of methods, method
				await Stream.WriteAsync(new byte[] { 5, 0 });       // No authentication

				byte[] Request = await Read(Stream, 5);             // Version, command, reserved, address type, length of domain name
				byte[] Domain = await Read(Stream, Request[4] + 2); // Domain name, port
				string Name = Encoding.ASCII.GetString(Domain);

				Request[1] = 0;     // Succeeded
				await Stream.WriteAsync((byte[])[.. Request, .. Domain]);

				if (!this.waiting.Remove(Name, out NetworkStream Other))
				{
					this.waiting[Name] = Stream;
					return;
				}

				Task<bool> Activated = this.activated.Task;

				_ = Task.Run(async () =>
				{
					await Activated;
					this.activated = new(TaskCreationOptions.RunContinuationsAsynchronously);

					// The recipient connects first.
					_ = this.Forward(Other, Stream);
					await this.Forward(Stream, Other);
				});
			}

			private async Task Forward(NetworkStream From, NetworkStream To)
			{
				byte[] Buffer = new byte[10000];
				int Total = 0;
				int NrRead;

				try
				{
					while (Total < this.MaxBytes && (NrRead = await From.ReadAsync(Buffer)) > 0)
					{
						await To.WriteAsync(Buffer.AsMemory(0, NrRead));
						Total += NrRead;
					}
				}
				catch (Exception)
				{
					// Closed.
				}

				From.Close();
				To.Close();
			}

			private static async Task<byte[]> Read(NetworkStream Stream, int NrBytes)
			{
				byte[] Result = new byte[NrBytes];
				await Stream.ReadExactlyAsync(Result);
				return Result;
			}
		}
	}
}
