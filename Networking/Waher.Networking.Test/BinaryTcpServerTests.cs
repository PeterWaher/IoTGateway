using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Waher.Runtime.Collections;

namespace Waher.Networking.Test
{
	/// <summary>
	/// Tests that the server listens on its port, also after the network has changed. Several changes can be reported at about the same
	/// time, for instance when a computer wakes up from sleep.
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

		private static BinaryTcpServer CreateServer()
		{
			BinaryTcpServer Server = new(true, Port, TimeSpan.FromSeconds(10), false);

			Server.OnDataReceived += (Sender, e) =>
			{
				return e.SendAsync(true, new byte[] { (byte)(e.Buffer[e.Offset] + 1) });
			};

			return Server;
		}

		private static async Task AssertAnswers(TcpClient Client)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			NetworkStream Stream = Client.GetStream();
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