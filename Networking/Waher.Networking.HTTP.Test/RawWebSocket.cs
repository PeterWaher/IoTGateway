using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Buffers.Binary;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP.WebSockets;

namespace Waher.Networking.HTTP.Test
{
	internal enum WebSocketFrame
	{
		Continuation = 0,
		Text = 1,
		Binary = 2,
		Close = 8,
		Ping = 9,
		Pong = 10
	}

	/// <summary>
	/// Web-socket client that sends the frames the test tells it to. ClientWebSocket does not send all kinds of frames other clients
	/// send, and hides when the server closes the connection.
	/// </summary>
	internal sealed class RawWebSocket : IDisposable
	{
		private readonly IDisposable client;
		private readonly Stream stream;
		private readonly CancellationTokenSource timeout = new(10000);

		private RawWebSocket(IDisposable Client, Stream Stream)
		{
			this.client = Client;
			this.stream = Stream;
		}

		public static async Task<RawWebSocket> Connect(string ProtocolVersion, bool Encryption)
		{
			if (ProtocolVersion == "2.0")
			{
				SocketsHttpHandler Handler = new();
				Handler.SslOptions.RemoteCertificateValidationCallback = (_, _, _, _) => true;

				HttpMessageInvoker Invoker = new(Handler);

				return new RawWebSocket(Invoker, await OpenStream(Invoker, Encryption));
			}

			TcpClient Client = new() { NoDelay = true };
			await Client.ConnectAsync(IPAddress.Loopback, Encryption ? 8088 : 8081);
			Stream Stream = Client.GetStream();

			if (Encryption)
			{
				SslStream Tls = new(Stream, false, (_, _, _, _) => true);
				await Tls.AuthenticateAsClientAsync("localhost");
				Stream = Tls;
			}

			RawWebSocket Result = new(Client, Stream);

			await Result.Send(Encoding.ASCII.GetBytes("GET /ws HTTP/1.1\r\nHost: localhost\r\nConnection: Upgrade\r\nUpgrade: websocket\r\n" +
				"Sec-WebSocket-Version: 13\r\nSec-WebSocket-Key: dGhlIHNhbXBsZSBub25jZQ==\r\n\r\n"));

			StringBuilder Header = new();

			while (!Header.ToString().EndsWith("\r\n\r\n"))
				Header.Append((char)(await Result.Read(1))[0]);

			Assert.StartsWith("HTTP/1.1 101 ", Header.ToString());

			return Result;
		}

		/// <summary>
		/// Connects using HTTP/2. Web-sockets with the same <paramref name="Invoker"/> share a connection, which remains when they are disposed.
		/// </summary>
		public static async Task<RawWebSocket> Connect(HttpMessageInvoker Invoker, bool Encryption)
		{
			return new RawWebSocket(null, await OpenStream(Invoker, Encryption));
		}

		private static async Task<Stream> OpenStream(HttpMessageInvoker Invoker, bool Encryption)
		{
			HttpRequestMessage Request = new(HttpMethod.Connect, Encryption ? "https://127.0.0.1:8088/ws" : "http://127.0.0.1:8081/ws")
			{
				Version = HttpVersion.Version20,
				VersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			Request.Headers.Protocol = "websocket";
			Request.Headers.Add("Sec-WebSocket-Version", "13");

			HttpResponseMessage Response = await Invoker.SendAsync(Request, CancellationToken.None);
			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);

			return await Response.Content.ReadAsStreamAsync();
		}

		public async Task Send(byte[] Data)
		{
			await this.stream.WriteAsync(Data, this.timeout.Token);
			await this.stream.FlushAsync(this.timeout.Token);
		}

		/// <summary>
		/// Sends a frame that is complete, or the last one of several.
		/// </summary>
		public Task Send(WebSocketFrame Type, params byte[] Payload)
		{
			return this.Send(Type, true, Payload);
		}

		/// <summary>
		/// Sends a frame.
		/// </summary>
		public Task Send(WebSocketFrame Type, bool Last, byte[] Payload)
		{
			byte[] Mask = [0x12, 0x34, 0x56, 0x78];
			int Start = Payload.Length < 126 ? 6 : 14;
			byte[] Frame = new byte[Start + Payload.Length];

			Frame[0] = (byte)((int)Type | (Last ? 0x80 : 0));

			if (Payload.Length < 126)
				Frame[1] = (byte)(0x80 | Payload.Length);
			else
			{
				Frame[1] = 0xff;
				BinaryPrimitives.WriteInt64BigEndian(Frame.AsSpan(2), Payload.Length);
			}

			Mask.CopyTo(Frame, Start - 4);

			for (int i = 0; i < Payload.Length; i++)
				Frame[Start + i] = (byte)(Payload[i] ^ Mask[i & 3]);

			return this.Send(Frame);
		}

		/// <summary>
		/// Checks what the server sends next.
		/// </summary>
		public async Task AssertReceived(WebSocketFrame Type, params byte[] Payload)
		{
			byte[] Header = await this.Read(2);
			long Length = Header[1];

			if (Length == 126)
				Length = BinaryPrimitives.ReadUInt16BigEndian(await this.Read(2));
			else if (Length == 127)
				Length = BinaryPrimitives.ReadInt64BigEndian(await this.Read(8));

			Assert.AreEqual((int)Type | 0x80, Header[0]);
			Assert.AreEqual(Payload.Length, Length);
			CollectionAssert.AreEqual(Payload, await this.Read(Payload.Length));
		}

		/// <summary>
		/// Checks that the server closes the web socket, with a code. The reason given is not checked.
		/// </summary>
		public async Task AssertClosedWithCode(WebSocketCloseStatus Code)
		{
			byte[] Header = await this.Read(2);
			Assert.AreEqual((int)WebSocketFrame.Close | 0x80, Header[0]);
			Assert.IsGreaterThanOrEqualTo(2, Header[1]);

			byte[] Payload = await this.Read(Header[1]);
			Assert.AreEqual((int)Code, BinaryPrimitives.ReadUInt16BigEndian(Payload));
		}

		/// <summary>
		/// Checks that the server closes the connection (HTTP/1.1), or ends the stream (HTTP/2), without sending anything more.
		/// </summary>
		public async Task AssertDisconnected()
		{
			int NrRead;

			try
			{
				NrRead = await this.stream.ReadAsync(new byte[1], this.timeout.Token);
			}
			catch (IOException)
			{
				return;     // Reset
			}
			catch (OperationCanceledException)
			{
				Assert.Fail("Not disconnected by the server.");
				return;
			}

			Assert.AreEqual(0, NrRead, "More data received.");
		}

		private async Task<byte[]> Read(int NrBytes)
		{
			byte[] Result = new byte[NrBytes];

			try
			{
				await this.stream.ReadExactlyAsync(Result, this.timeout.Token);
			}
			catch (OperationCanceledException)
			{
				Assert.Fail("Nothing received from the server.");
			}

			return Result;
		}

		public void Dispose()
		{
			this.stream.Dispose();
			this.client?.Dispose();
			this.timeout.Dispose();
		}
	}
}