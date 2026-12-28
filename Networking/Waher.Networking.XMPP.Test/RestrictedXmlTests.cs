using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Waher.Networking.XMPP.Events;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Processing instructions are not permitted in XMPP. If a server passes them on, others can use them to hide where a stanza ends, and choose
	/// the sender of the next one. The connection is therefore closed.
	/// </summary>
	[TestClass]
	public class RestrictedXmlTests
	{
		private const string Stream = " xmlns:stream='http://etherx.jabber.org/streams'>";
		private const string Message1 = "<message type='normal' from='sender@example.org/a'><body>1</body></message>";
		private const string Message2 = "<message type='normal' from='sender@example.org/a'><body>2</body><?x ?></message>";
		private const string Message3 = "<message type='normal' from='other@example.org/a'><body>3</body><?x ></y></y>?></message>";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private readonly List<string> received = [];

		/// <param name="InParts">If the text is received in two parts, and the first part ends with the first characters of the instruction.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_01_Client(bool InParts)
		{
			TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			XmppClient Client = new("127.0.0.1", ((IPEndPoint)Listener.LocalEndpoint).Port, "test", "testpwd", "en", typeof(RestrictedXmlTests).Assembly);

			try
			{
				Client.OnNormalMessage += this.MessageReceived;
				await Client.Connect("example.org");

				using TcpClient Server = await Listener.AcceptTcpClientAsync().WaitAsync(timeout);
				NetworkStream Data = Server.GetStream();

				await NestingTests.WaitFor(Data, "<stream:stream ").WaitAsync(timeout);
				await NestingTests.Send(Data, "<?xml version='1.0'?><stream:stream id='1' from='example.org' version='1.0' xmlns='jabber:client'" + Stream);
				await SendMessages(Data, InParts);

				await this.AssertClosed(() => Client.State);
			}
			finally
			{
				await Client.DisposeAsync();
				Listener.Stop();
			}
		}

		/// <param name="InParts">If the text is received in two parts, and the first part ends with the first characters of the instruction.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_02_Component(bool InParts)
		{
			TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			XmppComponent Component = new("127.0.0.1", ((IPEndPoint)Listener.LocalEndpoint).Port, "component.example.org", "secret",
				"collaboration", "test", "Test component");

			try
			{
				Component.OnNormalMessage += this.MessageReceived;

				using TcpClient Server = await Listener.AcceptTcpClientAsync().WaitAsync(timeout);
				NetworkStream Data = Server.GetStream();

				await NestingTests.WaitFor(Data, "<stream:stream ").WaitAsync(timeout);
				await NestingTests.Send(Data, "<?xml version='1.0'?><stream:stream id='1' from='component.example.org' xmlns='jabber:component:accept'" + Stream);
				await NestingTests.WaitFor(Data, "</handshake>").WaitAsync(timeout);
				await NestingTests.Send(Data, "<handshake/>");
				await SendMessages(Data, InParts);

				await this.AssertClosed(() => Component.State);
			}
			finally
			{
				await Component.DisposeAsync();
				Listener.Stop();
			}
		}

		private Task MessageReceived(object Sender, MessageEventArgs e)
		{
			lock (this.received)
			{
				this.received.Add(e.Body);
			}

			return Task.CompletedTask;
		}

		private static async Task SendMessages(NetworkStream Data, bool InParts)
		{
			string Xml = Message1 + Message2 + Message3;

			if (InParts)
			{
				int i = Xml.IndexOf("<?") + 2;

				await NestingTests.Send(Data, Xml[..i]);
				await Task.Delay(100);
				await NestingTests.Send(Data, Xml[i..]);
			}
			else
				await NestingTests.Send(Data, Xml);
		}

		/// <summary>
		/// Checks that the connection is closed, and that only the first message has been received.
		/// </summary>
		private async Task AssertClosed(Func<XmppState> GetState)
		{
			DateTime Timeout = DateTime.UtcNow.Add(timeout);

			while (GetState() != XmppState.Error && DateTime.UtcNow < Timeout)
				await Task.Delay(10);

			await Task.Delay(100);      // Time for messages to be processed.

			Assert.AreEqual(XmppState.Error, GetState());

			lock (this.received)
			{
				Assert.AreEqual("1", string.Join(", ", this.received));
			}
		}
	}
}