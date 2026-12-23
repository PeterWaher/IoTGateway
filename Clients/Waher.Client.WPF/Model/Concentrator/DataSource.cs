using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Concentrator;
using Waher.Networking.XMPP.StanzaErrors;
using Waher.Things;
using Waher.Things.SourceEvents;

namespace Waher.Client.WPF.Model.Concentrator
{
	/// <summary>
	/// Represents a data source in a concentrator.
	/// </summary>
	public class DataSource : TreeNode
	{
		private readonly Dictionary<string, Node> nodes = [];
		private readonly Dictionary<string, Node> changedNodes = [];
		private readonly LinkedList<KeyValuePair<object, SourceEventMessageEventArgs>> delayedEvents = new();
		private DateTime timer = DateTime.MinValue;
		private DateTime changedTimer = DateTime.MinValue;
		private readonly string key;
		private readonly string header;
		private readonly bool hasChildSources;
		private bool subscribed = false;
		private bool outdated = false;
		private int nrRequests = 0;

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

			if (this.changedTimer > DateTime.MinValue)
			{
				MainWindow.Scheduler?.Remove(this.changedTimer);
				this.changedTimer = DateTime.MinValue;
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
				ConcentratorClient ConcentratorClient = this.Concentrator.XmppAccountNode.ConcentratorClient;

				// Node messages are not requested, as they are not shown.

				await this.GetNodes((Callback) => ConcentratorClient.GetRootNodes(FullJid, this.key, true, false,
					"en", string.Empty, string.Empty, string.Empty, Callback, null), this.RootNodesReceived);
			}
			catch (Exception ex)
			{
				this.LoadFailed(ex);
			}
		}

		private void RootNodesReceived(NodeInformation[] Nodes)
		{
			TreeNode[] Previous = this.Children;

			this.LoadingDone();
			this.children = Node.GetNodes(this, Nodes);
			this.ChildrenReceived(this, Previous);
		}

		private void LoadingDone()
		{
			if (this.loadingChildren)
			{
				this.loadingChildren = false;
				Mouse.OverrideCursor = null;
			}
		}

		private void LoadFailed(Exception ex)
		{
			MainWindow.UpdateGui(() =>
			{
				this.LoadingDone();

				if (this.IsLoaded)
					this.UpdateFailed();
				else
				{
					this.UnsubscribeFromEvents();
					this.ChildrenNotLoaded(ex.Message);
				}

				return Task.CompletedTask;
			});
		}

		/// <summary>
		/// Requests information about nodes in the data source. The information may have been collected before events received while waiting
		/// for the response were sent. Such events are therefore processed after the response, so no changes are lost. Has to be called from
		/// the GUI thread.
		/// </summary>
		/// <param name="Request">Method sending the request. The argument is the method to call when the response is received.</param>
		/// <param name="Received">Method processing the information received. Is called from the GUI thread.</param>
		internal async Task GetNodes(Func<EventHandlerAsync<NodesInformationEventArgs>, Task> Request, Action<NodeInformation[]> Received)
		{
			TaskCompletionSource<NodeInformation[]> Response = new();

			this.nrRequests++;
			try
			{
				await Request((Sender, e) =>
				{
					if (e.Ok)
						Response.TrySetResult(e.NodesInformation);
					else
						Response.TrySetException(e.StanzaError ?? new Exception("Unable to get nodes."));

					return Task.CompletedTask;
				});

				Received(await Response.Task);
			}
			finally
			{
				this.nrRequests--;
				this.ProcessDelayedEvents();
			}
		}

		/// <summary>
		/// Is called when a node in the data source, or the data source itself, has received its current set of child nodes.
		/// </summary>
		/// <param name="Parent">Parent node.</param>
		/// <param name="Previous">Previous set of child nodes.</param>
		internal void ChildrenReceived(TreeNode Parent, TreeNode[] Previous)
		{
			TreeNode[] Current = Parent.Children;
			HashSet<TreeNode> Removed = [.. Previous ?? []];
			List<TreeNode> Added = [];

			foreach (TreeNode Child in Current)
			{
				if (!Removed.Remove(Child))
					Added.Add(Child);
			}

			Parent.OnUpdated();

			this.NodesRemoved(Removed, Parent);
			this.NodesAdded(Added, Parent);

			// If nodes that were already available have loaded child nodes, these may have changed as well.

			foreach (TreeNode Child in Current)
				(Child as Node)?.Refresh();
		}

		/// <summary>
		/// Is called when the connection to the concentrator has been re-established. Changes made in the meantime have not been reported,
		/// and the subscription may have been lost. Nodes are updated once events are subscribed to again.
		/// </summary>
		internal void Reconnected()
		{
			if (this.subscribed)
			{
				this.outdated = true;
				this.SubscribeToEvents(true);
			}
		}

		/// <summary>
		/// Is called when nodes shown could not be updated, for instance because the concentrator did not respond in time. Nodes are updated
		/// when the subscription is renewed, which is done within a minute.
		/// </summary>
		internal void UpdateFailed()
		{
			if (!this.subscribed)
				return;

			DateTime Renewal = DateTime.Now.AddMinutes(1);

			this.outdated = true;

			if (this.timer > Renewal)
			{
				MainWindow.Scheduler?.Remove(this.timer);
				this.timer = MainWindow.Scheduler?.Add(Renewal, this.SubscribeToEvents, false) ?? DateTime.MinValue;
			}
		}

		private Task Refresh()
		{
			string FullJid = this.Concentrator?.FullJid;

			if (!this.loadingChildren && this.IsLoaded && !string.IsNullOrEmpty(FullJid))
				_ = this.LoadRootNodes(FullJid);

			return Task.CompletedTask;
		}

		private void AddRootNode(Node Node)
		{
			if (!this.hasChildSources && !this.loadingChildren && this.IsLoaded)
			{
				this.AddChild(Node);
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
						this.nodes[GetKey(Node2.Partition, Node2.NodeId)] = Node2;
				}
			}

			this.Concentrator?.NodesAdded(Nodes, Parent);
		}

		public void NodesRemoved(IEnumerable<TreeNode> Nodes, TreeNode Parent)
		{
			lock (this.nodes)
			{
				foreach (TreeNode Node in Nodes)
					this.RemoveNode(Node);
			}

			this.Concentrator?.NodesRemoved(Nodes, Parent);
		}

		private void RemoveNode(TreeNode Node)
		{
			if (Node is Node Node2)
			{
				string Key = GetKey(Node2.Partition, Node2.NodeId);

				if (this.nodes.TryGetValue(Key, out Node Current) && Current == Node2)
					this.nodes.Remove(Key);
			}

			TreeNode[] Children = Node.Children;
			if (Children is not null)
			{
				foreach (TreeNode Child in Children)
					this.RemoveNode(Child);
			}
		}

		private static string GetKey(string Partition, string NodeId)
		{
			return Partition + " " + NodeId;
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

			if (string.IsNullOrEmpty(FullJid))
			{
				// The concentrator is offline. Events are subscribed to again when it comes back online.

				this.outdated = true;
				return;
			}

			// Node parameters are included, to update the nodes shown. Node messages are not, as they are not shown.

			ConcentratorClient.Subscribe(FullJid, this.key, 600, SourceEventType.All, true, false, "en",
				string.Empty, string.Empty, string.Empty, (Sender, e) =>
				{
					if (!this.subscribed)
						return Task.CompletedTask;

					this.timer = MainWindow.Scheduler?.Add(DateTime.Now.AddMinutes(e.Ok ? 5 : 1), this.SubscribeToEvents, false) ?? DateTime.MinValue;

					if (!e.Ok)
						this.outdated = true;
					else if (this.outdated)
					{
						this.outdated = false;
						MainWindow.UpdateGui(this.Refresh);
					}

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
			this.outdated = false;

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
			while (this.nrRequests == 0 && this.delayedEvents.First is not null)
			{
				KeyValuePair<object, SourceEventMessageEventArgs> P = this.delayedEvents.First.Value;
				this.delayedEvents.RemoveFirst();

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
			if (this.nrRequests > 0)
			{
				// The nodes being loaded may have been listed before the event was sent. The event is processed
				// when the list has been received, so the change is not lost.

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
						Key = GetKey(NodeAdded.Partition, NodeAdded.NodeId);
						Node ParentNode = null;

						lock (this.nodes)
						{
							if (this.nodes.ContainsKey(Key))
								return Task.CompletedTask; // Already added

							if (!string.IsNullOrEmpty(NodeAdded.ParentId))
							{
								ParentKey = GetKey(NodeAdded.ParentPartition, NodeAdded.ParentId);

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
							NodeAdded.Updated, NodeAdded.Parameters, null), Node.NextOrdinal(Parent));

						if (ParentNode is null)
							this.AddRootNode(Node);
						else
							ParentNode.Add(Node);
					}
					break;

				case SourceEventType.NodeUpdated:
					if (Event is NodeUpdated NodeUpdated)
					{
						Key = GetKey(NodeUpdated.Partition, NodeUpdated.NodeId);

						lock (this.nodes)
						{
							if (!this.nodes.TryGetValue(Key, out Node))
							{
								if (string.IsNullOrEmpty(NodeUpdated.OldId))
									return Task.CompletedTask; // Parent not loaded.

								string OldKey = GetKey(NodeUpdated.Partition, NodeUpdated.OldId);
								if (!this.nodes.TryGetValue(OldKey, out Node))
									return Task.CompletedTask; // Parent not loaded.

								this.nodes.Remove(OldKey);
								this.nodes[Key] = Node;
							}
						}

						string OldId = Node.NodeId;

						Node.NodeInformation = new NodeInformation(NodeUpdated.NodeId, NodeUpdated.SourceId, NodeUpdated.Partition,
							Node.NodeInformation.NodeType, Node.NodeInformation.DisplayName, NodeUpdated.State, NodeUpdated.LocalId, NodeUpdated.LogId,
							NodeUpdated.HasChildren, NodeUpdated.ChildrenOrdered, NodeUpdated.IsReadable, NodeUpdated.IsControllable,
							NodeUpdated.HasCommands, Node.NodeInformation.Sniffable, NodeUpdated.ParentId, NodeUpdated.ParentPartition,
							NodeUpdated.Updated, NodeUpdated.Parameters, null);

						if (Node.NodeId != OldId)
						{
							Node.Parent.RenameChild(OldId, Node.NodeId, Node);
							Node.Parent.OnUpdated();
						}

						Node.OnUpdated();
					}
					break;

				case SourceEventType.NodeRemoved:
					if (Event is NodeRemoved NodeRemoved)
					{
						Key = GetKey(NodeRemoved.Partition, NodeRemoved.NodeId);

						lock (this.nodes)
						{
							if (!this.nodes.TryGetValue(Key, out Node))
								return Task.CompletedTask; // Parent not loaded.
						}

						Node.Parent.RemoveChild(Node);
						this.NodesRemoved([Node], Node.Parent);
					}
					break;

				case SourceEventType.NodeStatusChanged:
					if (Event is NodeStatusChanged NodeStatusChanged)
					{
						Key = GetKey(NodeStatusChanged.Partition, NodeStatusChanged.NodeId);

						lock (this.nodes)
						{
							if (!this.nodes.TryGetValue(Key, out Node))
								return Task.CompletedTask; // Parent not loaded.
						}

						// The event does not contain the parameters of the node, even though the state may be shown as a parameter.
						// The Local ID and the Log ID are normally also not available in the event.

						if (Node.NodeInformation.NodeState != NodeStatusChanged.State)
							this.UpdateParameters(Key, Node);

						Node.NodeInformation = new NodeInformation(NodeStatusChanged.NodeId, NodeStatusChanged.SourceId, NodeStatusChanged.Partition,
							Node.NodeInformation.NodeType, Node.NodeInformation.DisplayName, NodeStatusChanged.State, Node.NodeInformation.LocalId, Node.NodeInformation.LogId,
							Node.NodeInformation.HasChildren, Node.NodeInformation.ChildrenOrdered, Node.NodeInformation.IsReadable, Node.NodeInformation.IsControllable,
							Node.NodeInformation.HasCommands, Node.NodeInformation.Sniffable, Node.NodeInformation.ParentId, Node.NodeInformation.ParentPartition,
							Node.NodeInformation.LastChanged, Node.NodeInformation.ParameterList, null);

						Node.OnUpdated();
					}
					break;

				case SourceEventType.NodeMovedUp:
					if (Event is NodeMovedUp NodeMovedUp)
					{
						Key = GetKey(NodeMovedUp.Partition, NodeMovedUp.NodeId);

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
						Key = GetKey(NodeMovedDown.Partition, NodeMovedDown.NodeId);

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

		/// <summary>
		/// Updates the parameters of a node, from the concentrator. Changes made during half a second are combined into one request.
		/// </summary>
		/// <param name="Key">Key of node.</param>
		/// <param name="Node">Node</param>
		private void UpdateParameters(string Key, Node Node)
		{
			this.changedNodes[Key] = Node;

			if (this.changedTimer == DateTime.MinValue)
			{
				this.changedTimer = MainWindow.Scheduler?.Add(DateTime.Now.AddMilliseconds(500), (_) => MainWindow.UpdateGui(() =>
				{
					_ = this.GetParameters();
					return Task.CompletedTask;
				}), null) ?? DateTime.MinValue;
			}
		}

		private Task GetParameters()
		{
			List<IThingReference> References = [];

			foreach (Node Node in this.changedNodes.Values)
				References.Add(Node.NodeInformation);

			this.changedNodes.Clear();
			this.changedTimer = DateTime.MinValue;

			return this.GetParameters([.. References]);
		}

		private async Task GetParameters(IThingReference[] References)
		{
			try
			{
				string FullJid = this.Concentrator?.FullJid;
				ConcentratorClient ConcentratorClient = this.Concentrator?.XmppAccountNode?.ConcentratorClient;

				lock (this.nodes)
				{
					References = Array.FindAll(References, (Reference) => this.nodes.ContainsKey(GetKey(Reference.Partition, Reference.NodeId)));
				}

				if (References.Length == 0 || ConcentratorClient is null || string.IsNullOrEmpty(FullJid))
					return;

				await this.GetNodes((Callback) => ConcentratorClient.GetNodes(FullJid, References, true, false,
					"en", string.Empty, string.Empty, string.Empty, Callback, null), this.ParametersReceived);
			}
			catch (Exception ex) when (ex is ItemNotFoundException || ex is InternalServerErrorException)
			{
				// If one of the nodes has just been removed, or cannot be read, none is returned. The others are requested again, in smaller groups.

				int c = References.Length / 2;

				if (c > 0)
				{
					await this.GetParameters(References[..c]);
					await this.GetParameters(References[c..]);
				}
				else if (ex is InternalServerErrorException)
					Log.Exception(ex, References[0].NodeId);
			}
			catch (StanzaWaitExceptionException)
			{
				this.UpdateFailed();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private void ParametersReceived(NodeInformation[] Nodes)
		{
			foreach (NodeInformation Information in Nodes)
			{
				Node Node;

				lock (this.nodes)
				{
					if (!this.nodes.TryGetValue(GetKey(Information.Partition, Information.NodeId), out Node))
						continue;
				}

				Node.NodeInformation = Information;
				Node.OnUpdated();
			}
		}

	}
}
