using System;
using System.Collections;
using System.Threading.Tasks;
using Waher.Persistence.Files.Storage;
using Waher.Persistence.Files.Storage.PrimaryKeys;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.Files.Searching
{
	/// <summary>
	/// Provides a cursor that enumerates ranges of values using an index.
	/// </summary>
	/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
	internal class RangesCursor<T> : ICursor<T>
	{
		private readonly RangeInfo[] ranges;
		private readonly IndexBTreeFile index;
		private readonly IApplicableFilter[] additionalFilters;
		private readonly FilesProvider provider;
		private readonly bool[] ascending;
		private readonly object[] values;
		private readonly int nrRanges;
		private readonly bool checkStart;
		private IndexBTreeFileCursor<T> currentRange = null;
		private BinaryPrimaryKey lastPosition = null;
		private bool lastForward = true;
		private IObjectSerializer prevSerializer = null;
		private Type prevType = null;

		/// <summary>
		/// Provides a cursor that enumerates ranges of values using an index.
		/// </summary>
		/// <param name="Index">Index.</param>
		/// <param name="Ranges">Ranges to enumerate. They correspond to the first fields of the index, in the same order.</param>
		/// <param name="AdditionalFilters">Additional filters.</param>
		/// <param name="CheckStart">If values of objects are compared to both ends of each range (true), or if the position in
		/// the index determines where ranges start (false). Results differ only for values that are sorted differently in the 
		/// index, such as dates and times without a time zone, which are considered to be local in the index.</param>
		/// <param name="Provider">Files provider.</param>
		public RangesCursor(IndexBTreeFile Index, RangeInfo[] Ranges, IApplicableFilter[] AdditionalFilters, bool CheckStart, 
			FilesProvider Provider)
		{
			this.index = Index;
			this.ranges = Ranges;
			this.additionalFilters = AdditionalFilters;
			this.ascending = Index.Ascending;
			this.nrRanges = this.ranges.Length;
			this.values = new object[this.nrRanges];
			this.checkStart = CheckStart;
			this.provider = Provider;
		}

		/// <summary>
		/// Gets the element in the collection at the current position of the enumerator.
		/// </summary>
		/// <exception cref="InvalidOperationException">If the enumeration has not started. 
		/// Call <see cref="MoveNextAsyncLocked()"/> to start the enumeration after creating or resetting it.</exception>
		public T Current => this.CurrentCursor.Current;

		private ICursor<T> CurrentCursor
		{
			get
			{
				if (this.currentRange is null)
					throw new InvalidOperationException("Enumeration not started or has already ended.");
				else
					return this.currentRange;
			}
		}

		/// <summary>
		/// Serializer used to deserialize <see cref="Current"/>.
		/// </summary>
		public IObjectSerializer CurrentSerializer => this.CurrentCursor.CurrentSerializer;

		/// <summary>
		/// If the curent object is type compatible with <typeparamref name="T"/> or not. If not compatible, <see cref="Current"/> 
		/// will be null, even if there exists an object at the current position.
		/// </summary>
		public bool CurrentTypeCompatible => this.CurrentCursor.CurrentTypeCompatible;

		/// <summary>
		/// Gets the Primary Key of the current object.
		/// </summary>
		/// <exception cref="InvalidOperationException">If the enumeration has not started. 
		/// Call <see cref="MoveNextAsyncLocked()"/> to start the enumeration after creating or resetting it.</exception>
		public IPrimaryKey CurrentPrimaryKey => this.CurrentCursor.CurrentPrimaryKey;

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			this.currentRange = null;
		}

		/// <summary>
		/// Advances the enumerator to the next element of the collection.
		/// Note: Enumerator only works if object is locked.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if
		/// the enumerator has passed the end of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		Task<bool> IAsyncEnumerator.MoveNextAsync() => this.MoveNextAsyncLocked();

		/// <summary>
		/// Gets the element in the collection at the current position of the enumerator.
		/// </summary>
		/// <exception cref="InvalidOperationException">If the enumeration has not started. 
		/// Call <see cref="MoveNextAsyncLocked()"/> to start the enumeration after creating or resetting it.</exception>
		object IEnumerator.Current => this.Current;

		/// <summary>
		/// Advances the enumerator to the next element of the collection.
		/// Note: Enumerator only works if object is locked.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if
		/// the enumerator has passed the end of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		public bool MoveNext() => this.MoveNextAsyncLocked().Result;

		/// <summary>
		/// Resets the enumerator.
		/// </summary>
		public void Reset()
		{
			this.currentRange = null;
			this.lastPosition = null;
		}

		/// <summary>
		/// Advances the enumerator to the next element of the collection.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if
		/// the enumerator has passed the end of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		public Task<bool> MoveNextAsyncLocked()
		{
			return this.MoveAsyncLocked(true);
		}

		/// <summary>
		/// Advances the enumerator to the previous element of the collection.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the previous element; false if
		/// the enumerator has passed the beginning of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		public Task<bool> MovePreviousAsyncLocked()
		{
			return this.MoveAsyncLocked(false);
		}

		/// <summary>
		/// Moves the enumerator to the next element inside the ranges, in the given direction. Parts of the index that lie 
		/// outside of the ranges are skipped.
		/// </summary>
		/// <param name="Forward">If the enumerator moves forward (true) or backward (false) in the index.</param>
		/// <returns>If an element was found.</returns>
		private async Task<bool> MoveAsyncLocked(bool Forward)
		{
			if (this.currentRange is null)
				await this.GoToLocked(this.GetStart(0, Forward), Forward);

			while (Forward ? await this.currentRange.MoveNextAsyncLocked() : await this.currentRange.MovePreviousAsyncLocked())
			{
				if (!this.currentRange.CurrentTypeCompatible)
					continue;

				object CurrentValue = this.currentRange.Current;
				Type CurrentType = CurrentValue.GetType();
				IObjectSerializer CurrentSerializer = this.currentRange.CurrentSerializer;

				if (CurrentSerializer.ValueType != CurrentType)
				{
					if (CurrentType == this.prevType)
						CurrentSerializer = this.prevSerializer;
					else
					{
						CurrentSerializer = this.prevSerializer = await this.provider.GetObjectSerializer(CurrentType);
						this.prevType = CurrentType;
					}
				}

				int? Order = 0;
				int i;

				for (i = 0; i < this.nrRanges; i++)
				{
					RangeInfo Range = this.ranges[i];
					bool StartsAtMin = this.ascending[i] == Forward;

					this.values[i] = await CurrentSerializer.TryGetFieldValue(Range.FieldName, CurrentValue);
					Order = Range.Compare(this.values[i], this.checkStart || !StartsAtMin, this.checkStart || StartsAtMin);

					if (Order != 0)
						break;
				}

				if (i >= this.nrRanges)
				{
					if (await this.PassesAdditionalFilters(CurrentValue, CurrentSerializer))
						return true;
				}
				else if (Order.HasValue)
				{
					BinaryPrimaryKey Position;

					if ((Order.Value < 0) == (this.ascending[i] == Forward))
					{
						// The range of the field begins further ahead, among objects having the same values in previous fields.

						Position = this.GetStart(i, Forward);
					}
					else
					{
						// The range of the field has ended. It begins again with the next value of a previous field, if any of
						// them can have more than one value.

						do
						{
							i--;
						}
						while (i >= 0 && this.ranges[i].IsPoint);

						if (i < 0)
							break;

						Position = this.index.GetPosition(this.values, i + 1, Forward);
					}

					await this.GoToLocked(Position, Forward);
				}
			}

			this.Reset();

			return false;
		}

		private async Task<bool> PassesAdditionalFilters(object Object, IObjectSerializer Serializer)
		{
			if (!(this.additionalFilters is null))
			{
				foreach (IApplicableFilter Filter in this.additionalFilters)
				{
					if (!await Filter.AppliesTo(Object, Serializer, this.provider))
						return false;
				}
			}

			return true;
		}

		/// <summary>
		/// Gets the position in the index where the ranges begin, given the current values of the first fields.
		/// </summary>
		/// <param name="NrValues">Number of fields whose current values are to be used.</param>
		/// <param name="Forward">If the enumerator moves forward (true) or backward (false) in the index.</param>
		/// <returns>Position in index.</returns>
		private BinaryPrimaryKey GetStart(int NrValues, bool Forward)
		{
			bool Inclusive = true;

			while (Inclusive && NrValues < this.nrRanges)
			{
				RangeInfo Range = this.ranges[NrValues];

				if (Range.IsPoint)
					this.values[NrValues] = Range.Point;
				else if (this.ascending[NrValues] == Forward)
				{
					if (!Range.HasMin)
						break;

					this.values[NrValues] = Range.Min;
					Inclusive = Range.MinInclusive;
				}
				else
				{
					if (!Range.HasMax)
						break;

					this.values[NrValues] = Range.Max;
					Inclusive = Range.MaxInclusive;
				}

				NrValues++;
			}

			return this.index.GetPosition(this.values, NrValues, Inclusive != Forward);
		}

		/// <summary>
		/// Continues the enumeration from a given position in the index.
		/// </summary>
		/// <param name="Position">Position in index.</param>
		/// <param name="Forward">If the enumerator moves forward (true) or backward (false) in the index.</param>
		private async Task GoToLocked(BinaryPrimaryKey Position, bool Forward)
		{
			if (!(this.lastPosition is null) && this.lastForward == Forward)
			{
				// Each position must lie ahead of the previous one. Otherwise, the enumeration would never end, if objects are 
				// sorted in a different way in the index, than in the ranges. An example is strings that are different, but
				// considered equal in the current culture. In such cases, the enumeration continues with the next object.

				if (Position.Empty)
					return;

				int Order = Position.CompareTo(this.lastPosition);

				if (Forward ? Order <= 0 : Order >= 0)
					return;
			}

			this.currentRange = await this.index.GetCursorLocked<T>(Position);
			this.lastPosition = Position;
			this.lastForward = Forward;
		}

		/// <summary>
		/// If the index ordering corresponds to a given sort order.
		/// </summary>
		/// <param name="ConstantFields">Optional array of names of fields that will be constant during the enumeration.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If the index matches the sort order. (The index ordering is allowed to be more specific.)</returns>
		public bool SameSortOrder(string[] ConstantFields, string[] SortOrder)
		{
			return this.index.SameSortOrder(ConstantFields, SortOrder);
		}

		/// <summary>
		/// If the index ordering is a reversion of a given sort order.
		/// </summary>
		/// <param name="ConstantFields">Optional array of names of fields that will be constant during the enumeration.</param>
		/// <param name="SortOrder">Sort order. Each string represents a field name. By default, sort order is ascending.
		/// If descending sort order is desired, prefix the field name by a hyphen (minus) sign.</param>
		/// <returns>If the index matches the sort order. (The index ordering is allowed to be more specific.)</returns>
		public bool ReverseSortOrder(string[] ConstantFields, string[] SortOrder)
		{
			return this.index.ReverseSortOrder(ConstantFields, SortOrder);
		}

		/// <summary>
		/// Continues operating after a given item.
		/// </summary>
		/// <param name="LastItem">Last item in a previous process.</param>
		public Task ContinueAfterLocked(T LastItem)
		{
			return this.ContinueLocked(LastItem, true);
		}

		/// <summary>
		/// Continues operating before a given item.
		/// </summary>
		/// <param name="LastItem">Last item in a previous process.</param>
		public Task ContinueBeforeLocked(T LastItem)
		{
			return this.ContinueLocked(LastItem, false);
		}

		private async Task ContinueLocked(T LastItem, bool Forward)
		{
			this.currentRange = await this.index.GetTypedEnumeratorLocked<T>();
			this.lastPosition = await this.index.GetPosition(LastItem);
			this.lastForward = Forward;

			if (Forward)
				await this.currentRange.ContinueAfterLocked(LastItem);
			else
				await this.currentRange.ContinueBeforeLocked(LastItem);
		}

		/// <summary>
		/// If cursor supports skipping elements.
		/// </summary>
		public bool CanSkip => false;

		/// <summary>
		/// Skips a number of objects.
		/// </summary>
		/// <param name="NrObjects">Number of objects to skip.</param>
		/// <returns>If the skip operation was successful and a new object is available in <see cref="Current"/>.</returns>
		public Task<bool> Skip(long NrObjects) => Task.FromResult(false);
	}
}
