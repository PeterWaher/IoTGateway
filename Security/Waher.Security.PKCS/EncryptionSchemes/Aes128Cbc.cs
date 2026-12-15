using Waher.Security.PKCS.Certificates.PKCS5v2_1;

namespace Waher.Security.PKCS.EncryptionSchemes
{
	/// <summary>
	/// AES-128 in CBC mode (§B.2.5, RFC 8018), identified by aes128-CBC-PAD.
	/// </summary>
	public class Aes128Cbc : AesCbc
	{
		/// <summary>
		/// AES-128 in CBC mode (§B.2.5, RFC 8018), identified by aes128-CBC-PAD.
		/// </summary>
		public Aes128Cbc()
			: base(16)
		{
		}

		/// <summary>
		/// Object Identity for the scheme.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.aes128_CBC_PAD.Oid;
	}
}
