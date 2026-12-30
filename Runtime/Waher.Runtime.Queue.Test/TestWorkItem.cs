namespace Waher.Runtime.Queue.Test
{
	/// <summary>
	/// Work item that calls a method when it is executed.
	/// </summary>
	/// <param name="Method">Method to call.</param>
	internal sealed class TestWorkItem(Func<CancellationToken, Task> Method)
		: WorkItem
	{
		private readonly Func<CancellationToken, Task> method = Method;

		/// <summary>
		/// Work item that calls a method when it is executed.
		/// </summary>
		/// <param name="Method">Method to call.</param>
		public TestWorkItem(Action Method)
			: this(Cancel =>
			{
				Method();
				return Task.CompletedTask;
			})
		{
		}

		/// <summary>
		/// Executes the operation.
		/// </summary>
		/// <param name="Cancel">Cancellation token.</param>
		public override Task Execute(CancellationToken Cancel)
		{
			return this.method(Cancel);
		}
	}
}
