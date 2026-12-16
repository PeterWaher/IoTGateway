using System.Security.Cryptography;
using Waher.Security.PKCS.Certificates.PKCS_12;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Pfx;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Implements pbeWithSHAAnd2-KeyTripleDES-CBC (§C, RFC 7292): Two-key Triple DES in CBC
	/// mode, using a 128-bit key and a 64-bit initialization vector derived from the password
	/// using SHA-1.
	/// </summary>
	/// <remarks>
	/// Two-key Triple DES is weaker than three-key Triple DES. The algorithm is provided to
	/// decrypt data encrypted by other applications. Use
	/// <see cref="PbeWithShaAnd3KeyTripleDesCbc"/> or <see cref="Pbes2Aes256Cbc"/> to encrypt
	/// data.
	/// </remarks>
	public class PbeWithShaAnd2KeyTripleDesCbc : PbePkcs12
	{
		/// <summary>
		/// Implements pbeWithSHAAnd2-KeyTripleDES-CBC (§C, RFC 7292). The password is empty:
		/// Instances protected by a password are created using <see cref="Create(string, int)"/>,
		/// when the algorithm is found by Object Identifier.
		/// </summary>
		public PbeWithShaAnd2KeyTripleDesCbc()
			: this(string.Empty, PfxEncoder.DefaultIterations)
		{
		}

		/// <summary>
		/// Implements pbeWithSHAAnd2-KeyTripleDES-CBC (§C, RFC 7292).
		/// </summary>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations</param>
		public PbeWithShaAnd2KeyTripleDesCbc(string Password, int Iterations)
			: base(Password, Iterations, 16, 8, new Sha1())
		{
		}

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.pbeWithSHAAnd2_KeyTripleDES_CBC.Oid;

		/// <summary>
		/// Creates a new instance of the algorithm.
		/// </summary>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations</param>
		/// <returns>New instance of the algorithm.</returns>
		public override IPasswordEncryption Create(string Password, int Iterations)
		{
			return new PbeWithShaAnd2KeyTripleDesCbc(Password, Iterations);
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
