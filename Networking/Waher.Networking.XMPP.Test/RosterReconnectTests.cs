using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// The client fetches the roster when it logs in for the first time. If other applications use the same account, they can change the roster
	/// while the client is disconnected. The client sees the changes if it fetches the roster again when it reconnects, which is optional.
	/// </summary>
	[TestClass]
	public class RosterReconnectTests
	{
		private const string Stream = " xmlns:stream='http://etherx.jabber.org/streams'>";
		private const string Domain = "example.org";
		private const string Account = "receiver@example.org";
		private const string Friend = "friend@example.org";
		private const string Contact = "contact@example.org";
		private const string Stranger = "stranger@example.org";

		private const string FriendItem = "<item jid='" + Friend + "' name='Friend' subscription='both'><group>Friends</group></item>";
		private const string FriendRenamed = "<item jid='" + Friend + "' name='Renamed' subscription='both'><group>Friends</group></item>";
		private const string FriendRemoved = "<item jid='" + Friend + "' subscription='remove'/>";
		private const string ContactAsked = "<item jid='" + Contact + "' name='Contact' subscription='none' ask='subscribe'/>";
		private const string ContactAccepted = "<item jid='" + Contact + "' name='Contact' subscription='to'/>";
		private const string StrangerItem = "<item jid='" + Stranger + "' name='Stranger' subscription='from'/>";
		private const string NotRequested = null;

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private readonly List<string> events = new();
		private TcpListener listener;
		private TcpClient connection;
		private NetworkStream data;
		private XmppClient client;

		[TestInitialize]
		public void TestInitialize()
		{
			this.listener = new TcpListener(IPAddress.Loopback, 0);
			this.listener.Start();

			this.client = new XmppClient("127.0.0.1", ((IPEndPoint)this.listener.LocalEndpoint).Port, "receiver", "testpwd", "en",
				typeof(RosterReconnectTests).Assembly)
			{
				AllowEncryption = false,
				AllowPlain = true
			};

			this.client.OnRosterItemAdded += (_, e) => this.Record("Added " + e.BareJid);
			this.client.OnRosterItemUpdated += (_, e) => this.Record("Updated " + e.BareJid);
			this.client.OnRosterItemRemoved += (_, e) => this.Record("Removed " + e.BareJid + ": " + e.Name + ", " + e.State);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			await this.client.DisposeAsync();

			this.connection?.Dispose();
			this.listener.Dispose();
		}

		/// <summary>
		/// The roster is not fetched again, unless the application decides that it should be.
		/// </summary>
		/// <param name="Value">Value chosen by the application, or null if it does not choose any.</param>
		[TestMethod]
		[DataRow(null)]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_01_Credentials(bool? Value)
		{
			XmppCredentials Credentials = new()
			{
				Host = Domain,
				Account = "receiver",
				Password = "testpwd"
			};

			if (Value.HasValue)
				Credentials.RequestRosterOnReconnect = Value.Value;

			XmppClient Client = new(Credentials, "en", typeof(RosterReconnectTests).Assembly);

			Assert.AreEqual(Value ?? false, Client.RequestRosterOnReconnect);
			Assert.IsTrue(Client.RequestRosterOnStartup);
			Assert.IsFalse(this.client.RequestRosterOnReconnect);

			await Client.DisposeAsync();
		}

		/// <summary>
		/// The differences are reported, if the roster is fetched again. Otherwise, the client keeps what it knows.
		/// </summary>
		/// <param name="FetchAgain">If the roster is fetched again.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_02_Changed_While_Disconnected(bool FetchAgain)
		{
			this.client.RequestRosterOnReconnect = FetchAgain;

			await this.Login(FriendItem + ContactAsked + StrangerItem);
			await this.AssertEvents();

			RosterItem Item = this.client[Friend];

			await this.Disconnect();
			await this.Login(FetchAgain ? ContactAccepted + FriendItem + "<item jid='new@example.org'/>" : NotRequested);

			if (FetchAgain)
			{
				await this.AssertEvents("Added new@example.org", "Removed " + Stranger + ": Stranger, Remove", "Updated " + Contact);

				Assert.HasCount(3, this.client.Roster);
				Assert.IsNull(this.client[Stranger]);
				Assert.AreEqual(SubscriptionState.To, this.client[Contact].State);
				Assert.AreEqual(PendingSubscription.None, this.client[Contact].PendingSubscription);
				Assert.AreEqual(SubscriptionState.None, this.client["new@example.org"].State);
			}
			else
			{
				await this.AssertEvents();

				Assert.HasCount(3, this.client.Roster);
				Assert.AreEqual(SubscriptionState.From, this.client[Stranger].State);
				Assert.AreEqual(SubscriptionState.None, this.client[Contact].State);
			}

			Assert.AreSame(Item, this.client[Friend], "Replaced without having changed.");

			// The client also reconnects without having been disconnected. Nothing has changed this time.

			this.events.Clear();
			await this.Login(FetchAgain ? ContactAccepted + FriendItem + "<item jid='new@example.org'/>" : NotRequested);
			await this.AssertEvents();
		}

		/// <summary>
		/// The application reads the roster when the client is connected for the first time. No events are raised, even if the client does not
		/// succeed in logging in at once.
		/// </summary>
		[TestMethod]
		public async Task Test_03_First_Login_Interrupted()
		{
			this.client.RequestRosterOnReconnect = true;

			Assert.Contains(XmppClient.NamespaceRoster, await this.StartLogin());

			await this.Disconnect();
			await this.Login(FriendItem);
			await this.AssertEvents();

			Assert.IsNotNull(this.client[Friend]);
		}

		/// <summary>
		/// What happens when the client reconnects does not depend on if the roster is fetched on startup.
		/// </summary>
		/// <param name="FetchAgain">If the roster is fetched when the client reconnects.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_04_Not_On_Startup(bool FetchAgain)
		{
			this.client.RequestRosterOnStartup = false;
			this.client.RequestRosterOnReconnect = FetchAgain;

			await this.Login(NotRequested);
			Assert.IsFalse(this.client.HasRoster);

			await this.Disconnect();
			await this.Login(FetchAgain ? FriendItem : NotRequested);

			if (FetchAgain)
				await this.AssertEvents("Added " + Friend);
			else
				await this.AssertEvents();

			Assert.AreEqual(FetchAgain, this.client.HasRoster);
		}

		/// <summary>
		/// If the server cannot provide the roster, the client keeps what it knows, and tries again the next time it reconnects.
		/// </summary>
		[TestMethod]
		public async Task Test_05_Refused()
		{
			this.client.RequestRosterOnReconnect = true;

			await this.Login(FriendItem);
			await this.Disconnect();
			await this.Login((Id) => "<iq type='error' id='" + Id + "'><error type='wait'>" +
				"<internal-server-error xmlns='urn:ietf:params:xml:ns:xmpp-stanzas'/></error></iq>");

			await this.AssertEvents();
			Assert.IsNotNull(this.client[Friend]);

			await this.Disconnect();
			await this.Login(string.Empty);

			await this.AssertEvents("Removed " + Friend + ": Friend, Remove");
			Assert.IsEmpty(this.client.Roster);
		}

		/// <summary>
		/// The server can inform the client about a change while the client is fetching the roster. The roster does not contain the change, if the
		/// server read it before the change was made. The change is still valid, regardless of which one is received first.
		/// </summary>
		/// <param name="Change">Change the server informs the client about.</param>
		/// <param name="Event">Expected event.</param>
		/// <param name="Name">Expected name of the contact after the change, or null if it has been removed.</param>
		/// <param name="RosterFirst">If the client receives the roster first.</param>
		[TestMethod]
		[DataRow(StrangerItem, "Added " + Stranger, "Stranger", false)]
		[DataRow(StrangerItem, "Added " + Stranger, "Stranger", true)]
		[DataRow(FriendRenamed, "Updated " + Friend, "Renamed", false)]
		[DataRow(FriendRenamed, "Updated " + Friend, "Renamed", true)]
		[DataRow(FriendRemoved, "Removed " + Friend + ": , Remove", null, false)]
		[DataRow(FriendRemoved, "Removed " + Friend + ": , Remove", null, true)]
		public async Task Test_06_Changed_While_Fetching(string Change, string Event, string Name, bool RosterFirst)
		{
			string Push = "<iq type='set' id='push'><query xmlns='" + XmppClient.NamespaceRoster + "'>" + Change + "</query></iq>";

			this.client.RequestRosterOnReconnect = true;

			await this.Login(FriendItem);
			await this.Disconnect();
			await this.Login((Id) => RosterFirst ? Roster(Id, FriendItem) + Push : Push + Roster(Id, FriendItem));

			await this.AssertEvents(Event);
			Assert.AreEqual(Name, this.client[Event.Contains(Friend) ? Friend : Stranger]?.Name);
		}

		/// <summary>
		/// If the connection is lost while the client is changing a contact, it does not know if the server made the change. The application is
		/// informed when the roster has been fetched again.
		/// </summary>
		/// <param name="Changed">If the server made the change.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_07_Changed_By_Client(bool Changed)
		{
			this.client.RequestRosterOnReconnect = true;

			await this.Login(FriendItem);
			await this.client.UpdateRosterItem(Friend, "Renamed", "Friends");
			await this.Receive("</iq>");
			await this.Disconnect();
			await this.Login(Changed ? FriendRenamed : FriendItem);

			await this.AssertEvents("Updated " + Friend);
			Assert.AreEqual(Changed ? "Renamed" : "Friend", this.client[Friend].Name);
		}

		/// <summary>
		/// Lets the client log in, or reconnect if it has already logged in.
		/// </summary>
		/// <param name="Items">Contacts in the roster, or <see cref="NotRequested"/> if the client is not expected to request it.</param>
		private Task Login(string Items)
		{
			return this.Login(Items == NotRequested ? null : (Id) => Roster(Id, Items));
		}

		/// <summary>
		/// Lets the client log in, or reconnect if it has already logged in.
		/// </summary>
		/// <param name="Respond">Creates the response to the request for the roster, given the ID of the request. Is null, if the client is not
		/// expected to request the roster.</param>
		private async Task Login(Func<string, string> Respond)
		{
			string Request = await this.StartLogin();

			if (Respond is not null)
			{
				Assert.Contains(XmppClient.NamespaceRoster, Request, "Roster not requested.");

				await this.Send(Respond(GetId(Request)));
				Request = await this.Receive("</iq>", "</presence>");
			}

			Assert.DoesNotContain(XmppClient.NamespaceRoster, Request, "Roster requested.");
			Assert.AreEqual(0, await this.client.WaitStateAsync(10000, XmppState.Connected, XmppState.Error));
		}

		/// <summary>
		/// Lets the client log in, until it requests the roster, or sets its presence.
		/// </summary>
		/// <returns>What the client has sent.</returns>
		private async Task<string> StartLogin()
		{
			Task Connecting = this.connection is null ? this.client.Connect(Domain) : this.client.Reconnect();
			TcpClient Connection = await this.listener.AcceptTcpClientAsync().WaitAsync(timeout);

			this.connection?.Dispose();
			this.connection = Connection;
			this.data = Connection.GetStream();

			await Connecting;
			await this.SendStream("<mechanisms xmlns='urn:ietf:params:xml:ns:xmpp-sasl'><mechanism>PLAIN</mechanism></mechanisms>");
			await this.Receive("</auth>");
			await this.Send("<success xmlns='urn:ietf:params:xml:ns:xmpp-sasl'/>");
			await this.SendStream("<bind xmlns='urn:ietf:params:xml:ns:xmpp-bind'/>");

			string Id = GetId(await this.Receive("</iq>"));

			await this.Send("<iq type='result' id='" + Id + "'><bind xmlns='urn:ietf:params:xml:ns:xmpp-bind'><jid>" + Account + "/r</jid></bind></iq>");

			return await this.Receive("</iq>", "</presence>");
		}

		/// <summary>
		/// Closes the connection, as if the network had failed.
		/// </summary>
		private async Task Disconnect()
		{
			this.connection.Dispose();
			Assert.AreNotEqual(-1, await this.client.WaitStateAsync(10000, XmppState.Offline, XmppState.Error));
		}

		/// <summary>
		/// Waits for the stream header of the client, and responds to it.
		/// </summary>
		private async Task SendStream(string Features)
		{
			await this.Receive(Stream);
			await this.Send("<?xml version='1.0'?><stream:stream id='1' from='" + Domain + "' version='1.0' xmlns='jabber:client'" + Stream +
				"<stream:features>" + Features + "</stream:features>");
		}

		private Task Send(string Xml)
		{
			return NestingTests.Send(this.data, Xml);
		}

		/// <summary>
		/// Receives what the client sends.
		/// </summary>
		/// <param name="Ends">Texts to wait for. One of them is enough.</param>
		/// <returns>What the client has sent.</returns>
		private async Task<string> Receive(params string[] Ends)
		{
			byte[] Buffer = new byte[1024];
			StringBuilder sb = new();

			while (!Array.Exists(Ends, sb.ToString().Contains))
			{
				int Nr = await this.data.ReadAsync(Buffer).AsTask().WaitAsync(timeout);
				Assert.AreNotEqual(0, Nr, "Connection closed.");

				sb.Append(Encoding.UTF8.GetString(Buffer, 0, Nr));
			}

			return sb.ToString();
		}

		private static string GetId(string Request)
		{
			return Regex.Match(Request, " id='([^']*)'", RegexOptions.RightToLeft).Groups[1].Value;
		}

		private static string Roster(string Id, string Items)
		{
			return "<iq type='result' id='" + Id + "'><query xmlns='" + XmppClient.NamespaceRoster + "'>" + Items + "</query></iq>";
		}

		/// <summary>
		/// Checks what events have been raised. They are raised in separate tasks, so their order can vary.
		/// </summary>
		private async Task AssertEvents(params string[] Expected)
		{
			DateTime Timeout = DateTime.UtcNow.Add(timeout);
			string[] Events;

			while (this.GetEvents().Length < Expected.Length && DateTime.UtcNow < Timeout)
				await Task.Delay(10);

			await Task.Delay(100);      // There should not be more events.

			Events = this.GetEvents();
			CollectionAssert.AreEqual(Expected, Events, "Events: " + string.Join(", ", Events));
		}

		private string[] GetEvents()
		{
			lock (this.events)
			{
				string[] Result = this.events.ToArray();
				Array.Sort(Result, StringComparer.Ordinal);

				return Result;
			}
		}

		private Task Record(string Event)
		{
			lock (this.events)
			{
				this.events.Add(Event);
			}

			return Task.CompletedTask;
		}
	}
}
