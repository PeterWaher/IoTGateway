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
			// connection reset to the receive on the socket that sent it. Responses must still be received after
			// that. No network access is needed: both ports are on this machine.

			using DnsUdpClient Client = new();
			IPAddress Local = ClientAddress(Client);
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
			IPAddress Local = ClientAddress(Client);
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
			// The client's sockets cannot send to an address of the other address family. Such a question fails
			// at once, with a server failure that repeats the question, instead of when it times out, and
			// questions after it are still sent. No network access is needed: the responder is on this machine.

			using DnsUdpClient Client = new();
			IPAddress Local = ClientAddress(Client);
			IPEndPoint Unsendable = new(Local.AddressFamily == AddressFamily.InterNetwork ?
				IPAddress.Parse("2001:db8::1") : IPAddress.Parse("192.0.2.1"), 53);

			using UdpClient Server = new(new IPEndPoint(Local, 0));
			Task Serving = RespondOnce(Server);
			Question[] Questions = [new Question("www.example.test", QTYPE.A, QCLASS.IN)];

			DnsMessage Failed = await Client.QueryAsync(Questions, Unsendable, 5000);
			Assert.IsTrue(Failed.Response);
			Assert.AreEqual(RCode.ServFail, Failed.RCode);
			Assert.AreEqual(1, Failed.Questions.Length);
			Assert.AreEqual("www.example.test", Failed.Questions[0].QNAME);
			Assert.AreEqual(QTYPE.A, Failed.Questions[0].QTYPE);
			Assert.AreEqual(QCLASS.IN, Failed.Questions[0].QCLASS);

			DnsMessage Response = await Client.QueryAsync(Questions, (IPEndPoint)Server.Client.LocalEndPoint, 5000);
			Assert.IsTrue(Response.Response);
			Assert.AreEqual(RCode.NoError, Response.RCode);
			await Serving;
		}

		[TestMethod]
		public async Task Test_10_New_Port_When_Sent_Again()
		{
			// A question sent again comes from another port than the first time. Some networks drop the
			// datagrams of a UDP flow that carries many DNS messages, for seconds at a time. No network access is
			// needed: the port that receives the question is on this machine, and never answers. It reads what
			// arrived after the time-out, so that it cannot wait forever.

			using DnsUdpClient Client = new();
			using UdpClient Silent = new(new IPEndPoint(ClientAddress(Client), 0));
			Question[] Questions = [new Question("www.example.test", QTYPE.A, QCLASS.IN)];

			await Assert.ThrowsExactlyAsync<TimeoutException>(() =>
				Client.QueryAsync(Questions, (IPEndPoint)Silent.Client.LocalEndPoint, 3000));

			// The question arrived at 0 and 2 seconds, and waits in the socket's buffer.

			Assert.IsTrue(Silent.Available > 0, "Question not received.");
			IPEndPoint First = (await Silent.ReceiveAsync()).RemoteEndPoint;

			Assert.IsTrue(Silent.Available > 0, "Question not received again.");
			IPEndPoint Again = (await Silent.ReceiveAsync()).RemoteEndPoint;

			Assert.AreNotEqual(First.Port, Again.Port);
		}

		// The local address the client sends from.
		private static IPAddress ClientAddress(DnsUdpClient Client)
		{
			FieldInfo Field = typeof(DnsUdpClient).GetField("localAddress", BindingFlags.NonPublic | BindingFlags.Instance) ??
				throw new MissingFieldException(nameof(DnsUdpClient), "localAddress");

			return (IPAddress)Field.GetValue(Client);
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
