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
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Events;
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
		private const string ComponentAddress = "provisioning.example.org";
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

			this.softwareClient = new SoftwareUpdateClient(this.client, ComponentAddress, this.packageFolder);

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
			PackageEventSink Sink = new(PackageName);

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

		/// <summary>
		/// A package that has been validated can be waiting to be installed. It is not changed by a package that is not valid.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task SoftwareUpdate_Test_05_InvalidSignature(bool Announced)
		{
			byte[] Waiting = this.SaveWaitingPackage();
			byte[] Data = RandomNumberGenerator.GetBytes(1000000);
			Package Package = this.GetPackage(Data);
			bool Downloaded = false;

			Package.Signature = SHA256.HashData(Waiting);

			this.softwareClient.OnSoftwareValidation += ValidateSignature;
			this.softwareClient.OnSoftwareDownloaded += (_, _) =>
			{
				Downloaded = true;
				return Task.CompletedTask;
			};

			if (Announced)
			{
				Event Event = await GetEvent(PackageName, async () =>
				{
					this.ReceiveMessage("packageInfo", Package);
					await Respond(await this.ReceiveRequest(), Data, Data.Length);
				});

				Assert.AreEqual(EventType.Warning, Event.Type);
				Assert.Contains("invalid signature", Event.Message);
			}
			else
			{
				Task<string> Download = this.softwareClient.DownloadPackageAsync(Package);
				await Respond(await this.ReceiveRequest(), Data, Data.Length);

				GenericException Error = await Assert.ThrowsExactlyAsync<GenericException>(() => Download.WaitAsync(timeout));
				Assert.Contains("invalid signature", Error.Message);
			}

			this.AssertSaved(Waiting);
			Assert.IsEmpty(this.retries);
			Assert.IsFalse(Downloaded);
		}

		/// <summary>
		/// The new version is a temporary file while it is being validated. The version that is waiting to be installed is replaced afterwards.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task SoftwareUpdate_Test_06_NewVersion(bool Announced)
		{
			byte[] Waiting = this.SaveWaitingPackage();
			byte[] Data = RandomNumberGenerator.GetBytes(1000000);
			Package Package = this.GetPackage(Data);
			TaskCompletionSource<string> Validating = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource<string> Downloaded = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Accept = new(TaskCreationOptions.RunContinuationsAsynchronously);
			Task<string> Download;

			this.softwareClient.OnSoftwareValidation += (_, e) =>
			{
				Validating.TrySetResult(e.LocalFileName);
				return Accept.Task;
			};

			this.softwareClient.OnSoftwareDownloaded += (_, e) =>
			{
				Downloaded.TrySetResult(e.LocalFileName);
				return Task.CompletedTask;
			};

			if (Announced)
			{
				this.ReceiveMessage("packageInfo", Package);
				Download = Downloaded.Task;
			}
			else
				Download = this.softwareClient.DownloadPackageAsync(Package);

			await Respond(await this.ReceiveRequest(), Data, Data.Length);

			string TemporaryFileName = await Validating.Task.WaitAsync(timeout);
			Assert.AreEqual(PackageName, Path.GetFileName(TemporaryFileName));
			Assert.AreSequenceEqual(Data, await File.ReadAllBytesAsync(TemporaryFileName));
			Assert.AreSequenceEqual(Waiting, await File.ReadAllBytesAsync(Path.Combine(this.packageFolder, PackageName)));

			Accept.SetResult();

			Assert.AreEqual(Path.Combine(this.packageFolder, PackageName), await Download.WaitAsync(timeout));
			this.AssertSaved(Data);
			Assert.IsEmpty(this.retries);
		}

		/// <summary>
		/// If there are several event handlers, all of them must accept the package.
		/// </summary>
		[TestMethod]
		public async Task SoftwareUpdate_Test_07_SeveralEventHandlers()
		{
			byte[] Waiting = this.SaveWaitingPackage();
			byte[] Data = RandomNumberGenerator.GetBytes(1000);

			this.softwareClient.OnSoftwareValidation += async (_, _) =>
			{
				await Task.Yield();
				throw new Exception("Invalid signature.");
			};

			this.softwareClient.OnSoftwareValidation += (_, _) => Task.CompletedTask;

			Event Event = await GetEvent(PackageName, async () =>
			{
				this.ReceiveMessage("packageInfo", this.GetPackage(Data));
				await Respond(await this.ReceiveRequest(), Data, Data.Length);
			});

			Assert.Contains("invalid signature", Event.Message);
			this.AssertSaved(Waiting);
		}

		/// <summary>
		/// The names of packages come from the server. They must not refer to files in other folders, or to other packages.
		/// </summary>
		[TestMethod]
		[DataRow("../Other.package")]
		[DataRow("..\\Other.package")]
		[DataRow("Folder/Other.package")]
		[DataRow("TEST~1.PAC")]         // In Windows, this is also the name of Test.package.
		[DataRow(PackageName + " ")]    // And this.
		[DataRow("")]
		public async Task SoftwareUpdate_Test_08_InvalidFileName(string FileName)
		{
			byte[] Waiting = this.SaveWaitingPackage();
			Package Package = this.GetPackage([1, 2, 3]);

			Package.FileName = FileName;

			GenericException Error = await Assert.ThrowsExactlyAsync<GenericException>(() => this.softwareClient.DownloadPackageAsync(Package).WaitAsync(timeout));
			Assert.Contains("Invalid file name", Error.Message);

			Assert.IsFalse(this.webServer.Pending(), "The file was requested.");
			this.AssertSaved(Waiting);
			Assert.IsEmpty(this.retries);
		}

		/// <summary>
		/// The server can delete packages, but not other files.
		/// </summary>
		[TestMethod]
		[DataRow(PackageName, true)]
		[DataRow("../XmppSoftwareUpdateTests.txt", false)]
		[DataRow("..\\XmppSoftwareUpdateTests.txt", false)]
		public async Task SoftwareUpdate_Test_09_Deleted(string FileName, bool Deleted)
		{
			string OtherFileName = this.packageFolder + ".txt";
			byte[] Waiting = this.SaveWaitingPackage();
			Package Package = this.GetPackage(Waiting);
			TaskCompletionSource<string> DeletedFile = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Package.FileName = FileName;
			await File.WriteAllTextAsync(OtherFileName, "Test");

			this.softwareClient.OnDownloadedSoftwareDeleted += (_, e) =>
			{
				DeletedFile.TrySetResult(e.LocalFileName);
				return Task.CompletedTask;
			};

			try
			{
				if (Deleted)
				{
					this.ReceiveMessage("packageDeleted", Package);

					Assert.AreEqual(Path.Combine(this.packageFolder, PackageName), await DeletedFile.Task.WaitAsync(timeout));
					Assert.IsEmpty(Directory.GetFileSystemEntries(this.packageFolder));
				}
				else
				{
					Event Event = await GetEvent(FileName, () =>
					{
						this.ReceiveMessage("packageDeleted", Package);
						return Task.CompletedTask;
					});

					Assert.AreEqual(EventType.Warning, Event.Type);
					Assert.Contains("Invalid file name", Event.Message);
					this.AssertSaved(Waiting);
				}

				Assert.IsTrue(File.Exists(OtherFileName));
			}
			finally
			{
				File.Delete(OtherFileName);
			}
		}

		/// <summary>
		/// Versions can be downloaded at the same time. They must not be mixed up, and only those that are valid can replace the one that is waiting.
		/// </summary>
		[TestMethod]
		public async Task SoftwareUpdate_Test_10_AtTheSameTime()
		{
			byte[][] Versions = new byte[10][];
			Task<string>[] Downloads = new Task<string>[Versions.Length];
			int i;

			this.SaveWaitingPackage();
			this.softwareClient.OnSoftwareValidation += ValidateSignature;

			for (i = 0; i < Versions.Length; i++)
				Versions[i] = RandomNumberGenerator.GetBytes(1000000);

			for (i = 0; i < Versions.Length; i++)
			{
				Package Package = this.GetPackage(Versions[i]);
				Package.Url = Package.Url.Replace(PackageName, i.ToString());

				if (!IsValidVersion(i))
					Package.Signature = SHA256.HashData(Versions[0]);

				Downloads[i] = this.softwareClient.DownloadPackageAsync(Package);
			}

			Task Done = Task.WhenAll(Downloads);
			await this.RespondUntil(Done, Versions);

			for (i = 0; i < Versions.Length; i++)
				Assert.AreEqual(IsValidVersion(i), Downloads[i].IsCompletedSuccessfully, "Version " + i.ToString());

			byte[] Saved = await File.ReadAllBytesAsync(Path.Combine(this.packageFolder, PackageName));
			i = Array.FindIndex(Versions, Version => Version.AsSpan().SequenceEqual(Saved));

			Assert.IsTrue(i >= 0 && IsValidVersion(i), "Saved version: " + i.ToString());
			this.AssertSaved(Versions[i]);
		}

		private static bool IsValidVersion(int i) => i % 2 == 0;

		/// <summary>
		/// If the application ends while a package is being validated, the temporary file remains. It is deleted by a later download. Folders
		/// that can be in use, or that have been created by someone else, are not deleted.
		/// </summary>
		[TestMethod]
		public async Task SoftwareUpdate_Test_11_InterruptedValidation()
		{
			byte[] Data = RandomNumberGenerator.GetBytes(1000);
			string Interrupted = this.CreateFolder("Download." + Guid.NewGuid().ToString("N"), 25);
			string InUse = this.CreateFolder("Download." + Guid.NewGuid().ToString("N"), 23);
			string Other1 = this.CreateFolder("Download", 25);
			string Other2 = this.CreateFolder("Download.Other", 25);
			Task<string> Download = this.softwareClient.DownloadPackageAsync(this.GetPackage(Data));

			await Respond(await this.ReceiveRequest(), Data, Data.Length);
			await AssertDownloaded(Download, Data, null);

			string[] Folders = Directory.GetDirectories(this.packageFolder);
			Assert.DoesNotContain(Interrupted, Folders);
			Assert.Contains(InUse, Folders);
			Assert.Contains(Other1, Folders);
			Assert.Contains(Other2, Folders);
			Assert.HasCount(3, Folders);
		}

		private string CreateFolder(string Name, int AgeHours)
		{
			string Folder = Path.Combine(this.packageFolder, Name);

			Directory.CreateDirectory(Folder);
			File.WriteAllText(Path.Combine(Folder, PackageName), "Test");
			Directory.SetLastWriteTimeUtc(Folder, DateTime.UtcNow.AddHours(-AgeHours));

			return Folder;
		}

		private byte[] SaveWaitingPackage()
		{
			byte[] Data = RandomNumberGenerator.GetBytes(500000);
			File.WriteAllBytes(Path.Combine(this.packageFolder, PackageName), Data);
			return Data;
		}

		/// <summary>
		/// Checks the contents of the package in the folder, and that there are no temporary files.
		/// </summary>
		private void AssertSaved(byte[] Data)
		{
			string FileName = Path.Combine(this.packageFolder, PackageName);

			Assert.AreSequenceEqual(Data, File.ReadAllBytes(FileName));
			Assert.AreSequenceEqual(new string[] { FileName }, Directory.GetFileSystemEntries(this.packageFolder));
		}

		/// <summary>
		/// In these tests, a signature is a hash of the file.
		/// </summary>
		private static async Task ValidateSignature(object Sender, PackageFileEventArgs e)
		{
			using FileStream Data = File.OpenRead(e.LocalFileName);

			if (!(await SHA256.HashDataAsync(Data)).AsSpan().SequenceEqual(e.Package.Signature))
				throw new Exception("Invalid signature.");
		}

		/// <summary>
		/// Processes a message in the same way as if it had been received from the server.
		/// </summary>
		private void ReceiveMessage(string LocalName, Package Package)
		{
			XmlDocument Message = new();

			Message.LoadXml("<message from='" + ComponentAddress + "'><" + LocalName + " xmlns='" + SoftwareUpdateClient.NamespaceSoftwareUpdatesCurrent +
				"' fileName='" + XML.Encode(Package.FileName) + "' url='" + XML.Encode(Package.Url) + "' signature='" + Convert.ToBase64String(Package.Signature) +
				"' bytes='" + Package.Bytes.ToString() + "'/></message>");

			this.client.ProcessMessage(new MessageEventArgs(this.client, Message.DocumentElement));
		}

		private static async Task<Event> GetEvent(string FileName, Func<Task> Action)
		{
			PackageEventSink Sink = new(FileName);

			Log.Register(Sink);
			try
			{
				await Action();
				return await Sink.Logged.WaitAsync(timeout);
			}
			finally
			{
				Log.Unregister(Sink);
			}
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
				Signature = SHA256.HashData(Data),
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

		/// <summary>
		/// Responds to all requests for versions of a package, until the downloads have ended.
		/// </summary>
		private async Task RespondUntil(Task Done, byte[][] Versions)
		{
			while (true)
			{
				Task<Socket> Accept = this.webServer.AcceptSocketAsync();

				if (await Task.WhenAny(Accept, Done).WaitAsync(timeout) == Done)
					break;

				NetworkStream Connection = new(await Accept, true);
				byte[] Buffer = new byte[65536];
				int NrBytes = await Connection.ReadAsync(Buffer).AsTask().WaitAsync(timeout);
				string Version = Encoding.ASCII.GetString(Buffer, 0, NrBytes).Split('/', ' ')[2];    // GET /Version HTTP/1.1
				byte[] Data = Versions[int.Parse(Version)];

				_ = Respond(Connection, Data, Data.Length);
			}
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
		/// Waits for an event about a package to be logged.
		/// </summary>
		private class PackageEventSink(string FileName) : EventSink(nameof(PackageEventSink))
		{
			private readonly TaskCompletionSource<Event> logged = new(TaskCreationOptions.RunContinuationsAsynchronously);

			public Task<Event> Logged => this.logged.Task;

			public override Task Queue(Event Event)
			{
				if (Event.Object == FileName)
					this.logged.TrySetResult(Event);

				return Task.CompletedTask;
			}
		}
	}
}
