namespace Waher.Security.DTLS
{
	/// <summary>
	/// Event arguments for events raised when the remote endpoint of a DTLS session
	/// has changed, for instance due to NAT rebinding, as detected using Connection IDs
	/// (CID), as defined in RFC 9146.
	/// </summary>
	public class RemoteEndpointChangedEventArgs : RemoteEndpointEventArgs
	{
		private readonly object oldRemoteEndpoint;

		/// <summary>
		/// Event arguments for events raised when the remote endpoint of a DTLS session
		/// has changed, for instance due to NAT rebinding, as detected using Connection IDs
		/// (CID), as defined in RFC 9146.
		/// </summary>
		/// <param name="State">Remote endpoint state object.</param>
		/// <param name="OldRemoteEndpoint">Previous remote endpoint.</param>
		public RemoteEndpointChangedEventArgs(EndpointState State, object OldRemoteEndpoint)
			: base(State)
		{
			this.oldRemoteEndpoint = OldRemoteEndpoint;
		}

		/// <summary>
		/// Previous remote endpoint. The new remote endpoint is available in
		/// <see cref="RemoteEndpointEventArgs.RemoteEndpoint"/>.
		/// </summary>
		public object OldRemoteEndpoint => this.oldRemoteEndpoint;
	}
}
