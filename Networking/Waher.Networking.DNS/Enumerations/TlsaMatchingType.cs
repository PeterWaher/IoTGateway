namespace Waher.Networking.DNS.Enumerations
{
	/// <summary>
	/// How the certificate association data of a TLSA record is presented (RFC 6698, section 2.1.3, and RFC 7218).
	/// </summary>
	public enum TlsaMatchingType
	{
		/// <summary>
		/// Exact match on the selected content.
		/// </summary>
		Full = 0,

		/// <summary>
		/// SHA-256 hash of the selected content.
		/// </summary>
		SHA2_256 = 1,

		/// <summary>
		/// SHA-512 hash of the selected content.
		/// </summary>
		SHA2_512 = 2
	}
}
