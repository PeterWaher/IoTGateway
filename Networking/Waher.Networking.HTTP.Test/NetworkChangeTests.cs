using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Tests that the server keeps its ports open when the network changes. Several changes can be reported at about the same
	/// time, for instance when a computer wakes up from sleep.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class NetworkChangeTests
	{
		private const int Port = 8081;

		[TestMethod]
		public async Task Test_01_OverlappingChanges()
		{
			HttpServer Server = new([Port], null, null, true);
			int NrIncomplete = 0;

			try
			{
				Server.Register("/Hello", async (Request, Response) =>
				{
					Response.ContentType = "text/plain";
					await Response.Write("Hello");
				});

				Server.OnNetworkChanged += (Sender, e) =>
				{
					if (Server.OpenHttpPorts.Length != 1)
						Interlocked.Increment(ref NrIncomplete);

					return Task.CompletedTask;
				};

				int NrAddresses = Server.LocalIpAddresses.Length;
				Assert.AreNotEqual(0, NrAddresses);

				for (int i = 0; i < 50; i++)
				{
					Thread[] Threads = new Thread[3];

					for (int j = 0; j < Threads.Length; j++)
					{
						double Delay = j * Random.Shared.NextDouble() * 10;     // Milliseconds. A change takes about 10-20 ms.

						Threads[j] = new Thread(() =>
						{
							Stopwatch Watch = Stopwatch.StartNew();
							while (Watch.Elapsed.TotalMilliseconds < Delay)
								Thread.SpinWait(100);

							Server.NetworkChanged();
						});
					}

					foreach (Thread Thread in Threads)
						Thread.Start();

					foreach (Thread Thread in Threads)
						Thread.Join();

					Assert.HasCount(NrAddresses, Server.LocalIpAddresses, "Addresses lost in round " + i.ToString());
					CollectionAssert.AreEqual(new int[] { Port }, Server.OpenHttpPorts);
				}

				Assert.AreEqual(0, NrIncomplete, "Ports were incomplete when the event was raised.");

				using HttpClient Client = new();
				Assert.AreEqual("Hello", await Client.GetStringAsync("http://localhost:" + Port.ToString() + "/Hello"));
			}
			finally
			{
				await Server.DisposeAsync();
			}
		}

		/// <summary>
		/// Another program uses the port on one of the addresses for a while.
		/// </summary>
		[TestMethod]
		public async Task Test_02_PortAvailableAgain()
		{
			using TcpListener Other = new(IPAddress.Loopback, Port);
			Other.Start();

			HttpServer Server = new([Port], null, null, true);

			try
			{
				Assert.IsEmpty(Server.OpenHttpPorts);

				Server.NetworkChanged();
				Assert.IsEmpty(Server.OpenHttpPorts);

				Other.Stop();

				Server.NetworkChanged();
				CollectionAssert.AreEqual(new int[] { Port }, Server.OpenHttpPorts);
			}
			finally
			{
				await Server.DisposeAsync();
			}
		}

		/// <summary>
		/// The ports must be free after the server has been disposed. If not, they cannot be opened when a service is
		/// started again in the same process.
		/// </summary>
		[TestMethod]
		public async Task Test_03_DisposedDuringChange()
		{
			for (int i = 0; i < 30; i++)
			{
				HttpServer Server = new([Port], null, null, true);
				Thread Thread = new(Server.NetworkChanged);
				Stopwatch Watch = Stopwatch.StartNew();

				Thread.Start();
				while (Watch.Elapsed.TotalMilliseconds < i / 2)
					Thread.SpinWait(100);

				await Server.DisposeAsync();
				Thread.Join();

				foreach (IPEndPoint Endpoint in IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners())
					Assert.AreNotEqual(Port, Endpoint.Port, "Port still open on " + Endpoint.Address.ToString());
			}
		}
	}
}
