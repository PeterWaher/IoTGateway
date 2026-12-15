using Waher.Security.PKCS.Certificates.PKCS5v2_1;

namespace Waher.Security.PKCS.EncryptionSchemes
{
	/// <summary>
	/// AES-256 in CBC mode (§B.2.5, RFC 8018), identified by aes256-CBC-PAD.
	/// </summary>
	public class Aes256Cbc : AesCbc
	{
		/// <summary>
		/// AES-256 in CBC mode (§B.2.5, RFC 8018), identified by aes256-CBC-PAD.
		/// </summary>
		public Aes256Cbc()
			: base(32)
		{
		}

		/// <summary>
		/// Object Identity for the scheme.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.aes256_CBC_PAD.Oid;
	}
}
