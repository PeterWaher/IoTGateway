using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using Waher.Client.WPF.Model;
using Waher.Client.WPF.Dialogs;
using Waher.Client.WPF.Controls.Sniffers;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP;
using Waher.Things.DisplayableParameters;
using System.Threading.Tasks;

namespace Waher.Client.WPF.Controls
{
	/// <summary>
	/// Interaction logic for ConnectionView.xaml
	/// </summary>
	public partial class ConnectionView : UserControl, ITabView
	{
		private readonly Dictionary<string, GridViewColumn> parameterColumns = [];
		private readonly Dictionary<GridViewColumn, double> adjustedWidths = [];
		private readonly HashSet<TreeNode> updatedNodes = [];
		private readonly object updateSynch = new();
		private string fileName = string.Empty;
		private string status = string.Empty;
		private Connections connections;
		private TreeNode selectedNode = null;
		private TreeNode listNode = null;
		private DateTime updateTimer = DateTime.MinValue;
		private DateTime statusTimer = DateTime.MinValue;
		private bool changingList = false;

		public ConnectionView()
		{
			this.InitializeComponent();
		}

		public void Load(MainWindow Owner)
		{
			this.connections = new Connections(Owner);
		}

		public void Dispose()
		{
			this.connections.New();
		}

		public MainWindow MainWindow
		{
			get { return MainWindow.FindWindow(this); }
		}

		public Connections Connections => this.connections;

		public string FileName
		{
			get => this.fileName;
			set
			{
				this.fileName = value;
				if (string.IsNullOrEmpty(this.fileName))
					this.MainWindow!.Title = MainWindow.WindowTitle;
				else
					this.MainWindow!.Title = this.fileName + " - " + MainWindow.WindowTitle;
			}
		}

		private void ConnectionTree_SelectedItemChanged(object Sender, RoutedPropertyChangedEventArgs<object> e)
		{
			TreeNode Node = this.ConnectionTree.SelectedItem as TreeNode;

			this.ShowChildren(Node);
			this.SelectNode(Node);
		}

		/// <summary>
		/// Lists the children of a node. The list shows the same collection of nodes as the tree, and is updated together with it.
		/// If the node has no children, the node itself is listed, so its parameters are shown.
		/// </summary>
		/// <param name="Node">Node to show, or null if the list should be empty.</param>
		private void ShowChildren(TreeNode Node)
		{
			if (this.listNode != Node)
			{
				this.listNode = Node;
				this.UpdateList();
			}
		}

		/// <summary>
		/// Updates the list, after another node has been selected in the tree, or after the selected node, or its set of children,
		/// has been updated.
		/// </summary>
		private void UpdateList()
		{
			TreeNode[] Nodes = this.listNode?.Children ?? [];
			IEnumerable<TreeNode> Source = null;

			if (Nodes.Length > 0)
				Source = this.listNode.ShownChildren;
			else if (this.listNode is not null)
			{
				Nodes = [this.listNode];

				if (this.ConnectionListView.ItemsSource is TreeNode[] Listed && Listed[0] == this.listNode)
					Source = Listed;
				else
					Source = Nodes;
			}

			if (this.ConnectionListView.ItemsSource != Source)
			{
				this.changingList = true;
				try
				{
					this.ConnectionListView.ItemsSource = null;

					if (this.ConnectionListView.View is GridView GridView)
					{
						foreach (GridViewColumn Column in this.parameterColumns.Values)
							GridView.Columns.Remove(Column);
					}

					this.parameterColumns.Clear();

					this.ResetWidth(this.NodeColumn);
					this.ResetWidth(this.TypeColumn);
					this.adjustedWidths.Clear();

					this.ConnectionListView.ItemsSource = Source;
				}
				finally
				{
					this.changingList = false;
				}
			}

			this.UpdateColumns(Nodes);
		}

		/// <summary>
		/// Makes sure the list has columns for all displayable parameters of a set of nodes, and that the columns are
		/// sufficiently wide.
		/// </summary>
		/// <param name="Nodes">Nodes shown in the list.</param>
		private void UpdateColumns(params TreeNode[] Nodes)
		{
			if (this.ConnectionListView.View is not GridView GridView)
				return;

			Dictionary<GridViewColumn, string> LongestTexts = [];

			foreach (TreeNode Node in Nodes)
			{
				CheckLongest(LongestTexts, this.NodeColumn, Node.Header);
				CheckLongest(LongestTexts, this.TypeColumn, Node.TypeName);

				DisplayableParameters Parameters = Node.DisplayableParameters;
				if (Parameters is null)
					continue;

				GridViewColumn Previous = null;

				foreach (Parameter P in Parameters.Ordered)
				{
					if (P.Id == "NodeId" || P.Id == "Type")
						continue;

					if (!this.parameterColumns.TryGetValue(P.Id, out GridViewColumn Column))
					{
						// The ID of the parameter can contain characters that have special meaning in a property path. It is
						// therefore passed on as an argument to the path.

						Column = new()
						{
							Header = P.Name,
							Width = double.NaN,
							DisplayMemberBinding = new Binding()
							{
								Path = new PropertyPath("[(0)]", P.Id),
								Mode = BindingMode.OneWay
							}
						};

						int Index = Previous is null ? GridView.Columns.Count - this.parameterColumns.Count : GridView.Columns.IndexOf(Previous) + 1;

						GridView.Columns.Insert(Index, Column);
						this.parameterColumns[P.Id] = Column;
					}

					CheckLongest(LongestTexts, Column, Node[P.Id]);
					Previous = Column;
				}
			}

			if (LongestTexts.Count > 0)
			{
				// Columns first adjust their widths by themselves, when the list is laid out, but only to their headers and to the
				// first nodes shown.

				this.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
				{
					foreach (KeyValuePair<GridViewColumn, string> P in LongestTexts)
						this.AdjustWidth(P.Key, P.Value);
				}));
			}
		}

		private static void CheckLongest(Dictionary<GridViewColumn, string> LongestTexts, GridViewColumn Column, string Text)
		{
			if (!string.IsNullOrEmpty(Text) &&
				(!LongestTexts.TryGetValue(Column, out string Longest) || Text.Length > Longest.Length))
			{
				LongestTexts[Column] = Text;
			}
		}

		/// <summary>
		/// Makes sure a text fits in a column, unless the user has set the width of the column.
		/// </summary>
		/// <param name="Column">Column</param>
		/// <param name="Text">Text to be shown in the column.</param>
		private void AdjustWidth(GridViewColumn Column, string Text)
		{
			if (Column.ActualWidth == 0 || !this.IsAutomatic(Column))
				return;     // Column has not been laid out, or has a width set by the user.

			double FontSize = this.ConnectionListView.FontSize;
			double Width = 12;     // Cells have a margin of 6 on each side.

			if (Column == this.NodeColumn)
				Width += 39;    // Icons

			if (Width + Text.Length * FontSize <= Column.ActualWidth)
				return;

			Typeface Typeface = new(this.ConnectionListView.FontFamily, this.ConnectionListView.FontStyle,
				this.ConnectionListView.FontWeight, this.ConnectionListView.FontStretch);

			FormattedText FormattedText = new(Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface, FontSize,
				Brushes.Black, VisualTreeHelper.GetDpi(this).PixelsPerDip);

			Width += Math.Ceiling(FormattedText.WidthIncludingTrailingWhitespace);

			if (Width > Column.ActualWidth)
			{
				this.adjustedWidths[Column] = Width;
				Column.Width = Width;
			}
		}

		/// <summary>
		/// Lets a column adjust its width by itself to the nodes shown, unless the user has set the width of the column.
		/// </summary>
		/// <param name="Column">Column</param>
		private void ResetWidth(GridViewColumn Column)
		{
			if (this.IsAutomatic(Column))
			{
				Column.Width = Column.ActualWidth;
				Column.Width = double.NaN;
			}
		}

		/// <summary>
		/// Checks if the width of a column depends on its contents.
		/// </summary>
		/// <param name="Column">Column</param>
		/// <returns>If the width depends on the contents of the column (true), or if it has been set by the user (false).</returns>
		private bool IsAutomatic(GridViewColumn Column)
		{
			return double.IsNaN(Column.Width) || (this.adjustedWidths.TryGetValue(Column, out double Width) && Width == Column.Width);
		}

		/// <summary>
		/// Sets the node that commands operate on.
		/// </summary>
		/// <param name="Node">Selected node, or null if no node is selected.</param>
		private void SelectNode(TreeNode Node)
		{
			if (this.selectedNode == Node)
				return;

			this.selectedNode = Node;
			this.MainWindow?.SelectionChanged();
		}

		public bool SaveFile()
		{
			if (string.IsNullOrEmpty(this.fileName))
				return this.SaveNewFile();
			else
			{
				this.connections.Save(this.fileName);
				return true;
			}
		}

		public bool CheckSaved()
		{
			if (this.connections.Modified)
			{
				switch (MessageBox.Show(MainWindow.FindWindow(this), "You have unsaved changes. Do you want to save these changes before closing the application?",
					"Save unsaved changes?", MessageBoxButton.YesNoCancel, MessageBoxImage.Question))
				{
					case MessageBoxResult.Yes:
						if (this.SaveFile())
							break;
						else
							return false;

					case MessageBoxResult.No:
						break;

					case MessageBoxResult.Cancel:
						return false;
				}
			}

			return true;
		}

		public bool SaveNewFile()
		{
			SaveFileDialog Dialog = new()
			{
				AddExtension = true,
				CheckPathExists = true,
				CreatePrompt = false,
				DefaultExt = "xml",
				Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*",
				Title = "Save connection file"
			};

			bool? Result = Dialog.ShowDialog(MainWindow.FindWindow(this));

			if (Result.HasValue && Result.Value)
			{
				this.FileName = Dialog.FileName;
				this.SaveFile();
				return true;
			}
			else
				return false;
		}

		public async Task Load(string FileName)
		{
			try
			{
				XmlDocument Xml = XML.LoadFromFile(FileName, true);

				switch (Xml.DocumentElement.LocalName)
				{
					case "ClientConnections":
						this.connections.Load(FileName, Xml);
						this.FileName = FileName;

						this.ConnectionTree.Items.Clear();
						foreach (TreeNode Node in this.connections.RootNodes)
							this.AddNode(Node);
						break;

					case "Sniff":
						TabItem TabItem = MainWindow.NewTab(Path.GetFileName(FileName));
						this.MainWindow.Tabs.Items.Add(TabItem);

						SnifferView SnifferView = new(null, null, true);
						TabItem.Content = SnifferView;

						SnifferView.Sniffer = new TabSniffer(SnifferView);

						this.MainWindow.Tabs.SelectedItem = TabItem;

						SnifferView.Load(Xml, FileName);
						break;

					case "Chat":
						TabItem = MainWindow.NewTab(Path.GetFileName(FileName));
						this.MainWindow.Tabs.Items.Add(TabItem);

						bool Muc = XML.Attribute(Xml.DocumentElement, "muc", false);
						ChatView ChatView = new(null, Muc);
						ChatView.Input.IsEnabled = false;
						ChatView.SendButton.IsEnabled = false;

						TabItem.Content = ChatView;

						this.MainWindow.Tabs.SelectedItem = TabItem;

						await ChatView.Load(Xml, FileName);
						break;

					case "SensorData":
						TabItem = MainWindow.NewTab(Path.GetFileName(FileName));
						this.MainWindow.Tabs.Items.Add(TabItem);

						SensorDataView SensorDataView = new(null, null, false);
						TabItem.Content = SensorDataView;

						this.MainWindow.Tabs.SelectedItem = TabItem;

						SensorDataView.Load(Xml, FileName);
						break;

					case "SearchResult":
						TabItem = MainWindow.NewTab(Path.GetFileName(FileName));
						this.MainWindow.Tabs.Items.Add(TabItem);

						SearchResultView SearchResultView = new();
						TabItem.Content = SearchResultView;

						this.MainWindow.Tabs.SelectedItem = TabItem;

						SearchResultView.Load(Xml, FileName);
						break;

					case "Script":
						TabItem = MainWindow.NewTab(Path.GetFileName(FileName));
						this.MainWindow.Tabs.Items.Add(TabItem);

						ScriptView ScriptView = new();
						TabItem.Content = ScriptView;

						this.MainWindow.Tabs.SelectedItem = TabItem;

						ScriptView.Load(Xml, FileName);
						break;

					case "EventOutput":
						TabItem = MainWindow.NewTab(Path.GetFileName(FileName));
						this.MainWindow.Tabs.Items.Add(TabItem);

						LogView LogView = new(null, false);
						TabItem.Content = LogView;

						this.MainWindow.Tabs.SelectedItem = TabItem;

						LogView.Load(Xml, FileName);
						break;

					case "Report":
						TabItem = MainWindow.NewTab(Path.GetFileName(FileName), out TextBlock HeaderLabel);
						this.MainWindow.Tabs.Items.Add(TabItem);

						QueryResultView ReportView = await QueryResultView.CreateAsync(null, null, HeaderLabel);
						TabItem.Content = ReportView;

						this.MainWindow.Tabs.SelectedItem = TabItem;

						ReportView.Load(Xml, FileName);
						break;

					default:
						throw new Exception("Unrecognized file format.");
				}
			}
			catch (Exception ex)
			{
				ex = Log.UnnestException(ex);
				MessageBox.Show(ex.Message, ex.Message, MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		public void NewButton_Click(object Sender, RoutedEventArgs e)
		{
			if (!this.CheckSaved())
				return;

			this.ConnectionTree.Items.Clear();
			this.connections.New();
			this.FileName = string.Empty;
			this.ShowStatus(string.Empty);
		}

		public void SaveButton_Click(object Sender, RoutedEventArgs e)
		{
			this.SaveFile();
		}

		public void SaveAsButton_Click(object Sender, RoutedEventArgs e)
		{
			this.SaveNewFile();
		}

		public async void OpenButton_Click(object Sender, RoutedEventArgs e)
		{
			try
			{
				if (!this.CheckSaved())
					return;

				OpenFileDialog Dialog = new()
				{
					AddExtension = true,
					CheckFileExists = true,
					CheckPathExists = true,
					DefaultExt = "xml",
					Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*",
					Multiselect = false,
					ShowReadOnly = true,
					Title = "Open connection file"
				};

				bool? Result = Dialog.ShowDialog(MainWindow.FindWindow(this));

				if (Result.HasValue && Result.Value)
					await this.Load(Dialog.FileName);
			}
			catch (Exception ex)
			{
				ex = Log.UnnestException(ex);
				MessageBox.Show(ex.Message, "Unable to load file.", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		public void ConnectTo_Executed(object Sender, ExecutedRoutedEventArgs e)
		{
			ConnectToForm Dialog = new()
			{
				Owner = this.MainWindow
			};
			bool? Result = Dialog.ShowDialog();

			if (Result.HasValue && Result.Value)
			{
				if (!int.TryParse(Dialog.XmppPort.Text, out int Port))
					Port = XmppCredentials.DefaultPort;

				XmppAccountNode Node = new(this.connections, null, Dialog.XmppServer.Text,
					(TransportMethod)Dialog.ConnectionMethod.SelectedIndex, Port, Dialog.UrlEndpoint.Text,
					Dialog.AccountName.Text, Dialog.PasswordHash, Dialog.PasswordHashMethod,
					Dialog.TrustServerCertificate.IsChecked.HasValue && Dialog.TrustServerCertificate.IsChecked.Value,
					Dialog.AllowInsecureAuthentication.IsChecked.HasValue && Dialog.AllowInsecureAuthentication.IsChecked.Value);

				this.connections.Add(Node);
				this.AddNode(Node);
			}
		}

		private void AddNode(TreeNode Node)
		{
			this.ConnectionTree.Items.Add(Node);
			this.NodeAdded(null, Node);
		}

		/// <summary>
		/// Is called when a node has been added to the tree.
		/// </summary>
		/// <param name="Parent">Parent node, or null if a root node.</param>
		/// <param name="ChildNode">Node that has been added.</param>
		public void NodeAdded(TreeNode Parent, TreeNode ChildNode)
		{
			ChildNode.Updated -= this.Node_Updated;
			ChildNode.Updated += this.Node_Updated;
			ChildNode.Added(this.connections.Owner);

			if (Parent is not null)
				this.NodeUpdated(Parent);
		}

		/// <summary>
		/// Is called when a node is to be removed from the tree.
		/// </summary>
		/// <param name="Parent">Parent node, or null if a root node.</param>
		/// <param name="ChildNode">Node to remove.</param>
		public void NodeRemoved(TreeNode Parent, TreeNode ChildNode)
		{
			ChildNode.Updated -= this.Node_Updated;
			ChildNode.Removed(this.connections.Owner);

			lock (this.updateSynch)
			{
				this.updatedNodes.Remove(ChildNode);
			}

			if (Parent is null)
			{
				this.connections.Delete(ChildNode);
				MainWindow.UpdateGui(() =>
				{
					this.ConnectionTree.Items.Remove(ChildNode);
					Task.Run(ChildNode.Dispose);    // Closing the connection may take time.

					return this.connections.Owner.OnStateChange(ChildNode, XmppState.Offline);
				});
			}
			else
			{
				Parent.RemoveChild(ChildNode);
				this.NodeUpdated(Parent);
			}
		}

		/// <summary>
		/// Is called when a node has been replaced by another in the set of children of its parent. The new node keeps the state of
		/// the node it replaces in the tree. Has to be called from the GUI thread, directly after the node was replaced.
		/// </summary>
		/// <param name="Parent">Parent node.</param>
		/// <param name="OldNode">Node that has been replaced.</param>
		/// <param name="NewNode">Node replacing the old node.</param>
		public void NodeReplaced(TreeNode Parent, TreeNode OldNode, TreeNode NewNode)
		{
			OldNode.Updated -= this.Node_Updated;

			lock (this.updateSynch)
			{
				this.updatedNodes.Remove(OldNode);
			}

			NewNode.Updated -= this.Node_Updated;
			NewNode.Updated += this.Node_Updated;

			bool IsListed = this.ConnectionListView.SelectedItem == OldNode;

			NewNode.IsExpanded = OldNode.IsExpanded;
			NewNode.IsSelected = OldNode.IsSelected;

			Parent.UpdateView();

			if (IsListed)
				this.ConnectionListView.SelectedItem = NewNode;
		}

		private void Node_Updated(object Sender, SelectableItemEventArgs e)
		{
			if (e.Item is TreeNode Node)
				this.NodeUpdated(Node);
		}

		/// <summary>
		/// Is called when what is shown of a node has changed. Changes are shown at most 100 ms later. Changes made in the
		/// meantime are shown at the same time, so the GUI is not updated more than ten times a second, regardless of how many
		/// nodes are updated, or how often.
		/// </summary>
		/// <param name="Node">Updated node.</param>
		private void NodeUpdated(TreeNode Node)
		{
			lock (this.updateSynch)
			{
				this.updatedNodes.Add(Node);

				if (this.updateTimer == DateTime.MinValue)
				{
					this.updateTimer = MainWindow.Scheduler?.Add(DateTime.Now.AddMilliseconds(100),
						(_) => MainWindow.UpdateGui(this.UpdateNodes), null) ?? DateTime.MinValue;
				}
			}
		}

		/// <summary>
		/// Updates the parts of the GUI that show nodes that have been updated. The rest of the tree and the list are not affected.
		/// </summary>
		private Task UpdateNodes()
		{
			TreeNode[] Nodes;

			lock (this.updateSynch)
			{
				Nodes = [.. this.updatedNodes];
				this.updatedNodes.Clear();
				this.updateTimer = DateTime.MinValue;
			}

			List<TreeNode> Listed = [];
			bool ListUpdated = false;
			bool SelectionUpdated = false;

			foreach (TreeNode Node in Nodes)
			{
				try
				{
					Node.UpdateView();
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}

				if (this.listNode is not null)
				{
					if (Node == this.listNode)
						ListUpdated = true;
					else if (Node.Parent == this.listNode)
						Listed.Add(Node);
				}

				for (TreeNode Loop = this.selectedNode; Loop is not null && !SelectionUpdated; Loop = Loop.Parent)
					SelectionUpdated = Loop == Node;
			}

			if (ListUpdated)
				this.UpdateList();
			else if (Listed.Count > 0)
				this.UpdateColumns([.. Listed]);

			if (SelectionUpdated)
				CommandManager.InvalidateRequerySuggested();    // What can be done with the selected node may have changed.

			return Task.CompletedTask;
		}

		/// <summary>
		/// Shows a message in the status bar. Only the last message is shown, if messages are received in rapid succession.
		/// </summary>
		/// <param name="Message">Message to show.</param>
		public void ShowStatus(string Message)
		{
			lock (this.updateSynch)
			{
				if (this.status == Message)
					return;

				this.status = Message;

				if (this.statusTimer == DateTime.MinValue)
				{
					this.statusTimer = MainWindow.Scheduler?.Add(DateTime.Now.AddMilliseconds(250),
						(_) => MainWindow.UpdateGui(this.SetStatus), null) ?? DateTime.MinValue;
				}
			}
		}

		private Task SetStatus()
		{
			string Message;

			lock (this.updateSynch)
			{
				Message = this.status;
				this.statusTimer = DateTime.MinValue;
			}

			this.ConnectionStatus.Content = Message;

			return Task.CompletedTask;
		}

		/// <summary>
		/// Node that commands operate on. Either the node selected in the tree, or the node selected in the list.
		/// </summary>
		public TreeNode SelectedNode => this.selectedNode;

		private void ConnectionTree_PreviewMouseRightButtonDown(object Sender, MouseButtonEventArgs e)
		{
			// The context menu is shown for the selected node. Clicking on a node with the right button does not select the node
			// by itself.

			DependencyObject Loop = e.OriginalSource as DependencyObject;

			while (Loop is Visual && Loop is not TreeViewItem)
				Loop = VisualTreeHelper.GetParent(Loop);

			if (Loop is TreeViewItem Item)
			{
				Item.IsSelected = true;
				Item.Focus();
			}
		}

		private void TreeContextMenu_ContextMenuOpening(object Sender, ContextMenuEventArgs e)
		{
			e.Handled = !this.PopulateConextMenu(this.TreeContextMenu);
		}

		private void ListViewContextMenu_ContextMenuOpening(object Sender, ContextMenuEventArgs e)
		{
			e.Handled = !this.PopulateConextMenu(this.ListViewContextMenu);
		}

		private bool PopulateConextMenu(ContextMenu Menu)
		{
			string Group = string.Empty;

			Menu.Items.Clear();

			this.selectedNode?.AddContexMenuItems(ref Group, Menu);

			return Menu.Items.Count > 0;
		}

		private void ConnectionListView_SelectionChanged(object Sender, SelectionChangedEventArgs e)
		{
			if (!this.changingList)
				this.SelectNode(this.ConnectionListView.SelectedItem as TreeNode);
		}

		private void ConnectionListView_GotFocus(object Sender, RoutedEventArgs e)
		{
			if (this.ConnectionListView.SelectedItem is TreeNode Node)
				this.SelectNode(Node);
		}

		private void ConnectionTree_GotFocus(object Sender, RoutedEventArgs e)
		{
			this.SelectNode(this.ConnectionTree.SelectedItem as TreeNode);
		}
	}
}
