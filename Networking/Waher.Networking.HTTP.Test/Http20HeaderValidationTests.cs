using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP.HTTP2;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Header values in HTTP/2 are sent with their length, and can therefore contain any characters. These tests check
	/// that values are refused, if they cannot be sent using HTTP/1.1. Frames are created manually, as HttpClient does
	/// not send such values.
	/// </summary>
	[TestClass]
	public class Http20HeaderValidationTests : HttpServerTestsBase
	{
		[TestCleanup]
		public Task TestCleanup()
		{
			return this.Cleanup();
		}

		[TestMethod]
		[DataRow("http", "localhost:8081", "/url", "http://localhost:8081/url")]
		[DataRow("https", "example.org", "/url", "https://example.org/url")]
		[DataRow("http", "[::1]:8081", "/url", "http://[::1]:8081/url")]
		public async Task Test_01_Valid_Values(string Scheme, string Authority, string Path, string Url)
		{
			this.Setup(false, "HTTP2_Headers_01.xml", false, false, false, false);
			this.server.Register("/url", (req, resp) => resp.Return(req.Header.GetURL(true)));

			(int StatusCode, Http2Error Error, string Content) = await Get(Scheme, Authority, Path);

			Assert.AreEqual(Http2Error.NoError, Error);
			Assert.AreEqual(200, StatusCode);
			Assert.AreEqual(Url, Content);
		}

		[TestMethod]
		[DataRow("a{{6007*7}}b")]
		[DataRow("a<b>c")]
		[DataRow("a`b")]
		[DataRow("a/b")]
		[DataRow("a b")]
		[DataRow("user@localhost")]
		public async Task Test_02_Invalid_Authority(string Authority)
		{
			this.Setup(false, "HTTP2_Headers_02.xml", false, false, false, false);
			this.server.Register("/url", (req, resp) => resp.Return(req.Header.GetURL(true)));

			(int StatusCode, Http2Error Error, string Content) = await Get("http", Authority, "/url");

			Assert.AreEqual(Http2Error.NoError, Error);
			Assert.AreEqual(400, StatusCode);
			Assert.DoesNotContain("://", Content);
		}

		[TestMethod]
		[DataRow("http", "localhost", "/url\r\nx")]
		[DataRow("http", "localhost", "/url\nx")]
		[DataRow("http", "localhost", "/url\rx")]
		[DataRow("http", "localhost", "/url\0x")]
		[DataRow("http", "local\r\nhost", "/url")]
		[DataRow("http{{6007*7}}", "localhost", "/url")]
		[DataRow("http://x", "localhost", "/url")]
		[DataRow("ht\r\ntp", "localhost", "/url")]
		public async Task Test_03_Prohibited_Characters(string Scheme, string Authority, string Path)
		{
			this.Setup(false, "HTTP2_Headers_03.xml", false, false, false, false);
			this.server.Register("/", (req, resp) => resp.Return("Executed."), true, true);

			(int StatusCode, Http2Error Error, _) = await Get(Scheme, Authority, Path);

			Assert.AreEqual(Http2Error.ProtocolError, Error);
			Assert.AreEqual(0, StatusCode);
		}

		private static async Task<(int, Http2Error, string)> Get(string Scheme, string Authority, string Path)
		{
			using CancellationTokenSource Timeout = new(10000);
			using TcpClient Client = new();
			await Client.ConnectAsync(IPAddress.Loopback, 8081, Timeout.Token);
			using NetworkStream Stream = Client.GetStream();

			HeaderWriter Headers = new(4096, 4096);
			Assert.IsTrue(Headers.WriteHeader(":method", "GET", IndexMode.NotIndexed, false));
			Assert.IsTrue(Headers.WriteHeader(":scheme", Scheme, IndexMode.NotIndexed, false));
			Assert.IsTrue(Headers.WriteHeader(":authority", Authority, IndexMode.NotIndexed, false));
			Assert.IsTrue(Headers.WriteHeader(":path", Path, IndexMode.NotIndexed, false));

			using MemoryStream Request = new();
			Request.Write(Encoding.ASCII.GetBytes("PRI * HTTP/2.0\r\n\r\nSM\r\n\r\n"));
			WriteFrame(Request, FrameType.Settings, 0, 0, []);
			WriteFrame(Request, FrameType.Headers, 5, 1, Headers.ToArray());	// END_STREAM + END_HEADERS
			await Stream.WriteAsync(Request.ToArray(), Timeout.Token);

			using MemoryStream Content = new();
			int StatusCode = 0;

			while (true)
			{
				byte[] Header = new byte[9];
				await Stream.ReadExactlyAsync(Header, Timeout.Token);

				byte[] Payload = new byte[(Header[0] << 16) | (Header[1] << 8) | Header[2]];
				await Stream.ReadExactlyAsync(Payload, Timeout.Token);

				switch ((FrameType)Header[3])
				{
					case FrameType.Headers:
						HeaderReader Reader = new(Payload, 4096);
						while (Reader.HasMore)
						{
							Assert.IsTrue(Reader.ReadHeader(out string Name, out string Value, out _));
							if (Name == ":status")
								StatusCode = int.Parse(Value);
						}
						break;

					case FrameType.Data:
						Content.Write(Payload);
						break;

					case FrameType.ResetStream:
						return (StatusCode, (Http2Error)Payload[3], string.Empty);

					case FrameType.GoAway:
						return (StatusCode, (Http2Error)Payload[7], string.Empty);

					default:
						continue;
				}

				if ((Header[4] & 1) != 0)   // END_STREAM
					return (StatusCode, Http2Error.NoError, Encoding.UTF8.GetString(Content.ToArray()));
			}
		}

		internal static void WriteFrame(MemoryStream Output, FrameType Type, byte Flags, byte StreamId, byte[] Payload)
		{
			Output.Write([0, (byte)(Payload.Length >> 8), (byte)Payload.Length, (byte)Type, Flags, 0, 0, 0, StreamId]);
			Output.Write(Payload);
		}
	}
}
