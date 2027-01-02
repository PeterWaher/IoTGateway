using System.Buffers.Binary;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Waher.Networking.Sniffers;
using Waher.Networking.Sniffers.Model;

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

		/// <summary>
		/// Small packets are sent at once, both by a client that connects, and by a client that a server has accepted.
		/// </summary>
		[TestMethod]
		public async Task Test_04_NoDelay()
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			await using BinaryTcpClient Client = new(false);
			Assert.IsTrue(Client.Client.NoDelay, "Not set when created.");

			using TcpClient Accepted = await Connect(Client, Timeout.Token);
			Assert.IsTrue(Client.Client.NoDelay, "Not set when connected.");
			Assert.IsFalse(Accepted.NoDelay, "Already set.");

			await using BinaryTcpClient Server = new(Accepted, false);
			Assert.IsTrue(Server.Client.NoDelay, "Not set when accepted.");
		}

		/// <summary>
		/// A protocol can choose to send fewer packets instead.
		/// </summary>
		[TestMethod]
		public async Task Test_05_NoDelayTurnedOff()
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			await using BinaryTcpClient Client = new(false);
			Client.Client.NoDelay = false;

			using TcpClient Accepted = await Connect(Client, Timeout.Token);
			Assert.IsFalse(Client.Client.NoDelay);

			await using BinaryTcpClient Server = new(Accepted, false);
			Server.Client.NoDelay = false;
			Server.Bind();
			Assert.IsFalse(Server.Client.NoDelay);
		}

		/// <summary>
		/// A connection can be closed before a client is created for it.
		/// </summary>
		[TestMethod]
		public async Task Test_06_ClosedConnection()
		{
			TcpClient Closed = new();
			Closed.Dispose();

			await using BinaryTcpClient Client = new(Closed, false);
			Assert.AreSame(Closed, Client.Client);
		}

		/// <summary>
		/// If events are decoupled, a handler can send another packet on the same connection, and wait for it to be sent.
		/// </summary>
		[TestMethod]
		public async Task Test_07_SendInOnSent()
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			await using BinaryTcpClient Client = new(true);
			using TcpClient Peer = await Connect(Client, Timeout.Token);
			TaskCompletionSource<bool> Sent = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Client.OnSent += async (Sender, ConstantBuffer, Buffer, Offset, Count) =>
			{
				if (Buffer[Offset] == 1)
					Sent.TrySetResult(await Client.SendAsync(true, new byte[] { 2 }));
			};

			Assert.IsTrue(await Client.SendAsync(true, new byte[] { 1 }).WaitAsync(Timeout.Token));
			Assert.IsTrue(await Sent.Task.WaitAsync(Timeout.Token));

			byte[] Received = new byte[2];
			await Peer.GetStream().ReadExactlyAsync(Received, Timeout.Token);
			CollectionAssert.AreEqual(new byte[] { 1, 2 }, Received);
		}

		/// <summary>
		/// Handlers are called in the order packets are sent, also if several threads send at the same time, and a call takes time.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_08_OrderOfOnSent(bool DecoupledEvents)
		{
			const int NrPackets = 400;
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			await using BinaryTcpClient Client = new(DecoupledEvents);
			using TcpClient Peer = await Connect(Client, Timeout.Token);
			List<int> Reported = [];
			int NrActive = 0;
			int MaxActive = 0;

			Client.OnSent += async (Sender, ConstantBuffer, Buffer, Offset, Count) =>
			{
				int Nr = BinaryPrimitives.ReadInt32LittleEndian(Buffer.AsSpan(Offset));
				if (Nr % 50 == 0)
					Thread.Sleep(1);

				lock (Reported)
				{
					Reported.Add(Nr);
					MaxActive = Math.Max(MaxActive, ++NrActive);
				}

				await Task.Yield();

				lock (Reported)
				{
					NrActive--;
				}
			};

			Task<bool>[] Sent = new Task<bool>[NrPackets];
			Parallel.For(0, NrPackets, i => Sent[i] = Client.SendAsync(true, ToPacket(i)));
			await Task.WhenAll(Sent).WaitAsync(Timeout.Token);

			byte[] Received = new byte[NrPackets * 4];
			await Peer.GetStream().ReadExactlyAsync(Received, Timeout.Token);

			lock (Reported)
			{
				Assert.HasCount(NrPackets, Reported);

				for (int i = 0; i < NrPackets; i++)
				{
					Assert.AreEqual(BinaryPrimitives.ReadInt32LittleEndian(Received.AsSpan(i * 4)), Reported[i],
						"Handlers were not called in the order packets were sent.");
				}

				if (!DecoupledEvents)
					Assert.AreEqual(1, MaxActive, "A handler was called before the previous call had completed.");
			}
		}

		/// <summary>
		/// A handler that removes itself is not called again, even if there are more packets to send.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_09_RemoveHandlerInOnSent(bool DecoupledEvents)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			await using BinaryTcpClient Client = new(DecoupledEvents);
			using TcpClient Peer = await Connect(Client, Timeout.Token);
			int NrCalls = 0;

			Task Once(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
			{
				Thread.Sleep(20);
				Client.OnSent -= Once;
				Interlocked.Increment(ref NrCalls);
				return Task.CompletedTask;
			}

			Client.OnSent += Once;

			Task<bool>[] Sent = new Task<bool>[10];
			for (int i = 0; i < Sent.Length; i++)
				Sent[i] = Client.SendAsync(true, ToPacket(i));

			await Task.WhenAll(Sent).WaitAsync(Timeout.Token);
			Assert.AreEqual(1, Volatile.Read(ref NrCalls));
		}

		/// <summary>
		/// If events are not decoupled, the client waits for the handler before it reports the packet as sent, and before it sends
		/// the next one. If events are decoupled, it does not wait.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_10_WaitForOnSent(bool DecoupledEvents)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			await using BinaryTcpClient Client = new(DecoupledEvents);
			using TcpClient Peer = await Connect(Client, Timeout.Token);
			NetworkStream Stream = Peer.GetStream();
			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);
			byte[] Received = new byte[2];

			Client.OnSent += (Sender, ConstantBuffer, Buffer, Offset, Count) => Continue.Task;

			Task<bool[]> Sent = Task.WhenAll(
				Client.SendAsync(true, new byte[] { 1 }),
				Client.SendAsync(true, new byte[] { 2 }));

			try
			{
				if (DecoupledEvents)
					CollectionAssert.AreEqual(new bool[] { true, true }, await Sent.WaitAsync(Timeout.Token));
				else
				{
					await Stream.ReadExactlyAsync(Received.AsMemory(0, 1), Timeout.Token);
					await Task.Delay(200, Timeout.Token);

					Assert.IsFalse(Sent.IsCompleted, "The client did not wait for the handler.");
					Assert.AreEqual(0, Peer.Available, "The next packet was sent before the handler had completed.");
				}
			}
			finally
			{
				Continue.SetResult();
			}

			CollectionAssert.AreEqual(new bool[] { true, true }, await Sent.WaitAsync(Timeout.Token));

			int NrRead = DecoupledEvents ? 0 : 1;
			await Stream.ReadExactlyAsync(Received.AsMemory(NrRead), Timeout.Token);
			CollectionAssert.AreEqual(new byte[] { 1, 2 }, Received);
		}

		/// <summary>
		/// An exception in a handler is reported to sniffers, and does not stop the connection.
		/// </summary>
		[TestMethod]
		[DataRow(false, false)]
		[DataRow(false, true)]
		[DataRow(true, false)]
		[DataRow(true, true)]
		public async Task Test_11_ExceptionInOnSent(bool DecoupledEvents, bool AfterWaiting)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			InMemorySniffer Sniffer = new("Exceptions");
			await using BinaryTcpClient Client = new(DecoupledEvents, Sniffer);
			using TcpClient Peer = await Connect(Client, Timeout.Token);

			Client.OnSent += async (Sender, ConstantBuffer, Buffer, Offset, Count) =>
			{
				if (AfterWaiting)
					await Task.Delay(10);

				throw new InvalidOperationException("Exception in handler.");
			};

			for (byte i = 1; i <= 2; i++)
				Assert.IsTrue(await Client.SendAsync(true, new byte[] { i }).WaitAsync(Timeout.Token));

			byte[] Received = new byte[2];
			await Peer.GetStream().ReadExactlyAsync(Received, Timeout.Token);
			CollectionAssert.AreEqual(new byte[] { 1, 2 }, Received);

			while (Sniffer.ToArray().Count(Event => Event is SnifferException) < 2)
				await Task.Delay(10, Timeout.Token);
		}

		/// <summary>
		/// A small packet does not pass a larger one that waits for room in the output queue, even if there is room for the small one. It
		/// only does so if it has priority.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_12_OrderOfDifferentSizes(bool Priority)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			await using BinaryTcpClient Client = new(false)
			{
				MaxOutputQueueSize = 4
			};
			using TcpClient Peer = await Connect(Client, Timeout.Token);
			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Client.OnSent += (Sender, ConstantBuffer, Buffer, Offset, Count) => Continue.Task;

			Task<bool[]> Sent = Task.WhenAll(
				Client.SendAsync(true, new byte[] { 1 }),
				Client.SendAsync(true, new byte[] { 2, 2 }),
				Client.SendAsync(true, new byte[] { 3, 3, 3 }),
				Client.SendAsync(true, new byte[] { 4 }, Priority));

			Continue.SetResult();

			byte[] Received = new byte[7];
			await Peer.GetStream().ReadExactlyAsync(Received, Timeout.Token);

			CollectionAssert.AreEqual(Priority ? new byte[] { 1, 4, 2, 2, 3, 3, 3 } : new byte[] { 1, 2, 2, 3, 3, 3, 4 }, Received);
			CollectionAssert.AreEqual(new bool[] { true, true, true, true }, await Sent.WaitAsync(Timeout.Token));
		}

		/// <summary>
		/// If the connection is closed, everybody is told that their packets were not sent, also those waiting for room in the output queue.
		/// </summary>
		[TestMethod]
		public async Task Test_13_CloseWhenQueueIsFull()
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			await using BinaryTcpClient Client = new(false)
			{
				MaxOutputQueueSize = 4
			};
			using TcpClient Peer = await Connect(Client, Timeout.Token);
			TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);
			List<string> Reported = [];

			Client.OnSent += (Sender, ConstantBuffer, Buffer, Offset, Count) => Continue.Task;

			Task<bool[]> Sent = Task.WhenAll(Enumerable.Range(1, 5).Select(i => Client.SendAsync(true, new byte[i], (Sender, e) =>
			{
				lock (Reported)
				{
					Reported.Add(e.State + ": " + e.Ok);
				}

				return Task.CompletedTask;
			}, i)));

			await Client.DisposeAsync();
			Continue.SetResult();

			CollectionAssert.AreEqual(new bool[] { true, false, false, false, false }, await Sent.WaitAsync(Timeout.Token));

			while (true)
			{
				lock (Reported)
				{
					if (Reported.Count >= 5)
						break;
				}

				await Task.Delay(10, Timeout.Token);
			}

			CollectionAssert.AreEqual(new string[] { "1: True", "2: False", "3: False", "4: False", "5: False" }, Reported);
		}

		/// <summary>
		/// A client can stop reading and encrypt the connection, for instance when a mail server has accepted a STARTTLS command. If this cancels
		/// a read operation, the socket says it is not connected, although the connection still works.
		/// </summary>
		[TestMethod]
		public async Task Test_14_EncryptionAfterPause()
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			using RSA Key = RSA.Create(2048);
			using X509Certificate2 SelfSigned = new CertificateRequest("CN=localhost", Key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1).
				CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
			using X509Certificate2 Certificate = new(SelfSigned.Export(X509ContentType.Pfx));

			await using BinaryTcpClient Client = new(false);
			using TcpClient Peer = await Connect(Client, Timeout.Token);
			await using SslStream Server = new(Peer.GetStream());
			TaskCompletionSource<byte> Received = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Client.OnReceived += (Sender, ConstantBuffer, Buffer, Offset, Count) => Task.FromResult(Received.TrySetResult(Buffer[Offset]));

			await Task.Delay(100, Timeout.Token);	// The client now waits for data.
			await Client.PauseReading().WaitAsync(Timeout.Token);

			await Task.WhenAll(Server.AuthenticateAsServerAsync(Certificate),
				Client.UpgradeToTlsAsClient(null, SslProtocols.Tls12, true)).WaitAsync(Timeout.Token);

			Assert.EndsWith(":" + ((IPEndPoint)Peer.Client.LocalEndPoint!).Port.ToString(), Client.RemoteEndPoint);

			Client.Continue();
			await Server.WriteAsync(new byte[] { 1 }, Timeout.Token);
			Assert.AreEqual(1, await Received.Task.WaitAsync(Timeout.Token));

			byte[] Answer = new byte[1];
			Assert.IsTrue(await Client.SendAsync(true, new byte[] { 2 }).WaitAsync(Timeout.Token));
			await Server.ReadExactlyAsync(Answer, Timeout.Token);
			Assert.AreEqual(2, Answer[0]);
		}

		private static async Task<TcpClient> Connect(BinaryTcpClient Client, CancellationToken Cancel)
		{
			using TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			int Port = ((IPEndPoint)Listener.LocalEndpoint).Port;
			Assert.IsTrue(await Client.ConnectAsync(IPAddress.Loopback, Port).WaitAsync(Cancel));

			return await Listener.AcceptTcpClientAsync(Cancel);
		}
		private static byte[] ToPacket(int Nr)
		{
			byte[] Packet = new byte[4];
			BinaryPrimitives.WriteInt32LittleEndian(Packet, Nr);
			return Packet;
		}
	}
}
