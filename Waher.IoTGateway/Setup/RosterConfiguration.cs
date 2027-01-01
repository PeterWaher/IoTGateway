using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Html;
using Waher.Content.Json;
using Waher.Content.Markdown;
using Waher.Content.Text;
using Waher.Events;
using Waher.Networking.HTTP;
using Waher.Networking.XMPP;
using Waher.Networking.XMPP.Events;
using Waher.Persistence;
using Waher.Persistence.Attributes;
using Waher.Runtime.IO;
using Waher.Runtime.Language;
using Waher.Runtime.Threading;
using Waher.Script;

namespace Waher.IoTGateway.Setup
{
	/// <summary>
	/// Allows the user to configure the XMPP Roster of the gateway.
	/// </summary>
	public class RosterConfiguration : SystemConfiguration
	{
		private static RosterConfiguration instance = null;

		private HttpResource connectToJID;
		private HttpResource removeContact;
		private HttpResource unsubscribeContact;
		private HttpResource subscribeToContact;
		private HttpResource renameContact;
		private HttpResource updateContactGroups;
		private HttpResource getGroups;
		private HttpResource acceptRequest;
		private HttpResource declineRequest;

		private readonly Dictionary<string, string> notifiedRequests = new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase);
		private PendingContact[] pendingContacts = null;
		private bool contactsOnHold = false;

		/// <summary>
		/// Allows the user to configure the XMPP Roster of the gateway.
		/// </summary>
		public RosterConfiguration()
			: base()
		{
		}

		/// <summary>
		/// Instance of configuration object.
		/// </summary>
		public static RosterConfiguration Instance => instance;

		/// <summary>
		/// Resource to be redirected to, to perform the configuration.
		/// </summary>
		public override string Resource => "/Settings/Roster.md";

		/// <summary>
		/// Priority of the setting. Configurations are sorted in ascending order.
		/// </summary>
		public override int Priority => 400;

		/// <summary>
		/// Contacts defined by environment variables, that have not been processed yet. Null, if there are none.
		/// </summary>
		[DefaultValueNull]
		public PendingContact[] PendingContacts
		{
			get => this.pendingContacts;
			set => this.pendingContacts = value;
		}

		/// <summary>
		/// Gets a title for the system configuration.
		/// </summary>
		/// <param name="Language">Current language.</param>
		/// <returns>Title string</returns>
		public override Task<string> Title(Language Language)
		{
			return Language.GetStringAsync(typeof(Gateway), 11, "Roster");
		}

		/// <summary>
		/// Is called during startup to configure the system.
		/// </summary>
		public override Task ConfigureSystem()
		{
			this.AddHandlers();

			if (Gateway.XmppClient.State == XmppState.Connected)
			{
				Task _ = Task.Run(() => this.ProcessPendingContacts());
			}

			return Task.CompletedTask;
		}

		private void AddHandlers()
		{
			if (!this.handlersAdded || Gateway.XmppClient != this.prevClient)
			{
				this.handlersAdded = true;
				this.prevClient = Gateway.XmppClient;

				Gateway.XmppClient.OnRosterItemAdded += this.XmppClient_OnRosterItemAdded;
				Gateway.XmppClient.OnRosterItemRemoved += this.XmppClient_OnRosterItemRemoved;
				Gateway.XmppClient.OnRosterItemUpdated += this.XmppClient_OnRosterItemUpdated;
				Gateway.XmppClient.OnPresence += this.XmppClient_OnPresence;
				Gateway.XmppClient.OnPresenceSubscribe += this.XmppClient_OnPresenceSubscribe;
				Gateway.XmppClient.OnStateChanged += this.XmppClient_OnStateChanged;
			}
		}

		private bool handlersAdded = false;
		private XmppClient prevClient = null;

		private async Task XmppClient_OnStateChanged(object _, XmppState NewState)
		{
			if (NewState == XmppState.Offline || NewState == XmppState.Error || NewState == XmppState.Connected)
			{
				string[] TabIDs = this.GetTabIDs();
				if (TabIDs.Length > 0 && !(Gateway.XmppClient is null))
				{
					string Json = JSON.Encode(new KeyValuePair<string, object>[]
					{
						new KeyValuePair<string, object>("html", await this.RosterItemsHtml(Gateway.XmppClient.Roster, Gateway.XmppClient.SubscriptionRequests))
					}, false);

					Task _2 = ClientEvents.PushEvent(TabIDs, "UpdateRoster", Json, true, "User");
				}

				if (NewState == XmppState.Connected)
					await this.ProcessPendingContacts();
			}
		}

		/// <summary>
		/// Processes contacts defined by environment variables. A contact is stored until the server has received everything that concerns it.
		/// </summary>
		private async Task ProcessPendingContacts()
		{
			if (this.pendingContacts is null || this.contactsOnHold)
				return;

			try
			{
				using Semaphore Semaphore = await Semaphores.BeginWrite("RosterConfiguration.PendingContacts");

				foreach (PendingContact Contact in this.pendingContacts ?? Array.Empty<PendingContact>())
				{
					XmppClient Client = Gateway.XmppClient;

					// If the connection has been lost, remaining contacts are processed when reconnected.

					if (this.contactsOnHold || Client is null || Client.State != XmppState.Connected)
						return;

					PresenceEventArgs Request = Contact.Accept ? Client.GetSubscriptionRequest(Contact.BareJid) : null;

					if (!Contact.Add && !Contact.Subscribe && Request is null)
						continue;	// Waiting for a request from the contact.

					if (!await ProcessPendingContact(Client, Contact, Request))
					{
						this.RetryPendingContacts();
						return;
					}

					Contact.Add = false;
					Contact.Subscribe = false;

					if (!(Request is null))
						Contact.Accept = false;

					await this.SavePendingContacts();
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				this.RetryPendingContacts();
			}
		}

		/// <summary>
		/// Processes a contact defined by environment variables.
		/// </summary>
		/// <param name="Client">XMPP client.</param>
		/// <param name="Contact">Contact to process.</param>
		/// <param name="Request">Presence subscription request from the contact to accept, or null if none.</param>
		/// <returns>If the server has received everything that was sent.</returns>
		private static async Task<bool> ProcessPendingContact(XmppClient Client, PendingContact Contact, PresenceEventArgs Request)
		{
			RosterItem Item = Client.GetRosterItem(Contact.BareJid);
			IqResultEventArgs e;

			if (Contact.Add)
			{
				string Name = string.IsNullOrEmpty(Contact.Name) ? Item?.Name ?? string.Empty : Contact.Name;

				if (Item is null || NeedsUpdate(Item, Name, Contact.Groups))
				{
					RosterItem NewItem = new RosterItem(Contact.BareJid, Name, Union(Item?.Groups, Contact.Groups));

					e = await WaitForAnswer((Callback) => Client.AddRosterItem(NewItem, Callback, null));

					if (!IsReceived(Client, e, Contact))
						return false;

					if (e.Ok)
						Log.Informational(Item is null ? "Contact added." : "Contact updated.", Contact.BareJid);
					else
					{
						Log.Error("Contact refused by the broker. Add the contact on the Roster page.", Contact.BareJid, string.Empty, "ConfigError",
							new KeyValuePair<string, object>("Error", e.ErrorText));
					}
				}
			}

			// Item.PendingSubscription does not tell if the server has received a request. It is set when the request is sent.

			bool Subscribe = Contact.Subscribe && Item?.State != SubscriptionState.To && Item?.State != SubscriptionState.Both;

			if (Subscribe)
			{
				await Client.RequestPresenceSubscription(Contact.BareJid);
				Log.Informational("Requesting presence subscription.", Contact.BareJid);
			}

			if (!(Request is null))
			{
				await Request.Accept();
				Log.Informational("Accepting presence subscription request.", Contact.BareJid);
			}

			if (!Subscribe && Request is null)
				return true;

			// Presence is not answered. If the server answers a request sent afterwards, it has also received the presence.

			e = await WaitForAnswer((Callback) => Client.SendPing(string.Empty, Callback, null));

			return IsReceived(Client, e, Contact);
		}

		private static async Task<IqResultEventArgs> WaitForAnswer(Func<EventHandlerAsync<IqResultEventArgs>, Task> SendRequest)
		{
			TaskCompletionSource<IqResultEventArgs> Result = new TaskCompletionSource<IqResultEventArgs>(TaskCreationOptions.RunContinuationsAsynchronously);

			await SendRequest((Sender, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;
			});

			return await Result.Task;
		}

		private static bool IsReceived(XmppClient Client, IqResultEventArgs e, PendingContact Contact)
		{
			// Requests without an answer fail when the client is disposed. They have not been refused by the server.

			if (e.Ok || (e.ErrorType != ErrorType.Wait && !Client.Disposed))
				return true;

			Log.Warning("Unable to process contact. A new attempt will be made in 15 minutes.", Contact.BareJid, string.Empty, "ConfigError",
				new KeyValuePair<string, object>("Error", e.ErrorText));

			return false;
		}

		private void RetryPendingContacts()
		{
			// On hold until then, to avoid repeated attempts, if it is a contact that causes the connection to be lost.

			this.contactsOnHold = true;

			Gateway.ScheduleEvent((P) =>
			{
				this.contactsOnHold = false;
				return this.ProcessPendingContacts();
			}, DateTime.Now.AddMinutes(15), null);
		}

		private Task SavePendingContacts()
		{
			PendingContact[] Left = Array.FindAll(this.pendingContacts, (Contact) => Contact.Add || Contact.Subscribe || Contact.Accept);

			this.pendingContacts = Left.Length == 0 ? null : Left;

			return Database.Update(this);
		}

		private async Task RemovePendingContact(string BareJid)
		{
			using Semaphore Semaphore = await Semaphores.BeginWrite("RosterConfiguration.PendingContacts");
			PendingContact Contact = this.GetPendingContact(BareJid);

			if (!(Contact is null))
			{
				Contact.Add = false;
				Contact.Subscribe = false;
				Contact.Accept = false;

				await this.SavePendingContacts();
			}
		}

		private PendingContact GetPendingContact(string BareJid)
		{
			return Array.Find(this.pendingContacts ?? Array.Empty<PendingContact>(),
				(Contact) => string.Compare(Contact.BareJid, BareJid, true) == 0);
		}

		private static bool NeedsUpdate(RosterItem Item, string Name, string[] Groups)
		{
			if (Item.Name != Name)
				return true;

			if (Groups is null)
				return false;

			Dictionary<string, bool> Found = new Dictionary<string, bool>();

			if (!(Item.Groups is null))
			{
				foreach (string Group in Item.Groups)
					Found[Group] = true;
			}

			if (!(Groups is null))
			{
				foreach (string Group in Groups)
				{
					if (!Found.ContainsKey(Group))
						return true;
				}
			}

			return false;
		}

		private static string[] Union(string[] A1, string[] A2)
		{
			SortedDictionary<string, bool> Entries = new SortedDictionary<string, bool>();

			if (!(A1 is null))
			{
				foreach (string s in A1)
					Entries[s] = true;
			}

			if (!(A2 is null))
			{
				foreach (string s in A2)
					Entries[s] = true;
			}

			string[] Result = new string[Entries.Count];
			Entries.Keys.CopyTo(Result, 0);

			return Result;
		}

		private async Task XmppClient_OnPresenceSubscribe(object Sender, PresenceEventArgs e)
		{
			if (string.Compare(e.FromBareJID, Gateway.XmppClient.BareJID, true) == 0)
				return;

			if (this.GetPendingContact(e.FromBareJID)?.Accept ?? false)
			{
				await this.ProcessPendingContacts();
				return;
			}

			if (!this.IsRepeated(e))
			{
				StringBuilder Markdown = new StringBuilder();

				Markdown.Append("Presence subscription request received from **");
				Markdown.Append(MarkdownDocument.Encode(e.FromBareJID));
				Markdown.Append("**. You can accept or decline the request from the roster configuration in the Administration portal.");

				await Gateway.SendNotification(Markdown.ToString());
			}

			string[] TabIDs = this.GetTabIDs();
			if (TabIDs.Length > 0)
			{
				string Json = JSON.Encode(new KeyValuePair<string, object>[]
				{
					new KeyValuePair<string, object>("bareJid", e.FromBareJID),
					new KeyValuePair<string, object>("html", await this.RosterItemsHtml(Array.Empty<RosterItem>(), new PresenceEventArgs[] { e }))
				}, false);

				Task _ = ClientEvents.PushEvent(TabIDs, "UpdateRosterItem", Json, true, "User");
			}
		}

		/// <summary>
		/// Checks if a notification has been sent about a request before. The broker sends a request again, each time the gateway connects, until the
		/// request has been answered.
		/// </summary>
		/// <param name="e">Presence subscription request.</param>
		/// <returns>If a notification has been sent.</returns>
		private bool IsRepeated(PresenceEventArgs e)
		{
			lock (this.notifiedRequests)
			{
				if (!(e.Presence["delay", XmppClient.NamespaceDelayedDelivery] is null) &&
					this.notifiedRequests.TryGetValue(e.FromBareJID, out string Id) && Id == e.Id)
				{
					return true;
				}

				this.notifiedRequests[e.FromBareJID] = e.Id;
				return false;
			}
		}

		private async Task XmppClient_OnPresence(object Sender, PresenceEventArgs e)
		{
			RosterItem Item = Gateway.XmppClient?.GetRosterItem(e.FromBareJID);
			if (!(Item is null))
				await this.XmppClient_OnRosterItemUpdated(Sender, Item);
		}

		private async Task XmppClient_OnRosterItemUpdated(object _, RosterItem Item)
		{
			string[] TabIDs = this.GetTabIDs();
			if (TabIDs.Length > 0)
			{
				string Json = JSON.Encode(new KeyValuePair<string, object>[]
				{
					new KeyValuePair<string, object>("bareJid", Item.BareJid),
					new KeyValuePair<string, object>("html", await this.RosterItemsHtml(new RosterItem[]{ Item }, Array.Empty<PresenceEventArgs>()))
				}, false);

				await ClientEvents.PushEvent(TabIDs, "UpdateRosterItem", Json, true, "User");
			}
		}

		private Task XmppClient_OnRosterItemRemoved(object _, RosterItem Item)
		{
			this.RosterItemRemoved(Item.BareJid);
			return Task.CompletedTask;
		}

		private void RosterItemRemoved(string BareJid)
		{
			string[] TabIDs = this.GetTabIDs();
			if (TabIDs.Length > 0)
			{
				string Json = JSON.Encode(new KeyValuePair<string, object>[]
				{
					new KeyValuePair<string, object>("bareJid", BareJid)
				}, false);

				Task _ = ClientEvents.PushEvent(TabIDs, "RemoveRosterItem", Json, true, "User");
			}
		}

		private Task XmppClient_OnRosterItemAdded(object Sender, RosterItem Item)
		{
			return this.XmppClient_OnRosterItemUpdated(Sender, Item);
		}

		private string[] GetTabIDs()
		{
			if (Gateway.Configuring)
				return ClientEvents.GetTabIDs();
			else
				return ClientEvents.GetTabIDsForLocation("/Settings/Roster.md");
		}

		private async Task<string> RosterItemsHtml(RosterItem[] Contacts, PresenceEventArgs[] SubscriptionRequests)
		{
			string FileName = Path.Combine(Gateway.RootFolder, "Settings", "RosterItems.md");
			string Markdown = await Files.ReadAllTextAsync(FileName);
			Variables v = HttpServer.CreateSessionVariables();
			v["Contacts"] = Contacts;
			v["Requests"] = SubscriptionRequests;

			MarkdownSettings Settings = new MarkdownSettings(Gateway.Emoji1_24x24, true, v);
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown, Settings, FileName, string.Empty, string.Empty);
			string Html = await Doc.GenerateHTML();

			Html = HtmlDocument.GetBody(Html);

			return Html;
		}

		/// <summary>
		/// Sets the static instance of the configuration.
		/// </summary>
		/// <param name="Configuration">Configuration object</param>
		public override void SetStaticInstance(ISystemConfiguration Configuration)
		{
			instance = Configuration as RosterConfiguration;
		}

		/// <summary>
		/// Minimum required privilege for a user to be allowed to change the configuration defined by the class.
		/// </summary>
		protected override string ConfigPrivilege => "Admin.Communication.Roster";

		/// <summary>
		/// Initializes the setup object.
		/// </summary>
		/// <param name="WebServer">Current Web Server object.</param>
		public override Task InitSetup(HttpServer WebServer)
		{
			HttpAuthenticationScheme Auth = Gateway.LoggedIn(new string[] { this.ConfigPrivilege });

			this.connectToJID = WebServer.Register("/Settings/ConnectToJID", null, this.ConnectToJID, true, false, true, Auth);
			this.removeContact = WebServer.Register("/Settings/RemoveContact", null, this.RemoveContact, true, false, true, Auth);
			this.unsubscribeContact = WebServer.Register("/Settings/UnsubscribeContact", null, this.UnsubscribeContact, true, false, true, Auth);
			this.subscribeToContact = WebServer.Register("/Settings/SubscribeToContact", null, this.SubscribeToContact, true, false, true, Auth);
			this.renameContact = WebServer.Register("/Settings/RenameContact", null, this.RenameContact, true, false, true, Auth);
			this.updateContactGroups = WebServer.Register("/Settings/UpdateContactGroups", null, this.UpdateContactGroups, true, false, true, Auth);
			this.getGroups = WebServer.Register("/Settings/GetGroups", null, this.GetGroups, true, false, true, Auth);
			this.acceptRequest = WebServer.Register("/Settings/AcceptRequest", null, this.AcceptRequest, true, false, true, Auth);
			this.declineRequest = WebServer.Register("/Settings/DeclineRequest", null, this.DeclineRequest, true, false, true, Auth);

			return base.InitSetup(WebServer);
		}

		/// <summary>
		/// Unregisters the setup object.
		/// </summary>
		/// <param name="WebServer">Current Web Server object.</param>
		public override Task UnregisterSetup(HttpServer WebServer)
		{
			WebServer.Unregister(this.connectToJID);
			WebServer.Unregister(this.removeContact);
			WebServer.Unregister(this.unsubscribeContact);
			WebServer.Unregister(this.subscribeToContact);
			WebServer.Unregister(this.renameContact);
			WebServer.Unregister(this.updateContactGroups);
			WebServer.Unregister(this.getGroups);
			WebServer.Unregister(this.acceptRequest);
			WebServer.Unregister(this.declineRequest);

			return base.UnregisterSetup(WebServer);
		}

		/// <summary>
		/// Waits for the user to provide configuration.
		/// </summary>
		/// <param name="WebServer">Current Web Server object.</param>
		/// <returns>If all system configuration objects must be reloaded from the database.</returns>
		public override async Task<bool> SetupConfiguration(HttpServer WebServer)
		{
			if (!this.Complete &&
				Gateway.XmppClient.State == XmppState.Offline &&
				!(Gateway.XmppClient is null))
			{
				await Gateway.XmppClient.Connect();
			}

			this.AddHandlers();

			return await base.SetupConfiguration(WebServer);
		}

		private async Task ConnectToJID(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string JID))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			Response.ContentType = PlainTextCodec.DefaultContentType;

			string JidToValidate = JID;
			if (!Gateway.HasDomain && JidToValidate.EndsWith("@"))
				JidToValidate += "example.org";

			if (!XmppClient.BareJidRegEx.IsMatch(JidToValidate))
				await Response.Write("0");
			else
			{
				RosterItem Item = Gateway.XmppClient.GetRosterItem(JID);
				if (Item is null)
				{
					await Gateway.XmppClient.RequestPresenceSubscription(JID, await this.NickName());
					Log.Informational("Requesting presence subscription.", JID);
					await Response.Write("1");
				}
				else if (Item.State != SubscriptionState.Both && Item.State != SubscriptionState.To)
				{
					await Gateway.XmppClient.RequestPresenceSubscription(JID, await this.NickName());
					Log.Informational("Requesting presence subscription.", JID);
					await Response.Write("2");
				}
				else
					await Response.Write("3");
			}
		}

		private async Task<string> NickName()
		{
			SuggestionEventArgs e = new SuggestionEventArgs(string.Empty);
			await OnGetNickNameSuggestions.Raise(this, e);

			string[] Suggestions = e.ToArray();
			string NickName = Suggestions.Length > 0 ? Suggestions[0] : (string)Gateway.Domain;

			return XmppClient.EmbedNickName(NickName);
		}

		private async Task RemoveContact(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string JID))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			Response.ContentType = PlainTextCodec.DefaultContentType;

			XmppClient Client = Gateway.XmppClient;
			RosterItem Contact = Client.GetRosterItem(JID);
			if (Contact is null)
				await Response.Write("0");
			else
			{
				await Client.RemoveRosterItem(Contact.BareJid);
				await this.RemovePendingContact(Contact.BareJid);
				Log.Informational("Contact removed.", Contact.BareJid);
				await Response.Write("1");
			}
		}

		private async Task UnsubscribeContact(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string JID))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			Response.ContentType = PlainTextCodec.DefaultContentType;

			XmppClient Client = Gateway.XmppClient;
			RosterItem Contact = Client.GetRosterItem(JID);
			if (Contact is null)
				await Response.Write("0");
			else
			{
				await Client.RequestPresenceUnsubscription(Contact.BareJid);
				Log.Informational("Unsubscribing from presence.", Contact.BareJid);
				await Response.Write("1");
			}
		}

		private async Task SubscribeToContact(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string JID))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			Response.ContentType = PlainTextCodec.DefaultContentType;

			XmppClient Client = Gateway.XmppClient;
			RosterItem Contact = Client.GetRosterItem(JID);
			if (Contact is null)
				await Response.Write("0");
			else
			{
				await Client.RequestPresenceSubscription(Contact.BareJid, await this.NickName());
				Log.Informational("Requesting presence subscription.", Contact.BareJid);
				await Response.Write("1");
			}
		}

		private async Task RenameContact(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string NewName))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			string JID = Request.Header["X-BareJID"];
			if (JID is null || string.IsNullOrEmpty(JID))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			Response.ContentType = PlainTextCodec.DefaultContentType;

			XmppClient Client = Gateway.XmppClient;
			RosterItem Contact = Client.GetRosterItem(JID);
			if (Contact is null)
				await Response.Write("0");
			else
			{
				await Client.UpdateRosterItem(Contact.BareJid, NewName, Contact.Groups);
				Log.Informational("Contact renamed.", Contact.BareJid, new KeyValuePair<string, object>("Name", NewName));
				await Response.Write("1");
			}
		}

		private async Task UpdateContactGroups(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string BareJid) || string.IsNullOrEmpty(BareJid))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			XmppClient Client = Gateway.XmppClient;
			RosterItem Contact = Client.GetRosterItem(BareJid);
			if (Contact is null)
			{
				await Response.SendResponse(new NotFoundException());
				return;
			}

			SortedDictionary<string, bool> Groups = new SortedDictionary<string, bool>(StringComparer.InvariantCultureIgnoreCase);
			string[] GroupsArray;
			int i = 0;
			string s;

			while (!string.IsNullOrEmpty(s = System.Web.HttpUtility.UrlDecode(Request.Header["X-Group-" + (++i).ToString()])))
				Groups[s] = true;

			if (Groups.Count > 0)
			{
				GroupsArray = new string[Groups.Count];
				Groups.Keys.CopyTo(GroupsArray, 0);
			}
			else
				GroupsArray = Array.Empty<string>();

			StringBuilder sb = new StringBuilder();
			bool First = true;

			if (!(Groups is null))
			{
				foreach (string Group in GroupsArray)
				{
					if (First)
						First = false;
					else
						sb.Append(", ");

					sb.Append(Group);
				}
			}

			await Client.UpdateRosterItem(Contact.BareJid, Contact.Name, GroupsArray);
			Log.Informational("Contact groups updated.", Contact.BareJid, new KeyValuePair<string, object>("Groups", sb.ToString()));

			Response.ContentType = PlainTextCodec.DefaultContentType;
			await Response.Write("1");
		}

		private async Task GetGroups(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();

			if (Content.HasError || !(Content.Decoded is string StartsWith) || string.IsNullOrEmpty(StartsWith))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			SuggestionEventArgs e = new SuggestionEventArgs(StartsWith.Trim());

			foreach (RosterItem Item in Gateway.XmppClient.Roster)
			{
				foreach (string Group in Item.Groups)
					e.AddSuggestion(Group);
			}

			await OnGetGroupSuggestions.Raise(this, e);

			StringBuilder sb = new StringBuilder();
			string[] Groups = e.ToArray();
			bool First = true;
			int Nr = 0;

			sb.Append("{\"groups\":[");

			foreach (string Group in Groups)
			{
				if (First)
					First = false;
				else
					sb.Append(',');

				sb.Append('"');
				sb.Append(CommonTypes.JsonStringEncode(Group));
				sb.Append('"');

				Nr++;
			}

			sb.Append("],\"count\":");
			sb.Append(Nr.ToString());
			sb.Append("}");

			Response.ContentType = JsonCodec.DefaultContentType;
			await Response.Write(sb.ToString());
		}

		/// <summary>
		/// Event raised when list of group suggestions is populated.
		/// </summary>
		public static event EventHandlerAsync<SuggestionEventArgs> OnGetGroupSuggestions = null;

		/// <summary>
		/// Event raised when list of nickname suggestions is populated.
		/// </summary>
		public static event EventHandlerAsync<SuggestionEventArgs> OnGetNickNameSuggestions = null;

		private async Task AcceptRequest(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string JID))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			Response.ContentType = PlainTextCodec.DefaultContentType;

			XmppClient Client = Gateway.XmppClient;

			PresenceEventArgs SubscriptionRequest = Client.GetSubscriptionRequest(JID);
			if (SubscriptionRequest is null)
				await Response.Write("0");
			else
			{
				await SubscriptionRequest.Accept();
				Log.Informational("Accepting presence subscription request.", SubscriptionRequest.FromBareJID);

				if (Gateway.XmppClient.LastSetPresenceAvailability != Availability.Offline)
				{
					await Gateway.XmppClient.SetPresence(
						Gateway.XmppClient.LastSetPresenceAvailability,
						Gateway.XmppClient.LastSetPresenceCustomStatus);
				}

				await Response.Write("1");
			}
		}

		private async Task DeclineRequest(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, this.ConfigPrivilege);

			if (!Request.HasData)
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string JID))
			{
				await Response.SendResponse(new BadRequestException());
				return;
			}

			Response.ContentType = PlainTextCodec.DefaultContentType;

			XmppClient Client = Gateway.XmppClient;

			PresenceEventArgs SubscriptionRequest = Client.GetSubscriptionRequest(JID);
			if (SubscriptionRequest is null)
				await Response.Write("0");
			else
			{
				await SubscriptionRequest.Decline();
				Log.Informational("Declining presence subscription request.", SubscriptionRequest.FromBareJID);

				this.RosterItemRemoved(JID);

				await Response.Write("1");
			}
		}

		/// <summary>
		/// Simplified configuration by configuring simple default values.
		/// </summary>
		/// <returns>If the configuration was changed, and can be considered completed.</returns>
		public override Task<bool> SimplifiedConfiguration()
		{
			return Task.FromResult(true);
		}

		/// <summary>
		/// Optional Comma-separated list of Bare JIDs to add to the roster.
		/// </summary>
		public const string GATEWAY_ROSTER_ADD = nameof(GATEWAY_ROSTER_ADD);

		/// <summary>
		/// Optional Comma-separated list of Bare JIDs to send presence subscription requests to.
		/// </summary>
		public const string GATEWAY_ROSTER_SUBSCRIBE = nameof(GATEWAY_ROSTER_SUBSCRIBE);

		/// <summary>
		/// Optional Comma-separated list of Bare JIDs to accept presence subscription requests from.
		/// </summary>
		public const string GATEWAY_ROSTER_ACCEPT = nameof(GATEWAY_ROSTER_ACCEPT);

		/// <summary>
		/// Optional Comma-separated list of groups to define.
		/// </summary>
		public const string GATEWAY_ROSTER_GROUPS = nameof(GATEWAY_ROSTER_GROUPS);

		/// <summary>
		/// Optional Comma-separated list of Bare JIDs in the roster to add to the group `[group]`.
		/// </summary>
		public const string GATEWAY_ROSTER_GRP_ = nameof(GATEWAY_ROSTER_GRP_);

		/// <summary>
		/// Optional human-readable name of a JID in the roster.
		/// </summary>
		public const string GATEWAY_ROSTER_NAME_ = nameof(GATEWAY_ROSTER_NAME_);

		/// <summary>
		/// Environment configuration by configuring values available in environment variables.
		/// </summary>
		/// <returns>If the configuration was changed, and can be considered completed.</returns>
		public override Task<bool> EnvironmentConfiguration()
		{
			Dictionary<string, PendingContact> Contacts = new Dictionary<string, PendingContact>(StringComparer.InvariantCultureIgnoreCase);

			if (!this.ReadContacts(GATEWAY_ROSTER_ADD, false, Contacts, (Contact) => Contact.Add = true) ||
				!this.ReadContacts(GATEWAY_ROSTER_SUBSCRIBE, false, Contacts, (Contact) => Contact.Subscribe = true) ||
				!this.ReadContacts(GATEWAY_ROSTER_ACCEPT, false, Contacts, (Contact) => Contact.Accept = true))
			{
				return Task.FromResult(false);
			}

			if (this.TryGetEnvironmentVariable(GATEWAY_ROSTER_GROUPS, false, out string Groups))
			{
				foreach (string Group in Groups.Split(','))
				{
					if (!this.ReadContacts(GATEWAY_ROSTER_GRP_ + Group, true, Contacts, (Contact) =>
					{
						Contact.Add = true;
						Contact.Groups = Union(Contact.Groups, new string[] { Group });
					}))
					{
						return Task.FromResult(false);
					}
				}
			}

			// There is no connection to the broker yet. The contacts are processed when the gateway has connected to it.

			if (Contacts.Count == 0)
				this.pendingContacts = null;
			else
			{
				this.pendingContacts = new PendingContact[Contacts.Count];
				Contacts.Values.CopyTo(this.pendingContacts, 0);
			}

			return Task.FromResult(true);
		}

		/// <summary>
		/// Reads the contacts listed in an environment variable. Errors are logged.
		/// </summary>
		/// <param name="VariableName">Name of environment variable.</param>
		/// <param name="Required">If variable is required.</param>
		/// <param name="Contacts">Contacts found, by Bare JID.</param>
		/// <param name="Callback">Method to call for each contact in the list.</param>
		/// <returns>If the variable is valid.</returns>
		private bool ReadContacts(string VariableName, bool Required, Dictionary<string, PendingContact> Contacts, Action<PendingContact> Callback)
		{
			if (!this.TryGetEnvironmentVariable(VariableName, Required, out string Value))
				return !Required;

			foreach (string BareJid in Value.Split(','))
			{
				if (!XmppClient.BareJidRegEx.IsMatch(BareJid))
				{
					this.LogEnvironmentError("Not a valid Bare JID.", VariableName, BareJid);
					return false;
				}

				if (!Contacts.TryGetValue(BareJid, out PendingContact Contact))
				{
					Contact = new PendingContact()
					{
						BareJid = BareJid,
						Add = this.TryGetEnvironmentVariable(GATEWAY_ROSTER_NAME_ + BareJid, false, out string Name),
						Name = Name
					};

					Contacts[BareJid] = Contact;
				}

				Callback(Contact);
			}

			return true;
		}
	}
}
