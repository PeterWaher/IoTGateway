using System;
using System.Formats.Asn1;
using System.Security.Cryptography;
using System.Text;
using Waher.Content.Asn1;
using Waher.Security.PKCS.Certificates.PKCS5v2_1;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018), using PBKDF2
	/// (§5.2, RFC 8018) with HMAC-SHA256 as key derivation function, and AES-256 in CBC mode
	/// as encryption scheme.
	/// </summary>
	public class Pbes2Aes256Cbc : PasswordEncryption
	{
		/// <summary>
		/// Size of generated salts, in bytes.
		/// </summary>
		public const int SaltSize = 16;

		private const int keySize = 32;
		private const int blockSize = 16;

		/// <summary>
		/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018), using PBKDF2
		/// with HMAC-SHA256 as key derivation function, and AES-256 in CBC mode as encryption
		/// scheme.
		/// </summary>
		/// <param name="Password">Password. The password is encoded using UTF-8 before being
		/// used as input to PBKDF2.</param>
		/// <param name="Iterations">Number of iterations</param>
		public Pbes2Aes256Cbc(string Password, int Iterations)
			: base(Password, Iterations)
		{
		}

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_PBES2.Oid;

		/// <summary>
		/// Encrypts data. A new random salt and initialization vector are generated for each
		/// call.
		/// </summary>
		/// <param name="PlainText">Data to encrypt.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters (PBES2-params), to
		/// be used in the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Encrypted data.</returns>
		public override byte[] Encrypt(byte[] PlainText, out byte[] Parameters)
		{
			byte[] Salt = PfxEncoder.GetRandomBytes(SaltSize);
			byte[] IV = PfxEncoder.GetRandomBytes(blockSize);

			Parameters = PfxEncoder.Encode(new PBES2_params()
			{
				keyDerivationFunc = new AlgorithmIdentifier()
				{
					algorithm = _DefinedValues.id_PBKDF2,
					parameters = new PBKDF2_params()
					{
						salt = new PBKDF2_params.saltChoice()
						{
							_choice = PBKDF2_params.saltChoice._Options.specified,
							specified = Salt
						},
						iterationCount = this.Iterations,
						keyLength = null,   // Key length given by encryption scheme.
						prf = new AlgorithmIdentifier()
						{
							algorithm = _DefinedValues.id_hmacWithSHA256,
							_rawparameters = PfxEncoder.Asn1Null
						}
					}
				},
				encryptionScheme = new AlgorithmIdentifier()
				{
					algorithm = _DefinedValues.aes256_CBC_PAD,
					_rawparameters = PfxEncoder.EncodeOctetString(IV)
				}
			});

			return this.Transform(PlainText, Salt, this.Iterations, IV, true);
		}

		/// <summary>
		/// Decrypts data.
		/// </summary>
		/// <param name="CipherText">Encrypted data.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters (PBES2-params), as
		/// available in the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Decrypted data.</returns>
		/// <exception cref="CryptographicException">If data could not be decrypted, for
		/// instance, if the password is incorrect.</exception>
		/// <exception cref="NotSupportedException">If the parameters refer to algorithms
		/// not supported by the class.</exception>
		public override byte[] Decrypt(byte[] CipherText, byte[] Parameters)
		{
			PBES2_params Params = PBES2_params.Create(new AsnReader(Parameters, AsnEncodingRules.DER));

			if (!AreEqual(Params.keyDerivationFunc?.algorithm, _DefinedValues.id_PBKDF2))
				throw new NotSupportedException("Key derivation function not supported.");

			PBKDF2_params KdfParams = PBKDF2_params.Create(new AsnReader(
				Params.keyDerivationFunc._rawparameters, AsnEncodingRules.DER));

			if (KdfParams.salt._choice != PBKDF2_params.saltChoice._Options.specified)
				throw new NotSupportedException("Salt source not supported.");

			if (KdfParams.keyLength.HasValue && KdfParams.keyLength.Value != keySize)
				throw new NotSupportedException("Key length not supported.");

			if (!AreEqual(KdfParams.prf?.algorithm, _DefinedValues.id_hmacWithSHA256))
				throw new NotSupportedException("Pseudo-random function not supported.");

			if (!AreEqual(Params.encryptionScheme?.algorithm, _DefinedValues.aes256_CBC_PAD))
				throw new NotSupportedException("Encryption scheme not supported.");

			byte[] IV = new AsnReader(Params.encryptionScheme._rawparameters, AsnEncodingRules.DER).ReadOctetString();
			if (IV.Length != blockSize)
				throw new CryptographicException("Invalid initialization vector.");

			return this.Transform(CipherText, KdfParams.salt.specified,
				GetIterations(KdfParams.iterationCount), IV, false);
		}

		private static bool AreEqual(ObjectId Id1, ObjectId Id2)
		{
			return !(Id1 is null) && !(Id2 is null) && Id1.Oid == Id2.Oid;
		}

		private byte[] Transform(byte[] Data, byte[] Salt, int Iterations, byte[] IV, bool Encrypt)
		{
			byte[] PasswordBin = Encoding.UTF8.GetBytes(this.Password);
			byte[] Key = null;

			try
			{
				using (Rfc2898DeriveBytes Kdf = new Rfc2898DeriveBytes(PasswordBin, Salt, Iterations,
					HashAlgorithmName.SHA256))
				{
					Key = Kdf.GetBytes(keySize);
				}

				using (Aes Aes = Aes.Create())
				{
					Aes.Mode = CipherMode.CBC;
					Aes.Padding = PaddingMode.PKCS7;

					using (ICryptoTransform Transform = Encrypt ?
						Aes.CreateEncryptor(Key, IV) : Aes.CreateDecryptor(Key, IV))
					{
						return Transform.TransformFinalBlock(Data, 0, Data.Length);
					}
				}
			}
			finally
			{
				Array.Clear(PasswordBin, 0, PasswordBin.Length);

				if (!(Key is null))
					Array.Clear(Key, 0, Key.Length);
			}
		}
	}
}
