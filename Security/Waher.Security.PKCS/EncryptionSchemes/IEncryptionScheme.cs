using Waher.Content.Asn1;

namespace Waher.Security.PKCS.EncryptionSchemes
{
	/// <summary>
	/// Interface for encryption schemes, i.e. symmetric ciphers in a mode of operation, as used
	/// by the password-based encryption scheme PBES2 (§6.2, RFC 8018). Schemes are found by
	/// their Object Identifiers, among the types implementing the interface, in the inventory of
	/// types maintained by <see cref="Waher.Runtime.Inventory.Types"/>. Other libraries can add
	/// support for more schemes, by implementing the interface.
	/// </summary>
	/// <remarks>
	/// A scheme supports its Object Identifier only if the scheme is supported by the
	/// operating system. (See <see cref="SupportedByOS"/>.)
	/// </remarks>
	public interface IEncryptionScheme : IIdentifiableType
	{
		/// <summary>
		/// Object Identity for the scheme.
		/// </summary>
		string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Size of keys, in bytes.
		/// </summary>
		int KeySize
		{
			get;
		}

		/// <summary>
		/// If the scheme should be supported by the operating system.
		/// </summary>
		bool SupportedByOS
		{
			get;
		}

		/// <summary>
		/// Encrypts data. A new random initialization vector, if used by the scheme, is
		/// generated for each call.
		/// </summary>
		/// <param name="PlainText">Data to encrypt.</param>
		/// <param name="Key">Key, of <see cref="KeySize"/> bytes.</param>
		/// <param name="Parameters">DER encoding of the scheme parameters, to be used in the
		/// AlgorithmIdentifier identifying the scheme.</param>
		/// <returns>Encrypted data.</returns>
		byte[] Encrypt(byte[] PlainText, byte[] Key, out byte[] Parameters);

		/// <summary>
		/// Decrypts data.
		/// </summary>
		/// <param name="CipherText">Encrypted data.</param>
		/// <param name="Key">Key, of <see cref="KeySize"/> bytes.</param>
		/// <param name="Parameters">DER encoding of the scheme parameters, as available in the
		/// AlgorithmIdentifier identifying the scheme.</param>
		/// <returns>Decrypted data.</returns>
		/// <exception cref="System.Security.Cryptography.CryptographicException">If data could
		/// not be decrypted, for instance, if the key is incorrect.</exception>
		byte[] Decrypt(byte[] CipherText, byte[] Key, byte[] Parameters);
	}
}
