using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Waher.Runtime.Collections;

namespace Waher.Runtime.Threading
{
	/// <summary>
	/// Represents an object that allows single concurrent writers but multiple concurrent readers.
	/// When disposing the object, it automatically ends any reading and writing locks it maintains.
	/// </summary>
	public class MultiReadSingleWriteObject : IMultiReadSingleWriteObject, IDisposable
	{
		private static readonly Stopwatch watch = new Stopwatch();

		static MultiReadSingleWriteObject()
		{
			watch.Start();
		}

		private readonly bool recordStackTraces;
		private readonly object owner;
		private readonly string creatorStackTrace;
		private string lockStackTrace;
		private LinkedList<WaitRec> queue = new LinkedList<WaitRec>();
		private readonly object synchObj = new object();
		private long token = 0;
		private long start = 0;
		private int nrReaders = 0;
		private bool isWriting = false;
		private bool disposed = false;

		private class WaitRec
		{
			public TaskCompletionSource<bool> Pending;
			public string StackTrace;
			public bool ForWriting;
			public int NrReaders;

			public WaitRec(bool ForWriting, bool RecordStackTraces)
			{
				// A method that has been waiting must continue on a thread of its own. Otherwise, it continues on the thread
				// that ends the lock, inside the call to EndRead or EndWrite, which does not return until the method has
				// finished, or has to wait for something else.
				this.Pending = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
				this.ForWriting = ForWriting;

				if (RecordStackTraces)
					this.StackTrace = Environment.StackTrace;
				else
					this.StackTrace = null;
			}
		}

		/// <summary>
		/// Represents an object that allows single concurrent writers but multiple concurrent readers.
		/// When disposing the object, it automatically ends any reading and writing locks it maintains.
		/// </summary>
		/// <param name="Owner">Owner of object.</param>
		public MultiReadSingleWriteObject(object Owner)
			: this()
		{
			this.owner = Owner;
		}

		/// <summary>
		/// Represents an object that allows single concurrent writers but multiple concurrent readers.
		/// When disposing the object, it automatically ends any reading and writing locks it maintains.
		/// </summary>
		public MultiReadSingleWriteObject()
#if DEBUG
			: this(true)
#else
			: this(false)
#endif
		{
		}

		/// <summary>
		/// Represents an object that allows single concurrent writers but multiple concurrent readers.
		/// When disposing the object, it automatically ends any reading and writing locks it maintains.
		/// </summary>
		public MultiReadSingleWriteObject(object Owner, bool RecordStackTraces)
			: this(RecordStackTraces)
		{
			this.owner = Owner;
		}

		/// <summary>
		/// Represents an object that allows single concurrent writers but multiple concurrent readers.
		/// When disposing the object, it automatically ends any reading and writing locks it maintains.
		/// </summary>
		/// <param name="RecordStackTraces">If stack traces should be recorded when object
		/// is locked. Default value is true in DEBUG mode and false if not in DEBUG mode.</param>
		public MultiReadSingleWriteObject(bool RecordStackTraces)
		{
			this.recordStackTraces = RecordStackTraces;

			if (this.recordStackTraces)
				this.creatorStackTrace = Environment.StackTrace;
			else
				this.creatorStackTrace = null;

			this.lockStackTrace = null;
		}

		/// <summary>
		/// Owner of object.
		/// </summary>
		public object Owner => this.owner;

		/// <summary>
		/// If stack traces should be recorded when object is locked. Default value is true 
		/// in DEBUG mode and false if not in DEBUG mode.
		/// </summary>
		public bool RecordStackTraces => this.recordStackTraces;

		/// <summary>
		/// Stack trace from creation of object, if <see cref="RecordStackTraces"/> is true.
		/// </summary>
		public string CreatorStackTrace => this.creatorStackTrace;

		/// <summary>
		/// Stack trace from lock of object, if <see cref="RecordStackTraces"/> is true.
		/// </summary>
		public string LockStackTrace => this.lockStackTrace;

		/// <summary>
		/// Number of concurrent readers.
		/// </summary>
		public int NrReaders
		{
			get
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					return this.nrReaders;
				}
			}
		}

		/// <summary>
		/// If the object is in a reading state.
		/// </summary>
		public bool IsReading
		{
			get
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					return this.nrReaders > 0;
				}
			}
		}

		/// <summary>
		/// If the object has a writer.
		/// </summary>
		public bool IsWriting
		{
			get
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					return this.isWriting;
				}
			}
		}

		/// <summary>
		/// If the object is locked for reading or writing.
		/// </summary>
		public bool IsReadingOrWriting
		{
			get
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					return this.nrReaders > 0 || this.isWriting;
				}
			}
		}

		/// <summary>
		/// Number of tasks waiting.
		/// </summary>
		public int QueueSize
		{
			get
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));
					
					return this.queue.Count;
				}
			}
		}

		/// <summary>
		/// Recorded stack traces waiting for access.
		/// </summary>
		public string[] QueuedStackTraces
		{
			get
			{
				ChunkedList<string> Result = null;

				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					foreach (WaitRec Rec in this.queue)
					{
						if (!string.IsNullOrEmpty(Rec.StackTrace))
						{
							if (Result is null)
								Result = new ChunkedList<string>();

							Result.Add(Rec.StackTrace);
						}
					}
				}

				return Result?.ToArray() ?? Array.Empty<string>();
			}
		}

		/// <summary>
		/// Number of ticks the object has been locked.
		/// </summary>
		public long TicksLocked
		{
			get
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						return 0;
					else if (this.nrReaders > 0 || this.isWriting)
						return watch.ElapsedTicks - this.start;
					else
						return 0;
				}
			}
		}

		/// <summary>
		/// Number of milliseconds the object has been locked.
		/// </summary>
		public double MillisecondsLocked => this.TicksLocked * 1000.0 / Stopwatch.Frequency;

		/// <summary>
		/// If object has been disposed.
		/// </summary>
		public bool Disposed => this.disposed;

		/// <summary>
		/// Throws an <see cref="InvalidOperationException"/> if the object
		/// is not in a reading state.
		/// </summary>
		public void AssertReading()
		{
			lock (this.synchObj)
			{
				if (this.disposed)
					throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

				if (this.nrReaders <= 0)
					throw new InvalidOperationException("Not in a reading state.");
			}
		}

		/// <summary>
		/// Throws an <see cref="InvalidOperationException"/> if the object
		/// is not in a writing state.
		/// </summary>
		public void AssertWriting()
		{
			lock (this.synchObj)
			{
				if (this.disposed)
					throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

				if (!this.isWriting)
					throw new InvalidOperationException("Not in a writing state.");
			}
		}

		/// <summary>
		/// Throws an <see cref="InvalidOperationException"/> if the object
		/// is not in a reading or writing state.
		/// </summary>
		public void AssertReadingOrWriting()
		{
			lock (this.synchObj)
			{
				if (this.disposed)
					throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

				if (this.nrReaders <= 0 && !this.isWriting)
					throw new InvalidOperationException("Not in a reading or writing state.");
			}
		}

		/// <summary>
		/// Returns a token corresponding to the current lock. It is incremented at the start of a lock-cycle
		/// (when in a state of no locks, to entering the first lock), and when a lock-cyckle ends (when going
		/// from a locked state, to an unlocked state). The token can be used to check, in nested code, if the 
		/// object is in an expected lock, or if a new lock is required.
		/// </summary>
		public long Token
		{
			get
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					return this.token;
				}
			}
		}

		/// <summary>
		/// Waits until object ready for reading.
		/// Each call to <see cref="BeginRead"/> must be followed by exactly one call to <see cref="EndRead"/>.
		/// </summary>
		/// <returns>Number of concurrent readers when returning from locked section of call.</returns>
		public virtual async Task<int> BeginRead()
		{
			WaitRec Wait = null;
			int Result = 0;
			bool RecordStackTrace = false;

			while (true)
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					if (!this.isWriting)
					{
						if (this.nrReaders == 0)
						{
							this.start = watch.ElapsedTicks;
							this.token++;

							if (this.recordStackTraces)
								RecordStackTrace = true;
						}

						Result = ++this.nrReaders;
					}
					else
					{
						Wait = new WaitRec(false, this.recordStackTraces);
						this.queue.AddLast(Wait);
					}
				}

				if (Wait is null)
				{
					if (RecordStackTrace)
						this.lockStackTrace = Environment.StackTrace;

					return Result;
				}
				else if (await Wait.Pending.Task)
					return Wait.NrReaders;
				else
					Wait = null;	// All locks were unlocked: Tries again.
			}
		}

		/// <summary>
		/// Ends a reading session of the object.
		/// Must be called once for each call to <see cref="BeginRead"/> or successful call to <see cref="TryBeginRead(int)"/>.
		/// </summary>
		/// <returns>Number of concurrent readers when returning from locked section of call.</returns>
		public virtual Task<int> EndRead()
		{
			if (this.disposed)
				throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

			ChunkedList<WaitRec> Next;

			lock (this.synchObj)
			{
				if (this.nrReaders <= 0)
					throw new InvalidOperationException("Not in a reading state.");

				this.nrReaders--;
				if (this.nrReaders > 0)
					return Task.FromResult(this.nrReaders);

				Next = this.LockNext();
			}

			Resume(Next);

			return Task.FromResult(0);
		}

		/// <summary>
		/// Ends the current lock-cycle, and locks the object for the next in line, if someone is waiting: Either a single writer,
		/// or all waiting to read. Must be called from within the critical section.
		///
		/// The lock is handed over, so that a method that ends a lock, and immediately asks for a new one, cannot keep getting
		/// access before those already waiting for it.
		/// </summary>
		/// <returns>Those given access, or null if no one was waiting.</returns>
		private ChunkedList<WaitRec> LockNext()
		{
			this.token++;
			this.start = 0;
			this.lockStackTrace = null;

			LinkedListNode<WaitRec> Loop = this.queue.First;
			if (Loop is null)
				return null;

			ChunkedList<WaitRec> Result = new ChunkedList<WaitRec>();

			this.token++;
			this.start = watch.ElapsedTicks;
			this.lockStackTrace = Loop.Value.StackTrace;

			if (Loop.Value.ForWriting)
			{
				this.isWriting = true;
				this.queue.Remove(Loop);
				Result.Add(Loop.Value);
			}
			else
			{
				while (!(Loop is null))
				{
					LinkedListNode<WaitRec> Next = Loop.Next;

					if (!Loop.Value.ForWriting)
					{
						Loop.Value.NrReaders = ++this.nrReaders;
						this.queue.Remove(Loop);
						Result.Add(Loop.Value);
					}

					Loop = Next;
				}
			}

			return Result;
		}

		private static void Resume(ChunkedList<WaitRec> Next)
		{
			if (!(Next is null))
			{
				foreach (WaitRec Rec in Next)
					Rec.Pending.TrySetResult(true);
			}
		}

		/// <summary>
		/// Stops waiting for access, unless access has already been given.
		/// </summary>
		/// <param name="Wait">Record of method waiting for access.</param>
		private void StopWaiting(WaitRec Wait)
		{
			lock (this.synchObj)
			{
				if (!this.queue.Remove(Wait))
					return;
			}

			Wait.Pending.TrySetResult(false);
		}

		/// <summary>
		/// Waits, at most <paramref name="Timeout"/> milliseconds, until object ready for reading.
		/// Each successful call to <see cref="TryBeginRead(int)"/> must be followed by exactly 
		/// one call to <see cref="EndRead"/>.
		/// </summary>
		/// <param name="Timeout">Timeout, in milliseconds.</param>
		public virtual async Task<bool> TryBeginRead(int Timeout)
		{
			WaitRec Wait = null;
			bool RecordStackTrace = false;

			lock (this.synchObj)
			{
				if (this.disposed)
					throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

				if (!this.isWriting)
				{
					if (this.nrReaders == 0)
					{
						this.start = watch.ElapsedTicks;
						this.token++;

						if (this.recordStackTraces)
							RecordStackTrace = true;
					}

					this.nrReaders++;
				}
				else if (Timeout <= 0)
					return false;
				else
				{
					Wait = new WaitRec(false, this.recordStackTraces);
					this.queue.AddLast(Wait);
				}
			}

			if (Wait is null)
			{
				if (RecordStackTrace)
					this.lockStackTrace = Environment.StackTrace;

				return true;
			}
			else
			{
				using (Timer Timer = new Timer((P) => this.StopWaiting(Wait), null, Timeout, System.Threading.Timeout.Infinite))
				{
					return await Wait.Pending.Task;
				}
			}
		}

		/// <summary>
		/// Waits until object ready for reading, or the attempt is cancelled.
		/// Each successful call to <see cref="TryBeginRead(CancellationToken)"/> must be followed 
		/// by exactly one call to <see cref="EndRead"/>.
		/// </summary>
		/// <param name="Cancel">Cancellation token</param>
		/// <returns>If a read lock was obtained (true), or the attempt was cancelled (false).</returns>
		public virtual async Task<bool> TryBeginRead(CancellationToken Cancel)
		{
			if (Cancel.CanBeCanceled)
			{
				WaitRec Wait = null;
				bool RecordStackTrace = false;

				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					if (!this.isWriting)
					{
						if (this.nrReaders == 0)
						{
							this.start = watch.ElapsedTicks;
							this.token++;

							if (this.recordStackTraces)
								RecordStackTrace = true;
						}

						this.nrReaders++;
					}
					else if (Cancel.IsCancellationRequested)
						return false;
					else
					{
						Wait = new WaitRec(false, this.recordStackTraces);
						this.queue.AddLast(Wait);
					}
				}

				if (Wait is null)
				{
					if (RecordStackTrace)
						this.lockStackTrace = Environment.StackTrace;

					return true;
				}
				else
				{
					using (CancellationTokenRegistration Registration = Cancel.Register(() => this.StopWaiting(Wait)))
					{
						return await Wait.Pending.Task;
					}
				}
			}
			else
			{
				await this.BeginRead();
				return true;
			}
		}

		/// <summary>
		/// Waits until object ready for writing.
		/// Each call to <see cref="BeginWrite"/> must be followed by exactly one call to <see cref="EndWrite"/>.
		/// </summary>
		public virtual async Task BeginWrite()
		{
			WaitRec Wait = null;
			bool RecordStackTrace = false;

			while (true)
			{
				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					if (this.nrReaders == 0 && !this.isWriting)
					{
						this.start = watch.ElapsedTicks;
						this.token++;
						this.isWriting = true;

						if (this.recordStackTraces)
							RecordStackTrace = true;
					}
					else
					{
						Wait = new WaitRec(true, this.recordStackTraces);
						this.queue.AddLast(Wait);
					}
				}

				if (Wait is null)
				{
					if (RecordStackTrace)
						this.lockStackTrace = Environment.StackTrace;

					return;
				}
				else if (await Wait.Pending.Task)
					return;
				else
					Wait = null;	// All locks were unlocked: Tries again.
			}
		}

		/// <summary>
		/// Ends a writing session of the object.
		/// Must be called once for each call to <see cref="BeginWrite"/> or successful call to <see cref="TryBeginWrite(int)"/>.
		/// </summary>
		public virtual Task EndWrite()
		{
			if (this.disposed)
				throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

			ChunkedList<WaitRec> Next;

			lock (this.synchObj)
			{
				if (!this.isWriting)
					throw new InvalidOperationException("Not in a writing state.");

				this.isWriting = false;
				Next = this.LockNext();
			}

			Resume(Next);

			return Task.CompletedTask;
		}

		/// <summary>
		/// Waits, at most <paramref name="Timeout"/> milliseconds, until object ready for writing.
		/// Each successful call to <see cref="TryBeginWrite(int)"/> must be followed by exactly one call to <see cref="EndWrite"/>.
		/// </summary>
		/// <param name="Timeout">Timeout, in milliseconds.</param>
		/// <returns>If a write lock was obtained within the given time.</returns>
		public virtual async Task<bool> TryBeginWrite(int Timeout)
		{
			WaitRec Wait = null;
			bool RecordStackTrace = false;

			lock (this.synchObj)
			{
				if (this.disposed)
					throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

				if (this.nrReaders == 0 && !this.isWriting)
				{
					this.start = watch.ElapsedTicks;
					this.token++;
					this.isWriting = true;

					if (this.recordStackTraces)
						RecordStackTrace = true;
				}
				else if (Timeout <= 0)
					return false;
				else
				{
					Wait = new WaitRec(true, this.recordStackTraces);
					this.queue.AddLast(Wait);
				}
			}

			if (Wait is null)
			{
				if (RecordStackTrace)
					this.lockStackTrace = Environment.StackTrace;

				return true;
			}
			else
			{
				using (Timer Timer = new Timer((P) => this.StopWaiting(Wait), null, Timeout, System.Threading.Timeout.Infinite))
				{
					return await Wait.Pending.Task;
				}
			}
		}

		/// <summary>
		/// Waits until object ready for writing, or the attempt is cancelled.
		/// Each successful call to <see cref="TryBeginWrite(CancellationToken)"/> must be followed 
		/// by exactly one call to <see cref="EndWrite"/>.
		/// </summary>
		/// <param name="Cancel">Cancellation token</param>
		/// <returns>If a write lock was obtained (true), or the attempt was cancelled (false).</returns>
		public virtual async Task<bool> TryBeginWrite(CancellationToken Cancel)
		{
			if (Cancel.CanBeCanceled)
			{
				WaitRec Wait = null;
				bool RecordStackTrace = false;

				lock (this.synchObj)
				{
					if (this.disposed)
						throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));

					if (this.nrReaders == 0 && !this.isWriting)
					{
						this.start = watch.ElapsedTicks;
						this.token++;
						this.isWriting = true;

						if (this.recordStackTraces)
							RecordStackTrace = true;
					}
					else if (Cancel.IsCancellationRequested)
						return false;
					else
					{
						Wait = new WaitRec(true, this.recordStackTraces);
						this.queue.AddLast(Wait);
					}
				}

				if (Wait is null)
				{
					if (RecordStackTrace)
						this.lockStackTrace = Environment.StackTrace;

					return true;
				}
				else
				{
					using (CancellationTokenRegistration Registration = Cancel.Register(() => this.StopWaiting(Wait)))
					{
						return await Wait.Pending.Task;
					}
				}
			}
			else
			{
				await this.BeginWrite();
				return true;
			}
		}

		/// <summary>
		/// Unlocks all locks on the object.
		/// </summary>
		public virtual Task Unlock()
		{
			LinkedList<WaitRec> List;

			lock (this.synchObj)
			{
				this.nrReaders = 0;
				this.isWriting = false;
				this.token++;
				this.start = 0;

				if (this.recordStackTraces)
					this.lockStackTrace = null;

				List = this.queue;
				this.queue = new LinkedList<WaitRec>();
			}

			foreach (WaitRec Rec in List)
				Rec.Pending.TrySetResult(false);

			return Task.CompletedTask;
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public virtual void Dispose()
		{
			if (this.disposed)
				throw new ObjectDisposedException(nameof(MultiReadSingleWriteObject));
			else
			{
				this.disposed = true;
				this.Unlock();
			}
		}

	}
}
