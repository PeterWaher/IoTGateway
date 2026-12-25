using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Temporary;

namespace Waher.Content.Test
{
	/// <summary>
	/// Tests downloading content from a local web server that is slow, or that stops responding without closing the connection.
	/// </summary>
	[TestClass]
	public class WebGetterTests
	{
		private const int TimeoutMs = 2000;

		private TcpListener webServer;

		[TestInitialize]
		public void TestInitialize()
		{
			this.webServer = new TcpListener(IPAddress.Loopback, 0);
			this.webServer.Start();
		}

		[TestCleanup]
		public void TestCleanup()
		{
			this.webServer?.Stop();
		}

		/// <summary>
		/// The total time is not limited, as long as content is being received.
		/// </summary>
		[TestMethod]
		public async Task Test_01_SlowDownload()
		{
			byte[] Data = RandomNumberGenerator.GetBytes(600000);
			Stopwatch Elapsed = Stopwatch.StartNew();
			Task<ContentStreamResponse> Download = this.StartDownload(null);
			using NetworkStream Connection = await this.ReceiveRequest();

			await SendHeader(Connection, "200 OK", Data.Length);

			for (int i = 0; i < Data.Length; i += 100000)
			{
				await Task.Delay(TimeoutMs / 4);
				await Connection.WriteAsync(Data.AsMemory(i, 100000));
			}

			await AssertDownloaded(Download, Data);
			Assert.IsGreaterThan(TimeoutMs, Elapsed.ElapsedMilliseconds, "Download faster than the timeout.");
		}

		[TestMethod]
		[DataRow(0)]
		[DataRow(400000)]
		public async Task Test_02_StalledDownload(int StallAfter)
		{
			byte[] Data = RandomNumberGenerator.GetBytes(1000000);
			Task<ContentStreamResponse> Download = this.StartDownload(null);
			using NetworkStream Connection = await this.ReceiveRequest();

			await SendHeader(Connection, "200 OK", Data.Length);
			await Connection.WriteAsync(Data.AsMemory(0, StallAfter));

			await AssertCompleted(Download);

			using ContentStreamResponse Response = await Download;
			Assert.IsTrue(Response.HasError);
			Assert.IsInstanceOfType<TimeoutException>(Response.Error);
		}

		[TestMethod]
		public async Task Test_03_StalledErrorMessage()
		{
			Task<ContentStreamResponse> Download = this.StartDownload(null);
			using NetworkStream Connection = await this.ReceiveRequest();

			await SendHeader(Connection, "404 Not Found", 100);
			await Connection.WriteAsync(new byte[50]);

			await AssertCompleted(Download);
			await Assert.ThrowsExactlyAsync<TimeoutException>(() => Download);
		}

		[TestMethod]
		public async Task Test_04_NoResponse()
		{
			Stopwatch Elapsed = Stopwatch.StartNew();
			Task<ContentStreamResponse> Download = this.StartDownload(null);
			using NetworkStream Connection = await this.ReceiveRequest();

			await AssertCompleted(Download);
			await Assert.ThrowsAsync<OperationCanceledException>(() => Download);
			Assert.IsLessThan(4 * TimeoutMs, Elapsed.ElapsedMilliseconds, "Timeout not respected.");
		}

		/// <summary>
		/// The time it takes to store the content, or to report the progress, is not limited.
		/// </summary>
		[TestMethod]
		public async Task Test_05_SlowDestination()
		{
			byte[] Data = RandomNumberGenerator.GetBytes(2000);
			using TemporaryProgressStream Destination = new();
			TaskCompletionSource FirstPartReceived = new();

			Destination.OnWrite += async (_, _) =>
			{
				if (FirstPartReceived.TrySetResult())
					await Task.Delay(TimeoutMs + 500);
			};

			Task<ContentStreamResponse> Download = this.StartDownload(Destination);
			using NetworkStream Connection = await this.ReceiveRequest();

			await SendHeader(Connection, "200 OK", Data.Length);
			await Connection.WriteAsync(Data.AsMemory(0, 1000));
			await FirstPartReceived.Task;
			await Connection.WriteAsync(Data.AsMemory(1000));

			await AssertDownloaded(Download, Data);
		}

		private Task<ContentStreamResponse> StartDownload(TemporaryStream Destination)
		{
			return InternetContent.GetTempStreamAsync(new Uri("http://" + this.webServer.LocalEndpoint.ToString() + "/Test.bin"), TimeoutMs, Destination);
		}

		private async Task<NetworkStream> ReceiveRequest()
		{
			NetworkStream Connection = new(await this.webServer.AcceptSocketAsync(), true);
			Assert.IsGreaterThan(0, await Connection.ReadAsync(new byte[65536]));
			return Connection;
		}

		private static async Task SendHeader(NetworkStream Connection, string Status, int ContentLength)
		{
			await Connection.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 " + Status + "\r\nContent-Type: application/octet-stream\r\nContent-Length: " +
				ContentLength.ToString() + "\r\n\r\n"));
		}

		private static async Task AssertCompleted(Task Download)
		{
			await Task.WhenAny(Download, Task.Delay(10 * TimeoutMs));
			Assert.IsTrue(Download.IsCompleted, "Download still waiting.");
		}

		private static async Task AssertDownloaded(Task<ContentStreamResponse> Download, byte[] Data)
		{
			await AssertCompleted(Download);

			using ContentStreamResponse Response = await Download;
			Response.AssertOk();

			using MemoryStream Received = new();
			Response.Encoded.Position = 0;
			await Response.Encoded.CopyToAsync(Received);

			Assert.AreSequenceEqual(Data, Received.ToArray());
		}
	}
}
