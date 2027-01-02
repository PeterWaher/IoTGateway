using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Persistence.Serialization;
using Waher.Runtime.Collections;

namespace Waher.Persistence.Files.Storage
{
	/// <summary>
	/// Maintains the locks of an operation that loads objects, which can refer to objects in other files.
	///
	/// The objects referred to are loaded together with the object that refers to them, while the operation has locked its own file. If someone
	/// is writing to another file, the operation must not wait for that file, since the one writing might be waiting for the file of the
	/// operation. Instead, the operation unlocks its file, waits until it can lock all files it needs, and starts over.
	///
	/// Operations that cannot start over, for instance since they have already called the caller with the first objects, wait for the file, but
	/// only for a limited time. If an object cannot be loaded, the operation fails. Objects are never left out because of this.
	/// </summary>
	internal class ReferenceLocks
	{
		/// <summary>
		/// Maximum time to wait for another file, in operations that cannot start over, in milliseconds.
		/// </summary>
		private const int MaxWaitMilliseconds = 60000;

		private static readonly AsyncLocal<ReferenceLocks> current = new AsyncLocal<ReferenceLocks>();

		private readonly ObjectBTreeFile file;
		private readonly bool write;
		private readonly bool canStartOver;
		private readonly object synchObject = new object();
		private ChunkedList<ObjectBTreeFile> needed = null;
		private ChunkedList<ObjectBTreeFile> locked = null;
		private ChunkedList<ObjectBTreeFile> pending = null;
		private bool active = true;

		private ReferenceLocks(ObjectBTreeFile File, bool Write, bool CanStartOver)
		{
			this.file = File;
			this.write = Write;
			this.canStartOver = CanStartOver;
		}

		/// <summary>
		/// Operation in progress, or null if not known.
		/// </summary>
		private static ReferenceLocks Current
		{
			get
			{
				ReferenceLocks Result = current.Value;
				return Result is null || !Result.active ? null : Result;
			}
		}

		#region Operations

		/// <summary>
		/// Performs an operation that reads from a file.
		/// </summary>
		/// <typeparam name="T">Type of result.</typeparam>
		/// <param name="File">File. It is locked during the operation.</param>
		/// <param name="CanStartOver">If the operation can start over, when it needs another file that someone is writing to. It is then called
		/// several times. If not, it waits for the file.</param>
		/// <param name="Operation">Operation.</param>
		/// <returns>Result of operation.</returns>
		/// <exception cref="TimeoutException">If access to the files could not be given in time.</exception>
		public static Task<T> Read<T>(ObjectBTreeFile File, bool CanStartOver, Func<Task<T>> Operation)
		{
			return Perform(new ReferenceLocks(File, false, CanStartOver), false, Operation);
		}

		/// <summary>
		/// Performs an operation that writes to a file. It starts over, if it needs another file that someone is writing to.
		/// </summary>
		/// <typeparam name="T">Type of result.</typeparam>
		/// <param name="File">File. It is locked during the operation.</param>
		/// <param name="Locked">If the file has already been locked for writing. It is unlocked when the operation ends.</param>
		/// <param name="Operation">Operation. It can be called several times. When it loads objects, the file must be in a consistent state.</param>
		/// <returns>Result of operation.</returns>
		/// <exception cref="TimeoutException">If access to the files could not be given in time.</exception>
		public static Task<T> Write<T>(ObjectBTreeFile File, bool Locked, Func<Task<T>> Operation)
		{
			return Perform(new ReferenceLocks(File, true, true), Locked, Operation);
		}

		/// <summary>
		/// Performs an operation that writes to a file. It starts over, if it needs another file that someone is writing to.
		/// </summary>
		/// <param name="File">File. It is locked during the operation.</param>
		/// <param name="Locked">If the file has already been locked for writing. It is unlocked when the operation ends.</param>
		/// <param name="Operation">Operation. It can be called several times. When it loads objects, the file must be in a consistent state.</param>
		/// <exception cref="TimeoutException">If access to the files could not be given in time.</exception>
		public static Task Write(ObjectBTreeFile File, bool Locked, Func<Task> Operation)
		{
			return Write(File, Locked, async () =>
			{
				await Operation();
				return true;
			});
		}

		private static async Task<T> Perform<T>(ReferenceLocks Locks, bool Locked, Func<Task<T>> Operation)
		{
			ObjectBTreeFile InUse;

			if (!Locked)
				await (Locks.write ? Locks.file.BeginWrite() : Locks.file.BeginRead());

			current.Value = Locks;  // Only visible to methods called from here.

			while (true)
			{
				try
				{
					return await Operation();
				}
				catch (FileInUseException ex)
				{
					InUse = ex.File;
				}
				finally
				{
					await Locks.End();
				}

				await Locks.Begin(InUse);
			}
		}

		/// <summary>
		/// Performs an operation that cannot start over, on a file that has been locked for writing. If the operation needs another file that
		/// someone is writing to, it waits for it.
		/// </summary>
		/// <param name="File">File. It remains locked.</param>
		/// <param name="Operation">Operation.</param>
		/// <exception cref="TimeoutException">If access to another file could not be given in time.</exception>
		public static async Task WriteLocked(ObjectBTreeFile File, Func<Task> Operation)
		{
			ReferenceLocks Locks = new ReferenceLocks(File, true, false);

			current.Value = Locks;  // Only visible to methods called from here.
			try
			{
				await Operation();
			}
			finally
			{
				Locks.active = false;
				File.CheckPendingLater(Locks.GetPending());
			}
		}

		#endregion

		#region Loading objects

		/// <summary>
		/// Loads an object that another object refers to.
		/// </summary>
		/// <param name="File">File containing the object.</param>
		/// <param name="PrimaryKey">ID of object to load.</param>
		/// <param name="Serializer">Object serializer.</param>
		/// <returns>Object, or null if the object does not exist.</returns>
		/// <exception cref="TimeoutException">If the object cannot be loaded now, since someone is writing to the file.</exception>
		public static async Task<object> TryLoadObject(ObjectBTreeFile File, IPrimaryKey PrimaryKey, IObjectSerializer Serializer)
		{
			// The object can refer to an object that refers to another object, and so on. This method is then called from itself. It is kept
			// small, and does not call File.TryLoadObjectLocked, to use as little stack space as possible.

			ReferenceLocks Operation = Current;

			await BeginRead(File, Operation);
			try
			{
				BlockInfo Info = await File.FindNodeLocked(PrimaryKey, false);
				return Info is null ? null : await File.ParseObjectLocked(Info, Serializer);
			}
			finally
			{
				await EndRead(File, Operation);
			}
		}

		private static async Task BeginRead(ObjectBTreeFile File, ReferenceLocks Operation)
		{
			if (Operation?.IsWriting(File) ?? false)
				return;     // The file is already locked.

			bool CanStartOver = Operation?.canStartOver ?? false;
			int Timeout = CanStartOver ? 0 : Math.Min(File.TimeoutMilliseconds, MaxWaitMilliseconds);

			if (!await File.TryBeginRead(Timeout))
				throw CanStartOver ? new FileInUseException(File) : File.AccessNotGiven("read");
		}

		private static Task EndRead(ObjectBTreeFile File, ReferenceLocks Operation)
		{
			if (Operation is null)
				return File.EndRead();
			else if (Operation.IsWriting(File))
				return Task.CompletedTask;
			else
				return Operation.Unlock(File);
		}

		/// <summary>
		/// Is thrown when an operation needs a file that someone is writing to.
		/// </summary>
		private class FileInUseException : TimeoutException
		{
			public FileInUseException(ObjectBTreeFile File)
				: base(File.CollectionName + " is in use.")
			{
				this.File = File;
			}

			public ObjectBTreeFile File { get; }
		}

		#endregion

		#region Locks

		private bool IsWriting(ObjectBTreeFile File)
		{
			return this.write && File == this.file;
		}

		/// <summary>
		/// Locks all files the operation needs, so that it can start over.
		/// </summary>
		/// <param name="InUse">File that was in use.</param>
		/// <exception cref="TimeoutException">If the files could not be locked in time.</exception>
		/// <exception cref="ObjectDisposedException">If the file of the operation has been closed, or its collection dropped.</exception>
		private async Task Begin(ObjectBTreeFile InUse)
		{
			Stopwatch Watch = Stopwatch.StartNew();
			int MaxTime = this.file.TimeoutMilliseconds;
			int MaxWait = 10;

			if (this.needed is null)
				this.needed = new ChunkedList<ObjectBTreeFile>() { this.file };

			while (true)
			{
				bool LastTry = Watch.ElapsedMilliseconds >= MaxTime;

				this.needed.Remove(InUse);

				if (InUse == this.file || !InUse.Disposed)  // If a collection has been dropped, there is nothing to load from it.
					this.needed.AddFirstItem(InUse);        // Waits for this file, before locking other files.

				InUse = null;
				this.locked = new ChunkedList<ObjectBTreeFile>();

				foreach (ObjectBTreeFile File in this.needed)
				{
					int Timeout = (int)Math.Max(MaxTime - Watch.ElapsedMilliseconds, 0);

					if (this.locked.Count > 0)
						Timeout = Math.Min(Timeout, MaxWait);

					if (await this.TryLock(File, Timeout))
						this.locked.Add(File);
					else
					{
						InUse = File;
						break;
					}
				}

				if (InUse is null)
				{
					this.locked.Remove(this.file);  // Is unlocked when the operation ends.
					this.active = true;
					return;
				}

				// The one using the file might need one of the files that have been locked, to be able to complete.

				await this.UnlockAll();
				await CheckPending(this.GetPending());

				if (this.file.Disposed)
					throw new ObjectDisposedException(this.file.CollectionName);

				if (LastTry)
					throw InUse.AccessNotGiven(this.IsWriting(InUse) ? "write" : "read");

				MaxWait = Math.Min(2 * MaxWait + 10, MaxTime / 20);
			}
		}

		private async Task<bool> TryLock(ObjectBTreeFile File, int Timeout)
		{
			try
			{
				return await (this.IsWriting(File) ? File.TryBeginWrite(Timeout) : File.TryBeginRead(Timeout));
			}
			catch (ObjectDisposedException)
			{
				return false;
			}
		}

		/// <summary>
		/// Ends the operation, or an attempt to perform it. All files are unlocked.
		/// </summary>
		private async Task End()
		{
			this.active = false;        // First, since callback methods can be called when the file is unlocked.
			await this.UnlockAll();     // Before the file, since operations waiting for it might need write access to them.

			try
			{
				await (this.write ? this.file.EndWrite() : this.file.EndRead());
			}
			finally
			{
				await CheckPending(this.GetPending());
			}
		}

		/// <summary>
		/// Unlocks all files that the current operation has locked, except its own file. Is called before the operation waits for write access
		/// to another file. Otherwise, it might wait for itself.
		/// </summary>
		public static Task UnlockReferences()
		{
			return Current?.UnlockAll() ?? Task.CompletedTask;
		}

		private async Task UnlockAll()
		{
			ChunkedList<ObjectBTreeFile> Files = Interlocked.Exchange(ref this.locked, null);

			if (!(Files is null))
			{
				foreach (ObjectBTreeFile File in Files)
					await this.Unlock(File);
			}
		}

		/// <summary>
		/// Unlocks a file. Operations waiting for it are not performed until the operation has ended, since they might need its file.
		/// </summary>
		/// <param name="File">File</param>
		private async Task Unlock(ObjectBTreeFile File)
		{
			try
			{
				if (this.IsWriting(File))
					await File.FileAccess.EndWrite();
				else if (await File.FileAccess.EndRead() > 0)
					return;
			}
			catch (ObjectDisposedException)
			{
				return;     // File has been closed.
			}

			if (File.HasPending)
			{
				lock (this.synchObject)
				{
					if (this.pending is null)
						this.pending = new ChunkedList<ObjectBTreeFile>();

					if (!this.pending.Contains(File))
						this.pending.Add(File);
				}
			}
		}

		private ChunkedList<ObjectBTreeFile> GetPending()
		{
			lock (this.synchObject)
			{
				ChunkedList<ObjectBTreeFile> Result = this.pending;
				this.pending = null;
				return Result;
			}
		}

		/// <summary>
		/// Performs operations waiting for files.
		/// </summary>
		/// <param name="Files">Files that have been unlocked, or null if none.</param>
		public static async Task CheckPending(ChunkedList<ObjectBTreeFile> Files)
		{
			if (!(Files is null))
			{
				foreach (ObjectBTreeFile File in Files)
				{
					try
					{
						await File.CheckPending();
					}
					catch (Exception ex)
					{
						Log.Exception(ex, File.CollectionName);
					}
				}
			}
		}

		#endregion
	}
}
