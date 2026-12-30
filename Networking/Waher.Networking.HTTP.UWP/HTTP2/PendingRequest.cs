using System;
using System.Threading;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.HTTP2
{
	/// <summary>
	/// Contains information about a pending request to send data over an HTTP/2
	/// stream to a client.
	/// </summary>
	internal class PendingRequest
	{
		private readonly TaskCompletionSource<int> request = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
		private readonly CancellationTokenRegistration registration;

		/// <summary>
		/// Contains information about a pending request to send data over an HTTP/2
		/// stream to a client.
		/// </summary>
		/// <param name="Requested">Number of bytes requested.</param>
		/// <param name="CancellationToken">Optional Cancellation token</param>
		public PendingRequest(int Requested, CancellationToken? CancellationToken)
		{
			this.Requested = Requested;

			if (CancellationToken.HasValue && CancellationToken.Value.CanBeCanceled)
				this.registration = CancellationToken.Value.Register(() => this.request.TrySetException(new OperationCanceledException()));
		}

		/// <summary>
		/// Task that can be used to await for the request to be fully or partially
		/// fulfilled. It returns the number of bytes that can be sent. If negative,
		/// the stream has been closed.
		/// </summary>
		public Task<int> Task => this.request.Task;

		/// <summary>
		/// Number of bytes requested.
		/// </summary>
		public int Requested { get; }

		/// <summary>
		/// Completes the request.
		/// </summary>
		/// <param name="NrBytes">Number of bytes that can be sent. Negative, if the stream has been closed.</param>
		/// <returns>If the request was completed. If not, it has been cancelled.</returns>
		public bool Complete(int NrBytes)
		{
			this.registration.Dispose();	// The token can remain for as long as the connection.

			return this.request.TrySetResult(NrBytes);
		}
	}
}
