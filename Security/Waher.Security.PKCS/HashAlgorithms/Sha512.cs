using Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers;

namespace Waher.Security.PKCS.HashAlgorithms
{
	/// <summary>
	/// SHA-512 hash algorithm (FIPS 180-4), identified by id-sha512.
	/// </summary>
	public class Sha512 : HashAlgorithm
	{
		/// <summary>
		/// SHA-512 hash algorithm (FIPS 180-4), identified by id-sha512.
		/// </summary>
		public Sha512()
			: base()
		{
		}

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_sha512.Oid;

		/// <summary>
		/// Size of hash values, in bytes.
		/// </summary>
		public override int HashSize => 64;

		/// <summary>
		/// Size of the blocks of data processed by the algorithm, in bytes.
		/// </summary>
		public override int BlockSize => 128;

		/// <summary>
		/// If the algorithm should be supported by the operating system. SHA-512 is supported
		/// on all platforms supported by .NET.
		/// </summary>
		public override bool SupportedByOS => true;

		/// <summary>
		/// Computes the hash value of data.
		/// </summary>
		/// <param name="Data">Data to hash.</param>
		/// <returns>Hash value.</returns>
		public override byte[] ComputeHash(byte[] Data)
		{
			return Hashes.ComputeSHA512Hash(Data);
		}

		/// <summary>
		/// Computes a message authentication code of data, using HMAC-SHA512.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <param name="Data">Data to authenticate.</param>
		/// <returns>Message authentication code.</returns>
		public override byte[] ComputeHmac(byte[] Key, byte[] Data)
		{
			return Hashes.ComputeHMACSHA512Hash(Key, Data);
		}
	}
}
