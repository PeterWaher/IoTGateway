using System.Security.Cryptography;
using System.Text;
using Waher.Networking.E2ee;
using Waher.Security;
using Waher.Security.ChaChaPoly.E2EE;
using Waher.Security.E2EE;
using Waher.Security.EllipticCurves.E2EE;
using Waher.Security.PKCS.HashAlgorithms;
using SHA3_256 = Waher.Security.SHA3.SHA3_256;

namespace Waher.Networking.Test
{
	/// <summary>
	/// Tests that the End-to-End encryption layer rejects messages that have been changed on the
	/// way, and messages from parties that do not know the shared secret, regardless of what
	/// symmetric cipher is used.
	/// </summary>
	[TestClass]
	public sealed class E2eeMessageAuthenticationTests
	{
		private static readonly byte[] sharedSecret = RandomNumberGenerator.GetBytes(32);

		[TestMethod]
		[DataRow(typeof(Aes256), false)]
		[DataRow(typeof(Aes256), true)]
		[DataRow(typeof(ChaCha20), false)]
		[DataRow(typeof(ChaCha20), true)]
		[DataRow(typeof(AeadChaCha20Poly1305), false)]
		public async Task Test_01_ChangedByte(Type SymmetricCipher, bool SignedTransfers)
		{
			// Every byte is changed, one at a time, except those containing the lengths of blocks.
			Edwards25519Endpoint Endpoint1 = new();
			Edwards25519Endpoint Endpoint2 = new();
			int Index = 0;
			int NrBytes;

			do
			{
				Parties Parties = await Parties.Create(SymmetricCipher, SignedTransfers, Endpoint1, Endpoint2);
				int[] Positions = [];

				Parties.Transport1.InTransit = (Packet, _) =>
				{
					Positions = GetContentPositions(Packet);
					Packet[Positions[Index]] ^= 1;
					return Packet;
				};

				Assert.IsFalse(await E2eeKeyDigestTests.Transfer(Parties.Initiator, Parties.Responder, false, 40),
					"Changed byte accepted: " + Index.ToString());

				NrBytes = Positions.Length;
			}
			while (++Index < NrBytes);

			Assert.IsGreaterThan(40, Index);
		}

		[TestMethod]
		[DataRow(typeof(Aes256), false, false)]
		[DataRow(typeof(Aes256), false, true)]
		[DataRow(typeof(Aes256), true, false)]
		[DataRow(typeof(Aes256), true, true)]
		[DataRow(typeof(ChaCha20), false, false)]
		[DataRow(typeof(ChaCha20), false, true)]
		[DataRow(typeof(ChaCha20), true, false)]
		[DataRow(typeof(ChaCha20), true, true)]
		[DataRow(typeof(AeadChaCha20Poly1305), false, false)]
		[DataRow(typeof(AeadChaCha20Poly1305), false, true)]
		public async Task Test_02_ChangedType(Type SymmetricCipher, bool SignedTransfers, bool Text)
		{
			// The least significant bit of the first byte specifies if the message is text or binary.
			Parties Parties = await Parties.Create(SymmetricCipher, SignedTransfers);

			Parties.Transport1.InTransit = (Packet, _) =>
			{
				Packet[0] ^= 1;
				return Packet;
			};

			Assert.IsFalse(await E2eeKeyDigestTests.Transfer(Parties.Initiator, Parties.Responder, Text));
		}

		[TestMethod]
		[DataRow(typeof(Aes256), false)]
		[DataRow(typeof(Aes256), true)]
		[DataRow(typeof(ChaCha20), false)]
		[DataRow(typeof(ChaCha20), true)]
		[DataRow(typeof(AeadChaCha20Poly1305), false)]
		public async Task Test_03_RepeatedMessage(Type SymmetricCipher, bool SignedTransfers)
		{
			Parties Parties = await Parties.Create(SymmetricCipher, SignedTransfers);
			byte[]? First = null;

			Parties.Transport1.InTransit = (Packet, _) => First ??= Packet;

			Assert.IsTrue(await E2eeKeyDigestTests.Transfer(Parties.Initiator, Parties.Responder));
			Assert.IsFalse(await E2eeKeyDigestTests.Transfer(Parties.Initiator, Parties.Responder));
		}

		[TestMethod]
		[DataRow(typeof(Aes256), false)]
		[DataRow(typeof(Aes256), true)]
		[DataRow(typeof(ChaCha20), false)]
		[DataRow(typeof(ChaCha20), true)]
		[DataRow(typeof(AeadChaCha20Poly1305), false)]
		public async Task Test_04_RemovedMessage(Type SymmetricCipher, bool SignedTransfers)
		{
			Parties Parties = await Parties.Create(SymmetricCipher, SignedTransfers);

			Parties.Transport1.InTransit = (_, _) => [];
			Assert.IsTrue(await Parties.Initiator.SendAsync(true, new byte[100]));

			Parties.Transport1.InTransit = null;
			Assert.IsFalse(await E2eeKeyDigestTests.Transfer(Parties.Initiator, Parties.Responder));
		}

		[TestMethod]
		[DataRow(typeof(Aes256), false)]
		[DataRow(typeof(Aes256), true)]
		[DataRow(typeof(ChaCha20), false)]
		[DataRow(typeof(ChaCha20), true)]
		[DataRow(typeof(AeadChaCha20Poly1305), false)]
		public async Task Test_05_ReturnedMessage(Type SymmetricCipher, bool SignedTransfers)
		{
			// The initiator receives its own message, instead of the message sent by the responder.
			Parties Parties = await Parties.Create(SymmetricCipher, SignedTransfers);
			byte[] Sent = [];

			Parties.Transport1.InTransit = (Packet, _) => Sent = Packet;
			Assert.IsTrue(await E2eeKeyDigestTests.Transfer(Parties.Initiator, Parties.Responder));

			Parties.Transport2.InTransit = (_, _) => Sent;
			Assert.IsFalse(await E2eeKeyDigestTests.Transfer(Parties.Responder, Parties.Initiator));
		}

		[TestMethod]
		[DataRow(typeof(Aes256), false)]
		[DataRow(typeof(Aes256), true)]
		[DataRow(typeof(ChaCha20), false)]
		[DataRow(typeof(ChaCha20), true)]
		[DataRow(typeof(AeadChaCha20Poly1305), false)]
		public async Task Test_06_MessageFromOtherSession(Type SymmetricCipher, bool SignedTransfers)
		{
			// Both sessions use the same keys, and the same shared secret.
			Edwards25519Endpoint Endpoint1 = new();
			Edwards25519Endpoint Endpoint2 = new();
			Parties Session1 = await Parties.Create(SymmetricCipher, SignedTransfers, Endpoint1, Endpoint2);
			Parties Session2 = await Parties.Create(SymmetricCipher, SignedTransfers, Endpoint1, Endpoint2);
			byte[] Sent = [];

			Session1.Transport1.InTransit = (Packet, _) => Sent = Packet;
			Assert.IsTrue(await E2eeKeyDigestTests.Transfer(Session1.Initiator, Session1.Responder));

			Session2.Transport1.InTransit = (_, _) => Sent;
			Assert.IsFalse(await E2eeKeyDigestTests.Transfer(Session2.Initiator, Session2.Responder));
		}

		[TestMethod]
		[DataRow(typeof(Aes256), false, true)]
		[DataRow(typeof(Aes256), false, false)]
		[DataRow(typeof(Aes256), true, true)]
		[DataRow(typeof(Aes256), true, false)]
		[DataRow(typeof(ChaCha20), false, true)]
		[DataRow(typeof(ChaCha20), false, false)]
		[DataRow(typeof(ChaCha20), true, true)]
		[DataRow(typeof(ChaCha20), true, false)]
		[DataRow(typeof(AeadChaCha20Poly1305), false, true)]
		[DataRow(typeof(AeadChaCha20Poly1305), false, false)]
		public async Task Test_07_DifferentSharedSecrets(Type SymmetricCipher, bool SignedTransfers,
			bool MessageFromInitiator)
		{
			// Each party is in this situation, if a party in the middle has negotiated its own keys
			// with it, but does not know the shared secret.
			Parties Parties = await Parties.Create(SymmetricCipher, SignedTransfers,
				SharedSecret2: RandomNumberGenerator.GetBytes(32));

			E2eeLayer Sender = MessageFromInitiator ? Parties.Initiator : Parties.Responder;
			E2eeLayer Recipient = MessageFromInitiator ? Parties.Responder : Parties.Initiator;
			TaskCompletionSource SenderInformed = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Sender.OnProtocolError += (_, _) =>
			{
				SenderInformed.TrySetResult();
				return Task.CompletedTask;
			};

			Assert.IsFalse(await E2eeKeyDigestTests.Transfer(Sender, Recipient));
			await SenderInformed.Task.WaitAsync(TimeSpan.FromSeconds(10));
		}

		[TestMethod]
		[DataRow(typeof(Aes256), 1)]
		[DataRow(typeof(Aes256), 31)]
		[DataRow(typeof(Aes256), 32)]
		[DataRow(typeof(ChaCha20), 1)]
		[DataRow(typeof(ChaCha20), 31)]
		[DataRow(typeof(ChaCha20), 32)]
		[DataRow(typeof(AeadChaCha20Poly1305), 1)]
		[DataRow(typeof(AeadChaCha20Poly1305), 15)]
		[DataRow(typeof(AeadChaCha20Poly1305), 16)]
		public async Task Test_08_ShortMessage(Type SymmetricCipher, int Length)
		{
			// The HMAC consists of 32 bytes, and the tag of the authenticated cipher of 16 bytes.
			Parties Parties = await Parties.Create(SymmetricCipher, false);

			Parties.Transport1.InTransit = (_, _) => [(byte)(Length << 1), .. new byte[Length]];

			Assert.IsFalse(await E2eeKeyDigestTests.Transfer(Parties.Initiator, Parties.Responder));
		}

		/// <summary>
		/// Decrypts a message without using the layer, to test how keys are derived from the shared
		/// secret, and what is sent. If this changes, the layer is no longer able to communicate with
		/// earlier versions of itself.
		/// </summary>
		[TestMethod]
		[DataRow(typeof(Aes256), null, false)]
		[DataRow(typeof(Aes256), null, true)]
		[DataRow(typeof(ChaCha20), null, false)]
		[DataRow(typeof(ChaCha20), null, true)]
		[DataRow(typeof(AeadChaCha20Poly1305), null, false)]
		[DataRow(typeof(AeadChaCha20Poly1305), null, true)]
		[DataRow(typeof(Aes256), typeof(Sha1), false)]
		[DataRow(typeof(Aes256), typeof(Sha512), false)]
		[DataRow(typeof(Aes256), typeof(SHA3_256), false)]
		[DataRow(typeof(AeadChaCha20Poly1305), typeof(Sha1), false)]
		[DataRow(typeof(AeadChaCha20Poly1305), typeof(Sha512), false)]
		public async Task Test_09_Format(Type SymmetricCipher, Type? HashAlgorithm, bool Text)
		{
			if (HashAlgorithm == typeof(SHA3_256) && !HMACSHA3_256.IsSupported)
				Assert.Inconclusive("SHA-3 is not supported by the operating system.");

			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			List<byte[]> Packets1 = [];
			List<byte[]> Packets2 = [];

			Transport1.InTransit = (Packet, _) => { Packets1.Add(Packet); return Packet; };
			Transport2.InTransit = (Packet, _) => { Packets2.Add(Packet); return Packet; };

			Edwards25519Endpoint Endpoint1 = new();
			Edwards25519Endpoint Endpoint2 = new();
			IE2eSymmetricCipher Cipher = (IE2eSymmetricCipher)Activator.CreateInstance(SymmetricCipher)!;
			IHashAlgorithm? Hash = HashAlgorithm is null ? null : (IHashAlgorithm)Activator.CreateInstance(HashAlgorithm)!;
			E2eeLayer Initiator = new(Transport1, true, sharedSecret, [Endpoint1], [Cipher], Hash, false, false);
			E2eeLayer Responder = new(Transport2, false, sharedSecret, [Endpoint2], [Cipher], Hash, false, false);

			await E2eeKeyDigestTests.Negotiate(Initiator, Responder);

			string Message = "Message " + Guid.NewGuid().ToString();
			byte[] MessageBin = Encoding.UTF8.GetBytes(Message);

			Assert.IsTrue(Text ? await Initiator.SendAsync(Message) : await Initiator.SendAsync(true, MessageBin));

			// The initiator sends its public keys, the ciphers selected, and the message. The responder
			// sends a greeting, its public keys and a go ahead. IDs precede public keys.
			Assert.HasCount(3, Packets1);
			Assert.HasCount(3, Packets2);

			HashAlgorithmName Name = HashAlgorithm is null ? HashAlgorithmName.SHA256 :
				new HashAlgorithmName(HashAlgorithm.Name.ToUpperInvariant().Replace('_', '-'));
			string Digest1 = ComputeDigest(Name, Endpoint1.PublicKey);
			string Digest2 = ComputeDigest(Name, Endpoint2.PublicKey);
			string Id1 = GetId(Packets1[0]);
			string Id2 = GetId(Packets2[1]);
			string Session = Digest1 + Digest2 + Id1 + Id2;
			byte[] NegotiatedSecret = Endpoint1.GetSharedSecretForEncryption(Endpoint2, Cipher, out _);
			byte[] IV = Cipher.GetIV(Digest1, Digest2, Id1, Id2, 0);
			byte[] AssociatedData = SHA256.HashData([.. IV, (byte)(Text ? 1 : 0)]);

			BinaryInput Input = new(Packets1[2]);
			ulong Header = Input.ReadVarLenUInt();
			byte[] Block = Input.GetRemainingData();

			Assert.AreEqual(Text, (Header & 1) != 0);
			Assert.AreEqual((ulong)Block.Length, Header >> 1);

			if (!Cipher.AuthenticatedEncryption)
			{
				int HashSize = Convert.FromBase64String(Digest1).Length;
				byte[] HmacKey = HKDF.DeriveKey(Name, NegotiatedSecret, HashSize, sharedSecret,
					Encoding.UTF8.GetBytes("HMAC" + Session));

				using IncrementalHash Hmac = IncrementalHash.CreateHMAC(Name, HmacKey);

				Hmac.AppendData(AssociatedData);
				Hmac.AppendData(Block[..^HashSize]);

				CollectionAssert.AreEqual(Hmac.GetHashAndReset(), Block[^HashSize..]);
				Block = Block[..^HashSize];
			}

			byte[] EncryptionKey = HKDF.DeriveKey(Name, NegotiatedSecret, 32, sharedSecret,
				Encoding.UTF8.GetBytes("Encryption" + Session));

			CollectionAssert.AreEqual(MessageBin, Cipher.Decrypt(Block, EncryptionKey, IV, AssociatedData));
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public void Test_10_NoSharedSecret(bool Null)
		{
			(MemoryTransport Transport, _) = MemoryTransport.CreatePair();
			byte[]? SharedSecret = Null ? null : [];

			Assert.ThrowsExactly<ArgumentException>(() => new E2eeLayer(Transport, true, SharedSecret,
				[new Edwards25519Endpoint()], [new AeadChaCha20Poly1305()], false, false));
		}

		[TestMethod]
		public async Task Test_11_SharedSecretClearedByCaller()
		{
			(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
			byte[] SharedSecret = [.. sharedSecret];
			E2eeLayer Initiator = new(Transport1, true, SharedSecret, [new Edwards25519Endpoint()],
				[new AeadChaCha20Poly1305()], false, false);
			E2eeLayer Responder = new(Transport2, false, sharedSecret, [new Edwards25519Endpoint()],
				[new AeadChaCha20Poly1305()], false, false);

			Array.Clear(SharedSecret);

			await E2eeKeyDigestTests.Negotiate(Initiator, Responder);
			Assert.IsTrue(await E2eeKeyDigestTests.Transfer(Initiator, Responder));
			Assert.IsTrue(await E2eeKeyDigestTests.Transfer(Responder, Initiator));
		}

		private static string ComputeDigest(HashAlgorithmName Name, byte[] PublicKey)
		{
			using IncrementalHash Hash = IncrementalHash.CreateHash(Name);
			Hash.AppendData(PublicKey);
			return Convert.ToBase64String(Hash.GetHashAndReset());
		}

		/// <summary>
		/// Gets the ID of a party, from the packet containing its public keys.
		/// </summary>
		private static string GetId(byte[] Packet)
		{
			BinaryInput Input = new(Packet);
			Input.ReadVarLenUInt();		// Size of block
			return Input.ReadGuid().ToString();
		}

		/// <summary>
		/// Gets the positions of all bytes in a packet, except those containing the lengths of blocks.
		/// </summary>
		private static int[] GetContentPositions(byte[] Packet)
		{
			BinaryInput Input = new(Packet);
			List<int> Result = [];

			while (Input.BytesLeft > 0)
			{
				int Length = (int)(Input.ReadVarLenUInt() >> 1);
				Result.AddRange(Enumerable.Range(Input.Position, Length));
				Input.ReadRaw(Length);
			}

			return [.. Result];
		}

		/// <summary>
		/// Two connected parties, that have negotiated keys.
		/// </summary>
		private sealed record Parties(E2eeLayer Initiator, E2eeLayer Responder,
			MemoryTransport Transport1, MemoryTransport Transport2)
		{
			/// <param name="SymmetricCipher">Symmetric cipher to use.</param>
			/// <param name="SignedTransfers">If transfers are signed.</param>
			/// <param name="Endpoint1">Keys of the initiator, or null to create new keys.</param>
			/// <param name="Endpoint2">Keys of the responder, or null to create new keys.</param>
			/// <param name="SharedSecret2">Shared secret known by the responder, or null if it knows
			/// the same secret as the initiator.</param>
			public static async Task<Parties> Create(Type SymmetricCipher, bool SignedTransfers,
				Edwards25519Endpoint? Endpoint1 = null, Edwards25519Endpoint? Endpoint2 = null,
				byte[]? SharedSecret2 = null)
			{
				(MemoryTransport Transport1, MemoryTransport Transport2) = MemoryTransport.CreatePair();
				IE2eSymmetricCipher[] Ciphers = [(IE2eSymmetricCipher)Activator.CreateInstance(SymmetricCipher)!];
				E2eeLayer Initiator = new(Transport1, true, sharedSecret,
					[Endpoint1 ?? new Edwards25519Endpoint()], Ciphers, SignedTransfers, false);
				E2eeLayer Responder = new(Transport2, false, SharedSecret2 ?? sharedSecret,
					[Endpoint2 ?? new Edwards25519Endpoint()], Ciphers, SignedTransfers, false);

				await E2eeKeyDigestTests.Negotiate(Initiator, Responder);

				return new Parties(Initiator, Responder, Transport1, Transport2);
			}
		}
	}
}
