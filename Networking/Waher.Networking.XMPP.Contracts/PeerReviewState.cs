using System;
using System.Text;
using Waher.Persistence;
using Waher.Persistence.Attributes;

namespace Waher.Networking.XMPP.Contracts
{
	/// <summary>
	/// Contains information about a peer review the client has requested, for one of its identity applications.
	/// </summary>
	[CollectionName("PeerReviewStates")]
	[TypeName(TypeNameSerialization.None)]
	[Index("BareJid", "PetitionId")]
	public class PeerReviewState
	{
		private string objectId = null;
		private CaseInsensitiveString bareJid = CaseInsensitiveString.Empty;
		private string petitionId = string.Empty;
		private CaseInsensitiveString reviewerId = CaseInsensitiveString.Empty;
		private CaseInsensitiveString applicationId = CaseInsensitiveString.Empty;
		private DateTime timestamp = DateTime.MinValue;

		/// <summary>
		/// Contains information about a peer review the client has requested, for one of its identity applications.
		/// </summary>
		public PeerReviewState()
		{
		}

		/// <summary>
		/// Object ID
		/// </summary>
		[ObjectId]
		public string ObjectId
		{
			get => this.objectId;
			set => this.objectId = value;
		}

		/// <summary>
		/// Bare JID of client requesting the peer review.
		/// </summary>
		public CaseInsensitiveString BareJid
		{
			get => this.bareJid;
			set => this.bareJid = value;
		}

		/// <summary>
		/// Petition ID used in the request.
		/// </summary>
		public string PetitionId
		{
			get => this.petitionId;
			set => this.petitionId = value;
		}

		/// <summary>
		/// Legal ID of the reviewer.
		/// </summary>
		public CaseInsensitiveString ReviewerId
		{
			get => this.reviewerId;
			set => this.reviewerId = value;
		}

		/// <summary>
		/// Legal ID of the application to review.
		/// </summary>
		public CaseInsensitiveString ApplicationId
		{
			get => this.applicationId;
			set => this.applicationId = value;
		}

		/// <summary>
		/// When the peer review was requested.
		/// </summary>
		public DateTime Timestamp
		{
			get => this.timestamp;
			set => this.timestamp = value;
		}

		/// <summary>
		/// Checks if an address can be the address of the reviewer. Reviewers have accounts on the server that hosts their
		/// legal identities. The legal identities are hosted by a component on the server, whose name is a subdomain of the
		/// domain of the server.
		/// </summary>
		/// <param name="Jid">Address to check.</param>
		/// <returns>If the address is on the server of the reviewer.</returns>
		public bool IsOnReviewerServer(string Jid)
		{
			string Domain = XmppClient.GetDomain(Jid);
			string Component = XmppClient.GetDomain(this.reviewerId.Value);

			if (string.IsNullOrEmpty(Domain))
				return false;

			if (string.Equals(Domain, Component, StringComparison.OrdinalIgnoreCase))
				return true;

			int i = Component.IndexOf('.');

			return i >= 0 && string.Equals(Domain, Component[(i + 1)..], StringComparison.OrdinalIgnoreCase);
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(this.bareJid);
			sb.Append(", ");
			sb.Append(this.petitionId);
			sb.Append(", ");
			sb.Append(this.reviewerId);
			sb.Append(", ");
			sb.Append(this.applicationId);
			sb.Append(", ");
			sb.Append(this.timestamp.ToString());

			return sb.ToString();
		}
	}
}
