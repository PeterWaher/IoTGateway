namespace Waher.Networking.DNS.Enumerations
{
	/// <summary>
	/// Digest algorithms used in DS records (IANA registry "Delegation Signer (DS) Resource Record (RR) Type Digest
	/// Algorithms").
	/// </summary>
	public enum DsDigestType
	{
		/// <summary>
		/// SHA-1 [RFC3658]
		/// </summary>
		SHA1 = 1,

		/// <summary>
		/// SHA-256 [RFC4509]
		/// </summary>
		SHA256 = 2,

		/// <summary>
		/// GOST R 34.11-94 [RFC5933]
		/// </summary>
		GOST = 3,

		/// <summary>
		/// SHA-384 [RFC6605]
		/// </summary>
		SHA384 = 4
	}
}
