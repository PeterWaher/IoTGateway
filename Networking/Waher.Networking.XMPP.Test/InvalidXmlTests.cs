using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Networking.XMPP.Control;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.StanzaErrors;
using Waher.Things.ControlParameters;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Others choose what is in the stanzas a client receives, and parts of it are repeated in the responses. This must not close the connection of
	/// the client, and nobody else can choose what the client sends.
	/// </summary>
	[TestClass]
	public class InvalidXmlTests
	{
		private const string Stream = " xmlns:stream='http://etherx.jabber.org/streams'>";
		private const string Sender = "sender@example.org/a";
		private const string Injected = "1'/><message to='other@example.org'><body>Injected</body></message><iq type='result' id='2";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private readonly StringBuilder sent = new();
		private NestingTests.TestTransport transport;
		private XmppClient client;

		[TestInitialize]
		public void TestInitialize()
		{
			this.transport = new NestingTests.TestTransport();
			this.transport.OnTextSent += (_, Text) =>
			{
				lock (this.sent)
				{
					this.sent.Append(Text);
				}

				return Task.FromResult(true);
			};

			this.client = new XmppClient(this.transport, XmppState.Connected, "<stream:stream xmlns='jabber:client'" + Stream, "</stream:stream>",
				"receiver@example.org", typeof(InvalidXmlTests).Assembly);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.client is not null)
			{
				await this.client.DisposeAsync();
				this.client = null;
			}
		}

		/// <summary>
		/// If a stanza cannot be read, for instance because it uses a namespace prefix that is not declared, but it is clear where it ends, only the
		/// stanza is ignored. If it is not clear where it ends, the connection is closed.
		/// </summary>
		[TestMethod]
		[DataRow("<foo:x/>", true)]
		[DataRow("<body foo:a='1'/>", true)]
		[DataRow("<x></y>", false)]
		public async Task Test_01_Receive_Unreadable(string Content, bool Ignored)
		{
			TaskCompletionSource<string> Received = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.client.OnNormalMessage += (_, e) =>
			{
				Received.TrySetResult(e.Id);
				return Task.CompletedTask;
			};

			Assert.AreEqual(Ignored, await this.transport.Receive("<message id='1' type='normal' from='" + Sender + "'>" + Content + "</message>"));
			Assert.AreEqual(Ignored ? XmppState.Connected : XmppState.Error, this.client.State);

			if (Ignored)
			{
				await this.transport.Receive("<message id='2' type='normal' from='" + Sender + "'/>");
				Assert.AreEqual("2", await Received.Task.WaitAsync(timeout));
			}
		}

		/// <summary>
		/// The ID of a request is included in the response as text, both in results and in errors.
		/// </summary>
		[TestMethod]
		[DataRow("<query xmlns='" + XmppClient.NamespaceServiceDiscoveryInfo + "'/>", "result")]
		[DataRow("<unknown xmlns='urn:test'/>", "error")]
		public async Task Test_02_Respond_Id(string Content, string Type)
		{
			await this.transport.Receive("<iq type='get' id='" + XML.Encode(Injected) + "' from='" + Sender + "'>" + Content + "</iq>");

			XmlElement Response = await this.GetSent(1);

			Assert.AreEqual("iq", Response.LocalName);
			Assert.AreEqual(Type, Response.GetAttribute("type"));
			Assert.AreEqual(Injected, Response.GetAttribute("id"));
			Assert.AreEqual(Sender, Response.GetAttribute("to"));
		}

		/// <summary>
		/// A device includes the name of a control parameter it does not have, in its response, as text.
		/// </summary>
		[TestMethod]
		public async Task Test_03_Respond_ControlParameterName()
		{
			const string Name = "x\"/></error></iq><message to='other@example.org'><body>Injected</body></message><iq type='error'><error><y y=\"";

			using ControlServer Server = new(this.client, new BooleanControlParameter("On", "Main", "On:", "If the device is on.",
				(_) => Task.FromResult<bool?>(true), (_, _) => Task.CompletedTask));

			await this.transport.Receive("<iq type='set' id='1' from='" + Sender + "'><set xmlns='" + ControlClient.NamespaceControlIeeeV1 + "'><b n='" +
				XML.Encode(Name) + "' v='true'/></set></iq>");

			XmlElement Response = await this.GetSent(1);

			Assert.AreEqual("iq", Response.LocalName);
			Assert.AreEqual("error", Response.GetAttribute("type"));
			Assert.Contains(XML.Encode("<y y="), Response.InnerXml);
		}

		/// <summary>
		/// If the server were not able to read a request, it would close the connection. The request is not sent, and the caller is told at once.
		/// </summary>
		[TestMethod]
		[DataRow("<a><b></a>")]
		[DataRow("<foo:a/>")]
		[DataRow("<a/></iq><message to='other@example.org'/><iq type='get' id='2'>")]
		[DataRow("<a><?php x?></a>")]
		public async Task Test_04_Send_Unreadable(string Content)
		{
			TaskCompletionSource<IqResultEventArgs> Result = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.client.SendIqGet(Sender, Content, (_, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;
			}, null);

			IqResultEventArgs e = await Result.Task.WaitAsync(timeout);

			Assert.IsFalse(e.Ok);
			Assert.IsInstanceOfType<BadRequestException>(e.StanzaError);
			Assert.IsNull(await this.GetSent(0));
			Assert.AreEqual(XmppState.Connected, this.client.State);
		}

		/// <summary>
		/// Text can contain half a character, for instance if it has been shortened, or other characters that are not permitted in XML. The rest of
		/// the text is sent.
		/// </summary>
		[TestMethod]
		public async Task Test_05_Send_InvalidCharacters()
		{
			await this.client.SendChatMessage(Sender, "a\uD83D b\uFFFF c\U0001F600");

			XmlElement Message = await this.GetSent(1);
			Assert.AreEqual("a\uFFFD b\uFFFD c\U0001F600", Message["body"].InnerText);
		}

		/// <summary>
		/// If a stanza is longer than the recipient accepts, it would close the connection. It is not sent.
		/// </summary>
		[TestMethod]
		public async Task Test_06_Send_TooLong()
		{
			await this.client.SendChatMessage(Sender, new string('\'', 7000000));     // Six characters are used to encode each one of them.
			Assert.IsNull(await this.GetSent(0));

			await this.client.SendChatMessage(Sender, "Hello");
			Assert.AreEqual("Hello", (await this.GetSent(1))["body"].InnerText);
		}

		/// <summary>
		/// Components also ignore stanzas they cannot read, and include the ID of a request as text.
		/// </summary>
		[TestMethod]
		public async Task Test_07_Component()
		{
			TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			XmppComponent Component = new("127.0.0.1", ((IPEndPoint)Listener.LocalEndpoint).Port, "receiver.example.org", "secret",
				"collaboration", "test", "Test component");

			try
			{
				using TcpClient Server = await Listener.AcceptTcpClientAsync().WaitAsync(timeout);
				NetworkStream Data = Server.GetStream();

				await NestingTests.WaitFor(Data, Stream).WaitAsync(timeout);
				await NestingTests.Send(Data, "<?xml version='1.0'?><stream:stream id='1' from='receiver.example.org' xmlns='jabber:component:accept'" + Stream);
				await NestingTests.WaitFor(Data, "</handshake>").WaitAsync(timeout);
				await NestingTests.Send(Data, "<handshake/>");

				await NestingTests.Send(Data, "<message id='1' from='" + Sender + "' to='receiver.example.org'><foo:x/></message>");
				await NestingTests.Send(Data, "<iq type='get' id='" + XML.Encode(Injected) + "' from='" + Sender + "' to='receiver.example.org'>" +
					"<unknown xmlns='urn:test'/></iq>");

				await NestingTests.WaitFor(Data, "id='" + XML.Encode(Injected) + "'").WaitAsync(timeout);
				Assert.AreEqual(XmppState.Connected, Component.State);
			}
			finally
			{
				await Component.DisposeAsync();
				Listener.Stop();
			}
		}

		/// <summary>
		/// Gets the stanza the client has sent.
		/// </summary>
		/// <param name="Expected">Expected number of stanzas.</param>
		/// <returns>Last stanza sent, or null if none.</returns>
		private async Task<XmlElement> GetSent(int Expected)
		{
			DateTime Timeout = DateTime.UtcNow.Add(timeout);

			while (true)
			{
				string Xml;

				lock (this.sent)
				{
					Xml = this.sent.ToString();
				}

				if (string.IsNullOrEmpty(Xml) && Expected > 0)
				{
					Assert.IsTrue(DateTime.UtcNow < Timeout, "Nothing sent.");
					await Task.Delay(10);
					continue;
				}

				XmlElement Sent = XML.ParseXml("<x>" + Xml + "</x>", true).DocumentElement;
				Assert.HasCount(Expected, Sent.ChildNodes);

				return (XmlElement)Sent.LastChild;
			}
		}
	}
}
