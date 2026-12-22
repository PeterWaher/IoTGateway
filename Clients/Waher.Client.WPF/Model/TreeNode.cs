using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml;
using Waher.Content.Markdown;
using Waher.Events;
using Waher.Networking.Sniffers;
using Waher.Networking.XMPP.DataForms;
using Waher.Networking.XMPP.Sensor;
using Waher.Things.DisplayableParameters;

namespace Waher.Client.WPF.Model
{
	/// <summary>
	/// Abstract base class for tree nodes in the connection view.
	/// </summary>
	/// <remarks>
	/// Abstract base class for tree nodes in the connection view.
	/// </remarks>
	/// <param name="Parent">Parent node.</param>
	public abstract class TreeNode(TreeNode Parent) : SelectableItem, IDisposable
	{
		private static readonly string[] shownProperties =
		[
			nameof(Header),
			nameof(ToolTip),
			nameof(TypeName),
			nameof(ImageResource),
			nameof(ImageResourceVisibility),
			nameof(ImageResource2),
			nameof(ImageResource2Visibility),
			Binding.IndexerName
		];

		private readonly TreeNode parent = Parent;
		protected DisplayableParameters parameters = null;
		protected SortedDictionary<string, TreeNode> children = null;
		private ObservableCollection<TreeNode> shownChildren = null;
		private object tag = null;
		private bool expanded = false;

		/// <summary>
		/// Key in parent child collection.
		/// </summary>
		public abstract string Key { get; }

		/// <summary>
		/// If the node has child nodes or not. If null, the state is undefined, and might need to be checked by consulting with the
		/// back-end service corresponding to the node.
		/// </summary>
		public bool? HasChildren
		{
			get
			{
				SortedDictionary<string, TreeNode> ByKey = this.children;
				if (ByKey is null)
					return null;

				lock (ByKey)
				{
					return ByKey.Count > 0;
				}
			}
		}

		/// <summary>
		/// Children of the node. If null, children are not loaded.
		/// </summary>
		public TreeNode[] Children
		{
			get
			{
				SortedDictionary<string, TreeNode> ByKey = this.children;
				if (ByKey is null)
					return null;

				TreeNode[] Children;

				lock (ByKey)
				{
					Children = new TreeNode[ByKey.Count];
					ByKey.Values.CopyTo(Children, 0);
				}

				this.ChildOrder(Children);

				return Children;
			}
		}

		/// <summary>
		/// Children of the node, as shown in the GUI. The same collection is used as long as the node exists. When
		/// <see cref="UpdateView"/> is called, only the changes are made to it. Child nodes that are not affected by the
		/// changes are therefore not redrawn, and keep their selection and position. The collection is only available
		/// on the GUI thread. If null, children are not loaded.
		/// </summary>
		public ObservableCollection<TreeNode> ShownChildren
		{
			get
			{
				if (this.shownChildren is null)
				{
					TreeNode[] Children = this.Children;
					if (Children is not null)
						this.shownChildren = new ObservableCollection<TreeNode>(Children);
				}

				return this.shownChildren;
			}
		}

		/// <summary>
		/// Updates the parts of the GUI showing the node, after the node or its set of children has been updated. Has to be
		/// called from the GUI thread.
		/// </summary>
		public void UpdateView()
		{
			if (this.IsShown)
				this.LoadShownChildren();

			this.UpdateShownChildren();
			this.RaisePropertyChanged(shownProperties);
		}

		/// <summary>
		/// If the node is shown in the tree, i.e. if all its ancestors are expanded.
		/// </summary>
		private bool IsShown
		{
			get
			{
				TreeNode Loop = this.parent;

				while (Loop is not null && Loop.expanded)
					Loop = Loop.parent;

				return Loop is null;
			}
		}

		/// <summary>
		/// If the node is part of the tree. Nodes that have been removed, or unloaded, may still receive responses to requests made
		/// before.
		/// </summary>
		protected bool IsInTree
		{
			get
			{
				TreeNode Loop = this;

				while (Loop.parent is not null)
				{
					if (!Loop.parent.TryGetChild(Loop.Key, out TreeNode Child) || Child != Loop)
						return false;

					Loop = Loop.parent;
				}

				return true;
			}
		}

		/// <summary>
		/// Loads children that are shown, but that have not been loaded. This can be the case if they were unloaded when an ancestor
		/// was collapsed, or if it was not possible to load them before, for instance because the device was offline.
		/// </summary>
		private void LoadShownChildren()
		{
			if (!this.IsLoaded)
			{
				if ((this.expanded || this.IsSelected) && !this.LoadingFailed)
				{
					Cursor Cursor = Mouse.OverrideCursor;

					this.LoadChildren();

					Mouse.OverrideCursor = Cursor;  // The user is not waiting for the nodes.
				}
			}
			else if (this.expanded)
			{
				TreeNode[] Children = this.Children;

				if (Children is not null)
				{
					foreach (TreeNode Child in Children)
						Child.LoadShownChildren();
				}
			}
		}

		private void UpdateShownChildren()
		{
			if (this.shownChildren is null)
			{
				if (this.children is not null)
					this.RaisePropertyChanged(nameof(this.ShownChildren));

				return;
			}

			TreeNode[] Children = this.Children ?? [];
			int i = 0;
			int c = Children.Length;

			if (this.shownChildren.Count == c)
			{
				while (i < c && this.shownChildren[i] == Children[i])
					i++;

				if (i == c)
					return;     // No changes
			}

			HashSet<TreeNode> Current = new(Children);
			HashSet<TreeNode> Shown = new(this.shownChildren);

			// New nodes are inserted before old nodes are removed. If a selected node is replaced, the selection moves
			// directly to the new node.

			i = 0;

			foreach (TreeNode Child in Children)
			{
				while (i < this.shownChildren.Count && !Current.Contains(this.shownChildren[i]))
					i++;

				if (i >= this.shownChildren.Count || this.shownChildren[i] != Child)
				{
					if (Shown.Contains(Child))
						this.shownChildren.Move(this.shownChildren.IndexOf(Child), i);
					else
						this.shownChildren.Insert(i, Child);
				}

				i++;
			}

			for (i = this.shownChildren.Count - 1; i >= 0; i--)
			{
				if (!Current.Contains(this.shownChildren[i]))
					this.shownChildren.RemoveAt(i);
			}
		}

		/// <summary>
		/// Orders children before they are presented.
		/// </summary>
		/// <param name="Children">Available children.</param>
		protected virtual void ChildOrder(TreeNode[] Children)
		{
			// Leave default order (by Node ID).
		}

		/// <summary>
		/// Tries to get the child node corresponding to a given key.
		/// </summary>
		/// <param name="ChildKey">Child Key</param>
		/// <param name="Child">Child, if found, or null otherwise.</param>
		/// <returns>If a child with the given key was found.</returns>
		public bool TryGetChild(string ChildKey, [NotNullWhen(true)] out TreeNode Child)
		{
			SortedDictionary<string, TreeNode> ByKey = this.children;
			if (ByKey is null)
			{
				Child = null;
				return false;
			}

			lock (ByKey)
			{
				return ByKey.TryGetValue(ChildKey, out Child);
			}
		}

		/// <summary>
		/// Parent node. May be null if a root node.
		/// </summary>
		public TreeNode Parent => this.parent;

		/// <summary>
		/// Object tagged to the node.
		/// </summary>
		public object Tag
		{
			get => this.tag;
			set => this.tag = value;
		}

		/// <summary>
		/// Tree Node header text.
		/// </summary>
		public abstract string Header { get; }

		/// <summary>
		/// Disposes of the node and its resources.
		/// </summary>
		public virtual void Dispose()
		{
		}

		/// <summary>
		/// Saves the object to a file.
		/// </summary>
		/// <param name="Output">Output</param>
		public abstract void Write(XmlWriter Output);

		/// <summary>
		/// Image resource for the node.
		/// </summary>
		public abstract ImageSource ImageResource { get; }

		/// <summary>
		/// If the second image resource is visible or not.
		/// </summary>
		public virtual Visibility ImageResourceVisibility => Visibility.Visible;

		/// <summary>
		/// Secondary image resource for the node.
		/// </summary>
		public virtual ImageSource ImageResource2 => null;

		/// <summary>
		/// If the second image resource is visible or not.
		/// </summary>
		public virtual Visibility ImageResource2Visibility => Visibility.Hidden;

		/// <summary>
		/// Tool Tip for node.
		/// </summary>
		public abstract string ToolTip { get; }

		/// <summary>
		/// Node Type Name.
		/// </summary>
		public abstract string TypeName { get; }

		/// <summary>
		/// Gets a displayable parameter value.
		/// </summary>
		/// <param name="DisplayableParameter">Name of displayable parameter.</param>
		/// <returns>Parameter value, if exists, or <see cref="string.Empty"/> if not.</returns>
		public virtual string this[string DisplayableParameter]
		{
			get
			{
				if (this.parameters is not null)
					return this.parameters[DisplayableParameter];
				else
					return string.Empty;
			}
		}

		public virtual void Add(params Parameter[] Parameters)
		{
			if (this.parameters is null)
				this.parameters = new DisplayableParameters(Parameters);
			else
				this.parameters.AddRange(Parameters);
		}

		/// <summary>
		/// Gets available displayable parameters.
		/// </summary>
		public virtual DisplayableParameters DisplayableParameters => this.parameters;

		/// <summary>
		/// Raised when the node has been updated. The sender argument will contain a reference to the node.
		/// </summary>
		public event EventHandler<SelectableItemEventArgs> Updated = null;

		/// <summary>
		/// Raises the <see cref="Updated"/> event.
		/// </summary>
		public virtual void OnUpdated()
		{
			this.Raise(this.Updated);
		}

		/// <summary>
		/// If the node is expanded.
		/// </summary>
		public bool IsExpanded
		{
			get => this.expanded;
			set
			{
				if (this.expanded != value)
				{
					this.expanded = value;
					this.RaisePropertyChanged(nameof(this.IsExpanded), nameof(this.ImageResource));

					if (this.expanded)
						this.OnExpanded();
					else
						this.OnCollapsed();
				}
			}
		}

		/// <summary>
		/// Event raised when the node has been expanded.
		/// </summary>
		public event EventHandler<SelectableItemEventArgs> Expanded = null;

		/// <summary>
		/// Event raised when the node has been collapsed.
		/// </summary>
		public event EventHandler<SelectableItemEventArgs> Collapsed = null;

		/// <summary>
		/// Raises the <see cref="Expanded"/> event.
		/// </summary>
		protected virtual void OnExpanded()
		{
			this.LoadChildren();

			if (this.IsShown)
				this.LoadShownChildren();

			this.Raise(this.Expanded);
		}

		/// <summary>
		/// Raises the <see cref="Selected"/> event.
		/// </summary>
		protected override void OnSelected()
		{
			this.LoadChildren();
			base.OnSelected();
		}

		protected virtual bool IsLoaded
		{
			get
			{
				SortedDictionary<string, TreeNode> ByKey = this.children;
				if (ByKey is null)
					return true;

				lock (ByKey)
				{
					return ByKey.Count != 1 || !ByKey.TryGetValue(string.Empty, out TreeNode Child) || Child is not Loading;
				}
			}
		}

		/// <summary>
		/// If the last attempt to load the child nodes failed.
		/// </summary>
		private bool LoadingFailed => this.TryGetChild(string.Empty, out TreeNode Child) && Child is Loading Loading && Loading.ErrorMessage is not null;

		/// <summary>
		/// Method is called to make sure children are loaded.
		/// </summary>
		protected virtual void LoadChildren()
		{
			// Do nothing by default.
		}

		/// <summary>
		/// Shows that the child nodes are being loaded, if a previous attempt to load them failed.
		/// </summary>
		protected void ChildrenLoading()
		{
			if (this.LoadingFailed)
			{
				this.children = new SortedDictionary<string, TreeNode>()
				{
					{ string.Empty, new Loading(this) }
				};

				this.OnUpdated();
			}
		}

		/// <summary>
		/// Makes sure loading of child nodes is attempted again, in all parts of the tree under the node where it has failed. Is called
		/// when the reason for the failure may have been removed. Has to be called from the GUI thread.
		/// </summary>
		protected void RetryLoading()
		{
			if (this.LoadingFailed)
				this.ChildrenLoading();
			else
			{
				TreeNode[] Children = this.Children;

				if (Children is not null)
				{
					foreach (TreeNode Child in Children)
						Child.RetryLoading();
				}
			}
		}

		/// <summary>
		/// Shows that the child nodes could not be loaded. Loading is not repeated automatically, only when the node
		/// is expanded or selected again.
		/// </summary>
		/// <param name="ErrorMessage">Error message.</param>
		protected void ChildrenNotLoaded(string ErrorMessage)
		{
			if (string.IsNullOrEmpty(ErrorMessage))
				ErrorMessage = "Unknown error.";

			this.children = new SortedDictionary<string, TreeNode>()
			{
				{ string.Empty, new Loading(this, ErrorMessage) }
			};

			this.OnUpdated();
		}

		/// <summary>
		/// Method is called to notify children can be unloaded.
		/// </summary>
		protected virtual void UnloadChildren()
		{
			// Do nothing by default.
		}

		/// <summary>
		/// Method is called to notify grandchildren can be unloaded.
		/// </summary>
		protected virtual void UnloadGrandchildren()
		{
			TreeNode[] Children = this.Children;

			if (Children is not null)
			{
				foreach (TreeNode Node in Children)
					Node.UnloadChildren();
			}
		}

		/// <summary>
		/// Raises the <see cref="Collapsed"/> event.
		/// </summary>
		protected virtual void OnCollapsed()
		{
			this.UnloadGrandchildren();
			this.Raise(this.Collapsed);
		}

		/// <summary>
		/// If children can be added to the node.
		/// </summary>
		public abstract bool CanAddChildren { get; }

		/// <summary>
		/// Is called when the user wants to add a node to the current node.
		/// </summary>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual void Add()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// If the node can be deleted.
		/// </summary>
		public abstract bool CanDelete { get; }

		/// <summary>
		/// If the node provides a custom delete question.
		/// </summary>
		public virtual bool CustomDeleteQuestion => false;

		/// <summary>
		/// Method called when a node is to be deleted.
		/// </summary>
		/// <param name="Parent">Parent node.</param>
		/// <param name="OnDeleted">Method called when node has been successfully deleted.</param>
		public virtual Task Delete(TreeNode Parent, EventHandler<SelectableItemEventArgs> OnDeleted)
		{
			Parent?.RemoveChild(this);
			OnDeleted.Raise(this, new SelectableItemEventArgs(this));
			return Task.CompletedTask;
		}

		/// <summary>
		/// If the node can be edited.
		/// </summary>
		public abstract bool CanEdit { get; }

		/// <summary>
		/// Is called when the user wants to edit a node.
		/// </summary>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual void Edit()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// If the node can be moved up.
		/// </summary>
		public virtual bool CanMoveUp => false;

		/// <summary>
		/// Is called when the user wants to move a node up.
		/// </summary>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual void MoveUp()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// If the node can be moved down.
		/// </summary>
		public virtual bool CanMoveDown => false;

		/// <summary>
		/// Is called when the user wants to move a node down.
		/// </summary>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual void MoveDown()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// If node can be copied to clipboard.
		/// </summary>
		public virtual bool CanCopy => false;

		/// <summary>
		/// Is called when the user wants to copy the node to the clipboard.
		/// </summary>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual void Copy()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// If node can be pasted to, from the clipboard.
		/// </summary>
		public virtual bool CanPaste => false;

		/// <summary>
		/// Is called when the user wants to paste data from the clipboard to the node.
		/// </summary>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual void Paste()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// If the node can be recycled.
		/// </summary>
		public abstract bool CanRecycle { get; }

		/// <summary>
		/// Is called when the user wants to recycle the node.
		/// </summary>
		/// <param name="Window">Window</param>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual Task Recycle(MainWindow Window)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Gets the set of child nodes that have been loaded. If there is none, an empty set is created. All threads calling the
		/// method at the same time get the same set.
		/// </summary>
		/// <returns>Child nodes, by key.</returns>
		protected SortedDictionary<string, TreeNode> GetOrCreateChildren()
		{
			SortedDictionary<string, TreeNode> ByKey = this.children;
			if (ByKey is not null)
				return ByKey;

			ByKey = [];

			return Interlocked.CompareExchange(ref this.children, ByKey, null) ?? ByKey;
		}

		/// <summary>
		/// Adds a child node to the set of child nodes that have been loaded.
		/// </summary>
		/// <param name="Node">Child node.</param>
		protected void AddChild(TreeNode Node)
		{
			SortedDictionary<string, TreeNode> ByKey = this.GetOrCreateChildren();

			lock (ByKey)
			{
				ByKey[Node.Key] = Node;
			}
		}

		/// <summary>
		/// Removes a child node.
		/// </summary>
		/// <param name="Node">Child node.</param>
		/// <returns>If the node was found and removed.</returns>
		public virtual bool RemoveChild(TreeNode Node)
		{
			SortedDictionary<string, TreeNode> ByKey = this.children;
			if (ByKey is null)
				return false;

			lock (ByKey)
			{
				// Another node may be using the key, if the node has been replaced.

				return ByKey.TryGetValue(Node.Key, out TreeNode Child) && Child == Node && ByKey.Remove(Node.Key);
			}
		}

		internal void RenameChild(string OldKey, string NewKey, TreeNode Node)
		{
			SortedDictionary<string, TreeNode> ByKey = this.children;
			if (ByKey is null)
				return;

			lock (ByKey)
			{
				if (ByKey.TryGetValue(OldKey, out TreeNode Child) && Child == Node)
				{
					ByKey.Remove(OldKey);
					ByKey[NewKey] = Node;
				}
			}
		}

		/// <summary>
		/// Moves a child node up, if possible.
		/// </summary>
		/// <param name="Node">Child node.</param>
		/// <returns>If node was possible to move up.</returns>
		public virtual bool MoveUp(TreeNode Node)
		{
			return false;
		}

		/// <summary>
		/// Moves a child node down, if possible.
		/// </summary>
		/// <param name="Node">Child node.</param>
		/// <returns>If node was possible to move down.</returns>
		public virtual bool MoveDown(TreeNode Node)
		{
			return false;
		}

		/// <summary>
		/// If the node can be sniffed.
		/// </summary>
		public virtual bool IsSniffable => false;

		/// <summary>
		/// Adds a sniffer to the node.
		/// </summary>
		/// <param name="Sniffer">Sniffer object.</param>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual void AddSniffer(ISniffer Sniffer)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Removes a sniffer from the node.
		/// </summary>
		/// <param name="Sniffer">Sniffer object.</param>
		/// <returns>If the sniffer was found and removed.</returns>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual Task<bool> RemoveSniffer(ISniffer Sniffer)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// If it's possible to chat with the node.
		/// </summary>
		public virtual bool CanChat => false;

		/// <summary>
		/// Sends a chat message.
		/// </summary>
		/// <param name="Message">Text message to send.</param>
		/// <param name="ThreadId">Thread ID for the messge.</param>
		/// <param name="Markdown">Markdown document, if any, or null if plain text.</param>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual Task SendChatMessage(string Message, string ThreadId, MarkdownDocument Markdown)
		{
			MainWindow.ErrorBox("You are not allowed to chat with this entity.");
			return Task.CompletedTask;
		}

		/// <summary>
		/// Is called when the node has been added to the main window.
		/// </summary>
		/// <param name="Window">Window</param>
		public virtual void Added(MainWindow Window)
		{
		}

		/// <summary>
		/// Is called when the node has been removed from the main window.
		/// </summary>
		/// <param name="Window">Window</param>
		public virtual void Removed(MainWindow Window)
		{
		}

		/// <summary>
		/// If it's possible to read sensor data from the node.
		/// </summary>
		public virtual bool CanReadSensorData => false;

		/// <summary>
		/// If it's possible to subscribe to sensor data from the node.
		/// </summary>
		public virtual bool CanSubscribeToSensorData => false;

		/// <summary>
		/// Starts readout of momentary sensor data values.
		/// </summary>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual Task<SensorDataClientRequest> StartSensorDataMomentaryReadout()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Starts readout of all sensor data values.
		/// </summary>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual Task<SensorDataClientRequest> StartSensorDataFullReadout()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Starts subscription of momentary sensor data values.
		/// </summary>
		/// <param name="Rules">Any rules to apply.</param>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual Task<SensorDataSubscriptionRequest> SubscribeSensorDataMomentaryReadout(FieldSubscriptionRule[] Rules)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// If it's possible to configure control parameters on the node.
		/// </summary>
		public virtual bool CanConfigure => false;

		/// <summary>
		/// Starts configuration of the node.
		/// </summary>
		public virtual async void Configure()
		{
			try
			{
				Mouse.OverrideCursor = Cursors.Wait;

				await this.GetConfigurationForm((Sender, e2) =>
				{
					if (e2.Ok && e2.Form is not null)
						MainWindow.currentInstance!.ShowDataForm(e2.Form);
					else
						MainWindow.ErrorBox(string.IsNullOrEmpty(e2.ErrorText) ? "Unable to get parameters." : e2.ErrorText);

					return Task.CompletedTask;
				}, null);
			}
			catch (Exception ex)
			{
				ex = Log.UnnestException(ex);
				Log.Exception(ex);
				MainWindow.ErrorBox(ex.Message);
			}
		}

		/// <summary>
		/// Gets the configuration form for the node.
		/// </summary>
		/// <param name="Callback">Method called when form is returned or when operation fails.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		/// <exception cref="NotSupportedException">If the feature is not supported by the node.</exception>
		public virtual Task GetConfigurationForm(EventHandlerAsync<DataFormEventArgs> Callback, object State)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// If it's possible to search for data on the node.
		/// </summary>
		public virtual bool CanSearch => false;

		/// <summary>
		/// Performs a search on the node.
		/// </summary>
		public virtual void Search() => throw new NotSupportedException();

		/// <summary>
		/// Adds context sensitive menu items to a context menu.
		/// </summary>
		/// <param name="CurrentGroup">Current group.</param>
		/// <param name="Menu">Menu being built.</param>
		public virtual void AddContexMenuItems(ref string CurrentGroup, ContextMenu Menu)
		{
			if (this.CanAddChildren)
			{
				CurrentGroup = "Edit";
				Menu.Items.Add(new MenuItem()
				{
					Header = "_Add...",
					IsEnabled = true,
					Command = MainWindow.Add,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/Add.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanDelete)
			{
				CurrentGroup = "Edit";
				Menu.Items.Add(new MenuItem()
				{
					Header = "_Delete...",
					IsEnabled = true,
					Command = MainWindow.Delete,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/delete_32_h.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanMoveUp)
			{
				CurrentGroup = "Edit";
				Menu.Items.Add(new MenuItem()
				{
					Header = "Move _Up",
					IsEnabled = true,
					Command = MainWindow.MoveUp,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/move-up-16.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanMoveDown)
			{
				CurrentGroup = "Edit";
				Menu.Items.Add(new MenuItem()
				{
					Header = "Move Do_wn",
					IsEnabled = true,
					Command = MainWindow.MoveDown,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/move-down-16.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanCopy)
			{
				CurrentGroup = "Edit";
				Menu.Items.Add(new MenuItem()
				{
					Header = "_Copy",
					IsEnabled = true,
					Command = MainWindow.Copy,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/Amitjakhu-Drip-Copy.16.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanPaste)
			{
				CurrentGroup = "Edit";
				Menu.Items.Add(new MenuItem()
				{
					Header = "_Paste",
					IsEnabled = true,
					Command = MainWindow.Paste,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/Amitjakhu-Drip-Clipboard.16.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanRecycle)
			{
				GroupSeparator(ref CurrentGroup, "Connection", Menu);
				Menu.Items.Add(new MenuItem()
				{
					Header = "_Refresh",
					IsEnabled = true,
					Command = MainWindow.Refresh,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/refresh_document_16_h.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.IsSniffable)
			{
				GroupSeparator(ref CurrentGroup, "Connection", Menu);
				Menu.Items.Add(new MenuItem()
				{
					Header = "_Sniff...",
					IsEnabled = true,
					Command = MainWindow.Sniff,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/Spy-icon.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanChat)
			{
				GroupSeparator(ref CurrentGroup, "Communication", Menu);
				Menu.Items.Add(new MenuItem()
				{
					Header = "C_hat...",
					IsEnabled = true,
					Command = MainWindow.Chat,
					Icon = new Image()
					{
						Source = XmppAccountNode.chatBubble,
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanReadSensorData)
			{
				GroupSeparator(ref CurrentGroup, "Communication", Menu);
				Menu.Items.Add(new MenuItem()
				{
					Header = "Read _Momentary Values...",
					IsEnabled = true,
					Command = MainWindow.ReadMomentary,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/history_16_h.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});

				Menu.Items.Add(new MenuItem()
				{
					Header = "Read _Detailed Values...",
					IsEnabled = true,
					Command = MainWindow.ReadDetailed,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/print_preview_lined_16_h.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanSubscribeToSensorData)
			{
				GroupSeparator(ref CurrentGroup, "Communication", Menu);
				Menu.Items.Add(new MenuItem()
				{
					Header = "Su_bscribe to Momentary Values...",
					IsEnabled = true,
					Command = MainWindow.SubscribeToMomentary,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/rss-feed-icon_16.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanConfigure)
			{
				GroupSeparator(ref CurrentGroup, "Communication", Menu);
				Menu.Items.Add(new MenuItem()
				{
					Header = "Configure _Parameters...",
					IsEnabled = true,
					Command = MainWindow.Configure,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/Settings-icon_16.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			if (this.CanSearch)
			{
				GroupSeparator(ref CurrentGroup, "Database", Menu);
				Menu.Items.Add(new MenuItem()
				{
					Header = "_Search",
					IsEnabled = true,
					Command = MainWindow.Search,
					Icon = new Image()
					{
						Source = new BitmapImage(new Uri("../Graphics/search_16_h.png", UriKind.Relative)),
						Width = 16,
						Height = 16
					}
				});
			}

			TreeNode Loop = this;
			while (Loop is not null)
			{
				if (Loop is IMenuAggregator MenuAggregator)
					MenuAggregator.AddContexMenuItems(this, ref CurrentGroup, Menu);

				Loop = Loop.parent;
			}
		}

		protected static void GroupSeparator(ref string CurrentGroup, string Group, ContextMenu Menu)
		{
			if (CurrentGroup != Group)
			{
				if (!string.IsNullOrEmpty(CurrentGroup))
					Menu.Items.Add(new Separator());

				CurrentGroup = Group;
			}
		}

		/// <summary>
		/// Method called when selection has been changed.
		/// </summary>
		public virtual void SelectionChanged()
		{
			// Do nothing by default.
		}

		/// <summary>
		/// Method called when the view has been closed.
		/// </summary>
		public virtual void ViewClosed()
		{
			// Do nothing by default.
		}

	}
}
