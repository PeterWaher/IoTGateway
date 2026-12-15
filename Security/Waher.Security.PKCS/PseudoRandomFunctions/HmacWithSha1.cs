using Waher.Security.PKCS.Certificates.PKCS5v2_1;
using Waher.Security.PKCS.HashAlgorithms;

namespace Waher.Security.PKCS.PseudoRandomFunctions
{
	/// <summary>
	/// HMAC-SHA1 pseudo-random function (§B.1.1, RFC 8018), identified by id-hmacWithSHA1. It
	/// is the default pseudo-random function of PBKDF2.
	/// </summary>
	public class HmacWithSha1 : Hmac
	{
		/// <summary>
		/// HMAC-SHA1 pseudo-random function (§B.1.1, RFC 8018), identified by id-hmacWithSHA1.
		/// </summary>
		public HmacWithSha1()
			: base(new Sha1())
		{
		}

		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_hmacWithSHA1.Oid;
	}
}
