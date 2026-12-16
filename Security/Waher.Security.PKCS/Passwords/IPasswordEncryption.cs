using Waher.Content.Asn1;
using Waher.Security.PKCS.Pfx;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Interface for password-based encryption algorithms. Algorithms are found by their Object
	/// Identifiers, among the types implementing the interface, in the inventory of types
	/// maintained by <see cref="Waher.Runtime.Inventory.Types"/>. Other libraries can add
	/// support for more algorithms, by implementing the interface.
	/// </summary>
	/// <remarks>
	/// An algorithm supports its Object Identifier only if the algorithm is supported by the
	/// operating system. (See <see cref="SupportedByOS"/>.)
	/// </remarks>
	public interface IPasswordEncryption : IIdentifiableType
	{
		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Number of iterations used when deriving keys from the password.
		/// </summary>
		int Iterations
		{
			get;
		}

		/// <summary>
		/// If the algorithm should be supported by the operating system, i.e. if the
		/// primitives it uses are available on the platform. If the operating system can load
		/// PKCS#12 (PFX) files protected using the algorithm is given by
		/// <see cref="IPfxEncryption.SupportedByOS"/>.
		/// </summary>
		bool SupportedByOS
		{
			get;
		}

		/// <summary>
		/// Creates a new instance of the algorithm.
		/// </summary>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations used when deriving keys from the
		/// password.</param>
		/// <returns>New instance of the algorithm.</returns>
		IPasswordEncryption Create(string Password, int Iterations);

		/// <summary>
		/// Encrypts data. A new random salt (and initialization vector, if used by the
		/// algorithm) is generated for each call.
		/// </summary>
		/// <param name="PlainText">Data to encrypt.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters, to be used in
		/// the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Encrypted data.</returns>
		byte[] Encrypt(byte[] PlainText, out byte[] Parameters);

		/// <summary>
		/// Decrypts data.
		/// </summary>
		/// <param name="CipherText">Encrypted data.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters, as available in
		/// the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Decrypted data.</returns>
		/// <exception cref="System.Security.Cryptography.CryptographicException">If data could
		/// not be decrypted, for instance, if the password is incorrect.</exception>
		byte[] Decrypt(byte[] CipherText, byte[] Parameters);
	}
}
