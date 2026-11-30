using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.Sniffers;

namespace Waher.Security.DTLS.Test
{
	[TestClass]
	public class DtlsTests
	{
		private DtlsEndpoint client;
		private DtlsEndpoint server;
		private DtlsBridge toServer;
		private DtlsBridge toClient;
		private ConsoleOutSniffer sniffer;
		private Users users;

		[TestInitialize]
		public void TestInitialize()
		{
			this.sniffer = new ConsoleOutSniffer(BinaryPresentationMethod.Hexadecimal, LineEnding.NewLine);
			this.users = new Users(new User("testid", "01020304", "HEX"));

			this.toServer = new DtlsBridge(null);
			this.toClient = new DtlsBridge(null);

			this.toServer.RemoteBridge = this.toClient;
			this.toClient.RemoteBridge = this.toServer;

			this.client = new DtlsEndpoint(DtlsMode.Client, this.toServer, this.sniffer);
			this.server = new DtlsEndpoint(DtlsMode.Server, this.toClient, this.users);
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

			this.toServer = null;
			this.toClient = null;
			this.users = null;
			this.sniffer = null;
		}

		[TestMethod]
		public void Test_01_Handshake()
		{
			ManualResetEvent Done = new(false);
			ManualResetEvent Error = new(false);

			this.client.OnHandshakeSuccessful += (Sender, e) =>
			{
				Done.Set();
				return Task.CompletedTask;
			};
			this.client.OnHandshakeFailed += (Sender, e) => 
			{ 
				Error.Set(); 
				return Task.CompletedTask;
			};

			this.client.StartHandshake(string.Empty, 
				new PresharedKey("testid", [1, 2, 3, 4]));

			Assert.AreEqual(0, WaitHandle.WaitAny([Done, Error], 60000));
		}

		[TestMethod]
		public void Test_02_ApplicationData()
		{
			ManualResetEvent Done = new(false);
			ManualResetEvent Error = new(false);

			this.server.OnApplicationDataReceived += (Sender, e) =>
			{
				try
				{
					AesCcmTests.AssertEqual([1, 2, 3, 4, 5], e.ApplicationData);
					Done.Set();
				}
				catch (Exception)
				{
					Error.Set();
				}
			
				return Task.CompletedTask;
			};

			this.Test_01_Handshake();

			this.client.SendApplicationData([1, 2, 3, 4, 5], string.Empty);

			Assert.AreEqual(0, WaitHandle.WaitAny([Done, Error], 60000));
		}

		[TestMethod]
		public void Test_03_GracefulShutdown()
		{
			ManualResetEvent Done1 = new(false);
			ManualResetEvent Error1 = new(false);
			ManualResetEvent Done2 = new(false);
			ManualResetEvent Error2 = new(false);

			this.Test_02_ApplicationData();

			this.client.OnStateChanged += (Sender, e) =>
			{
				if (e.State == DtlsState.Closed)
					Done1.Set();
				else
					Error1.Set();
			
				return Task.CompletedTask;
			};

			this.server.OnStateChanged += (Sender, e) =>
			{
				if (e.State == DtlsState.Closed)
					Done2.Set();
				else
					Error2.Set();
			
				return Task.CompletedTask;
			};

			this.client.Dispose();
			this.client = null;

			Assert.AreEqual(0, WaitHandle.WaitAny([Done1, Error1], 60000));
			Assert.AreEqual(0, WaitHandle.WaitAny([Done2, Error2], 60000));
		}

		[TestMethod]
		public void Test_04_Retransmissions()
		{
			this.toServer.DropNextPacket = true;
			this.Test_01_Handshake();
		}

		[TestMethod]
		public void Test_05_FinalFlightRetransmission()
		{
			this.client.Dispose();
			DropFinalFlight Transport = new(this.toServer);
			this.client = new DtlsEndpoint(DtlsMode.Client, Transport, this.sniffer);

			this.Test_02_ApplicationData();
			Assert.IsTrue(Transport.Dropped);
		}

		[TestMethod]
		public async Task Test_06_DuplicateApplicationData()
		{
			int Received = 0;
			this.server.OnApplicationDataReceived += (Sender, e) =>
			{
				Received++;
				return Task.CompletedTask;
			};

			this.Test_01_Handshake();
			this.toServer.DropNextPacket = true;
			await this.client.SendApplicationData([1], string.Empty);
			byte[] Packet = this.toServer.DroppedPacket;
			await this.toServer.SendPacket(true, Packet, string.Empty);
			await this.toServer.SendPacket(true, Packet, string.Empty);
			Assert.AreEqual(1, Received);

			await this.client.SendApplicationData([2], string.Empty);
			Assert.AreEqual(2, Received);
		}

		[TestMethod]
		public async Task Test_07_InvalidAuthenticationTag()
		{
			int Received = 0;
			this.server.OnApplicationDataReceived += (Sender, e) =>
			{
				Received++;
				return Task.CompletedTask;
			};

			this.Test_01_Handshake();
			this.toServer.DropNextPacket = true;
			await this.client.SendApplicationData([1, 2, 3], string.Empty);

			EndpointState State = this.server.GetState(string.Empty, false);
			Assert.AreEqual((ushort)1, State.readEpoch);
			byte[] Packet = this.toServer.DroppedPacket;
			byte[] Damaged = (byte[])Packet.Clone();
			Damaged[Damaged.Length - 1] ^= 1;
			await this.toServer.SendPacket(true, Damaged, string.Empty);
			Assert.AreEqual(0, Received);
			Assert.AreEqual((ushort)1, State.readEpoch);
			Assert.AreEqual((ushort)1, State.currentEpoch);
			Assert.AreEqual(DtlsState.SessionEstablished, State.State);

			await this.toServer.SendPacket(true, Packet, string.Empty);
			Assert.AreEqual(1, Received);
		}

		[TestMethod]
		public async Task Test_08_EpochZeroApplicationData()
		{
			// Model the state reported after rollback. Epoch matching alone would accept this record.
			using EndpointState State = new(this.server, string.Empty)
			{
				state = DtlsState.SessionEstablished,
				readEpoch = 0,
				currentEpoch = 0
			};
			DTLSPlaintext Record = new()
			{
				type = ContentType.application_data,
				version = new ProtocolVersion { major = 254, minor = 253 },
				epoch = 0,
				length = 1,
				fragment = [42]
			};
			int Received = 0;
			this.server.OnApplicationDataReceived += (Sender, e) =>
			{
				Received++;
				return Task.CompletedTask;
			};

			Assert.IsFalse(await this.server.RecordReceived(Record, [], 0, State, true));
			Assert.AreEqual(0, Received);
			Assert.AreEqual(0UL, State.receivedPacketsWindow);
		}

		[TestMethod]
		public async Task Test_09_ReorderedApplicationData()
		{
			List<byte> Received = [];
			this.server.OnApplicationDataReceived += (Sender, e) =>
			{
				Received.Add(e.ApplicationData[0]);
				return Task.CompletedTask;
			};

			this.Test_01_Handshake();
			this.toServer.DropNextPacket = true;
			await this.client.SendApplicationData([1], string.Empty);
			byte[] First = this.toServer.DroppedPacket;
			await this.client.SendApplicationData([2], string.Empty);
			await this.toServer.SendPacket(true, First, string.Empty);
			await this.toServer.SendPacket(true, First, string.Empty);

			CollectionAssert.AreEqual(new byte[] { 2, 1 }, Received.ToArray());
		}

		[TestMethod]
		public async Task Test_10_PlaintextRecordLimit()
		{
			List<int> Lengths = [];
			this.server.OnApplicationDataReceived += (Sender, e) =>
			{
				Lengths.Add(e.ApplicationData.Length);
				return Task.CompletedTask;
			};

			this.Test_01_Handshake();
			await this.client.SendApplicationData(new byte[16384], string.Empty);
			await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() =>
				this.client.SendApplicationData(new byte[16385], string.Empty));
			await this.client.SendApplicationData([1], string.Empty);

			CollectionAssert.AreEqual(new int[] { 16384, 1 }, Lengths.ToArray());
		}

		[TestMethod]
		public async Task Test_11_FragmentedClientHello()
		{
			// Intercept the cookie-bearing ClientHello. Its original bytes are already in the client's transcript.
			this.toClient.DropNextPacket = true;
			await this.client.StartHandshake(string.Empty, new PresharedKey("testid", [1, 2, 3, 4]));
			byte[] Challenge = this.toClient.DroppedPacket;
			this.toServer.DropNextPacket = true;
			await this.toClient.SendPacket(true, Challenge, string.Empty);
			byte[] Packet = this.toServer.DroppedPacket;
			byte[] Hello = Packet[13..];

			EndpointState Client = this.client.GetState(string.Empty, true);
			EndpointState Server = this.server.GetState(string.Empty, false);
			ushort Expected = Server.next_receive_seq;
			Assert.AreEqual((ushort)1, Expected);
			int Middle = (Hello.Length - 12) / 2;
			byte[] Tail = Fragment(Hello, Middle, Hello.Length - 12 - Middle);
			byte[] Head = Fragment(Hello, 0, Middle + 1);

			await this.client.SendRecord(ContentType.handshake, Tail, false, false, Client);
			Assert.AreEqual(Expected, Server.next_receive_seq);

			// An inconsistent overlap cannot replace bytes already accepted.
			byte[] Conflict = (byte[])Head.Clone();
			Conflict[Conflict.Length - 1] ^= 1;
			await this.client.SendRecord(ContentType.handshake, Conflict, false, false, Client);
			Assert.AreEqual(Expected, Server.next_receive_seq);

			// A duplicate tail and a matching overlap complete one message in one record.
			await this.client.SendRecord(ContentType.handshake, [.. Tail, .. Head], false, false, Client);
			Assert.AreEqual(DtlsState.SessionEstablished, Server.State);
			Assert.AreEqual(DtlsState.SessionEstablished, Client.State);
			CollectionAssert.AreEqual(Hello, Server.handshake_client_hello);
		}

		private static byte[] Fragment(byte[] Message, int Offset, int Count)
		{
			byte[] Result = new byte[12 + Count];
			Buffer.BlockCopy(Message, 0, Result, 0, 6);
			Result[6] = (byte)(Offset >> 16);
			Result[7] = (byte)(Offset >> 8);
			Result[8] = (byte)Offset;
			Result[9] = (byte)(Count >> 16);
			Result[10] = (byte)(Count >> 8);
			Result[11] = (byte)Count;
			Buffer.BlockCopy(Message, 12 + Offset, Result, 12, Count);
			return Result;
		}

		// TODO: Session resumption
		// TODO: Re-handshake

	}
}
