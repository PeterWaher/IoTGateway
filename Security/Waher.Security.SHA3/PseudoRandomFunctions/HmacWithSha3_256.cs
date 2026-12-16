using Waher.Security.SHA3.Definitions.SHA3_OIDs_2023;

namespace Waher.Security.SHA3.PseudoRandomFunctions
{
	/// <summary>
	/// HMAC-SHA3-256 pseudo-random function (NIST SP 800-224), identified by
	/// id-hmacWithSHA3-256.
	/// </summary>
	public class HmacWithSha3_256 : HmacWithSha3
	{
		/// <summary>
		/// HMAC-SHA3-256 pseudo-random function (NIST SP 800-224), identified by
		/// id-hmacWithSHA3-256.
		/// </summary>
		public HmacWithSha3_256()
			: base(new SHA3_256())
		{
		}

		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_hmacWithSHA3_256.Oid;
	}
}
