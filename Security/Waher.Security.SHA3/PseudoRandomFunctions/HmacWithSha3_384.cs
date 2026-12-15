namespace Waher.Security.SHA3.PseudoRandomFunctions
{
	/// <summary>
	/// HMAC-SHA3-384 pseudo-random function (NIST SP 800-224), identified by
	/// id-hmacWithSHA3-384.
	/// </summary>
	public class HmacWithSha3_384 : HmacWithSha3
	{
		private static readonly string oid = GetOID(15);

		/// <summary>
		/// HMAC-SHA3-384 pseudo-random function (NIST SP 800-224), identified by
		/// id-hmacWithSHA3-384.
		/// </summary>
		public HmacWithSha3_384()
			: base(new SHA3_384())
		{
		}

		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		public override string AlgorithmOID => oid;
	}
}
