using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Waher.Networking.MQTT.Test
{
	/// <summary>
	/// Tests how connections are closed and replaced, using a minimal server on the local machine.
	/// </summary>
	[TestClass]
	public sealed class MqttDisconnectTests
	{
		private readonly ConcurrentQueue<Exception> errors = new();
		private CancellationTokenSource timeout;
		private TcpListener listener;
		private MqttClient client;

		[TestInitialize]
		public void TestInitialize()
		{
			this.timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
			this.listener = new TcpListener(IPAddress.Loopback, 0);
			this.listener.Start();

			this.client = new MqttClient("127.0.0.1", ((IPEndPoint)this.listener.LocalEndpoint).Port, false, string.Empty, string.Empty);
			this.client.OnError += (_, ex) =>
			{
				this.errors.Enqueue(ex);
				return Task.CompletedTask;
			};
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			await this.client.DisposeAsync();
			this.listener.Dispose();
			this.timeout.Dispose();
		}

		[TestMethod]
		public async Task Test_01_Disconnect()
		{
			using TcpClient Peer = await this.AcceptConnection();
			await this.AcceptClient(Peer);

			await this.client.DisposeAsync();

			Assert.AreEqual("E000", await this.ReadToEnd(Peer), "DISCONNECT without content expected.");
			await this.AssertState(MqttState.Offline);
		}

		[TestMethod]
		public async Task Test_02_Reconnect()
		{
			TcpClient Peer = await this.AcceptConnection();
			await this.AcceptClient(Peer);

			for (int i = 0; i < 10; i++)
			{
				Task Reconnected = this.client.Reconnect();

				Assert.AreEqual("E000", await this.ReadToEnd(Peer), "DISCONNECT without content expected.");
				Peer.Dispose();

				Peer = await this.AcceptConnection();
				await this.AcceptClient(Peer);
				await Reconnected;
			}

			await this.AssertState(MqttState.Connected);
			Peer.Dispose();
		}

		[TestMethod]
		public async Task Test_03_ReconnectWhilePublishing()
		{
			TcpClient Peer = await this.AcceptConnection();
			await this.AcceptClient(Peer);

			using CancellationTokenSource Stop = new();
			Task Publisher = Task.Run(async () =>
			{
				byte[] Data = Encoding.UTF8.GetBytes("Hello");

				while (!Stop.IsCancellationRequested)
				{
					await this.client.PUBLISH("Test", MqttQualityOfService.AtMostOnce, false, Data);
					await Task.Yield();
				}
			});

			for (int i = 0; i < 10; i++)
			{
				Task Reconnected = this.client.Reconnect();

				Assert.Contains("E000", await this.ReadToEnd(Peer), "DISCONNECT expected.");
				Peer.Dispose();

				Peer = await this.AcceptConnection();       // Checks that CONNECT is the first packet.
				await this.AcceptClient(Peer);
				await Reconnected;
			}

			Stop.Cancel();
			await Publisher;

			await this.AssertState(MqttState.Connected);
			Peer.Dispose();
		}

		[TestMethod]
		public async Task Test_04_DisconnectBeforeAccepted()
		{
			using TcpClient Peer = await this.AcceptConnection();

			await this.client.DisposeAsync();

			Assert.AreEqual("E000", await this.ReadToEnd(Peer), "Without DISCONNECT, the server publishes the last will.");
			await this.AssertState(MqttState.Offline);
		}

		[TestMethod]
		public async Task Test_05_DisconnectBeforeConnected()
		{
			await this.client.DisposeAsync();
			await this.AssertState(MqttState.Offline);

			if (this.listener.Pending())
			{
				using TcpClient Peer = await this.listener.AcceptTcpClientAsync(this.timeout.Token);
				await this.ReadToEnd(Peer);     // Times out, if the connection is not closed.
			}
		}

		private async Task<TcpClient> AcceptConnection()
		{
			TcpClient Peer = await this.listener.AcceptTcpClientAsync(this.timeout.Token);
			NetworkStream Stream = Peer.GetStream();
			byte[] Header = new byte[2];

			await Stream.ReadExactlyAsync(Header, this.timeout.Token);
			Assert.AreEqual(0x10, Header[0], "CONNECT expected.");
			await Stream.ReadExactlyAsync(new byte[Header[1]], this.timeout.Token);

			return Peer;
		}

		private async Task AcceptClient(TcpClient Peer)
		{
			await Peer.GetStream().WriteAsync(new byte[] { 0x20, 2, 0, 0 }, this.timeout.Token);    // CONNACK

			while (this.client.State != MqttState.Connected)
				await Task.Delay(1, this.timeout.Token);
		}

		private async Task<string> ReadToEnd(TcpClient Peer)
		{
			NetworkStream Stream = Peer.GetStream();
			StringBuilder Received = new();
			byte[] Buffer = new byte[4096];
			int NrRead;

			while ((NrRead = await Stream.ReadAsync(Buffer, this.timeout.Token)) > 0)
			{
				Received.Append(Convert.ToHexString(Buffer, 0, NrRead));

				if (Received.ToString().EndsWith("E000"))
					Peer.Client.Shutdown(SocketShutdown.Send);      // Servers close the connection after DISCONNECT.
			}

			return Received.ToString();
		}

		private async Task AssertState(MqttState Expected)
		{
			await Task.Delay(200);      // Errors on closed connections are reported late.

			Assert.AreEqual(Expected, this.client.State);
			Assert.IsEmpty(this.errors, "Error reported: " + (this.errors.TryPeek(out Exception ex) ? ex.ToString() : string.Empty));
		}
	}
}
