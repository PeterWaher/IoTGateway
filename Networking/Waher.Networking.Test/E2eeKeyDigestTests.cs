using System.Security.Cryptography;
using Waher.Networking.E2ee;
using Waher.Networking.Sniffers;
using Waher.Security;
using Waher.Security.ChaChaPoly.E2EE;
using Waher.Security.E2EE;
using Waher.Security.EllipticCurves;
using Waher.Security.EllipticCurves.E2EE;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PQC.E2EE;
using SHA3_256 = Waher.Security.SHA3.SHA3_256;

namespace Waher.Networking.Test
{
	/// <summary>
	/// Tests that the public keys of both parties are part of the initiation vectors used by the
	/// End-to-End encryption layer, so that messages are rejected if the parties have not seen the
	/// same public keys.
	/// </summary>
	[TestClass]
	public sealed class E2eeKeyDigestTests
	{
		private static readonly byte[] sharedSecret = RandomNumberGenerator.GetBytes(32);

		/// <summary>
		/// Records the arguments used to create initiation vectors.
		/// </summary>
		private sealed class RecordingCipher : AeadChaCha20Poly1305
		{
			public List<(string Id, string Type, string From, string To, uint Counter)> Vectors { get; } = [];

			public override byte[] GetIV(string Id, string Type, string From, string To, uint Counter)
			{
				this.Vectors.Add((Id, Type, From, To, Counter));
				return base.GetIV(Id, Type, From, To, Counter);
			}
		}

		/// <summary>
		/// Endpoint the remote party has no support for.
		/// </summary>
		private sealed class UnknownEndpoint(Edwards25519 Keys) : Edwards25519Endpoint(Keys)
		{
			public override string LocalName => "unknown";
		}

		[TestMethod]
		public async Task Test_01_InitiationVectors()
		{
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			IE2eEndpoint[] Endpoints1 = [new Edwards25519Endpoint(), new ModuleLattice128Endpoint()];
			IE2eEndpoint[] Endpoints2 = [new NistP256Endpoint(), new ModuleLattice128Endpoint(), new Edwards25519Endpoint()];
			RecordingCipher Cipher1 = new();
			RecordingCipher Cipher2 = new();
			E2eeLayer Initiator = new(Transport1, true, sharedSecret, Endpoints1, [Cipher1], false, false);
			E2eeLayer Responder = new(Transport2, false, sharedSecret, Endpoints2, [Cipher2], false, false);

			await Negotiate(Initiator, Responder);
			Assert.IsTrue(await Transfer(Initiator, Responder));
			Assert.IsTrue(await Transfer(Responder, Initiator));
			Assert.IsTrue(await Transfer(Initiator, Responder));

			// The responder only sends the public keys of endpoints also supported by the initiator.
			string Digest1 = ComputeDigest(Endpoints1);
			string Digest2 = ComputeDigest(Endpoints2[1], Endpoints2[2]);
			string Id1 = Cipher1.Vectors[0].From;
			string Id2 = Cipher1.Vectors[0].To;

			Assert.IsTrue(Guid.TryParse(Id1, out _));
			Assert.IsTrue(Guid.TryParse(Id2, out _));
			Assert.AreNotEqual(Id1, Id2);

			Assert.HasCount(3, Cipher1.Vectors);
			Assert.AreEqual((Digest1, Digest2, Id1, Id2, 0u), Cipher1.Vectors[0]);
			Assert.AreEqual((Digest2, Digest1, Id2, Id1, 0u), Cipher1.Vectors[1]);
			Assert.AreEqual((Digest1, Digest2, Id1, Id2, 1u), Cipher1.Vectors[2]);

			CollectionAssert.AreEqual(Cipher1.Vectors, Cipher2.Vectors);
		}

		[TestMethod]
		[DataRow(null, null)]
		[DataRow(null, typeof(Sha256))]
		[DataRow(typeof(Sha256), null)]
		[DataRow(typeof(Sha512), typeof(Sha512))]
		[DataRow(typeof(SHA3_256), typeof(SHA3_256))]
		public async Task Test_02_SameHashAlgorithm(Type? HashAlgorithm1, Type? HashAlgorithm2)
		{
			(E2eeLayer Initiator, E2eeLayer Responder) = CreateParties(HashAlgorithm1, HashAlgorithm2);

			await Negotiate(Initiator, Responder);
			Assert.IsTrue(await Transfer(Initiator, Responder));
			Assert.IsTrue(await Transfer(Responder, Initiator));
		}

		[TestMethod]
		[DataRow(null, typeof(SHA3_256), true)]
		[DataRow(null, typeof(SHA3_256), false)]
		[DataRow(typeof(Sha512), null, true)]
		[DataRow(typeof(Sha512), null, false)]
		public async Task Test_03_DifferentHashAlgorithms(Type? HashAlgorithm1, Type? HashAlgorithm2,
			bool MessageFromInitiator)
		{
			(E2eeLayer Initiator, E2eeLayer Responder) = CreateParties(HashAlgorithm1, HashAlgorithm2);

			await Negotiate(Initiator, Responder);

			if (MessageFromInitiator)
				Assert.IsFalse(await Transfer(Initiator, Responder));
			else
				Assert.IsFalse(await Transfer(Responder, Initiator));
		}

		[TestMethod]
		[DataRow(true, true, false, typeof(AeadChaCha20Poly1305))]
		[DataRow(true, false, false, typeof(AeadChaCha20Poly1305))]
		[DataRow(false, true, false, typeof(AeadChaCha20Poly1305))]
		[DataRow(false, false, false, typeof(AeadChaCha20Poly1305))]
		[DataRow(true, true, false, typeof(Aes256))]
		[DataRow(true, false, false, typeof(Aes256))]
		[DataRow(false, true, false, typeof(Aes256))]
		[DataRow(false, false, false, typeof(Aes256))]
		[DataRow(true, true, true, typeof(Aes256))]
		[DataRow(true, false, true, typeof(Aes256))]
		[DataRow(false, true, true, typeof(Aes256))]
		[DataRow(false, false, true, typeof(Aes256))]
		[DataRow(true, true, false, typeof(ChaCha20))]
		[DataRow(true, false, false, typeof(ChaCha20))]
		[DataRow(false, true, false, typeof(ChaCha20))]
		[DataRow(false, false, false, typeof(ChaCha20))]
		[DataRow(true, true, true, typeof(ChaCha20))]
		[DataRow(true, false, true, typeof(ChaCha20))]
		[DataRow(false, true, true, typeof(ChaCha20))]
		[DataRow(false, false, true, typeof(ChaCha20))]
		public async Task Test_04_ChangedPublicKey(bool KeyOfInitiator, bool MessageFromInitiator,
			bool SignedTransfers, Type SymmetricCipher)
		{
			// The key that is changed is not selected, so key negotiation still succeeds.
			Edwards25519Endpoint Original = new();
			Edwards25519Endpoint Replacement = new();

			await this.TestChangedKeys(KeyOfInitiator, MessageFromInitiator, SignedTransfers,
				SymmetricCipher, Original, Block =>
				{
					int i = Block.AsSpan().IndexOf(Original.PublicKey);
					Assert.IsGreaterThan(0, i);
					Replacement.PublicKey.CopyTo(Block, i);
					return Block;
				});
		}

		[TestMethod]
		[DataRow(true, true, false, typeof(AeadChaCha20Poly1305))]
		[DataRow(true, false, false, typeof(AeadChaCha20Poly1305))]
		[DataRow(false, true, false, typeof(AeadChaCha20Poly1305))]
		[DataRow(false, false, false, typeof(AeadChaCha20Poly1305))]
		[DataRow(true, true, false, typeof(Aes256))]
		[DataRow(true, false, false, typeof(Aes256))]
		[DataRow(false, true, false, typeof(Aes256))]
		[DataRow(false, false, false, typeof(Aes256))]
		[DataRow(true, true, true, typeof(Aes256))]
		[DataRow(true, false, true, typeof(Aes256))]
		[DataRow(false, true, true, typeof(Aes256))]
		[DataRow(false, false, true, typeof(Aes256))]
		[DataRow(true, true, false, typeof(ChaCha20))]
		[DataRow(true, false, false, typeof(ChaCha20))]
		[DataRow(false, true, false, typeof(ChaCha20))]
		[DataRow(false, false, false, typeof(ChaCha20))]
		[DataRow(true, true, true, typeof(ChaCha20))]
		[DataRow(true, false, true, typeof(ChaCha20))]
		[DataRow(false, true, true, typeof(ChaCha20))]
		[DataRow(false, false, true, typeof(ChaCha20))]
		public async Task Test_05_RemovedPublicKey(bool KeyOfInitiator, bool MessageFromInitiator,
			bool SignedTransfers, Type SymmetricCipher)
		{
			// Without the post-quantum key, the parties select the elliptic curve instead.
			await this.TestChangedKeys(KeyOfInitiator, MessageFromInitiator, SignedTransfers,
				SymmetricCipher, new Edwards25519Endpoint(), Block => RemoveEndpoint(Block, "ml128"));
		}

		[TestMethod]
		public async Task Test_06_UnknownEndpoint()
		{
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			E2eeLayer Initiator = new(Transport1, true, sharedSecret, [new UnknownEndpoint(new Edwards25519()), new Edwards25519Endpoint()],
				[new AeadChaCha20Poly1305()], false, false);
			E2eeLayer Responder = new(Transport2, false, sharedSecret, [new Edwards25519Endpoint()],
				[new AeadChaCha20Poly1305()], false, false);

			await Negotiate(Initiator, Responder);
			Assert.IsTrue(await Transfer(Initiator, Responder));
			Assert.IsTrue(await Transfer(Responder, Initiator));
		}

		/// <summary>
		/// Changes the public keys of one party, on their way to the other party, and tests that
		/// messages are rejected.
		/// </summary>
		private async Task TestChangedKeys(bool KeyOfInitiator, bool MessageFromInitiator, bool SignedTransfers,
			Type SymmetricCipher, Edwards25519Endpoint EdwardsEndpoint, Func<byte[], byte[]> Change)
		{
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			IE2eEndpoint[] Changed = [EdwardsEndpoint, new ModuleLattice128Endpoint()];
			IE2eEndpoint[] Unchanged = [new Edwards25519Endpoint(), new ModuleLattice128Endpoint()];
			IE2eSymmetricCipher[] Ciphers = [(IE2eSymmetricCipher)Activator.CreateInstance(SymmetricCipher)!];
			bool KeysChanged = false;

			// The public keys are in the first block of the initiator, and in the second block of the
			// responder, which sends a greeting first.
			(KeyOfInitiator ? Transport1 : Transport2).InTransit = (Block, Index) =>
			{
				if (Index != (KeyOfInitiator ? 0 : 1))
					return Block;

				KeysChanged = true;
				return Change(Block);
			};

			E2eeLayer Initiator = new(Transport1, true, sharedSecret, KeyOfInitiator ? Changed : Unchanged,
				Ciphers, SignedTransfers, false);
			E2eeLayer Responder = new(Transport2, false, sharedSecret, KeyOfInitiator ? Unchanged : Changed,
				Ciphers, SignedTransfers, false);

			await Negotiate(Initiator, Responder);
			Assert.IsTrue(KeysChanged);

			if (MessageFromInitiator)
				Assert.IsFalse(await Transfer(Initiator, Responder));
			else
				Assert.IsFalse(await Transfer(Responder, Initiator));
		}

		/// <summary>
		/// Removes an endpoint from a block containing the endpoints and ciphers of a party.
		/// </summary>
		private static byte[] RemoveEndpoint(byte[] Block, string LocalName)
		{
			BinaryInput Input = new(Block);
			BinaryOutput Content = new();

			Input.ReadVarLenUInt();		// Size of block
			Content.WriteGuid(Input.ReadGuid());

			int NrEndpoints = (int)Input.ReadVarLenUInt();
			ulong NrCiphers = Input.ReadVarLenUInt();
			int NrRemoved = 0;

			Content.WriteVarLenUInt((uint)NrEndpoints - 1);
			Content.WriteVarLenUInt(NrCiphers);

			for (int i = 0; i < NrEndpoints; i++)
			{
				string Name = Input.ReadString();
				string Namespace = Input.ReadString();
				byte[] PublicKey = Input.ReadData();

				if (Name == LocalName)
					NrRemoved++;
				else
				{
					Content.WriteString(Name);
					Content.WriteString(Namespace);
					Content.WriteData(PublicKey);
				}
			}

			Assert.AreEqual(1, NrRemoved);
			Content.WriteRaw(Input.GetRemainingData());

			byte[] Data = Content.ToArray();
			BinaryOutput Output = new();

			Output.WriteVarLenUInt((uint)Data.Length << 1);
			Output.WriteRaw(Data);

			return Output.ToArray();
		}

		/// <summary>
		/// Creates two connected parties.
		/// </summary>
		/// <param name="HashAlgorithm1">Hash algorithm of the initiator, or null if not specified.</param>
		/// <param name="HashAlgorithm2">Hash algorithm of the responder, or null if not specified.</param>
		private static (E2eeLayer, E2eeLayer) CreateParties(Type? HashAlgorithm1, Type? HashAlgorithm2)
		{
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			IE2eEndpoint[] Endpoints = [new Edwards25519Endpoint()];
			IE2eSymmetricCipher[] Ciphers = [new AeadChaCha20Poly1305()];
			Type[] EndpointTypes = [typeof(Edwards25519Endpoint)];
			Type[] CipherTypes = [typeof(AeadChaCha20Poly1305)];

			E2eeLayer Initiator = HashAlgorithm1 is null ?
				new(Transport1, true, sharedSecret, Endpoints, Ciphers, false, false) :
				new(Transport1, true, sharedSecret, Endpoints, Ciphers, Create(HashAlgorithm1), false, false);

			E2eeLayer Responder = HashAlgorithm2 is null ?
				new(Transport2, false, sharedSecret, 128, 128, 256, EndpointTypes, CipherTypes, false, false) :
				new(Transport2, false, sharedSecret, 128, 128, 256, EndpointTypes, CipherTypes, Create(HashAlgorithm2), false, false);

			return (Initiator, Responder);
		}

		private static IHashAlgorithm Create(Type HashAlgorithm)
		{
			return (IHashAlgorithm)Activator.CreateInstance(HashAlgorithm)!;
		}

		private static string ComputeDigest(params IE2eEndpoint[] Endpoints)
		{
			byte[] PublicKeys = [.. Endpoints.SelectMany(Endpoint => Endpoint.PublicKey)];
			return Convert.ToBase64String(SHA256.HashData(PublicKeys));
		}

		internal static async Task Negotiate(E2eeLayer Initiator, E2eeLayer Responder)
		{
			bool[] Results = await Task.WhenAll(Initiator.NegotiateKeys(10000), Responder.NegotiateKeys(10000));

			Assert.IsTrue(Results[0]);
			Assert.IsTrue(Results[1]);
		}

		/// <summary>
		/// Sends a message to a recipient, and waits until it has been received or rejected.
		/// </summary>
		/// <param name="Sender">Party sending the message.</param>
		/// <param name="Recipient">Party receiving the message.</param>
		/// <param name="Text">If a text message should be sent (true), or a binary message (false).</param>
		/// <param name="Length">Number of random bytes in the message. Text messages contain them
		/// BASE64-encoded.</param>
		/// <returns>If the message was received (true), or rejected (false).</returns>
		internal static async Task<bool> Transfer(E2eeLayer Sender, E2eeLayer Recipient,
			bool Text = false, int Length = 1000)
		{
			TaskCompletionSource<object?> Result = new(TaskCreationOptions.RunContinuationsAsynchronously);
			byte[] Message = RandomNumberGenerator.GetBytes(Length);
			string TextMessage = Convert.ToBase64String(Message);

			Task<bool> Received(object _, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
			{
				Result.TrySetResult(SnifferBase.CloneSection(Buffer, Offset, Count));
				return Task.FromResult(true);
			}

			Task<bool> TextReceived(object _, string ReceivedText)
			{
				Result.TrySetResult(ReceivedText);
				return Task.FromResult(true);
			}

			Task ProtocolError(object _, EventArgs e)
			{
				Result.TrySetResult(null);
				return Task.CompletedTask;
			}

			Recipient.OnReceived += Received;
			Recipient.OnTextReceived += TextReceived;
			Recipient.OnProtocolError += ProtocolError;

			try
			{
				Assert.IsTrue(Text ? await Sender.SendAsync(TextMessage) : await Sender.SendAsync(true, Message));

				object? ReceivedMessage = await Result.Task.WaitAsync(TimeSpan.FromSeconds(10));
				if (ReceivedMessage is null)
					return false;

				if (Text)
					Assert.AreEqual(TextMessage, ReceivedMessage as string);
				else
					CollectionAssert.AreEqual(Message, ReceivedMessage as byte[]);

				return true;
			}
			finally
			{
				Recipient.OnReceived -= Received;
				Recipient.OnTextReceived -= TextReceived;
				Recipient.OnProtocolError -= ProtocolError;
			}
		}
	}
}
