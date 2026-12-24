using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Waher.Events;
using Waher.Networking.E2ee;
using Waher.Security;
using Waher.Security.ChaChaPoly.E2EE;
using Waher.Security.E2EE;
using Waher.Security.EllipticCurves.E2EE;

namespace Waher.Networking.Test
{
	/// <summary>
	/// Tests that messages can be sent over the End-to-End encryption layer from several threads at
	/// the same time, and without waiting for previous messages to be sent. The recipient only
	/// accepts messages in the order they were encrypted.
	/// </summary>
	[TestClass]
	public sealed class E2eeParallelSendTests
	{
		private static readonly byte[] sharedSecret = RandomNumberGenerator.GetBytes(32);
		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		[TestMethod]
		[DataRow(typeof(Aes256), false)]
		[DataRow(typeof(Aes256), true)]
		[DataRow(typeof(ChaCha20), false)]
		[DataRow(typeof(ChaCha20), true)]
		[DataRow(typeof(AeadChaCha20Poly1305), false)]
		public async Task Test_01_SeveralThreads(Type SymmetricCipher, bool SignedTransfers)
		{
			// Both parties send 60 messages from each one of 8 threads, at the same time.
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect(Transport1, Transport2,
				SymmetricCipher, SignedTransfers);
			string[][] Threads = [.. Enumerable.Range(0, 8).Select(_ => CreateMessages(60))];
			Inbox Inbox1 = new(Initiator, 8 * 60);
			Inbox Inbox2 = new(Responder, 8 * 60);

			await Task.WhenAll(SendAll(Initiator), SendAll(Responder));

			foreach (Inbox Inbox in new Inbox[] { Inbox1, Inbox2 })
			{
				string[] Received = await Inbox.GetMessages();

				foreach (string[] Messages in Threads)
					CollectionAssert.AreEqual(Messages, Received.Where(Messages.Contains).ToArray());
			}

			async Task SendAll(E2eeLayer Sender)
			{
				int NrBinary = 0;
				int NrText = 0;
				int NrCallbacks = 0;

				Sender.OnSent += (_, _, _, _, _) =>
				{
					Interlocked.Increment(ref NrBinary);
					return Task.CompletedTask;
				};

				Sender.OnTextSent += (_, _) =>
				{
					Interlocked.Increment(ref NrText);
					return Task.FromResult(true);
				};

				await Task.WhenAll(Threads.Select(Messages => Task.Run(async () =>
				{
					foreach (string Message in Messages)
					{
						Assert.IsTrue(await Send(Sender, Message, (_, _) =>
						{
							Interlocked.Increment(ref NrCallbacks);
							return Task.CompletedTask;
						}));
					}
				})));

				Assert.AreEqual(8 * 40, NrBinary);
				Assert.AreEqual(8 * 20, NrText);
				Assert.AreEqual(8 * 30, NrCallbacks);
			}
		}

		[TestMethod]
		[DataRow(typeof(Aes256))]
		[DataRow(typeof(ChaCha20))]
		[DataRow(typeof(AeadChaCha20Poly1305))]
		public async Task Test_02_SlowTransport(Type SymmetricCipher)
		{
			// It takes more time to send the first message than the others. They must not overtake it.
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect(Transport1, Transport2, SymmetricCipher);
			string[] Messages = CreateMessages(20);
			Inbox Inbox = new(Responder, Messages.Length);
			int NrBlocks = 0;

			Transport1.BeforeSending = () =>
				Interlocked.Increment(ref NrBlocks) == 1 ? Task.Delay(100) : Task.CompletedTask;

			Task<bool>[] Sending = [.. Messages.Select(Message => Send(Initiator, Message))];

			CollectionAssert.AreEqual(Messages, await Inbox.GetMessages());
			CollectionAssert.DoesNotContain(await Task.WhenAll(Sending), false);
		}

		[TestMethod]
		[DataRow(typeof(Aes256))]
		[DataRow(typeof(ChaCha20))]
		[DataRow(typeof(AeadChaCha20Poly1305))]
		public async Task Test_03_CongestedConnection(Type SymmetricCipher)
		{
			// If the output queue of the TCP client is full, packets that still fit into it are sent
			// before larger packets that do not.
			(BinaryTcpClient Client1, BinaryTcpClient Client2) = await ConnectTcp();
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect(Client1, Client2, SymmetricCipher);

			try
			{
				TaskCompletionSource Continue = new(TaskCreationOptions.RunContinuationsAsynchronously);
				string[] Messages = CreateMessages(200, 40000);
				Inbox Inbox = new(Responder, Messages.Length, Continue.Task);
				Task<bool>[] Sending = [.. Messages.Select(Message => Send(Initiator, Message))];

				Assert.IsFalse(Sending[^1].IsCompleted, "Connection not congested.");
				Continue.SetResult();

				CollectionAssert.AreEqual(Messages, await Inbox.GetMessages());
				CollectionAssert.DoesNotContain(await Task.WhenAll(Sending), false);
			}
			finally
			{
				await Initiator.DisposeAsync();
				await Responder.DisposeAsync();
			}
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task Test_04_DuringNegotiation(bool FromInitiator)
		{
			// A message is sent while the last block of the negotiation is being sent. The last block of
			// the initiator contains the ciphers selected. The last block of the responder is the go ahead.
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			E2eeLayer Initiator = Create(Transport1, true, typeof(Aes256));
			E2eeLayer Responder = Create(Transport2, false, typeof(Aes256));
			E2eeLayer Sender = FromInitiator ? Initiator : Responder;
			Inbox Inbox = new(FromInitiator ? Responder : Initiator, 1);
			string[] Messages = CreateMessages(1);
			Task<bool>? Sending = null;
			int LastBlock = FromInitiator ? 1 : 2;

			(FromInitiator ? Transport1 : Transport2).InTransit = (Packet, Index) =>
			{
				if (Index == LastBlock)
					Sending = Send(Sender, Messages[0]);

				return Packet;
			};

			await E2eeKeyDigestTests.Negotiate(Initiator, Responder);

			CollectionAssert.AreEqual(Messages, await Inbox.GetMessages());
			Assert.IsNotNull(Sending);
			Assert.IsTrue(await Sending);
		}

		[TestMethod]
		[DataRow(false, false)]
		[DataRow(false, true)]
		[DataRow(true, false)]
		[DataRow(true, true)]
		public async Task Test_05_SendFromEvent(bool Tcp, bool Callback)
		{
			// The next message is sent when the previous message has been sent. The event handlers do
			// not wait for it to be sent, as the transport layer waits for the event handlers.
			IBinaryTransportLayer Transport1, Transport2;

			if (Tcp)
				(Transport1, Transport2) = await ConnectTcp();
			else
				(Transport1, Transport2) = MemoryTransport.CreatePair();

			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect(Transport1, Transport2, typeof(Aes256));

			try
			{
				string Method = Callback ? "1" : "0";
				string[] Messages = [.. CreateMessages(100).Select(Message => Method + Message)];
				Inbox Inbox = new(Responder, Messages.Length);
				int NrSent = 0;

				if (!Callback)
					Initiator.OnSent += (_, _, _, _, _) => SendNext();

				await SendNext();

				CollectionAssert.AreEqual(Messages, await Inbox.GetMessages());

				Task SendNext()
				{
					if (NrSent < Messages.Length)
						_ = Send(Initiator, Messages[NrSent++], (_, _) => SendNext());

					return Task.CompletedTask;
				}
			}
			finally
			{
				await Initiator.DisposeAsync();
				await Responder.DisposeAsync();
			}
		}

		[TestMethod]
		public async Task Test_06_Flush()
		{
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			(E2eeLayer Initiator, _) = await Connect(Transport1, Transport2, typeof(Aes256));
			string[] Messages = CreateMessages(10);
			int NrSent = 0;

			Transport1.BeforeSending = () => Task.Delay(1);
			Transport1.InTransit = (Packet, _) =>
			{
				NrSent++;
				return Packet;
			};

			Task<bool>[] Sending = [.. Messages.Select(Message => Send(Initiator, Message))];

			Assert.IsTrue(await Initiator.FlushAsync());
			Assert.AreEqual(Messages.Length, NrSent);
			CollectionAssert.DoesNotContain(await Task.WhenAll(Sending), false);
		}

		[TestMethod]
		public async Task Test_07_ConnectionClosed()
		{
			// The connection is closed while messages are waiting to be sent.
			(BinaryTcpClient Client1, BinaryTcpClient Client2) = await ConnectTcp();
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect(Client1, Client2, typeof(Aes256));

			try
			{
				TaskCompletionSource Continue = new();
				_ = new Inbox(Responder, 200, Continue.Task);

				byte[] Data = RandomNumberGenerator.GetBytes(10000);
				TaskCompletionSource<bool>[] Reported = [.. Enumerable.Range(0, 200).
					Select(_ => new TaskCompletionSource<bool>())];
				Task<bool>[] Sending = [.. Reported.Select(Result => Initiator.SendAsync(true, Data, (_, e) =>
				{
					Result.SetResult(e.Ok);
					return Task.CompletedTask;
				}, null))];

				Assert.IsFalse(Sending[^1].IsCompleted, "Connection not congested.");

				await Initiator.DisposeAsync();

				bool[] Sent = await Task.WhenAll(Sending).WaitAsync(timeout);
				bool[] InCallbacks = await Task.WhenAll(Reported.Select(Result => Result.Task)).WaitAsync(timeout);

				Assert.IsFalse(Sent[^1]);
				CollectionAssert.AreEqual(Sent, InCallbacks);
				Assert.IsFalse(await Initiator.SendAsync(true, Data).WaitAsync(timeout));
			}
			finally
			{
				await Responder.DisposeAsync();
			}
		}

		[TestMethod]
		public async Task Test_08_ErrorInTransport()
		{
			// Only the sender of the message gets the error. The other messages are still sent.
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			(E2eeLayer Initiator, _) = await Connect(Transport1, Transport2, typeof(Aes256));
			int NrBlocks = 0;

			Transport1.BeforeSending = async () =>
			{
				bool Fails = Interlocked.Increment(ref NrBlocks) == 2;

				await Task.Delay(1);

				if (Fails)
					throw new IOException("Unable to send block.");
			};

			Task<bool>[] Sending = [.. CreateMessages(5).Select(Message => Send(Initiator, Message))];

			await Assert.ThrowsExactlyAsync<IOException>(() => Sending[1]);

			foreach (int i in new int[] { 0, 2, 3, 4 })
				Assert.IsTrue(await Sending[i].WaitAsync(timeout));
		}

		[TestMethod]
		public async Task Test_09_CallerDoesNotWaitForOthers()
		{
			// A new message is queued each time a message is sent, as if other threads send all the
			// time. The call to send the first message must return anyway.
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect(Transport1, Transport2, typeof(Aes256));
			string[] Messages = CreateMessages(200);
			Inbox Inbox = new(Responder, Messages.Length);
			int CallerThread = Environment.CurrentManagedThreadId;
			bool InCall = true;
			int NrQueued = 1;
			int NrSentInCall = 0;

			Transport1.InTransit = (Packet, Index) =>
			{
				if (InCall && Environment.CurrentManagedThreadId == CallerThread)
					NrSentInCall++;

				if (NrQueued < Messages.Length)
					_ = Send(Initiator, Messages[NrQueued++]);

				return Packet;
			};

			Task<bool> Sending = Send(Initiator, Messages[0]);
			InCall = false;

			Assert.IsTrue(await Sending);
			Assert.AreEqual(1, NrSentInCall);
			CollectionAssert.AreEqual(Messages, await Inbox.GetMessages());
		}

		[TestMethod]
		public async Task Test_10_ErrorInEncryption()
		{
			// A message that cannot be encrypted is not sent. The messages after it must be accepted.
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			FailingCipher Cipher = new();
			E2eeLayer Initiator = new(Transport1, true, sharedSecret, [new Edwards25519Endpoint()], [Cipher], false, false);
			E2eeLayer Responder = Create(Transport2, false, typeof(Aes256));
			string[] Messages = CreateMessages(6);
			Inbox Inbox = new(Responder, Messages.Length);

			await E2eeKeyDigestTests.Negotiate(Initiator, Responder);

			foreach (string Message in Messages)
			{
				Cipher.Fails = true;
				await Assert.ThrowsExactlyAsync<CryptographicException>(() => Send(Initiator, Message));

				Cipher.Fails = false;
				Assert.IsTrue(await Send(Initiator, Message));
			}

			CollectionAssert.AreEqual(Messages, await Inbox.GetMessages());
		}

		[TestMethod]
		public async Task Test_11_MemoryReleased()
		{
			// Messages must not remain in memory after they have been sent.
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			(E2eeLayer Initiator, _) = await Connect(Transport1, Transport2, typeof(Aes256));

			Transport1.BeforeSending = () => Task.Delay(1);		// Messages have to wait in the queue.

			WeakReference[] Messages = await SendBinary(Initiator, 40);

			for (int i = 0; i < 100 && Messages.Any(Message => Message.IsAlive); i++)
			{
				await Task.Delay(10);
				GC.Collect();
			}

			Assert.AreEqual(0, Messages.Count(Message => Message.IsAlive));
			GC.KeepAlive(Initiator);
		}

		private static async Task<WeakReference[]> SendBinary(E2eeLayer Sender, int Count)
		{
			byte[][] Messages = [.. Enumerable.Range(0, Count).Select(_ => RandomNumberGenerator.GetBytes(1000))];

			await Task.WhenAll(Messages.Select(Message => Sender.SendAsync(true, Message)));

			return [.. Messages.Select(Message => new WeakReference(Message))];
		}

		private sealed class FailingCipher : Aes256
		{
			public bool Fails { get; set; }

			public override byte[] Encrypt(byte[] Data, byte[] Key, byte[] IV, byte[] AssociatedData,
				E2eBufferFillAlgorithm FillAlgorithm)
			{
				if (this.Fails)
					throw new CryptographicException("Unable to encrypt message.");

				return base.Encrypt(Data, Key, IV, AssociatedData, FillAlgorithm);
			}
		}

		private static E2eeLayer Create(IBinaryTransportLayer Transport, bool Initiator,
			Type SymmetricCipher, bool SignedTransfers = false)
		{
			return new E2eeLayer(Transport, Initiator, sharedSecret, [new Edwards25519Endpoint()],
				[(IE2eSymmetricCipher)Activator.CreateInstance(SymmetricCipher)!], SignedTransfers, false);
		}

		/// <summary>
		/// Creates an initiator and a responder, that have negotiated keys.
		/// </summary>
		private static async Task<(E2eeLayer, E2eeLayer)> Connect(IBinaryTransportLayer Transport1,
			IBinaryTransportLayer Transport2, Type SymmetricCipher, bool SignedTransfers = false)
		{
			E2eeLayer Initiator = Create(Transport1, true, SymmetricCipher, SignedTransfers);
			E2eeLayer Responder = Create(Transport2, false, SymmetricCipher, SignedTransfers);

			await E2eeKeyDigestTests.Negotiate(Initiator, Responder);

			return (Initiator, Responder);
		}

		/// <summary>
		/// Creates two TCP clients connected to each other. The buffers of the sockets are small, to
		/// fill up the output queues of the clients faster.
		/// </summary>
		internal static async Task<(BinaryTcpClient, BinaryTcpClient)> ConnectTcp()
		{
			using TcpListener Listener = new(IPAddress.Loopback, 0);

			Listener.Server.SendBufferSize = 8192;
			Listener.Server.ReceiveBufferSize = 8192;
			Listener.Start();

			TcpClient Client = new()
			{
				SendBufferSize = 8192,
				ReceiveBufferSize = 8192
			};

			Task<TcpClient> Accept = Listener.AcceptTcpClientAsync();
			await Client.ConnectAsync((IPEndPoint)Listener.LocalEndpoint);

			BinaryTcpClient Client1 = new(Client, false);
			BinaryTcpClient Client2 = new(await Accept, false);

			// Reading starts when the clients are used by the encryption layer.
			Client1.Bind(true);
			Client2.Bind(true);

			return (Client1, Client2);
		}

		/// <summary>
		/// Creates messages with random content of random length. The first character of a message,
		/// 0-5, selects which one of the six methods available is used to send it.
		/// </summary>
		private static string[] CreateMessages(int Count, int MaxLength = 200)
		{
			return [.. Enumerable.Range(0, Count).Select(i => (i % 6).ToString() +
				RandomNumberGenerator.GetHexString(RandomNumberGenerator.GetInt32(20, MaxLength)))];
		}

		private static bool IsText(string Message) => Message[0] >= '4';

		private static Task<bool> Send(E2eeLayer Sender, string Message,
			EventHandlerAsync<DeliveryEventArgs>? Callback = null)
		{
			byte[] Data = Encoding.UTF8.GetBytes(Message);
			byte[] Buffer = [0, .. Data, 0];

			return Message[0] switch
			{
				'0' => Sender.SendAsync(true, Data),
				'1' => Sender.SendAsync(true, Data, Callback, null),
				'2' => Sender.SendAsync(true, Buffer, 1, Data.Length),
				'3' => Sender.SendAsync(true, Buffer, 1, Data.Length, Callback, null),
				'4' => Sender.SendAsync(Message),
				_ => Sender.SendAsync(Message, Callback, null)
			};
		}

		/// <summary>
		/// Collects the messages received by a party.
		/// </summary>
		private sealed class Inbox
		{
			private readonly TaskCompletionSource allReceived = new(TaskCreationOptions.RunContinuationsAsynchronously);
			private readonly List<string> messages = [];
			private readonly int nrExpected;
			private readonly Task start;

			/// <param name="Recipient">Party receiving the messages.</param>
			/// <param name="NrExpected">Number of messages expected.</param>
			/// <param name="Start">The recipient waits for this task before it processes messages.</param>
			public Inbox(E2eeLayer Recipient, int NrExpected, Task? Start = null)
			{
				this.nrExpected = NrExpected;
				this.start = Start ?? Task.CompletedTask;

				Recipient.OnReceived += (_, _, Buffer, Offset, Count) =>
					this.Received(Encoding.UTF8.GetString(Buffer, Offset, Count), false);

				Recipient.OnTextReceived += (_, Text) => this.Received(Text, true);

				Recipient.OnProtocolError += (_, _) =>
				{
					this.allReceived.TrySetException(new ProtocolViolationException("Message rejected."));
					return Task.CompletedTask;
				};
			}

			private async Task<bool> Received(string Message, bool Text)
			{
				await this.start;

				this.messages.Add(Text == IsText(Message) ? Message : "Wrong type: " + Message);

				if (this.messages.Count == this.nrExpected)
					this.allReceived.TrySetResult();

				return true;
			}

			/// <summary>
			/// Waits until all messages have been received.
			/// </summary>
			/// <returns>Messages, in the order they were received.</returns>
			public async Task<string[]> GetMessages()
			{
				await this.allReceived.Task.WaitAsync(timeout);
				return [.. this.messages];
			}
		}
	}
}
