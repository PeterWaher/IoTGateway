using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Events;
using Waher.Events.Console;
using Waher.Networking.Sniffers;
using Waher.Runtime.Inventory;

namespace Waher.Security.DTLS.Test
{
	[TestClass]
	public class DtlsUdpTests
	{
		private UdpClient udpClient;
		private DtlsOverUdp dtlsOverUdp;
		private IPEndPoint remoteEndpoint;
		private ConsoleOutSniffer sniffer;

		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			Types.Initialize(typeof(ICipher).Assembly);
			Log.Register(new ConsoleEventSink());
		}

		[TestInitialize]
		public void TestInitialize()
		{
			this.sniffer = new ConsoleOutSniffer(BinaryPresentationMethod.Hexadecimal, LineEnding.NewLine);

			this.remoteEndpoint = new IPEndPoint(Dns.GetHostAddresses("leshan.eclipseprojects.io", AddressFamily.InterNetwork)[0], 5684);

			this.udpClient = new UdpClient(5684, AddressFamily.InterNetwork);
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

			Client.StartHandshake(this.remoteEndpoint,
				new PresharedKey("testid", new byte[] { 1, 2, 3, 4 }));

			// Set Pre-shared keys at: https://leshan.eclipseprojects.io/#/security

			Assert.AreEqual(0, WaitHandle.WaitAny(new WaitHandle[] { Done, Error }, 60000));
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

	}
}
