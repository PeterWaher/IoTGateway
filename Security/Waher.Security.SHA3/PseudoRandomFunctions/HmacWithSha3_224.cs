namespace Waher.Security.SHA3.PseudoRandomFunctions
{
	/// <summary>
	/// HMAC-SHA3-224 pseudo-random function (NIST SP 800-224), identified by
	/// id-hmacWithSHA3-224.
	/// </summary>
	public class HmacWithSha3_224 : HmacWithSha3
	{
		private static readonly string oid = GetOID(13);

		/// <summary>
		/// HMAC-SHA3-224 pseudo-random function (NIST SP 800-224), identified by
		/// id-hmacWithSHA3-224.
		/// </summary>
		public HmacWithSha3_224()
			: base(new SHA3_224())
		{
		}

		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		public override string AlgorithmOID => oid;
	}
}
