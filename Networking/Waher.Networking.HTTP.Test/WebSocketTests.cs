using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Security;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Events.Console;
using Waher.Networking.HTTP.WebSockets;
using Waher.Networking.Sniffers;
using Waher.Runtime.IO;
using Waher.Runtime.Profiling;
using Waher.Security;

namespace Waher.Networking.HTTP.Test
{
	[TestClass]
	public class WebSocketTests : IUserSource
	{
		private const int MaxTextSize = 64 * 1024;
		private const int MaxBinarySize = 1024 * 1024;
		private HttpServer server;
		private ConsoleEventSink sink = null;
		private XmlFileSniffer xmlSniffer = null;

		private WebSocketListener webSocketListener;

		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void TestInitialize()
		{
			string SnifferFileName = this.TestContext.TestName;
			if (string.IsNullOrEmpty(SnifferFileName))
				SnifferFileName = "WebSocket";

			SnifferFileName = "Sniffers" + Path.DirectorySeparatorChar + SnifferFileName + ".xml";

			this.sink = new ConsoleEventSink();
			Log.Register(this.sink);

			File.Delete(SnifferFileName);
			this.xmlSniffer = new XmlFileSniffer(SnifferFileName,
				@"..\..\..\..\..\Waher.IoTGateway.Resources\Transforms\SnifferXmlToHtml.xslt",
				int.MaxValue, BinaryPresentationMethod.ByteCount);

			X509Certificate2 Certificate = Certificates.LoadCertificate("Waher.Networking.HTTP.Test.Data.certificate.pfx", "testexamplecom");  // Certificate from http://www.cert-depot.com/
			this.server = new HttpServer(8081, 8088, Certificate,
				new ConsoleOutSniffer(BinaryPresentationMethod.ByteCount, LineEnding.NewLine),
				this.xmlSniffer);

			this.server.SetHttp2ConnectionSettings(true, 65535, 65535, 16384, 100, 8192, false, false, true, false);

			this.server.ConnectionProfiled += async (sender, e) =>
			{
				string Uml = e.Profiler.ExportPlantUml(TimeUnit.MilliSeconds);
				await HttpServerTestsBase.SaveProfile(Path.ChangeExtension(SnifferFileName, "uml"), Uml);
			};

			this.webSocketListener = new WebSocketListener("/ws", false, MaxTextSize, MaxBinarySize, "chat");
			this.server.Register(this.webSocketListener);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.webSocketListener is not null)
			{
				this.server.Unregister(this.webSocketListener);
				this.webSocketListener.Dispose();
				this.webSocketListener = null;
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

		private static ClientWebSocket CreateClient(string ProtocolVersion)
		{
			ClientWebSocket Client = new();

			Client.Options.HttpVersion = new Version(ProtocolVersion);
			Client.Options.HttpVersionPolicy = HttpVersionPolicy.RequestVersionExact;
			
			return Client;
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_01_Connect_Reject(string ProtocolVersion, bool Encryption)
		{
			this.webSocketListener.Accept += (Sender, e) =>
			{
				if (!e.Socket.HttpRequest.Header.TryGetHeaderField("Origin", out HttpField Origin) ||
					Origin.Value != "UnitTest")
				{
					throw new ForbiddenException();
				}

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);

			await Assert.ThrowsAsync<WebSocketException>(async () =>
				await Client.ConnectAsync(GetUri(Encryption),
					new HttpMessageInvoker(Handler), CancellationToken.None));
		}

		private static SocketsHttpHandler PrepareHandler()
		{
			SocketsHttpHandler Handler = new();

			Handler.SslOptions.RemoteCertificateValidationCallback = delegate (object obj, X509Certificate X509certificate, X509Chain chain, SslPolicyErrors errors)
			{
				return true;
			};

			return Handler;
		}

		private static Uri GetUri(bool Encryption)
		{
			if (Encryption)
				return new Uri("wss://localhost:8088/ws");
			else
				return new Uri("ws://localhost:8081/ws");
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_02_Connect_Accept(string ProtocolVersion, bool Encryption)
		{
			this.webSocketListener.Accept += (Sender, e) =>
			{
				if (e.Socket is null)
					Assert.Fail("Socket not set.");

				if (!e.Socket.HttpRequest.Header.TryGetHeaderField("Origin", out HttpField Origin) ||
					Origin.Value != "UnitTest")
				{
					throw new ForbiddenException();
				}

				return Task.CompletedTask;
			};

			this.webSocketListener.Connected += (Sender, e) =>
			{
				if (e.Socket is null)
					Assert.Fail("Socket not set.");

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			Client.Options.SetRequestHeader("Origin", "UnitTest");

			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			Assert.AreEqual(WebSocketState.Open, Client.State);
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_03_ReceiveText(string ProtocolVersion, bool Encryption)
		{
			TaskCompletionSource<bool> Result = new();

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.TextReceived += (sender2, e2) =>
				{
					if (e2.Payload == "Hello World")
						Result.SetResult(true);
					else
						Result.SetResult(false);

					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			await Client.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes("Hello World")),
				WebSocketMessageType.Text, true, CancellationToken.None);

			if (!Result.Task.Wait(5000, CancellationToken.None))
				Assert.Fail("No text delivered.");

			if (!Result.Task.Result)
				Assert.Fail("Wrong text delivered.");
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_04_ReceiveBinary(string ProtocolVersion, bool Encryption)
		{
			TaskCompletionSource<bool> Result = new();

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.BinaryReceived += (sender2, e2) =>
				{
					if (e2.Payload.Length == 4 &&
						e2.Payload.ReadByte() == 1 &&
						e2.Payload.ReadByte() == 2 &&
						e2.Payload.ReadByte() == 3 &&
						e2.Payload.ReadByte() == 4)
					{
						Result.SetResult(true);
					}
					else
						Result.SetResult(false);

					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			await Client.SendAsync(new ArraySegment<byte>([1, 2, 3, 4]),
				WebSocketMessageType.Binary, true, CancellationToken.None);

			if (!Result.Task.Wait(5000, CancellationToken.None))
				Assert.Fail("No binary data delivered.");

			if (!Result.Task.Result)
				Assert.Fail("Wrong binary data delivered.");
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_05_ReceiveTextFragmented(string ProtocolVersion, bool Encryption)
		{
			TaskCompletionSource<bool> Result = new();

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.TextReceived += (sender2, e2) =>
				{
					if (e2.Payload == "Hello World")
						Result.SetResult(true);
					else
						Result.SetResult(false);

					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			await Client.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes("Hello ")),
				WebSocketMessageType.Text, false, CancellationToken.None);

			await Client.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes("World")),
				WebSocketMessageType.Text, true, CancellationToken.None);

			if (!Result.Task.Wait(5000, CancellationToken.None))
				Assert.Fail("No text delivered.");

			if (!Result.Task.Result)
				Assert.Fail("Wrong text delivered.");
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_06_ReceiveFragmented(string ProtocolVersion, bool Encryption)
		{
			TaskCompletionSource<bool> Result = new();

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.BinaryReceived += (sender2, e2) =>
				{
					if (e2.Payload.Length == 4 &&
						e2.Payload.ReadByte() == 1 &&
						e2.Payload.ReadByte() == 2 &&
						e2.Payload.ReadByte() == 3 &&
						e2.Payload.ReadByte() == 4)
					{
						Result.SetResult(true);
					}
					else
						Result.SetResult(false);

					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			await Client.SendAsync(new ArraySegment<byte>([1, 2]),
				WebSocketMessageType.Binary, false, CancellationToken.None);

			await Client.SendAsync(new ArraySegment<byte>([3, 4]),
				WebSocketMessageType.Binary, true, CancellationToken.None);

			if (!Result.Task.Wait(5000, CancellationToken.None))
				Assert.Fail("No binary data delivered.");

			if (!Result.Task.Result)
				Assert.Fail("Wrong binary data delivered.");
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_07_ReceiveLargeText(string ProtocolVersion, bool Encryption)
		{
			TaskCompletionSource<bool> Result = new();

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.BinaryReceived += (sender2, e2) =>
				{
					if (e2.Payload.Length == 100000)
						Result.SetResult(true);
					else
						Result.SetResult(false);

					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			await Client.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(new string('A', 100000))),
				WebSocketMessageType.Text, true, CancellationToken.None);

			if (!Result.Task.Wait(5000, CancellationToken.None))
				Assert.Fail("No text delivered.");

			if (!Result.Task.Result)
				Assert.Fail("Wrong text delivered.");
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_08_ReceiveLargeBinary(string ProtocolVersion, bool Encryption)
		{
			TaskCompletionSource<bool> Result = new();

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.BinaryReceived += (sender2, e2) =>
				{
					Result.SetResult(false);
					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			Task _ = Task.Run(async () =>
			{
				await Client.SendAsync(new ArraySegment<byte>(new byte[MaxBinarySize * 2]),
					WebSocketMessageType.Binary, true, CancellationToken.None);

			}, CancellationToken.None);

			Task _2 = Task.Run(async () =>
			{
				try
				{
					WebSocketReceiveResult ReadResult = await Client.ReceiveAsync(
						new ArraySegment<byte>(new byte[MaxBinarySize * 2]), CancellationToken.None);

					if (ReadResult.CloseStatus.HasValue &&
						ReadResult.CloseStatus.Value == System.Net.WebSockets.WebSocketCloseStatus.MessageTooBig)
					{
						Result.TrySetException(new WebSocketException());
					}
				}
				catch (Exception ex)
				{
					Result.TrySetException(ex);
				}

			}, CancellationToken.None);

			Task _3 = Task.Run(async () =>
			{
				await Task.Delay(5000, CancellationToken.None);

				if (Client.State == WebSocketState.Aborted)
					Result.TrySetException(new WebSocketException());
				else
					Result.TrySetException(new TimeoutException());

			}, CancellationToken.None);

			await Assert.ThrowsAsync<WebSocketException>(async () =>
				await Result.Task);
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_09_SendText(string ProtocolVersion, bool Encryption)
		{
			this.webSocketListener.Connected += (Sender, e) =>
			{
				return e.Socket.Send("Hello World");
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			ArraySegment<byte> Buffer = new(new byte[1024]);
			WebSocketReceiveResult Result = await Client.ReceiveAsync(Buffer, CancellationToken.None);

			Assert.AreEqual(WebSocketMessageType.Text, Result.MessageType);
			Assert.IsTrue(Result.EndOfMessage);

			string s = Encoding.UTF8.GetString(Buffer.Array, 0, Result.Count);

			Assert.AreEqual("Hello World", s);
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_10_SendBinary(string ProtocolVersion, bool Encryption)
		{
			this.webSocketListener.Connected += (Sender, e) =>
			{
				return e.Socket.Send([1, 2, 3, 4]);
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			ArraySegment<byte> Buffer = new(new byte[1024]);
			WebSocketReceiveResult Result = await Client.ReceiveAsync(Buffer, CancellationToken.None);

			Assert.AreEqual(WebSocketMessageType.Binary, Result.MessageType);
			Assert.IsTrue(Result.EndOfMessage);

			byte[] Bin = Buffer.Array;
			int i;

			Assert.AreEqual(4, Result.Count);

			for (i = 0; i < 4; i++)
				Assert.AreEqual(i + 1, Bin[i]);
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_11_SendTextFragmented(string ProtocolVersion, bool Encryption)
		{
			this.webSocketListener.Connected += async (Sender, e) =>
			{
				await e.Socket.Send("Hello ", true);
				await e.Socket.Send("World", false);
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			ArraySegment<byte> Buffer = new(new byte[1024]);
			WebSocketReceiveResult Result = await Client.ReceiveAsync(Buffer, CancellationToken.None);

			Assert.AreEqual(WebSocketMessageType.Text, Result.MessageType);
			Assert.IsFalse(Result.EndOfMessage);

			string s = Encoding.UTF8.GetString(Buffer.Array, 0, Result.Count);

			Assert.AreEqual("Hello ", s);

			Result = await Client.ReceiveAsync(Buffer, CancellationToken.None);

			Assert.AreEqual(WebSocketMessageType.Text, Result.MessageType);
			Assert.IsTrue(Result.EndOfMessage);

			s = Encoding.UTF8.GetString(Buffer.Array, 0, Result.Count);

			Assert.AreEqual("World", s);
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_12_SendBinaryFragmented(string ProtocolVersion, bool Encryption)
		{
			this.webSocketListener.Connected += async (Sender, e) =>
			{
				await e.Socket.Send([1, 2], true);
				await e.Socket.Send([3, 4], false);
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			ArraySegment<byte> Buffer = new(new byte[1024]);
			WebSocketReceiveResult Result = await Client.ReceiveAsync(Buffer, CancellationToken.None);

			Assert.AreEqual(WebSocketMessageType.Binary, Result.MessageType);
			Assert.IsFalse(Result.EndOfMessage);

			byte[] Bin = Buffer.Array;

			Assert.AreEqual(2, Result.Count);
			Assert.AreEqual(1, Bin[0]);
			Assert.AreEqual(2, Bin[1]);

			Result = await Client.ReceiveAsync(Buffer, CancellationToken.None);

			Assert.AreEqual(WebSocketMessageType.Binary, Result.MessageType);
			Assert.IsTrue(Result.EndOfMessage);

			Bin = Buffer.Array;

			Assert.AreEqual(2, Result.Count);
			Assert.AreEqual(3, Bin[0]);
			Assert.AreEqual(4, Bin[1]);
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_13_Work(string ProtocolVersion, bool Encryption)
		{
			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.TextReceived += (sender2, e2) =>
				{
					return e2.Socket.Send(e2.Payload);
				};

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);

			int i;

			for (i = 0; i < 10000; i++)
			{
				await Client.SendAsync(new(Encoding.UTF8.GetBytes(i.ToString())),
					WebSocketMessageType.Text, true, CancellationToken.None);

				ArraySegment<byte> Buffer = new(new byte[16]);
				WebSocketReceiveResult Result = await Client.ReceiveAsync(Buffer, CancellationToken.None);

				Assert.AreEqual(WebSocketMessageType.Text, Result.MessageType);
				Assert.IsTrue(Result.EndOfMessage);

				string s = Encoding.UTF8.GetString(Buffer.Array, 0, Result.Count);

				Assert.AreEqual(i, int.Parse(s));
			}
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		[Timeout(5 * 60000, CooperativeCancellation = true)]
		public async Task Test_14_Pong(string ProtocolVersion, bool Encryption)
		{
			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.TextReceived += (sender2, e2) =>
				{
					return e2.Socket.Send(e2.Payload);
				};

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), this.TestContext.CancellationToken);

			int i;

			for (i = 0; i < 3; i++)
			{
				await Client.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(i.ToString())),
					WebSocketMessageType.Text, true, this.TestContext.CancellationToken);

				ArraySegment<byte> Buffer = new(new byte[16]);
				WebSocketReceiveResult Result = await Client.ReceiveAsync(Buffer, 
					this.TestContext.CancellationToken);

				Assert.AreEqual(WebSocketMessageType.Text, Result.MessageType);
				Assert.IsTrue(Result.EndOfMessage);

				string s = Encoding.UTF8.GetString(Buffer.Array, 0, Result.Count);

				Assert.AreEqual(i, int.Parse(s));

				await Task.Delay(60000, this.TestContext.CancellationToken);    // ClientWebSocket sends unsolicited pong messages to keep the connection alive.
			}
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_15_Close(string ProtocolVersion, bool Encryption)
		{
			TaskCompletionSource<bool> Result = new();

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.Closed += (sender2, e2) =>
				{
					Result.SetResult(e2.Code == (int)WebSockets.WebSocketCloseStatus.Normal &&
						e2.Reason == "Manual");

					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			await Client.ConnectAsync(GetUri(Encryption),
				new HttpMessageInvoker(Handler), CancellationToken.None);
			await Client.CloseAsync(System.Net.WebSockets.WebSocketCloseStatus.NormalClosure, "Manual", CancellationToken.None);

			if (!Result.Task.Wait(5000, CancellationToken.None))
				Assert.Fail("Close event not received.");

			if (!Result.Task.Result)
				Assert.Fail("Close data not delivered correctly.");
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_16_Ping_Without_Content(string ProtocolVersion, bool Encryption)
		{
			// A frame without content is complete. The server must not wait for the next frame, before it responds.

			using RawWebSocket Client = await RawWebSocket.Connect(ProtocolVersion, Encryption);

			await Client.Send(WebSocketFrame.Ping);
			await Client.AssertReceived(WebSocketFrame.Pong);

			await Client.Send(WebSocketFrame.Pong);
			await Client.Send(WebSocketFrame.Ping, 1, 2, 3);
			await Client.AssertReceived(WebSocketFrame.Pong, 1, 2, 3);
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_17_Close_Without_Code(string ProtocolVersion, bool Encryption)
		{
			// This is what a web browser sends, when a page calls socket.close().

			TaskCompletionSource<ushort?> Closed = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.Closed += (sender2, e2) =>
				{
					Closed.TrySetResult(e2.Code);
					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			using RawWebSocket Client = await RawWebSocket.Connect(ProtocolVersion, Encryption);

			await Client.Send(WebSocketFrame.Close);
			await Client.AssertReceived(WebSocketFrame.Close);
			await Client.AssertDisconnected();

			Assert.IsNull(await Closed.Task.WaitAsync(TimeSpan.FromSeconds(5)));
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_18_Messages_Without_Content(string ProtocolVersion, bool Encryption)
		{
			List<string> Received = [];

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.TextReceived += (sender2, e2) =>
				{
					Received.Add("Text: " + e2.Payload);
					return Task.CompletedTask;
				};

				e.Socket.BinaryReceived += (sender2, e2) =>
				{
					Received.Add("Binary: " + e2.Payload.Length.ToString());
					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			using RawWebSocket Client = await RawWebSocket.Connect(ProtocolVersion, Encryption);

			await Client.Send(WebSocketFrame.Text);
			await Client.Send(WebSocketFrame.Binary);

			// A message in several frames, of which some are empty, and with a ping in between.

			await Client.Send(WebSocketFrame.Text, false, []);
			await Client.Send(WebSocketFrame.Continuation, false, Encoding.UTF8.GetBytes("Hello"));
			await Client.Send(WebSocketFrame.Ping);
			await Client.Send(WebSocketFrame.Continuation, true, []);

			await Client.AssertReceived(WebSocketFrame.Pong);

			await Client.Send(WebSocketFrame.Ping, 1);
			await Client.AssertReceived(WebSocketFrame.Pong, 1);    // All messages have been processed.

			CollectionAssert.AreEqual(new string[] { "Text: ", "Binary: 0", "Text: Hello" }, Received);
		}

		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_19_Large_Messages(string ProtocolVersion, bool Encryption)
		{
			// The length is sent in different ways: messages of 126 bytes or more, and of 65536 bytes or more.

			TaskCompletionSource<WebSockets.WebSocket> Connected = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.webSocketListener.Connected += (Sender, e) =>
			{
				Connected.TrySetResult(e.Socket);
				return Task.CompletedTask;
			};

			using SocketsHttpHandler Handler = PrepareHandler();
			using ClientWebSocket Client = CreateClient(ProtocolVersion);
			using CancellationTokenSource Timeout = new(20000);

			await Client.ConnectAsync(GetUri(Encryption), new HttpMessageInvoker(Handler), Timeout.Token);
			WebSockets.WebSocket Socket = await Connected.Task.WaitAsync(Timeout.Token);

			foreach (int Size in new int[] { 0, 125, 126, 65535, 65536, 3000000 })
			{
				byte[] Buffer = new byte[Size + 1];
				Task Sending = Task.Run(() => Socket.Send(new string('x', Size)));
				WebSocketReceiveResult Result;
				int NrReceived = 0;

				do
				{
					Result = await Client.ReceiveAsync(new ArraySegment<byte>(Buffer, NrReceived, Buffer.Length - NrReceived), Timeout.Token);
					NrReceived += Result.Count;
				}
				while (!Result.EndOfMessage);

				await Sending;

				Assert.AreEqual(WebSocketMessageType.Text, Result.MessageType);
				Assert.AreEqual(Size, NrReceived);
				Assert.AreEqual(new string('x', Size), Encoding.UTF8.GetString(Buffer, 0, Size));
			}
		}

		[TestMethod]
		[DataRow(false, false)]
		[DataRow(false, true)]
		[DataRow(true, false)]
		[DataRow(true, true)]
		public async Task Test_20_Disconnected_By_Server(bool ClosedByServer, bool Encryption)
		{
			// Over HTTP/1.1, the server closes the connection as soon as both have closed the web socket (RFC 6455, §7.1.1). The client
			// waits for this. (Over HTTP/2, the connection is used for other requests also.)

			TaskCompletionSource<WebSockets.WebSocket> Connected = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Disposed = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.Disposed += (sender2, e2) =>
				{
					Disposed.TrySetResult();
					return Task.CompletedTask;
				};

				Connected.TrySetResult(e.Socket);
				return Task.CompletedTask;
			};

			using RawWebSocket Client = await RawWebSocket.Connect("1.1", Encryption);
			WebSockets.WebSocket Socket = await Connected.Task.WaitAsync(TimeSpan.FromSeconds(5));

			if (ClosedByServer)
			{
				await Socket.Close(WebSockets.WebSocketCloseStatus.GoingAway, "Bye");
				await Client.AssertClosedWithCode(WebSockets.WebSocketCloseStatus.GoingAway);
				await Client.Send(WebSocketFrame.Close, 0x03, 0xe9);
			}
			else
			{
				await Client.Send(WebSocketFrame.Close, 0x03, 0xe8);
				await Client.AssertClosedWithCode(WebSockets.WebSocketCloseStatus.Normal);
			}

			await Client.AssertDisconnected();
			await Disposed.Task.WaitAsync(TimeSpan.FromSeconds(5));
		}

		[TestMethod]
		public async Task Test_21_Everything_Sent_Before_Disconnecting()
		{
			byte[] Data = new byte[5000000];
			Array.Fill(Data, (byte)'x');

			this.webSocketListener.Connected += (Sender, e) =>
			{
				Task.Run(() => e.Socket.Send(Data));
				return Task.CompletedTask;
			};

			using RawWebSocket Client = await RawWebSocket.Connect("1.1", false);

			await Task.Delay(200);
			await Client.Send(WebSocketFrame.Close);
			await Task.Delay(500);      // The server has to wait for the client to read.

			await Client.AssertReceived(WebSocketFrame.Binary, Data);
			await Client.AssertReceived(WebSocketFrame.Close);
			await Client.AssertDisconnected();
		}

		[TestMethod]
		[DataRow("c18000000000", WebSockets.WebSocketCloseStatus.ProtocolError)]            // Reserved bit
		[DataRow("8100", WebSockets.WebSocketCloseStatus.ProtocolError)]                    // Not masked
		[DataRow("82ff0000000000100001", WebSockets.WebSocketCloseStatus.TooBig)]           // MaxBinarySize + 1
		[DataRow("82ff00000000ffffffff", WebSockets.WebSocketCloseStatus.TooBig)]           // 2^32 - 1
		[DataRow("82ff0000000100000000", WebSockets.WebSocketCloseStatus.TooBig)]           // 2^32
		[DataRow("82ffffffffffffffffff", WebSockets.WebSocketCloseStatus.TooBig)]
		public async Task Test_22_Invalid_Frames(string Frame, WebSockets.WebSocketCloseStatus Code)
		{
			using RawWebSocket Client = await RawWebSocket.Connect("1.1", false);

			await Client.Send(Convert.FromHexString(Frame));
			await Client.AssertClosedWithCode(Code);
		}

		[TestMethod]
		public async Task Test_23_Client_Stays_After_Invalid_Frame()
		{
			// The client gets some time to disconnect. If the server disconnects at once, the client might not receive the reason.

			using RawWebSocket Client = await RawWebSocket.Connect("1.1", false);

			await Client.Send(Convert.FromHexString("8100"));
			await Client.Send(WebSocketFrame.Ping, 1);      // Ignored
			await Client.AssertClosedWithCode(WebSockets.WebSocketCloseStatus.ProtocolError);
			await Client.AssertDisconnected();
		}

		/// <summary>
		/// The maximum size is for a message, not for each one of its frames. Otherwise, a client can make the server store any amount of data.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_24_Size_Of_Fragmented_Message(string ProtocolVersion, bool Encryption)
		{
			TaskCompletionSource<int> Received = null;
			byte[] Fragment = new byte[MaxBinarySize / 4];
			Array.Fill(Fragment, (byte)'x');

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.BinaryReceived += (sender2, e2) =>
				{
					Received.TrySetResult((int)e2.Payload.Length);
					return Task.CompletedTask;
				};

				return Task.CompletedTask;
			};

			// Text that is too long to be received as text is received as binary data.

			foreach (WebSocketFrame Type in new WebSocketFrame[] { WebSocketFrame.Text, WebSocketFrame.Binary })
			{
				using RawWebSocket Client = await RawWebSocket.Connect(ProtocolVersion, Encryption);

				Received = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

				await Client.Send(Type, false, Fragment);
				await Client.Send(WebSocketFrame.Continuation, false, Fragment);
				await Client.Send(WebSocketFrame.Continuation, false, Fragment);
				await Client.Send(WebSocketFrame.Continuation, true, Fragment);

				Assert.AreEqual(MaxBinarySize, await Received.Task.WaitAsync(TimeSpan.FromSeconds(5)));

				Received = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

				await Client.Send(Type, false, Fragment);
				await Client.Send(WebSocketFrame.Continuation, false, Fragment);
				await Client.Send(WebSocketFrame.Continuation, false, Fragment);
				await Client.Send(WebSocketFrame.Continuation, false, Fragment);
				await Client.Send(WebSocketFrame.Continuation, false, [(byte)'x']);

				await Client.AssertClosedWithCode(WebSockets.WebSocketCloseStatus.TooBig);
				Assert.IsFalse(Received.Task.IsCompleted);
			}
		}

		/// <summary>
		/// An event handler can send more than the client accepts at a time. Over HTTP/2, the client accepts more data in frames the server must
		/// receive while the event handler waits.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", false, false)]
		[DataRow("2.0", false, false)]
		[DataRow("2.0", false, true)]
		[DataRow("1.1", true, false)]
		[DataRow("2.0", true, false)]
		[DataRow("2.0", true, true)]
		public async Task Test_25_Large_Answer_From_Event_Handler(string ProtocolVersion, bool Encryption, bool NoRfc7540Priorities)
		{
			this.server.SetHttp2ConnectionSettings(true, 65535, 65535, 16384, 100, 8192, false, NoRfc7540Priorities, true, false);

			byte[] Data = new byte[3000000];
			Random.Shared.NextBytes(Data);

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.TextReceived += (sender2, e2) => e2.Socket.Send(Data);
				return Task.CompletedTask;
			};

			using RawWebSocket Client = await RawWebSocket.Connect(ProtocolVersion, Encryption);

			await Client.Send(WebSocketFrame.Text);
			await Client.Send(WebSocketFrame.Text);
			await Client.Send(WebSocketFrame.Ping, 1);

			await Client.AssertReceived(WebSocketFrame.Binary, Data);
			await Client.AssertReceived(WebSocketFrame.Binary, Data);
			await Client.AssertReceived(WebSocketFrame.Pong, 1);
		}

		/// <summary>
		/// Over HTTP/2, web-sockets can share a connection. They must not have to wait for each other.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_26_Event_Handler_That_Waits(bool Encryption)
		{
			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.TextReceived += async (sender2, e2) =>
				{
					await Continue.Task;
					await e2.Socket.Send(e2.Payload);
				};

				return Task.CompletedTask;
			};

			using HttpMessageInvoker Invoker = new(PrepareHandler());
			using RawWebSocket Client1 = await RawWebSocket.Connect(Invoker, Encryption);
			using RawWebSocket Client2 = await RawWebSocket.Connect(Invoker, Encryption);

			await Client1.Send(WebSocketFrame.Text, (byte)'x');
			await Client1.Send(WebSocketFrame.Ping, 1);
			await Client2.Send(WebSocketFrame.Ping, 2);
			await Client2.AssertReceived(WebSocketFrame.Pong, 2);

			Continue.SetResult();

			// Messages on the same web-socket are processed in order.

			await Client1.AssertReceived(WebSocketFrame.Text, (byte)'x');
			await Client1.AssertReceived(WebSocketFrame.Pong, 1);
		}

		/// <summary>
		/// All web-sockets must be disposed, regardless of how they end, and also when several of them share a connection over HTTP/2.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_27_All_Are_Disposed(bool Encryption)
		{
			List<WebSockets.WebSocket> Connected = [];
			List<WebSockets.WebSocket> Disposed = [];

			this.webSocketListener.Connected += (Sender, e) =>
			{
				e.Socket.Disposed += (sender2, e2) =>
				{
					lock (Disposed)
					{
						Disposed.Add((WebSockets.WebSocket)sender2);
					}

					return Task.CompletedTask;
				};

				lock (Connected)
				{
					Connected.Add(e.Socket);
				}

				return Task.CompletedTask;
			};

			async Task AssertDisposed(params int[] Indices)
			{
				for (int i = 0; i < 100; i++)
				{
					lock (Disposed)
					{
						if (Disposed.Count >= Indices.Length)
							break;
					}

					await Task.Delay(50);
				}

				await Task.Delay(50);

				lock (Disposed)
				{
					CollectionAssert.AreEquivalent(Array.ConvertAll(Indices, i => Connected[i]), Disposed);
				}
			}

			NetworkStream Connection = null;
			SocketsHttpHandler Handler = PrepareHandler();

			Handler.ConnectCallback = async (Context, Cancel) =>
			{
				Socket Socket = new(SocketType.Stream, ProtocolType.Tcp);
				await Socket.ConnectAsync(Context.DnsEndPoint, Cancel);
				return Connection = new NetworkStream(Socket, true);
			};

			using HttpMessageInvoker Invoker = new(Handler);
			RawWebSocket[] Clients = new RawWebSocket[6];

			for (int i = 0; i < Clients.Length; i++)
				Clients[i] = await RawWebSocket.Connect(Invoker, Encryption);

			await Clients[0].Send(WebSocketFrame.Close);        // Closed by the client
			await Clients[0].AssertReceived(WebSocketFrame.Close);
			await AssertDisposed(0);

			await Connected[1].Close();                         // Closed by the server
			await Clients[1].AssertReceived(WebSocketFrame.Close);
			await Clients[1].Send(WebSocketFrame.Close);
			await AssertDisposed(0, 1);

			await Clients[2].Send(Convert.FromHexString("8100"));       // Error
			await Clients[2].AssertClosedWithCode(WebSockets.WebSocketCloseStatus.ProtocolError);
			Clients[2].Dispose();
			await AssertDisposed(0, 1, 2);

			Clients[3].Dispose();                               // The stream is reset.
			await AssertDisposed(0, 1, 2, 3);

			await Clients[4].Send(WebSocketFrame.Ping, 1);      // The others are not affected.
			await Clients[4].AssertReceived(WebSocketFrame.Pong, 1);

			Connection.Dispose();                               // The client disconnects.
			await AssertDisposed(0, 1, 2, 3, 4, 5);
		}

		/// <summary>
		/// If a web-socket is disposed, everybody who waits for something to be sent is told at once, also if the client does not receive
		/// anything.
		/// </summary>
		[TestMethod]
		[DataRow("1.1", false)]
		[DataRow("2.0", false)]
		[DataRow("1.1", true)]
		[DataRow("2.0", true)]
		public async Task Test_28_Disposed_While_Sending(string ProtocolVersion, bool Encryption)
		{
			TaskCompletionSource<WebSockets.WebSocket> Connected = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.webSocketListener.Connected += (Sender, e) =>
			{
				Connected.SetResult(e.Socket);
				return Task.CompletedTask;
			};

			using RawWebSocket Client = await RawWebSocket.Connect(ProtocolVersion, Encryption);
			WebSockets.WebSocket Socket = await Connected.Task;
			byte[] Data = new byte[3000000];
			Task<bool>[] Sent = new Task<bool>[10];

			for (int i = 0; i < Sent.Length; i++)
				Sent[i] = Socket.SendAsync(Data);

			await Task.Delay(200);
			Assert.IsFalse(Sent[^1].IsCompleted, "The client has received everything.");

			await Socket.DisposeAsync();
			Assert.IsFalse(await Sent[^1].WaitAsync(TimeSpan.FromSeconds(5)));
		}
	}
}
