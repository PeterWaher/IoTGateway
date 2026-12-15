using Waher.Security.PKCS.Certificates.PKCS5v2_1;
using Waher.Security.PKCS.HashAlgorithms;

namespace Waher.Security.PKCS.PseudoRandomFunctions
{
	/// <summary>
	/// HMAC-SHA256 pseudo-random function (§B.1.2, RFC 8018), identified by
	/// id-hmacWithSHA256.
	/// </summary>
	public class HmacWithSha256 : Hmac
	{
		/// <summary>
		/// HMAC-SHA256 pseudo-random function (§B.1.2, RFC 8018), identified by
		/// id-hmacWithSHA256.
		/// </summary>
		public HmacWithSha256()
			: base(new Sha256())
		{
		}

		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_hmacWithSHA256.Oid;
	}
}
