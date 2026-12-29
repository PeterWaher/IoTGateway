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
	}
}
