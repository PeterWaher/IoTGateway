using System;
using System.Collections.Generic;
using System.Xml;
using Waher.Content.Xml;
using Waher.Networking.XMPP.Events;

namespace Waher.Networking.XMPP.MUC
{
	/// <summary>
	/// Keeps track of the real addresses of the occupants of a room, as the room has announced them since the client asked to enter it.
	/// 
	/// An occupant can state any address in what it sends to the room, and some rooms pass this on. A room can also be configured not to
	/// announce everything that happens in it. If there is any doubt about who has a nick-name, the address is considered unknown.
	/// </summary>
	internal class OccupantAddresses
	{
		private const string RoleModerator = "moderator";
		private const string RoleNone = "none";

		private readonly Dictionary<string, Occupant> occupants = new Dictionary<string, Occupant>();
		private readonly Dictionary<string, bool> announcedRoles = new Dictionary<string, bool>();
		private OccupantAddresses previous = null;
		private string ownNickName;
		private string ownRole = null;
		private int connectionNr = 0;
		private bool entered = false;
		private bool outdated = false;

		private class Occupant
		{
			public string BareJid;
			public string Role;
			public bool Own;
			public List<string> Jids = new List<string>();
		}

		/// <summary>
		/// Keeps track of the real addresses of the occupants of a room, as the room has announced them since the client asked to enter it.
		/// </summary>
		/// <param name="NickName">Nick-name the client wants to use in the room.</param>
		/// <param name="Current">What was known about the room until now, or null if nothing.</param>
		public OccupantAddresses(string NickName, OccupantAddresses Current)
		{
			this.ownNickName = NickName;

			if (!(Current is null))
				this.previous = Current.entered ? Current : Current.previous;
		}

		/// <summary>
		/// What was known before the client asked to enter the room again. It is kept until the client has entered it.
		/// </summary>
		public OccupantAddresses Previous => this.previous;

		/// <summary>
		/// If the client needs to enter the room again, to learn who the occupants are.
		/// </summary>
		public bool ReentryRequired => this.entered && this.outdated;

		/// <summary>
		/// Called when the client has entered the room. 
		/// </summary>
		public void Entered()
		{
			this.entered = true;
			this.previous = null;
		}

		/// <summary>
		/// Called when the room has informed its occupants that its configuration has changed. It might no longer announce who leaves the room,
		/// for instance.
		/// </summary>
		public void ConfigurationChanged()
		{
			this.Clear();
			this.outdated = true;
		}

		private void Clear()
		{
			this.occupants.Clear();
			this.announcedRoles.Clear();
		}

		/// <summary>
		/// Called when presence has been received from the room, or from an occupant of it.
		/// </summary>
		/// <param name="e">Presence received.</param>
		public void PresenceReceived(PresenceEventArgs e)
		{
			if (e.ConnectionNr != this.connectionNr)
			{
				// It is not known what happened in the room while the client was not connected.

				this.Clear();
				this.connectionNr = e.ConnectionNr;
			}

			string NickName = XmppClient.GetResource(e.From);

			if (string.IsNullOrEmpty(NickName))
			{
				if (IsConfigurationChange(e.Presence))
					this.ConfigurationChanged();

				return;
			}

			if (e.Type != PresenceType.Available && e.Type != PresenceType.Unavailable)
				return;

			List<string> Jids = new List<string>();
			string BareJid = string.Empty;
			string Role = string.Empty;
			int NrItems = 0;
			bool HasActor = false;
			bool Consistent = true;

			foreach (XmlElement Item in GetMucUserElements(e.Presence, "item"))
			{
				string ItemJid = XML.Attribute(Item, "jid");
				string ItemBareJid = XmppClient.GetBareJID(ItemJid);
				string ItemRole = XML.Attribute(Item, "role");
				bool ItemHasActor = !(Item["actor", MultiUserChatClient.NamespaceMucUser] is null);

				if (NrItems++ == 0)
				{
					BareJid = ItemBareJid;
					Role = ItemRole;
					HasActor = ItemHasActor;
				}
				else if (!AreEqual(ItemBareJid, BareJid) || ItemRole != Role || ItemHasActor != HasActor)
					Consistent = false;     // Someone else than the room states something.

				if (!string.IsNullOrEmpty(ItemBareJid))
					Jids.Add(ItemJid);
			}

			if (NrItems == 0 || !Consistent)
			{
				this.occupants.Remove(NickName);
				return;
			}

			bool Announced = !string.IsNullOrEmpty(BareJid);
			bool Known = this.occupants.TryGetValue(NickName, out Occupant Occupant);

			if (Announced && Contains(Jids, e.Client?.FullJID))
				this.ownNickName = NickName;

			bool Own = NickName == this.ownNickName;

			if (e.Type == PresenceType.Unavailable)
			{
				if (Known && Announced && AreEqual(Occupant.BareJid, BareJid))
				{
					// If one of several connections leaves the room, the nick-name still belongs to the same person.

					foreach (string Jid in Jids)
						Occupant.Jids.RemoveAll(o => AreEqual(o, Jid));

					if (Occupant.Jids.Count > 0)
					{
						if (Role != RoleNone)
							return;

						this.outdated = true;       // It is not clear if the other connections have left the room too.
					}
				}

				this.occupants.Remove(NickName);

				if (Own && !HasStatus(e.Presence, MucStatus.NewRoomNickName))
				{
					// The client has left the room, or has been removed from it. The room does not tell what happens in it after this.

					this.Clear();
					this.ownRole = null;
				}
			}
			else if (Role == RoleNone && !Announced && HasStatus(e.Presence, MucStatus.RemovedDueToFailure))
			{
				// Earlier versions of rooms announce lost occupants in this way. The occupant is not the one that has been lost, but one that has
				// sent something to it.
			}
			else
			{
				if (Announced)
				{
					if (!Known || !AreEqual(Occupant.BareJid, BareJid))
					{
						Occupant = new Occupant()
						{
							BareJid = BareJid
						};

						this.occupants[NickName] = Occupant;
						Known = true;
					}

					foreach (string Jid in Jids)
					{
						if (!Contains(Occupant.Jids, Jid))
							Occupant.Jids.Add(Jid);
					}
				}
				else if (!Own && (!Known || !HasActor || Role == RoleNone))
				{
					// Without an address, the nick-name can belong to someone else. If the addresses of others are known, the room should have stated
					// this one too.

					if (this.KnowsOthers)
						this.outdated = true;

					this.occupants.Remove(NickName);
					return;
				}

				if (Own)
				{
					// Rooms can show moderators more than others.

					if (Role == RoleModerator && !(this.ownRole is null) && this.ownRole != Role && !this.KnowsOthers)
						this.outdated = true;

					this.ownRole = Role;
				}
				else if (!HasActor)
					this.announcedRoles[Role] = true;
				else if (Known && !this.announcedRoles.ContainsKey(Role))
					this.outdated = true;

				if (Known)
				{
					Occupant.Role = Role;
					Occupant.Own = Own;
				}
			}
		}

		/// <summary>
		/// If the address of an occupant other than the client is known.
		/// </summary>
		private bool KnowsOthers
		{
			get
			{
				foreach (Occupant Occupant in this.occupants.Values)
				{
					if (!Occupant.Own)
						return true;
				}

				return false;
			}
		}

		/// <summary>
		/// Checks if a room informs its occupants that its configuration has changed.
		/// </summary>
		/// <param name="Stanza">Stanza from the room.</param>
		/// <returns>If the configuration of the room has changed.</returns>
		public static bool IsConfigurationChange(XmlElement Stanza)
		{
			return HasStatus(Stanza, MucStatus.NonPrivacyRelatedConfigurationChange, MucStatus.RoomNonAnonymous, MucStatus.RoomSemiAnonymous,
				MucStatus.RoomAnonymous);
		}

		private static bool HasStatus(XmlElement Stanza, params MucStatus[] Status)
		{
			foreach (XmlElement E in GetMucUserElements(Stanza, "status"))
			{
				if (Array.IndexOf(Status, (MucStatus)XML.Attribute(E, "code", 0)) >= 0)
					return true;
			}

			return false;
		}

		private static IEnumerable<XmlElement> GetMucUserElements(XmlElement Stanza, string LocalName)
		{
			foreach (XmlNode N in Stanza.ChildNodes)
			{
				if (N is XmlElement X && X.LocalName == "x" && X.NamespaceURI == MultiUserChatClient.NamespaceMucUser)
				{
					foreach (XmlNode N2 in X.ChildNodes)
					{
						if (N2 is XmlElement E && E.LocalName == LocalName && E.NamespaceURI == MultiUserChatClient.NamespaceMucUser)
							yield return E;
					}
				}
			}
		}

		private static bool Contains(List<string> Jids, string Jid)
		{
			return Jids.Exists(o => AreEqual(o, Jid));
		}

		private static bool AreEqual(string Jid1, string Jid2)
		{
			return string.Equals(Jid1, Jid2, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Gets the real address of an occupant.
		/// </summary>
		/// <param name="NickName">Nick-name of occupant.</param>
		/// <param name="ConnectionNr">Number of the connection used.</param>
		/// <param name="StatedAddresses">Addresses stated in a message from the occupant. They must belong to the account the room has announced.
		/// If so, they are used to find out which connection the occupant used.</param>
		/// <returns>Real address of occupant. The Bare JID is returned if the occupant has several connections, and it is not known which of them
		/// is used. The empty string is returned if the address is not known.</returns>
		public string GetRealJid(string NickName, int ConnectionNr, params string[] StatedAddresses)
		{
			if (ConnectionNr != this.connectionNr || !this.occupants.TryGetValue(NickName, out Occupant Occupant))
				return string.Empty;

			// A room can be configured to announce occupants with some roles only. If the role of an occupant changes to one that is not announced,
			// someone else can get the nick-name without the client being informed.

			if (!Occupant.Own && !this.announcedRoles.ContainsKey(Occupant.Role))
				return string.Empty;

			string Result = Occupant.Jids.Count == 1 ? Occupant.Jids[0] : Occupant.BareJid;

			foreach (string StatedAddress in StatedAddresses)
			{
				if (!AreEqual(XmppClient.GetBareJID(StatedAddress), Occupant.BareJid))
					return string.Empty;

				Result = StatedAddress;     // Rooms add the address last.
			}

			return Result;
		}
	}
}
