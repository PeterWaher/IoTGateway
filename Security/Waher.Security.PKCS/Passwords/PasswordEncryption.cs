using System;
using System.Numerics;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Abstract base class for password-based encryption algorithms
	/// </summary>
	public abstract class PasswordEncryption
	{
		private readonly string password;
		private readonly int iterations;

		/// <summary>
		/// Abstract base class for password-based encryption algorithms
		/// </summary>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations used when deriving keys from the
		/// password.</param>
		public PasswordEncryption(string Password, int Iterations)
		{
			if (Iterations <= 0)
				throw new ArgumentException("Must be positive.", nameof(Iterations));

			this.password = Password ?? throw new ArgumentNullException(nameof(Password));
			this.iterations = Iterations;
		}

		/// <summary>
		/// Password.
		/// </summary>
		protected string Password => this.password;

		/// <summary>
		/// Number of iterations used when deriving keys from the password.
		/// </summary>
		public int Iterations => this.iterations;

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public abstract string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Encrypts data. A new random salt (and initialization vector, if used by the
		/// algorithm) is generated for each call.
		/// </summary>
		/// <param name="PlainText">Data to encrypt.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters, to be used in
		/// the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Encrypted data.</returns>
		public abstract byte[] Encrypt(byte[] PlainText, out byte[] Parameters);

		/// <summary>
		/// Decrypts data.
		/// </summary>
		/// <param name="CipherText">Encrypted data.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters, as available in
		/// the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Decrypted data.</returns>
		/// <exception cref="System.Security.Cryptography.CryptographicException">If data could
		/// not be decrypted, for instance, if the password is incorrect.</exception>
		public abstract byte[] Decrypt(byte[] CipherText, byte[] Parameters);

		/// <summary>
		/// Gets an iteration count from encoded algorithm parameters.
		/// </summary>
		/// <param name="Iterations">Encoded iteration count.</param>
		/// <returns>Iteration count.</returns>
		/// <exception cref="ArgumentException">If the iteration count is not supported.</exception>
		protected static int GetIterations(BigInteger Iterations)
		{
			if (Iterations <= 0 || Iterations > int.MaxValue)
				throw new ArgumentException("Unsupported iteration count.", nameof(Iterations));

			return (int)Iterations;
		}
	}
}
