using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Waher.Networking.XMPP.HTTPX
{
	/// <summary>
	/// Limits the number of requests that are processed at the same time. A request with a large response can take a long time, as its content
	/// is sent at the rate the client receives it. Requests that have to wait are processed in the order they were received.
	/// </summary>
	public class RequestLimiter
	{
		private const int MaxRequests = 1000;
		private const int MaxRequestsPerSender = 100;
		private const int MaxWaitingPerSender = 1000;

		private readonly Dictionary<string, SenderRequests> senders = new Dictionary<string, SenderRequests>(StringComparer.OrdinalIgnoreCase);
		private int nrRequests = 0;

		private class SenderRequests
		{
			public readonly LinkedList<WaitingRequest> Waiting = new LinkedList<WaitingRequest>();
			public long NrBytesWaiting = 0;
			public int NrRequests = 0;
		}

		private class WaitingRequest
		{
			public readonly TaskCompletionSource<bool> Turn = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			public long NrBytes;
		}

		/// <summary>
		/// Is called before a request is processed. If the request is accepted, <see cref="Leave"/> must be called when it has been processed.
		/// </summary>
		/// <param name="Sender">Sender of request.</param>
		/// <param name="NrBytes">Number of bytes of content received with the request. They are kept while the request waits.</param>
		/// <param name="Turn">Task to wait for, before the request is processed, or null, if it can be processed at once.</param>
		/// <returns>If the request is accepted. If false, the sender has too many requests waiting.</returns>
		public bool TryEnter(string Sender, long NrBytes, out Task Turn)
		{
			Turn = null;

			lock (this.senders)
			{
				if (!this.senders.TryGetValue(Sender, out SenderRequests Requests))
				{
					Requests = new SenderRequests();
					this.senders[Sender] = Requests;
				}

				this.StartWaitingLocked(Requests);

				if (this.CanStartLocked(Requests))
				{
					this.StartLocked(Requests);
					return true;
				}

				if (Requests.Waiting.Count >= MaxWaitingPerSender || !HttpxChunks.TryWait(NrBytes, ref Requests.NrBytesWaiting))
					return false;

				WaitingRequest Request = new WaitingRequest()
				{
					NrBytes = NrBytes
				};

				Requests.Waiting.AddLast(Request);
				Turn = Request.Turn.Task;

				return true;
			}
		}

		/// <summary>
		/// Is called when a request has been processed.
		/// </summary>
		/// <param name="Sender">Sender of request.</param>
		public void Leave(string Sender)
		{
			lock (this.senders)
			{
				SenderRequests Requests = this.senders[Sender];

				Requests.NrRequests--;
				this.nrRequests--;

				this.StartWaitingLocked(Requests);

				if (Requests.NrRequests == 0)
					this.senders.Remove(Sender);
			}
		}

		/// <summary>
		/// A sender can always have one request processed, regardless of how many requests others have sent.
		/// </summary>
		private bool CanStartLocked(SenderRequests Requests)
		{
			return Requests.NrRequests == 0 || (Requests.NrRequests < MaxRequestsPerSender && this.nrRequests < MaxRequests);
		}

		private void StartLocked(SenderRequests Requests)
		{
			Requests.NrRequests++;
			this.nrRequests++;
		}

		private void StartWaitingLocked(SenderRequests Requests)
		{
			while (!(Requests.Waiting.First is null) && this.CanStartLocked(Requests))
			{
				WaitingRequest Request = Requests.Waiting.First.Value;

				Requests.Waiting.RemoveFirst();
				HttpxChunks.StopWaiting(Request.NrBytes, ref Requests.NrBytesWaiting);

				this.StartLocked(Requests);
				Request.Turn.TrySetResult(true);
			}
		}
	}
}