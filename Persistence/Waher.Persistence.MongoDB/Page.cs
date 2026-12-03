using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Waher.Persistence.Filters;
using Waher.Persistence.MongoDB.Serialization;

namespace Waher.Persistence.MongoDB
{
	/// <summary>
	/// Contains a page of items.
	/// </summary>
	/// <typeparam name="T">Type of objects on the page.</typeparam>
	public class Page<T> : IPage<T>
		where T : class
	{
		private readonly int pageSize;
		private readonly string collection;
		private readonly Filter filter;
		private readonly string[] sortOrder;
		private readonly BsonDocument bookmark;
		private readonly IEnumerable<T> items;
		private readonly ObjectSerializer serializer;
		private readonly MongoDBProvider provider;
		private readonly T lastItem;
		private readonly bool hasLastItem;

		/// <summary>
		/// Contains a page of items.
		/// </summary>
		/// <param name="PageSize">Number of items on a page.</param>
		/// <param name="Collection">Optional collection name.</param>
		/// <param name="Filter">Optional filter. Can be null.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <param name="Items">Items on page.</param>
		/// <param name="Serializer">Object serializer.</param>
		/// <param name="Provider">Current database provider.</param>
		public Page(int PageSize, string Collection, Filter Filter, string[] SortOrder,
			IEnumerable<T> Items, ObjectSerializer Serializer, MongoDBProvider Provider)
		{
			this.pageSize = PageSize;
			this.collection = Collection;
			this.filter = Filter;
			this.sortOrder = SortOrder?.ToArray();
			this.items = Items;
			this.serializer = Serializer;
			this.provider = Provider;
			int Count = 0;
			foreach (T Item in Items)
			{
				this.lastItem = Item;
				Count++;
			}
			this.hasLastItem = Count > 0 && Count == PageSize;
			if (this.hasLastItem)
				this.bookmark = this.lastItem.ToBsonDocument(this.lastItem.GetType(), Provider.GetObjectSerializerEx(this.lastItem));
		}

		internal Page(int PageSize, string Collection, Filter Filter, string[] SortOrder, IEnumerable<T> Items,
			ObjectSerializer Serializer, MongoDBProvider Provider, BsonDocument Bookmark, bool More)
		{
			this.pageSize = PageSize;
			this.collection = Collection;
			this.filter = Filter;
			this.sortOrder = SortOrder?.ToArray();
			this.items = Items;
			this.serializer = Serializer;
			this.provider = Provider;
			this.bookmark = Bookmark;
			this.hasLastItem = More;
		}

		/// <summary>
		/// Items available in the page. The enumeration may be empty.
		/// </summary>
		public IEnumerable<T> Items => this.items;

		/// <summary>
		/// If there may be more pages following this page.
		/// </summary>
		public bool More => this.hasLastItem;

		/// <summary>
		/// Finds the next page of objects of a given class <typeparamref name="T"/>.
		/// </summary>
		/// <returns>Next page, directly following the current page.</returns>
		public async Task<IPage<T>> FindNext()
		{
			if (!this.hasLastItem)
				return new EmptyPage<T>();

			return await this.provider.GetPage<T>(this.collection ?? this.serializer.CollectionName(null), this.pageSize,
				this.filter, this.sortOrder, this.bookmark);
		}
	}
}
