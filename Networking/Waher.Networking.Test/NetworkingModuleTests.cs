using System.Net;
using System.Net.Sockets;

namespace Waher.Networking.Test
{
	/// <summary>
	/// A service can be stopped and started again in the same process, for instance when it is paused and continued.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public sealed class NetworkingModuleTests
	{
		private readonly NetworkingModule module = new();

		/// <summary>
		/// Other tests in the same process communicate.
		/// </summary>
		[TestCleanup]
		public Task Cleanup()
		{
			return this.module.Start();
		}

		[TestMethod]
		public async Task Test_01_StartAfterStop()
		{
			await this.module.Start();
			Assert.IsTrue(NetworkingModule.Running);
			Assert.IsFalse(NetworkingModule.Stopping);

			await this.Stop();
			Assert.IsFalse(NetworkingModule.Running);
			Assert.IsTrue(NetworkingModule.Stopping, "Communication ends after the modules have been stopped.");

			await this.module.Start();
			Assert.IsTrue(NetworkingModule.Running);
			Assert.IsFalse(NetworkingModule.Stopping);
		}

		/// <summary>
		/// Clients and servers can be created before the modules are started.
		/// </summary>
		[TestMethod]
		public async Task Test_02_PrepareStart()
		{
			await this.Stop();

			NetworkingModule.PrepareStart();
			Assert.IsFalse(NetworkingModule.Stopping);
			Assert.IsFalse(NetworkingModule.Running);
		}

		/// <summary>
		/// A client that is created after a restart receives what is sent to it.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_03_ReceiveAfterRestart(bool BeforeModuleStarts)
		{
			await this.Stop();

			if (BeforeModuleStarts)
				NetworkingModule.PrepareStart();
			else
				await this.module.Start();

			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			using TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			await using BinaryTcpClient Client = new(false);
			TaskCompletionSource<byte> Received = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Client.OnReceived += (Sender, ConstantBuffer, Buffer, Offset, Count) =>
			{
				Received.TrySetResult(Buffer[Offset]);
				return Task.FromResult(true);
			};

			int Port = ((IPEndPoint)Listener.LocalEndpoint).Port;
			Assert.IsTrue(await Client.ConnectAsync(IPAddress.Loopback, Port).WaitAsync(Timeout.Token));

			using TcpClient Peer = await Listener.AcceptTcpClientAsync(Timeout.Token);
			await Peer.GetStream().WriteAsync(new byte[] { 1 }, Timeout.Token);

			Assert.AreEqual(1, await Received.Task.WaitAsync(Timeout.Token));
		}

		private async Task Stop()
		{
			await this.module.PrepareStop();
			await this.module.Stop();
		}
	}
}