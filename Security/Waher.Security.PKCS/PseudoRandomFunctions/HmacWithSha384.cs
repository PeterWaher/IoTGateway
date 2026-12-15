using Waher.Security.PKCS.Certificates.PKCS5v2_1;
using Waher.Security.PKCS.HashAlgorithms;

namespace Waher.Security.PKCS.PseudoRandomFunctions
{
	/// <summary>
	/// HMAC-SHA384 pseudo-random function (§B.1.2, RFC 8018), identified by
	/// id-hmacWithSHA384.
	/// </summary>
	public class HmacWithSha384 : Hmac
	{
		/// <summary>
		/// HMAC-SHA384 pseudo-random function (§B.1.2, RFC 8018), identified by
		/// id-hmacWithSHA384.
		/// </summary>
		public HmacWithSha384()
			: base(new Sha384())
		{
		}

		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_hmacWithSHA384.Oid;
	}
}
