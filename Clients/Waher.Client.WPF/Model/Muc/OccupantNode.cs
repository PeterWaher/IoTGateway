using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml;
using Waher.Client.WPF.Dialogs.Muc;
using Waher.Content.Markdown;
using Waher.Networking.XMPP;
using Waher.Networking.XMPP.MUC;
using Waher.Things.DisplayableParameters;

namespace Waher.Client.WPF.Model.Muc
{
	/// <summary>
	/// Represents an occupant in a room hosted by a Multi-User Chat service.
	/// </summary>
	public class OccupantNode : TreeNode
	{
		private readonly string roomId;
		private readonly string domain;
		private readonly string nickName;
		private string jid;
		private Affiliation? affiliation;
		private Role? role;
		private Availability? availability;
		private Availability? receivedAvailability;

		public OccupantNode(TreeNode Parent, string RoomId, string Domain, string NickName, Affiliation? Affiliation, Role? Role, string Jid)
			: base(Parent)
		{
			this.roomId = RoomId;
			this.domain = Domain;
			this.nickName = NickName;
			this.jid = Jid;
			this.affiliation = Affiliation;
			this.role = Role;
			this.availability = null;
			this.receivedAvailability = null;

			this.SetParameters();
		}

		public string RoomId => this.roomId;
		public string Domain => this.domain;
		public string NickName => this.nickName;

		public string Jid
		{
			get => this.jid;
			set => this.jid = value;
		}

		public Affiliation? Affiliation
		{
			get => this.affiliation;
			set => this.affiliation = value;
		}

		public Role? Role
		{
			get => this.role;
			set => this.role = value;
		}

		public Availability? Availability
		{
			get => this.availability;
			set => this.availability = value;
		}

		/// <summary>
		/// Availability last received from the room. Differs from <see cref="Availability"/> when the connection to the service has been
		/// lost, since occupants are shown as offline until their presence is received again.
		/// </summary>
		internal Availability? ReceivedAvailability
		{
			get => this.receivedAvailability;
			set => this.receivedAvailability = value;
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
				new StringParameter("Domain", "Domain", this.domain),
				new StringParameter("NickName", "Nick-Name", this.nickName)
			];

			if (!string.IsNullOrEmpty(this.jid))
				Parameters.Add(new StringParameter("JID", "JID", this.jid));

			if (this.affiliation.HasValue)
				Parameters.Add(new StringParameter("Affiliation", "Affiliation", this.Affiliation.ToString()));

			if (this.role.HasValue)
				Parameters.Add(new StringParameter("Role", "Role", this.Role.ToString()));

			if (this.availability.HasValue)
				Parameters.Add(new StringParameter("Availability", "Availability", this.Availability.ToString()));

			this.parameters = new DisplayableParameters([.. Parameters]);
		}

		public override string ToolTip => this.Jid;
		public override bool CanRecycle => false;

		public override string TypeName
		{
			get
			{
				return "Occupant";
			}
		}

		public override ImageSource ImageResource
		{
			get
			{
				if (!this.availability.HasValue)
					return XmppAccountNode.offline;

				return this.availability.Value switch
				{
					Networking.XMPP.Availability.Away => XmppAccountNode.away,
					Networking.XMPP.Availability.Chat => XmppAccountNode.chat,
					Networking.XMPP.Availability.DoNotDisturb => XmppAccountNode.busy,
					Networking.XMPP.Availability.ExtendedAway => XmppAccountNode.extendedAway,
					Networking.XMPP.Availability.Online => XmppAccountNode.online,
					_ => XmppAccountNode.offline,
				};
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

		public MultiUserChatClient MucClient
		{
			get
			{
				return this.Service?.MucClient;
			}
		}

		public override string Key => this.nickName;
		public override string Header => this.nickName;
		public override bool CanAddChildren => false;
		public override bool CanDelete => true;
		public override bool CanEdit => true;
		public override bool CanChat => true;

		public override async Task Delete(TreeNode Parent, 
			EventHandler<SelectableItemEventArgs> OnDeleted)
		{
			if (this.MucClient is not null)
				await this.MucClient.Kick(this.RoomId, this.domain, this.nickName, null, null);

			await base.Delete(Parent, OnDeleted);
		}

		public override void Edit()
		{
			OccupantPrivilegesForm Form = new()
			{
				Owner = MainWindow.currentInstance
			};

			Form.Affiliation.SelectedIndex = (int)(this.affiliation ?? Networking.XMPP.MUC.Affiliation.None);
			Form.Role.SelectedIndex = (int)(this.role ?? Networking.XMPP.MUC.Role.None);

			if (string.IsNullOrEmpty(this.jid))
				Form.Affiliation.IsEnabled = false;

			bool? b = Form.ShowDialog();
			if (b.HasValue && b.Value)
			{
				Affiliation NewAffiliation = (Affiliation)Form.Affiliation.SelectedIndex;
				Role NewRole = (Role)Form.Role.SelectedIndex;
				string Reason = Form.Reason.Text;

				Task.Run(() => this.Config(NewAffiliation, NewRole, Reason));
			}
		}

		private async Task Config(Affiliation Affiliation, Role Role, string Reason)
		{
			try
			{
				if (this.affiliation != Affiliation)
				{
					await this.MucClient.ConfigureOccupantAsync(this.roomId, this.domain, XmppClient.GetBareJID(this.jid), Affiliation, Reason);
					this.affiliation = Affiliation;
					this.OnUpdated();
				}

				if (this.role != Role)
				{
					await this.MucClient.ConfigureOccupantAsync(this.roomId, this.domain, this.nickName, Role, Reason);
					this.role = Role;
					this.OnUpdated();
				}
			}
			catch (Exception ex)
			{
				MainWindow.ErrorBox(ex.Message);
			}
		}

		public override async Task SendChatMessage(string Message, string ThreadId, MarkdownDocument Markdown)
		{
			if (Markdown is null)
				await this.MucClient.SendPrivateMessage(this.roomId, this.domain, this.nickName, Message, string.Empty, ThreadId);
			else
			{
				await this.MucClient.SendCustomPrivateMessage(this.roomId, this.domain, this.nickName,
					await XmppContact.MultiFormatMessage(Message, Markdown), string.Empty, ThreadId);
			}
		}

		public override void AddContexMenuItems(ref string CurrentGroup, ContextMenu Menu)
		{
			base.AddContexMenuItems(ref CurrentGroup, Menu);

			MenuItem Item;
			MenuItem Affiliation;
			MenuItem Role;

			GroupSeparator(ref CurrentGroup, "MUC", Menu);

			Menu.Items.Add(Affiliation = new MenuItem()
			{
				Header = "_Affiliation",
				IsEnabled = true,
			});

			Affiliation.Items.Add(Item = new MenuItem()
			{
				Header = "Owner",
				IsEnabled = true,
				IsCheckable = true,
				IsChecked = this.affiliation == Networking.XMPP.MUC.Affiliation.Owner
			});

			Item.Click += this.SetAffiliationOwner_Click;

			Affiliation.Items.Add(Item = new MenuItem()
			{
				Header = "Administrator",
				IsEnabled = true,
				IsCheckable = true,
				IsChecked = this.affiliation == Networking.XMPP.MUC.Affiliation.Admin
			});

			Item.Click += this.SetAffiliationAdministrator_Click;

			Affiliation.Items.Add(Item = new MenuItem()
			{
				Header = "Member",
				IsEnabled = true,
				IsCheckable = true,
				IsChecked = this.affiliation == Networking.XMPP.MUC.Affiliation.Member
			});

			Item.Click += this.SetAffiliationMember_Click;

			Affiliation.Items.Add(Item = new MenuItem()
			{
				Header = "None",
				IsEnabled = true,
				IsCheckable = true,
				IsChecked = this.affiliation == Networking.XMPP.MUC.Affiliation.None
			});

			Item.Click += this.SetAffiliationNone_Click;

			Affiliation.Items.Add(Item = new MenuItem()
			{
				Header = "Outcast",
				IsEnabled = true,
				IsCheckable = true,
				IsChecked = this.affiliation == Networking.XMPP.MUC.Affiliation.Outcast
			});

			Item.Click += this.SetAffiliationOutcast_Click;

			Menu.Items.Add(Role = new MenuItem()
			{
				Header = "_Role",
				IsEnabled = true,
			});

			Role.Items.Add(Item = new MenuItem()
			{
				Header = "Moderator",
				IsEnabled = true,
				IsCheckable = true,
				IsChecked = this.role == Networking.XMPP.MUC.Role.Moderator
			});

			Item.Click += this.SetRoleModerator_Click;

			Role.Items.Add(Item = new MenuItem()
			{
				Header = "Participant",
				IsEnabled = true,
				IsCheckable = true,
				IsChecked = this.role == Networking.XMPP.MUC.Role.Participant
			});

			Item.Click += this.SetRoleParticipant_Click;

			Role.Items.Add(Item = new MenuItem()
			{
				Header = "Visitor",
				IsEnabled = true,
				IsCheckable = true,
				IsChecked = this.role == Networking.XMPP.MUC.Role.Visitor
			});

			Item.Click += this.SetRoleVisitor_Click;

			Role.Items.Add(Item = new MenuItem()
			{
				Header = "None",
				IsEnabled = true,
				IsCheckable = true,
				IsChecked = this.role == Networking.XMPP.MUC.Role.None
			});

			Item.Click += this.SetRoleNone_Click;

			Menu.Items.Add(Item = new MenuItem()
			{
				Header = "_Ban...",
				IsEnabled = true,
			});

			Item.Click += this.Ban_Click;
		}

		private void Ban_Click(object Sender, RoutedEventArgs e)
		{
			BanOccupantForm Form = new(this.nickName)
			{
				Owner = MainWindow.currentInstance
			};

			bool? b = Form.ShowDialog();

			if (b.HasValue && b.Value)
			{
				this.MucClient.Ban(this.roomId, this.domain, XmppClient.GetBareJID(this.jid), Form.Reason.Text, (sender2, e2) =>
				{
					if (e2.Ok)
						this.Service?.NodesRemoved([this], this.Parent);
					else
						MainWindow.ErrorBox(string.IsNullOrEmpty(e2.ErrorText) ? "Unable to ban the occupant." : e2.ErrorText);

					return Task.CompletedTask;
				}, null);
			}
		}

		private void SetAffiliationOwner_Click(object Sender, RoutedEventArgs e)
		{
			this.SetAffiliation(Networking.XMPP.MUC.Affiliation.Owner);
		}

		private void SetAffiliationAdministrator_Click(object Sender, RoutedEventArgs e)
		{
			this.SetAffiliation(Networking.XMPP.MUC.Affiliation.Admin);
		}

		private void SetAffiliationMember_Click(object Sender, RoutedEventArgs e)
		{
			this.SetAffiliation(Networking.XMPP.MUC.Affiliation.Member);
		}

		private void SetAffiliationNone_Click(object Sender, RoutedEventArgs e)
		{
			this.SetAffiliation(Networking.XMPP.MUC.Affiliation.None);
		}

		private void SetAffiliationOutcast_Click(object Sender, RoutedEventArgs e)
		{
			this.SetAffiliation(Networking.XMPP.MUC.Affiliation.Outcast);
		}

		private void SetAffiliation(Affiliation Affiliation)
		{
			this.MucClient.ConfigureOccupant(this.roomId, this.domain, XmppClient.GetBareJID(this.jid), Affiliation, string.Empty, (Sender, e) =>
			{
				if (e.Ok)
				{
					this.affiliation = Affiliation;
					this.OnUpdated();
				}
				else
					MainWindow.ErrorBox(string.IsNullOrEmpty(e.ErrorText) ? "Unable to change affiliation." : e.ErrorText);

				return Task.CompletedTask;
			}, null);
		}

		private void SetRoleModerator_Click(object Sender, RoutedEventArgs e)
		{
			this.SetRole(Networking.XMPP.MUC.Role.Moderator);
		}

		private void SetRoleParticipant_Click(object Sender, RoutedEventArgs e)
		{
			this.SetRole(Networking.XMPP.MUC.Role.Participant);
		}

		private void SetRoleVisitor_Click(object Sender, RoutedEventArgs e)
		{
			this.SetRole(Networking.XMPP.MUC.Role.Visitor);
		}

		private void SetRoleNone_Click(object Sender, RoutedEventArgs e)
		{
			this.SetRole(Networking.XMPP.MUC.Role.None);
		}

		private void SetRole(Role Role)
		{
			this.MucClient.ConfigureOccupant(this.roomId, this.domain, this.nickName, Role, string.Empty, (Sender, e) =>
			{
				if (e.Ok)
				{
					this.role = Role;
					this.OnUpdated();
				}
				else
					MainWindow.ErrorBox(string.IsNullOrEmpty(e.ErrorText) ? "Unable to change role." : e.ErrorText);

				return Task.CompletedTask;
			}, null);
		}

	}
}
