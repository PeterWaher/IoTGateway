using System.Buffers.Binary;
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

		/// <summary>
		/// A packet is sent by the thread that reads from the connection, if the packet is queued while that thread is
		/// sending something else. The method that sent the packet must not continue on that thread. If it does, and it waits
		/// for an answer, the answer is never read.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_02_WaitForAnswerAfterSend(bool Flush)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			using TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			await using BinaryTcpClient Client = new(false);
			using ManualResetEventSlim Sending = new(false);
			using ManualResetEventSlim Queued = new(false);
			using ManualResetEventSlim Answered = new(false);

			Client.OnReceived += async (Sender, ConstantBuffer, Buffer, Offset, Count) =>
			{
				if (Buffer[Offset] == 1)
					await Client.SendAsync(true, new byte[] { 2 });
				else
					Answered.Set();

				return true;
			};

			Client.OnSent += (Sender, ConstantBuffer, Buffer, Offset, Count) =>
			{
				if (Buffer[Offset] == 2)
				{
					Sending.Set();
					Queued.Wait(Timeout.Token);
				}

				return Task.CompletedTask;
			};

			int Port = ((IPEndPoint)Listener.LocalEndpoint).Port;
			Assert.IsTrue(await Client.ConnectAsync(IPAddress.Loopback, Port).WaitAsync(Timeout.Token));
			using TcpClient Peer = await Listener.AcceptTcpClientAsync(Timeout.Token);
			NetworkStream Stream = Peer.GetStream();
			byte[] Received = new byte[2];

			await Stream.WriteAsync(new byte[] { 1 }, Timeout.Token);
			Sending.Wait(Timeout.Token);

			async Task<bool> SendAndWait()
			{
				Task<bool> Sent = Client.SendAsync(true, new byte[] { 3 });
				await (Flush ? Client.FlushAsync() : Sent);
				return Answered.Wait(3000);
			}

			Task<bool> Result = SendAndWait();
			Queued.Set();

			await Stream.ReadExactlyAsync(Received, Timeout.Token);
			CollectionAssert.AreEqual(new byte[] { 2, 3 }, Received);
			await Stream.WriteAsync(new byte[] { 4 }, Timeout.Token);

			Assert.IsTrue(await Result.WaitAsync(Timeout.Token), "The answer was not read.");
		}

		/// <summary>
		/// Packets are sent in the order they were given to the client, also when they have to wait for room in the output queue.
		/// </summary>
		[TestMethod]
		public async Task Test_03_OrderWhenQueueIsFull()
		{
			const int NrPackets = 500;
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			using TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			await using BinaryTcpClient Client = new(false)
			{
				MaxOutputQueueSize = 16
			};
			using ManualResetEventSlim Sending = new(false);
			using ManualResetEventSlim AllGiven = new(false);

			Client.OnSent += (Sender, ConstantBuffer, Buffer, Offset, Count) =>
			{
				Sending.Set();
				AllGiven.Wait(Timeout.Token);
				return Task.CompletedTask;
			};

			int Port = ((IPEndPoint)Listener.LocalEndpoint).Port;
			Assert.IsTrue(await Client.ConnectAsync(IPAddress.Loopback, Port).WaitAsync(Timeout.Token));
			using TcpClient Peer = await Listener.AcceptTcpClientAsync(Timeout.Token);

			Task<bool>[] Sent = new Task<bool>[NrPackets];
			Sent[0] = Task.Run(() => Client.SendAsync(true, ToPacket(0)));
			Sending.Wait(Timeout.Token);

			for (int i = 1; i < NrPackets; i++)
				Sent[i] = Client.SendAsync(true, ToPacket(i));

			AllGiven.Set();

			byte[] Received = new byte[NrPackets * 4];
			await Peer.GetStream().ReadExactlyAsync(Received, Timeout.Token);

			for (int i = 0; i < NrPackets; i++)
				Assert.AreEqual(i, BinaryPrimitives.ReadInt32LittleEndian(Received.AsSpan(i * 4)), "Packets have changed places.");

			foreach (bool Ok in await Task.WhenAll(Sent).WaitAsync(Timeout.Token))
				Assert.IsTrue(Ok);
		}

		private static byte[] ToPacket(int Nr)
		{
			byte[] Packet = new byte[4];
			BinaryPrimitives.WriteInt32LittleEndian(Packet, Nr);
			return Packet;
		}
	}
}
