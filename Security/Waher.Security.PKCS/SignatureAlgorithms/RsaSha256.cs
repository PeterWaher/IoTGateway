using System.Security.Cryptography;
using Waher.Runtime.Inventory;

namespace Waher.Security.PKCS.SignatureAlgorithms
{
	/// <summary>
	/// RSA with SHA-256 signatures
	/// </summary>
	public class RsaSha256 : Rsa
	{
		/// <summary>
		/// RSA with SHA-256 signatures. The algorithm has no key: Instances with keys are
		/// created using <see cref="Create(RSA)"/>, when the algorithm is found by Object
		/// Identifier.
		/// </summary>
		public RsaSha256()
			: base()
		{
		}

		/// <summary>
		/// RSA with SHA-256 signatures
		/// </summary>
		/// <param name="RSA">RSA cryptogaphic service provider.</param>
		public RsaSha256(RSA RSA)
			: base(RSA)
		{
		}

		/// <summary>
		/// Object Identity for the Hash algorithm.
		/// </summary>
		public override string HashAlgorithmOID => "1.2.840.113549.1.1.11";

		/// <summary>
		/// Name of hash algorithm to use for signatues.
		/// </summary>
		public override HashAlgorithmName HashAlgorithmName => HashAlgorithmName.SHA256;

		/// <summary>
		/// Creates a new instance of the algorithm, using an RSA key.
		/// </summary>
		/// <param name="RSA">RSA cryptogaphic service provider.</param>
		/// <returns>New instance of the algorithm.</returns>
		public override Rsa Create(RSA RSA)
		{
			return new RsaSha256(RSA);
		}

		/// <summary>
		/// How well the algorithm supports a key, when an algorithm is selected for a key.
		/// RSA with SHA-256 is selected for RSA keys.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <returns>How well the algorithm supports the key.</returns>
		public override Grade Supports(AsymmetricAlgorithm Key)
		{
			if (Key is RSA && this.SupportedByOS)
				return Grade.Ok;
			else
				return Grade.NotAtAll;
		}
	}
}
