using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;

namespace Waher.Runtime.Queue
{
	/// <summary>
	/// Processes work tasks, in an asynchronous manner.
	/// </summary>
	public class AsyncProcessor<T> : IAsyncProcessor
		where T : class, IWorkItem
	{
		private readonly CancellationTokenSource[] cancelWaitSources;
		private readonly CancellationTokenSource[] cancelWorkSources;
		private readonly T[] currentWorkItem;
		private readonly Task[] processors;
		private readonly string name;
		private readonly int nrProcessors;
		private LinkedListNode<IAsyncProcessor> processorNode;
		private AsyncQueue<T> queue = new AsyncQueue<T>();
		private int nrProcessorsRunning;
		private bool terminating = false;
		private bool terminated = false;

		/// <summary>
		/// Processes work tasks, in an asynchronous manner.
		/// </summary>
		/// <param name="NrProcessors">Number of processors working in parallel.</param>
		[Obsolete("Use the constructor with a Name argument.")]
		public AsyncProcessor(int NrProcessors)
			: this(NrProcessors, Guid.NewGuid().ToString())
		{
		}

		/// <summary>
		/// Processes work tasks, in an asynchronous manner.
		/// </summary>
		/// <param name="NrProcessors">Number of processors working in parallel.</param>
		/// <param name="Name">Name of processor.</param>
		public AsyncProcessor(int NrProcessors, string Name)
		{
			if (NrProcessors <= 0)
				throw new ArgumentException("Number of processors must be positive.", nameof(NrProcessors));

			int i;

			this.name = Name;
			this.nrProcessors = this.nrProcessorsRunning = NrProcessors;
			this.processors = new Task[NrProcessors];

			this.cancelWaitSources = new CancellationTokenSource[NrProcessors];
			this.cancelWorkSources = new CancellationTokenSource[NrProcessors];
			this.currentWorkItem = new T[NrProcessors];
			this.processorNode = AsyncProcessors.RegisterProcessor(this);

			for (i = 0; i < this.nrProcessors; i++)
				this.processors[i] = this.PerformWork(i);
		}

		/// <summary>
		/// Stops processing tasks and disposes the queue.
		/// </summary>
		[Obsolete("Use the DisposeAsync() method.")]
		public void Dispose()
		{
			this.DisposeAsync().Wait();
		}

		/// <summary>
		/// Stops processing tasks and disposes the queue.
		/// </summary>
		public async Task DisposeAsync()
		{
			this.terminating = true;
			Thread.MemoryBarrier();     // Pairs with the registration of wait sources in PerformWork.

			if (!(this.processorNode is null))
			{
				AsyncProcessors.UnregisterProcessor(this.processorNode);
				this.processorNode = null;
			}

			if (!this.terminated)
			{
				for (int i = 0; i < this.nrProcessors; i++)
				{
					Cancel(this.cancelWaitSources[i]);
					Cancel(this.cancelWorkSources[i]);
				}

				await Task.WhenAll(this.processors);
				this.terminated = true;
			}

			this.queue?.Dispose();
			this.queue = null;
		}

		/// <summary>
		/// Closes the processor for new items, but continues to process queued items.
		/// </summary>
		public void CloseForTermination()
		{
			_ = this.CloseForTermination(false, 0);
		}

		/// <summary>
		/// Closes the processor for new items. If <paramref name="WaitForCompletion"/> is
		/// true, the method waits for queued items to be processed.
		/// </summary>
		/// <param name="WaitForCompletion">If the method should wait for queued items
		/// to be processed.</param>
		public Task CloseForTermination(bool WaitForCompletion)
		{
			return this.CloseForTermination(WaitForCompletion, int.MaxValue);
		}

		/// <summary>
		/// Closes the processor for new items. If <paramref name="WaitForCompletion"/> is
		/// true, the method waits for queued items to be processed.
		/// </summary>
		/// <param name="WaitForCompletion">If the method should wait for queued items
		/// to be processed.</param>
		/// <param name="Timeout">Timeout, in milliseconds. If this time is reached,
		/// current workers will be cancelled.</param>
		public async Task CloseForTermination(bool WaitForCompletion, int Timeout)
		{
			try
			{
				this.terminating = true;
				Thread.MemoryBarrier();     // Pairs with the registration of wait sources in PerformWork.

				for (int i = 0; i < this.nrProcessors; i++)
					Cancel(this.cancelWaitSources[i]);

				if (!this.terminated && Timeout > 0)
				{
					if (Timeout > 0 && Timeout < int.MaxValue)
					{
						_ = Task.Delay(Timeout).ContinueWith((_) =>
						{
							for (int i = 0; i < this.nrProcessors; i++)
								Cancel(this.cancelWorkSources[i]);
						});
					}

					if (WaitForCompletion)
						await Task.WhenAll(this.processors);

					this.terminated = true;
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Cancels an operation, if it has not already ended.
		/// </summary>
		/// <param name="Source">Cancellation source of the operation, or null if there is no operation.</param>
		private static void Cancel(CancellationTokenSource Source)
		{
			try
			{
				Source?.Cancel();
			}
			catch (ObjectDisposedException)
			{
				// The operation ended in the meantime.
			}
		}

		/// <summary>
		/// Queues a work item for processing. No information is returned wether the item
		/// was forwarded or discarded.
		/// </summary>
		/// <param name="Work">Item to process.</param>
		public void Queue(T Work)
		{
			if (!this.terminating)
				this.queue?.Queue(Work);
		}

		/// <summary>
		/// Forwards a work item for processing.
		/// </summary>
		/// <param name="Work">Item to process.</param>
		/// <returns>If item was forwarded for processing (true), or if it was discarded (false).</returns>
		public Task<bool> Forward(T Work)
		{
			if (!this.terminating)
				return this.queue?.Forward(Work) ?? Task.FromResult(false);
			else
				return Task.FromResult(false);
		}

		/// <summary>
		/// Name of processor.
		/// </summary>
		public string Name => this.name;

		/// <summary>
		/// If the console worker is being terminated.
		/// </summary>
		public bool Terminating => this.terminating;

		/// <summary>
		/// If the console worker has been terminated.
		/// </summary>
		public bool Terminated => this.terminated;

		/// <summary>
		/// Number of items in queue.
		/// </summary>
		public int QueueSize => this.queue?.CountItems ?? 0;

		/// <summary>
		/// If processor is idle, i.e. if it only waits for new items, or has ended.
		/// </summary>
		public bool Idle => this.queue?.CountSubscribers == this.nrProcessors || this.nrProcessorsRunning == 0;

		/// <summary>
		/// Performs console operations.
		/// </summary>
		/// <param name="ProcessorIndex">Index of processor.</param>
		private async Task PerformWork(int ProcessorIndex)
		{
			try
			{
				ProcessorEventArgs e = new ProcessorEventArgs(ProcessorIndex);
				T Item;
				Task<T> Task;

				while (true)
				{
					if (this.terminating)
					{
						if (!(this.queue?.TryGetItem(out Item) ?? false))
							break;
					}
					else
					{
						using (CancellationTokenSource Cancel = new CancellationTokenSource())
						{
							Interlocked.Exchange(ref this.cancelWaitSources[ProcessorIndex], Cancel);
							try
							{
								if (this.terminating)
									continue;   // Termination began before the source was registered, so nobody will cancel it.

								Task = this.queue?.Wait(Cancel.Token);
								if (Task is null)
									break;

								Thread.MemoryBarrier();     // Pairs with the registration of event handlers in WaitUntilIdle.

								// Handlers are read before the state is checked. Those who begin to wait after the check may have queued new
								// items, and must not be told that the processor is idle.

								EventHandlerAsync<ProcessorEventArgs> h = this.OnIdle;

								if (!Task.IsCompleted && this.queue?.CountSubscribers == this.nrProcessors)
									await h.Raise(this, e);

								Item = await Task;
								if (Item is null)
								{
									if (this.terminating)
										continue;   // Items may have been queued in the meantime.
									else
										break;
								}
							}
							finally
							{
								this.cancelWaitSources[ProcessorIndex] = null;
							}
						}
					}

					using (CancellationTokenSource Cancel = new CancellationTokenSource())
					{
						this.cancelWorkSources[ProcessorIndex] = Cancel;
						this.currentWorkItem[ProcessorIndex] = Item;
						try
						{
							await Item.Execute(Cancel.Token);
							Item.Processed(!Cancel.IsCancellationRequested);
						}
						catch (Exception ex)
						{
							Item.Processed(false);
							this.LogException(Item, ex);
						}
						finally
						{
							this.cancelWorkSources[ProcessorIndex] = null;
							this.currentWorkItem[ProcessorIndex] = default;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			if (Interlocked.Decrement(ref this.nrProcessorsRunning) == 0)
			{
				this.terminated = true;
				this.queue?.Dispose();  // Reports items that arrived too late as discarded. Otherwise, their senders could wait forever.

				await this.OnIdle.Raise(this, new ProcessorEventArgs(ProcessorIndex));
			}
		}

		/// <summary>
		/// Logs an exception that occurred while a work item was being processed.
		/// </summary>
		/// <param name="Item">Work item.</param>
		/// <param name="Exception">Exception that occurred.</param>
		protected virtual void LogException(T Item, Exception Exception)
		{
			Log.Exception(Exception);
		}

		/// <summary>
		/// Event raised when the processor becomes idle. It can be raised multiple
		/// times if more than one processor is used, once for each processor becoming idle.
		/// </summary>
		public event EventHandlerAsync<ProcessorEventArgs> OnIdle;

		/// <summary>
		/// Waits until the processor becomes idle.
		/// </summary>
		public async Task WaitUntilIdle()
		{
			TaskCompletionSource<bool> Idle = new TaskCompletionSource<bool>();

			Task OnIdle(object Sender, EventArgs e)
			{
				Task.Run(() => Idle.TrySetResult(true));
				return Task.CompletedTask;
			}
			;

			this.OnIdle += OnIdle;
			try
			{
				if (this.Idle)
					return;

				await Idle.Task;
			}
			finally
			{
				this.OnIdle -= OnIdle;
			}
		}
	}
}
