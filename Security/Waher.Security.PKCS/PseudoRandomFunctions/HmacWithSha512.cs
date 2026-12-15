using Waher.Security.PKCS.Certificates.PKCS5v2_1;
using Waher.Security.PKCS.HashAlgorithms;

namespace Waher.Security.PKCS.PseudoRandomFunctions
{
	/// <summary>
	/// HMAC-SHA512 pseudo-random function (§B.1.2, RFC 8018), identified by
	/// id-hmacWithSHA512.
	/// </summary>
	public class HmacWithSha512 : Hmac
	{
		/// <summary>
		/// HMAC-SHA512 pseudo-random function (§B.1.2, RFC 8018), identified by
		/// id-hmacWithSHA512.
		/// </summary>
		public HmacWithSha512()
			: base(new Sha512())
		{
		}

		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_hmacWithSHA512.Oid;
	}
}
