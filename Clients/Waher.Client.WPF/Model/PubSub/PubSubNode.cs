using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.DataForms;
using Waher.Networking.XMPP.DataForms.DataTypes;
using Waher.Networking.XMPP.DataForms.FieldTypes;
using Waher.Networking.XMPP.PubSub;
using Waher.Networking.XMPP.ServiceDiscovery;
using Waher.Things.DisplayableParameters;
using Waher.Client.WPF.Dialogs;
using System.Windows.Controls;
using Waher.Client.WPF.Dialogs.PubSub;
using Waher.Networking.XMPP.PubSub.Events;

namespace Waher.Client.WPF.Model.PubSub
{
	/// <summary>
	/// Represents a node in a Publish/Subscribe service.
	/// </summary>
	public class PubSubNode : TreeNode
	{
		private NodeType nodeType;
		private readonly string jid;
		private readonly string node;
		private string name;

		public PubSubNode(TreeNode Parent, string Jid, string Node, string Name, NodeType NodeType)
			: base(Parent)
		{
			this.jid = Jid;
			this.node = Node;
			this.name = Name;
			this.nodeType = NodeType;

			this.children = new SortedDictionary<string, TreeNode>()
			{
				{ string.Empty, new Loading(this) }
			};

			this.SetParameters();
		}

		private void SetParameters()
		{
			List<Parameter> Parameters = [];

			if (!string.IsNullOrEmpty(this.jid))
				Parameters.Add(new StringParameter("JID", "JID", this.jid));

			if (!string.IsNullOrEmpty(this.name))
				Parameters.Add(new StringParameter("Name", "Name", this.name));

			if (this.nodeType == NodeType.collection)
				Parameters.Add(new StringParameter("Type", "Type", "Collection"));
			else
				Parameters.Add(new StringParameter("Type", "Type", "Leaf"));

			this.parameters = new DisplayableParameters([.. Parameters]);
		}

		public override string Key => this.node;
		public override string Header => this.node;
		public override string ToolTip => this.name;
		public override bool CanRecycle => false;

		public override string TypeName
		{
			get
			{
				return "Publish/Subscribe Node";
			}
		}

		public override ImageSource ImageResource
		{
			get
			{
				if (this.IsExpanded)
					return XmppAccountNode.folderYellowOpen;
				else
					return XmppAccountNode.folderYellowClosed;
			}
		}

		public override void Write(XmlWriter Output)
		{
			// Don't output.
		}

		public PubSubService Service
		{
			get
			{
				TreeNode Loop = this.Parent;

				while (Loop is not null)
				{
					if (Loop is PubSubService PubSubService)
						return PubSubService;

					Loop = Loop.Parent;
				}

				return null;
			}
		}

		private bool loadingChildren = false;

		public PubSubClient PubSubClient
		{
			get
			{
				return this.Service?.PubSubClient;
			}
		}

		public override bool CanAddChildren => true;
		public override bool CanDelete => true;
		public override bool CanEdit => true;

		protected override void LoadChildren()
		{
			if (!this.loadingChildren && !this.IsLoaded)
			{
				Mouse.OverrideCursor = Cursors.Wait;

				this.loadingChildren = true;
				this.ChildrenLoading();

				if (this.nodeType == NodeType.leaf)
					_ = this.LoadItems();
				else
					_ = this.LoadNodes();
			}

			base.LoadChildren();
		}

		private async Task LoadNodes()
		{
			try
			{
				ServiceItemsDiscoveryEventArgs e = await this.GetReferences();

				this.ChildrenReceived(await this.Service.GetNodes(this, e.Items));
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

		private async Task LoadItems()
		{
			try
			{
				PubSubClient Client = this.PubSubClient;
				SortedDictionary<string, TreeNode> Children = [];
				List<Networking.XMPP.PubSub.PubSubItem> Items = [];
				bool Subscribe = this.Service.SupportsLastPublished;

				if (Subscribe)
					Items.AddRange(await GetItems((Callback) => Client.GetLatestItems(this.node, 50, Callback, null)));
				else
				{
					ServiceItemsDiscoveryEventArgs e = await this.GetReferences();
					List<string> ItemIds = [];

					foreach (Item Item in e.Items)
						ItemIds.Add(Item.Name);

					if (ItemIds.Count > 0)
						Items.AddRange(await GetItems((Callback) => Client.GetItems(this.node, [.. ItemIds], Callback, null)));

					if (Items.Count != ItemIds.Count)
					{
						// The service did not return all items. Get them one at a time.

						List<Task<Networking.XMPP.PubSub.PubSubItem[]>> Requests = [];

						foreach (string ItemId in ItemIds)
							Requests.Add(GetItems((Callback) => Client.GetItems(this.node, [ItemId], Callback, null)));

						Items.Clear();

						foreach (Networking.XMPP.PubSub.PubSubItem[] Response in await Task.WhenAll(Requests))
							Items.AddRange(Response);
					}
				}

				foreach (Networking.XMPP.PubSub.PubSubItem Item in Items)
					Children[Item.ItemId] = new PubSubItem(this, this.jid, Item.Node, Item.ItemId, Item.Payload, Item.Publisher);

				this.ChildrenReceived(Children);

				if (Subscribe)
				{
					await Client.Subscribe(this.node, (Sender, e) =>
					{
						if (!e.Ok)
							MainWindow.ErrorBox("Unable to subscribe to new items: " + e.ErrorText);

						return Task.CompletedTask;
					}, null);
				}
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

		private async Task<ServiceItemsDiscoveryEventArgs> GetReferences()
		{
			ServiceItemsDiscoveryEventArgs e = await this.PubSubClient.Client.ServiceItemsDiscoveryAsync(this.PubSubClient.ComponentAddress, this.node);

			if (!e.Ok)
				throw new Exception(string.IsNullOrEmpty(e.ErrorText) ? "Unable to get information." : e.ErrorText);

			return e;
		}

		private static async Task<Networking.XMPP.PubSub.PubSubItem[]> GetItems(Func<EventHandlerAsync<ItemsEventArgs>, Task> Request)
		{
			TaskCompletionSource<Networking.XMPP.PubSub.PubSubItem[]> Response = new();

			await Request((Sender, e) =>
			{
				if (e.Ok)
					Response.TrySetResult(e.Items);
				else
					Response.TrySetException(new Exception(string.IsNullOrEmpty(e.ErrorText) ? "Unable to get items." : e.ErrorText));

				return Task.CompletedTask;
			});

			return await Response.Task;
		}

		private void ChildrenReceived(SortedDictionary<string, TreeNode> Children)
		{
			TreeNode[] Nodes = [.. Children.Values];

			this.children = Children;

			this.OnUpdated();
			this.Service?.NodesAdded(Nodes, this);
		}

		protected override void UnloadChildren()
		{
			base.UnloadChildren();

			if (this.IsLoaded)
			{
				TreeNode[] Children = this.Children;
				if (Children is not null)
					this.Service?.NodesRemoved(Children, this);

				this.children = new SortedDictionary<string, TreeNode>()
				{
					{ string.Empty, new Loading(this) }
				};

				this.OnUpdated();

				this.PubSubClient?.Unsubscribe(this.node, null, null);
			}
		}

		public override void Add()
		{
			DataForm Form = null;

			Form = new DataForm(this.Service.PubSubClient.Client,
				(sender2, e2) =>
				{
					string Payload = Form["Payload"].ValueString;
					string ItemId = Form["ItemId"].ValueString;

					try
					{
						XML.ParseXml(Payload, true);
					}
					catch (XmlException ex)
					{
						ex = XML.AnnotateException(ex, Payload);
						Form["Payload"].Error = ex.Message;

						_ = MainWindow.ShowParameterDialog(Form);

						return Task.CompletedTask;
					}
					catch (Exception ex)
					{
						Form["Payload"].Error = ex.Message;

						_ = MainWindow.ShowParameterDialog(Form);

						return Task.CompletedTask;
					}

					Mouse.OverrideCursor = Cursors.Wait;

					this.Service.PubSubClient.Publish(this.node, ItemId, Payload, (sender3, e3) =>
					{
						MainWindow.MouseDefault();

						if (!e3.Ok)
							MainWindow.ErrorBox("Unable to add item: " + e3.ErrorText);

						return Task.CompletedTask;
					}, null);

					return Task.CompletedTask;
				},
				(sender2, e2) =>
				{
					// Do nothing.
					return Task.CompletedTask;
				}, string.Empty, string.Empty,
				new TextSingleField(null, "ItemId", "Item ID:", false, [string.Empty], null, "ID of item to create. If not provided, one will be generated for you.",
					StringDataType.Instance, null, string.Empty, false, false, false),
				new TextMultiField(null, "Payload", "XML:", false, [string.Empty], null, "XML payload of item.",
					StringDataType.Instance, null, string.Empty, false, false, false));

			_ = MainWindow.ShowParameterDialog(Form);
		}

		internal void ItemNotification(ItemNotificationEventArgs e)
		{
			if (this.IsLoaded)
			{
				if (this.TryGetChild(e.ItemId, out TreeNode N) && N is PubSubItem Item)
				{
					Item.Init(e.Item.InnerXml);
					Item.OnUpdated();
				}
				else
				{
					Item = new PubSubItem(this, this.jid, e.NodeName, e.ItemId, e.Item.InnerXml, e.Publisher);

					this.AddChild(Item);
					this.Service?.NodesAdded([Item], this);
				}
			}
		}

		internal void ItemRetracted(ItemNotificationEventArgs e)
		{
			if (this.TryGetChild(e.ItemId, out TreeNode N) && this.RemoveChild(N))
				this.Service?.NodesRemoved([N], this);
		}

		internal void Purged(NodeNotificationEventArgs _)
		{
			TreeNode[] ToRemove = this.Children;

			if (ToRemove is null || !this.IsLoaded)
				return;

			this.children = null;
			this.Service?.NodesRemoved(ToRemove, this);
			this.OnUpdated();
		}

		public override void AddContexMenuItems(ref string CurrentGroup, ContextMenu Menu)
		{
			MenuItem MenuItem;

			base.AddContexMenuItems(ref CurrentGroup, Menu);

			GroupSeparator(ref CurrentGroup, "PubSubNode", Menu);

			Menu.Items.Add(MenuItem = new MenuItem()
			{
				Header = "Affiliations...",
				IsEnabled = true,
			});

			MenuItem.Click += this.Affiliations_Click;

			Menu.Items.Add(MenuItem = new MenuItem()
			{
				Header = "Purge...",
				IsEnabled = true,
			});

			MenuItem.Click += this.Purge_Click;
		}

		private void Purge_Click(object Sender, RoutedEventArgs e)
		{
			if (MessageBox.Show(MainWindow.currentInstance, "Are you sure you want to purge all items in " + this.node + "?", "Are you sure?", MessageBoxButton.YesNo,
				MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes)
			{
				try
				{
					this.Service.PubSubClient.PurgeNode(this.node, (sender2, e2) =>
					{
						if (!e2.Ok)
							MainWindow.ErrorBox("Unable to purge the node: " + e2.ErrorText);

						return Task.CompletedTask;

					}, null);
				}
				catch (Exception ex)
				{
					MainWindow.ErrorBox(ex.Message);
				}
			}
		}

		private void Affiliations_Click(object Sender, RoutedEventArgs e)
		{
			try
			{
				Mouse.OverrideCursor = Cursors.Wait;

				this.Service.PubSubClient.GetAffiliations(this.node, (sender2, e2) =>
				{
					MainWindow.MouseDefault();

					MainWindow.ShowModal(() =>
					{
						if (!e2.Ok)
						{
							MainWindow.ErrorBox("Unable to get the affiliations for the node: " + e2.ErrorText);
							return Task.CompletedTask;
						}

						AffiliationsForm Form = new(this.node)
						{
							Owner = MainWindow.currentInstance
						};

						foreach (Affiliation Affiliation in e2.Affiliations)
						{
							ListViewItem Item = new()
							{
								Content = new AffiliationItem(Affiliation)
							};

							Form.AffiliationView.Items.Add(Item);
						}

						bool? b = Form.ShowDialog();
						if (b.HasValue && b.Value)
						{
							List<KeyValuePair<string, AffiliationStatus>> Affiliations = [];

							foreach (ListViewItem Item in Form.AffiliationView.Items)
							{
								if (Item.Content is AffiliationItem AffiliationItem)
								{
									Affiliations.Add(new KeyValuePair<string, AffiliationStatus>(
										AffiliationItem.Affiliation.Jid,
										AffiliationItem.Affiliation.Status));
								}
							}

							Mouse.OverrideCursor = Cursors.Wait;
							try
							{
								this.Service.PubSubClient.UpdateAffiliations(this.node, Affiliations, (sender3, e3) =>
								{
									MainWindow.MouseDefault();

									if (e3.Ok)
										MainWindow.SuccessBox("Affiliations updated for the node.");
									else
										MainWindow.ErrorBox("Unable to update affiliations for the node: " + e3.ErrorText);

									return Task.CompletedTask;
								}, null);
							}
							catch (Exception ex)
							{
								MainWindow.ErrorBox(ex.Message);
							}
						}

						return Task.CompletedTask;
					});

					return Task.CompletedTask;

				}, null);
			}
			catch (Exception ex)
			{
				MainWindow.ErrorBox(ex.Message);
			}
		}

		public override void Edit()
		{
			Mouse.OverrideCursor = Cursors.Wait;

			this.PubSubClient.GetNodeConfiguration(this.node, (Sender, e) =>
			{
				MainWindow.MouseDefault();

				if (e.Ok)
				{
					DataForm Form = null;

					Form = new DataForm(this.PubSubClient.Client,
						(sender2, e2) =>
						{
							Mouse.OverrideCursor = Cursors.Wait;

							this.PubSubClient.ConfigureNode(this.node, e.Form, (sender3, e3) =>
							{
								MainWindow.MouseDefault();

								if (e3.Ok)
								{
									NodeType PrevType = this.nodeType;

									this.name = Form["pubsub#title"]?.ValueString ?? string.Empty;

									if (Enum.TryParse(Form["pubsub#node_type"]?.ValueString ?? string.Empty, out NodeType Type))
										this.nodeType = Type;

									this.SetParameters();
									this.OnUpdated();

									if (this.nodeType != PrevType)
									{
										MainWindow.UpdateGui(() =>
										{
											this.UnloadChildren();
											return Task.CompletedTask;
										});
									}
								}
								else
									MainWindow.ErrorBox("Unable to update node: " + e3.ErrorText);

								return Task.CompletedTask;
							}, null);

							return Task.CompletedTask;
						},
						(sender2, e2) =>
						{
							// Do nothing.
							return Task.CompletedTask;
						}, string.Empty, string.Empty, e.Form.Fields);

					_ = MainWindow.ShowParameterDialog(Form);
				}
				else
					MainWindow.ErrorBox("Unable to get node properties: " + e.ErrorText);

				return Task.CompletedTask;

			}, null);
		}

		public override async Task Delete(TreeNode Parent, 
			EventHandler<SelectableItemEventArgs> OnDeleted)
		{
			Mouse.OverrideCursor = Cursors.Wait;

			await this.Service.PubSubClient.DeleteNode(this.node, (Sender, e) =>
			{
				MainWindow.MouseDefault();

				if (e.Ok)
				{
					try
					{
						base.Delete(Parent, OnDeleted);
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}
				else
					MainWindow.ErrorBox("Unable to delete node: " + e.ErrorText);

				return Task.CompletedTask;

			}, null);
		}

	}
}
