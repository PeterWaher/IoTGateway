using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Concentrator;
using Waher.Things.SourceEvents;

namespace Waher.Client.WPF.Model.Concentrator
{
	/// <summary>
	/// Represents a data source in a concentrator.
	/// </summary>
	public class DataSource : TreeNode
	{
		private readonly Dictionary<string, Node> nodes = [];
		private LinkedList<KeyValuePair<object, SourceEventMessageEventArgs>> delayedEvents = null;
		private DateTime timer = DateTime.MinValue;
		private readonly string key;
		private readonly string header;
		private readonly bool hasChildSources;
		private bool subscribed = false;

		public DataSource(TreeNode Parent, string Key, string Header, bool HasChildSources)
			: base(Parent)
		{
			this.key = Key;
			this.header = Header;
			this.hasChildSources = HasChildSources;

			this.children = new SortedDictionary<string, TreeNode>()
			{
				{ string.Empty, new Loading(this) }
			};
		}

		public override void Dispose()
		{
			this.subscribed = false;

			if (this.timer > DateTime.MinValue)
			{
				MainWindow.Scheduler?.Remove(this.timer);
				this.timer = DateTime.MinValue;
			}

			base.Dispose();
		}

		public override string Key => this.key;
		public override string Header => this.header;
		public override string ToolTip => "Data source";
		public override string TypeName => "Data Source";
		public override bool CanAddChildren => false;
		public override bool CanEdit => false;
		public override bool CanDelete => false;
		public override bool CanRecycle => false;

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

		public XmppConcentrator Concentrator
		{
			get
			{
				TreeNode Loop = this.Parent;

				while (Loop is not null)
				{
					if (Loop is XmppConcentrator Concentrator)
						return Concentrator;

					Loop = Loop.Parent;
				}

				return null;
			}
		}

		private bool loadingChildren = false;

		protected override void LoadChildren()
		{
			if (!this.loadingChildren && !this.IsLoaded)
			{
				string FullJid = this.Concentrator?.FullJid;

				if (!string.IsNullOrEmpty(FullJid))
				{
					Mouse.OverrideCursor = Cursors.Wait;

					this.loadingChildren = true;
					this.ChildrenLoading();

					if (this.hasChildSources)
						_ = this.LoadChildDataSources(FullJid);
					else
					{
						// Events are only needed while nodes are shown. The subscription is requested before the nodes,
						// so changes made after the nodes have been listed are not missed.

						this.SubscribeToEvents();
						_ = this.LoadRootNodes(FullJid);
					}
				}
			}

			base.LoadChildren();
		}

		private async Task LoadChildDataSources(string FullJid)
		{
			try
			{
				await this.Concentrator.XmppAccountNode.ConcentratorClient.GetChildDataSources(FullJid, this.key, (Sender, e) =>
				{
					MainWindow.UpdateGui(() =>
					{
						this.loadingChildren = false;
						Mouse.OverrideCursor = null;

						if (e.Ok)
						{
							SortedDictionary<string, TreeNode> Children = [];

							foreach (DataSourceReference Ref in e.DataSources)
								Children[Ref.SourceID] = new DataSource(this, Ref.SourceID, Ref.SourceID, Ref.HasChildren);

							this.children = Children;

							this.OnUpdated();
							this.Concentrator?.NodesAdded(Children.Values, this);
						}
						else
							this.ChildrenNotLoaded(e.ErrorText);

						return Task.CompletedTask;
					});

					return Task.CompletedTask;
				}, null);
			}
			catch (Exception ex)
			{
				this.LoadFailed(ex);
			}
		}

		private async Task LoadRootNodes(string FullJid)
		{
			try
			{
				// Node messages are not requested, as they are not shown.

				await this.Concentrator.XmppAccountNode.ConcentratorClient.GetRootNodes(FullJid, this.key, true, false,
					"en", string.Empty, string.Empty, string.Empty, (Sender, e) =>
					{
						MainWindow.UpdateGui(() =>
						{
							this.loadingChildren = false;
							Mouse.OverrideCursor = null;

							if (e.Ok)
							{
								SortedDictionary<string, TreeNode> Children = [];
								int Ordinal = 0;

								foreach (NodeInformation Ref in e.NodesInformation)
									Children[Ref.NodeId] = new Node(this, Ref, Ordinal++);

								this.children = Children;

								this.OnUpdated();
								this.NodesAdded(Children.Values, this);

								this.ProcessDelayedEvents();
							}
							else
							{
								this.delayedEvents = null;
								this.UnsubscribeFromEvents();
								this.ChildrenNotLoaded(e.ErrorText);
							}

							return Task.CompletedTask;
						});

						return Task.CompletedTask;
					}, null);
			}
			catch (Exception ex)
			{
				this.LoadFailed(ex);
			}
		}

		private void LoadFailed(Exception ex)
		{
			MainWindow.UpdateGui(() =>
			{
				this.loadingChildren = false;
				Mouse.OverrideCursor = null;

				this.delayedEvents = null;
				this.UnsubscribeFromEvents();
				this.ChildrenNotLoaded(ex.Message);

				return Task.CompletedTask;
			});
		}

		private void AddRootNode(Node Node)
		{
			if (!this.hasChildSources && !this.loadingChildren && this.IsLoaded)
			{
				SortedDictionary<string, TreeNode> Children = [];

				if (this.children is not null)
				{
					foreach (KeyValuePair<string, TreeNode> P in this.children)
						Children[P.Key] = P.Value;
				}

				Children[Node.NodeId] = Node;
				this.children = Children;

				this.OnUpdated();
				this.NodesAdded([Node], this);
			}
		}

		public void NodesAdded(IEnumerable<TreeNode> Nodes, TreeNode Parent)
		{
			lock (this.nodes)
			{
				foreach (TreeNode Node in Nodes)
				{
					if (Node is Node Node2)
					{
						string Key = Node2.Partition + " " + Node2.NodeId;
						this.nodes[Key] = Node2;
					}
				}
			}

			this.Concentrator?.NodesAdded(Nodes, Parent);
		}

		public void NodesRemoved(IEnumerable<TreeNode> Nodes, TreeNode Parent)
		{
			lock (this.nodes)
			{
				foreach (TreeNode Node in Nodes)
				{
					if (Node is Node Node2)
					{
						string Key = Node2.Partition + " " + Node2.NodeId;
						this.nodes.Remove(Key);
					}
				}
			}

			this.Concentrator?.NodesRemoved(Nodes, Parent);
		}

		/// <summary>
		/// Subscribes to events from the data source. The subscription is renewed until <see cref="UnsubscribeFromEvents"/>
		/// is called.
		/// </summary>
		public void SubscribeToEvents()
		{
			this.subscribed = true;
			this.SubscribeToEvents(true);
		}

		private void SubscribeToEvents(object State)
		{
			if (!this.subscribed)
				return;

			if (State is not bool)
				return;

			XmppConcentrator Concentrator = this.Concentrator;
			XmppAccountNode XmppAccountNode = Concentrator?.XmppAccountNode;
			ConcentratorClient ConcentratorClient = XmppAccountNode?.ConcentratorClient;

			if (Concentrator is null || XmppAccountNode is null || ConcentratorClient is null)
				return;

			string FullJid = Concentrator.FullJid;

			if (this.timer > DateTime.MinValue)
			{
				MainWindow.Scheduler?.Remove(this.timer);
				this.timer = DateTime.MinValue;
			}

			// Node parameters are included, to update the nodes shown. Node messages are not, as they are not shown.

			ConcentratorClient.Subscribe(FullJid, this.key, 600, SourceEventType.All, true, false, "en",
				string.Empty, string.Empty, string.Empty, (Sender, e) =>
				{
					if (!this.subscribed)
						return Task.CompletedTask;

					if (e.Ok)
						this.timer = MainWindow.Scheduler.Add(DateTime.Now.AddMinutes(5), this.SubscribeToEvents, false);
					else
						this.timer = MainWindow.Scheduler.Add(DateTime.Now.AddMinutes(1), this.SubscribeToEvents, false);

					return Task.CompletedTask;
				}, null);
		}

		/// <summary>
		/// Ends the subscription to events from the data source, if there is one.
		/// </summary>
		public void UnsubscribeFromEvents()
		{
			if (!this.subscribed)
				return;

			this.subscribed = false;

			if (this.timer > DateTime.MinValue)
			{
				MainWindow.Scheduler?.Remove(this.timer);
				this.timer = DateTime.MinValue;
			}

			XmppConcentrator Concentrator = this.Concentrator;
			if (Concentrator is null)
				return;

			XmppAccountNode XmppAccountNode = Concentrator.XmppAccountNode;
			if (XmppAccountNode is null || !XmppAccountNode.IsOnline)
				return;

			string FullJid = Concentrator.FullJid;
			if (string.IsNullOrEmpty(FullJid))
				return;

			ConcentratorClient ConcentratorClient = XmppAccountNode.ConcentratorClient;
			if (ConcentratorClient is null)
				return;

			ConcentratorClient.Unsubscribe(FullJid, this.key, SourceEventType.All, "en",
				string.Empty, string.Empty, string.Empty, null, null);
		}

		protected override void UnloadChildren()
		{
			base.UnloadChildren();

			if (this.IsLoaded)
			{
				if (this.children is not null)
					this.NodesRemoved(this.children.Values, this);

				this.UnsubscribeFromEvents();

				this.children = new SortedDictionary<string, TreeNode>()
				{
					{ string.Empty, new Loading(this) }
				};

				this.OnUpdated();
			}
		}

		private void ProcessDelayedEvents()
		{
			LinkedList<KeyValuePair<object, SourceEventMessageEventArgs>> Events = this.delayedEvents;
			this.delayedEvents = null;

			if (Events is null)
				return;

			foreach (KeyValuePair<object, SourceEventMessageEventArgs> P in Events)
			{
				try
				{
					this.ConcentratorClient_OnEvent(P.Key, P.Value);
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}
		}

		internal Task ConcentratorClient_OnEvent(object Sender, SourceEventMessageEventArgs EventMessage)
		{
			if (this.loadingChildren && !this.hasChildSources)
			{
				// The list of nodes being loaded may have been made before the event was sent. The event is processed
				// when the list has been received, so the change is not lost.

				this.delayedEvents ??= new LinkedList<KeyValuePair<object, SourceEventMessageEventArgs>>();
				this.delayedEvents.AddLast(new KeyValuePair<object, SourceEventMessageEventArgs>(Sender, EventMessage));

				return Task.CompletedTask;
			}

			SourceEvent Event = EventMessage.Event;
			string Key, ParentKey;
			Node Node;

			switch (Event.EventType)
			{
				case SourceEventType.NodeAdded:
					if (Event is NodeAdded NodeAdded)
					{
						Key = NodeAdded.Partition + " " + NodeAdded.NodeId;
						Node ParentNode = null;

						lock (this.nodes)
						{
							if (this.nodes.ContainsKey(Key))
								return Task.CompletedTask; // Already added

							if (!string.IsNullOrEmpty(NodeAdded.ParentId))
							{
								ParentKey = NodeAdded.ParentPartition + " " + NodeAdded.ParentId;

								if (!this.nodes.TryGetValue(ParentKey, out ParentNode))
									return Task.CompletedTask; // Parent not loaded.
							}
						}

						// A node without a parent is a root node of the data source. The node is recorded when it is added
						// to the tree, which does not happen if the children of its parent are not loaded.

						TreeNode Parent = (TreeNode)ParentNode ?? this;

						Node = new Node(Parent, new NodeInformation(NodeAdded.NodeId, NodeAdded.SourceId, NodeAdded.Partition,
							NodeAdded.NodeType, NodeAdded.DisplayName, NodeAdded.State, NodeAdded.LocalId, NodeAdded.LogId,
							NodeAdded.HasChildren, NodeAdded.ChildrenOrdered, NodeAdded.IsReadable, NodeAdded.IsControllable,
							NodeAdded.HasCommands, NodeAdded.Sniffable, NodeAdded.ParentId, NodeAdded.ParentPartition,
							NodeAdded.Updated, NodeAdded.Parameters, null),
							Parent.Children?.Length ?? 0);

						if (ParentNode is null)
							this.AddRootNode(Node);
						else
							ParentNode.Add(Node);
					}
					break;

				case SourceEventType.NodeUpdated:
					if (Event is NodeUpdated NodeUpdated)
					{
						Key = NodeUpdated.Partition + " " + NodeUpdated.NodeId;

						lock (this.nodes)
						{
							if (!this.nodes.TryGetValue(Key, out Node))
							{
								if (string.IsNullOrEmpty(NodeUpdated.OldId))
									return Task.CompletedTask; // Parent not loaded.

								string OldKey = NodeUpdated.Partition + " " + NodeUpdated.OldId;
								if (!this.nodes.TryGetValue(OldKey, out Node))
									return Task.CompletedTask; // Parent not loaded.

								this.nodes.Remove(OldKey);
								this.nodes[Key] = Node;
							}
						}

						Node.NodeInformation = new NodeInformation(NodeUpdated.NodeId, NodeUpdated.SourceId, NodeUpdated.Partition,
							Node.NodeInformation.NodeType, Node.NodeInformation.DisplayName, NodeUpdated.State, NodeUpdated.LocalId, NodeUpdated.LogId,
							NodeUpdated.HasChildren, NodeUpdated.ChildrenOrdered, NodeUpdated.IsReadable, NodeUpdated.IsControllable,
							NodeUpdated.HasCommands, Node.NodeInformation.Sniffable, NodeUpdated.ParentId, NodeUpdated.ParentPartition,
							NodeUpdated.Updated, NodeUpdated.Parameters, null);

						Node.OnUpdated();
					}
					break;

				case SourceEventType.NodeRemoved:
					if (Event is NodeRemoved NodeRemoved)
					{
						Key = NodeRemoved.Partition + " " + NodeRemoved.NodeId;

						lock (this.nodes)
						{
							if (!this.nodes.TryGetValue(Key, out Node))
								return Task.CompletedTask; // Parent not loaded.

							this.nodes.Remove(Key);
						}

						Node.Parent.RemoveChild(Node);
						this.NodesRemoved([Node], Node.Parent);
					}
					break;

				case SourceEventType.NodeStatusChanged:
					if (Event is NodeStatusChanged NodeStatusChanged)
					{
						Key = NodeStatusChanged.Partition + " " + NodeStatusChanged.NodeId;

						lock (this.nodes)
						{
							if (!this.nodes.TryGetValue(Key, out Node))
								return Task.CompletedTask; // Parent not loaded.
						}

						Node.NodeInformation = new NodeInformation(NodeStatusChanged.NodeId, NodeStatusChanged.SourceId, NodeStatusChanged.Partition,
							Node.NodeInformation.NodeType, Node.NodeInformation.DisplayName, NodeStatusChanged.State, NodeStatusChanged.LocalId, NodeStatusChanged.LogId,
							Node.NodeInformation.HasChildren, Node.NodeInformation.ChildrenOrdered, Node.NodeInformation.IsReadable, Node.NodeInformation.IsControllable,
							Node.NodeInformation.HasCommands, Node.NodeInformation.Sniffable, Node.NodeInformation.ParentId, Node.NodeInformation.ParentPartition,
							Node.NodeInformation.LastChanged, Node.NodeInformation.ParameterList, null);

						Node.OnUpdated();
					}
					break;

				case SourceEventType.NodeMovedUp:
					if (Event is NodeMovedUp NodeMovedUp)
					{
						Key = NodeMovedUp.Partition + " " + NodeMovedUp.NodeId;

						lock (this.nodes)
						{
							if (!this.nodes.TryGetValue(Key, out Node))
								return Task.CompletedTask; // Parent not loaded.
						}

						if (Node.Parent?.MoveUp(Node) ?? false)
							Node.Parent.OnUpdated();
					}
					break;

				case SourceEventType.NodeMovedDown:
					if (Event is NodeMovedDown NodeMovedDown)
					{
						Key = NodeMovedDown.Partition + " " + NodeMovedDown.NodeId;

						lock (this.nodes)
						{
							if (!this.nodes.TryGetValue(Key, out Node))
								return Task.CompletedTask; // Parent not loaded.
						}

						if (Node.Parent?.MoveDown(Node) ?? false)
							Node.Parent.OnUpdated();
					}
					break;
			}

			return Task.CompletedTask;
		}

	}
}
