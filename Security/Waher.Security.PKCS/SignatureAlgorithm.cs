namespace Waher.Security.PKCS
{
	/// <summary>
	/// Abstract base class for signature algorithms
	/// </summary>
    public abstract class SignatureAlgorithm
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
		/// Signs data.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <returns>Signature.</returns>
		public abstract byte[] Sign(byte[] Data);
    }
}
