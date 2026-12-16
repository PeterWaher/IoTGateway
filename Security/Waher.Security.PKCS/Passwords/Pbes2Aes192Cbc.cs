using Waher.Security.PKCS.EncryptionSchemes;
using Waher.Security.PKCS.Pfx;
using Waher.Security.PKCS.PseudoRandomFunctions;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018), using PBKDF2
	/// (§5.2, RFC 8018) as key derivation function, and AES-192 in CBC mode as encryption
	/// scheme. Unless another pseudo-random function is selected, PBKDF2 uses HMAC-SHA256.
	/// </summary>
	/// <remarks>
	/// Data encrypted using other PBES2 encryption schemes or pseudo-random functions can
	/// also be decrypted. (See <see cref="Pbes2"/>.)
	/// </remarks>
	public class Pbes2Aes192Cbc : Pbes2
	{
		/// <summary>
		/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018), using PBKDF2
		/// with HMAC-SHA256 as key derivation function, and AES-192 in CBC mode as encryption
		/// scheme. The password is empty: Instances protected by a password are created using
		/// <see cref="Create(string, int)"/>, when the algorithm is found by Object Identifier.
		/// </summary>
		public Pbes2Aes192Cbc()
			: this(string.Empty, PfxEncoder.DefaultIterations)
		{
		}

		/// <summary>
		/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018), using PBKDF2
		/// with HMAC-SHA256 as key derivation function, and AES-192 in CBC mode as encryption
		/// scheme.
		/// </summary>
		/// <param name="Password">Password. The password is encoded using UTF-8 before being
		/// used as input to PBKDF2.</param>
		/// <param name="Iterations">Number of iterations</param>
		public Pbes2Aes192Cbc(string Password, int Iterations)
			: this(Password, Iterations, new HmacWithSha256())
		{
		}

		/// <summary>
		/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018), using PBKDF2
		/// as key derivation function, and AES-192 in CBC mode as encryption scheme.
		/// </summary>
		/// <param name="Password">Password. The password is encoded using UTF-8 before being
		/// used as input to PBKDF2.</param>
		/// <param name="Iterations">Number of iterations</param>
		/// <param name="PseudoRandomFunction">Pseudo-random function used by PBKDF2 when
		/// encrypting data.</param>
		public Pbes2Aes192Cbc(string Password, int Iterations, IPseudoRandomFunction PseudoRandomFunction)
			: base(Password, Iterations, new Aes192Cbc(), PseudoRandomFunction)
		{
		}

		/// <summary>
		/// Creates a new instance of the algorithm, using the same pseudo-random function.
		/// </summary>
		/// <param name="Password">Password. The password is encoded using UTF-8 before being
		/// used as input to PBKDF2.</param>
		/// <param name="Iterations">Number of iterations</param>
		/// <returns>New instance of the algorithm.</returns>
		public override IPasswordEncryption Create(string Password, int Iterations)
		{
			return new Pbes2Aes192Cbc(Password, Iterations, this.PseudoRandomFunction);
		}
	}
}
