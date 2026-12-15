using Waher.Content.Asn1;

namespace Waher.Security.PKCS.PseudoRandomFunctions
{
	/// <summary>
	/// Interface for pseudo-random functions, as used by the key derivation function PBKDF2
	/// (§5.2, RFC 8018). Functions are found by their Object Identifiers, among the types
	/// implementing the interface, in the inventory of types maintained by
	/// <see cref="Waher.Runtime.Inventory.Types"/>. Other libraries can add support for more
	/// functions, by implementing the interface.
	/// </summary>
	/// <remarks>
	/// A function supports its Object Identifier only if the function is supported by the
	/// operating system. (See <see cref="SupportedByOS"/>.)
	/// </remarks>
	public interface IPseudoRandomFunction : IIdentifiableType
	{
		/// <summary>
		/// Object Identity for the function.
		/// </summary>
		string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Size of the output of the function, in bytes.
		/// </summary>
		int OutputSize
		{
			get;
		}

		/// <summary>
		/// If the function should be supported by the operating system.
		/// </summary>
		bool SupportedByOS
		{
			get;
		}

		/// <summary>
		/// Computes the function.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <param name="Data">Input data.</param>
		/// <returns>Output of the function, of <see cref="OutputSize"/> bytes.</returns>
		byte[] Compute(byte[] Key, byte[] Data);
	}
}
