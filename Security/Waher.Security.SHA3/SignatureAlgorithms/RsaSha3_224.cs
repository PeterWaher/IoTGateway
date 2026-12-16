using System.Security.Cryptography;
using Waher.Security.PKCS.SignatureAlgorithms;
using Waher.Security.SHA3.Definitions.SHA3_OIDs_2023;

namespace Waher.Security.SHA3.SignatureAlgorithms
{
	/// <summary>
	/// RSA with SHA3-224 signatures, using PKCS #1 v1.5 padding (RFC 9688).
	/// </summary>
	public class RsaSha3_224 : RsaSha3
	{
		private static readonly HashAlgorithmName hashAlgorithmName = new HashAlgorithmName("SHA3-224");

		/// <summary>
		/// RSA with SHA3-224 signatures. The algorithm has no key: Instances with keys are
		/// created using <see cref="Create(RSA)"/>, when the algorithm is found by Object
		/// Identifier.
		/// </summary>
		public RsaSha3_224()
			: base()
		{
		}

		/// <summary>
		/// RSA with SHA3-224 signatures.
		/// </summary>
		/// <param name="RSA">RSA cryptogaphic service provider.</param>
		public RsaSha3_224(RSA RSA)
			: base(RSA)
		{
		}

		/// <summary>
		/// Object Identity for the signature algorithm: id-rsassa-pkcs1-v1_5-with-sha3-224.
		/// </summary>
		public override string HashAlgorithmOID => _DefinedValues.id_rsassa_pkcs1_v1_5_with_sha3_224.Oid;

		/// <summary>
		/// Name of hash algorithm to use for signatues.
		/// </summary>
		public override HashAlgorithmName HashAlgorithmName => hashAlgorithmName;

		/// <summary>
		/// Creates an instance of the SHA-3 hash function used by the algorithm.
		/// </summary>
		/// <returns>Hash function.</returns>
		protected override Keccak1600 CreateHashFunction()
		{
			return new SHA3_224();
		}

		/// <summary>
		/// Creates a new instance of the algorithm, using an RSA key.
		/// </summary>
		/// <param name="RSA">RSA cryptogaphic service provider.</param>
		/// <returns>New instance of the algorithm.</returns>
		public override Rsa Create(RSA RSA)
		{
			return new RsaSha3_224(RSA);
		}
	}
}
