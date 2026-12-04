namespace Waher.Security.PKCS
{
	/// <summary>
	/// Algorithms used to protect the contents of PKCS#12 (PFX) files.
	/// </summary>
	public enum PfxEncryption
	{
		/// <summary>
		/// Private keys and certificates are encrypted using PBES2 (RFC 8018), with PBKDF2 using
		/// HMAC-SHA256 as key derivation function, and AES-256 in CBC mode. The integrity of the
		/// file is protected using HMAC-SHA256. Supported by Windows 11, Windows Server 2019 and
		/// later versions of Windows, as well as by other operating systems.
		/// </summary>
		Aes256Sha256,

		/// <summary>
		/// Private keys and certificates are encrypted using pbeWithSHAAnd3-KeyTripleDES-CBC
		/// (RFC 7292, Appendix C). The integrity of the file is protected using HMAC-SHA1. Legacy
		/// algorithms, required by older versions of Windows.
		/// </summary>
		TripleDesSha1
	}
}
