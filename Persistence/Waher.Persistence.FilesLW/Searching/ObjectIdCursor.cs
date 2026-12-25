using System;
using System.Collections;
using System.Threading.Tasks;
using Waher.Persistence.Files.Storage;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.Files.Searching
{
	/// <summary>
	/// Provides a cursor based on Object IDs.
	/// </summary>
	/// <typeparam name="T">Class defining how to deserialize objects found.</typeparam>
	internal class ObjectIdCursor<T> : ICursor<T>
	{
		private readonly ICursor<T> cursor;
		private readonly string objectIdFieldName;
		private readonly ObjectBTreeFile file = null;
		private readonly ObjectBTreeFileCursor<T> fileCursor = null;
		private readonly IPrimaryKey from = null;
		private readonly IPrimaryKey to = null;
		private bool started = false;

		/// <summary>
		/// Provides a cursor based on Object IDs.
		/// </summary>
		/// <param name="Cursor">Cursor to be filtered.</param>
		/// <param name="ObjectIdFieldName">Field Name of the ObjectID field.</param>
		public ObjectIdCursor(ICursor<T> Cursor, string ObjectIdFieldName)
		{
			this.cursor = Cursor;
			this.objectIdFieldName = ObjectIdFieldName;
		}

		/// <summary>
		/// Provides a cursor that enumerates a range of Object IDs. The range can be enumerated in both directions.
		/// </summary>
		/// <param name="File">File containing the objects.</param>
		/// <param name="Cursor">Cursor enumerating all objects in the file.</param>
		/// <param name="ObjectIdFieldName">Field Name of the ObjectID field.</param>
		/// <param name="From">First Object ID in the range. Can be null, if there is no lower limit.</param>
		/// <param name="To">First Object ID after the range. Can be null, if there is no upper limit.</param>
		public ObjectIdCursor(ObjectBTreeFile File, ObjectBTreeFileCursor<T> Cursor, string ObjectIdFieldName, IPrimaryKey From,
			IPrimaryKey To)
			: this(Cursor, ObjectIdFieldName)
		{
			this.file = File;
			this.fileCursor = Cursor;
			this.from = From;
			this.to = To;
		}

		/// <summary>
		/// Gets the element in the collection at the current position of the enumerator.
		/// </summary>
		/// <exception cref="InvalidOperationException">If the enumeration has not started. 
		/// Call <see cref="MoveNextAsyncLocked()"/> to start the enumeration after creating or resetting it.</exception>
		public T Current => this.cursor.Current;

		/// <summary>
		/// Serializer used to deserialize <see cref="Current"/>.
		/// </summary>
		public IObjectSerializer CurrentSerializer => this.cursor.CurrentSerializer;

		/// <summary>
		/// If the curent object is type compatible with <typeparamref name="T"/> or not. If not compatible, <see cref="Current"/> 
		/// will be null, even if there exists an object at the current position.
		/// </summary>
		public bool CurrentTypeCompatible => this.cursor.CurrentTypeCompatible;

		/// <summary>
		/// Gets the Primary Key of the current object.
		/// </summary>
		/// <exception cref="InvalidOperationException">If the enumeration has not started. 
		/// Call <see cref="MoveNextAsyncLocked()"/> to start the enumeration after creating or resetting it.</exception>
		public IPrimaryKey CurrentPrimaryKey => this.cursor.CurrentPrimaryKey;

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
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
			this.cursor.Reset();
			this.started = false;
		}

		/// <summary>
		/// Advances the enumerator to the next element of the collection.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if
		/// the enumerator has passed the end of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		public Task<bool> MoveNextAsyncLocked()
		{
			return this.file is null ? this.cursor.MoveNextAsyncLocked() : this.MoveAsyncLocked(true);
		}

		/// <summary>
		/// Advances the enumerator to the previous element of the collection.
		/// </summary>
		/// <returns>true if the enumerator was successfully advanced to the previous element; false if
		/// the enumerator has passed the beginning of the collection.</returns>
		/// <exception cref="InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		public Task<bool> MovePreviousAsyncLocked()
		{
			return this.file is null ? this.cursor.MovePreviousAsyncLocked() : this.MoveAsyncLocked(false);
		}

		/// <summary>
		/// Moves the enumerator to the next element inside the range, in the given direction.
		/// </summary>
		/// <param name="Forward">If the enumerator moves forward (true) or backward (false).</param>
		/// <returns>If an element was found.</returns>
		private async Task<bool> MoveAsyncLocked(bool Forward)
		{
			if (!this.started)
			{
				// Both ends of the range are positions right before the corresponding Object ID.
				IPrimaryKey Start = Forward ? this.from : this.to;

				this.fileCursor.SetStartingPoint(Start is null ? null : await this.file.FindNodeLocked(Start, true));
				this.started = true;
			}

			if (Forward)
			{
				if (await this.cursor.MoveNextAsyncLocked() &&
					(this.to is null || this.CurrentPrimaryKey.CompareTo(this.to) < 0))
				{
					return true;
				}
			}
			else
			{
				if (await this.cursor.MovePreviousAsyncLocked() &&
					(this.from is null || this.CurrentPrimaryKey.CompareTo(this.from) >= 0))
				{
					return true;
				}
			}

			this.Reset();

			return false;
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
			return (SortOrder.Length == 1 && SortOrder[0] == this.objectIdFieldName);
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
			return (SortOrder.Length == 1 && SortOrder[0] == "-" + this.objectIdFieldName);
		}

		/// <summary>
		/// Continues operating after a given item.
		/// </summary>
		/// <param name="LastItem">Last item in a previous process.</param>
		public Task ContinueAfterLocked(T LastItem)
		{
			this.started = true;
			return this.cursor.ContinueAfterLocked(LastItem);
		}

		/// <summary>
		/// Continues operating before a given item.
		/// </summary>
		/// <param name="LastItem">Last item in a previous process.</param>
		public Task ContinueBeforeLocked(T LastItem)
		{
			this.started = true;
			return this.cursor.ContinueBeforeLocked(LastItem);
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
