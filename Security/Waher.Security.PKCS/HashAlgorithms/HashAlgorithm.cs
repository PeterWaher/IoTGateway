using System.Formats.Asn1;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Security.PKCS.HashAlgorithms
{
	/// <summary>
	/// Abstract base class for hash algorithms.
	/// </summary>
	public abstract class HashAlgorithm : IHashAlgorithm
	{
		/// <summary>
		/// Abstract base class for hash algorithms.
		/// </summary>
		public HashAlgorithm()
		{
		}

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public abstract string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Size of hash values, in bytes.
		/// </summary>
		public abstract int HashSize
		{
			get;
		}

		/// <summary>
		/// Size of the blocks of data processed by the algorithm, in bytes.
		/// </summary>
		public abstract int BlockSize
		{
			get;
		}

		/// <summary>
		/// If the algorithm should be supported by the operating system.
		/// </summary>
		public abstract bool SupportedByOS
		{
			get;
		}

		/// <summary>
		/// Computes the hash value of data.
		/// </summary>
		/// <param name="Data">Data to hash.</param>
		/// <returns>Hash value.</returns>
		public abstract byte[] ComputeHash(byte[] Data);

		/// <summary>
		/// Computes a message authentication code of data, using HMAC (RFC 2104) with the
		/// hash algorithm.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <param name="Data">Data to authenticate.</param>
		/// <returns>Message authentication code.</returns>
		public abstract byte[] ComputeHmac(byte[] Key, byte[] Data);

		/// <summary>
		/// How well the algorithm supports an Object Identifier. The algorithm supports its
		/// own Object Identity, if the algorithm is supported by the operating system. (See
		/// <see cref="SupportedByOS"/>.)
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the algorithm supports the Object Identifier.</returns>
		public virtual Grade Supports(ObjectId Oid)
		{
			if (Oid is null || Oid.Oid != this.AlgorithmOID || !this.SupportedByOS)
				return Grade.NotAtAll;
			else
				return Grade.Ok;
		}

		/// <summary>
		/// Creates a new object instance of the same type, and decodes its associated ASN.1
		/// encoded data, i.e. the algorithm parameters. Algorithm parameters are not decoded
		/// into objects. Values of identifiable types decoded using
		/// <see cref="Construct.DecodeIdentifiable{T}(ObjectId, byte[], AsnEncodingRules)"/>
		/// keep the parameters in encoded form.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>null, as algorithm parameters are not decoded into objects.</returns>
		public virtual IIdentifiableType CreateInstance(AsnReader Reader)
		{
			return null;
		}
	}
}
