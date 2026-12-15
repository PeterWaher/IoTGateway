using Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers;

namespace Waher.Security.PKCS.HashAlgorithms
{
	/// <summary>
	/// SHA-256 hash algorithm (FIPS 180-4), identified by id-sha256.
	/// </summary>
	public class Sha256 : HashAlgorithm
	{
		/// <summary>
		/// SHA-256 hash algorithm (FIPS 180-4), identified by id-sha256.
		/// </summary>
		public Sha256()
			: base()
		{
		}

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_sha256.Oid;

		/// <summary>
		/// Size of hash values, in bytes.
		/// </summary>
		public override int HashSize => 32;

		/// <summary>
		/// Size of the blocks of data processed by the algorithm, in bytes.
		/// </summary>
		public override int BlockSize => 64;

		/// <summary>
		/// If the algorithm should be supported by the operating system. SHA-256 is supported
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
			return Hashes.ComputeSHA256Hash(Data);
		}

		/// <summary>
		/// Computes a message authentication code of data, using HMAC-SHA256.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <param name="Data">Data to authenticate.</param>
		/// <returns>Message authentication code.</returns>
		public override byte[] ComputeHmac(byte[] Key, byte[] Data)
		{
			return Hashes.ComputeHMACSHA256Hash(Key, Data);
		}
	}
}
