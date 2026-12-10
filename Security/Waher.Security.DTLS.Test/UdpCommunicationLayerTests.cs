using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Sockets;

namespace Waher.Security.DTLS.Test
{
	[TestClass]
	public class UdpCommunicationLayerTests
	{
		[TestMethod]
		public void Test_01_Dispose_UnconnectedSocket()
		{
			// Shutting down an unconnected UDP socket fails on some platforms (e.g. Linux).

			UdpCommunicationLayer Layer = new(new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)));

			Layer.Dispose();
			Assert.IsNull(Layer.Client);

			Layer.Dispose();
			Assert.IsNull(Layer.Client);
		}

		[TestMethod]
		public void Test_02_Dispose_ClosedSocket()
		{
			UdpClient Client = new(new IPEndPoint(IPAddress.Loopback, 0));
			UdpCommunicationLayer Layer = new(Client);

			Client.Dispose();
			Layer.Dispose();
			Assert.IsNull(Layer.Client);
		}

		[TestMethod]
		public void Test_03_DtlsOverUdp_Dispose()
		{
			using DtlsOverUdp Client = new(new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)),
				DtlsMode.Client, null, null);
			using DtlsOverUdp Server = new(new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)),
				DtlsMode.Server, new Users(new User("testid", "01020304", "HEX")), null);
		}
	}
}
