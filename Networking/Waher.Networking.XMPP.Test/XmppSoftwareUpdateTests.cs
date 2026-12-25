using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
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

			typeof(SoftwareUpdateClient).GetField("rnd", BindingFlags.Instance | BindingFlags.NonPublic).
				SetValue(this.softwareClient, new NoDelay());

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

		private static async Task Respond(NetworkStream Connection, byte[] Data, int NrBytes)
		{
			using (Connection)
			{
				await Connection.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: application/octet-stream\r\nContent-Length: " +
					Data.Length.ToString() + "\r\nConnection: close\r\n\r\n"));

				await Connection.WriteAsync(Data.AsMemory(0, NrBytes));
			}
		}

		private class NoDelay : Random
		{
			public override int Next(int minValue, int maxValue) => 0;
		}
	}
}
