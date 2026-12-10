using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Waher.Security.DTLS.Test
{
	/// <summary>
	/// Tests Connection Identifiers (CID) for DTLS 1.2, as defined in RFC 9146, using
	/// DTLS over UDP on the loopback interface, behind a simulated NAT.
	/// </summary>
	[TestClass]
	public class DtlsConnectionIdUdpTests
	{
		private DtlsOverUdp server;
		private DtlsOverUdp client;
		private NatSimulator nat;
		private List<IPEndPoint> receivedFrom;
		private List<RemoteEndpointChangedEventArgs> endpointChanges;
		private int nrHandshakes;
		private TaskCompletionSource<byte[]> echo;

		/// <summary>
		/// Creates the server and client endpoints, and the NAT between them.
		/// </summary>
		/// <param name="ServerConnectionIdLength">Connection ID length of server, passed on
		/// to the constructor, or null to use the constructor without Connection IDs.</param>
		/// <param name="ClientConnectionIdLength">Connection ID length of client, passed on
		/// to the constructor, or null to use the constructor without Connection IDs.</param>
		private void Setup(int? ServerConnectionIdLength, int? ClientConnectionIdLength)
		{
			UdpClient ServerUdp = new(new IPEndPoint(IPAddress.Loopback, 0));
			UdpClient ClientUdp = new(new IPEndPoint(IPAddress.Loopback, 0));
			Users Users = new(new User("testid", "01020304", "HEX"));

			if (ServerConnectionIdLength.HasValue)
				this.server = new DtlsOverUdp(ServerUdp, DtlsMode.Server, Users, null, ServerConnectionIdLength.Value);
			else
				this.server = new DtlsOverUdp(ServerUdp, DtlsMode.Server, Users, null);

			if (ClientConnectionIdLength.HasValue)
				this.client = new DtlsOverUdp(ClientUdp, DtlsMode.Client, null, null, ClientConnectionIdLength.Value);
			else
				this.client = new DtlsOverUdp(ClientUdp, DtlsMode.Client, null, null);

			Assert.AreEqual(ServerConnectionIdLength, this.server.DTLS.ConnectionIdLength);
			Assert.AreEqual(ClientConnectionIdLength, this.client.DTLS.ConnectionIdLength);

			this.nat = new NatSimulator((IPEndPoint)ServerUdp.Client.LocalEndPoint);
			this.receivedFrom = [];
			this.endpointChanges = [];
			this.nrHandshakes = 0;

			// Server echoes datagrams back to the sender.

			this.server.OnDatagramReceived += async (Sender, e) =>
			{
				lock (this.receivedFrom)
				{
					this.receivedFrom.Add(e.RemoteEndpoint);
				}

				await e.DtlsOverUdp.Send(e.Datagram, e.RemoteEndpoint, null, null, null);
			};

			this.server.DTLS.OnHandshakeSuccessful += (Sender, e) =>
			{
				this.nrHandshakes++;
				return Task.CompletedTask;
			};

			this.server.DTLS.OnRemoteEndpointChanged += (Sender, e) =>
			{
				lock (this.endpointChanges)
				{
					this.endpointChanges.Add(e);
				}

				return Task.CompletedTask;
			};

			this.client.OnDatagramReceived += (Sender, e) =>
			{
				this.echo?.TrySetResult(e.Datagram);
				return Task.CompletedTask;
			};
		}

		[TestCleanup]
		public void TestCleanup()
		{
			this.client?.Dispose();
			this.client = null;

			this.server?.Dispose();
			this.server = null;

			this.nat?.Dispose();
			this.nat = null;
		}

		[TestMethod]
		public Task Test_01_NatRebinding()
		{
			this.Setup(4, 0);
			return this.NatRebinding();
		}

		[TestMethod]
		public Task Test_02_NatRebinding_PropertyConfiguration()
		{
			this.Setup(null, null);

			this.server.DTLS.ConnectionIdLength = 4;
			this.client.DTLS.ConnectionIdLength = 0;

			return this.NatRebinding();
		}

		private async Task NatRebinding()
		{
			IPEndPoint Mapping1 = this.nat.OutsideEndpoint;
			CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, await this.SendAndReceiveEcho([1, 2, 3], 10000));

			this.nat.Rebind();
			IPEndPoint Mapping2 = this.nat.OutsideEndpoint;
			Assert.AreNotEqual(Mapping1, Mapping2);

			// The session survives the new mapping, without a new handshake.

			CollectionAssert.AreEqual(new byte[] { 4, 5, 6 }, await this.SendAndReceiveEcho([4, 5, 6], 10000));

			CollectionAssert.AreEqual(new IPEndPoint[] { Mapping1, Mapping2 }, this.receivedFrom);
			Assert.AreEqual(1, this.nrHandshakes);
			Assert.AreEqual(1, this.endpointChanges.Count);
			Assert.AreEqual<object>(Mapping1, this.endpointChanges[0].OldRemoteEndpoint);
			Assert.AreEqual<object>(Mapping2, this.endpointChanges[0].RemoteEndpoint);
		}

		[TestMethod]
		public async Task Test_03_NatRebinding_WithoutConnectionId()
		{
			// Without Connection IDs, the server cannot associate datagrams from the new
			// mapping with the session (RFC 6347).

			this.Setup(null, null);

			IPEndPoint Mapping1 = this.nat.OutsideEndpoint;
			CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, await this.SendAndReceiveEcho([1, 2, 3], 10000));

			this.nat.Rebind();

			Assert.IsNull(await this.SendAndReceiveEcho([4, 5, 6], 2000));

			CollectionAssert.AreEqual(new IPEndPoint[] { Mapping1 }, this.receivedFrom);
			Assert.AreEqual(0, this.endpointChanges.Count);
		}

		private async Task<byte[]> SendAndReceiveEcho(byte[] Data, int TimeoutMs)
		{
			TaskCompletionSource<byte[]> Echo = new(TaskCreationOptions.RunContinuationsAsynchronously);
			this.echo = Echo;

			await this.client.Send(Data, this.nat.InsideEndpoint, new PresharedKey("testid", [1, 2, 3, 4]),
				null, null);

			if (await Task.WhenAny(Echo.Task, Task.Delay(TimeoutMs)) == Echo.Task)
				return Echo.Task.Result;
			else
				return null;
		}
	}
}
