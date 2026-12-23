using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Xml;
using Waher.Client.WPF.Dialogs;
using Waher.Client.WPF.Dialogs.Muc;
using Waher.Content.Markdown;
using Waher.Events;
using Waher.Networking.XMPP;
using Waher.Networking.XMPP.DataForms;
using Waher.Networking.XMPP.MUC;
using Waher.Networking.XMPP.ServiceDiscovery;
using Waher.Runtime.Settings;
using Waher.Things.DisplayableParameters;

namespace Waher.Client.WPF.Model.Muc
{
	/// <summary>
	/// Represents a room hosted by a Multi-User Chat service.
	/// </summary>
	public class RoomNode : TreeNode
	{
		private readonly Dictionary<string, OccupantNode> occupantByNick = [];
		private readonly string roomId;
		private readonly string domain;
		private readonly string name;
		private string nickName;
		private string password;
		private bool entered;
		private bool recycled = false;
		private bool enteringAgain = false;
		private DateTime enteredAgain = DateTime.MinValue;
		private Task<bool> entering = null;

		public RoomNode(TreeNode Parent, string RoomId, string Domain, string NickName, string Password, string Name, bool Entered)
			: base(Parent)
		{
			this.roomId = RoomId;
			this.domain = Domain;
			this.name = Name;
			this.nickName = NickName;
			this.password = Password;
			this.entered = Entered;

			this.children = new SortedDictionary<string, TreeNode>()
			{
				{ string.Empty, new Loading(this) }
			};

			this.SetParameters();
		}

		public override string Header
		{
			get
			{
				if (!string.IsNullOrEmpty(this.name))
					return this.name;

				if (this.domain == (this.Parent as MucService)?.JID)
					return this.roomId;
				else
					return this.Jid;
			}
		}

		public override string Key => this.Jid;
		public string RoomId => this.roomId;
		public string Domain => this.domain;
		public string NickName => this.nickName;
		public string Password => this.password;
		public string Jid => this.roomId + "@" + this.domain;
		public bool Entered => this.entered;
		public bool Entering => !(this.entering?.IsCompleted ?? true);
		
		public int NrOccupants
		{
			get
			{
				lock (this.occupantByNick)
				{
					return this.occupantByNick.Count;
				}
			}
		}

		public override void OnUpdated()
		{
			this.SetParameters();
			base.OnUpdated();
		}

		private void SetParameters()
		{
			List<Parameter> Parameters =
			[
				new StringParameter("RoomID", "Room ID", this.roomId),
				new StringParameter("Domain", "Domain", this.domain)
			];

			if (!string.IsNullOrEmpty(this.name))
				Parameters.Add(new StringParameter("Name", "Name", this.name));

			if (!string.IsNullOrEmpty(this.nickName))
				Parameters.Add(new StringParameter("NickName", "Nick-Name", this.nickName));

			this.parameters = new DisplayableParameters([.. Parameters]);
		}

		public override string ToolTip => this.name;
		public override bool CanRecycle => true;

		public override Task Recycle(MainWindow Window)
		{
			this.recycled |= this.entered;
			this.entered = false;

			return Task.CompletedTask;
		}

		public override string TypeName => "Multi-User Chat Room";

		public override ImageSource ImageResource
		{
			get
			{
				if (this.domain == (this.Parent as MucService)?.JID)
				{
					if (this.IsExpanded)
						return XmppAccountNode.folderYellowOpen;
					else
						return XmppAccountNode.folderYellowClosed;
				}
				else
				{
					if (this.IsExpanded)
						return XmppAccountNode.folderBlueOpen;
					else
						return XmppAccountNode.folderBlueClosed;
				}
			}
		}

		public override void Write(XmlWriter Output)
		{
			// Don't output.
		}

		public MucService Service
		{
			get
			{
				TreeNode Loop = this.Parent;

				while (Loop is not null)
				{
					if (Loop is MucService MucService)
						return MucService;

					Loop = Loop.Parent;
				}

				return null;
			}
		}

		private bool loadingChildren = false;

		public MultiUserChatClient MucClient
		{
			get
			{
				return this.Service?.MucClient;
			}
		}

		public override bool CanAddChildren => true;
		public override bool CanEdit => true;
		public override bool CanDelete => true;
		public override bool CustomDeleteQuestion => true;

		protected override void LoadChildren()
		{
			if (!this.loadingChildren && !this.IsLoaded)
			{
				Mouse.OverrideCursor = Cursors.Wait;

				this.loadingChildren = true;
				this.ChildrenLoading();

				_ = this.LoadOccupants();
			}

			base.LoadChildren();
		}

		private async Task LoadOccupants()
		{
			try
			{
				if (!await this.AssertEntered(true))
					throw new Exception("The room has not been entered.");

				Mouse.OverrideCursor = Cursors.Wait;

				TaskCompletionSource<OccupantListEventArgs> Response = new();

				await this.MucClient.GetOccupants(this.roomId, this.domain, null, null, (Sender, e) =>
				{
					Response.TrySetResult(e);
					return Task.CompletedTask;
				}, null);

				OccupantListEventArgs e2 = await Response.Task;

				// Normal occupants may not be allowed to get the list of occupants. Those present are known anyway, since the
				// presence of each one of them is received when the room is entered.

				if (e2.Ok)
				{
					foreach (MucOccupant Occupant in e2.Occupants)
					{
						if (!string.IsNullOrEmpty(Occupant.NickName))
							this.GetOccupantNode(Occupant.NickName, Occupant.Affiliation, Occupant.Role, Occupant.Jid);
					}
				}
				else if (this.NrOccupants == 0)
					throw new Exception(string.IsNullOrEmpty(e2.ErrorText) ? "Unable to get occupants." : e2.ErrorText);

				OccupantNode[] Occupants;

				lock (this.occupantByNick)
				{
					Occupants = [.. this.occupantByNick.Values];

					SortedDictionary<string, TreeNode> Children = [];

					foreach (OccupantNode Occupant in Occupants)
						Children[Occupant.Key] = Occupant;

					this.children = Children;
				}

				this.OnUpdated();
				this.Service?.NodesAdded(Occupants, this);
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

		protected override void UnloadChildren()
		{
			base.UnloadChildren();

			if (this.IsLoaded)
			{
				TreeNode[] Children = this.Children;

				this.children = new SortedDictionary<string, TreeNode>()
				{
					{ string.Empty, new Loading(this) }
				};

				if (Children is not null)
				{
					// Occupants are only removed from the tree. The room still keeps track of who is present, since their presence
					// is not received again when the room is expanded the next time.

					this.Service?.NodesRemoved(Children, this);

					lock (this.occupantByNick)
					{
						foreach (TreeNode Child in Children)
						{
							if (Child is OccupantNode Occupant && Occupant.Availability == Availability.Offline)
								this.occupantByNick.Remove(Occupant.NickName);
						}
					}
				}

				this.OnUpdated();
			}
		}

		/// <summary>
		/// Is called when the connection to the service has been lost, or has been re-established. The room has to be entered again
		/// when there is a new connection, or no more messages or presence will be received.
		/// </summary>
		/// <param name="Online">If the account is online.</param>
		internal void ConnectionChanged(bool Online)
		{
			if (!this.entered && !this.recycled)
				return;

			if (Online)
				_ = this.EnterAgain();
			else
			{
				OccupantNode[] Occupants;

				lock (this.occupantByNick)
				{
					Occupants = [.. this.occupantByNick.Values];
				}

				foreach (OccupantNode Occupant in Occupants)
				{
					Occupant.Availability = Availability.Offline;
					Occupant.OnUpdated();
				}
			}
		}

		private async Task EnterAgain()
		{
			this.enteringAgain = true;
			try
			{
				UserPresenceEventArgs e = await this.MucClient.EnterRoomAsync(this.roomId, this.domain, this.nickName, this.password);

				if (e.Ok)
					await this.Service.MucClient_OccupantPresence(this, e);

				this.entered = e.Ok;    // If not ok, the user is asked how to enter the room, the next time it is selected.
			}
			catch (Exception ex)
			{
				this.entered = false;
				Log.Exception(ex);
			}
			finally
			{
				this.recycled = false;
				this.enteredAgain = DateTime.Now;
				this.enteringAgain = false;
			}
		}

		/// <summary>
		/// If the room is being entered again, or has recently been entered again, after the connection to the service was lost. Presence
		/// from the occupants is processed in parallel, and may be processed after the room has been entered.
		/// </summary>
		internal bool EnteringAgain => this.enteringAgain || DateTime.Now.Subtract(this.enteredAgain).TotalSeconds < 10;

		/// <summary>
		/// Is called when the room has been entered from the service node.
		/// </summary>
		/// <param name="NickName">Nick-name used in the room.</param>
		/// <param name="Password">Password used to enter the room.</param>
		internal void SetEntered(string NickName, string Password)
		{
			this.nickName = NickName;
			this.password = Password;
			this.entered = true;

			this.OnUpdated();
		}

		internal void EnterIfNotAlready(bool ForwardPresence)
		{
			if (!this.entered)
			{
				MainWindow.UpdateGui(() =>
				{
					_ = this.TryEnter(ForwardPresence);
					return Task.CompletedTask;
				});
			}
		}

		private async Task TryEnter(bool ForwardPresence)
		{
			try
			{
				await this.AssertEntered(ForwardPresence);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Makes sure the room has been entered. Has to be called from the GUI thread.
		/// </summary>
		/// <param name="ForwardPresence">If the presence received when entering the room should be forwarded to the service node.</param>
		/// <returns>If the room has been entered.</returns>
		private Task<bool> AssertEntered(bool ForwardPresence)
		{
			if (this.entered)
				return Task.FromResult(true);

			if (!this.Entering)
				this.entering = this.Enter(ForwardPresence);

			return this.entering;
		}

		private async Task<bool> Enter(bool ForwardPresence)
		{
			try
			{
				UserPresenceEventArgs e = null;

				Mouse.OverrideCursor = Cursors.Wait;

				if (string.IsNullOrEmpty(this.nickName))
				{
					ServiceDiscoveryEventArgs e2 = await this.MucClient.GetMyNickNameAsync(this.roomId, this.domain);

					if (e2.Ok)
					{
						foreach (Identity Id in e2.Identities)
						{
							if (Id.Category == "conference" && Id.Type == "text")
							{
								this.nickName = Id.Name;
								this.OnUpdated();
								break;
							}
						}
					}
				}

				string NickName = this.nickName;
				string Password = this.password;

				if (!string.IsNullOrEmpty(NickName))
					e = await this.MucClient.EnterRoomAsync(this.roomId, this.domain, NickName, Password);

				while (!(e?.Ok ?? false))
				{
					TaskCompletionSource<bool> InputReceived = new();

					MainWindow.MouseDefault();
					MainWindow.ShowModal(() =>
					{
						try
						{
							// A dialog can only be shown once. A new dialog is shown each time the user has to try again.

							EnterRoomForm Form = new(this.roomId, this.domain)
							{
								Owner = MainWindow.currentInstance
							};

							Form.NickName.Text = NickName;
							Form.Password.Password = Password;

							bool? Result = Form.ShowDialog();

							NickName = Form.NickName.Text;
							Password = Form.Password.Password;

							InputReceived.TrySetResult(Result.HasValue && Result.Value);
						}
						catch (Exception ex)
						{
							InputReceived.TrySetException(ex);
						}

						return Task.CompletedTask;
					});

					if (!await InputReceived.Task)
						return false;

					Mouse.OverrideCursor = Cursors.Wait;

					e = await this.MucClient.EnterRoomAsync(this.roomId, this.domain, NickName, Password);
					if (!e.Ok)
						MainWindow.ErrorBox(string.IsNullOrEmpty(e.ErrorText) ? "Unable to enter room." : e.ErrorText);
				}

				string Prefix = this.MucClient.Client.BareJID + "." + this.roomId + "@" + this.domain;

				if (this.nickName != NickName)
				{
					this.nickName = NickName;
					await RuntimeSettings.SetAsync(Prefix + ".Nick", this.nickName);
					this.OnUpdated();
				}

				if (this.password != Password)
				{
					this.password = Password;
					await RuntimeSettings.SetAsync(Prefix + ".Pwd", this.password);
				}

				if (ForwardPresence)
					await this.Service.MucClient_OccupantPresence(this, e);

				this.entered = true;

				return true;
			}
			finally
			{
				MainWindow.MouseDefault();
			}
		}

		public override async void Edit()
		{
			try
			{
				if (!await this.AssertEntered(true))
					return;

				await this.MucClient.GetRoomConfiguration(this.roomId, this.domain, (Sender, e) =>
				{
					if (e.Ok)
						MainWindow.currentInstance!.ShowDataForm(e.Form);
					else
						MainWindow.ErrorBox(string.IsNullOrEmpty(e.ErrorText) ? "Unable to get room configuration." : e.ErrorText);

					return Task.CompletedTask;
				}, (Sender, e) =>
				{
					if (e.Ok)
						this.OnUpdated();

					return Task.CompletedTask;
				}, null);
			}
			catch (Exception ex)
			{
				MainWindow.ErrorBox(ex.Message);
			}
		}

		public override async Task Delete(TreeNode Parent, 
			EventHandler<SelectableItemEventArgs> OnDeleted)
		{
			DestroyRoomForm Form = new(this.Header)
			{
				Owner = MainWindow.currentInstance
			};

			bool? Result = Form.ShowDialog();
			if (!Result.HasValue || !Result.Value)
				return;

			await this.MucClient.DestroyRoom(this.roomId, this.domain, Form.Reason.Text, Form.AlternativeRoomJid.Text, (Sender, e) =>
			{
				if (e.Ok)
					base.Delete(Parent, OnDeleted);
				else
					MainWindow.ErrorBox(string.IsNullOrEmpty(e.ErrorText) ? "Unable to destroy room." : e.ErrorText);

				return Task.CompletedTask;
			}, null);
		}

		public override void SelectionChanged()
		{
			this.EnterIfNotAlready(true);

			base.SelectionChanged();
		}

		public override async void Add()
		{
			try
			{
				SendRoomInvitationForm Form = new()
				{
					Owner = MainWindow.currentInstance
				};

				bool? Result = Form.ShowDialog();
				if (!Result.HasValue || !Result.Value)
					return;

				string BareJid = Form.BareJid.Text.Trim();
				string Reason = Form.Reason.Text.Trim();
				bool InvitationSent = false;

				Networking.XMPP.RosterItem Item = this.MucClient.Client[BareJid];
				if (Item is not null && Item.HasLastPresence && Item.LastPresence.IsOnline)
				{
					ServiceDiscoveryEventArgs e = await this.MucClient.Client.ServiceDiscoveryAsync(Item.LastPresenceFullJid);

					if (e.HasFeature(MultiUserChatClient.NamespaceJabberConference))
					{
						await this.MucClient.InviteDirect(this.roomId, this.domain, BareJid, Reason, string.Empty, this.password);
						MainWindow.ShowStatus("Direct Invitation sent.");
						InvitationSent = true;
					}
				}

				if (!InvitationSent)
				{
					await this.MucClient.Invite(this.roomId, this.domain, Form.BareJid.Text, Form.Reason.Text);
					MainWindow.ShowStatus("Invitation sent.");
				}
			}
			catch (Exception ex)
			{
				MainWindow.ErrorBox(ex.Message);
			}
		}

		public override bool CanChat => true;

		public override async Task SendChatMessage(string Message, string ThreadId, MarkdownDocument Markdown)
		{
			if (Markdown is null)
				await this.MucClient.SendGroupChatMessage(this.roomId, this.domain, Message, string.Empty, ThreadId);
			else
			{
				await this.MucClient.SendCustomGroupChatMessage(this.roomId, this.domain, await XmppContact.MultiFormatMessage(Message, Markdown),
					string.Empty, ThreadId);
			}
		}

		public override bool RemoveChild(TreeNode Node)
		{
			if (!base.RemoveChild(Node))
				return false;

			if (Node is OccupantNode OccupantNode)
			{
				lock (this.occupantByNick)
				{
					this.occupantByNick.Remove(OccupantNode.NickName);
				}
			}

			return true;
		}

		private OccupantNode AddOccupantNode(string RoomId, string Domain, string NickName, Affiliation? Affiliation, Role? Role, string Jid)
		{
			OccupantNode Node = new(this, RoomId, Domain, NickName, Affiliation, Role, Jid);

			lock (this.occupantByNick)
			{
				this.occupantByNick[NickName] = Node;

				if (!this.IsLoaded)
					return Node;

				this.AddChild(Node);
			}

			this.Service?.NodesAdded([Node], this);

			return Node;
		}

		public OccupantNode GetOccupantNode(string NickName, Affiliation? Affiliation, Role? Role, string Jid)
		{
			OccupantNode Result;

			lock (this.occupantByNick)
			{
				if (!this.occupantByNick.TryGetValue(NickName, out Result))
					Result = null;
			}

			if (Result is not null)
			{
				bool Changed = false;

				if (Affiliation.HasValue && Affiliation != Result.Affiliation)
				{
					Result.Affiliation = Affiliation;
					Changed = true;
				}

				if (Role.HasValue && Role != Result.Role)
				{
					Result.Role = Role;
					Changed = true;
				}

				if (!string.IsNullOrEmpty(Jid) && Jid != Result.Jid)
				{
					Result.Jid = Jid;
					Changed = true;
				}

				if (Changed)
					Result.OnUpdated();

				return Result;
			}

			Result = this.AddOccupantNode(this.roomId, this.domain, NickName, Affiliation, Role, Jid);

			return Result;
		}

		public override void AddContexMenuItems(ref string CurrentGroup, ContextMenu Menu)
		{
			base.AddContexMenuItems(ref CurrentGroup, Menu);

			MenuItem Item;
			MenuItem Item2;

			GroupSeparator(ref CurrentGroup, "MUC", Menu);

			Menu.Items.Add(Item = new MenuItem()
			{
				Header = "_Register with room...",
				IsEnabled = true,
			});

			Item.Click += this.RegisterWithRoom_Click;

			Menu.Items.Add(Item = new MenuItem()
			{
				Header = "Request _voice...",
				IsEnabled = true,
			});

			Item.Click += this.RequestPrivileges_Click;

			Menu.Items.Add(Item = new MenuItem()
			{
				Header = "Change _Subject...",
				IsEnabled = true,
			});

			Item.Click += this.ChangeSubject_Click;

			Menu.Items.Add(Item = new MenuItem()
			{
				Header = "Occupant Lists",
				IsEnabled = true,
			});

			Item.Items.Add(Item2 = new MenuItem()
			{
				Header = "Owners...",
				IsEnabled = true,
			});

			Item2.Click += this.GetOwnersList_Click;

			Item.Items.Add(Item2 = new MenuItem()
			{
				Header = "Administrators...",
				IsEnabled = true,
			});

			Item2.Click += this.GetAdministratorsList_Click;

			Item.Items.Add(Item2 = new MenuItem()
			{
				Header = "Moderators...",
				IsEnabled = true,
			});

			Item2.Click += this.GetModeratorsList_Click;

			Item.Items.Add(Item2 = new MenuItem()
			{
				Header = "Members...",
				IsEnabled = true,
			});

			Item2.Click += this.GetMembersList_Click;

			Item.Items.Add(Item2 = new MenuItem()
			{
				Header = "Participants...",
				IsEnabled = true,
			});

			Item2.Click += this.GetParticipantsList_Click;

			Item.Items.Add(Item2 = new MenuItem()
			{
				Header = "Visitors...",
				IsEnabled = true,
			});

			Item2.Click += this.GetVisitorsList_Click;

			Item.Items.Add(Item2 = new MenuItem()
			{
				Header = "Outcasts...",
				IsEnabled = true,
			});

			Item2.Click += this.GetOutcastsList_Click;
		}

		private void RegisterWithRoom_Click(object Sender, RoutedEventArgs e)
		{
			Mouse.OverrideCursor = Cursors.Wait;

			this.MucClient.GetRoomRegistrationForm(this.roomId, this.domain, (sender2, e2) =>
			{
				MainWindow.MouseDefault();

				if (e2.Ok)
				{
					if (e2.AlreadyRegistered)
					{
						if (this.nickName != e2.UserName)
						{
							string Prefix = this.MucClient.Client.BareJID + "." + this.roomId + "@" + this.domain;

							this.nickName = e2.UserName;
							RuntimeSettings.Set(Prefix + ".Nick", this.nickName);
							this.OnUpdated();

							this.EnterIfNotAlready(true);
						}

						MainWindow.MessageBox("You are already registered in the room with nick-name '" + e2.UserName + "'.",
							"Information", MessageBoxButton.OK, MessageBoxImage.Information);
					}
					else
						_ = MainWindow.ShowParameterDialog(e2.Form);
				}
				else
					MainWindow.ErrorBox(string.IsNullOrEmpty(e2.ErrorText) ? "Unable to get room registration form." : e2.ErrorText);
		
				return Task.CompletedTask;
			}, null);
		}

		private async void RequestPrivileges_Click(object Sender, RoutedEventArgs e)
		{
			try
			{
				await this.MucClient.RequestVoice(this.roomId, this.domain);
				MainWindow.SuccessBox("Voice privileges requested.");
			}
			catch (Exception ex)
			{
				MainWindow.ErrorBox(ex.Message);
			}
		}

		private void ChangeSubject_Click(object Sender, RoutedEventArgs e)
		{
			ChangeSubjectForm Form = new()
			{
				Owner = MainWindow.currentInstance
			};

			bool? b = Form.ShowDialog();

			if (b.HasValue && b.Value)
				this.MucClient.ChangeRoomSubject(this.roomId, this.domain, Form.Subject.Text);
		}

		public override void ViewClosed()
		{
			this.MucClient.LeaveRoom(this.roomId, this.domain, this.nickName, null, null);
			this.entered = false;
		}

		private void GetAdministratorsList_Click(object Sender, RoutedEventArgs e)
		{
			this.MucClient.GetAdminList(this.roomId, this.domain, this.OccupantListCallback, "Administrators");
		}

		private void GetOwnersList_Click(object Sender, RoutedEventArgs e)
		{
			this.MucClient.GetOwnerList(this.roomId, this.domain, this.OccupantListCallback, "Owners");
		}

		private void GetModeratorsList_Click(object Sender, RoutedEventArgs e)
		{
			this.MucClient.GetModeratorList(this.roomId, this.domain, this.OccupantListCallback, "Moderators");
		}

		private void GetMembersList_Click(object Sender, RoutedEventArgs e)
		{
			this.MucClient.GetMemberList(this.roomId, this.domain, this.OccupantListCallback, "Members");
		}

		private void GetParticipantsList_Click(object Sender, RoutedEventArgs e)
		{
			this.MucClient.GetVoiceList(this.roomId, this.domain, this.OccupantListCallback, "Participants");
		}

		private void GetVisitorsList_Click(object Sender, RoutedEventArgs e)
		{
			this.MucClient.GetOccupants(this.roomId, this.domain, null, Role.Visitor, this.OccupantListCallback, "Visitors");
		}

		private void GetOutcastsList_Click(object Sender, RoutedEventArgs e)
		{
			this.MucClient.GetBannedOccupants(this.roomId, this.domain, this.OccupantListCallback, "Outcasts");
		}

		private Task OccupantListCallback(object Sender, OccupantListEventArgs e)
		{
			if (e.Ok)
			{
				MainWindow.ShowModal(() =>
				{
					OccupantListForm Form = new((string)e.State, e.Occupants)
					{
						Owner = MainWindow.currentInstance
					};

					bool? b = Form.ShowDialog();
					if (b.HasValue && b.Value)
					{
						this.MucClient.ConfigureOccupants(this.roomId, this.domain, Form.GetChanges(), (sender2, e2) =>
						{
							if (!e2.Ok)
								MainWindow.ErrorBox(string.IsNullOrEmpty(e2.ErrorText) ? "Unable to apply changes." : e2.ErrorText);

							return Task.CompletedTask;
						}, null);
					}
			
					return Task.CompletedTask;
				});
			}
			else
				MainWindow.ErrorBox(string.IsNullOrEmpty(e.ErrorText) ? "Unable to get occupant list." : e.ErrorText);

			return Task.CompletedTask;
		}

	}
}
