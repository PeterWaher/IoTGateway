using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml;
using Waher.Client.WPF.Controls;
using Waher.Client.WPF.Controls.Chat;
using Waher.Client.WPF.Dialogs;
using Waher.Client.WPF.Dialogs.Muc;
using Waher.Content.Markdown;
using Waher.Networking.XMPP;
using Waher.Networking.XMPP.DataForms;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.MUC;
using Waher.Networking.XMPP.ServiceDiscovery;
using Waher.Runtime.Settings;

namespace Waher.Client.WPF.Model.Muc
{
	public class MucService : XmppComponent
	{
		private readonly Dictionary<string, RoomNode> roomByJid = [];
		private readonly MultiUserChatClient mucClient;
		private bool handlersAdded;

		public MucService(TreeNode Parent, string JID, string Name, string Node, Dictionary<string, bool> Features,
			MultiUserChatClient MucClient)
			: base(Parent, JID, Name, Node, Features)
		{
			this.mucClient = MucClient;

			this.children = new SortedDictionary<string, TreeNode>()
			{
				{ string.Empty, new Loading(this) }
			};

			this.mucClient.OccupantPresence += this.MucClient_OccupantPresence;
			this.mucClient.OccupantRequest += this.MucClient_OccupantRequest;
			this.mucClient.PrivateMessageReceived += this.MucClient_PrivateMessageReceived;
			this.mucClient.RegistrationRequest += this.MucClient_RegistrationRequest;
			this.mucClient.RoomDeclinedInvitationReceived += this.MucClient_RoomDeclinedInvitationReceived;
			this.mucClient.RoomDestroyed += this.MucClient_RoomDestroyed;
			this.mucClient.RoomInvitationReceived += this.MucClient_RoomInvitationReceived;
			this.mucClient.RoomMessage += this.MucClient_RoomMessage;
			this.mucClient.RoomOccupantMessage += this.MucClient_RoomOccupantMessage;
			this.mucClient.RoomPresence += this.MucClient_RoomPresence;
			this.mucClient.RoomSubject += this.MucClient_RoomSubject;
			this.handlersAdded = true;
		}

		public override bool RemoveChild(TreeNode Node)
		{
			if (Node is RoomNode RoomNode)
			{
				lock (this.roomByJid)
				{
					this.roomByJid.Remove(RoomNode.RoomId + "@" + RoomNode.Domain);
				}
			}

			return base.RemoveChild(Node);
		}

		public override void Removed(MainWindow Window)
		{
			this.UnregisterHandlers();
		}

		public override void Dispose()
		{
			this.UnregisterHandlers();
			base.Dispose();
		}

		private void UnregisterHandlers()
		{
			if (this.handlersAdded)
			{
				this.mucClient.OccupantPresence -= this.MucClient_OccupantPresence;
				this.mucClient.OccupantRequest -= this.MucClient_OccupantRequest;
				this.mucClient.PrivateMessageReceived -= this.MucClient_PrivateMessageReceived;
				this.mucClient.RegistrationRequest -= this.MucClient_RegistrationRequest;
				this.mucClient.RoomDeclinedInvitationReceived -= this.MucClient_RoomDeclinedInvitationReceived;
				this.mucClient.RoomDestroyed -= this.MucClient_RoomDestroyed;
				this.mucClient.RoomInvitationReceived -= this.MucClient_RoomInvitationReceived;
				this.mucClient.RoomMessage -= this.MucClient_RoomMessage;
				this.mucClient.RoomOccupantMessage -= this.MucClient_RoomOccupantMessage;
				this.mucClient.RoomPresence -= this.MucClient_RoomPresence;
				this.mucClient.RoomSubject -= this.MucClient_RoomSubject;
				this.handlersAdded = false;
			}
		}

		public MultiUserChatClient MucClient => this.mucClient;

		public override ImageSource ImageResource => XmppAccountNode.chatBubble;
		public override bool CanRecycle => true;

		public override async Task Recycle(MainWindow Window)
		{
			TreeNode[] Children = this.Children;

			if (Children is not null)
			{
				foreach (TreeNode Node in Children)
				{
					if (Node.CanRecycle)
						await Node.Recycle(Window);
				}
			}
		}

		/// <summary>
		/// Is called when the connection to the service has been lost, or has been re-established.
		/// </summary>
		/// <param name="Online">If the account is online.</param>
		internal void ConnectionChanged(bool Online)
		{
			RoomNode[] Rooms;

			lock (this.roomByJid)
			{
				Rooms = [.. this.roomByJid.Values];
			}

			foreach (RoomNode Room in Rooms)
				Room.ConnectionChanged(Online);
		}

		public override string ToolTip => "Multi-User Chat Service";

		private bool loadingChildren = false;

		protected override void LoadChildren()
		{
			if (!this.loadingChildren && !this.IsLoaded)
			{
				Mouse.OverrideCursor = Cursors.Wait;

				this.loadingChildren = true;
				this.ChildrenLoading();

				_ = this.LoadRooms();
			}

			base.LoadChildren();
		}

		private async Task LoadRooms()
		{
			try
			{
				ServiceItemsDiscoveryEventArgs e = await this.mucClient.Client.ServiceItemsDiscoveryAsync(this.mucClient.ComponentAddress);

				if (!e.Ok)
					throw new Exception(string.IsNullOrEmpty(e.ErrorText) ? "Unable to get rooms." : e.ErrorText);

				foreach (Item Item in e.Items)
				{
					string RoomId;
					string Domain;
					int i = Item.JID.IndexOf('@');

					if (i < 0)
					{
						RoomId = string.Empty;
						Domain = Item.JID;
					}
					else
					{
						RoomId = Item.JID[..i];
						Domain = Item.JID[(i + 1)..];
					}

					await this.GetRoomNode(RoomId, Domain, Item.Name);
				}

				RoomNode[] Rooms;

				lock (this.roomByJid)
				{
					Rooms = [.. this.roomByJid.Values];

					SortedDictionary<string, TreeNode> Children = [];

					foreach (RoomNode Room in Rooms)
						Children[Room.Key] = Room;

					this.children = Children;
				}

				this.OnUpdated();
				this.NodesAdded(Rooms, this);
			}
			catch (Exception ex)
			{
				this.ChildrenNotLoaded(ex.Message);
			}
			finally
			{
				this.loadingChildren = false;
				MainWindow.MouseDefault();
			}
		}

		public override bool CanAddChildren => true;

		public override void Add()
		{
			EnterRoomForm Dialog = new(this.mucClient.ComponentAddress)
			{
				Owner = MainWindow.currentInstance
			};

			bool? Result = Dialog.ShowDialog();

			if (Result.HasValue && Result.Value)
			{
				string RoomId = Dialog.RoomID.Text;
				string Domain = Dialog.Domain.Text;
				string NickName = Dialog.NickName.Text;
				string Password = Dialog.Password.Password;
				string Prefix = this.mucClient.Client.BareJID + "." + RoomId + "@" + Domain;
				DataForm Form = null;

				this.mucClient.EnterRoom(RoomId, Domain, NickName, Password, async (Sender, e) =>
				{
					if (e.Ok)
					{
						if (e.HasStatus(MucStatus.Created))
						{
							await this.mucClient.GetRoomConfiguration(RoomId, Domain, (sender2, e2) =>
							{
								if (e2.Ok)
								{
									Form = e2.Form;

									if (!string.IsNullOrEmpty(Password))
									{
										Field PasswordProtectionField = Form["muc#roomconfig_passwordprotectedroom"];
										PasswordProtectionField?.SetValue("true");

										Field PasswordField = Form["muc#roomconfig_roomsecret"];
										PasswordField?.SetValue(Password);
									}

									MainWindow.currentInstance!.ShowDataForm(e2.Form);
								}
								else
									MainWindow.ErrorBox(e2.ErrorText);

								return Task.CompletedTask;
							}, async (sender2, e2) =>
							{
								if (e2.Ok)
								{
									await RuntimeSettings.SetAsync(Prefix + ".Nick", NickName);
									await RuntimeSettings.SetAsync(Prefix + ".Pwd", Password);

									Field NameField = Form["muc#roomconfig_roomname"];
									string Name = NameField?.ValueString ?? RoomId;

									this.AddRoomNode(RoomId, Domain, NickName, Password, Name, true);
								}
							}, null);
						}
						else
						{
							await RuntimeSettings.SetAsync(Prefix + ".Nick", NickName);
							await RuntimeSettings.SetAsync(Prefix + ".Pwd", Password);

							this.AddRoomNode(RoomId, Domain, NickName, Password, string.Empty, true);

							await this.MucClient_OccupantPresence(this, e);
						}
					}
					else
						MainWindow.ErrorBox(string.IsNullOrEmpty(e.ErrorText) ? "Unable to add room." : e.ErrorText);
				}, null);
			}
		}

		private RoomNode AddRoomNode(string RoomId, string Domain, string NickName, string Password, string Name, bool Entered)
		{
			string Jid = RoomId + "@" + Domain;
			RoomNode Node;

			lock (this.roomByJid)
			{
				if (this.roomByJid.TryGetValue(Jid, out Node))
				{
					// The room keeps its state in the tree.

					if (Entered)
						Node.SetEntered(NickName, Password);

					return Node;
				}

				Node = new RoomNode(this, RoomId, Domain, NickName, Password, Name, Entered);
				this.roomByJid[Jid] = Node;

				if (!this.IsLoaded)
					return Node;

				this.AddChild(Node);
			}

			this.NodesAdded([Node], this);

			return Node;
		}

		private Task MucClient_RoomInvitationReceived(object Sender, RoomInvitationMessageEventArgs e)
		{
			return this.mucClient.GetRoomInformation(e.RoomId, e.Domain, (sender2, e2) =>
			{
				MainWindow.ShowModal(() =>
				{
					ShowInvitationForm(e, e2);
					return Task.CompletedTask;
				});

				return Task.CompletedTask;
			}, null);
		}

		private static void ShowInvitationForm(RoomInvitationMessageEventArgs e, RoomInformationEventArgs e2)
		{
			RoomInvitationReceivedForm Form = new()
			{
				Owner = MainWindow.currentInstance,
				InviteTo = XmppClient.GetBareJID(e.To),
				InviteFrom = XmppClient.GetBareJID(e.InviteFrom),
				InvitationReason = e.Reason,
				RoomName = e.RoomId,
				RoomJid = e.RoomId + "@" + e.Domain
			};

			if (e2.Ok)
			{
				foreach (Identity Id in e2.Identities)
				{
					if (Id.Category == "conference" && Id.Type == "text")
					{
						Form.RoomName = Id.Name;
						break;
					}
				}

				Form.MembersOnly = e2.MembersOnly;
				Form.Moderated = e2.Moderated;
				Form.NonAnonymous = e2.NonAnonymous;
				Form.Open = e2.Open;
				Form.PasswordProtected = e2.PasswordProtected;
				Form.Persistent = e2.Persistent;
				Form.Public = e2.Public;
				Form.SemiAnonymous = e2.SemiAnonymous;
				Form.Temporary = e2.Temporary;
				Form.Unmoderated = e2.Unmoderated;
				Form.Unsecured = e2.Unsecured;
			}

			bool? b = Form.ShowDialog();

			if (b.HasValue)
			{
				if (b.Value)
				{
					e.Accept(Form.NickName.Text, (sender2, e3) =>
					{
						if (!e3.Ok)
						{
							MainWindow.ShowModal(() =>
							{
								MessageBox.Show(MainWindow.currentInstance, 
									string.IsNullOrEmpty(e3.ErrorText) ? "Unable to process invitation." : e3.ErrorText,
									"Error", MessageBoxButton.OK, MessageBoxImage.Error);

								ShowInvitationForm(e, e2);

								return Task.CompletedTask;
							});
						}

						return Task.CompletedTask;
					}, null);
				}
				else
					e.Decline(Form.Reason.Text);
			}
		}

		private Task MucClient_RoomDeclinedInvitationReceived(object Sender, RoomDeclinedMessageEventArgs e)
		{
			StringBuilder sb = new();

			sb.Append("Your invitation sent to ");
			sb.Append(e.DeclinedFrom);
			sb.Append(" to join the room ");
			sb.Append(e.RoomId);
			sb.Append("@");
			sb.Append(e.Domain);
			sb.Append(" was declined.");

			if (!string.IsNullOrEmpty(e.Reason))
			{
				sb.Append(" Reason: ");
				sb.Append(e.Reason);
			}

			MainWindow.MessageBox(sb.ToString(), "Invitation declined", MessageBoxButton.OK, MessageBoxImage.Exclamation);

			return Task.CompletedTask;
		}

		private Task<RoomNode> GetRoomNode(string RoomId, string Domain)
		{
			return this.GetRoomNode(RoomId, Domain, string.Empty);
		}

		private async Task<RoomNode> GetRoomNode(string RoomId, string Domain, string Name)
		{
			RoomNode Result;
			string Jid = RoomId + "@" + Domain;

			lock (this.roomByJid)
			{
				if (this.roomByJid.TryGetValue(Jid, out Result))
					return Result;
			}

			string Prefix = this.mucClient.Client.BareJID + "." + Jid;
			string NickName = await RuntimeSettings.GetAsync(Prefix + ".Nick", string.Empty);
			string Password = await RuntimeSettings.GetAsync(Prefix + ".Pwd", string.Empty);

			return this.AddRoomNode(RoomId, Domain, NickName, Password, Name, false);
		}

		private async Task MucClient_RoomOccupantMessage(object Sender, RoomOccupantMessageEventArgs e)
		{
			RoomNode RoomNode = await this.GetRoomNode(e.RoomId, e.Domain);
			string NickName = XmppClient.GetResource(e.From);
			ChatItemType Type = ChatItemType.Received;

			if (!string.IsNullOrEmpty(NickName) && RoomNode.NickName == NickName)
			{
				bool HasDelay = false;

				foreach (XmlNode N in e.Message.ChildNodes)
				{
					if (N is XmlElement E && E.LocalName == "delay")
					{
						HasDelay = true;
						break;
					}
				}

				if (!HasDelay)
					return;

				Type = ChatItemType.Transmitted;
			}

			RoomNode.EnterIfNotAlready(true);

			MainWindow.ParseChatMessage(e, out string Message, out bool IsMarkdown, out DateTime Timestamp);

			MainWindow.UpdateGui(async () =>
			{
				await MainWindow.currentInstance!.MucGroupChatMessage(e.From, XmppClient.GetBareJID(e.To), Message, e.ThreadID,
					IsMarkdown, Timestamp, Type, RoomNode, RoomNode.Header);
			});
		}

		private async Task MucClient_RoomSubject(object Sender, RoomOccupantMessageEventArgs e)
		{
			RoomNode RoomNode = await this.GetRoomNode(e.RoomId, e.Domain);
			if (!RoomNode.Entered)
				return;

			MainWindow.UpdateGui(() =>
			{
				MainWindow.currentInstance!.MucChatSubject(e.From, XmppClient.GetBareJID(e.To), RoomNode, e.Subject);
				return Task.CompletedTask;
			});
		}

		private Task MucClient_RegistrationRequest(object Sender, MessageFormEventArgs e)
		{
			_ = MainWindow.ShowParameterDialog(e.Form);
			return Task.CompletedTask;
		}

		private Task MucClient_OccupantRequest(object Sender, MessageFormEventArgs e)
		{
			_ = MainWindow.ShowParameterDialog(e.Form);
			return Task.CompletedTask;
		}

		internal async Task MucClient_OccupantPresence(object Sender, UserPresenceEventArgs e)
		{
			RoomNode RoomNode = await this.GetRoomNode(e.RoomId, e.Domain);
			OccupantNode OccupantNode = RoomNode.GetOccupantNode(e.NickName, e.Affiliation, e.Role, e.FullJid);

			if (!OccupantNode.Availability.HasValue || e.Availability != OccupantNode.Availability.Value)
			{
				// Occupants are shown as offline when the connection is lost. Those with the same availability as before have not changed.

				bool Changed = !RoomNode.EnteringAgain || e.Availability != OccupantNode.ReceivedAvailability;

				OccupantNode.Availability = e.Availability;
				OccupantNode.OnUpdated();

				if (Changed)
				{
					switch (e.Availability)
					{
						case Availability.Online:
							ShowEvent(e, "Online.");
							break;

						case Availability.Offline:
							ShowEvent(e, "Offline.");
							break;

						case Availability.Away:
							ShowEvent(e, "Away.");
							break;

						case Availability.Chat:
							ShowEvent(e, "Ready to chat.");
							break;

						case Availability.DoNotDisturb:
							ShowEvent(e, "Busy.");
							break;

						case Availability.ExtendedAway:
							ShowEvent(e, "Away (extended).");
							break;
					}
				}
			}

			OccupantNode.ReceivedAvailability = e.Availability;

			await this.MucClient_RoomPresence(Sender, e);
		}

		/// <summary>
		/// Shows an event in the chat view of a room, if there is one. Tabs are only available on the GUI thread.
		/// </summary>
		/// <param name="e">Presence received from the room.</param>
		/// <param name="Message">Message to show.</param>
		private static void ShowEvent(UserPresenceEventArgs e, string Message)
		{
			MainWindow.UpdateGui(() =>
			{
				ChatView View = MainWindow.currentInstance!.FindRoomView(e.From, XmppClient.GetBareJID(e.To));
				View?.Event(Message, e.NickName, string.Empty);

				return Task.CompletedTask;
			});
		}

		private Task MucClient_RoomPresence(object _, UserPresenceEventArgs e)
		{
			if ((e.MucStatus?.Length ?? 0) > 0 || e.RoomDestroyed)
			{
				foreach (MucStatus Status in e.MucStatus ?? [])
				{
					switch (Status)
					{
						case MucStatus.AffiliationChanged:
							if (e.Affiliation.HasValue)
								ShowEvent(e, "New affiliation: " + e.Affiliation.ToString());
							break;

						case MucStatus.LoggingEnabled:
							ShowEvent(e, "This room logs messages.");
							break;

						case MucStatus.LoggingDisabled:
							ShowEvent(e, "This room does not log messages.");
							break;

						case MucStatus.NickModified:
							ShowEvent(e, "Nick-name changed.");
							break;

						case MucStatus.RoomNonAnonymous:
							ShowEvent(e, "This room is not anonymous.");
							break;

						case MucStatus.RoomSemiAnonymous:
							ShowEvent(e, "This room is semi-anonymous.");
							break;

						case MucStatus.RoomAnonymous:
							ShowEvent(e, "This room is anonymous.");
							break;

						case MucStatus.FullJidVisisble:
							ShowEvent(e, "All participants in this room have access to the full JID of each other.");
							break;

						case MucStatus.ShowsUnavailableMembers:
							ShowEvent(e, "This room displays unavailable members.");
							break;

						case MucStatus.DoesNotShowUnavailableMembers:
							ShowEvent(e, "This room hides unavailable members.");
							break;

						case MucStatus.NonPrivacyRelatedConfigurationChange:
							ShowEvent(e, "A configuration that does not affect privacy changed.");
							break;

						case MucStatus.OwnPresence:
							break;

						case MucStatus.Created:
							ShowEvent(e, "Room created.");
							break;

						case MucStatus.Banned:
							ShowEvent(e, "Banned from the room.");
							break;

						case MucStatus.NewRoomNickName:
							ShowEvent(e, "New room nick-name.");
							break;

						case MucStatus.Kicked:
							ShowEvent(e, "Temporarily kicked from the room.");
							break;

						case MucStatus.RemovedDueToAffiliationChange:
							ShowEvent(e, "Removed from the room due to an affiliation change.");
							break;

						case MucStatus.RemovedDueToNonMembership:
							ShowEvent(e, "Removed from the room, since no longer member.");
							break;

						case MucStatus.RemovedDueToSystemShutdown:
							ShowEvent(e, "Removed from the room due to system shutdown.");
							break;

						case MucStatus.RemovedDueToFailure:
							ShowEvent(e, "Removed from the room due to technical problems.");
							break;
					}
				}

				if (e.RoomDestroyed)
				{
					ShowEvent(e, "Room has been destroyed on the host.");

					RoomNode RoomNode;

					lock (this.roomByJid)
					{
						if (!this.roomByJid.TryGetValue(e.RoomId + "@" + e.Domain, out RoomNode))
							return Task.CompletedTask;
					}

					this.NodesRemoved([RoomNode], this);
				}
			}

			return Task.CompletedTask;
		}

		private async Task MucClient_RoomDestroyed(object Sender, UserPresenceEventArgs e)
		{
			await this.MucClient_RoomPresence(Sender, e);
		}

		private async Task MucClient_PrivateMessageReceived(object Sender, RoomOccupantMessageEventArgs e)
		{
			RoomNode RoomNode = await this.GetRoomNode(e.RoomId, e.Domain);
			OccupantNode Occupant = RoomNode.GetOccupantNode(e.NickName, null, null, null);

			MainWindow.ParseChatMessage(e, out string Message, out bool IsMarkdown, out DateTime Timestamp);

			MainWindow.UpdateGui(async () =>
			{
				await MainWindow.currentInstance!.MucPrivateChatMessage(e.From, XmppClient.GetBareJID(e.To), Message, e.ThreadID,
				IsMarkdown, Timestamp, Occupant, e.From);
			});
		}

		private async Task MucClient_RoomMessage(object Sender, RoomMessageEventArgs e)
		{
			await this.GetRoomNode(e.RoomId, e.Domain);
			MainWindow.ParseChatMessage(e, out string Message, out bool IsMarkdown, out DateTime Timestamp);

			MarkdownDocument Markdown = null;

			if (IsMarkdown)
				Markdown = await MarkdownDocument.CreateAsync(Message, ChatView.GetMarkdownSettings());

			MainWindow.UpdateGui(() =>
			{
				ChatView View = MainWindow.currentInstance!.FindRoomView(e.From, XmppClient.GetBareJID(e.To));

				if (IsMarkdown)
					View?.Event(Message, string.Empty, Markdown, Timestamp, e.ThreadID);
				else
					View?.Event(Message, string.Empty, e.ThreadID);

				return Task.CompletedTask;
			});
		}
	}
}
