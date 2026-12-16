using Waher.Security.SHA3.Definitions.SHA3_OIDs_2023;

namespace Waher.Security.SHA3
{
	/// <summary>
	/// Implements the SHA3-224 hash function, as defined in section 6.1
	/// in the NIST FIPS 202:
	/// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.202.pdf
	/// </summary>
	public class SHA3_224 : Keccak1600
	{
		/// <summary>
		/// Implements the SHA3-224 hash function, as defined in section 6.1
		/// in the NIST FIPS 202:
		/// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.202.pdf
		/// </summary>
		public SHA3_224()
			: base(448, 0b10, 2, 224)
		{
		}

		/// <summary>
		/// Object Identity of the hash function: id-sha3-224.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_sha3_224.Oid;
	}
}
