using System.Formats.Asn1;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Security.PKCS.EncryptionSchemes
{
	/// <summary>
	/// Abstract base class for encryption schemes.
	/// </summary>
	public abstract class EncryptionScheme : IEncryptionScheme
	{
		/// <summary>
		/// Abstract base class for encryption schemes.
		/// </summary>
		public EncryptionScheme()
		{
		}

		/// <summary>
		/// Object Identity for the scheme.
		/// </summary>
		public abstract string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Size of keys, in bytes.
		/// </summary>
		public abstract int KeySize
		{
			get;
		}

		/// <summary>
		/// If the scheme should be supported by the operating system.
		/// </summary>
		public abstract bool SupportedByOS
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
		public abstract byte[] Encrypt(byte[] PlainText, byte[] Key, out byte[] Parameters);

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
		public abstract byte[] Decrypt(byte[] CipherText, byte[] Key, byte[] Parameters);

		/// <summary>
		/// How well the scheme supports an Object Identifier. The scheme supports its own
		/// Object Identity, if the scheme is supported by the operating system. (See
		/// <see cref="SupportedByOS"/>.)
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the scheme supports the Object Identifier.</returns>
		public virtual Grade Supports(ObjectId Oid)
		{
			if (Oid is null || Oid.Oid != this.AlgorithmOID || !this.SupportedByOS)
				return Grade.NotAtAll;
			else
				return Grade.Ok;
		}

		/// <summary>
		/// Creates a new object instance of the same type, and decodes its associated ASN.1
		/// encoded data, i.e. the scheme parameters. Scheme parameters are processed when data
		/// is encrypted or decrypted, and are not decoded into objects. Values of identifiable
		/// types decoded using
		/// <see cref="Construct.DecodeIdentifiable{T}(ObjectId, byte[], AsnEncodingRules)"/>
		/// keep the parameters in encoded form.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>null, as scheme parameters are not decoded into objects.</returns>
		public virtual IIdentifiableType CreateInstance(AsnReader Reader)
		{
			return null;
		}
	}
}
