using Waher.Content.Asn1;

namespace Waher.Security.PKCS.HashAlgorithms
{
	/// <summary>
	/// Interface for hash algorithms. Algorithms are found by their Object Identifiers, among
	/// the types implementing the interface, in the inventory of types maintained by
	/// <see cref="Waher.Runtime.Inventory.Types"/>. Other libraries can add support for more
	/// algorithms, by implementing the interface.
	/// </summary>
	/// <remarks>
	/// An algorithm supports its Object Identifier only if the algorithm is supported by the
	/// operating system. (See <see cref="SupportedByOS"/>.)
	/// </remarks>
	public interface IHashAlgorithm : IIdentifiableType
	{
		/// <summary>
		/// Object Identity for the algorithm, or null, if the algorithm, as configured, has no
		/// Object Identity. Algorithms without Object Identity are not found by Object
		/// Identifier.
		/// </summary>
		string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Size of hash values, in bytes.
		/// </summary>
		int HashSize
		{
			get;
		}

		/// <summary>
		/// Size of the blocks of data processed by the algorithm, in bytes.
		/// </summary>
		int BlockSize
		{
			get;
		}

		/// <summary>
		/// If the algorithm should be supported by the operating system.
		/// </summary>
		bool SupportedByOS
		{
			get;
		}

		/// <summary>
		/// Computes the hash value of data.
		/// </summary>
		/// <param name="Data">Data to hash.</param>
		/// <returns>Hash value.</returns>
		byte[] ComputeHash(byte[] Data);

		/// <summary>
		/// Computes a message authentication code of data, using HMAC (RFC 2104) with the
		/// hash algorithm.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <param name="Data">Data to authenticate.</param>
		/// <returns>Message authentication code.</returns>
		byte[] ComputeHmac(byte[] Key, byte[] Data);
	}
}
