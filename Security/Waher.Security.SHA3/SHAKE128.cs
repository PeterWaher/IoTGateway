using Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers;

namespace Waher.Security.SHA3
{
	/// <summary>
	/// Implements the SHA3 SHAKE128 extendable-output functions, as defined in
	/// section 6.2 in the NIST FIPS 202:
	/// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.202.pdf
	/// </summary>
	/// <remarks>
	/// With an output of 256 bits, the function is identified by id-shake128, as used in
	/// Public Key Infrastructure (PKI) (RFC 8692, RFC 8702).
	/// </remarks>
	public class SHAKE128 : Keccak1600
	{
		/// <summary>
		/// Implements the SHA3 SHAKE128 extendable-output functions, as defined in
		/// section 6.2 in the NIST FIPS 202, with an output of 256 bits, as used in
		/// Public Key Infrastructure (PKI) (RFC 8692, RFC 8702):
		/// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.202.pdf
		/// </summary>
		public SHAKE128()
			: this(256)
		{
		}

        /// <summary>
        /// Implements the SHA3 SHAKE128 extendable-output functions, as defined in
        /// section 6.2 in the NIST FIPS 202:
        /// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.202.pdf
        /// </summary>
        /// <param name="DigestSize">Digest size, in bits.</param>
        public SHAKE128(int DigestSize)
			: base(256, 0b1111, 4, DigestSize)
		{
		}

		/// <summary>
		/// Object Identity of the function: id-shake128, if the output is 256 bits
		/// (RFC 8692, RFC 8702), or null, otherwise.
		/// </summary>
		public override string AlgorithmOID => this.HashSize == 32 ? _DefinedValues.id_shake128.Oid : null;
	}
}
