using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PQC.Definitions.X509_ML_DSA_2025;

namespace Waher.Security.PQC.SignatureAlgorithms
{
	/// <summary>
	/// ML-DSA-65 signatures (FIPS 204), as used in Public Key Infrastructure (PKI), as
	/// defined in RFC 9881.
	/// </summary>
	public class MlDsa65 : MlDsa
	{
		/// <summary>
		/// ML-DSA-65 signatures. A new key pair is generated when it is first needed.
		/// </summary>
		public MlDsa65()
			: base(ML_DSA.ML_DSA_65)
		{
		}

		/// <summary>
		/// ML-DSA-65 signatures.
		/// </summary>
		/// <param name="Keys">ML-DSA-65 keys. The public key is required. Without a private
		/// key, the algorithm can export the public key, and verify signatures, but cannot
		/// sign data, or export the private key.</param>
		/// <exception cref="System.ArgumentException">If the sizes of the keys do not match
		/// ML-DSA-65.</exception>
		public MlDsa65(ML_DSA_Keys Keys)
			: base(ML_DSA.ML_DSA_65, Keys)
		{
		}

		/// <summary>
		/// Object Identity for the signature algorithm: id-ml-dsa-65.
		/// </summary>
		public override string HashAlgorithmOID => Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_65.Oid;

		/// <summary>
		/// Creates a new instance of the algorithm, using ML-DSA-65 keys.
		/// </summary>
		/// <param name="Keys">ML-DSA-65 keys.</param>
		/// <returns>New instance of the algorithm.</returns>
		/// <exception cref="System.ArgumentException">If the sizes of the keys do not match
		/// ML-DSA-65.</exception>
		public override MlDsa Create(ML_DSA_Keys Keys)
		{
			return new MlDsa65(Keys);
		}

		/// <summary>
		/// Creates the value of a private key, using the type generated for ML-DSA-65 private
		/// keys (ML-DSA-65-PrivateKey, RFC 9881, §6).
		/// </summary>
		/// <param name="Seed">Seed, for the seed format, or null.</param>
		/// <param name="ExpandedKey">Expanded private key, for the expandedKey format, if
		/// <paramref name="Seed"/> is null.</param>
		/// <returns>Value of the private key.</returns>
		protected override PUBLIC_KEY_PrivateKey CreatePrivateKey(byte[] Seed, byte[] ExpandedKey)
		{
			if (Seed is null)
			{
				return new ML_DSA_65_PrivateKey()
				{
					_choice = ML_DSA_65_PrivateKey._Options.expandedKey,
					expandedKey = ExpandedKey
				};
			}
			else
			{
				return new ML_DSA_65_PrivateKey()
				{
					_choice = ML_DSA_65_PrivateKey._Options.seed,
					seed = Seed
				};
			}
		}
	}
}
