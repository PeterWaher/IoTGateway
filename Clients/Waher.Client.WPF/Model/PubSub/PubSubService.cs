using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using Waher.Networking.XMPP.DataForms;
using Waher.Networking.XMPP.DataForms.FieldTypes;
using Waher.Networking.XMPP.DataForms.DataTypes;
using Waher.Networking.XMPP.PubSub;
using Waher.Networking.XMPP.ServiceDiscovery;
using Waher.Client.WPF.Dialogs;
using Waher.Networking.XMPP.PubSub.Events;

namespace Waher.Client.WPF.Model.PubSub
{
	public class PubSubService : XmppComponent
	{
		private readonly PubSubClient pubSubClient;
		internal bool SupportsAccessAuthorize;
		internal bool SupportsAccessOpen;
		internal bool SupportsAccessPresence;
		internal bool SupportsAccessRoster;
		internal bool SupportsAccessWhitelist;
		internal bool SupportsCollections;
		internal bool SupportsNodeConfiguration;
		internal bool SupportsCreateAndConfigure;
		internal bool SupportsCreateNodes;
		internal bool SupportsDeleteItems;
		internal bool SupportsDeleteNodes;
		internal bool SupportsItemIds;
		internal bool SupportsLastPublished;
		internal bool SupportsLeasedSubscription;
		internal bool SupportsManageSubscriptions;
		internal bool SupportsemberAffiliation;
		internal bool SupportsMetaData;
		internal bool SupportsModifyAffiliations;
		internal bool SupportsMultiCollection;
		internal bool SupportsMultiItems;
		internal bool SupportsOutcastAffiliation;
		internal bool SupportsPersistentItems;
		internal bool SupportsPresenceSubscribe;
		internal bool SupportsPublish;
		internal bool SupportsPublishOnlyAffiliation;
		internal bool SupportsPublisheAffiliation;
		internal bool SupportsPurgeNodes;
		internal bool SupportsRetractItems;
		internal bool SupportsRetrieveAffiliations;
		internal bool SupportsRetrieveDefault;
		internal bool SupportsRetrieveDefaultSub;
		internal bool SupportsRetrieveItems;
		internal bool SupportsRetrieveSubscriptions;
		internal bool SupportsSubscribe;
		internal bool SupportsSubscriptionOptions;
		internal bool SupportsSubscriptionNotifications;

		public PubSubService(TreeNode Parent, string JID, string Name, string Node, Dictionary<string, bool> Features, PubSubClient PubSubClient)
			: base(Parent, JID, Name, Node, Features)
		{
			this.SupportsAccessAuthorize = Features.ContainsKey(PubSubClient.NamespacePubSubAccessAuthorize);
			this.SupportsAccessOpen = Features.ContainsKey(PubSubClient.NamespacePubSubAccessOpen);
			this.SupportsAccessPresence = Features.ContainsKey(PubSubClient.NamespacePubSubAccessPresence);
			this.SupportsAccessRoster = Features.ContainsKey(PubSubClient.NamespacePubSubAccessRoster);
			this.SupportsAccessWhitelist = Features.ContainsKey(PubSubClient.NamespacePubSubAccessWhitelist);
			this.SupportsCollections = Features.ContainsKey(PubSubClient.NamespacePubSubCollections);
			this.SupportsNodeConfiguration = Features.ContainsKey(PubSubClient.NamespacePubSubNodeConfiguration);
			this.SupportsCreateAndConfigure = Features.ContainsKey(PubSubClient.NamespacePubSubCreateAndConfigure);
			this.SupportsCreateNodes = Features.ContainsKey(PubSubClient.NamespacePubSubCreateNodes);
			this.SupportsDeleteItems = Features.ContainsKey(PubSubClient.NamespacePubSubDeleteItems);
			this.SupportsDeleteNodes = Features.ContainsKey(PubSubClient.NamespacePubSubDeleteNodes);
			this.SupportsItemIds = Features.ContainsKey(PubSubClient.NamespacePubSubItemIds);
			this.SupportsLastPublished = Features.ContainsKey(PubSubClient.NamespacePubSubLastPublished);
			this.SupportsLeasedSubscription = Features.ContainsKey(PubSubClient.NamespacePubSubLeasedSubscription);
			this.SupportsManageSubscriptions = Features.ContainsKey(PubSubClient.NamespacePubSubManageSubscriptions);
			this.SupportsemberAffiliation = Features.ContainsKey(PubSubClient.NamespacePubSubemberAffiliation);
			this.SupportsMetaData = Features.ContainsKey(PubSubClient.NamespacePubSubMetaData);
			this.SupportsModifyAffiliations = Features.ContainsKey(PubSubClient.NamespacePubSubModifyAffiliations);
			this.SupportsMultiCollection = Features.ContainsKey(PubSubClient.NamespacePubSubMultiCollection);
			this.SupportsMultiItems = Features.ContainsKey(PubSubClient.NamespacePubSubMultiItems);
			this.SupportsOutcastAffiliation = Features.ContainsKey(PubSubClient.NamespacePubSubOutcastAffiliation);
			this.SupportsPersistentItems = Features.ContainsKey(PubSubClient.NamespacePubSubPersistentItems);
			this.SupportsPresenceSubscribe = Features.ContainsKey(PubSubClient.NamespacePubSubPresenceSubscribe);
			this.SupportsPublish = Features.ContainsKey(PubSubClient.NamespacePubSubPublish);
			this.SupportsPublishOnlyAffiliation = Features.ContainsKey(PubSubClient.NamespacePubSubPublishOnlyAffiliation);
			this.SupportsPublisheAffiliation = Features.ContainsKey(PubSubClient.NamespacePubSubPublisheAffiliation);
			this.SupportsPurgeNodes = Features.ContainsKey(PubSubClient.NamespacePubSubPurgeNodes);
			this.SupportsRetractItems = Features.ContainsKey(PubSubClient.NamespacePubSubRetractItems);
			this.SupportsRetrieveAffiliations = Features.ContainsKey(PubSubClient.NamespacePubSubRetrieveAffiliations);
			this.SupportsRetrieveDefault = Features.ContainsKey(PubSubClient.NamespacePubSubRetrieveDefault);
			this.SupportsRetrieveDefaultSub = Features.ContainsKey(PubSubClient.NamespacePubSubRetrieveDefaultSub);
			this.SupportsRetrieveItems = Features.ContainsKey(PubSubClient.NamespacePubSubRetrieveItems);
			this.SupportsRetrieveSubscriptions = Features.ContainsKey(PubSubClient.NamespacePubSubRetrieveSubscriptions);
			this.SupportsSubscribe = Features.ContainsKey(PubSubClient.NamespacePubSubSubscribe);
			this.SupportsSubscriptionOptions = Features.ContainsKey(PubSubClient.NamespacePubSubSubscriptionOptions);
			this.SupportsSubscriptionNotifications = Features.ContainsKey(PubSubClient.NamespacePubSubSubscriptionNotifications);

			this.pubSubClient = PubSubClient;

			this.children = new SortedDictionary<string, TreeNode>()
			{
				{ string.Empty, new Loading(this) }
			};

			this.pubSubClient.ItemNotification += this.PubSubClient_ItemNotification;
			this.pubSubClient.ItemRetracted += this.PubSubClient_ItemRetracted;
			this.pubSubClient.NodePurged += this.PubSubClient_NodePurged;
			this.pubSubClient.SubscriptionRequest += this.PubSubClient_SubscriptionRequest;
		}

		private Task PubSubClient_SubscriptionRequest(object Sender, SubscriptionRequestEventArgs e)
		{
			// TODO
			return Task.CompletedTask;
		}

		private Task PubSubClient_NodePurged(object Sender, NodeNotificationEventArgs e)
		{
			if (this.TryGetChild(e.NodeName, out TreeNode N) && N is PubSubNode Node)
				Node.Purged(e);
		
			return Task.CompletedTask;
		}

		private Task PubSubClient_ItemRetracted(object Sender, ItemNotificationEventArgs e)
		{
			if (this.TryGetChild(e.NodeName, out TreeNode N) && N is PubSubNode Node)
				Node.ItemRetracted(e);
		
			return Task.CompletedTask;
		}

		private Task PubSubClient_ItemNotification(object Sender, ItemNotificationEventArgs e)
		{
			if (this.TryGetChild(e.NodeName, out TreeNode N) && N is PubSubNode Node)
				Node.ItemNotification(e);

			return Task.CompletedTask;
		}

		public PubSubClient PubSubClient => this.pubSubClient;

		public override ImageSource ImageResource => XmppAccountNode.database;

		public override string ToolTip
		{
			get
			{
				return "Publish/Subscribe Service";
			}
		}

		private bool loadingChildren = false;

		protected override void LoadChildren()
		{
			if (!this.loadingChildren && !this.IsLoaded)
			{
				Mouse.OverrideCursor = Cursors.Wait;

				this.loadingChildren = true;
				this.ChildrenLoading();

				_ = this.LoadRootNodes();
			}

			base.LoadChildren();
		}

		private async Task LoadRootNodes()
		{
			try
			{
				ServiceItemsDiscoveryEventArgs e = await this.pubSubClient.Client.ServiceItemsDiscoveryAsync(this.pubSubClient.ComponentAddress);

				if (!e.Ok)
					throw new Exception(string.IsNullOrEmpty(e.ErrorText) ? "Unable to get root nodes." : e.ErrorText);

				SortedDictionary<string, TreeNode> Children = await this.GetNodes(this, e.Items);
				TreeNode[] Nodes = [.. Children.Values];

				this.children = Children;

				this.OnUpdated();
				this.NodesAdded(Nodes, this);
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

		/// <summary>
		/// Gets nodes from the service.
		/// </summary>
		/// <param name="Parent">Parent node.</param>
		/// <param name="Items">References to the nodes, as returned by the service.</param>
		/// <returns>Nodes that could be accessed.</returns>
		internal async Task<SortedDictionary<string, TreeNode>> GetNodes(TreeNode Parent, Item[] Items)
		{
			int i, c = Items.Length;
			Task<ServiceDiscoveryEventArgs>[] Requests = new Task<ServiceDiscoveryEventArgs>[c];

			for (i = 0; i < c; i++)
				Requests[i] = this.pubSubClient.Client.ServiceDiscoveryAsync(this.pubSubClient.ComponentAddress, Items[i].Node);

			ServiceDiscoveryEventArgs[] Responses = await Task.WhenAll(Requests);
			SortedDictionary<string, TreeNode> Result = [];

			for (i = 0; i < c; i++)
			{
				Item Item = Items[i];
				ServiceDiscoveryEventArgs e = Responses[i];

				if (!e.Ok)
				{
					MainWindow.ShowStatus("Unable to get information about " + Item.Node + ". " + e.ErrorText);
					continue;
				}

				string Name = Item.Name;
				NodeType NodeType = NodeType.leaf;

				foreach (Identity Identity in e.Identities)
				{
					if (Identity.Category == "pubsub")
					{
						if (!Enum.TryParse(Identity.Type, out NodeType))
							NodeType = NodeType.leaf;

						if (!string.IsNullOrEmpty(Identity.Name))
							Name = Identity.Name;
					}
				}

				Result[Item.Node] = new PubSubNode(Parent, Item.JID, Item.Node, Name, NodeType);
			}

			return Result;
		}

		public override bool CanAddChildren => true;

		public override void Add()
		{
			Mouse.OverrideCursor = Cursors.Wait;

			this.pubSubClient.GetDefaultNodeConfiguration((Sender, e) =>
			{
				MainWindow.MouseDefault();

				if (e.Ok)
				{
					int c = e.Form.Fields.Length;
					Field[] Fields = new Field[c + 1];
					DataForm Form = null;

					Array.Copy(e.Form.Fields, 0, Fields, 1, c);
					Fields[0] = new TextSingleField(null, "Node", "Node Name:", true, new string[] { string.Empty }, null, "Name of the node to create.",
						StringDataType.Instance, null, string.Empty, false, false, false);

					Form = new DataForm(this.pubSubClient.Client,
						(sender2, e2) =>
						{
							string NodeName = Form["Node"].ValueString;
							string Title = Form["pubsub#title"]?.ValueString ?? string.Empty;

							if (!Enum.TryParse(Form["pubsub#node_type"]?.ValueString ?? string.Empty, out NodeType Type))
								Type = NodeType.leaf;

							Mouse.OverrideCursor = Cursors.Wait;

							this.pubSubClient.CreateNode(NodeName, e.Form, (sender3, e3) =>
							{
								MainWindow.MouseDefault();

								if (e3.Ok)
								{
									if (this.IsLoaded)
									{
										PubSubNode Node = new PubSubNode(this, this.pubSubClient.ComponentAddress, NodeName, Title, Type);

										this.AddChild(Node);
										this.NodesAdded([Node], this);
									}
								}
								else
									MainWindow.ErrorBox("Unable to create node: " + e3.ErrorText);

								return Task.CompletedTask;
							}, null);

							return Task.CompletedTask;
						},
						(sender2, e2) =>
						{
							// Do nothing.
							return Task.CompletedTask;
						}, string.Empty, string.Empty, Fields);

					_ = MainWindow.ShowParameterDialog(Form);
				}
				else
					MainWindow.ErrorBox("Unable to get default node properties: " + e.ErrorText);

				return Task.CompletedTask;

			}, null);
		}


	}
}
