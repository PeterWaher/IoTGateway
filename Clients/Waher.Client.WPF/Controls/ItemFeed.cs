using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Waher.Client.WPF.Controls
{
	/// <summary>
	/// Adds items to the end of a list view. Items can be added from any thread. They are collected, and added together, so the
	/// list view is not updated once for every item. The last item is scrolled into view, unless the user has scrolled up, to
	/// view earlier items.
	/// </summary>
	/// <typeparam name="T">Type of items shown in the list view.</typeparam>
	internal class ItemFeed<T>
	{
		private readonly List<T> pendingItems = [];
		private readonly ListView listView;
		private ScrollViewer scrollViewer = null;
		private DateTime updateTimer = DateTime.MinValue;
		private bool atEnd = true;

		/// <summary>
		/// Adds items to the end of a list view.
		/// </summary>
		/// <param name="ListView">List view</param>
		public ItemFeed(ListView ListView)
		{
			this.listView = ListView;
			this.listView.IsVisibleChanged += this.ListView_IsVisibleChanged;
			this.listView.AddHandler(ScrollViewer.ScrollChangedEvent, new ScrollChangedEventHandler(this.ListView_ScrollChanged));
		}

		private void ListView_ScrollChanged(object Sender, ScrollChangedEventArgs e)
		{
			if (e.OriginalSource is not ScrollViewer ScrollViewer || ScrollViewer.TemplatedParent != this.listView)
				return;     // Column headers have a scroll viewer of their own.

			this.scrollViewer = ScrollViewer;

			if (e.VerticalOffset + e.ViewportHeight >= e.ExtentHeight - 1)
				this.atEnd = true;
			else if (e.VerticalChange < 0)
				this.atEnd = false;
		}

		private void ListView_IsVisibleChanged(object Sender, DependencyPropertyChangedEventArgs e)
		{
			// Items cannot be scrolled into view while the list view is hidden, for instance when another tab is selected.

			if (this.listView.IsVisible)
				this.listView.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() => this.ScrollToEnd(false)));
		}

		/// <summary>
		/// Adds items to the list view. They are shown at most 100 ms later, together with other items added in the meantime. The
		/// GUI is thereby not updated more than ten times a second, regardless of how many items are added.
		/// </summary>
		/// <param name="Items">Items to add.</param>
		public void Add(params T[] Items)
		{
			lock (this.pendingItems)
			{
				this.pendingItems.AddRange(Items);

				if (this.updateTimer == DateTime.MinValue)
				{
					this.updateTimer = MainWindow.Scheduler?.Add(DateTime.Now.AddMilliseconds(100),
						(_) => MainWindow.UpdateGui(this.AddPendingItems), null) ?? DateTime.MinValue;
				}
			}
		}

		private Task AddPendingItems()
		{
			T[] Items;

			lock (this.pendingItems)
			{
				Items = [.. this.pendingItems];
				this.pendingItems.Clear();
				this.updateTimer = DateTime.MinValue;
			}

			foreach (T Item in Items)
				this.listView.Items.Add(Item);

			this.ScrollToEnd(false);

			return Task.CompletedTask;
		}

		/// <summary>
		/// Scrolls the last item into view. Has to be called from the GUI thread.
		/// </summary>
		/// <param name="Always">If the last item should be scrolled into view, even if the user has scrolled up, to view
		/// earlier items.</param>
		public void ScrollToEnd(bool Always)
		{
			if (Always)
				this.atEnd = true;

			if (this.atEnd)
				this.scrollViewer?.ScrollToEnd();
		}
	}
}
