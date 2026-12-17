using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PQC.Definitions.X509_ML_DSA_2025;

namespace Waher.Security.PQC.SignatureAlgorithms
{
	/// <summary>
	/// ML-DSA-44 signatures (FIPS 204), as used in Public Key Infrastructure (PKI), as
	/// defined in RFC 9881.
	/// </summary>
	public class MlDsa44 : MlDsa
	{
		/// <summary>
		/// ML-DSA-44 signatures. A new key pair is generated when it is first needed.
		/// </summary>
		public MlDsa44()
			: base(ML_DSA.ML_DSA_44)
		{
		}

		/// <summary>
		/// ML-DSA-44 signatures.
		/// </summary>
		/// <param name="Keys">ML-DSA-44 keys. The public key is required. Without a private
		/// key, the algorithm can export the public key, and verify signatures, but cannot
		/// sign data, or export the private key.</param>
		/// <exception cref="System.ArgumentException">If the sizes of the keys do not match
		/// ML-DSA-44.</exception>
		public MlDsa44(ML_DSA_Keys Keys)
			: base(ML_DSA.ML_DSA_44, Keys)
		{
		}

		/// <summary>
		/// Object Identity for the signature algorithm: id-ml-dsa-44.
		/// </summary>
		public override string HashAlgorithmOID => Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_44.Oid;

		/// <summary>
		/// Creates a new instance of the algorithm, using ML-DSA-44 keys.
		/// </summary>
		/// <param name="Keys">ML-DSA-44 keys.</param>
		/// <returns>New instance of the algorithm.</returns>
		/// <exception cref="System.ArgumentException">If the sizes of the keys do not match
		/// ML-DSA-44.</exception>
		public override MlDsa Create(ML_DSA_Keys Keys)
		{
			return new MlDsa44(Keys);
		}

		/// <summary>
		/// Creates the value of a private key, using the type generated for ML-DSA-44 private
		/// keys (ML-DSA-44-PrivateKey, RFC 9881, §6).
		/// </summary>
		/// <param name="Seed">Seed, for the seed format, or null.</param>
		/// <param name="ExpandedKey">Expanded private key, for the expandedKey format, if
		/// <paramref name="Seed"/> is null.</param>
		/// <returns>Value of the private key.</returns>
		protected override PUBLIC_KEY_PrivateKey CreatePrivateKey(byte[] Seed, byte[] ExpandedKey)
		{
			if (Seed is null)
			{
				return new ML_DSA_44_PrivateKey()
				{
					_choice = ML_DSA_44_PrivateKey._Options.expandedKey,
					expandedKey = ExpandedKey
				};
			}
			else
			{
				return new ML_DSA_44_PrivateKey()
				{
					_choice = ML_DSA_44_PrivateKey._Options.seed,
					seed = Seed
				};
			}
		}
	}
}
