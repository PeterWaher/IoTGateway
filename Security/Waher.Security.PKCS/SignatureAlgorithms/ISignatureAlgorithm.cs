using System.IO;
using System.Security.Cryptography;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Security.PKCS.SignatureAlgorithms
{
	/// <summary>
	/// Interface for digital signature algorithms. Algorithms are found by Object Identifier,
	/// among the types implementing the interface, in the inventory of types maintained by
	/// <see cref="Types"/>. Other libraries can add support for more algorithms, by
	/// implementing the interface. An algorithm is identified by the Object Identifier of its
	/// signature algorithm (see <see cref="HashAlgorithmOID"/>), or, if the key determines
	/// the algorithm, as is the case for elliptic curves, by the Object Identifier of the key
	/// (for instance the named curve). Algorithms are also found by key. (See
	/// <see cref="SignatureAlgorithm.TryCreate(AsymmetricAlgorithm, out ISignatureAlgorithm)"/>.)
	/// </summary>
	/// <remarks>
	/// An algorithm supports its Object Identifier, and keys, only if the algorithm is
	/// supported by the operating system. (See <see cref="SupportedByOS"/>.)
	///
	/// Signatures for Public Key Infrastructure (PKI), such as signatures of certificate
	/// requests, are created using <see cref="SignPki(byte[])"/>, and are encoded as defined
	/// for the algorithm in X.509 certificates. Signatures created using
	/// <see cref="Sign(byte[], bool)"/> and <see cref="Sign(Stream, bool)"/> are encoded in
	/// big-endian or little-endian format, and are verified using
	/// <see cref="Verify(byte[], byte[], bool, byte[])"/> and
	/// <see cref="Verify(Stream, byte[], bool, byte[])"/>.
	/// </remarks>
	public interface ISignatureAlgorithm : IIdentifiableType, IProcessingSupport<AsymmetricAlgorithm>
	{
		/// <summary>
		/// Object Identity for the PKI algorithm, i.e. the algorithm of the key, as used in
		/// algorithm identifiers of public keys (for instance rsaEncryption).
		/// </summary>
		string PkiAlgorithmOID
		{
			get;
		}

		/// <summary>
		/// Object Identity for the signature algorithm, i.e. the combination of hash algorithm
		/// and PKI algorithm, as used in algorithm identifiers of signatures (for instance
		/// sha256WithRSAEncryption), or null, if the algorithm cannot create PKI signatures.
		/// </summary>
		string HashAlgorithmOID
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
		/// Creates a new instance of the algorithm, using a key.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <returns>New instance of the algorithm.</returns>
		/// <exception cref="System.ArgumentException">If the key cannot be used by the
		/// algorithm.</exception>
		ISignatureAlgorithm Create(AsymmetricAlgorithm Key);

		/// <summary>
		/// Exports the parameters of the PKI algorithm using DER, as used in algorithm
		/// identifiers of public keys. If the algorithm has no parameters, nothing is
		/// exported.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		void ExportPkiAlgorithmParameters(DerEncoder Output);

		/// <summary>
		/// Exports the parameters of the signature algorithm identified by
		/// <see cref="HashAlgorithmOID"/> using DER, as used in algorithm identifiers of
		/// signatures. If the algorithm has no parameters, nothing is exported.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		void ExportHashAlgorithmParameters(DerEncoder Output);

		/// <summary>
		/// Exports the public key, as encoded in the subjectPublicKey field of public key
		/// information.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		void ExportPublicKey(DerEncoder Output);

		/// <summary>
		/// Exports the private key, as encoded in the privateKey field of private key
		/// information (PKCS #8).
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		void ExportPrivateKey(DerEncoder Output);

		/// <summary>
		/// Signs data, creating a signature for Public Key Infrastructure (PKI), encoded as
		/// defined for the signature algorithm identified by <see cref="HashAlgorithmOID"/>
		/// in X.509 certificates.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <returns>Signature.</returns>
		/// <exception cref="System.NotSupportedException">If the algorithm cannot create PKI
		/// signatures.</exception>
		byte[] SignPki(byte[] Data);

		/// <summary>
		/// Creates a signature of <paramref name="Data"/>.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <returns>Signature.</returns>
		byte[] Sign(byte[] Data, bool BigEndian);

		/// <summary>
		/// Creates a signature of <paramref name="Data"/>.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <returns>Signature.</returns>
		byte[] Sign(Stream Data, bool BigEndian);

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/>.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the signature is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		bool Verify(byte[] Data, byte[] PublicKey, bool BigEndian, byte[] Signature);

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/>.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the signature is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		bool Verify(Stream Data, byte[] PublicKey, bool BigEndian, byte[] Signature);
	}
}
