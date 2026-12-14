using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;

namespace Waher.Networking.DNS.Test
{
	[TestClass]
	public class DnsUdpClientTests : DnsClientTests
	{
		protected override DnsClient CreateClient()
		{
			return new DnsUdpClient();
		}

		[TestMethod]
		public async Task Test_07_Receives_After_Connection_Reset()
		{
			// A question sent to a port nobody listens on, at the client's own address, makes Windows report a
			// connection reset to the next receive on the client's socket. Responses must still be received
			// after that. No network access is needed: both ports are on this machine.

			using DnsUdpClient Client = new();
			IPAddress Local = ((IPEndPoint)ClientSocket(Client).LocalEndPoint).Address;
			IPEndPoint Closed;

			using (UdpClient Released = new(new IPEndPoint(Local, 0)))
			{
				Closed = (IPEndPoint)Released.Client.LocalEndPoint;
			}

			using UdpClient Server = new(new IPEndPoint(Local, 0));
			Task Serving = RespondOnce(Server);
			Question[] Questions = [new Question("www.example.test", QTYPE.A, QCLASS.IN)];

			await Assert.ThrowsExactlyAsync<TimeoutException>(() => Client.QueryAsync(Questions, Closed, 1000));

			DnsMessage Response = await Client.QueryAsync(Questions, (IPEndPoint)Server.Client.LocalEndPoint, 5000);

			Assert.IsTrue(Response.Response);
			await Serving;
		}

		[TestMethod]
		public async Task Test_08_Not_Sent_Again_After_Timeout()
		{
			// A question is sent again every 2 seconds, until it is answered or nobody waits for the answer any
			// longer. A port that receives questions but never answers counts them: with a 3-second timeout, the
			// question arrives at 0 and 2 seconds, and not after that. No network access is needed: both ports are
			// on this machine.

			using DnsUdpClient Client = new();
			IPAddress Local = ((IPEndPoint)ClientSocket(Client).LocalEndPoint).Address;
			using UdpClient Silent = new(new IPEndPoint(Local, 0));
			int NrReceived = 0;

			async Task Count()
			{
				try
				{
					while (true)
					{
						await Silent.ReceiveAsync();
						Interlocked.Increment(ref NrReceived);
					}
				}
				catch (Exception)
				{
					// Closed at the end of the test.
				}
			}

			_ = Count();
			Question[] Questions = [new Question("www.example.test", QTYPE.A, QCLASS.IN)];

			await Assert.ThrowsExactlyAsync<TimeoutException>(() =>
				Client.QueryAsync(Questions, (IPEndPoint)Silent.Client.LocalEndPoint, 3000));

			int AtTimeout = Volatile.Read(ref NrReceived);

			await Task.Delay(2500);     // Past the retry due 4 seconds after the first transmission.

			Assert.AreEqual(2, AtTimeout, "Questions received before the timeout.");
			Assert.AreEqual(AtTimeout, Volatile.Read(ref NrReceived), "Questions received after the timeout.");
		}

		[TestMethod]
		public async Task Test_09_Sends_After_Failed_Send()
		{
			// The client's socket cannot send to an address of the other address family. Such a question fails at
			// once, with a server failure, instead of when it times out, and questions after it are still sent. No
			// network access is needed: the responder is on this machine.

			using DnsUdpClient Client = new();
			Socket Socket = ClientSocket(Client);
			IPAddress Local = ((IPEndPoint)Socket.LocalEndPoint).Address;
			IPEndPoint Unsendable = new(Socket.AddressFamily == AddressFamily.InterNetwork ?
				IPAddress.Parse("2001:db8::1") : IPAddress.Parse("192.0.2.1"), 53);

			using UdpClient Server = new(new IPEndPoint(Local, 0));
			Task Serving = RespondOnce(Server);
			Question[] Questions = [new Question("www.example.test", QTYPE.A, QCLASS.IN)];

			DnsMessage Failed = await Client.QueryAsync(Questions, Unsendable, 5000);
			Assert.AreEqual(RCode.ServFail, Failed.RCode);

			DnsMessage Response = await Client.QueryAsync(Questions, (IPEndPoint)Server.Client.LocalEndPoint, 5000);
			Assert.IsTrue(Response.Response);
			Assert.AreEqual(RCode.NoError, Response.RCode);
			await Serving;
		}

		private static Socket ClientSocket(DnsUdpClient Client)
		{
			FieldInfo Field = typeof(DnsUdpClient).GetField("udp", BindingFlags.NonPublic | BindingFlags.Instance) ??
				throw new MissingFieldException(nameof(DnsUdpClient), "udp");

			return ((UdpClient)Field.GetValue(Client)).Client;
		}

		// Responds to one question, with a response that has the question's ID and no records.
		private static async Task RespondOnce(UdpClient Server)
		{
			UdpReceiveResult Query = await Server.ReceiveAsync();
			byte[] Response = [Query.Buffer[0], Query.Buffer[1], 0x80, 0, 0, 0, 0, 0, 0, 0, 0, 0];

			await Server.SendAsync(Response, Response.Length, Query.RemoteEndPoint);
		}
	}
}
