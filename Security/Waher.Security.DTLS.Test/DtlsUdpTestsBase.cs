using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Networking.Sniffers;

namespace Waher.Security.DTLS.Test
{
	/// <summary>
	/// Tests a DTLS client endpoint, communicating over UDP with a server that supports
	/// pre-shared keys and Connection IDs, as defined in RFC 9146. As the Leshan sandbox,
	/// the server must respond to CoAP pings (empty Confirmable messages) with Reset messages,
	/// as defined in §4.3 of RFC 7252.
	/// </summary>
	public abstract class DtlsUdpTestsBase
	{
		private UdpClient udpClient;
		private DtlsOverUdp dtlsOverUdp;
		private IPEndPoint remoteEndpoint;
		private ConsoleOutSniffer sniffer;

		/// <summary>
		/// PSK identity of the client.
		/// </summary>
		protected static string userName;

		/// <summary>
		/// Pre-shared key of the client.
		/// </summary>
		protected static byte[] password;

		/// <summary>
		/// Gets the endpoint of the server.
		/// </summary>
		/// <returns>Server endpoint.</returns>
		protected abstract IPEndPoint GetRemoteEndpoint();

		[TestInitialize]
		public void TestInitialize()
		{
			this.sniffer = new ConsoleOutSniffer(BinaryPresentationMethod.Hexadecimal, LineEnding.NewLine);

			this.remoteEndpoint = this.GetRemoteEndpoint();

			// Each test uses a new local port, as the server can still send records belonging
			// to sessions of previous tests, such as the close_notify alerts it returns when
			// client endpoints are disposed.

			this.udpClient = new UdpClient(0, AddressFamily.InterNetwork);
		}

		[TestCleanup]
		public void TestCleanup()
		{
			this.dtlsOverUdp?.Dispose();
			this.dtlsOverUdp = null;

			this.udpClient?.Dispose();
			this.udpClient = null;

			this.sniffer = null;
		}

		[TestMethod]
		public void Test_01_Handshake()
		{
			this.dtlsOverUdp = new DtlsOverUdp(this.udpClient, DtlsMode.Client, null, null, this.sniffer);
			this.Handshake(this.dtlsOverUdp.DTLS);
		}

		private void Handshake(DtlsEndpoint Client)
		{
			this.Handshake(Client, this.remoteEndpoint);
		}

		private void Handshake(DtlsEndpoint Client, IPEndPoint RemoteEndpoint)
		{
			ManualResetEvent Done = new(false);
			ManualResetEvent Error = new(false);

			Client.OnHandshakeSuccessful += (Sender, e) =>
			{
				Done.Set();
				return Task.CompletedTask;
			};
			Client.OnHandshakeFailed += (Sender, e) =>
			{
				Error.Set();
				return Task.CompletedTask;
			};

			Client.StartHandshake(RemoteEndpoint,
				new PresharedKey(userName, password));

			Assert.AreEqual(0, WaitHandle.WaitAny([Done, Error], 60000));
		}

		[TestMethod]
		public void Test_02_Retransmissions()
		{
			using UdpCommunicationLayer Udp = new(this.udpClient);
			DropFinalFlight Transport = new(Udp);
			using DtlsEndpoint Client = new(DtlsMode.Client, Transport, this.sniffer);

			this.Handshake(Client);
			Assert.IsTrue(Transport.Dropped);
		}

		[TestMethod]
		public async Task Test_03_ConnectionId()
		{
			// The server asks the client to include its Connection ID in records sent to it.

			using UdpCommunicationLayer Udp = new(this.udpClient);
			RecordingLayer Layer = new(Udp);
			using DtlsEndpoint Client = new(DtlsMode.Client, Layer, 4, this.sniffer);

			this.Handshake(Client);

			Assert.IsTrue(Client.TryGetState(this.remoteEndpoint, out EndpointState State));
			Assert.HasCount(4, State.LocalConnectionId);
			Assert.IsTrue(State.RemoteConnectionId?.Length > 0, "The server has not asked for a Connection ID.");

			await AssertPing(Client, this.remoteEndpoint, 1);

			AssertRecords(Layer.Sent, State.RemoteConnectionId);
			AssertRecords(Layer.Received, State.LocalConnectionId);
		}

		[TestMethod]
		public async Task Test_04_EmptyConnectionId()
		{
			// The client sends records with the Connection ID of the server, but receives records
			// without Connection ID.

			using UdpCommunicationLayer Udp = new(this.udpClient);
			RecordingLayer Layer = new(Udp);
			using DtlsEndpoint Client = new(DtlsMode.Client, Layer, 0, this.sniffer);

			this.Handshake(Client);

			Assert.IsTrue(Client.TryGetState(this.remoteEndpoint, out EndpointState State));
			Assert.IsNotNull(State.LocalConnectionId);
			Assert.IsEmpty(State.LocalConnectionId);
			Assert.IsTrue(State.RemoteConnectionId?.Length > 0, "The server has not asked for a Connection ID.");

			await AssertPing(Client, this.remoteEndpoint, 1);

			AssertRecords(Layer.Sent, State.RemoteConnectionId);
			AssertRecords(Layer.Received, State.LocalConnectionId);
		}

		[TestMethod]
		public async Task Test_05_NatRebinding()
		{
			// The NAT assigns a new mapping to the client between two exchanges. The session
			// survives, as the server identifies records using their Connection ID.

			using NatSimulator Nat = new(this.remoteEndpoint);
			using UdpCommunicationLayer Udp = new(this.udpClient);
			using DtlsEndpoint Client = new(DtlsMode.Client, Udp, 0, this.sniffer);

			this.Handshake(Client, Nat.InsideEndpoint);
			await AssertPing(Client, Nat.InsideEndpoint, 1);

			Nat.Rebind();

			await AssertPing(Client, Nat.InsideEndpoint, 2);
		}

		[TestMethod]
		public async Task Test_06_NatRebinding_WithoutConnectionId()
		{
			// Without Connection IDs, the server cannot associate records from the new mapping
			// with the session (RFC 6347).

			using NatSimulator Nat = new(this.remoteEndpoint);
			using UdpCommunicationLayer Udp = new(this.udpClient);
			using DtlsEndpoint Client = new(DtlsMode.Client, Udp, this.sniffer);

			this.Handshake(Client, Nat.InsideEndpoint);
			await AssertPing(Client, Nat.InsideEndpoint, 1);

			Nat.Rebind();

			Assert.IsNull(await Ping(Client, Nat.InsideEndpoint, 2, 5000));
		}

		/// <summary>
		/// Sends a CoAP ping, and checks the server responds with a Reset message, as defined
		/// in §4.3 of RFC 7252.
		/// </summary>
		/// <param name="Client">Client endpoint.</param>
		/// <param name="RemoteEndpoint">Remote endpoint.</param>
		/// <param name="MessageId">CoAP Message ID.</param>
		private static async Task AssertPing(DtlsEndpoint Client, IPEndPoint RemoteEndpoint, ushort MessageId)
		{
			byte[] Response = await Ping(Client, RemoteEndpoint, MessageId, 10000);
			CollectionAssert.AreEqual(new byte[] { 0x70, 0x00, (byte)(MessageId >> 8), (byte)MessageId }, Response);
		}

		/// <summary>
		/// Sends a CoAP ping (an empty Confirmable message) as application data, and waits
		/// for a response.
		/// </summary>
		/// <param name="Client">Client endpoint.</param>
		/// <param name="RemoteEndpoint">Remote endpoint.</param>
		/// <param name="MessageId">CoAP Message ID.</param>
		/// <param name="TimeoutMs">Time to wait for a response, in milliseconds.</param>
		/// <returns>Response, or null if none was received.</returns>
		private static async Task<byte[]> Ping(DtlsEndpoint Client, IPEndPoint RemoteEndpoint, ushort MessageId,
			int TimeoutMs)
		{
			TaskCompletionSource<byte[]> Response = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Task ApplicationDataReceived(object Sender, ApplicationDataEventArgs e)
			{
				Response.TrySetResult(e.ApplicationData);
				return Task.CompletedTask;
			}

			Client.OnApplicationDataReceived += ApplicationDataReceived;
			try
			{
				await Client.SendApplicationData([0x40, 0x00, (byte)(MessageId >> 8), (byte)MessageId], RemoteEndpoint);

				if (await Task.WhenAny(Response.Task, Task.Delay(TimeoutMs)) == Response.Task)
					return Response.Task.Result;
				else
					return null;
			}
			finally
			{
				Client.OnApplicationDataReceived -= ApplicationDataReceived;
			}
		}

		/// <summary>
		/// Checks the format of protected records. Records carry the Connection ID of the
		/// receiver, if a non-zero-length Connection ID has been negotiated for it.
		/// </summary>
		/// <param name="Datagrams">Datagrams sent or received.</param>
		/// <param name="ConnectionId">Connection ID of the receiver, or null if none.</param>
		private static void AssertRecords(byte[][] Datagrams, byte[] ConnectionId)
		{
			int CidLength = ConnectionId?.Length ?? 0;
			int NrProtected = 0;

			foreach (byte[] Datagram in Datagrams)
			{
				int Pos = 0;

				while (Pos < Datagram.Length)
				{
					ContentType Type = (ContentType)Datagram[Pos];
					ushort Epoch = (ushort)((Datagram[Pos + 3] << 8) | Datagram[Pos + 4]);
					int HeaderLength = 13;

					if (Epoch > 0)
					{
						NrProtected++;

						if (CidLength > 0)
						{
							Assert.AreEqual(ContentType.tls12_cid, Type);
							CollectionAssert.AreEqual(ConnectionId, Datagram[(Pos + 11)..(Pos + 11 + CidLength)]);
							HeaderLength += CidLength;
						}
						else
							Assert.AreNotEqual(ContentType.tls12_cid, Type);
					}

					Pos += HeaderLength + ((Datagram[Pos + HeaderLength - 2] << 8) | Datagram[Pos + HeaderLength - 1]);
				}

				Assert.AreEqual(Datagram.Length, Pos);
			}

			Assert.IsTrue(NrProtected >= 2);    // Finished, application data, ...
		}
	}
}
