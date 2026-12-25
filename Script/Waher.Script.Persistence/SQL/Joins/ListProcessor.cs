using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Runtime.Collections;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Puts processed objects in a list.
	/// </summary>
	internal class ListProcessor : IProcessor<object>
	{
		private readonly ChunkedList<object> objects = new ChunkedList<object>();

		/// <summary>
		/// Puts processed objects in a list.
		/// </summary>
		public ListProcessor()
		{
		}

		/// <summary>
		/// Processed objects.
		/// </summary>
		public ChunkedList<object> Objects => this.objects;

		/// <summary>
		/// If the processor operates asynchronously.
		/// </summary>
		public bool IsAsynchronous => false;

		/// <summary>
		/// Processes an object.
		/// </summary>
		/// <param name="Object">Object to process.</param>
		/// <returns>If processing should continue.</returns>
		public bool Process(object Object)
		{
			this.objects.Add(Object);
			return true;
		}

		/// <summary>
		/// Processes an object.
		/// </summary>
		/// <param name="Object">Object to process.</param>
		/// <returns>If processing should continue.</returns>
		public Task<bool> ProcessAsync(object Object) => Task.FromResult(this.Process(Object));

		/// <summary>
		/// Called when all objects have been processed.
		/// </summary>
		/// <returns>If processing should continue.</returns>
		public bool Flush() => true;

		/// <summary>
		/// Called when all objects have been processed.
		/// </summary>
		/// <returns>If processing should continue.</returns>
		public Task<bool> FlushAsync() => Task.FromResult(true);
	}
}
