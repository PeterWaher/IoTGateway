using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Images;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.PEP;
using Waher.Networking.XMPP.PEP.Events;
using Waher.Persistence;
using Waher.Persistence.Filters;
using Waher.Runtime.IO;
using Waher.Runtime.Settings;
using Waher.Security;

namespace Waher.Networking.XMPP.Avatar
{
	/// <summary>
	/// Provides help with managing avatars.
	/// </summary>
	public class AvatarClient : XmppExtension
	{
		private readonly Dictionary<string, Avatar> contactAvatars = new Dictionary<string, Avatar>(StringComparer.CurrentCultureIgnoreCase);
		private readonly Dictionary<string, string> requestingAvatar = new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase);
		private readonly SemaphoreSlim synchronization = new SemaphoreSlim(1, 1);
		private readonly object publishSynchObject = new object();
		private readonly PepClient pep;
		private readonly Task avatarLoaded;
		private IEndToEndEncryption e2e;
		private Avatar localAvatar = null;
		private Task avatarPublished = Task.CompletedTask;
		private string refusedHash = null;
		private Avatar defaultAvatar = null;
		private bool? includeAvatarInPresence = null;

		/// <summary>
		/// Provides help with managing avatars.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		public AvatarClient(XmppClient Client)
			: this(Client, null, null)
		{
		}

		/// <summary>
		/// Provides help with managing avatars.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2E">End-to-End encryption</param>
		public AvatarClient(XmppClient Client, IEndToEndEncryption E2E)
			: this(Client, null, E2E)
		{
		}

		/// <summary>
		/// Provides help with managing avatars.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="PepClient">Personal Eventing Protocol Client</param>
		public AvatarClient(XmppClient Client, PepClient PepClient)
			: this(Client, PepClient, null)
		{
		}

		/// <summary>
		/// Provides help with managing avatars.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="PepClient">Personal Eventing Protocol Client</param>
		/// <param name="E2E">End-to-End encryption</param>
		public AvatarClient(XmppClient Client, PepClient PepClient, IEndToEndEncryption E2E)
			: base(Client)
		{
			this.pep = PepClient;
			this.e2e = E2E;
			this.avatarLoaded = Task.Run(() => this.LoadAvatar());

			// XEP-0008: IQ-Based Avatars: http://xmpp.org/extensions/xep-0008.html
			Client.RegisterIqGetHandler("query", "jabber:iq:avatar", this.QueryAvatarHandler, false);

			Client.OnStateChanged += this.Client_OnStateChanged;
			Client.OnPresence += this.Client_OnPresence;
			Client.OnRosterItemRemoved += this.Client_OnRosterItemRemoved;
			Client.OnRosterItemAdded += this.Client_OnRosterItemAdded;
			Client.CustomPresenceXml += this.Client_CustomPresenceXml;

			if (!(this.pep is null))
				this.pep.OnUserAvatarMetaData += this.Pep_OnUserAvatarMetaData;

			byte[] Bin = Resources.LoadResource(typeof(AvatarClient).Namespace + ".Images.DefaultAvatar.png",
				typeof(AvatarClient).Assembly);

			this.defaultAvatar = new Avatar(Client.BareJID.ToLower(), ImageCodec.ContentTypePng, Bin, 64, 64);
		}

		/// <summary>
		/// Disposes of the extension.
		/// </summary>
		public override void Dispose()
		{
			this.client.UnregisterIqGetHandler("query", "jabber:iq:avatar", this.QueryAvatarHandler, false);

			this.client.OnStateChanged -= this.Client_OnStateChanged;
			this.client.OnPresence -= this.Client_OnPresence;
			this.client.OnRosterItemRemoved -= this.Client_OnRosterItemRemoved;
			this.client.OnRosterItemAdded -= this.Client_OnRosterItemAdded;
			this.client.CustomPresenceXml -= this.Client_CustomPresenceXml;

			if (!(this.pep is null))
				this.pep.OnUserAvatarMetaData -= this.Pep_OnUserAvatarMetaData;

			this.localAvatar = null;
			this.defaultAvatar = null;

			base.Dispose();
		}

		/// <summary>
		/// Implemented extensions.
		/// </summary>
		public override string[] Extensions => new string[] { "XEP-0008" };

		private async Task LoadAvatar()
		{
			if (!Database.HasProvider)
				return;

			try
			{
				bool Include = await RuntimeSettings.GetAsync("IncludeAvatarInPresence", true);

				if (!this.includeAvatarInPresence.HasValue)     // The property can have been set in the meantime.
					this.includeAvatarInPresence = Include;

				this.localAvatar = await Database.FindFirstDeleteRest<Avatar>(
					new FilterFieldEqualTo("BareJid", this.client.BareJID.ToLower()));
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// If the local avatar should be included in presence stanzas
		/// </summary>
		public bool IncludeAvatarInPresence
		{
			get => this.includeAvatarInPresence ?? true;

			set
			{
				if (this.includeAvatarInPresence != value)
				{
					this.includeAvatarInPresence = value;

					Task.Run(async () =>
					{
						try
						{
							await RuntimeSettings.SetAsync("IncludeAvatarInPresence", this.IncludeAvatarInPresence);
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
						}
					});
				}
			}
		}

		/// <summary>
		/// Updates the local avatar. It is published as a personal event, if there is a client for personal events. If the client is not connected, it
		/// is published when the client connects, if the avatar is included in presence stanzas.
		/// </summary>
		/// <param name="ContentType">Content-Type of the avatar image.</param>
		/// <param name="Binary">Binary encoding of the image.</param>
		/// <param name="Width">Width of avatar, in pixels. 0 = Not known.</param>
		/// <param name="Height">Height of avatar, in pixels. 0 = Not known.</param>
		/// <param name="StoreOnBroker">If the avatar should be stored on the broker. If false, an avatar stored earlier is removed.</param>
		public async Task UpdateLocalAvatarAsync(string ContentType, byte[] Binary, int Width, int Height, bool StoreOnBroker)
		{
			Avatar Avatar;

			await this.avatarLoaded;

			await this.synchronization.WaitAsync();
			try
			{
				Avatar = new Avatar(this.client.BareJID.ToLower(), ContentType,
					Binary is null ? string.Empty : Hashes.ComputeSHA1HashString(Binary), Binary, Width, Height)
				{
					ObjectId = this.localAvatar?.ObjectId,
					PublishedHash = this.localAvatar?.PublishedHash
				};

				await StoreAvatar(Avatar);

				this.localAvatar = Avatar;      // The previous avatar is still used, if the new one cannot be stored.
			}
			finally
			{
				this.synchronization.Release();
			}

			if (!(this.client is null) && this.client.State == XmppState.Connected)
			{
				await this.UpdateAvatarOnBroker(Avatar, StoreOnBroker);

				if (!(this.pep is null))
					this.StartPublishing(Avatar);
			}
		}

		/// <summary>
		/// Stores the local avatar on the broker, or removes it from the broker, without changing the avatar. Anyone can get an avatar stored on the
		/// broker, also when the client is not connected. Nothing is done, if the client is not connected.
		/// </summary>
		/// <param name="StoreOnBroker">If the avatar should be stored on the broker. If false, an avatar stored earlier is removed.</param>
		public async Task UpdateAvatarOnBrokerAsync(bool StoreOnBroker)
		{
			await this.avatarLoaded;

			if (!(this.client is null) && this.client.State == XmppState.Connected)
				await this.UpdateAvatarOnBroker(this.localAvatar, StoreOnBroker);
		}

		private Task UpdateAvatarOnBroker(Avatar Avatar, bool StoreOnBroker)
		{
			byte[] Binary = StoreOnBroker ? Avatar?.Binary : null;
			bool Store = !(Binary is null) && Binary.Length > 0;
			string BareJid = this.client.BareJID;
			StringBuilder Request = new StringBuilder();

			Request.Append("<query xmlns='storage:client:avatar'><data");

			if (Store)
			{
				Request.Append(" mimetype='");
				Request.Append(XML.Encode(Avatar.ContentType));
				Request.Append("'>");
				Request.Append(Convert.ToBase64String(Binary));
				Request.Append("</data></query>");
			}
			else
				Request.Append("/></query>");   // An empty element removes the avatar.

			return this.client.SendIqSet(BareJid, Request.ToString(), (Sender, e) =>
			{
				// Brokers that cannot store avatars have none to remove.

				if (Store && !e.Ok)
					Log.Warning("Avatar not stored on broker. " + e.ErrorText, BareJid);

				return Task.CompletedTask;
			}, null);
		}

		/// <summary>
		/// Stores changes made to an avatar. If its record has been deleted from the database, the avatar is stored again.
		/// </summary>
		/// <param name="Avatar">Avatar to store.</param>
		private static async Task StoreAvatar(Avatar Avatar)
		{
			if (!string.IsNullOrEmpty(Avatar.ObjectId))
			{
				try
				{
					await Database.Update(Avatar);
					return;
				}
				catch (KeyNotFoundException)
				{
					Avatar.ObjectId = null;
				}
			}

			await Database.Insert(Avatar);
		}

		/// <summary>
		/// If a Bare JID is the Bare JID of the local client.
		/// </summary>
		/// <param name="BareJid">Bare JID. If empty, the local client is meant.</param>
		/// <returns>If the Bare JID belongs to the local client.</returns>
		private bool IsLocal(string BareJid)
		{
			return string.IsNullOrEmpty(BareJid) || string.Compare(BareJid, this.client.BareJID, true) == 0;
		}

		private static bool SameHash(string Hash1, string Hash2)
		{
			return string.Equals(Hash1, Hash2, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Publishes the local avatar as a personal event. This is done in the background, since the client might be processing a stanza, in which
		/// case it cannot wait for responses from the server.
		/// </summary>
		/// <param name="Avatar">Avatar to publish. If null, the local avatar is published, unless it has been published already.</param>
		private void StartPublishing(Avatar Avatar)
		{
			lock (this.publishSynchObject)
			{
				Task Previous = this.avatarPublished;
				this.avatarPublished = Task.Run(() => this.PublishAvatar(Avatar, Previous));
			}
		}

		private async Task PublishAvatar(Avatar Avatar, Task Previous)
		{
			try
			{
				await Previous;     // The last avatar must be published last.

				if (Avatar is null)
				{
					await this.avatarLoaded;

					Avatar = this.localAvatar;

					if (Avatar is null || !this.IncludeAvatarInPresence || SameHash(Avatar.Hash, Avatar.PublishedHash) ||
						SameHash(Avatar.Hash, this.refusedHash))
					{
						return;
					}
				}

				List<UserAvatarImage> Images = new List<UserAvatarImage>();     // Empty, if the avatar is removed.

				if (!(Avatar.Binary is null))
				{
					Images.Add(new UserAvatarImage()
					{
						ContentType = Avatar.ContentType,
						Data = Avatar.Binary,
						Width = Avatar.Width,
						Height = Avatar.Height
					});
				}

				await this.pep.Publish(Images.ToArray());
				await this.SetPublishedHash(this.client.BareJID, Avatar.Hash);
			}
			catch (Exception ex)
			{
				// An avatar the server refuses is not published again every time the client connects.

				if (this.client.State == XmppState.Connected)
					this.refusedHash = Avatar?.Hash;

				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Registers what avatar the last personal event contains.
		/// </summary>
		/// <param name="BareJid">Bare JID of the client, or the contact, that published the avatar.</param>
		/// <param name="Hash">Hash of the avatar.</param>
		private async Task SetPublishedHash(string BareJid, string Hash)
		{
			await this.synchronization.WaitAsync();
			try
			{
				Avatar Avatar = await this.FindAvatarLocked(BareJid, null);

				if (!(Avatar is null) && !SameHash(Avatar.PublishedHash, Hash))
				{
					Avatar.PublishedHash = Hash;
					await StoreAvatar(Avatar);
				}
			}
			finally
			{
				this.synchronization.Release();
			}
		}

		/// <summary>
		/// Event raised when somebody wants to access the avatar of the local client.
		/// If the remote endpoint is not authoized, the corresponding stanza exception
		/// should be thrown.
		/// </summary>
		public event EventHandlerAsync<IqEventArgs> ValidateAccess = null;

		private async Task QueryAvatarHandler(object Sender, IqEventArgs e)
		{
			if (!await this.ValidateAccess.Raise(this, e, false))
				return;

			Avatar Avatar = this.localAvatar ?? this.defaultAvatar;

			StringBuilder Response = new StringBuilder();
			Response.Append("<query xmlns='jabber:iq:avatar'><data mimetype='");
			Response.Append(XML.Encode(Avatar.ContentType));
			Response.Append("'>");
			Response.Append(Convert.ToBase64String(Avatar.Binary));
			Response.Append("</data></query>");

			await e.IqResult(Response.ToString());
		}

		private async Task Client_OnStateChanged(object Sender, XmppState NewState)
		{
			if (NewState == XmppState.StreamOpened)
			{
				string BareJid = this.client.BareJID.ToLower();

				await this.synchronization.WaitAsync();
				try
				{
					Avatar Avatar = this.localAvatar;

					if (!(Avatar is null) && Avatar.BareJid != BareJid)
					{
						Avatar.BareJid = BareJid;
						Avatar.PublishedHash = null;    // Not published using the new address.

						await StoreAvatar(Avatar);
					}
				}
				finally
				{
					this.synchronization.Release();
				}
			}
			else if (NewState == XmppState.Connected && !(this.pep is null))
				this.StartPublishing(null);     // The avatar can have been changed when the client was not connected.
		}

		private enum AvatarType
		{
			/// <summary>
			/// No avatar
			/// </summary>
			None,

			/// <summary>
			/// IQ-based avatars (XEP-0008)
			/// </summary>
			Xep0008,

			/// <summary>
			/// vCard avatar (XEP-0153)
			/// </summary>
			Xep0153
		}

		private async Task Client_OnPresence(object Sender, PresenceEventArgs e)
		{
			// The server also sends the client its own presence. The local avatar must not be processed as the avatar of a contact.

			if (e.Type != PresenceType.Available || this.IsLocal(e.FromBareJID))
				return;

			AvatarType Type = GetAnnouncedAvatar(e, out string Hash, out bool InMuc);
			if (Type == AvatarType.None)
				return;

			string FullJID = e.From;
			string Jid = InMuc ? FullJID : e.FromBareJID;   // Occupants of a room share the Bare JID of the room.

			if (string.IsNullOrEmpty(Hash))
			{
				lock (this.contactAvatars)
				{
					this.contactAvatars.Remove(Jid);
				}

				return;
			}

			Avatar Avatar = await this.FindAvatar(Jid, Hash);

			if (SameHash(Avatar?.Hash, Hash))
			{
				this.CancelRequest(Jid);
				return;
			}

			if (!this.BeginRequest(Jid, Hash))
				return;

			try
			{
				switch (Type)
				{
					case AvatarType.Xep0008:
						if (this.e2e is null)
						{
							await this.client.SendIqGet(FullJID, "<query xmlns='jabber:iq:avatar'/>",
								this.AvatarResponse, new object[] { Jid, Hash });
						}
						else
						{
							await this.e2e.SendIqGet(this.client, E2ETransmission.NormalIfNotE2E,
								FullJID, "<query xmlns='jabber:iq:avatar'/>", this.AvatarResponse,
								new object[] { Jid, Hash });
						}
						break;

					case AvatarType.Xep0153:
						await this.client.SendIqGet(Jid, "<vCard xmlns='vcard-temp'/>",
							(Sender2, e2) =>
							{
								if (this.EndRequest(Jid, Hash))
									Task.Run(() => this.ParseVCard(e2, Hash, false, InMuc));

								return Task.CompletedTask;
							}, null);
						break;
				}
			}
			catch (Exception ex)
			{
				this.EndRequest(Jid, Hash);
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Gets the avatar announced in a presence stanza.
		/// </summary>
		/// <param name="e">Presence.</param>
		/// <param name="Hash">Hash of the avatar. Null or empty, if there is no avatar.</param>
		/// <param name="InMuc">If the presence comes from an occupant in a Multi-user chat room.</param>
		/// <returns>Type of avatar, or <see cref="AvatarType.None"/> if the stanza does not contain information about avatars.</returns>
		private static AvatarType GetAnnouncedAvatar(PresenceEventArgs e, out string Hash, out bool InMuc)
		{
			AvatarType Type = AvatarType.None;

			Hash = null;
			InMuc = false;

			foreach (XmlNode N in e.Presence.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				switch (E.LocalName)
				{
					case "x":
						switch (E.NamespaceURI)
						{
							case "jabber:x:avatar":
								Hash = E.InnerText.Trim();
								Type = AvatarType.Xep0008;
								break;

							case "vcard-temp:x:update":
								XmlElement E2 = E["photo"];
								if (!(E2 is null))
								{
									Hash = E2.InnerText.Trim();
									Type = AvatarType.Xep0153;
								}
								break;

							default:
								if (E.NamespaceURI.StartsWith("http://jabber.org/protocol/muc"))
									InMuc = true;
								break;
						}
						break;

					case "occupant-id":
						InMuc = true;
						break;
				}
			}

			return Type;
		}

		/// <summary>
		/// Checks if an avatar that was stored on the server earlier, as a personal event or in a vCard, has been replaced by another since. The
		/// connected clients of a contact then announce other avatars in their presence.
		/// </summary>
		/// <param name="BareJid">Bare JID of the contact, or the local client.</param>
		/// <param name="Hash">Hash of the avatar.</param>
		/// <returns>If the avatar has been replaced.</returns>
		private bool IsReplaced(string BareJid, string Hash)
		{
			if (this.IsLocal(BareJid))
				return !SameHash(this.localAvatar?.Hash, this.localAvatar?.PublishedHash);

			RosterItem Item = this.client.GetRosterItem(BareJid);
			bool Result = false;

			if (!(Item is null))
			{
				foreach (PresenceEventArgs Presence in Item.Resources)
				{
					GetAnnouncedAvatar(Presence, out string Announced, out bool _);

					if (SameHash(Announced, Hash))
						return false;

					if (!string.IsNullOrEmpty(Announced))
						Result = true;
				}
			}

			return Result;
		}

		/// <summary>
		/// Registers a request for an avatar. It replaces a request for another avatar of the same JID.
		/// </summary>
		/// <param name="Jid">JID of the contact.</param>
		/// <param name="Hash">Hash of the avatar.</param>
		/// <returns>If the avatar should be requested. If false, it has already been requested.</returns>
		private bool BeginRequest(string Jid, string Hash)
		{
			lock (this.requestingAvatar)
			{
				if (this.requestingAvatar.TryGetValue(Jid, out string Requested) && SameHash(Requested, Hash))
					return false;

				this.requestingAvatar[Jid] = Hash;
				return true;
			}
		}

		/// <summary>
		/// Unregisters a request for an avatar.
		/// </summary>
		/// <param name="Jid">JID of the contact.</param>
		/// <param name="Hash">Hash of the avatar.</param>
		/// <returns>If the avatar should be used. If false, the contact has announced another avatar since it was requested.</returns>
		private bool EndRequest(string Jid, string Hash)
		{
			lock (this.requestingAvatar)
			{
				if (!this.requestingAvatar.TryGetValue(Jid, out string Requested) || !SameHash(Requested, Hash))
					return false;

				this.requestingAvatar.Remove(Jid);
				return true;
			}
		}

		/// <summary>
		/// Makes the client ignore an avatar being requested.
		/// </summary>
		/// <param name="Jid">JID of the contact.</param>
		private void CancelRequest(string Jid)
		{
			lock (this.requestingAvatar)
			{
				this.requestingAvatar.Remove(Jid);
			}
		}

		private async Task AvatarResponse(object Sender, IqResultEventArgs e2)
		{
			object[] P = (object[])e2.State;
			string Jid = (string)P[0];
			string Hash = (string)P[1];

			if (e2.Ok)
				await this.ParseAvatar(Jid, Hash, e2.FirstElement);
			else
			{
				await this.Client.SendIqGet(Jid, "<query xmlns='storage:client:avatar'/>",
					(Sender3, e3) => this.ParseAvatar(Jid, Hash, e3.Ok ? e3.FirstElement : null), null);
			}
		}

		private async Task ParseAvatar(string Jid, string Hash, XmlElement E)
		{
			if (this.EndRequest(Jid, Hash) && !(E is null) && E.LocalName == "query" &&
				(E.NamespaceURI == "jabber:iq:avatar" || E.NamespaceURI == "storage:client:avatar"))
			{
				XmlElement E2;
				byte[] Bin = null;
				string ContentType = null;

				foreach (XmlNode N in E.ChildNodes)
				{
					E2 = N as XmlElement;
					if (E2 is null)
						continue;

					if (E2.LocalName == "data")
					{
						ContentType = XML.Attribute(E2, "mimetype");
						try
						{
							Bin = Convert.FromBase64String(E2.InnerText.Trim());
						}
						catch (Exception)
						{
							Bin = null;
							ContentType = null;
						}

						break;
					}
				}

				// The avatar stored on the broker can be an earlier one.

				if (E.NamespaceURI == "storage:client:avatar" && !(Bin is null) && !SameHash(Hashes.ComputeSHA1HashString(Bin), Hash))
					return;

				await this.AvatarReceived(Jid, Hash, ContentType, Bin, 0, 0, false, false);
			}
		}

		/// <summary>
		/// Stores an avatar that has been received, and reports it, if the picture is new. The same avatar can be received several times, for instance
		/// if a contact both announces it in its presence, and publishes it as a personal event.
		/// </summary>
		/// <param name="Jid">JID of the contact. Can also be the Bare JID of the local client, if the account is used by several programs.</param>
		/// <param name="Hash">Hash of the avatar, as announced.</param>
		/// <param name="ContentType">Content-Type of the avatar image.</param>
		/// <param name="Binary">Binary encoding of the image. If there is none, any previous avatar is still used.</param>
		/// <param name="Width">Width of avatar, in pixels. 0 = Not known.</param>
		/// <param name="Height">Height of avatar, in pixels. 0 = Not known.</param>
		/// <param name="Published">If the avatar was published as a personal event.</param>
		/// <param name="Stored">If the avatar was stored on the server earlier. If it has been replaced since, any previous avatar is still used.</param>
		private async Task AvatarReceived(string Jid, string Hash, string ContentType, byte[] Binary, int Width, int Height, bool Published, bool Stored)
		{
			if (Binary is null || Binary.Length == 0)
				return;

			bool Local = this.IsLocal(Jid);
			Avatar Previous;
			Avatar Avatar;

			if (Local)
			{
				await this.avatarLoaded;
				Jid = this.client.BareJID;
			}

			await this.synchronization.WaitAsync();
			try
			{
				bool Replaced = Stored && this.IsReplaced(Jid, Hash);

				Previous = await this.FindAvatarLocked(Jid, Replaced ? null : Hash);

				if (Replaced && !(Previous is null))
				{
					if (Published)
					{
						Previous.PublishedHash = Hash;
						await StoreAvatar(Previous);
					}

					return;
				}

				Avatar = new Avatar(Jid.ToLower(), ContentType, Hash, Binary, Width, Height)
				{
					ObjectId = Previous?.ObjectId,
					PublishedHash = Published ? Hash : Previous?.PublishedHash
				};

				await StoreAvatar(Avatar);

				if (Local)
					this.localAvatar = Avatar;
				else
				{
					lock (this.contactAvatars)
					{
						this.contactAvatars[Jid] = Avatar;
					}
				}
			}
			finally
			{
				this.synchronization.Release();
			}

			if (!(Previous is null))
			{
				if (AreEqual(Previous.Binary, Binary))
					return;

				await this.AvatarRemoved.Raise(this, new AvatarEventArgs(Jid, Previous));
			}

			await this.AvatarAdded.Raise(this, new AvatarEventArgs(Jid, Avatar));
			await this.AvatarUpdated.Raise(this, new AvatarEventArgs(Jid, Avatar));
		}

		private static bool AreEqual(byte[] Bin1, byte[] Bin2)
		{
			if (Bin1 is null || Bin2 is null)
				return Bin1 is null && Bin2 is null;

			int i, c = Bin1.Length;
			if (Bin2.Length != c)
				return false;

			for (i = 0; i < c; i++)
			{
				if (Bin1[i] != Bin2[i])
					return false;
			}

			return true;
		}

		/// <summary>
		/// Event raised when an avatar has been removed.
		/// </summary>
		public event EventHandlerAsync<AvatarEventArgs> AvatarRemoved = null;

		/// <summary>
		/// Event raised, when an avatar has been added.
		/// </summary>
		public event EventHandlerAsync<AvatarEventArgs> AvatarAdded = null;

		/// <summary>
		/// Event raised, when an avatar has been updated (added or removed).
		/// </summary>
		public event EventHandlerAsync<AvatarEventArgs> AvatarUpdated = null;

		/// <summary>
		/// Gets an avatar.
		/// </summary>
		/// <param name="BareJid">Bare JID of avatar. If empty, the local avatar is returned. If no avatar is found, the
		/// default avatar is returned.</param>
		/// <returns>Avatar</returns>
		public async Task<Avatar> GetAvatarAsync(string BareJid)
		{
			if (this.IsLocal(BareJid))
				return this.localAvatar ?? this.defaultAvatar;
			else
				return await this.FindAvatar(BareJid, null) ?? this.defaultAvatar;
		}

		/// <summary>
		/// Finds an avatar, in memory or in the database.
		/// </summary>
		/// <param name="Jid">JID of the contact, or the local client.</param>
		/// <param name="Hash">Hash of the current avatar, or null if not known.</param>
		/// <returns>Avatar, or null if there is none. It can be another avatar than the current, if that one has not been received.</returns>
		private async Task<Avatar> FindAvatar(string Jid, string Hash)
		{
			await this.synchronization.WaitAsync();
			try
			{
				return await this.FindAvatarLocked(Jid, Hash);
			}
			finally
			{
				this.synchronization.Release();
			}
		}

		private async Task<Avatar> FindAvatarLocked(string Jid, string Hash)
		{
			if (this.IsLocal(Jid))
				return this.localAvatar;

			Avatar Result;

			lock (this.contactAvatars)
			{
				if (this.contactAvatars.TryGetValue(Jid, out Result) && (Hash is null || SameHash(Result.Hash, Hash)))
					return Result;
			}

			Result = null;

			// Earlier versions could store several avatars for the same contact. All but one are deleted, when it is known which one is current.

			foreach (Avatar Avatar in await Database.Find<Avatar>(new FilterFieldEqualTo("BareJid", Jid.ToLower())))
			{
				if (Result is null)
					Result = Avatar;
				else if (!(Hash is null))
				{
					if (SameHash(Avatar.Hash, Hash))
					{
						await Database.Delete(Result);
						Result = Avatar;
					}
					else
						await Database.Delete(Avatar);
				}
			}

			if (!(Result is null))
			{
				lock (this.contactAvatars)
				{
					this.contactAvatars[Jid] = Result;
				}
			}

			return Result;
		}

		/// <summary>
		/// Local avatar. Update by calling <see cref="UpdateLocalAvatarAsync"/>
		/// </summary>
		public Avatar LocalAvatar
		{
			get => this.localAvatar ?? this.defaultAvatar;
		}

		/// <summary>
		/// Default avatar.
		/// </summary>
		public Avatar DefaultAvatar
		{
			get => this.defaultAvatar;
			set => this.defaultAvatar = value;
		}

		/// <summary>
		/// End-to-End encryption interface.
		/// </summary>
		public IEndToEndEncryption E2E
		{
			get => this.e2e;
			set => this.e2e = value;
		}

		private async Task Client_OnRosterItemRemoved(object _, RosterItem Item)
		{
			string BareJid = Item.BareJid;

			if (this.IsLocal(BareJid))
				return;

			this.CancelRequest(BareJid);

			await this.synchronization.WaitAsync();
			try
			{
				lock (this.contactAvatars)
				{
					this.contactAvatars.Remove(BareJid);
				}

				await Database.Delete<Avatar>(new FilterFieldEqualTo("BareJid", BareJid.ToLower()));
			}
			finally
			{
				this.synchronization.Release();
			}
		}

		/// <summary>
		/// Event raised when a vCard has been received. vCards can be requested to get access to embedded Avatars.
		/// </summary>
		public event EventHandlerAsync<IqResultEventArgs> VCardReceived = null;

		private async Task Client_OnRosterItemAdded(object _, RosterItem Item)
		{
			Avatar Avatar;

			lock (this.contactAvatars)
			{
				if (!this.contactAvatars.TryGetValue(Item.BareJid, out Avatar))
					Avatar = null;
			}

			if (!(Avatar is null) && string.IsNullOrEmpty(Avatar.ObjectId))
			{
				await Database.Insert(Avatar);

				await this.AvatarAdded.Raise(this, new AvatarEventArgs(Item.BareJid, Avatar));
			}
			else
			{
				await this.client.SendIqGet(Item.BareJid, "<vCard xmlns='vcard-temp'/>",
					(Sender2, e2) => Task.Run(() => this.ParseVCard(e2, false)), null);
			}
		}

		/// <summary>
		/// Parses a vCard for Avatar information.
		/// </summary>
		/// <param name="e">vCard response.</param>
		/// <param name="InMuc">If avatar relates to an occupant in a Multi-user chat room.</param>
		public Task ParseVCard(IqResultEventArgs e, bool InMuc)
		{
			return this.ParseVCard(e, null, false, InMuc);
		}

		private async Task ParseVCard(IqResultEventArgs e, string AnnouncedHash, bool RaiseEvent, bool InMuc)
		{
			XmlElement E;

			try
			{
				if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "vCard" && E.NamespaceURI == "vcard-temp")
				{
					foreach (XmlNode N in E.ChildNodes)
					{
						if (N.LocalName == "PHOTO")
						{
							string ContentType = null;
							byte[] Data = null;

							foreach (XmlNode N2 in N.ChildNodes)
							{
								switch (N2.LocalName.ToUpper())
								{
									case "TYPE":
										ContentType = N2.InnerText;
										break;

									case "BINVAL":
										Data = Convert.FromBase64String(N2.InnerText);
										break;
								}
							}

							if (!string.IsNullOrEmpty(ContentType) && !(Data is null))
							{
								string Jid = InMuc ? e.From : XmppClient.GetBareJID(e.From);
								string Hash = AnnouncedHash ?? Hashes.ComputeSHA1HashString(Data);

								if (this.IsLocal(Jid) && !(this.localAvatar is null))
									continue;   // The local avatar takes precedence over the avatar in the vCard.

								await this.AvatarReceived(Jid, Hash, ContentType, Data, 0, 0, false, AnnouncedHash is null);
							}
						}
					}

					if (RaiseEvent)
						await this.VCardReceived.Raise(this, e);
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Checks if an avatar exists.
		/// </summary>
		/// <param name="BareJid">Bare JID of contact.</param>
		/// <returns>If an avatar with that bare JID is found.</returns>
		public bool ContainsAvatar(string BareJid)
		{
			lock (this.contactAvatars)
			{
				return this.contactAvatars.ContainsKey(BareJid.ToLower());
			}
		}

		private Task Client_CustomPresenceXml(object Sender, CustomPresenceEventArgs e)
		{
			if (this.IncludeAvatarInPresence)
			{
				e.Stanza.Append("<x xmlns='jabber:x:avatar'><hash>");

				if (!(this.localAvatar is null))
					e.Stanza.Append(this.localAvatar.Hash);

				e.Stanza.Append("</hash></x>");
			}

			return Task.CompletedTask;
		}

		private async Task Pep_OnUserAvatarMetaData(object Sender, UserAvatarMetaDataEventArgs e)
		{
			UserAvatarReference Best = null;

			foreach (UserAvatarReference Ref in e.AvatarMetaData.References)
			{
				if (Best is null ||
					Best.Type != ImageCodec.ContentTypePng ||
					Ref.Bytes > Best.Bytes)
				{
					Best = Ref;
				}
			}

			if (string.IsNullOrEmpty(Best?.Id))
				return;

			string BareJid = e.FromBareJID;
			string Hash = Best.Id;

			if (this.IsLocal(BareJid) && string.Compare(e.ReplyTo, this.client.FullJID, true) == 0)
				return;     // Published by this client.

			Avatar Avatar = await this.FindAvatar(BareJid, null);

			// The server stores the last event, and sends it every time the client, or the contact, connects. It has only news the first time. The
			// avatar can have been changed since, without being published.

			if (SameHash(Avatar?.PublishedHash, Hash))
				return;

			if (SameHash(Avatar?.Hash, Hash))
			{
				await this.SetPublishedHash(BareJid, Hash);
				return;
			}

			await this.pep.GetUserAvatarData(BareJid, Best, async (sender2, e2) =>
			{
				if (e2.Ok && !(e2.AvatarImage is null))
				{
					await this.AvatarReceived(BareJid, Hash, e2.AvatarImage.ContentType, e2.AvatarImage.Data, e2.AvatarImage.Width,
						e2.AvatarImage.Height, true, e.Delay.HasValue);
				}
			}, null);
		}

	}
}
