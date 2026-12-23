using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Waher.Client.MqttEventViewer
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
		private readonly Func<T, DateTime> timestamp;
		private ScrollViewer scrollViewer = null;
		private bool updatePending = false;
		private bool atEnd = true;

		/// <summary>
		/// Adds items to the end of a list view.
		/// </summary>
		/// <param name="ListView">List view</param>
		/// <param name="Timestamp">Gets the timestamp of an item. Items added together are shown in order of time, as they may be
		/// received out of order.</param>
		public ItemFeed(ListView ListView, Func<T, DateTime> Timestamp)
		{
			this.listView = ListView;
			this.timestamp = Timestamp;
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

		/// <summary>
		/// Adds an item to the list view. It is shown about 100 ms later, together with other items added in the meantime. The GUI
		/// is thereby not updated more than ten times a second, regardless of how many items are added.
		/// </summary>
		/// <param name="Item">Item to add.</param>
		public void Add(T Item)
		{
			lock (this.pendingItems)
			{
				this.pendingItems.Add(Item);

				if (this.updatePending)
					return;

				this.updatePending = true;
			}

			Task.Delay(100).ContinueWith((_) =>
				this.listView.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.AddPendingItems)), TaskScheduler.Default);
		}

		private void AddPendingItems()
		{
			T[] Items;

			lock (this.pendingItems)
			{
				Items = [.. this.pendingItems];
				this.pendingItems.Clear();
				this.updatePending = false;
			}

			foreach (T Item in Items.OrderBy(this.timestamp))
				this.listView.Items.Add(Item);

			if (this.atEnd)
				this.scrollViewer?.ScrollToEnd();
		}
	}
}
