namespace Waher.Networking.XMPP.Events
{
	/// <summary>
	/// Event arguments for message delivery events.
	/// </summary>
	public class MessageDeliveryEventArgs : DeliveryEventArgs
	{
		private readonly XmppException stanzaError;

		/// <summary>
		/// Event arguments for message delivery events.
		/// </summary>
		/// <param name="State">State object</param>
		///	<param name="Ok">If delivery was successful.</param>
		/// <param name="StanzaError">Any stanza error returned.</param>
		public MessageDeliveryEventArgs(object State, bool Ok, XmppException StanzaError)
			: base(State, Ok)
		{
			this.stanzaError = StanzaError;
		}

		/// <summary>
		/// Any stanza error returned.
		/// </summary>
		public XmppException StanzaError => this.stanzaError;
	}
}
