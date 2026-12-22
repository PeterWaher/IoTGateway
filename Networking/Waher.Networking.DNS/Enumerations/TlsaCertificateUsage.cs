namespace Waher.Networking.DNS.Enumerations
{
	/// <summary>
	/// How a TLSA record constrains the certificate a TLS server presents (RFC 6698, section 2.1.1, and RFC 7218).
	/// </summary>
	public enum TlsaCertificateUsage
	{
		/// <summary>
		/// CA constraint: a CA certificate, which must also pass normal (PKIX) validation, in the server's chain.
		/// </summary>
		PKIX_TA = 0,

		/// <summary>
		/// Service certificate constraint: the server's own certificate, which must also pass normal (PKIX) validation.
		/// </summary>
		PKIX_EE = 1,

		/// <summary>
		/// Trust anchor assertion: a certificate to use as trust anchor for the server's chain, without other CAs.
		/// </summary>
		DANE_TA = 2,

		/// <summary>
		/// Domain-issued certificate: the server's own certificate, without PKIX validation.
		/// </summary>
		DANE_EE = 3
	}
}
