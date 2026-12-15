using Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers;

namespace Waher.Security.SHA3
{
	/// <summary>
	/// Implements the SHA3-384 hash function, as defined in section 6.1
	/// in the NIST FIPS 202:
	/// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.202.pdf
	/// </summary>
	public class SHA3_384 : Keccak1600
	{
		/// <summary>
		/// Implements the SHA3-384 hash function, as defined in section 6.1
		/// in the NIST FIPS 202:
		/// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.202.pdf
		/// </summary>
		public SHA3_384()
			: base(768, 0b10, 2, 384)
		{
		}

		/// <summary>
		/// Object Identity of the hash function: id-sha3-384.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_sha3_384.Oid;
	}
}
