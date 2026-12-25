using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking.XMPP.Software;
using Waher.Runtime.Temporary;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Tests downloading software packages, from a local web server that can close the connection in the middle of a file. The client is not
	/// connected to any broker.
	/// </summary>
	[TestClass]
	public class XmppSoftwareUpdateTests
	{
		private const string PackageName = "Test.package";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(30);

		private readonly List<PackageRetryEventArgs> retries = [];
		private string packageFolder;
		private XmppClient client;
		private SoftwareUpdateClient softwareClient;
		private TcpListener webServer;

		[TestInitialize]
		public void TestInitialize()
		{
			this.packageFolder = Path.Combine("Data", "XmppSoftwareUpdateTests");

			this.client = new XmppClient(new XmppCredentials()
			{
				Host = "example.org",
				Port = 5222,
				Account = "software.update.test",
				Password = "test"
			}, "en", typeof(XmppSoftwareUpdateTests).Assembly);

			this.softwareClient = new SoftwareUpdateClient(this.client, "provisioning.example.org", this.packageFolder);

			this.softwareClient.OnSoftwareDownloadRetry += (_, e) =>
			{
				this.retries.Add(e);
				return Task.CompletedTask;
			};

			this.SetRetryDelay(0);

			this.webServer = new TcpListener(IPAddress.Loopback, 0);
			this.webServer.Start();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.webServer?.Stop();
			this.softwareClient?.Dispose();

			if (this.client is not null)
				await this.client.DisposeAsync();

			if (Directory.Exists(this.packageFolder))
				Directory.Delete(this.packageFolder, true);
		}

		[TestMethod]
		[DataRow(false, 1000000, 400000)]
		[DataRow(true, 1000000, 400000)]    // In memory
		[DataRow(true, 3000000, 2000000)]   // In a temporary file
		public async Task SoftwareUpdate_Test_01_InterruptedDownload(bool UseDestination, int Size, int InterruptAfter)
		{
			byte[] Data = RandomNumberGenerator.GetBytes(Size);
			using TemporaryProgressStream Destination = UseDestination ? new() : null;
			List<long> Totals = GetTotals(Destination);
			Task<string> Download = this.softwareClient.DownloadPackageAsync(this.GetPackage(Data), Destination);

			await Respond(await this.ReceiveRequest(), Data, InterruptAfter);
			await Respond(await this.ReceiveRequest(), Data, InterruptAfter / 2);
			await Respond(await this.ReceiveRequest(), Data, Size);

			await AssertDownloaded(Download, Data, Totals);
			Assert.HasCount(2, this.retries);
		}

		/// <summary>
		/// The local file can be in use, for instance if an earlier version of the package is being sent to someone else. The package is then
		/// downloaded again, even though it was received completely the first time.
		/// </summary>
		[TestMethod]
		public async Task SoftwareUpdate_Test_02_FileInUse()
		{
			byte[] Data = RandomNumberGenerator.GetBytes(1000000);
			using TemporaryProgressStream Destination = new();
			List<long> Totals = GetTotals(Destination);
			Task<string> Download;
			NetworkStream Connection;

			using (File.Create(Path.Combine(this.packageFolder, PackageName)))
			{
				Download = this.softwareClient.DownloadPackageAsync(this.GetPackage(Data), Destination);

				await Respond(await this.ReceiveRequest(), Data, Data.Length);
				Connection = await this.ReceiveRequest();
			}

			await Respond(Connection, Data, Data.Length);

			await AssertDownloaded(Download, Data, Totals);
			Assert.HasCount(1, this.retries);
		}

		/// <summary>
		/// If an error can be temporary, the caller only has to wait longer. An event tells why, and when the next attempt is made, and it is logged.
		/// </summary>
		[TestMethod]
		[DataRow("HTTP/1.1 503 Unavailable\r\nContent-Type: text/plain\r\nContent-Length: 4\r\n\r\nBusy", 503, "Busy")]
		[DataRow("HTTP/1.1 200 OK\r\nContent-Type: application/octet-stream\r\nContent-Length: 1000\r\n\r\n123", null, "ended prematurely")]
		[DataRow("HTTP/1.1", null, "ended prematurely")]    // The reason is in an inner exception.
		public async Task SoftwareUpdate_Test_03_Retry(string Response, int? StatusCode, string Reason)
		{
			byte[] Data = RandomNumberGenerator.GetBytes(1000);
			Package Package = this.GetPackage(Data);
			PackageEventSink Sink = new();

			this.SetRetryDelay(1);
			Log.Register(Sink);

			try
			{
				Task<string> Download = this.softwareClient.DownloadPackageAsync(Package);
				NetworkStream Connection = await this.ReceiveRequest();
				Stopwatch Elapsed = Stopwatch.StartNew();

				await Respond(Connection, Response);
				Connection = await this.ReceiveRequest();
				Assert.IsGreaterThan(900, Elapsed.ElapsedMilliseconds, "New attempt made too early.");

				await Respond(Connection, Data, Data.Length);
				await AssertDownloaded(Download, Data, null);

				Assert.HasCount(1, this.retries);
				Assert.AreSame(Package, this.retries[0].Package);
				Assert.AreEqual(TimeSpan.FromSeconds(1), this.retries[0].Delay);
				AssertReason(StatusCode, Reason, this.retries[0].Error.Tags);

				Event Event = await Sink.Logged.WaitAsync(timeout);
				Assert.AreEqual(EventType.Warning, Event.Type);
				AssertReason(StatusCode, Reason, Event.Tags);
				Assert.AreEqual(TimeSpan.FromSeconds(1), new Dictionary<string, object>(Event.Tags)["Delay"]);
			}
			finally
			{
				Log.Unregister(Sink);
			}
		}

		/// <summary>
		/// Other errors are reported to the caller.
		/// </summary>
		[TestMethod]
		public async Task SoftwareUpdate_Test_04_NotFound()
		{
			Task<string> Download = this.softwareClient.DownloadPackageAsync(this.GetPackage([]));

			await Respond(await this.ReceiveRequest(), "HTTP/1.1 404 Not Found\r\nContent-Type: text/plain\r\nContent-Length: 4\r\n\r\nGone");

			GenericException Error = await Assert.ThrowsExactlyAsync<GenericException>(() => Download.WaitAsync(timeout));
			AssertReason(404, "Gone", Error.Tags);
			Assert.IsEmpty(this.retries);
		}

		private void SetRetryDelay(int Seconds)
		{
			typeof(SoftwareUpdateClient).GetField("rnd", BindingFlags.Instance | BindingFlags.NonPublic).
				SetValue(this.softwareClient, new FixedDelay(Seconds));
		}

		private static void AssertReason(int? StatusCode, string Reason, KeyValuePair<string, object>[] Tags)
		{
			Dictionary<string, object> ByName = new(Tags);

			Assert.AreEqual(StatusCode, ByName.TryGetValue("Status Code", out object Value) ? (int?)Value : null);
			Assert.Contains(Reason, (string)ByName["Message"]);
		}

		private Package GetPackage(byte[] Data)
		{
			return new Package()
			{
				FileName = PackageName,
				Url = "http://" + this.webServer.LocalEndpoint.ToString() + "/" + PackageName,
				Bytes = Data.Length
			};
		}

		private static List<long> GetTotals(TemporaryProgressStream Destination)
		{
			if (Destination is null)
				return null;

			List<long> Totals = [];

			Destination.OnWrite += (_, e) =>
			{
				Totals.Add(e.Total);
				return Task.CompletedTask;
			};

			return Totals;
		}

		private static async Task AssertDownloaded(Task<string> Download, byte[] Data, List<long> Totals)
		{
			string FileName = await Download.WaitAsync(timeout);
			byte[] Saved = await File.ReadAllBytesAsync(FileName);

			Assert.HasCount(Data.Length, Saved, "Unexpected size of downloaded file.");
			Assert.AreSequenceEqual(Data, Saved);

			if (Totals is not null)
				Assert.AreEqual(Data.Length, Totals[^1], "Progress includes earlier attempts.");
		}

		private async Task<NetworkStream> ReceiveRequest()
		{
			NetworkStream Connection = new(await this.webServer.AcceptSocketAsync().WaitAsync(timeout), true);
			Assert.IsGreaterThan(0, await Connection.ReadAsync(new byte[65536]).AsTask().WaitAsync(timeout));
			return Connection;
		}

		private static async Task Respond(NetworkStream Connection, string Response)
		{
			using (Connection)
			{
				await Connection.WriteAsync(Encoding.ASCII.GetBytes(Response));
			}
		}

		private static async Task Respond(NetworkStream Connection, byte[] Data, int NrBytes)
		{
			using (Connection)
			{
				await Connection.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: application/octet-stream\r\nContent-Length: " +
					Data.Length.ToString() + "\r\nConnection: close\r\n\r\n"));

				await Connection.WriteAsync(Data.AsMemory(0, NrBytes));
			}
		}

		private class FixedDelay(int Seconds) : Random
		{
			public override int Next(int minValue, int maxValue) => Seconds;
		}

		/// <summary>
		/// Waits for an event about the package to be logged.
		/// </summary>
		private class PackageEventSink() : EventSink(nameof(PackageEventSink))
		{
			private readonly TaskCompletionSource<Event> logged = new(TaskCreationOptions.RunContinuationsAsynchronously);

			public Task<Event> Logged => this.logged.Task;

			public override Task Queue(Event Event)
			{
				if (Event.Object == PackageName)
					this.logged.TrySetResult(Event);

				return Task.CompletedTask;
			}
		}
	}
}
