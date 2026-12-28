using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Networking.XMPP.Events;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Anyone who knows the address of a client or a component can send responses to it, and the identities of its requests are easy to guess.
	/// Only responses from the recipient of a request, or from the own server, are accepted.
	/// </summary>
	[TestClass]
	public class ResponseSenderTests
	{
		private const string Stream = " xmlns:stream='http://etherx.jabber.org/streams'>";
		private const string Domain = "example.org";
		private const string Account = "receiver@example.org";
		private const string ComponentAddress = "receiver.example.org";
		private const string Asked = "asked@example.net/A";
		private const string Stranger = "other@example.com/a";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private TcpListener listener;
		private TcpClient connection;
		private NetworkStream data;
		private XmppClient client;
		private XmppComponent component;

		[TestInitialize]
		public void TestInitialize()
		{
			this.listener = new TcpListener(IPAddress.Loopback, 0);
			this.listener.Start();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.client is not null)
				await this.client.DisposeAsync();

			if (this.component is not null)
				await this.component.DisposeAsync();

			this.connection?.Dispose();
			this.listener.Dispose();
		}

		/// <summary>
		/// A response from somebody else is ignored. The request is still pending, and the real response is accepted.
		/// </summary>
		/// <param name="From">Sender of the false response.</param>
		[TestMethod]
		[DataRow(Stranger)]
		[DataRow("example.com")]
		[DataRow("asked@example.net")]          // If the recipient is an occupant of a room, this is the room.
		[DataRow("asked@example.net/a")]        // Another occupant of the room.
		[DataRow("asked@example.net.example.com/A")]
		public async Task Test_01_Client_Others(string From)
		{
			await this.Login(Domain, null);

			Assert.AreEqual(Asked, await this.Ask(Asked, (Id) => Iq("error", Id, From), Asked));
			Assert.AreEqual(Asked, await this.Ask(Asked, (Id) => Iq("result", Id, From), Asked));
		}

		/// <summary>
		/// The case of accounts and domains does not matter. The server can respond from its domain, from the account of the client, or without
		/// address.
		/// </summary>
		/// <param name="To">Recipient of the request.</param>
		/// <param name="From">Sender of the real response.</param>
		[TestMethod]
		[DataRow(Asked, "Asked@Example.Net/A")]
		[DataRow(Asked, Domain)]
		[DataRow(Asked, "")]
		[DataRow(Domain, Domain)]
		[DataRow(Account, "")]
		[DataRow("", Domain)]
		[DataRow("", Account)]
		[DataRow("", Account + "/r")]
		[DataRow("", "")]
		public async Task Test_02_Client_Server(string To, string From)
		{
			await this.Login(Domain, null);

			Assert.AreEqual(From, await this.Ask(To, (Id) => Iq("result", Id, Stranger), From));
		}

		/// <summary>
		/// The server can respond to the requests of a login from different addresses.
		/// </summary>
		/// <param name="From">Address of the server.</param>
		[TestMethod]
		[DataRow(Domain)]
		[DataRow(Account)]
		[DataRow(Account + "/r")]
		[DataRow("")]
		public async Task Test_03_Login(string From)
		{
			await this.Login(From, null);

			Assert.AreEqual(Account + "/r", this.client.FullJID);
			Assert.IsNotNull(this.client.GetRosterItem("contact@example.org"));
		}

		/// <summary>
		/// Others cannot keep a client from logging in, or add themselves to its contacts.
		/// </summary>
		/// <param name="Request">Request others respond to, before the server does.</param>
		[TestMethod]
		[DataRow("bind")]
		[DataRow("session")]
		[DataRow("query")]
		public async Task Test_04_Login_Others(string Request)
		{
			await this.Login(Domain, Request);

			Assert.AreEqual(Account + "/r", this.client.FullJID);
			Assert.IsNotNull(this.client.GetRosterItem("contact@example.org"));
			Assert.IsNull(this.client.GetRosterItem("other@example.com"));
		}

		/// <summary>
		/// An IQ stanza is not the response to a presence request, and a presence stanza is not the response to an IQ request.
		/// </summary>
		[TestMethod]
		public async Task Test_05_Client_Presence()
		{
			await this.Login(Domain, null);

			Assert.AreEqual(Asked, await this.Ask(Asked, (Id) => Presence(Id, Asked), Asked));

			TaskCompletionSource<PresenceEventArgs> Response = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.client.SendDirectedPresence(string.Empty, Asked, "<x xmlns='urn:test'/>", (_, e) =>
			{
				Response.TrySetResult(e);
				return Task.CompletedTask;
			}, "State");

			string Id = await this.Receive("</presence>");

			await this.Send(Iq("error", Id, Asked));
			await this.Send(Presence(Id, Stranger));
			await this.Send(Presence(Id, Asked));

			PresenceEventArgs e = await Response.Task.WaitAsync(timeout);

			Assert.AreEqual(Asked, e.From);
			Assert.AreEqual("State", e.State);
		}

		/// <summary>
		/// Components are not told the domain of the server. It is normally a parent of the domain of the component, or of the host.
		/// </summary>
		/// <param name="To">Recipient of the request.</param>
		/// <param name="From">Sender of the real response.</param>
		[TestMethod]
		[DataRow(Asked, Asked)]
		[DataRow(Asked, "")]
		[DataRow("", ComponentAddress)]
		[DataRow("", Domain)]
		[DataRow("", "127.0.0.1")]
		[DataRow("", "")]
		public async Task Test_06_Component(string To, string From)
		{
			await this.ConnectComponent();

			foreach (string Other in new string[] { Stranger, "example.com", "ample.org", "other.example.org", "asked@example.net" })
				Assert.AreEqual(From, await this.Ask(To, (Id) => Iq("result", Id, Other), From));

			Assert.AreEqual(From, await this.Ask(To, (Id) => Presence(Id, Stranger), From));
		}

		/// <summary>
		/// A server can respond to a presence probe with a stanza the contact has sent earlier, and which the contact has given its identity.
		/// </summary>
		/// <param name="ContactId">Identity of the presence of the contact, or null if it is the identity of the probe.</param>
		[TestMethod]
		[DataRow(null)]
		[DataRow("")]
		[DataRow("x")]
		[DataRow("1000")]
		public async Task Test_07_Component_Presence(string ContactId)
		{
			await this.ConnectComponent();

			TaskCompletionSource<PresenceEventArgs> Response = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.component.PresenceProbe("asked@example.net", (_, e) =>
			{
				Response.TrySetResult(e);
				return Task.CompletedTask;
			}, "State");

			string Id = await this.Receive("type='probe'/>");

			await this.Send(Iq("error", Id, Stranger));
			await this.Send(Presence(Id, Stranger));
			await this.Send(Presence(ContactId ?? Id, Asked));

			PresenceEventArgs e = await Response.Task.WaitAsync(timeout);

			Assert.AreEqual(Asked, e.From);
			Assert.AreEqual("State", e.State);
		}

		/// <summary>
		/// There is no server between peers. Everything comes from the peer, which responds from its full address, also if the request was sent to
		/// another of its addresses, or without address.
		/// </summary>
		/// <param name="To">Recipient of the request.</param>
		[TestMethod]
		[DataRow(Asked)]
		[DataRow("asked@example.net")]
		[DataRow("")]
		public async Task Test_08_Peers(string To)
		{
			NestingTests.TestTransport Transport1 = new();
			NestingTests.TestTransport Transport2 = new();
			TaskCompletionSource<IqResultEventArgs> Response = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Connect(Transport1, Transport2);
			Connect(Transport2, Transport1);

			this.client = ConnectedPeer(Transport1, Account + "/r");
			XmppClient Peer = ConnectedPeer(Transport2, Asked);

			try
			{
				await this.client.SendPing(To, (_, e) =>
				{
					Response.TrySetResult(e);
					return Task.CompletedTask;
				}, null);

				IqResultEventArgs e = await Response.Task.WaitAsync(timeout);

				Assert.IsTrue(e.Ok);
				Assert.AreEqual(Asked, e.From);
			}
			finally
			{
				await Peer.DisposeAsync();
			}

			static void Connect(NestingTests.TestTransport From, NestingTests.TestTransport To)
			{
				From.OnTextSent += (_, Text) =>
				{
					Task.Run(() => To.Receive(Text));
					return Task.FromResult(true);
				};
			}

			static XmppClient ConnectedPeer(NestingTests.TestTransport Transport, string FullJid)
			{
				return new(Transport, XmppState.Connected, "<stream:stream xmlns='jabber:client'" + Stream, "</stream:stream>", FullJid,
					typeof(ResponseSenderTests).Assembly)
				{
					SendFromAddress = true
				};
			}
		}

		/// <summary>
		/// Makes a request.
		/// </summary>
		/// <param name="To">Recipient of the request.</param>
		/// <param name="FalseResponse">Creates the first stanza sent to the client or component, from the identity of the request.</param>
		/// <param name="From">Sender of the real response, which is sent afterwards.</param>
		/// <returns>Sender of the response that was accepted.</returns>
		private async Task<string> Ask(string To, Func<string, string> FalseResponse, string From)
		{
			const string Xml = "<query xmlns='urn:test'/>";
			TaskCompletionSource<string> Sender = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Task Callback(object _, IqResultEventArgs e)
			{
				Sender.TrySetResult(e.From);
				return Task.CompletedTask;
			}

			if (this.component is null)
				await this.client.SendIqGet(To, Xml, Callback, null);
			else
				await this.component.SendIqGet(ComponentAddress, To, Xml, Callback, null);

			string Id = await this.Receive("</iq>");

			await this.Send(FalseResponse(Id));
			await this.Send(Iq("result", Id, From));

			return await Sender.Task.WaitAsync(timeout);
		}

		/// <summary>
		/// Logs in the client.
		/// </summary>
		/// <param name="From">Address the server responds from.</param>
		/// <param name="FalseResponse">Request others respond to, before the server does, or null if none.</param>
		private async Task Login(string From, string FalseResponse)
		{
			this.client = new XmppClient("127.0.0.1", ((IPEndPoint)this.listener.LocalEndpoint).Port, "receiver", "testpwd", "en",
				typeof(ResponseSenderTests).Assembly)
			{
				AllowEncryption = false,
				AllowPlain = true
			};

			await this.client.Connect(Domain);
			await this.Accept();
			await this.SendStream("jabber:client", Domain, "<mechanisms xmlns='urn:ietf:params:xml:ns:xmpp-sasl'><mechanism>PLAIN</mechanism></mechanisms>");
			await this.Receive("</auth>");
			await this.Send("<success xmlns='urn:ietf:params:xml:ns:xmpp-sasl'/>");
			await this.SendStream("jabber:client", Domain, "<bind xmlns='urn:ietf:params:xml:ns:xmpp-bind'/><session xmlns='urn:ietf:params:xml:ns:xmpp-session'/>");

			await Respond("bind", "error", "<jid>" + Account + "/r</jid>", "urn:ietf:params:xml:ns:xmpp-bind");
			await Respond("session", "error", string.Empty, "urn:ietf:params:xml:ns:xmpp-session");
			await Respond("query", "result", "<item jid='contact@example.org' subscription='both'/>", XmppClient.NamespaceRoster);

			await this.Receive("</presence>");
			Assert.AreEqual(0, await this.client.WaitStateAsync(10000, XmppState.Connected, XmppState.Error));

			async Task Respond(string Request, string FalseType, string Content, string Namespace)
			{
				string Id = await this.Receive("</iq>");

				if (Request == FalseResponse)
					await this.Send(Iq(FalseType, Id, Stranger, "<query xmlns='" + Namespace + "'><item jid='other@example.com' subscription='both'/></query>"));

				await this.Send(Iq("result", Id, From, "<" + Request + " xmlns='" + Namespace + "'>" + Content + "</" + Request + ">"));
			}
		}

		private async Task ConnectComponent()
		{
			this.component = new XmppComponent("127.0.0.1", ((IPEndPoint)this.listener.LocalEndpoint).Port, ComponentAddress, "secret",
				"collaboration", "test", "Test component");

			await this.Accept();
			await this.SendStream("jabber:component:accept", ComponentAddress, null);
			await this.Receive("</handshake>");
			await this.Send("<handshake/>");

			DateTime Timeout = DateTime.UtcNow.Add(timeout);

			while (this.component.State != XmppState.Connected)
			{
				Assert.IsTrue(DateTime.UtcNow < Timeout, "Not connected.");
				await Task.Delay(10);
			}
		}

		private async Task Accept()
		{
			this.connection = await this.listener.AcceptTcpClientAsync().WaitAsync(timeout);
			this.data = this.connection.GetStream();
		}

		/// <summary>
		/// Waits for the stream header of the client or component, and responds to it.
		/// </summary>
		private async Task SendStream(string Namespace, string From, string Features)
		{
			await this.Receive(Stream);
			await this.Send("<?xml version='1.0'?><stream:stream id='1' from='" + From + "' version='1.0' xmlns='" + Namespace + "'" + Stream);

			if (Features is not null)
				await this.Send("<stream:features>" + Features + "</stream:features>");
		}

		private Task Send(string Xml)
		{
			return NestingTests.Send(this.data, Xml);
		}

		/// <summary>
		/// Receives a request.
		/// </summary>
		/// <param name="End">End of the request.</param>
		/// <returns>Identity of the request.</returns>
		private async Task<string> Receive(string End)
		{
			string Xml = await NestingTests.WaitFor(this.data, End).WaitAsync(timeout);
			return Regex.Match(Xml, " id='([^']*)'", RegexOptions.RightToLeft).Groups[1].Value;
		}

		private static string Iq(string Type, string Id, string From)
		{
			return Iq(Type, Id, From, string.Empty);
		}

		private static string Iq(string Type, string Id, string From, string Content)
		{
			return "<iq type='" + Type + "' id='" + Id + "'" + FromAttribute(From) + ">" + Content + "</iq>";
		}

		private static string Presence(string Id, string From)
		{
			return "<presence id='" + Id + "'" + FromAttribute(From) + "/>";
		}

		private static string FromAttribute(string From)
		{
			return string.IsNullOrEmpty(From) ? string.Empty : " from='" + From + "'";
		}
	}
}
