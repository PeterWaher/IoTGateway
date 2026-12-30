using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Networking.XMPP.Events;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// The server keeps the roster. When a client adds or updates a contact, the server responds, and informs the clients of the account about
	/// the change, including the one that made it. The two stanzas can arrive in any order. Events are raised when the client is informed.
	/// </summary>
	[TestClass]
	public class RosterItemTests
	{
		private const string Account = "receiver@example.org";
		private const string Contact = "contact@example.org";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private readonly List<string> events = new();
		private NestingTests.TestTransport transport;
		private XmppClient client;
		private string subscription = "none";
		private bool informFirst = false;
		private bool refuse = false;
		private int nrChanges = 0;

		[TestInitialize]
		public void TestInitialize()
		{
			this.transport = new NestingTests.TestTransport();
			this.transport.OnTextSent += this.Respond;

			this.client = new XmppClient(this.transport, XmppState.Connected,
				"<stream:stream xmlns='jabber:client' xmlns:stream='http://etherx.jabber.org/streams'>", "</stream:stream>", Account,
				typeof(RosterItemTests).Assembly);

			this.client.OnRosterItemAdded += (_, e) => this.Record("Added " + e.BareJid);
			this.client.OnRosterItemUpdated += (_, e) => this.Record("Updated " + e.BareJid);
			this.client.OnRosterItemRemoved += (_, e) => this.Record("Removed " + e.BareJid);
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
		/// A contact is registered once, under its own address, and is gone when it has been removed.
		/// </summary>
		/// <param name="InformFirst">If the server informs the client before it responds.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_01_Add(bool InformFirst)
		{
			this.informFirst = InformFirst;

			Assert.IsTrue(await this.Add());
			await this.AssertEvents("Added " + Contact);
			this.AssertContact(SubscriptionState.None, string.Empty);

			await this.client.RemoveRosterItem(Contact);
			await this.AssertEvents("Added " + Contact, "Removed " + Contact);
			Assert.IsEmpty(this.client.Roster);
		}

		/// <summary>
		/// If the contact is already in the roster, its name and groups are updated. What else is known about it is kept.
		/// </summary>
		/// <param name="InformFirst">If the server informs the client before it responds.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_02_Add_Existing(bool InformFirst)
		{
			this.informFirst = InformFirst;
			this.subscription = "both";

			await this.Inform("<item jid='" + Contact + "' name='Contact' subscription='both'/>");
			await this.AssertEvents("Added " + Contact);
			await this.transport.Receive("<presence from='" + Contact + "/a'/>");

			Assert.IsTrue(await this.Add());
			await this.AssertEvents("Added " + Contact, "Updated " + Contact);
			this.AssertContact(SubscriptionState.Both, Contact + "/a");
		}

		/// <summary>
		/// If the server refuses the change, the roster is left as it is.
		/// </summary>
		/// <param name="Exists">If the contact is already in the roster.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_03_Add_Refused(bool Exists)
		{
			if (Exists)
				await this.Inform("<item jid='" + Contact + "' name='Contact' subscription='both'/>");

			this.refuse = true;

			Assert.IsFalse(await this.Add());
			Assert.HasCount(Exists ? 1 : 0, this.client.Roster);
			Assert.AreEqual(Exists ? "Contact" : null, this.client[Contact]?.Name);
		}

		/// <summary>
		/// Contacts can be changed by other clients of the account. An event is raised only if something has changed.
		/// </summary>
		/// <param name="Name">Name of the contact after the change.</param>
		/// <param name="Group">Group of the contact after the change.</param>
		/// <param name="Changed">If something has changed.</param>
		[TestMethod]
		[DataRow("Contact", "Contacts", false)]
		[DataRow("Friend", "Contacts", true)]
		[DataRow(Contact, "Contacts", true)]
		[DataRow("Contact", "Friends", true)]
		public async Task Test_04_Changed_By_Others(string Name, string Group, bool Changed)
		{
			await this.Inform(ItemXml("Contact", "Contacts"));
			await this.AssertEvents("Added " + Contact);

			await this.Inform(ItemXml(Name, Group));

			if (Changed)
				await this.AssertEvents("Added " + Contact, "Updated " + Contact);
			else
				await this.AssertNoMoreEvents("Added " + Contact);

			Assert.AreEqual(Name, this.client[Contact].Name);
			CollectionAssert.AreEqual(new string[] { Group }, this.client[Contact].Groups);
		}

		/// <summary>
		/// The client that asks for an update gets one event when it has been made, also if the contact already had the same name and group.
		/// </summary>
		/// <param name="Name">Name to give the contact.</param>
		/// <param name="Group">Group to give the contact.</param>
		/// <param name="Add">If the contact is added again, instead of updated.</param>
		[TestMethod]
		[DataRow("Contact", "Contacts", false)]
		[DataRow("Friend", "Contacts", false)]
		[DataRow(Contact, "Contacts", false)]
		[DataRow("Contact", "Friends", false)]
		[DataRow("Contact", "Contacts", true)]
		[DataRow("Friend", "Contacts", true)]
		[DataRow(Contact, "Contacts", true)]
		[DataRow("Contact", "Friends", true)]
		public async Task Test_05_Update(string Name, string Group, bool Add)
		{
			await this.Inform(ItemXml("Contact", "Contacts"));
			await this.AssertEvents("Added " + Contact);

			if (Add)
				await this.client.AddRosterItem(new RosterItem(Contact, Name, Group));
			else
			{
				await this.client.UpdateRosterItem(Contact, Name, Group);

				Assert.AreEqual(Name, this.client[Contact].Name, "Not updated at once.");
				CollectionAssert.AreEqual(new string[] { Group }, this.client[Contact].Groups, "Not updated at once.");
			}

			await this.AssertEvents("Added " + Contact, "Updated " + Contact);

			Assert.AreEqual(Name, this.client[Contact].Name);
			CollectionAssert.AreEqual(new string[] { Group }, this.client[Contact].Groups);

			await this.Inform(ItemXml(Name, Group));
			await this.AssertNoMoreEvents("Added " + Contact, "Updated " + Contact);
		}

		/// <summary>
		/// The client registers some changes of the subscriptions before the server informs it about them. An event is raised when it does.
		/// </summary>
		/// <param name="Type">Type of presence sent to or received from the contact.</param>
		/// <param name="Before">Subscriptions before the change.</param>
		/// <param name="After">Subscriptions after the change.</param>
		[TestMethod]
		[DataRow("subscribe", "subscription='none'", "subscription='none' ask='subscribe'")]
		[DataRow("subscribed", "subscription='to'", "subscription='both'")]
		[DataRow("unsubscribe", "subscription='both'", "subscription='from'")]
		[DataRow("available", "subscription='none' ask='subscribe'", "subscription='none'")]
		public async Task Test_06_Subscriptions(string Type, string Before, string After)
		{
			this.client.OnPresenceSubscribe += (_, e) => e.Accept();

			await this.Inform(ItemXml("Contact", "Contacts", Before));
			await this.AssertEvents("Added " + Contact);

			switch (Type)
			{
				case "subscribe":
					await this.client.RequestPresenceSubscription(Contact);
					break;

				case "subscribed":
					await this.transport.Receive("<presence type='subscribe' from='" + Contact + "'/>");
					await WaitFor(() => this.client[Contact].State == SubscriptionState.Both);
					break;

				case "unsubscribe":
					await this.client.RequestPresenceUnsubscription(Contact);
					break;

				default:
					await this.transport.Receive("<presence from='" + Contact + "/a'/>");
					break;
			}

			await this.Inform(ItemXml("Contact", "Contacts", After));
			await this.AssertEvents("Added " + Contact, "Updated " + Contact);

			await this.Inform(ItemXml("Contact", "Contacts", After));
			await this.AssertNoMoreEvents("Added " + Contact, "Updated " + Contact);
		}

		/// <summary>
		/// A contact does not need to belong to a group.
		/// </summary>
		/// <param name="Exists">If the contact is already in the roster.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_07_No_Groups(bool Exists)
		{
			if (Exists)
			{
				await this.Inform(ItemXml("Contact", "Contacts"));
				await this.AssertEvents("Added " + Contact);
				await this.client.UpdateRosterItem(Contact, "Friend", null);
				await this.AssertEvents("Added " + Contact, "Updated " + Contact);
			}
			else
			{
				await this.client.AddRosterItem(new RosterItem(Contact, "Friend", null));
				await this.AssertEvents("Added " + Contact);
			}

			Assert.AreEqual("Friend", this.client[Contact].Name);
			Assert.IsEmpty(this.client[Contact].Groups);
		}

		/// <summary>
		/// Items are equal if they describe the same contact in the same way.
		/// </summary>
		[TestMethod]
		[DataRow(Contact, "Contact", "Contacts", true)]
		[DataRow(Account, "Contact", "Contacts", false)]
		[DataRow(Contact, "Friend", "Contacts", false)]
		[DataRow(Contact, Contact, "Contacts", false)]
		[DataRow(Contact, null, "Contacts", false)]
		[DataRow(Contact, "Contact", "Friends", false)]
		[DataRow(Contact, "Contact", null, false)]
		public void Test_08_Equals(string BareJid, string Name, string Group, bool Expected)
		{
			RosterItem Item = new(Contact, "Contact", "Contacts");
			RosterItem Item2 = new(BareJid, Name, Group is null ? null : new string[] { Group });
			RosterItem Item3 = new(BareJid, Name, Group is null ? null : new string[] { Group });

			Assert.AreEqual(Expected, Item.Equals(Item2));
			Assert.AreEqual(Expected, Item2.Equals(Item));

			Assert.AreEqual(Item2, Item3);
			Assert.AreEqual(Item2.GetHashCode(), Item3.GetHashCode());
		}

		/// <summary>
		/// Adds the contact, and waits for the server to respond.
		/// </summary>
		/// <returns>If the server accepts the change.</returns>
		private async Task<bool> Add()
		{
			TaskCompletionSource<bool> Result = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.client.AddRosterItem(new RosterItem(Contact, "Friend", "Friends"), (_, e) =>
			{
				Result.TrySetResult(e.Ok);
				return Task.CompletedTask;
			}, null);

			return await Result.Task.WaitAsync(timeout);
		}

		/// <summary>
		/// Checks that the contact is the only one in the roster, after it has been added.
		/// </summary>
		/// <param name="State">Expected subscription state.</param>
		/// <param name="Resource">Address from which the contact is expected to be available, or empty if none.</param>
		private void AssertContact(SubscriptionState State, string Resource)
		{
			Assert.HasCount(1, this.client.Roster);
			Assert.IsNull(this.client[Account], "Registered under the address of the client.");

			RosterItem Item = this.client[Contact];

			Assert.AreEqual("Friend", Item.Name);
			CollectionAssert.AreEqual(new string[] { "Friends" }, Item.Groups);
			Assert.AreEqual(State, Item.State);
			Assert.AreEqual(Resource, Item.LastPresenceFullJid);
		}

		private async Task AssertEvents(params string[] Expected)
		{
			string[] Events = Array.Empty<string>();

			await WaitFor(() =>
			{
				lock (this.events)
				{
					Events = this.events.ToArray();
				}

				return Events.Length >= Expected.Length;
			});

			CollectionAssert.AreEqual(Expected, Events, "Events: " + string.Join(", ", Events));
		}

		/// <summary>
		/// Checks that no events are raised, apart from the ones that have already been.
		/// </summary>
		private async Task AssertNoMoreEvents(params string[] Expected)
		{
			await Task.Delay(100);		// Events are raised in separate tasks.
			await this.AssertEvents(Expected);
		}

		private static async Task WaitFor(Func<bool> Condition)
		{
			DateTime Timeout = DateTime.UtcNow.Add(timeout);

			while (!Condition() && DateTime.UtcNow < Timeout)
				await Task.Delay(10);
		}

		private Task Record(string Event)
		{
			lock (this.events)
			{
				this.events.Add(Event);
			}

			return Task.CompletedTask;
		}

		/// <summary>
		/// Responds to the requests of the client, as a server does.
		/// </summary>
		private Task<bool> Respond(object Sender, string Xml)
		{
			XmlElement Request = XML.ParseXml(Xml, true).DocumentElement;

			if (Request.GetAttribute("type") == "set")
			{
				string Id = Request.GetAttribute("id");
				XmlElement Item = Request["query"]["item"];

				if (!Item.HasAttribute("subscription"))		// Contains "remove", if the contact is to be removed.
					Item.SetAttribute("subscription", this.subscription);

				Task.Run(async () =>
				{
					if (this.refuse)
					{
						await this.transport.Receive("<iq type='error' id='" + Id + "'><error type='cancel'>" +
							"<not-allowed xmlns='urn:ietf:params:xml:ns:xmpp-stanzas'/></error></iq>");
					}
					else
					{
						if (this.informFirst)
							await this.Inform(Item.OuterXml);

						await this.transport.Receive("<iq type='result' id='" + Id + "'/>");

						if (!this.informFirst)
							await this.Inform(Item.OuterXml);
					}
				});
			}

			return Task.FromResult(true);
		}

		private static string ItemXml(string Name, string Group)
		{
			return ItemXml(Name, Group, "subscription='none'");
		}

		private static string ItemXml(string Name, string Group, string Subscription)
		{
			return "<item jid='" + Contact + "' name='" + Name + "' " + Subscription + "><group>" + Group + "</group></item>";
		}

		/// <summary>
		/// Informs the client about a change to the roster.
		/// </summary>
		/// <param name="Item">XML of the contact.</param>
		private Task<bool> Inform(string Item)
		{
			return this.transport.Receive("<iq type='set' id='change" + (++this.nrChanges) + "'><query xmlns='" + XmppClient.NamespaceRoster + "'>" +
				Item + "</query></iq>");
		}
	}
}
