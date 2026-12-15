using Waher.Content.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers;
using Waher.Security.PKCS.PseudoRandomFunctions;

namespace Waher.Security.SHA3.PseudoRandomFunctions
{
	/// <summary>
	/// Abstract base class for pseudo-random functions using HMAC (RFC 2104) with a SHA-3
	/// hash function (NIST SP 800-224), identified by the id-hmacWithSHA3 Object Identifiers
	/// defined by NIST, for instance, when used by the key derivation function PBKDF2
	/// (§5.2, RFC 8018).
	/// </summary>
	public abstract class HmacWithSha3 : Hmac
	{
		/// <summary>
		/// Abstract base class for pseudo-random functions using HMAC (RFC 2104) with a SHA-3
		/// hash function (NIST SP 800-224), identified by the id-hmacWithSHA3 Object Identifiers
		/// defined by NIST, for instance, when used by the key derivation function PBKDF2
		/// (§5.2, RFC 8018).
		/// </summary>
		/// <param name="HashFunction">SHA-3 hash function used by HMAC.</param>
		public HmacWithSha3(Keccak1600 HashFunction)
			: base(HashFunction)
		{
		}

		/// <summary>
		/// Gets the Object Identity of a function defined by NIST, below hashAlgs.
		/// </summary>
		/// <param name="Number">Number of the function, below hashAlgs.</param>
		/// <returns>Object Identity.</returns>
		protected static string GetOID(uint Number)
		{
			return new ObjectId(_DefinedValues.hashAlgs, Number).Oid;
		}
	}
}
