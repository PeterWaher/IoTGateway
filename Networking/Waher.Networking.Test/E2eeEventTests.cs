using System.Security.Cryptography;
using Waher.Networking.E2ee;
using Waher.Networking.Sniffers;
using Waher.Networking.Sniffers.Model;
using Waher.Security;
using Waher.Security.E2EE;
using Waher.Security.EllipticCurves.E2EE;
using Waher.Security.PKCS.HashAlgorithms;

namespace Waher.Networking.Test
{
	/// <summary>
	/// Tests the events of the End-to-End encryption layer. By default, events are decoupled. Event
	/// handlers can then wait for something else that happens on the same connection. The transport
	/// layers used in the tests wait for their event handlers and callbacks.
	/// </summary>
	[TestClass]
	public sealed class E2eeEventTests
	{
		private static readonly byte[] sharedSecret = RandomNumberGenerator.GetBytes(32);
		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		[TestMethod]
		public async Task Test_01_DecoupledByDefault()
		{
			IE2eEndpoint[] Endpoints = [new Edwards25519Endpoint()];
			IE2eSymmetricCipher[] Ciphers = [new Aes256()];
			Type[] EndpointTypes = [typeof(Edwards25519Endpoint)];
			Type[] CipherTypes = [typeof(Aes256)];
			Sha256 Hash = new();
			E2eeLayer[] Default =
			[
				new(CreateTransport(), true, sharedSecret, 128, 128, 256, false),
				new(CreateTransport(), true, sharedSecret, 128, 128, 256, EndpointTypes, false),
				new(CreateTransport(), true, sharedSecret, 128, 128, 256, EndpointTypes, CipherTypes, false),
				new(CreateTransport(), true, sharedSecret, 128, 128, 256, EndpointTypes, CipherTypes, Hash, false),
				new(CreateTransport(), true, sharedSecret, Endpoints, false),
				new(CreateTransport(), true, sharedSecret, Endpoints, Ciphers, false),
				new(CreateTransport(), true, sharedSecret, Endpoints, Ciphers, Hash, false)
			];
			E2eeLayer[] NotDecoupled =
			[
				new(CreateTransport(), true, sharedSecret, 128, 128, 256, false, false),
				new(CreateTransport(), true, sharedSecret, 128, 128, 256, EndpointTypes, false, false),
				new(CreateTransport(), true, sharedSecret, 128, 128, 256, EndpointTypes, CipherTypes, false, false),
				new(CreateTransport(), true, sharedSecret, 128, 128, 256, EndpointTypes, CipherTypes, Hash, false, false),
				new(CreateTransport(), true, sharedSecret, Endpoints, false, false),
				new(CreateTransport(), true, sharedSecret, Endpoints, Ciphers, false, false),
				new(CreateTransport(), true, sharedSecret, Endpoints, Ciphers, Hash, false, false)
			];

			foreach (E2eeLayer Layer in Default)
			{
				Assert.IsTrue(Layer.DecoupledEvents);
				await Layer.DisposeAsync();
			}

			foreach (E2eeLayer Layer in NotDecoupled)
			{
				Assert.IsFalse(Layer.DecoupledEvents);
				await Layer.DisposeAsync();
			}

			static MemoryTransport CreateTransport() => MemoryTransport.CreatePair().Item1;
		}

		[TestMethod]
		[DataRow("Callback")]
		[DataRow("OnSent")]
		[DataRow("OnTextSent")]
		public async Task Test_02_WaitForSend(string Event)
		{
			// When the first message has been sent, the event handler sends another, and waits for it.
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect();
			Task<string[]> Received = Receive(Responder, 2);
			TaskCompletionSource<bool> Sent = new();
			int NrCalls = 0;

			async Task SendAnother()
			{
				if (Interlocked.Increment(ref NrCalls) == 1)
					Sent.SetResult(await Initiator.SendAsync("Second"));
			}

			if (Event == "OnSent")
				Initiator.OnSent += (_, _, _, _, _) => SendAnother();
			else if (Event == "OnTextSent")
			{
				Initiator.OnTextSent += async (_, _) =>
				{
					await SendAnother();
					return true;
				};
			}

			_ = Event switch
			{
				"Callback" => Initiator.SendAsync("First", (_, _) => SendAnother(), null),
				"OnSent" => Initiator.SendAsync(true, "First"u8.ToArray()),
				_ => Initiator.SendAsync("First")
			};

			CollectionAssert.AreEqual(new string[] { "First", "Second" }, await Received);
			Assert.IsTrue(await Sent.Task.WaitAsync(timeout));
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_03_WaitForReply(bool Text)
		{
			// To answer a question, the event handler asks a question, and waits for the answer.
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect();
			TaskCompletionSource<string> Answer = new();
			TaskCompletionSource<string> CounterAnswer = new();

			AddHandler(Responder, async Message =>
			{
				if (Message == "Question")
				{
					await Send(Responder, "Counter-question");
					await Send(Responder, "Answer after " + await CounterAnswer.Task);
				}
				else
					CounterAnswer.SetResult(Message);
			});

			AddHandler(Initiator, async Message =>
			{
				if (Message == "Counter-question")
					await Send(Initiator, "Counter-answer");
				else
					Answer.SetResult(Message);
			});

			_ = Send(Initiator, "Question");

			Assert.AreEqual("Answer after Counter-answer", await Answer.Task.WaitAsync(timeout));

			Task<bool> Send(E2eeLayer Sender, string Message)
			{
				return Text ? Sender.SendAsync(Message) :
					Sender.SendAsync(true, System.Text.Encoding.UTF8.GetBytes(Message));
			}
		}

		[TestMethod]
		public async Task Test_04_BothDirections()
		{
			// Both parties send large messages, and answer the messages of the other party, at the same
			// time. If a party stops reading while it waits for an answer to be sent, both parties stop.
			(BinaryTcpClient Client1, BinaryTcpClient Client2) = await E2eeParallelSendTests.ConnectTcp();
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect(Client1, Client2);

			try
			{
				string Request = "Request" + new string('.', 50000);
				string Reply = "Reply" + new string('.', 50000);
				CountdownEvent Replies = new(2 * 50);

				foreach (E2eeLayer Party in new E2eeLayer[] { Initiator, Responder })
				{
					AddHandler(Party, async Message =>
					{
						if (Message == Request)
							Assert.IsTrue(await Party.SendAsync(Reply));
						else if (Message == Reply)
							Replies.Signal();
					});
				}

				for (int i = 0; i < 50; i++)
				{
					_ = Initiator.SendAsync(Request);
					_ = Responder.SendAsync(Request);
				}

				Assert.IsTrue(await Task.Run(() => Replies.Wait(timeout)), Replies.CurrentCount + " replies missing.");
			}
			finally
			{
				await Initiator.DisposeAsync();
				await Responder.DisposeAsync();
			}
		}

		[TestMethod]
		public async Task Test_05_Order()
		{
			// The event handler is called for each message, in order, although no call completes until
			// all messages have been received.
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect();
			string[] Messages = [.. Enumerable.Range(0, 500).Select(i => "Message " + i)];
			List<string> Received = [];
			TaskCompletionSource AllReceived = new(TaskCreationOptions.RunContinuationsAsynchronously);

			AddHandler(Responder, async Message =>
			{
				Received.Add(Message);

				if (Received.Count == Messages.Length)
					AllReceived.SetResult();

				await AllReceived.Task;
			});

			foreach (string Message in Messages)
				_ = Initiator.SendAsync(Message);

			await AllReceived.Task.WaitAsync(timeout);
			CollectionAssert.AreEqual(Messages, Received);
		}

		[TestMethod]
		public async Task Test_06_NotDecoupled()
		{
			// If events are not decoupled, the next event is not raised until event handlers complete.
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect(false);
			TaskCompletionSource AllReceived = new();
			bool SendHandlerActive = false;
			bool ReceiveHandlerActive = false;
			bool Overlap = false;
			int NrReceived = 0;

			Initiator.OnTextSent += async (_, _) =>
			{
				Overlap |= SendHandlerActive;
				SendHandlerActive = true;
				await Task.Delay(1);
				SendHandlerActive = false;
				return true;
			};

			AddHandler(Responder, async _ =>
			{
				Overlap |= ReceiveHandlerActive;
				ReceiveHandlerActive = true;
				await Task.Delay(1);
				ReceiveHandlerActive = false;

				if (++NrReceived == 50)
					AllReceived.SetResult();
			});

			for (int i = 0; i < 50; i++)
				_ = Initiator.SendAsync("Message " + i);

			await AllReceived.Task.WaitAsync(timeout);
			Assert.IsFalse(Overlap);
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task Test_07_ErrorInEventHandler(bool DecoupledEvents)
		{
			// Errors in event handlers do not affect the connection, but are reported.
			(E2eeLayer Initiator, E2eeLayer Responder) = await Connect(DecoupledEvents);
			Task<string[]> Received = Receive(Responder, 40);
			InMemorySniffer Sniffer = new("Errors");

			Initiator.Add(Sniffer);
			Responder.Add(Sniffer);

			AddHandler(Responder, Fail);
			Initiator.OnSent += (_, _, _, _, _) => Fail(string.Empty);
			Initiator.OnTextSent += async (_, Text) =>
			{
				await Fail(Text);
				return true;
			};

			for (int i = 0; i < 20; i++)
			{
				Assert.IsTrue(await Initiator.SendAsync(true, "Binary"u8.ToArray(), (_, _) => Fail(string.Empty), null));
				Assert.IsTrue(await Initiator.SendAsync("Text", (_, _) => Fail("Text"), null));
			}

			Assert.HasCount(40, await Received);

			// For each message, the callback and the event handlers of both parties fail.
			DateTime Start = DateTime.UtcNow;
			int NrErrors;

			do
			{
				await Task.Delay(10);
				await Sniffer.FlushAsync();
				NrErrors = Sniffer.ToArray().Count(Event => Event is SnifferException);
			}
			while (NrErrors < 3 * 40 && DateTime.UtcNow - Start < timeout);

			Assert.AreEqual(3 * 40, NrErrors);

			static Task Fail(string Message)
			{
				// Fails before returning a task, or in the task.
				return Message == "Text" ? FailLater() : throw new IOException("Error in event handler.");
			}

			static async Task FailLater()
			{
				await Task.Yield();
				throw new IOException("Error in event handler.");
			}
		}

		[TestMethod]
		[DataRow(true, true, false)]
		[DataRow(true, true, true)]
		[DataRow(true, false, false)]
		[DataRow(true, false, true)]
		[DataRow(false, true, false)]
		[DataRow(false, true, true)]
		[DataRow(false, false, false)]
		[DataRow(false, false, true)]
		public async Task Test_08_RemoteEndpointsNotValid(bool DecoupledEvents, bool Initiator, bool Error)
		{
			// The layer must always wait for the event handler that decides if the remote party is
			// accepted. If the event handler fails, the remote party is not accepted.
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			E2eeLayer Party = Create(Transport1, Initiator, DecoupledEvents);
			E2eeLayer OtherParty = Create(Transport2, !Initiator, DecoupledEvents);
			CancellationTokenSource Cancel = new();

			Party.OnRemoteEndpoints += async (_, e) =>
			{
				await Task.Delay(50);

				if (Error)
					throw new IOException("Unable to validate remote endpoints.");

				e.Valid = false;
			};

			Task<bool> OtherNegotiation = OtherParty.NegotiateKeys(10000, Cancel.Token);

			Assert.IsFalse(await Party.NegotiateKeys(10000).WaitAsync(timeout));
			Assert.IsFalse(await Party.SendAsync("Message"));
			Assert.IsFalse(await OtherParty.SendAsync("Message"));

			Cancel.Cancel();
			await Assert.ThrowsExactlyAsync<TimeoutException>(() => OtherNegotiation);
		}

		private static E2eeLayer Create(IBinaryTransportLayer Transport, bool Initiator, bool DecoupledEvents)
		{
			IE2eEndpoint[] Endpoints = [new Edwards25519Endpoint()];
			IE2eSymmetricCipher[] Ciphers = [new Aes256()];

			return DecoupledEvents ? new E2eeLayer(Transport, Initiator, sharedSecret, Endpoints, Ciphers, false) :
				new E2eeLayer(Transport, Initiator, sharedSecret, Endpoints, Ciphers, false, false);
		}

		private static Task<(E2eeLayer, E2eeLayer)> Connect(bool DecoupledEvents = true)
		{
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			return Connect(Transport1, Transport2, DecoupledEvents);
		}

		private static async Task<(E2eeLayer, E2eeLayer)> Connect(IBinaryTransportLayer Transport1,
			IBinaryTransportLayer Transport2, bool DecoupledEvents = true)
		{
			E2eeLayer Initiator = Create(Transport1, true, DecoupledEvents);
			E2eeLayer Responder = Create(Transport2, false, DecoupledEvents);

			await E2eeKeyDigestTests.Negotiate(Initiator, Responder);

			return (Initiator, Responder);
		}

		/// <summary>
		/// Adds an event handler for both text and binary messages.
		/// </summary>
		private static void AddHandler(E2eeLayer Recipient, Func<string, Task> Handler)
		{
			Recipient.OnTextReceived += async (_, Text) =>
			{
				await Handler(Text);
				return true;
			};

			Recipient.OnReceived += async (_, _, Buffer, Offset, Count) =>
			{
				await Handler(System.Text.Encoding.UTF8.GetString(Buffer, Offset, Count));
				return true;
			};
		}

		/// <summary>
		/// Waits for a number of messages.
		/// </summary>
		private static async Task<string[]> Receive(E2eeLayer Recipient, int Count)
		{
			TaskCompletionSource AllReceived = new(TaskCreationOptions.RunContinuationsAsynchronously);
			List<string> Received = [];

			AddHandler(Recipient, Message =>
			{
				Received.Add(Message);

				if (Received.Count == Count)
					AllReceived.SetResult();

				return Task.CompletedTask;
			});

			await AllReceived.Task.WaitAsync(timeout);

			return [.. Received];
		}
	}
}
