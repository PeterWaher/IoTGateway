using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Waher.Runtime.Collections;

namespace Waher.Networking.Test
{
	/// <summary>
	/// Tests that the server listens on its port, also after the network has changed. Several changes can be reported at about the same
	/// time, for instance when a computer wakes up from sleep. Also tests that no client is left connected to a server that is closed.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public sealed class BinaryTcpServerTests
	{
		private const int Port = 8092;

		[TestMethod]
		public async Task Test_01_NetworkChange()
		{
			using BinaryTcpServer Server = CreateServer();
			await Server.Open(null, out int NrOpened, out int NrFailed);

			Assert.AreNotEqual(0, NrOpened);
			Assert.AreEqual(0, NrFailed);

			IPAddress[] Addresses = GetAddresses();
			Assert.HasCount(NrOpened, Addresses);

			for (int i = 0; i < 3; i++)
			{
				await Server.NetworkChanged();
				CollectionAssert.AreEquivalent(Addresses, GetAddresses());
			}

			foreach (IPAddress Address in Addresses)
			{
				using TcpClient Client = new(Address.AddressFamily);
				await Client.ConnectAsync(Address, Port);
				await AssertAnswers(Client);
			}
		}

		[TestMethod]
		public async Task Test_02_OverlappingChanges()
		{
			using BinaryTcpServer Server = CreateServer();
			await Server.Open();

			IPAddress[] Addresses = GetAddresses();
			Assert.IsNotEmpty(Addresses);

			for (int i = 0; i < 30; i++)
			{
				Thread[] Threads = new Thread[3];

				for (int j = 0; j < Threads.Length; j++)
				{
					double Delay = j * Random.Shared.NextDouble() * 10;     // Milliseconds. A change takes about 10-20 ms.

					Threads[j] = new Thread(() =>
					{
						Wait(Delay);
						Server.NetworkChanged().Wait();
					});
				}

				foreach (Thread Thread in Threads)
					Thread.Start();

				foreach (Thread Thread in Threads)
					Thread.Join();

				CollectionAssert.AreEquivalent(Addresses, GetAddresses(), "Addresses lost in round " + i.ToString());
			}
		}

		/// <summary>
		/// Clients that are connected are not affected by changes.
		/// </summary>
		[TestMethod]
		public async Task Test_03_ConnectedClients()
		{
			using BinaryTcpServer Server = CreateServer();
			await Server.Open();

			using TcpClient Client = new();
			await Client.ConnectAsync(IPAddress.Loopback, Port);
			await AssertAnswers(Client);

			await Server.NetworkChanged();
			await AssertAnswers(Client);
		}

		/// <summary>
		/// A change in the network does not open the port, if the server is closed.
		/// </summary>
		[TestMethod]
		public async Task Test_04_ClosedServer()
		{
			using BinaryTcpServer Server = CreateServer();

			await Server.NetworkChanged();
			Assert.IsEmpty(GetAddresses(), "The server has not been opened yet.");

			await Server.Open();
			Assert.IsNotEmpty(GetAddresses());

			Server.Close();
			await Server.NetworkChanged();
			Assert.IsEmpty(GetAddresses(), "The server has been closed.");

			await Server.Open(null, out int NrOpened, out int NrFailed);
			Assert.AreEqual(0, NrFailed);
			Assert.HasCount(NrOpened, GetAddresses());
		}

		/// <summary>
		/// The port must be free after the server has been disposed.
		/// </summary>
		[TestMethod]
		public async Task Test_05_DisposedDuringChange()
		{
			for (int i = 0; i < 30; i++)
			{
				BinaryTcpServer Server = CreateServer();
				await Server.Open();

				Thread Thread = new(() => Server.NetworkChanged().Wait());
				Thread.Start();
				Wait(i / 2);

				Server.Dispose();
				Thread.Join();

				Assert.IsEmpty(GetAddresses(), "Port still open in round " + i.ToString());
			}
		}

		/// <summary>
		/// Another program uses the port on one of the addresses for a while.
		/// </summary>
		[TestMethod]
		public async Task Test_06_PortAvailableAgain()
		{
			using TcpListener Other = new(IPAddress.Loopback, Port);
			Other.Start();

			using BinaryTcpServer Server = CreateServer();
			await Server.Open(null, out int NrOpened, out int NrFailed);
			Assert.AreEqual(1, NrFailed);

			Other.Stop();
			await Server.NetworkChanged();
			Assert.HasCount(NrOpened + 1, GetAddresses());

			using TcpClient Client = new();
			await Client.ConnectAsync(IPAddress.Loopback, Port);
			await AssertAnswers(Client);
		}

		/// <summary>
		/// The server can use listeners that have been created before.
		/// </summary>
		[TestMethod]
		public async Task Test_07_ExistingListener()
		{
			TcpListener Existing = new(IPAddress.Loopback, Port);
			Existing.Start();

			using BinaryTcpServer Server = CreateServer();
			ChunkedList<TcpListener> Listeners = [Existing];
			await Server.Open(Listeners, out int NrOpened, out int NrFailed);

			Assert.AreEqual(0, NrFailed);
			Assert.HasCount(NrOpened, GetAddresses());
			Assert.IsEmpty(Listeners);

			using TcpClient Client = new();
			await Client.ConnectAsync(IPAddress.Loopback, Port);
			await AssertAnswers(Client);
		}

		/// <summary>
		/// Connected clients are disconnected, if the server is told to do so.
		/// </summary>
		[TestMethod]
		[DataRow(false, false)]
		[DataRow(false, true)]
		[DataRow(true, false)]
		[DataRow(true, true)]
		public async Task Test_08_Closed(bool Tls, bool CloseConnectedClients)
		{
			using X509Certificate2? Certificate = Tls ? CreateCertificate() : null;
			using BinaryTcpServer Server = CreateServer(Certificate);
			await Server.Open();

			using TcpClient Client = new();
			await Client.ConnectAsync(IPAddress.Loopback, Port);
			Stream Stream = await GetStream(Client, Tls);
			await AssertAnswers(Stream);

			Server.Close(CloseConnectedClients);

			if (CloseConnectedClients)
				await AssertDisconnected(Stream);
			else
				await AssertAnswers(Stream);
		}

		/// <summary>
		/// A client does not have to start the TLS handshake at once.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_09_Closed_Before_TLS_Handshake(bool CloseConnectedClients)
		{
			using X509Certificate2 Certificate = CreateCertificate();
			using BinaryTcpServer Server = CreateServer(Certificate);
			int NrErrors = 0;

			Server.OnTlsUpgradeError += (Sender, e) =>
			{
				Interlocked.Increment(ref NrErrors);
				return Task.CompletedTask;
			};

			await Server.Open();

			using TcpClient Client = new();
			await Client.ConnectAsync(IPAddress.Loopback, Port);
			await Task.Delay(500);      // The server waits for the client.

			Server.Close(CloseConnectedClients);

			if (CloseConnectedClients)
				await AssertDisconnected(Client.GetStream());
			else
				await AssertAnswers(await GetStream(Client, true));

			Assert.AreEqual(0, NrErrors, "The client has not made any error.");
		}

		/// <summary>
		/// The server is closed, while the application decides if it accepts a new client.
		/// </summary>
		[TestMethod]
		[DataRow(false, false)]
		[DataRow(false, true)]
		[DataRow(true, false)]
		[DataRow(true, true)]
		public async Task Test_10_Closed_While_Accepting(bool Tls, bool CloseConnectedClients)
		{
			using X509Certificate2? Certificate = Tls ? CreateCertificate() : null;
			using BinaryTcpServer Server = CreateServer(Certificate);
			TaskCompletionSource Accepting = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource Closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
			int NrConnected = 0;

			Server.OnAccept += (Sender, e) =>
			{
				Accepting.TrySetResult();
				return Closed.Task;
			};

			Server.OnClientConnected += (Sender, e) =>
			{
				Interlocked.Increment(ref NrConnected);
				return Task.CompletedTask;
			};

			await Server.Open();

			using TcpClient Client = new();
			await Client.ConnectAsync(IPAddress.Loopback, Port);
			await Accepting.Task.WaitAsync(TimeSpan.FromSeconds(10));

			Server.Close(CloseConnectedClients);
			Closed.TrySetResult();

			if (CloseConnectedClients)
			{
				await AssertDisconnected(Client.GetStream());
				Assert.AreEqual(0, NrConnected);
			}
			else
			{
				await AssertAnswers(await GetStream(Client, Tls));
				Assert.AreEqual(1, NrConnected);
			}
		}

		/// <summary>
		/// Clients connect at the moment when the server is disposed. All clients that get a connection must be disconnected. A client
		/// that is forgotten waits for an answer, for as long as the process runs.
		/// </summary>
		[TestMethod]
		public async Task Test_11_Disposed_While_Clients_Connect()
		{
			List<Task<Socket?>> Connecting = [];

			for (int i = 0; i < 200; i++)
			{
				BinaryTcpServer Server = CreateServer();
				await Server.Open();

				for (int j = 0; j < 6; j++)
					Connecting.Add(Task.Run(TryConnect));

				Wait(Random.Shared.NextDouble() / 2);
				Server.Dispose();
			}

			Socket[] Clients = [.. (await Task.WhenAll(Connecting)).OfType<Socket>()];
			Assert.AreNotEqual(0, Clients.Length);

			await Task.WhenAll(Clients.Select(async Client =>
			{
				NetworkStream Stream = new(Client, true);

				try
				{
					// If a listening socket is closed at the same moment, Linux can drop a connection without telling the client. The client
					// notices it when it sends something.

					await Stream.WriteAsync(new byte[1]);
				}
				catch (IOException)
				{
					// Already disconnected.
				}

				await AssertDisconnected(Stream);
			}));
		}

		private static async Task<Socket?> TryConnect()
		{
			Socket Client = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			using CancellationTokenSource Timeout = new(200);       // It takes much longer before Windows reports that a port is closed.

			try
			{
				await Client.ConnectAsync(new IPEndPoint(IPAddress.Loopback, Port), Timeout.Token);
				return Client;
			}
			catch (Exception)
			{
				Client.Dispose();
				return null;
			}
		}

		private static X509Certificate2 CreateCertificate()
		{
			using RSA Key = RSA.Create(2048);
			CertificateRequest Request = new("CN=localhost", Key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
			using X509Certificate2 Certificate = Request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));

			return new X509Certificate2(Certificate.Export(X509ContentType.Pfx), (string?)null, X509KeyStorageFlags.Exportable);
		}

		private static async Task<Stream> GetStream(TcpClient Client, bool Tls)
		{
			if (!Tls)
				return Client.GetStream();

			SslStream Stream = new(Client.GetStream(), false, (_, _, _, _) => true);
			await Stream.AuthenticateAsClientAsync("localhost");

			return Stream;
		}

		private static async Task AssertDisconnected(Stream Stream)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));

			try
			{
				Assert.AreEqual(0, await Stream.ReadAsync(new byte[1], Timeout.Token));
			}
			catch (IOException)
			{
				// Reset
			}
			catch (OperationCanceledException)
			{
				Assert.Fail("The client is still connected.");
			}
			finally
			{
				Stream.Dispose();
			}
		}

		private static BinaryTcpServer CreateServer()
		{
			return CreateServer(null);
		}

		private static BinaryTcpServer CreateServer(X509Certificate2? Certificate)
		{
			BinaryTcpServer Server = Certificate is null ? new(true, Port, TimeSpan.FromSeconds(10), false) :
				new(true, Port, TimeSpan.FromSeconds(10), Certificate, false, []);

			Server.OnDataReceived += (Sender, e) =>
			{
				return e.SendAsync(true, new byte[] { (byte)(e.Buffer[e.Offset] + 1) });
			};

			return Server;
		}

		private static Task AssertAnswers(TcpClient Client)
		{
			return AssertAnswers(Client.GetStream());
		}

		private static async Task AssertAnswers(Stream Stream)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			byte[] Answer = new byte[1];

			await Stream.WriteAsync(new byte[] { 1 }, Timeout.Token);
			await Stream.ReadExactlyAsync(Answer, Timeout.Token);
			Assert.AreEqual(2, Answer[0]);
		}

		/// <summary>
		/// Gets the addresses the port is open on.
		/// </summary>
		private static IPAddress[] GetAddresses()
		{
			return [.. IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Where(x => x.Port == Port).Select(x => x.Address)];
		}

		private static void Wait(double Milliseconds)
		{
			Stopwatch Watch = Stopwatch.StartNew();
			while (Watch.Elapsed.TotalMilliseconds < Milliseconds)
				Thread.SpinWait(100);
		}
	}
}