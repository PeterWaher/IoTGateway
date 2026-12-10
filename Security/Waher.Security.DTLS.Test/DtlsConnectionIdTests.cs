using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Security.DTLS.Ciphers;

namespace Waher.Security.DTLS.Test
{
	/// <summary>
	/// Tests Connection Identifiers (CID) for DTLS 1.2, as defined in RFC 9146.
	/// </summary>
	[TestClass]
	public class DtlsConnectionIdTests
	{
		private const string ServerAddress = "server";
		private const string ClientAddress = "client:1";
		private const string ClientAddress2 = "client:2";
		private const string ClientAddress3 = "client:3";

		// Known-answer vectors, computed independently using the AES-CCM implementation of the
		// Python 'cryptography' package, with client_write_key = 00..0f, client_write_IV = a0a1a2a3,
		// nonce_explicit = 0, epoch = 1, sequence_number = 5, cid = deadbeef and content "hello".

		private static readonly byte[] katKey = [0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0a, 0x0b, 0x0c, 0x0d, 0x0e, 0x0f];
		private static readonly byte[] katIv = [0xa0, 0xa1, 0xa2, 0xa3];
		private static readonly byte[] katConnectionId = [0xde, 0xad, 0xbe, 0xef];
		private static readonly byte[] katContent = Encoding.ASCII.GetBytes("hello");

		// RFC 9146 record: DTLSInnerPlaintext = content + real_type (23).
		private static readonly byte[] katConnectionIdRecord =
		[
			0x19, 0xfe, 0xfd, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0xde, 0xad, 0xbe, 0xef, 0x00,
			0x16, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x38, 0x7d, 0xc2, 0xd7, 0xb5, 0x85, 0xf4,
			0xe4, 0x40, 0x15, 0xd7, 0x29, 0x87, 0x78
		];

		// RFC 9146 record: DTLSInnerPlaintext = content + real_type (23) + 3 bytes of zero padding.
		private static readonly byte[] katPaddedConnectionIdRecord =
		[
			0x19, 0xfe, 0xfd, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0xde, 0xad, 0xbe, 0xef, 0x00,
			0x19, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x38, 0x7d, 0xc2, 0xd7, 0xb5, 0x85, 0x86,
			0x1c, 0xfb, 0x85, 0xb9, 0xcf, 0x20, 0xf3, 0xb8, 0x76, 0x5d
		];

		// RFC 9146 record: DTLSInnerPlaintext consisting of 4 zero bytes, i.e. without content type.
		private static readonly byte[] katZeroConnectionIdRecord =
		[
			0x19, 0xfe, 0xfd, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0xde, 0xad, 0xbe, 0xef, 0x00,
			0x14, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x50, 0x18, 0xae, 0xbb, 0x22, 0x3f, 0xfa,
			0x52, 0x7e, 0xf6, 0x86, 0xf2
		];

		// RFC 6347 record, without Connection ID.
		private static readonly byte[] katRecord =
		[
			0x17, 0xfe, 0xfd, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0x00, 0x15, 0x00, 0x00, 0x00,
			0x00, 0x00, 0x00, 0x00, 0x00, 0x38, 0x7d, 0xc2, 0xd7, 0xb5, 0xcf, 0x10, 0xf0, 0x3c, 0x2d, 0x80,
			0xc7, 0x38
		];

		private DtlsTestNetwork network;
		private DtlsTestNode serverNode;
		private DtlsTestNode clientNode;
		private DtlsEndpoint server;
		private DtlsEndpoint client;
		private List<byte[]> serverReceived;
		private List<object> serverReceivedFrom;
		private List<byte[]> clientReceived;
		private List<RemoteEndpointChangedEventArgs> endpointChanges;

		[TestInitialize]
		public void TestInitialize()
		{
			this.network = new DtlsTestNetwork();
			this.serverNode = this.network.AddNode(ServerAddress);
			this.clientNode = this.network.AddNode(ClientAddress);
			this.server = new DtlsEndpoint(DtlsMode.Server, this.serverNode, new Users(new User("testid", "01020304", "HEX")));
			this.client = new DtlsEndpoint(DtlsMode.Client, this.clientNode);
			this.serverReceived = [];
			this.serverReceivedFrom = [];
			this.clientReceived = [];
			this.endpointChanges = [];

			this.server.OnApplicationDataReceived += (Sender, e) =>
			{
				this.serverReceived.Add(e.ApplicationData);
				this.serverReceivedFrom.Add(e.RemoteEndpoint);
				return Task.CompletedTask;
			};

			this.client.OnApplicationDataReceived += (Sender, e) =>
			{
				this.clientReceived.Add(e.ApplicationData);
				return Task.CompletedTask;
			};

			this.server.OnRemoteEndpointChanged += (Sender, e) =>
			{
				this.endpointChanges.Add(e);
				return Task.CompletedTask;
			};
		}

		[TestCleanup]
		public void TestCleanup()
		{
			if (this.client is not null)
			{
				this.client.Dispose();
				this.client = null;
			}

			if (this.server is not null)
			{
				this.server.Dispose();
				this.server = null;
			}
		}

		#region Negotiation

		[TestMethod]
		public Task Test_01_Negotiation_DisabledByDefault()
		{
			Assert.IsNull(this.client.ConnectionIdLength);
			Assert.IsNull(this.server.ConnectionIdLength);

			return this.TestNegotiation(null, null);
		}

		[TestMethod]
		public Task Test_02_Negotiation_ServerOnly()
		{
			return this.TestNegotiation(null, 4);
		}

		[TestMethod]
		public Task Test_03_Negotiation_ClientOnly()
		{
			return this.TestNegotiation(4, null);
		}

		[TestMethod]
		public Task Test_04_Negotiation_ClientEmpty_ServerConnectionId()
		{
			return this.TestNegotiation(0, 4);
		}

		[TestMethod]
		public Task Test_05_Negotiation_Bidirectional()
		{
			return this.TestNegotiation(3, 5);
		}

		[TestMethod]
		public Task Test_06_Negotiation_BothEmpty()
		{
			return this.TestNegotiation(0, 0);
		}

		[TestMethod]
		public Task Test_07_Negotiation_ClientConnectionId_ServerEmpty()
		{
			return this.TestNegotiation(4, 0);
		}

		[TestMethod]
		public Task Test_08_Negotiation_MaximumLength()
		{
			return this.TestNegotiation(255, 255);
		}

		private async Task TestNegotiation(int? ClientLength, int? ServerLength)
		{
			await this.Handshake(ClientLength, ServerLength);

			EndpointState Client = this.GetClientState();
			EndpointState Server = this.GetServerState(ClientAddress);
			bool Negotiated = ClientLength.HasValue && ServerLength.HasValue;

			// The client offers a Connection ID only if enabled, and the same offer is repeated
			// in the ClientHello sent in response to the HelloVerifyRequest.

			byte[] Offer = GetHelloExtensions(this.clientNode.Sent[0].Key);
			byte[] Offer2 = GetHelloExtensions(this.clientNode.Sent[1].Key);

			if (ClientLength.HasValue)
			{
				AssertConnectionIdExtension(Offer, ClientLength.Value);
				CollectionAssert.AreEqual(Offer, Offer2);
			}
			else
			{
				Assert.IsNull(Offer);
				Assert.IsNull(Offer2);
			}

			// The server only responds with a Connection ID, if both endpoints support them.

			byte[] Response = GetHelloExtensions(this.serverNode.Sent[1].Key);

			if (Negotiated)
				AssertConnectionIdExtension(Response, ServerLength.Value);
			else
				Assert.IsNull(Response);

			Assert.AreEqual(Negotiated, Client.ConnectionIdNegotiated);
			Assert.AreEqual(Negotiated, Server.ConnectionIdNegotiated);

			if (Negotiated)
			{
				Assert.AreEqual(ClientLength.Value, Client.LocalConnectionId.Length);
				Assert.AreEqual(ServerLength.Value, Server.LocalConnectionId.Length);
				CollectionAssert.AreEqual(Server.LocalConnectionId, Client.RemoteConnectionId);
				CollectionAssert.AreEqual(Client.LocalConnectionId, Server.RemoteConnectionId);
				CollectionAssert.AreEqual(Server.LocalConnectionId, Response[7..]);
				CollectionAssert.AreEqual(Client.LocalConnectionId, Offer[7..]);
			}
			else
			{
				Assert.IsNull(Client.LocalConnectionId);
				Assert.IsNull(Client.RemoteConnectionId);
				Assert.IsNull(Server.LocalConnectionId);
				Assert.IsNull(Server.RemoteConnectionId);
			}

			bool ToServer = Negotiated && ServerLength.Value > 0;
			bool ToClient = Negotiated && ClientLength.Value > 0;

			// Once encryption is enabled, records use the Connection ID format, if a non-zero-length
			// Connection ID has been negotiated for the direction. ChangeCipherSpec is sent in plaintext.

			CollectionAssert.AreEqual(new byte[] { 22, 20, (byte)(ToServer ? 25 : 22) },
				RecordTypes(this.clientNode.Sent[2].Key, ServerLength ?? 0));

			CollectionAssert.AreEqual(new byte[] { 20, (byte)(ToClient ? 25 : 22) },
				RecordTypes(this.serverNode.Sent[2].Key, ClientLength ?? 0));

			KeyValuePair<byte[], byte[]> Records = await this.ExchangeApplicationData();

			if (ToServer)
				AssertConnectionIdRecord(Records.Key, Server.LocalConnectionId);
			else
				AssertRecord(Records.Key, ContentType.application_data);

			if (ToClient)
				AssertConnectionIdRecord(Records.Value, Client.LocalConnectionId);
			else
				AssertRecord(Records.Value, ContentType.application_data);
		}

		#endregion

		#region Record protection

		[TestMethod]
		public async Task Test_09_KnownAnswer_Encrypt()
		{
			using TLS_PSK_WITH_AES_128_CCM_8 Cipher = new();
			using EndpointState State = CreateKnownAnswerState(this.client, true, Cipher, katConnectionId);

			await this.client.SendRecord(ContentType.application_data, katContent, false, false, State);

			CollectionAssert.AreEqual(katConnectionIdRecord, this.clientNode.Sent[^1].Key);
		}

		[TestMethod]
		public async Task Test_10_KnownAnswer_Encrypt_WithoutConnectionId()
		{
			// Records without Connection IDs remain as defined in RFC 6347.

			using TLS_PSK_WITH_AES_128_CCM_8 Cipher = new();
			using EndpointState State = CreateKnownAnswerState(this.client, true, Cipher, null);

			await this.client.SendRecord(ContentType.application_data, katContent, false, false, State);

			CollectionAssert.AreEqual(katRecord, this.clientNode.Sent[^1].Key);
		}

		[TestMethod]
		public async Task Test_11_KnownAnswer_Encrypt_EmptyConnectionId()
		{
			// A zero-length Connection ID means records are sent as defined in RFC 6347.

			using TLS_PSK_WITH_AES_128_CCM_8 Cipher = new();
			using EndpointState State = CreateKnownAnswerState(this.client, true, Cipher, []);

			await this.client.SendRecord(ContentType.application_data, katContent, false, false, State);

			CollectionAssert.AreEqual(katRecord, this.clientNode.Sent[^1].Key);
		}

		[TestMethod]
		public async Task Test_12_KnownAnswer_Decrypt()
		{
			Assert.IsTrue(await this.ReceiveKnownAnswerRecord(katConnectionIdRecord, katConnectionId));
			Assert.AreEqual(1, this.serverReceived.Count);
			CollectionAssert.AreEqual(katContent, this.serverReceived[0]);
		}

		[TestMethod]
		public async Task Test_13_KnownAnswer_Decrypt_Padding()
		{
			Assert.IsTrue(await this.ReceiveKnownAnswerRecord(katPaddedConnectionIdRecord, katConnectionId));
			Assert.AreEqual(1, this.serverReceived.Count);
			CollectionAssert.AreEqual(katContent, this.serverReceived[0]);
		}

		[TestMethod]
		public async Task Test_14_KnownAnswer_Decrypt_MissingContentType()
		{
			Assert.IsFalse(await this.ReceiveKnownAnswerRecord(katZeroConnectionIdRecord, katConnectionId));
			Assert.AreEqual(0, this.serverReceived.Count);
		}

		[TestMethod]
		public async Task Test_15_KnownAnswer_Decrypt_WithoutConnectionId()
		{
			Assert.IsTrue(await this.ReceiveKnownAnswerRecord(katRecord, null));
			Assert.AreEqual(1, this.serverReceived.Count);
			CollectionAssert.AreEqual(katContent, this.serverReceived[0]);
		}

		[TestMethod]
		public async Task Test_16_KnownAnswer_Decrypt_ConnectionIdMismatch()
		{
			// A record with a Connection ID other than the one negotiated is dropped, and so is
			// a record without Connection ID, if a Connection ID is expected.

			Assert.IsFalse(await this.ReceiveKnownAnswerRecord(katConnectionIdRecord, katConnectionId,
				[0xde, 0xad, 0xbe, 0xee]));
			Assert.IsFalse(await this.ReceiveKnownAnswerRecord(katRecord, null, katConnectionId));
			Assert.IsFalse(await this.ReceiveKnownAnswerRecord(katConnectionIdRecord, katConnectionId, []));
			Assert.IsFalse(await this.ReceiveKnownAnswerRecord(katConnectionIdRecord, katConnectionId, null));
			Assert.AreEqual(0, this.serverReceived.Count);
		}

		[TestMethod]
		public async Task Test_17_IndependentDecryption()
		{
			// Decrypts a record sent in a negotiated session, using the additional data and
			// DTLSInnerPlaintext structure defined in RFC 9146.

			await this.Handshake(0, 4);

			EndpointState Server = this.GetServerState(ClientAddress);
			byte[] ConnectionId = Server.LocalConnectionId;
			int n = ConnectionId.Length;
			byte[] Packet = await Intercept(this.clientNode, () => this.client.SendApplicationData([1, 2, 3], ServerAddress));

			AssertConnectionIdRecord(Packet, ConnectionId);

			int TagLength = Server.currentCipher.Name.EndsWith("_8") ? 8 : 16;
			byte[] Nonce = [.. Server.client_write_IV, .. Packet[(13 + n)..(21 + n)]];
			byte[] Ciphertext = Packet[(21 + n)..];
			int InnerPlaintextLength = Ciphertext.Length - TagLength;
			byte[] AdditionalData =
			[
				0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff,
				(byte)ContentType.tls12_cid, (byte)n, (byte)ContentType.tls12_cid,
				.. Packet[1..11],   // Version, epoch, sequence number.
				.. ConnectionId,
				(byte)(InnerPlaintextLength >> 8), (byte)InnerPlaintextLength
			];

			using AesCcm AesCcm = new(Server.client_write_key.Length * 8, TagLength, 12);
			byte[] InnerPlaintext = AesCcm.AuthenticateAndDecrypt(Ciphertext, AdditionalData, Nonce,
				Server.client_write_key);

			CollectionAssert.AreEqual(new byte[] { 1, 2, 3, (byte)ContentType.application_data }, InnerPlaintext);

			await this.serverNode.Receive(Packet, ClientAddress);
			Assert.AreEqual(1, this.serverReceived.Count);
			CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, this.serverReceived[0]);
		}

		[TestMethod]
		public async Task Test_18_UnknownConnectionId()
		{
			await this.Handshake(0, 4);

			byte[] Packet = await Intercept(this.clientNode, () => this.client.SendApplicationData([1], ServerAddress));
			byte[] Tampered = (byte[])Packet.Clone();
			Tampered[11] ^= 1;

			await this.serverNode.Receive(Tampered, ClientAddress);
			Assert.AreEqual(0, this.serverReceived.Count);

			await this.serverNode.Receive(Packet, ClientAddress);
			Assert.AreEqual(1, this.serverReceived.Count);
		}

		[TestMethod]
		public async Task Test_19_TamperedHeader()
		{
			// The record header, including the sequence number, is authenticated.

			await this.Handshake(0, 4);

			byte[] Packet = await Intercept(this.clientNode, () => this.client.SendApplicationData([1], ServerAddress));
			byte[] Tampered = (byte[])Packet.Clone();
			Tampered[10] ^= 1;

			await this.serverNode.Receive(Tampered, ClientAddress);
			Assert.AreEqual(0, this.serverReceived.Count);

			await this.serverNode.Receive(Packet, ClientAddress);
			await this.serverNode.Receive(Packet, ClientAddress);    // Replay
			Assert.AreEqual(1, this.serverReceived.Count);
		}

		[TestMethod]
		public async Task Test_20_ConnectionIdExpected()
		{
			// §3, RFC 9146: If a non-zero-length Connection ID is expected, records without
			// Connection ID are invalid.

			await this.Handshake(0, 4);

			EndpointState Client = this.GetClientState();
			byte[] ConnectionId = Client.currentWriteConnectionId;

			Client.currentWriteConnectionId = [];
			await this.client.SendApplicationData([1], ServerAddress);
			AssertRecord(this.clientNode.Sent[^1].Key, ContentType.application_data);
			Assert.AreEqual(0, this.serverReceived.Count);

			Client.currentWriteConnectionId = ConnectionId;
			await this.client.SendApplicationData([2], ServerAddress);
			Assert.AreEqual(1, this.serverReceived.Count);
			CollectionAssert.AreEqual(new byte[] { 2 }, this.serverReceived[0]);
		}

		[TestMethod]
		public async Task Test_21_ConnectionIdNotExpected()
		{
			// Records with Connection IDs are invalid, if no Connection ID has been negotiated
			// for the direction.

			await this.Handshake(0, 0);

			EndpointState Server = this.GetServerState(ClientAddress);
			byte[] Packet = await Intercept(this.clientNode, () => this.client.SendApplicationData([1], ServerAddress));

			AssertRecord(Packet, ContentType.application_data);

			DTLSPlaintext Record = new()
			{
				type = ContentType.tls12_cid,
				version = new ProtocolVersion { major = 254, minor = 253 },
				epoch = 1,
				sequence_number = 1000,
				length = (ushort)(Packet.Length - 13),
				fragment = Packet[13..],
				datagram = Packet,
				recordOffset = 0,
				cid = [1, 2, 3, 4],
				remoteEndpoint = ClientAddress
			};

			Assert.IsFalse(await this.server.RecordReceived(Record, Packet, 0, Server, true));
			Assert.AreEqual(0, this.serverReceived.Count);

			await this.serverNode.Receive(Packet, ClientAddress);
			Assert.AreEqual(1, this.serverReceived.Count);
		}

		[TestMethod]
		public async Task Test_22_PlaintextRecordLimit()
		{
			// §5, RFC 9146: The DTLSInnerPlaintext, which includes the content type, is limited
			// to 2^14 bytes.

			await this.Handshake(0, 4);

			await this.client.SendApplicationData(new byte[16383], ServerAddress);
			await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() =>
				this.client.SendApplicationData(new byte[16384], ServerAddress));

			// No Connection ID is used from server to client.
			await this.server.SendApplicationData(new byte[16384], ClientAddress);

			Assert.AreEqual(1, this.serverReceived.Count);
			Assert.AreEqual(16383, this.serverReceived[0].Length);
			Assert.AreEqual(1, this.clientReceived.Count);
			Assert.AreEqual(16384, this.clientReceived[0].Length);
		}

		#endregion

		#region Configuration and extension encoding

		[TestMethod]
		public void Test_23_ConnectionIdLength_Validation()
		{
			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => { this.server.ConnectionIdLength = -1; });
			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => { this.server.ConnectionIdLength = 256; });
			Assert.IsNull(this.server.ConnectionIdLength);

			this.server.ConnectionIdLength = 0;
			Assert.AreEqual(0, this.server.ConnectionIdLength.Value);

			this.server.ConnectionIdLength = 255;
			Assert.AreEqual(255, this.server.ConnectionIdLength.Value);

			this.server.ConnectionIdLength = null;
			Assert.IsNull(this.server.ConnectionIdLength);
		}

		[TestMethod]
		public void Test_24_Extension_Encoding()
		{
			CollectionAssert.AreEqual(new byte[] { 0x00, 0x09, 0x00, 0x36, 0x00, 0x05, 0x04, 0xde, 0xad, 0xbe, 0xef },
				DtlsEndpoint.EncodeConnectionIdExtension([0xde, 0xad, 0xbe, 0xef]));

			CollectionAssert.AreEqual(new byte[] { 0x00, 0x05, 0x00, 0x36, 0x00, 0x01, 0x00 },
				DtlsEndpoint.EncodeConnectionIdExtension([]));

			byte[] ConnectionId;

			Assert.IsTrue(DtlsEndpoint.TryParseConnectionId([0x00], out ConnectionId));
			Assert.AreEqual(0, ConnectionId.Length);

			Assert.IsTrue(DtlsEndpoint.TryParseConnectionId([0x02, 0x01, 0x02], out ConnectionId));
			CollectionAssert.AreEqual(new byte[] { 0x01, 0x02 }, ConnectionId);

			Assert.IsFalse(DtlsEndpoint.TryParseConnectionId([], out _));
			Assert.IsFalse(DtlsEndpoint.TryParseConnectionId([0x03, 0x01, 0x02], out _));
			Assert.IsFalse(DtlsEndpoint.TryParseConnectionId([0x01, 0x01, 0x02], out _));
		}

		[TestMethod]
		public void Test_25_Extension_Parsing()
		{
			// Prefix byte, representing the hello message preceding the extensions.

			Dictionary<ushort, byte[]> Extensions = DtlsEndpoint.ParseExtensions([0xaa], 1);
			Assert.IsNotNull(Extensions);
			Assert.AreEqual(0, Extensions.Count);

			Extensions = DtlsEndpoint.ParseExtensions([0xaa, 0x00, 0x00], 1);
			Assert.IsNotNull(Extensions);
			Assert.AreEqual(0, Extensions.Count);

			Extensions = DtlsEndpoint.ParseExtensions([0xaa, 0x00, 0x09, 0x00, 0x36, 0x00, 0x05, 0x04, 0xde, 0xad, 0xbe, 0xef], 1);
			Assert.IsNotNull(Extensions);
			Assert.AreEqual(1, Extensions.Count);
			CollectionAssert.AreEqual(new byte[] { 0x04, 0xde, 0xad, 0xbe, 0xef }, Extensions[54]);

			Extensions = DtlsEndpoint.ParseExtensions([0xaa, 0x00, 0x0a, 0x00, 0x36, 0x00, 0x01, 0x00, 0x00, 0x0f, 0x00, 0x01, 0x01], 1);
			Assert.IsNotNull(Extensions);
			Assert.AreEqual(2, Extensions.Count);
			CollectionAssert.AreEqual(new byte[] { 0x00 }, Extensions[54]);
			CollectionAssert.AreEqual(new byte[] { 0x01 }, Extensions[15]);

			Assert.IsNull(DtlsEndpoint.ParseExtensions([0xaa, 0x00], 1));                                    // Truncated length.
			Assert.IsNull(DtlsEndpoint.ParseExtensions([0xaa, 0x00, 0x05, 0x00, 0x36, 0x00, 0x01], 1));      // Length mismatch.
			Assert.IsNull(DtlsEndpoint.ParseExtensions([0xaa, 0x00, 0x03, 0x00, 0x36, 0x00], 1));            // Truncated extension header.
			Assert.IsNull(DtlsEndpoint.ParseExtensions([0xaa, 0x00, 0x05, 0x00, 0x36, 0x00, 0x05, 0x01], 1)); // Truncated extension data.
			Assert.IsNull(DtlsEndpoint.ParseExtensions([0xaa, 0x00, 0x04, 0x00, 0x36, 0x00, 0x00, 0x01], 1)); // Trailing data.
			Assert.IsNull(DtlsEndpoint.ParseExtensions([0xaa, 0x00, 0x0a, 0x00, 0x36, 0x00, 0x01, 0x00, 0x00, 0x36, 0x00, 0x01, 0x00], 1));  // Duplicate.
		}

		[TestMethod]
		public async Task Test_26_MalformedClientHelloExtension()
		{
			this.client.ConnectionIdLength = 4;
			this.server.ConnectionIdLength = 4;

			bool ClientFailed = false;
			this.client.OnHandshakeFailed += (Sender, e) => { ClientFailed = true; return Task.CompletedTask; };
			this.client.OnSessionFailed += (Sender, e) => { ClientFailed = true; return Task.CompletedTask; };

			// Intercept the ClientHello sent in response to the HelloVerifyRequest.

			int NrSent = 0;
			this.clientNode.DropOutgoing = Packet => ++NrSent == 2;
			await this.client.StartHandshake(ServerAddress, new PresharedKey("testid", [1, 2, 3, 4]));
			this.clientNode.DropOutgoing = null;

			byte[] Malformed = (byte[])this.clientNode.Dropped[0].Clone();
			Malformed[^5]++;    // Length of Connection ID does not match length of extension.

			await this.serverNode.Receive(Malformed, ClientAddress);

			AssertAlert(this.serverNode.Sent[^1].Key, AlertDescription.decode_error);
			Assert.IsFalse(this.serverNode.Sent.Exists(P => IsHandshake(P.Key, HandshakeType.server_hello)));
			Assert.IsTrue(ClientFailed);
		}

		[TestMethod]
		public Task Test_27_UnsolicitedServerHelloExtension()
		{
			// §7.4.1.4, RFC 5246: Only extensions offered by the client may be returned.

			return this.ModifiedServerHello(Flight => Flight[ServerHelloExtensionType + 1] = 55,
				AlertDescription.unsupported_extension);
		}

		[TestMethod]
		public Task Test_28_MalformedServerHelloExtension()
		{
			return this.ModifiedServerHello(Flight => Flight[ServerHelloExtensionType + 4]++,
				AlertDescription.decode_error);
		}

		// Position of extension type of first extension in a flight starting with a ServerHello:
		// Record header (13) + handshake header (12) + ServerHello (70) + extensions length (2).
		private const int ServerHelloExtensionType = 13 + 12 + 70 + 2;

		private async Task ModifiedServerHello(Action<byte[]> Modify, AlertDescription ExpectedAlert)
		{
			this.client.ConnectionIdLength = 0;
			this.server.ConnectionIdLength = 4;

			bool ClientFailed = false;
			this.client.OnHandshakeFailed += (Sender, e) => { ClientFailed = true; return Task.CompletedTask; };

			// Intercept the flight containing the ServerHello.

			int NrSent = 0;
			this.serverNode.DropOutgoing = Packet => ++NrSent == 2;
			await this.client.StartHandshake(ServerAddress, new PresharedKey("testid", [1, 2, 3, 4]));
			this.serverNode.DropOutgoing = null;

			byte[] Flight = (byte[])this.serverNode.Dropped[0].Clone();
			Assert.IsTrue(IsHandshake(Flight, HandshakeType.server_hello));
			Assert.AreEqual((byte)0, Flight[ServerHelloExtensionType]);
			Assert.AreEqual((byte)ExtensionType.connection_id, Flight[ServerHelloExtensionType + 1]);

			Modify(Flight);
			await this.clientNode.Receive(Flight, ServerAddress);

			Assert.IsTrue(ClientFailed);
			AssertAlert(this.clientNode.Sent[^1].Key, ExpectedAlert);
			Assert.IsFalse(this.client.TryGetState(ServerAddress, out _));
		}

		#endregion

		#region Address updates

		[TestMethod]
		public async Task Test_29_AddressChange()
		{
			await this.Handshake(0, 4);

			EndpointState Server = this.GetServerState(ClientAddress);

			await this.client.SendApplicationData([1], ServerAddress);

			this.clientNode.Address = ClientAddress2;     // NAT rebinding.
			await this.client.SendApplicationData([2], ServerAddress);

			CollectionAssert.AreEqual(new object[] { ClientAddress, ClientAddress2 }, this.serverReceivedFrom);
			Assert.AreEqual(1, this.endpointChanges.Count);
			Assert.AreEqual<object>(ClientAddress, this.endpointChanges[0].OldRemoteEndpoint);
			Assert.AreEqual<object>(ClientAddress2, this.endpointChanges[0].RemoteEndpoint);
			Assert.AreEqual("testid", this.endpointChanges[0].IdentityString);

			Assert.AreSame(Server, this.GetServerState(ClientAddress2));
			Assert.IsFalse(this.server.TryGetState(ClientAddress, out _));
			Assert.AreEqual(DtlsState.SessionEstablished, Server.State);

			// Responses are sent to the new address.

			await this.server.SendApplicationData([3], ClientAddress2);
			Assert.AreEqual<object>(ClientAddress2, this.serverNode.Sent[^1].Value);
			Assert.AreEqual(1, this.clientReceived.Count);
			CollectionAssert.AreEqual(new byte[] { 3 }, this.clientReceived[0]);

			await Assert.ThrowsExactlyAsync<DtlsException>(() => this.server.SendApplicationData([4], ClientAddress));
		}

		[TestMethod]
		public async Task Test_30_NoAddressChange_OlderRecord()
		{
			// §6, RFC 9146: Only records newer than any previously received record can change
			// the address. Older records are still valid.

			await this.Handshake(0, 4);

			byte[] Delayed = await Intercept(this.clientNode, () => this.client.SendApplicationData([1], ServerAddress));

			this.clientNode.Address = ClientAddress2;
			await this.client.SendApplicationData([2], ServerAddress);

			await this.serverNode.Receive(Delayed, ClientAddress3);

			Assert.AreEqual(2, this.serverReceived.Count);
			CollectionAssert.AreEqual(new byte[] { 2 }, this.serverReceived[0]);
			CollectionAssert.AreEqual(new byte[] { 1 }, this.serverReceived[1]);
			CollectionAssert.AreEqual(new object[] { ClientAddress2, ClientAddress2 }, this.serverReceivedFrom);
			Assert.AreEqual(1, this.endpointChanges.Count);
			Assert.IsTrue(this.server.TryGetState(ClientAddress2, out _));
			Assert.IsFalse(this.server.TryGetState(ClientAddress3, out _));
		}

		[TestMethod]
		public async Task Test_31_NoAddressChange_ForgedRecord()
		{
			// §6, RFC 9146: Only cryptographically verified records can change the address.

			await this.Handshake(0, 4);

			byte[] Packet = await Intercept(this.clientNode, () => this.client.SendApplicationData([1], ServerAddress));
			byte[] Forged = (byte[])Packet.Clone();
			Forged[^1] ^= 1;

			await this.serverNode.Receive(Forged, ClientAddress2);

			Assert.AreEqual(0, this.serverReceived.Count);
			Assert.AreEqual(0, this.endpointChanges.Count);
			Assert.IsTrue(this.server.TryGetState(ClientAddress, out _));
			Assert.IsFalse(this.server.TryGetState(ClientAddress2, out _));

			await this.serverNode.Receive(Packet, ClientAddress2);

			Assert.AreEqual(1, this.serverReceived.Count);
			Assert.AreEqual(1, this.endpointChanges.Count);
			Assert.IsTrue(this.server.TryGetState(ClientAddress2, out _));
		}

		[TestMethod]
		public async Task Test_32_NoAddressChange_WithoutConnectionId()
		{
			// Without Connection IDs, sessions are identified by address (RFC 6347).

			await this.Handshake(null, null);

			this.clientNode.Address = ClientAddress2;
			await this.client.SendApplicationData([1], ServerAddress);

			Assert.AreEqual(0, this.serverReceived.Count);
			Assert.AreEqual(0, this.endpointChanges.Count);
			Assert.AreEqual(DtlsState.SessionEstablished, this.GetServerState(ClientAddress).State);
		}

		[TestMethod]
		public async Task Test_33_NoAddressChange_ServerEmptyConnectionId()
		{
			// If the server does not ask for a Connection ID, records sent to it do not carry
			// one, and the session cannot follow the client to a new address.

			await this.Handshake(4, 0);

			this.clientNode.Address = ClientAddress2;
			await this.client.SendApplicationData([1], ServerAddress);

			Assert.AreEqual(0, this.serverReceived.Count);
			Assert.AreEqual(0, this.endpointChanges.Count);
		}

		[TestMethod]
		public async Task Test_34_NoAddressChange_AddressInUse()
		{
			// A session never takes over the address of another active session.

			DtlsTestNode Node2 = this.network.AddNode("client2:1");
			using DtlsEndpoint Client2 = new(DtlsMode.Client, Node2);
			Client2.ConnectionIdLength = 0;

			await this.Handshake(0, 4);
			await Handshake(Client2);

			byte[] Packet = await Intercept(this.clientNode, () => this.client.SendApplicationData([1], ServerAddress));
			await this.serverNode.Receive(Packet, "client2:1");

			CollectionAssert.AreEqual(new object[] { ClientAddress }, this.serverReceivedFrom);
			Assert.AreEqual(0, this.endpointChanges.Count);

			await Client2.SendApplicationData([2], ServerAddress);
			CollectionAssert.AreEqual(new object[] { ClientAddress, "client2:1" }, this.serverReceivedFrom);
			Assert.AreNotSame(this.GetServerState(ClientAddress), this.GetServerState("client2:1"));
		}

		#endregion

		#region Session life-cycle

		[TestMethod]
		public async Task Test_35_FinalFlightRetransmission()
		{
			// The final flight of the server is lost. The client retransmits its final flight,
			// including the Finished message protected using the Connection ID.

			bool Dropped = false;
			this.clientNode.DropIncoming = Packet =>
			{
				if (!Dropped && Packet[0] == (byte)ContentType.change_cipher_spec)
				{
					Dropped = true;
					return true;
				}
				else
					return false;
			};

			await this.Handshake(0, 4);
			Assert.IsTrue(Dropped);

			EndpointState Server = this.GetServerState(ClientAddress);
			int NrFinished = 0;

			foreach (KeyValuePair<byte[], object> P in this.clientNode.Sent)
			{
				List<byte> Types = RecordTypes(P.Key, 4);
				if (Types.Count == 3 && Types[2] == (byte)ContentType.tls12_cid)
					NrFinished++;
			}

			Assert.IsTrue(NrFinished >= 2);
			AssertConnectionIdRecord((await this.ExchangeApplicationData()).Key, Server.LocalConnectionId);
		}

		[TestMethod]
		public async Task Test_36_GracefulShutdown()
		{
			await this.Handshake(4, 4);

			TaskCompletionSource<DtlsState> ServerState = new();
			this.server.OnStateChanged += (Sender, e) =>
			{
				ServerState.TrySetResult(e.State);
				return Task.CompletedTask;
			};

			int i = this.clientNode.Sent.Count;
			this.client.Dispose();
			this.client = null;

			Assert.AreEqual(DtlsState.Closed, await ServerState.Task.WaitAsync(TimeSpan.FromSeconds(10)));

			// The close_notify alert is protected using the Connection ID.
			Assert.AreEqual((byte)ContentType.tls12_cid, this.clientNode.Sent[i].Key[0]);
		}

		[TestMethod]
		public async Task Test_37_ClosedSessionReleasesConnectionId()
		{
			await this.Handshake(0, 4);

			byte[] ConnectionId = this.GetServerState(ClientAddress).LocalConnectionId;
			byte[] Packet = await Intercept(this.clientNode, () => this.client.SendApplicationData([1], ServerAddress));

			this.server.CloseSession(ClientAddress);
			Assert.IsFalse(this.server.TryGetState(ClientAddress, out _));

			// Records with a released Connection ID are dropped, and do not create new states.

			await this.serverNode.Receive(Packet, ClientAddress2);
			Assert.AreEqual(0, this.serverReceived.Count);
			Assert.IsFalse(this.server.TryGetState(ClientAddress2, out _));

			// A new session can be negotiated.

			await Handshake(this.client);
			byte[] ConnectionId2 = this.GetServerState(ClientAddress).LocalConnectionId;
			Assert.AreEqual(4, ConnectionId2.Length);
			CollectionAssert.AreNotEqual(ConnectionId, ConnectionId2);

			await this.ExchangeApplicationData();
		}

		[TestMethod]
		public async Task Test_38_ConnectionIdLengthChanged()
		{
			// Sessions with Connection IDs of different lengths can coexist, if the length
			// is changed during the life-time of the endpoint.

			await this.Handshake(0, 4);

			this.server.ConnectionIdLength = 8;

			DtlsTestNode Node2 = this.network.AddNode("client2:1");
			using DtlsEndpoint Client2 = new(DtlsMode.Client, Node2);
			Client2.ConnectionIdLength = 0;
			await Handshake(Client2);

			Assert.AreEqual(4, this.GetServerState(ClientAddress).LocalConnectionId.Length);
			Assert.AreEqual(8, this.GetServerState("client2:1").LocalConnectionId.Length);

			this.clientNode.Address = ClientAddress2;
			Node2.Address = "client2:2";

			await this.client.SendApplicationData([1], ServerAddress);
			await Client2.SendApplicationData([2], ServerAddress);

			CollectionAssert.AreEqual(new object[] { ClientAddress2, "client2:2" }, this.serverReceivedFrom);
			Assert.AreEqual(2, this.endpointChanges.Count);
		}

		#endregion

		#region Constructors

		[TestMethod]
		public void Test_39_Constructors()
		{
			Users Users = new(new User("testid", "01020304", "HEX"));
			DtlsTestNode Node = this.network.AddNode("constructors");

			using (DtlsEndpoint Endpoint = new(DtlsMode.Client, Node, 0))
			{
				Assert.AreEqual(0, Endpoint.ConnectionIdLength.Value);
				Assert.IsNull(Endpoint.Users);
			}

			using (DtlsEndpoint Endpoint = new(DtlsMode.Server, Node, Users, 4))
			{
				Assert.AreEqual(4, Endpoint.ConnectionIdLength.Value);
				Assert.AreSame(Users, Endpoint.Users);
				Assert.IsNull(Endpoint.RequiredPrivilege);
			}

			using (DtlsEndpoint Endpoint = new(DtlsMode.Server, Node, Users, "Privilege", 255))
			{
				Assert.AreEqual(255, Endpoint.ConnectionIdLength.Value);
				Assert.AreSame(Users, Endpoint.Users);
				Assert.AreEqual("Privilege", Endpoint.RequiredPrivilege);
			}

			// Existing constructors leave Connection IDs disabled.

			using (DtlsEndpoint Endpoint = new(DtlsMode.Client, Node))
				Assert.IsNull(Endpoint.ConnectionIdLength);

			using (DtlsEndpoint Endpoint = new(DtlsMode.Server, Node, Users))
				Assert.IsNull(Endpoint.ConnectionIdLength);

			using (DtlsEndpoint Endpoint = new(DtlsMode.Server, Node, Users, "Privilege"))
				Assert.IsNull(Endpoint.ConnectionIdLength);

			using (DtlsEndpoint Endpoint = new(DtlsMode.Server, Node, Users, (string)null))
				Assert.IsNull(Endpoint.ConnectionIdLength);

			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => { new DtlsEndpoint(DtlsMode.Client, Node, -1); });
			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => { new DtlsEndpoint(DtlsMode.Server, Node, Users, 256); });
			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => { new DtlsEndpoint(DtlsMode.Server, Node, Users, "Privilege", -1); });
		}

		[TestMethod]
		public async Task Test_40_Handshake_ConstructorConfiguration()
		{
			// Connection IDs configured when creating the endpoints.

			this.client.Dispose();
			this.server.Dispose();

			this.server = new DtlsEndpoint(DtlsMode.Server, this.serverNode, new Users(new User("testid", "01020304", "HEX")), 4);
			this.client = new DtlsEndpoint(DtlsMode.Client, this.clientNode, 0);

			List<byte[]> Received = [];
			this.server.OnApplicationDataReceived += (Sender, e) =>
			{
				Received.Add(e.ApplicationData);
				return Task.CompletedTask;
			};

			await Handshake(this.client);

			EndpointState Client = this.GetClientState();
			EndpointState Server = this.GetServerState(ClientAddress);

			Assert.IsTrue(Client.ConnectionIdNegotiated);
			Assert.IsTrue(Server.ConnectionIdNegotiated);
			Assert.AreEqual(4, Server.LocalConnectionId.Length);
			Assert.AreEqual(0, Client.LocalConnectionId.Length);

			await this.client.SendApplicationData([1, 2, 3], ServerAddress);

			AssertConnectionIdRecord(this.clientNode.Sent[^1].Key, Server.LocalConnectionId);
			Assert.AreEqual(1, Received.Count);
			CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, Received[0]);
		}

		#endregion

		#region Helper methods

		private async Task Handshake(int? ClientConnectionIdLength, int? ServerConnectionIdLength)
		{
			this.client.ConnectionIdLength = ClientConnectionIdLength;
			this.server.ConnectionIdLength = ServerConnectionIdLength;

			await Handshake(this.client);

			Assert.AreEqual(DtlsState.SessionEstablished, this.GetClientState().State);
			Assert.AreEqual(DtlsState.SessionEstablished, this.GetServerState(ClientAddress).State);
		}

		private static async Task Handshake(DtlsEndpoint Client)
		{
			TaskCompletionSource<bool> Result = new();

			Client.OnHandshakeSuccessful += (Sender, e) =>
			{
				Result.TrySetResult(true);
				return Task.CompletedTask;
			};

			Client.OnHandshakeFailed += (Sender, e) =>
			{
				Result.TrySetResult(false);
				return Task.CompletedTask;
			};

			await Client.StartHandshake(ServerAddress, new PresharedKey("testid", [1, 2, 3, 4]));

			Assert.IsTrue(await Result.Task.WaitAsync(TimeSpan.FromSeconds(10)));
		}

		private async Task<KeyValuePair<byte[], byte[]>> ExchangeApplicationData()
		{
			int i = this.clientNode.Sent.Count;
			int j = this.serverNode.Sent.Count;
			int k = this.serverReceived.Count;
			int l = this.clientReceived.Count;

			await this.client.SendApplicationData([1, 2, 3], ServerAddress);
			await this.server.SendApplicationData([4, 5, 6], this.clientNode.Address);

			Assert.AreEqual(k + 1, this.serverReceived.Count);
			Assert.AreEqual(l + 1, this.clientReceived.Count);
			CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, this.serverReceived[k]);
			CollectionAssert.AreEqual(new byte[] { 4, 5, 6 }, this.clientReceived[l]);

			Assert.AreEqual(i + 1, this.clientNode.Sent.Count);
			Assert.AreEqual(j + 1, this.serverNode.Sent.Count);

			return new KeyValuePair<byte[], byte[]>(this.clientNode.Sent[i].Key, this.serverNode.Sent[j].Key);
		}

		private static async Task<byte[]> Intercept(DtlsTestNode Node, Func<Task> Action)
		{
			int i = Node.Dropped.Count;

			Node.DropOutgoing = Packet => true;
			try
			{
				await Action();
			}
			finally
			{
				Node.DropOutgoing = null;
			}

			Assert.AreEqual(i + 1, Node.Dropped.Count);

			return Node.Dropped[i];
		}

		private EndpointState GetClientState()
		{
			Assert.IsTrue(this.client.TryGetState(ServerAddress, out EndpointState State));
			return State;
		}

		private EndpointState GetServerState(object RemoteEndpoint)
		{
			Assert.IsTrue(this.server.TryGetState(RemoteEndpoint, out EndpointState State));
			return State;
		}

		private static EndpointState CreateKnownAnswerState(DtlsEndpoint Endpoint, bool IsClient,
			ICipher Cipher, byte[] ConnectionId)
		{
			return new EndpointState(Endpoint, "peer")
			{
				isClient = IsClient,
				state = DtlsState.SessionEstablished,
				currentEpoch = 1,
				readEpoch = 1,
				currentSeqNr = 5,
				currentCipher = Cipher,
				client_write_key = katKey,
				client_write_IV = katIv,
				currentReadConnectionId = IsClient ? null : ConnectionId,
				currentWriteConnectionId = IsClient ? ConnectionId : null
			};
		}

		private Task<bool> ReceiveKnownAnswerRecord(byte[] Packet, byte[] ConnectionId)
		{
			return this.ReceiveKnownAnswerRecord(Packet, ConnectionId, ConnectionId);
		}

		private async Task<bool> ReceiveKnownAnswerRecord(byte[] Packet, byte[] ConnectionId,
			byte[] ExpectedConnectionId)
		{
			using TLS_PSK_WITH_AES_128_CCM_8 Cipher = new();
			using EndpointState State = CreateKnownAnswerState(this.server, false, Cipher, ExpectedConnectionId);

			int HeaderLength = 13 + (ConnectionId?.Length ?? 0);
			DTLSPlaintext Record = new()
			{
				type = (ContentType)Packet[0],
				version = new ProtocolVersion { major = Packet[1], minor = Packet[2] },
				epoch = 1,
				sequence_number = 5,
				length = (ushort)(Packet.Length - HeaderLength),
				fragment = Packet[HeaderLength..],
				datagram = Packet,
				recordOffset = 0,
				cid = ConnectionId,
				remoteEndpoint = "peer"
			};

			return await this.server.RecordReceived(Record, Packet, 0, State, true);
		}

		/// <summary>
		/// Gets the extensions of the first hello message in a datagram, or null if none.
		/// </summary>
		private static byte[] GetHelloExtensions(byte[] Datagram)
		{
			Assert.AreEqual((byte)ContentType.handshake, Datagram[0]);

			int Pos = 13;
			HandshakeType Type = (HandshakeType)Datagram[Pos];
			int End = Pos + 12 + ((Datagram[Pos + 1] << 16) | (Datagram[Pos + 2] << 8) | Datagram[Pos + 3]);

			Pos += 12;
			Pos += 2 + 32;                  // Version, random
			Pos += 1 + Datagram[Pos];       // Session ID

			if (Type == HandshakeType.client_hello)
			{
				Pos += 1 + Datagram[Pos];                                   // Cookie
				Pos += 2 + ((Datagram[Pos] << 8) | Datagram[Pos + 1]);      // Cipher suites
				Pos += 1 + Datagram[Pos];                                   // Compression methods
			}
			else
			{
				Assert.AreEqual(HandshakeType.server_hello, Type);
				Pos += 3;                                                   // Cipher suite, compression method
			}

			return Pos == End ? null : Datagram[Pos..End];
		}

		private static void AssertConnectionIdExtension(byte[] Extensions, int ConnectionIdLength)
		{
			Assert.IsNotNull(Extensions);
			Assert.AreEqual(7 + ConnectionIdLength, Extensions.Length);
			Assert.AreEqual(5 + ConnectionIdLength, (Extensions[0] << 8) | Extensions[1]);
			Assert.AreEqual((int)ExtensionType.connection_id, (Extensions[2] << 8) | Extensions[3]);
			Assert.AreEqual(1 + ConnectionIdLength, (Extensions[4] << 8) | Extensions[5]);
			Assert.AreEqual(ConnectionIdLength, (int)Extensions[6]);
		}

		private static void AssertConnectionIdRecord(byte[] Packet, byte[] ConnectionId)
		{
			int n = ConnectionId.Length;

			Assert.IsTrue(n > 0);
			Assert.AreEqual((byte)ContentType.tls12_cid, Packet[0]);
			Assert.AreEqual((byte)254, Packet[1]);
			Assert.AreEqual((byte)253, Packet[2]);
			CollectionAssert.AreEqual(ConnectionId, Packet[11..(11 + n)]);
			Assert.AreEqual(Packet.Length - 13 - n, (Packet[11 + n] << 8) | Packet[12 + n]);
		}

		private static void AssertRecord(byte[] Packet, ContentType Type)
		{
			Assert.AreEqual((byte)Type, Packet[0]);
			Assert.AreEqual(Packet.Length - 13, (Packet[11] << 8) | Packet[12]);
		}

		private static void AssertAlert(byte[] Packet, AlertDescription Description)
		{
			AssertRecord(Packet, ContentType.alert);
			CollectionAssert.AreEqual(new byte[] { (byte)AlertLevel.fatal, (byte)Description }, Packet[13..]);
		}

		private static bool IsHandshake(byte[] Packet, HandshakeType Type)
		{
			return Packet[0] == (byte)ContentType.handshake && Packet[13] == (byte)Type;
		}

		/// <summary>
		/// Gets the content types of the records in a datagram.
		/// </summary>
		private static List<byte> RecordTypes(byte[] Datagram, int ConnectionIdLength)
		{
			List<byte> Result = [];
			int Pos = 0;

			while (Pos < Datagram.Length)
			{
				byte Type = Datagram[Pos];
				int HeaderLength = Type == (byte)ContentType.tls12_cid ? 13 + ConnectionIdLength : 13;
				int Length = (Datagram[Pos + HeaderLength - 2] << 8) | Datagram[Pos + HeaderLength - 1];

				Result.Add(Type);
				Pos += HeaderLength + Length;
			}

			Assert.AreEqual(Datagram.Length, Pos);

			return Result;
		}

		#endregion
	}
}
