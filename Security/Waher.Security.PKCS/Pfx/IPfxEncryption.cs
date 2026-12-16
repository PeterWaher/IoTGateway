using Waher.Content.Asn1;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Passwords;

namespace Waher.Security.PKCS.Pfx
{
	/// <summary>
	/// Interface for algorithms used to protect the contents of PKCS#12 (PFX) files: A
	/// password-based encryption algorithm, encrypting private keys and certificates, and a
	/// hash algorithm, used to compute the message authentication code protecting the integrity
	/// of the file. Algorithms are found among the types implementing the interface, in the
	/// inventory of types maintained by <see cref="Waher.Runtime.Inventory.Types"/>, either by
	/// the Object Identifier of their password-based encryption algorithm, or in order of
	/// preference, using <see cref="PfxEncryption.GetAlgorithms()"/>. Other libraries can add
	/// support for more algorithms, by implementing the interface.
	/// </summary>
	/// <remarks>
	/// An algorithm supports its Object Identifier only if the operating system should be able
	/// to load files protected using the algorithm. (See <see cref="SupportedByOS"/>.)
	/// </remarks>
	public interface IPfxEncryption : IIdentifiableType
	{
		/// <summary>
		/// Object Identity of the password-based encryption algorithm, encrypting private keys
		/// and certificates.
		/// </summary>
		string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Hash algorithm used to compute the message authentication code of the file.
		/// </summary>
		IHashAlgorithm MacAlgorithm
		{
			get;
		}

		/// <summary>
		/// Security strength of the algorithms, in bits, as defined in NIST SP 800-57.
		/// Algorithms with greater security strength are preferred.
		/// </summary>
		int SecurityStrength
		{
			get;
		}

		/// <summary>
		/// If the operating system should be able to load files protected using the
		/// algorithms, for instance using
		/// <see cref="System.Security.Cryptography.X509Certificates.X509Certificate2"/>.
		/// </summary>
		bool SupportedByOS
		{
			get;
		}

		/// <summary>
		/// Creates the password-based encryption algorithm used to encrypt private keys and
		/// certificates.
		/// </summary>
		/// <param name="Password">Password protecting the contents of the file.</param>
		/// <param name="Iterations">Number of iterations used when deriving keys from the
		/// password.</param>
		/// <returns>Password-based encryption algorithm.</returns>
		IPasswordEncryption CreatePasswordEncryption(string Password, int Iterations);
	}
}
