namespace Waher.Persistence.FullTextSearch.Test.Classes
{
	/// <summary>
	/// Pauses a reindexation once, when an object of class <see cref="ReindexTestClass"/> is about to be tokenized.
	/// </summary>
	public class ReindexPause : IDisposable
	{
		private readonly TaskCompletionSource<ReindexTestClass> paused = new(TaskCreationOptions.RunContinuationsAsynchronously);
		private readonly TaskCompletionSource resumed = new(TaskCreationOptions.RunContinuationsAsynchronously);

		/// <summary>
		/// Pauses a reindexation once, when an object of class <see cref="ReindexTestClass"/> is about to be tokenized.
		/// </summary>
		/// <param name="Condition">Condition for pausing the reindexation. By default, it is paused at the first object.</param>
		public ReindexPause(Predicate<ReindexTestClass>? Condition = null)
		{
			ReindexTokenizer.BeforeTokenize = (Object) =>
			{
				if ((Condition?.Invoke(Object) ?? true) && this.paused.TrySetResult(Object))
					return this.resumed.Task;
				else
					return Task.CompletedTask;
			};
		}

		/// <summary>
		/// Completes when the reindexation has been paused. Returns the object that is about to be tokenized.
		/// </summary>
		public Task<ReindexTestClass> Paused => this.paused.Task.WaitAsync(TimeSpan.FromSeconds(60));

		/// <summary>
		/// Lets the reindexation continue.
		/// </summary>
		public void Resume()
		{
			this.resumed.TrySetResult();
		}

		/// <summary>
		/// Lets the reindexation continue, without being paused again.
		/// </summary>
		public void Dispose()
		{
			ReindexTokenizer.BeforeTokenize = null;
			this.Resume();
			GC.SuppressFinalize(this);
		}
	}
}
