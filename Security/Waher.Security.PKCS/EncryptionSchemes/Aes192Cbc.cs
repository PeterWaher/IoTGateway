using Waher.Security.PKCS.Certificates.PKCS5v2_1;

namespace Waher.Security.PKCS.EncryptionSchemes
{
	/// <summary>
	/// AES-192 in CBC mode (§B.2.5, RFC 8018), identified by aes192-CBC-PAD.
	/// </summary>
	public class Aes192Cbc : AesCbc
	{
		/// <summary>
		/// AES-192 in CBC mode (§B.2.5, RFC 8018), identified by aes192-CBC-PAD.
		/// </summary>
		public Aes192Cbc()
			: base(24)
		{
		}

		/// <summary>
		/// Object Identity for the scheme.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.aes192_CBC_PAD.Oid;
	}
}
