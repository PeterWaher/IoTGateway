using System;
using System.Formats.Asn1;
using System.IO;
using System.Security.Cryptography;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Security.PKCS.SignatureAlgorithms
{
	/// <summary>
	/// Abstract base class for signature algorithms
	/// </summary>
    public abstract class SignatureAlgorithm : ISignatureAlgorithm
    {
		/// <summary>
		/// Object Identity for the PKI algorithm.
		/// </summary>
		public abstract string PkiAlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Object Identity for the Hash algorithm.
		/// </summary>
		public abstract string HashAlgorithmOID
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
		/// Creates a new instance of the algorithm, using a key.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <returns>New instance of the algorithm.</returns>
		/// <exception cref="System.ArgumentException">If the key cannot be used by the
		/// algorithm.</exception>
		public abstract ISignatureAlgorithm Create(AsymmetricAlgorithm Key);

		/// <summary>
		/// Exports the parameters of the PKI algorithm using DER, as used in algorithm
		/// identifiers of public keys. If the algorithm has no parameters, nothing is
		/// exported.
		/// </summary>
		/// <remarks>
		/// The default implementation exports a NULL value, as required for RSA keys
		/// (RFC 3279, §2.3.1).
		/// </remarks>
		/// <param name="Output">Encoded output.</param>
		public virtual void ExportPkiAlgorithmParameters(DerEncoder Output)
		{
			Output.NULL();
		}

		/// <summary>
		/// Exports the parameters of the signature algorithm identified by
		/// <see cref="HashAlgorithmOID"/> using DER, as used in algorithm identifiers of
		/// signatures. If the algorithm has no parameters, nothing is exported.
		/// </summary>
		/// <remarks>
		/// The default implementation exports a NULL value, as required for RSA
		/// signatures using PKCS #1 v1.5 padding (RFC 3279, §2.2.1, and RFC 4055, §5).
		/// </remarks>
		/// <param name="Output">Encoded output.</param>
		public virtual void ExportHashAlgorithmParameters(DerEncoder Output)
		{
			Output.NULL();
		}

		/// <summary>
		/// Exports the public key using DER.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public abstract void ExportPublicKey(DerEncoder Output);

		/// <summary>
		/// Exports the private key using DER.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public abstract void ExportPrivateKey(DerEncoder Output);

		/// <summary>
		/// Signs data, creating a signature for Public Key Infrastructure (PKI), encoded as
		/// defined for the signature algorithm identified by <see cref="HashAlgorithmOID"/>
		/// in X.509 certificates.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <returns>Signature.</returns>
		public abstract byte[] SignPki(byte[] Data);

		/// <summary>
		/// Creates a signature of <paramref name="Data"/>.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <returns>Signature.</returns>
		public abstract byte[] Sign(byte[] Data, bool BigEndian);

		/// <summary>
		/// Creates a signature of <paramref name="Data"/>.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <returns>Signature.</returns>
		public abstract byte[] Sign(Stream Data, bool BigEndian);

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/>.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the signature is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public abstract bool Verify(byte[] Data, byte[] PublicKey, bool BigEndian, byte[] Signature);

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/>.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the signature is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public abstract bool Verify(Stream Data, byte[] PublicKey, bool BigEndian, byte[] Signature);

		/// <summary>
		/// How well the algorithm supports an Object Identifier. The algorithm supports the
		/// Object Identity of its signature algorithm (see <see cref="HashAlgorithmOID"/>), if
		/// the algorithm is supported by the operating system. (See
		/// <see cref="SupportedByOS"/>.)
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the algorithm supports the Object Identifier.</returns>
		public virtual Grade Supports(ObjectId Oid)
		{
			if (Oid is null || Oid.Oid != this.HashAlgorithmOID || !this.SupportedByOS)
				return Grade.NotAtAll;
			else
				return Grade.Ok;
		}

		/// <summary>
		/// How well the algorithm supports a key, when an algorithm is selected for a key.
		/// (See <see cref="TryCreate(AsymmetricAlgorithm, out ISignatureAlgorithm)"/>.) By
		/// default, keys are not supported.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <returns>How well the algorithm supports the key.</returns>
		public virtual Grade Supports(AsymmetricAlgorithm Key)
		{
			return Grade.NotAtAll;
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

		/// <summary>
		/// Creates a signature algorithm using a key, for instance, to sign a certificate
		/// request. The algorithm best supporting the key is selected, among the types
		/// implementing <see cref="ISignatureAlgorithm"/>, in the inventory of types maintained
		/// by <see cref="Types"/>. Algorithms not supported by the operating system are not
		/// selected. (See <see cref="ISignatureAlgorithm.SupportedByOS"/>.)
		/// </summary>
		/// <remarks>
		/// RSA keys select RSA with SHA-256 (<see cref="RsaSha256"/>). Elliptic curve keys
		/// select the algorithm implementing their named curve, if one is available, such as
		/// the curves defined in the Waher.Security.EllipticCurves library.
		/// </remarks>
		/// <param name="Key">Key.</param>
		/// <param name="Algorithm">Signature algorithm using the key, if found.</param>
		/// <returns>If an algorithm was found. No algorithm is found if the inventory of types
		/// has not been initialized.</returns>
		/// <exception cref="CryptographicException">If the private key cannot be exported
		/// from the key, when required by the algorithm selected.</exception>
		public static bool TryCreate(AsymmetricAlgorithm Key, out ISignatureAlgorithm Algorithm)
		{
			ISignatureAlgorithm Prototype;

			if (Key is null || !Types.IsInitialized)
				Prototype = null;
			else
			{
				Prototype = Types.FindBest<ISignatureAlgorithm, AsymmetricAlgorithm>(Key,
					IdentifiableType.GetInstantiableTypes(typeof(ISignatureAlgorithm)));
			}

			if (Prototype is null)
			{
				Algorithm = null;
				return false;
			}
			else
			{
				Algorithm = Prototype.Create(Key);
				return true;
			}
		}

		/// <summary>
		/// Creates a signature algorithm using a key, for instance, to sign a certificate
		/// request. The algorithm best supporting the key is selected, as described in
		/// <see cref="TryCreate(AsymmetricAlgorithm, out ISignatureAlgorithm)"/>.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <returns>Signature algorithm using the key.</returns>
		/// <exception cref="ArgumentNullException">If <paramref name="Key"/> is null.</exception>
		/// <exception cref="NotSupportedException">If no algorithm supports the key.</exception>
		/// <exception cref="CryptographicException">If the private key cannot be exported
		/// from the key, when required by the algorithm selected.</exception>
		public static ISignatureAlgorithm CreateFromKey(AsymmetricAlgorithm Key)
		{
			if (Key is null)
				throw new ArgumentNullException(nameof(Key));

			if (TryCreate(Key, out ISignatureAlgorithm Algorithm))
				return Algorithm;
			else
				throw new NotSupportedException("No signature algorithm found supporting keys of type " + Key.GetType().FullName + ".");
		}
    }
}
