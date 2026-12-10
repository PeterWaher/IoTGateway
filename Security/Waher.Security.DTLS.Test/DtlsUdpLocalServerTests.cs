using System.Net;
using System.Net.Sockets;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Security.DTLS.Test
{
	/// <summary>
	/// Performs the tests of <see cref="DtlsUdpTests"/> against a local DTLS server endpoint,
	/// configured as the Leshan sandbox. The client endpoint, tested against an independent
	/// implementation of DTLS in <see cref="DtlsUdpTests"/>, is used to test the server endpoint.
	/// </summary>
	[TestClass]
	public class DtlsUdpLocalServerTests : DtlsUdpTestsBase
	{
		private static DtlsOverUdp server;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			userName = "testid";
			password = [1, 2, 3, 4];

			// As Leshan, the server asks clients to include 6-byte Connection IDs in records sent
			// to it, and responds to CoAP pings (empty Confirmable messages) with Reset messages.

			server = new DtlsOverUdp(new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)), DtlsMode.Server,
				new Users(new User(userName, "01020304", "HEX")), null, 6);

			server.OnDatagramReceived += async (Sender, e) =>
			{
				byte[] Datagram = e.Datagram;

				if (Datagram.Length == 4 && Datagram[0] == 0x40 && Datagram[1] == 0)
					await e.DtlsOverUdp.Send([0x70, 0x00, Datagram[2], Datagram[3]], e.RemoteEndpoint, null, null, null);
			};
		}

		[ClassCleanup]
		public static void ClassCleanup()
		{
			server?.Dispose();
			server = null;
		}

		protected override IPEndPoint GetRemoteEndpoint()
		{
			return (IPEndPoint)server.Client.Client.LocalEndPoint;
		}
	}
}
