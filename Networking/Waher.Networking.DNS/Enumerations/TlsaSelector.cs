namespace Waher.Networking.DNS.Enumerations
{
	/// <summary>
	/// Which part of a certificate a TLSA record is matched against (RFC 6698, section 2.1.2, and RFC 7218).
	/// </summary>
	public enum TlsaSelector
	{
		/// <summary>
		/// The full certificate, DER-encoded.
		/// </summary>
		Cert = 0,

		/// <summary>
		/// The DER-encoded SubjectPublicKeyInfo of the certificate.
		/// </summary>
		SPKI = 1
	}
}
