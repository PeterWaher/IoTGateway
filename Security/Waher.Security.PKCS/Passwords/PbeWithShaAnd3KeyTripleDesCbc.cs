using System.Security.Cryptography;
using Waher.Security.PKCS.Certificates.PKCS_12;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Pfx;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Implements pbeWithSHAAnd3-KeyTripleDES-CBC (§C, RFC 7292): Three-key Triple DES in CBC
	/// mode, using a 192-bit key and a 64-bit initialization vector derived from the password
	/// using SHA-1.
	/// </summary>
	public class PbeWithShaAnd3KeyTripleDesCbc : PbePkcs12
	{
		/// <summary>
		/// Implements pbeWithSHAAnd3-KeyTripleDES-CBC (§C, RFC 7292). The password is empty:
		/// Instances protected by a password are created using <see cref="Create(string, int)"/>,
		/// when the algorithm is found by Object Identifier.
		/// </summary>
		public PbeWithShaAnd3KeyTripleDesCbc()
			: this(string.Empty, PfxEncoder.DefaultIterations)
		{
		}

		/// <summary>
		/// Implements pbeWithSHAAnd3-KeyTripleDES-CBC (§C, RFC 7292).
		/// </summary>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations</param>
		public PbeWithShaAnd3KeyTripleDesCbc(string Password, int Iterations)
			: base(Password, Iterations, 24, 8, new Sha1())
		{
		}

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.pbeWithSHAAnd3_KeyTripleDES_CBC.Oid;

		/// <summary>
		/// Creates a new instance of the algorithm.
		/// </summary>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations</param>
		/// <returns>New instance of the algorithm.</returns>
		public override IPasswordEncryption Create(string Password, int Iterations)
		{
			return new PbeWithShaAnd3KeyTripleDesCbc(Password, Iterations);
		}

		/// <summary>
		/// Creates the symmetric cipher used to encrypt and decrypt data.
		/// </summary>
		/// <returns>Symmetric cipher.</returns>
		protected override SymmetricAlgorithm CreateCipher()
		{
			return TripleDES.Create();
		}
	}
}
