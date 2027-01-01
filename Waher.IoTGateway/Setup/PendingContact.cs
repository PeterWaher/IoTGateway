using Waher.Persistence.Attributes;

namespace Waher.IoTGateway.Setup
{
	/// <summary>
	/// Contact defined by environment variables, that has not been processed yet.
	/// </summary>
	[TypeName(TypeNameSerialization.None)]
	public class PendingContact
	{
		/// <summary>
		/// Contact defined by environment variables, that has not been processed yet.
		/// </summary>
		public PendingContact()
		{
		}

		/// <summary>
		/// Bare JID of the contact.
		/// </summary>
		public string BareJid = string.Empty;

		/// <summary>
		/// Human-readable name of the contact. Empty, if not provided.
		/// </summary>
		[DefaultValueStringEmpty]
		public string Name = string.Empty;

		/// <summary>
		/// Groups the contact is to be added to. Null, if none.
		/// </summary>
		[DefaultValueNull]
		public string[] Groups = null;

		/// <summary>
		/// If the contact is to be added to the roster.
		/// </summary>
		[DefaultValue(false)]
		public bool Add = false;

		/// <summary>
		/// If a presence subscription request is to be sent to the contact.
		/// </summary>
		[DefaultValue(false)]
		public bool Subscribe = false;

		/// <summary>
		/// If a presence subscription request from the contact is to be accepted.
		/// </summary>
		[DefaultValue(false)]
		public bool Accept = false;
	}
}
