using Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers;

namespace Waher.Security.PKCS.HashAlgorithms
{
	/// <summary>
	/// SHA-1 hash algorithm (FIPS 180-4), identified by id-sha1.
	/// </summary>
	/// <remarks>
	/// SHA-1 is not collision resistant, and is not to be used for new signatures. It is still
	/// used by HMAC, and when deriving keys from passwords, for instance in PKCS#12 (PFX) files
	/// readable by older versions of Windows.
	/// </remarks>
	public class Sha1 : HashAlgorithm
	{
		/// <summary>
		/// SHA-1 hash algorithm (FIPS 180-4), identified by id-sha1.
		/// </summary>
		public Sha1()
			: base()
		{
		}

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_sha1.Oid;

		/// <summary>
		/// Size of hash values, in bytes.
		/// </summary>
		public override int HashSize => 20;

		/// <summary>
		/// Size of the blocks of data processed by the algorithm, in bytes.
		/// </summary>
		public override int BlockSize => 64;

		/// <summary>
		/// If the algorithm should be supported by the operating system. SHA-1 is supported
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
			return Hashes.ComputeSHA1Hash(Data);
		}

		/// <summary>
		/// Computes a message authentication code of data, using HMAC-SHA1.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <param name="Data">Data to authenticate.</param>
		/// <returns>Message authentication code.</returns>
		public override byte[] ComputeHmac(byte[] Key, byte[] Data)
		{
			return Hashes.ComputeHMACSHA1Hash(Key, Data);
		}
	}
}
