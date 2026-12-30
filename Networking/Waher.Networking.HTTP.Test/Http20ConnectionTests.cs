using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP.HTTP2;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Tests the start of HTTP/2 connections. Frames are created manually, as HttpClient always sends the same settings.
	/// </summary>
	[TestClass]
	public class Http20ConnectionTests : HttpServerTestsBase
	{
		[TestCleanup]
		public Task TestCleanup()
		{
			return this.Cleanup();
		}

		/// <summary>
		/// The first settings can arrive in the same packet as the connection preface. The server must acknowledge them
		/// (RFC 9113, §6.5.3), even if there are only a few of them, or none.
		/// </summary>
		[TestMethod]
		[DataRow(0)]
		[DataRow(1)]
		[DataRow(2)]
		[DataRow(6)]
		public async Task Test_01_First_Settings_Are_Acknowledged(int NrSettings)
		{
			this.Setup(false, "HTTP2_Connection_01.xml", false, false, false, false);

			using CancellationTokenSource Timeout = new(10000);
			using TcpClient Client = new();
			await Client.ConnectAsync(IPAddress.Loopback, 8081, Timeout.Token);
			using NetworkStream Stream = Client.GetStream();

			byte[] Settings = new byte[NrSettings * 6];
			int i;

			for (i = 0; i < Settings.Length; i += 6)
			{
				Settings[i + 1] = 4;	// SETTINGS_INITIAL_WINDOW_SIZE = 65535
				Settings[i + 4] = 0xff;
				Settings[i + 5] = 0xff;
			}

			using MemoryStream Request = new();
			Request.Write(Encoding.ASCII.GetBytes("PRI * HTTP/2.0\r\n\r\nSM\r\n\r\n"));
			Http20HeaderValidationTests.WriteFrame(Request, FrameType.Settings, 0, 0, Settings);
			await Stream.WriteAsync(Request.ToArray(), Timeout.Token);

			byte[] Header = new byte[9];

			do
			{
				await Stream.ReadExactlyAsync(Header, Timeout.Token);
				await Stream.ReadExactlyAsync(new byte[(Header[0] << 16) | (Header[1] << 8) | Header[2]], Timeout.Token);
			}
			while (Header[3] != (byte)FrameType.Settings || (Header[4] & 1) == 0);	// ACK
		}

		/// <summary>
		/// After a connection error, the server closes the connection. It must not be kept in memory until the server is stopped.
		/// </summary>
		[TestMethod]
		public async Task Test_02_Removed_After_Connection_Error()
		{
			this.Setup(false, "HTTP2_Connection_02.xml", false, false, false, false);

			TaskCompletionSource Removed = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.server.ConnectionProfiled += (sender, e) =>
			{
				Removed.TrySetResult();
				return Task.CompletedTask;
			};

			using CancellationTokenSource Timeout = new(10000);
			using TcpClient Client = new();
			await Client.ConnectAsync(IPAddress.Loopback, 8081, Timeout.Token);
			using NetworkStream Stream = Client.GetStream();

			using MemoryStream Request = new();
			Request.Write(Encoding.ASCII.GetBytes("PRI * HTTP/2.0\r\n\r\nSM\r\n\r\n"));
			Http20HeaderValidationTests.WriteFrame(Request, FrameType.Settings, 0, 0, []);
			Http20HeaderValidationTests.WriteFrame(Request, FrameType.Data, 0, 0, [1]);		// Not allowed on stream 0
			await Stream.WriteAsync(Request.ToArray(), Timeout.Token);

			byte[] Header = new byte[9];

			do
			{
				await Stream.ReadExactlyAsync(Header, Timeout.Token);
				await Stream.ReadExactlyAsync(new byte[(Header[0] << 16) | (Header[1] << 8) | Header[2]], Timeout.Token);
			}
			while (Header[3] != (byte)FrameType.GoAway);

			Assert.AreEqual(0, await Stream.ReadAsync(Header, Timeout.Token));
			await Removed.Task.WaitAsync(Timeout.Token);
		}

		/// <summary>
		/// Streams are refused, if the client opens too many (RFC 9113, §5.1.2). Their headers must be read anyway, as later requests can
		/// refer to them (§4.3), and requests on other streams must be answered.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_03_Refused_Streams(bool NoRfc7540Priorities)
		{
			this.Setup(false, "HTTP2_Connection_03.xml", NoRfc7540Priorities, false, false, false);
			TaskCompletionSource Continue = this.RegisterResources();

			using RawHttp2Connection Client = await RawHttp2Connection.Connect();
			int i;

			for (i = 1; i < 200; i += 2)
				await Client.SendGet(i, "/wait");

			await Client.SendGet(201, "/value", "x-value", "A");
			await Client.SendGet(203, "/value", "x-value", "B");
			await Client.WaitFor(() => Client[201].Ended && Client[203].Ended);

			Assert.AreEqual(Http2Error.RefusedStream, Client[201].Error);
			Assert.AreEqual(Http2Error.RefusedStream, Client[203].Error);

			Continue.SetResult();

			for (i = 1; i < 200; i += 2)
			{
				await Client.WaitFor(() => Client[i].Ended);
				Assert.AreEqual("Done.", Client[i].Text);
			}

			await Client.SendGet(205, "/value", "x-value", "A");
			await Client.SendGet(207, "/value", "x-value", "B");
			await Client.WaitFor(() => Client[205].Ended && Client[207].Ended);

			Assert.AreEqual("A", Client[205].Text);
			Assert.AreEqual("B", Client[207].Text);
		}

		/// <summary>
		/// The number of streams a client announces limits how many the server can open. It does not limit the number of requests
		/// (RFC 9113, §5.1.2).
		/// </summary>
		[TestMethod]
		[DataRow(0)]
		[DataRow(1)]
		public async Task Test_04_Client_Permits_Few_Streams(int MaxConcurrentStreams)
		{
			this.Setup(false, "HTTP2_Connection_04.xml", false, false, false, false);
			TaskCompletionSource Continue = this.RegisterResources();

			using RawHttp2Connection Client = await RawHttp2Connection.Connect(3, MaxConcurrentStreams);

			await Client.SendGet(1, "/wait");
			await Client.SendGet(3, "/wait");
			await Client.SendGet(5, "/value", "x-value", "A");
			await Client.WaitFor(() => Client[5].Ended);

			Continue.SetResult();
			await Client.WaitFor(() => Client[1].Ended && Client[3].Ended);

			Assert.AreEqual("Done.", Client[1].Text);
			Assert.AreEqual("Done.", Client[3].Text);
			Assert.AreEqual("A", Client[5].Text);
		}

		/// <summary>
		/// When a client has as many streams open as permitted, it opens a new one as soon as it has received the last frame of a response. The
		/// server must be ready for it.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_05_Many_Requests_At_Once(bool NoRfc7540Priorities)
		{
			this.Setup(false, "HTTP2_Connection_05.xml", NoRfc7540Priorities, false, false, false);
			this.RegisterResources();

			using HttpClient Client = new(new SocketsHttpHandler())
			{
				BaseAddress = new Uri("http://localhost:8081"),
				DefaultRequestVersion = HttpVersion.Version20,
				DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
			};

			Client.DefaultRequestHeaders.Add("X-Value", "A");

			ParallelOptions Options = new() { MaxDegreeOfParallelism = 400 };

			await Parallel.ForEachAsync(Enumerable.Range(0, 2000), Options, async (_, Cancel) =>
				Assert.AreEqual("A", await Client.GetStringAsync("/value", Cancel)));
		}

		/// <summary>
		/// If the header of a request is invalid, only its stream is reset. All of the header must be read, as later requests can refer to it
		/// (RFC 9113, §4.3).
		/// </summary>
		[TestMethod]
		[DataRow("connection", "close")]
		[DataRow("x-test", "a\r\nb")]
		[DataRow(":path", "/other")]
		public async Task Test_06_Invalid_Headers(string Name, string Value)
		{
			this.Setup(false, "HTTP2_Connection_06.xml", false, false, false, false);
			this.RegisterResources();

			using RawHttp2Connection Client = await RawHttp2Connection.Connect();

			await Client.SendGet(1, "/value", Name, Value, "x-value", "A");
			await Client.WaitFor(() => Client[1].Ended);
			Assert.AreEqual(Http2Error.ProtocolError, Client[1].Error);

			await Client.SendGet(3, "/value", "x-value", "A");
			await Client.WaitFor(() => Client[3].Ended);
			Assert.AreEqual("A", Client[3].Text);
		}

		/// <summary>
		/// When the client cannot receive everything at once, the most urgent response comes first (RFC 9218). The priority is sent in the
		/// header of the request, or in frames that can arrive before the request.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_07_Urgent_Request(bool PriorityUpdateFrames)
		{
			this.Setup(false, "HTTP2_Connection_07.xml", true, false, false, false);
			this.RegisterResources();

			using RawHttp2Connection Client = await RawHttp2Connection.Connect(4, 1000000);     // Window of streams

			await Client.SendGet(1, "/data");
			await Client.WaitFor(() => Client[1].Content.Length == 65535);      // Window of the connection

			if (PriorityUpdateFrames)
			{
				await Client.SendFrame(FrameType.PriorityUpdate, 0, 0, [0, 0, 0, 3, .. Encoding.ASCII.GetBytes("u=7, i")]);
				await Client.SendFrame(FrameType.PriorityUpdate, 0, 0, [0, 0, 0, 3, .. Encoding.ASCII.GetBytes("u=0")]);
				await Client.SendGet(3, "/data");
			}
			else
				await Client.SendGet(3, "/data", "priority", "u=0");

			await Client.WaitFor(() => Client[3].StatusCode == 200);
			await Task.Delay(200);      // The content comes after the header.

			await Client.Permit(0, 10000);
			await Client.WaitFor(() => Client[1].Content.Length + Client[3].Content.Length == 75535);

			Assert.AreEqual(10000, Client[3].Content.Length);
		}

		/// <summary>
		/// Clients normally wait until a large part of a window has been used, before they permit the server to send more. A response must
		/// therefore be able to use all of it, even if other streams are open, for instance web-sockets.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_08_Large_Response_While_Others_Wait(bool NoRfc7540Priorities)
		{
			this.Setup(false, "HTTP2_Connection_08.xml", NoRfc7540Priorities, false, false, false);
			TaskCompletionSource Continue = this.RegisterResources();

			using RawHttp2Connection Client = await RawHttp2Connection.Connect();
			Client.PermitAfter = 32768;

			await Client.SendGet(1, "/wait");
			await Client.SendGet(3, "/wait");
			await Client.SendGet(5, "/wait");
			await Client.SendGet(7, "/data");
			await Client.WaitFor(() => Client[7].Ended);

			Assert.AreEqual(1000000, Client[7].Content.Length);
			Continue.SetResult();
		}

		/// <summary>
		/// All a client sends in DATA frames uses the window of the connection, also padding, and content the server ignores because it has
		/// ended the stream. The client must be permitted to send as much again, or it has to stop after a while (RFC 9113, §6.9).
		/// </summary>
		[TestMethod]
		public async Task Test_09_Client_Is_Permitted_To_Continue()
		{
			this.Setup(false, "HTTP2_Connection_09.xml", false, false, false, false);
			this.RegisterResources();

			using RawHttp2Connection Client = await RawHttp2Connection.Connect();
			await Client.WaitFor(() => Client.NrBytesPermitted > 0);

			long Permitted = Client.NrBytesPermitted;
			byte[] Padded = new byte[1000];
			Padded[0] = 255;

			await Client.SendPost(1, "/size");

			for (int i = 0; i < 10; i++)
				await Client.SendFrame(FrameType.Data, RawHttp2Connection.Padded, 1, Padded);

			await Client.SendFrame(FrameType.Data, RawHttp2Connection.EndStream, 1);
			await Client.WaitFor(() => Client[1].Ended);
			Assert.AreEqual("7440", Client[1].Text);

			Permitted += 10 * Padded.Length;
			await Client.WaitFor(() => Client.NrBytesPermitted == Permitted);

			for (int i = 0; i < 10; i++)
				await Client.SendFrame(FrameType.Data, 0, 1, Padded);

			Permitted += 10 * Padded.Length;
			await Client.WaitFor(() => Client.NrBytesPermitted == Permitted);
		}

		/// <summary>
		/// Large content is stored in a temporary file. It must be deleted, if the client does not send all of the content.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_10_Interrupted_Upload(bool Disconnects)
		{
			this.Setup(false, "HTTP2_Connection_10.xml", false, false, false, false);
			this.RegisterResources();

			string Folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
			string Variable = OperatingSystem.IsWindows() ? "TMP" : "TMPDIR";
			string Previous = Environment.GetEnvironmentVariable(Variable);

			Directory.CreateDirectory(Folder);

			try
			{
				Environment.SetEnvironmentVariable(Variable, Folder);

				using RawHttp2Connection Client = await RawHttp2Connection.Connect();
				await Client.WaitFor(() => Client.NrBytesPermitted > 2000000);
				await Client.SendPost(1, "/size");

				for (int i = 0; i < 120; i++)
					await Client.SendFrame(FrameType.Data, 0, 1, new byte[16384]);

				await WaitForFiles(Folder, 1);

				if (Disconnects)
					Client.Dispose();
				else
					await Client.SendFrame(FrameType.ResetStream, 0, 1, 0, 0, 0, (byte)Http2Error.Cancel);

				await WaitForFiles(Folder, 0);
			}
			finally
			{
				Environment.SetEnvironmentVariable(Variable, Previous);
				await this.Cleanup();
				Directory.Delete(Folder, true);
			}
		}

		private static async Task WaitForFiles(string Folder, int NrFiles)
		{
			for (int i = 0; i < 100 && Directory.GetFiles(Folder).Length != NrFiles; i++)
				await Task.Delay(50);

			Assert.HasCount(NrFiles, Directory.GetFiles(Folder));
		}

		/// <summary>
		/// Registers the resources used by the tests.
		/// </summary>
		/// <returns>Requests for /wait are answered, when this has been completed.</returns>
		private TaskCompletionSource RegisterResources()
		{
			TaskCompletionSource Result = new(TaskCreationOptions.RunContinuationsAsynchronously);
			byte[] Data = new byte[1000000];

			this.server.Register("/data", (req, resp) => resp.Return("application/octet-stream", true, Data));
			this.server.Register("/size", null, async (req, resp) =>
			{
				byte[] Content = await req.ReadDataAsync();
				await resp.Return(Content.Length.ToString());
			});
			this.server.Register("/value", (req, resp) => resp.Return(req.Header["X-Value"]));
			this.server.Register("/wait", async (req, resp) =>
			{
				await Result.Task;
				await resp.Return("Done.");
			});

			return Result;
		}
	}
}
