namespace Waher.Security.SHA3.PseudoRandomFunctions
{
	/// <summary>
	/// HMAC-SHA3-512 pseudo-random function (NIST SP 800-224), identified by
	/// id-hmacWithSHA3-512.
	/// </summary>
	public class HmacWithSha3_512 : HmacWithSha3
	{
		private static readonly string oid = GetOID(16);

		/// <summary>
		/// HMAC-SHA3-512 pseudo-random function (NIST SP 800-224), identified by
		/// id-hmacWithSHA3-512.
		/// </summary>
		public HmacWithSha3_512()
			: base(new SHA3_512())
		{
		}

		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		public override string AlgorithmOID => oid;
	}
}
