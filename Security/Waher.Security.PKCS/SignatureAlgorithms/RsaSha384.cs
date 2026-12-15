using System.Security.Cryptography;

namespace Waher.Security.PKCS.SignatureAlgorithms
{
	/// <summary>
	/// RSA with SHA-384 signatures
	/// </summary>
	public class RsaSha384 : Rsa
	{
		/// <summary>
		/// RSA with SHA-384 signatures. The algorithm has no key: Instances with keys are
		/// created using <see cref="Create(RSA)"/>, when the algorithm is found by Object
		/// Identifier.
		/// </summary>
		public RsaSha384()
			: base()
		{
		}

		/// <summary>
		/// RSA with SHA-384 signatures
		/// </summary>
		/// <param name="RSA">RSA cryptogaphic service provider.</param>
		public RsaSha384(RSA RSA)
			: base(RSA)
		{
		}

		/// <summary>
		/// Object Identity for the Hash algorithm.
		/// </summary>
		public override string HashAlgorithmOID => "1.2.840.113549.1.1.12";

		/// <summary>
		/// Name of hash algorithm to use for signatues.
		/// </summary>
		public override HashAlgorithmName HashAlgorithmName => HashAlgorithmName.SHA384;

		/// <summary>
		/// Creates a new instance of the algorithm, using an RSA key.
		/// </summary>
		/// <param name="RSA">RSA cryptogaphic service provider.</param>
		/// <returns>New instance of the algorithm.</returns>
		public override Rsa Create(RSA RSA)
		{
			return new RsaSha384(RSA);
		}
	}
}
