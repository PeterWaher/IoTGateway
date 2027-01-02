using System.Xml;
using Waher.Networking.XMPP.Events;

namespace Waher.Networking.XMPP.Contracts.EventArguments
{
	/// <summary>
	/// Event arguments for legal identity petitions
	/// </summary>
	public class LegalIdentityPetitionEventArgs : PetitionEventArgs
	{
		private readonly string requestedIdentityId;

		/// <summary>
		/// Event arguments for legal identity petitions
		/// </summary>
		/// <param name="e">Message event arguments.</param>
		/// <param name="RequestorIdentity">Legal Identity of entity making the request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="RequestedIdentityId">Petition for this legal identity.</param>
		/// <param name="PetitionId">Petition ID. Identifies the petition.</param>
		/// <param name="Purpose">Purpose of petitioning the identity information.</param>
		/// <param name="ClientEndpoint">Remote endpoint of remote party client.</param>
		/// <param name="Context">Any machine-readable context XML element available in the petition.</param>
		/// <param name="Properties">Names of requested properties. If the petition is accepted, only
		/// these are returned. If null, all properties are returned.</param>
		/// <param name="Attachments">Names of requested attachments (file names without extensions).
		/// If the petition is accepted, only these are returned. If null, all attachments are returned.</param>
		public LegalIdentityPetitionEventArgs(MessageEventArgs e, LegalIdentity RequestorIdentity, string RequestorBareJid,
			string RequestedIdentityId, string PetitionId, string Purpose, string ClientEndpoint, XmlElement Context,
			string[] Properties, string[] Attachments)
			: base(e, RequestorIdentity, RequestorBareJid, PetitionId, Purpose, ClientEndpoint, Context, Properties, Attachments)
		{
			this.requestedIdentityId = RequestedIdentityId;
		}

		/// <summary>
		/// Requested identity ID
		/// </summary>
		public string RequestedIdentityId => this.requestedIdentityId;
	}
}
