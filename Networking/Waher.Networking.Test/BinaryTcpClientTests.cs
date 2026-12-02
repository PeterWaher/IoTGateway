using System.Net;
using System.Net.Sockets;

namespace Waher.Networking.Test
{
	[TestClass]
	public sealed class BinaryTcpClientTests
	{
		[TestMethod]
		public async Task Test_01_SendAfterQueueEmpty()
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			using TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			await using BinaryTcpClient Client = new(false);
			int Port = ((IPEndPoint)Listener.LocalEndpoint).Port;
			Assert.IsTrue(await Client.ConnectAsync(IPAddress.Loopback, Port, true).WaitAsync(Timeout.Token));
			using TcpClient Peer = await Listener.AcceptTcpClientAsync(Timeout.Token);

			TaskFactory Writer = new(new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler);
			TaskCompletionSource Resume = new(TaskCreationOptions.RunContinuationsAsynchronously);
			Task<bool[]>? Queued = null;
			Client.OnSent += (Sender, ConstantBuffer, Buffer, Offset, Count) =>
				Buffer[Offset] == 2 ? Resume.Task : Task.CompletedTask;
			Client.OnWriteQueueEmpty += (Sender, e) =>
			{
				Client.OnWriteQueueEmptyClear();
				Queued = Task.WhenAll(Client.SendAsync(true, new byte[] { 2 }),
					Client.SendAsync(true, new byte[] { 3 }));

				// Resume the second send after the first send loop has left its empty-queue handler.
				_ = Writer.StartNew(Resume.SetResult);
				return Task.CompletedTask;
			};

			Assert.IsTrue(await Writer.StartNew(() => Client.SendAsync(true, new byte[] { 1 }))
				.Unwrap().WaitAsync(Timeout.Token));
			await Resume.Task.WaitAsync(Timeout.Token);
			Assert.IsNotNull(Queued);
			CollectionAssert.AreEqual(new bool[] { true, true }, await Queued.WaitAsync(Timeout.Token));

			byte[] Received = new byte[3];
			await Peer.GetStream().ReadExactlyAsync(Received, Timeout.Token);
			CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, Received);
		}
	}
}
