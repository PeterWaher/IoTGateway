namespace Waher.Networking.DNS.Enumerations
{
	/// <summary>
	/// DNSSEC algorithm numbers, used in DNSKEY, RRSIG and DS records (IANA registry "DNS Security Algorithm Numbers").
	/// </summary>
	public enum DnsSecAlgorithm
	{
		/// <summary>
		/// RSA/MD5 (deprecated) [RFC4034]
		/// </summary>
		RSAMD5 = 1,

		/// <summary>
		/// Diffie-Hellman [RFC2539]
		/// </summary>
		DH = 2,

		/// <summary>
		/// DSA/SHA-1 [RFC2536]
		/// </summary>
		DSA = 3,

		/// <summary>
		/// RSA/SHA-1 [RFC3110]
		/// </summary>
		RSASHA1 = 5,

		/// <summary>
		/// DSA-NSEC3-SHA1 [RFC5155]
		/// </summary>
		DSA_NSEC3_SHA1 = 6,

		/// <summary>
		/// RSASHA1-NSEC3-SHA1 [RFC5155]
		/// </summary>
		RSASHA1_NSEC3_SHA1 = 7,

		/// <summary>
		/// RSA/SHA-256 [RFC5702]
		/// </summary>
		RSASHA256 = 8,

		/// <summary>
		/// RSA/SHA-512 [RFC5702]
		/// </summary>
		RSASHA512 = 10,

		/// <summary>
		/// GOST R 34.10-2001 [RFC5933]
		/// </summary>
		ECC_GOST = 12,

		/// <summary>
		/// ECDSA Curve P-256 with SHA-256 [RFC6605]
		/// </summary>
		ECDSAP256SHA256 = 13,

		/// <summary>
		/// ECDSA Curve P-384 with SHA-384 [RFC6605]
		/// </summary>
		ECDSAP384SHA384 = 14,

		/// <summary>
		/// Ed25519 [RFC8080]
		/// </summary>
		ED25519 = 15,

		/// <summary>
		/// Ed448 [RFC8080]
		/// </summary>
		ED448 = 16
	}
}
