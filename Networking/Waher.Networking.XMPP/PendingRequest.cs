using System;
using Waher.Events;
using Waher.Networking.XMPP.Events;

namespace Waher.Networking.XMPP
{
	/// <summary>
	/// Contains information about a pending IQ request.
	/// </summary>
	internal class PendingRequest
	{
		private readonly EventHandlerAsync<IqResultEventArgs> iqCallback;
		private readonly EventHandlerAsync<PresenceEventArgs> presenceCallback;
		private DateTime timeout;
		private readonly string to;
		private string xml;
		private readonly object state;
		private int retryTimeout;
		private int nrRetries;
		private readonly int maxRetryTimeout;
		private readonly uint seqNr;
		private readonly bool dropOff;

		internal PendingRequest(uint SeqNr, EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries, bool DropOff, int MaxRetryTimeout, 
			string To)
		{
			this.seqNr = SeqNr;
			this.iqCallback = Callback;
			this.presenceCallback = null;
			this.state = State;
			this.retryTimeout = RetryTimeout;
			this.nrRetries = NrRetries;
			this.maxRetryTimeout = MaxRetryTimeout;
			this.dropOff = DropOff;
			this.to = To;

			this.timeout = DateTime.Now.AddMilliseconds(RetryTimeout);
		}

		internal PendingRequest(uint SeqNr, EventHandlerAsync<PresenceEventArgs> Callback, object State, int RetryTimeout, int NrRetries, bool DropOff, int MaxRetryTimeout,
			string To)
		{
			this.seqNr = SeqNr;
			this.iqCallback = null;
			this.presenceCallback = Callback;
			this.state = State;
			this.retryTimeout = RetryTimeout;
			this.nrRetries = NrRetries;
			this.maxRetryTimeout = MaxRetryTimeout;
			this.dropOff = DropOff;
			this.to = To;

			this.timeout = DateTime.Now.AddMilliseconds(RetryTimeout);
		}

		/// <summary>
		/// Sequence number.
		/// </summary>
		public uint SeqNr => this.seqNr;

		/// <summary>
		/// To
		/// </summary>
		public string To => this.to;

		/// <summary>
		/// Request XML
		/// </summary>
		public string Xml
		{
			get => this.xml;
			internal set => this.xml = value;
		}

		/// <summary>
		/// Callback method (for IQ stanzas) to call when a result or error is returned.
		/// </summary>
		public EventHandlerAsync<IqResultEventArgs> IqCallback => this.iqCallback;

		/// <summary>
		/// Callback method (for Presence stanzas) to call when a result or error is returned.
		/// </summary>
		public EventHandlerAsync<PresenceEventArgs> PresenceCallback => this.presenceCallback;

		/// <summary>
		/// State object passed in the original request.
		/// </summary>
		public object State => this.state;

		/// <summary>
		/// Retry Timeout, in milliseconds.
		/// </summary>
		public int RetryTimeout => this.retryTimeout;

		/// <summary>
		/// Number of retries (left).
		/// </summary>
		public int NrRetries => this.nrRetries;

		/// <summary>
		/// Maximum retry timeout. Used if <see cref="DropOff"/> is true.
		/// </summary>
		public int MaxRetryTimeout => this.maxRetryTimeout;

		/// <summary>
		/// If the retry timeout should be doubled between retries (true), or if the same retry timeout should be used for all retries.
		/// The retry timeout will never exceed <see cref="MaxRetryTimeout"/>.
		/// </summary>
		public bool DropOff => this.dropOff;

		/// <summary>
		/// When the requests times out.
		/// </summary>
		public DateTime Timeout 
		{
			get => this.timeout;
			internal set => this.timeout = value; 
		}

		/// <summary>
		/// Checks if the request can be retried.
		/// </summary>
		/// <returns>If the request can be retried.</returns>
		public bool CanRetry()
		{
			if (this.nrRetries-- <= 0)
				return false;

			if (this.dropOff)
			{
				int i = this.retryTimeout * 2;
				if (i < this.retryTimeout || this.retryTimeout > this.maxRetryTimeout)
					this.retryTimeout = this.maxRetryTimeout;
				else
					this.retryTimeout = i;
			}

			this.timeout = this.timeout.AddMilliseconds(this.retryTimeout);

			return true;
		}

		/// <summary>
		/// Checks if an IQ stanza can be the response to the request. Anyone who knows the address of the entity making the request can send
		/// stanzas to it, and the identities of requests are easy to guess. A response comes from the recipient of the request, or from the
		/// server the entity is connected to.
		/// </summary>
		/// <param name="From">Address of the sender of the stanza.</param>
		/// <param name="FromServer">If the stanza comes from the server the entity is connected to.</param>
		/// <returns>If the stanza can be the response to the request.</returns>
		public bool IsIqResponse(string From, bool FromServer)
		{
			if (!(this.presenceCallback is null))
				return false;

			if (FromServer)
				return true;

			// Resources are compared exactly: Occupants of a room can have nick-names that only differ in case.

			return !string.IsNullOrEmpty(this.to) &&
				string.Equals(XmppClient.GetBareJID(From), XmppClient.GetBareJID(this.to), StringComparison.OrdinalIgnoreCase) &&
				XmppClient.GetResource(From) == XmppClient.GetResource(this.to);
		}

		/// <summary>
		/// Checks if a presence stanza can be the response to the request. Others choose the identities of their presence stanzas themselves.
		/// A response comes from where the request was sent, but not necessarily from the same resource.
		/// </summary>
		/// <param name="FromBareJid">Bare address of the sender of the stanza.</param>
		/// <returns>If the stanza can be the response to the request.</returns>
		public bool IsPresenceResponse(string FromBareJid)
		{
			return !(this.presenceCallback is null) &&
				(string.IsNullOrEmpty(this.to) ||
				string.IsNullOrEmpty(FromBareJid) ||
				string.Equals(FromBareJid, XmppClient.GetBareJID(this.to), StringComparison.OrdinalIgnoreCase));
		}

	}
}
