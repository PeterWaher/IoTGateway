namespace Waher.Networking.XMPP.RDP
{
	/// <summary>
	/// How the screen of a remote computer is sent to the client. Regardless of transport, it is end-to-end encrypted.
	/// </summary>
	public enum RemoteDesktopTransport
	{
		/// <summary>
		/// Over a peer-to-peer connection, directly from the remote computer.
		/// </summary>
		PeerToPeer,

		/// <summary>
		/// Over a stream that passes a SOCKS5 proxy.
		/// </summary>
		Socks5,

		/// <summary>
		/// In XMPP messages that pass the broker.
		/// </summary>
		Xmpp
	}
}
