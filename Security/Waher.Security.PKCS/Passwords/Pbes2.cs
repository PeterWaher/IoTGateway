using System;
using System.Formats.Asn1;
using System.Security.Cryptography;
using System.Text;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS.Certificates.PKCS5v2_1;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018), using PBKDF2
	/// (§5.2, RFC 8018) as key derivation function, and AES in CBC mode (§B.2.5, RFC 8018) as
	/// encryption scheme.
	/// </summary>
	/// <remarks>
	/// Data is encrypted using the encryption scheme and pseudo-random function selected when
	/// the object is created. Data is decrypted using the encryption scheme and pseudo-random
	/// function identified by the algorithm parameters. Supported encryption schemes are
	/// AES-128, AES-192 and AES-256 in CBC mode. Supported pseudo-random functions are
	/// HMAC-SHA1, HMAC-SHA256, HMAC-SHA384 and HMAC-SHA512 (§B.1, RFC 8018).
	/// </remarks>
	public abstract class Pbes2 : PasswordEncryption
	{
		/// <summary>
		/// Size of generated salts, in bytes.
		/// </summary>
		public const int SaltSize = 16;

		/// <summary>
		/// Size of initialization vectors (the AES block size), in bytes.
		/// </summary>
		public const int IvSize = 16;

		/// <summary>
		/// First version of Windows supporting PBES2: Windows Server 2019 (Windows 10,
		/// version 1809).
		/// </summary>
		private static readonly Version windowsServer2019 = new Version(10, 0, 17763);

		private readonly ObjectId encryptionScheme;
		private readonly ObjectId pseudoRandomFunctionOID;
		private readonly HashFunction pseudoRandomFunction;
		private readonly int keySize;

		/// <summary>
		/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018).
		/// </summary>
		/// <param name="Password">Password. The password is encoded using UTF-8 before being
		/// used as input to PBKDF2.</param>
		/// <param name="Iterations">Number of iterations</param>
		/// <param name="EncryptionScheme">Encryption scheme used when encrypting data:
		/// aes128-CBC-PAD, aes192-CBC-PAD or aes256-CBC-PAD (§B.2.5, RFC 8018).</param>
		/// <param name="PseudoRandomFunction">Hash function of the HMAC pseudo-random function
		/// used by PBKDF2 when encrypting data: SHA-1, SHA-256, SHA-384 or SHA-512.</param>
		/// <exception cref="NotSupportedException">If the encryption scheme or the
		/// pseudo-random function is not supported.</exception>
		public Pbes2(string Password, int Iterations, ObjectId EncryptionScheme,
			HashFunction PseudoRandomFunction)
			: base(Password, Iterations)
		{
			this.keySize = GetKeySize(EncryptionScheme);
			this.encryptionScheme = EncryptionScheme;
			this.pseudoRandomFunctionOID = GetPseudoRandomFunctionOID(PseudoRandomFunction);
			this.pseudoRandomFunction = PseudoRandomFunction;
		}

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_PBES2.Oid;

		/// <summary>
		/// Object Identity of the encryption scheme used when encrypting data.
		/// </summary>
		public string EncryptionSchemeOID => this.encryptionScheme.Oid;

		/// <summary>
		/// Size of keys used when encrypting data, in bytes.
		/// </summary>
		public int KeySize => this.keySize;

		/// <summary>
		/// Hash function of the HMAC pseudo-random function used by PBKDF2 when encrypting
		/// data.
		/// </summary>
		public HashFunction PseudoRandomFunction => this.pseudoRandomFunction;

		/// <summary>
		/// If the algorithm should be supported by the operating system, for instance, when
		/// PKCS#12 (PFX) files protected using the algorithm are loaded using
		/// <see cref="System.Security.Cryptography.X509Certificates.X509Certificate2"/>.
		/// PBES2 is supported by Windows Server 2019 (Windows 10, version 1809) and later
		/// versions of Windows, as well as by other operating systems.
		/// </summary>
		public override bool SupportedByOS
		{
			get
			{
				OperatingSystem OS = Environment.OSVersion;
				return OS.Platform != PlatformID.Win32NT || OS.Version >= windowsServer2019;
			}
		}

		/// <summary>
		/// How well the algorithm supports an Object Identifier. Data protected using PBES2
		/// can be decrypted by any of the PBES2 algorithms. Of these, algorithms using
		/// AES-256 are preferred, when algorithms are found by Object Identifier.
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the algorithm supports the Object Identifier.</returns>
		public override Grade Supports(ObjectId Oid)
		{
			Grade Result = base.Supports(Oid);

			if (Result > Grade.Barely && this.keySize < 32)
				Result = Grade.Barely;

			return Result;
		}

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
			byte[] IV = PfxEncoder.GetRandomBytes(IvSize);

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
						prf = this.pseudoRandomFunction == HashFunction.SHA1 ? null :  // Default value, omitted in DER (§A.2, RFC 8018).
							new AlgorithmIdentifier()
							{
								algorithm = this.pseudoRandomFunctionOID,
								_rawparameters = PfxEncoder.Asn1Null
							}
					}
				},
				encryptionScheme = new AlgorithmIdentifier()
				{
					algorithm = this.encryptionScheme,
					_rawparameters = PfxEncoder.EncodeOctetString(IV)
				}
			});

			return this.Transform(PlainText, Salt, this.Iterations, this.pseudoRandomFunction,
				this.keySize, IV, true);
		}

		/// <summary>
		/// Decrypts data, using the key derivation function, pseudo-random function and
		/// encryption scheme identified by the algorithm parameters.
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
			PBES2_params Params = PBES2_params.Create(new AsnReader(Parameters, AsnEncodingRules.BER));

			if (!AreEqual(Params.keyDerivationFunc?.algorithm, _DefinedValues.id_PBKDF2))
				throw new NotSupportedException("Key derivation function not supported.");

			PBKDF2_params KdfParams = PBKDF2_params.Create(new AsnReader(
				Params.keyDerivationFunc._rawparameters, AsnEncodingRules.BER));

			if (KdfParams.salt._choice != PBKDF2_params.saltChoice._Options.specified)
				throw new NotSupportedException("Salt source not supported.");

			HashFunction PseudoRandomFunction = GetPseudoRandomFunction(KdfParams.prf?.algorithm);
			int KeySize = GetKeySize(Params.encryptionScheme?.algorithm);

			if (KdfParams.keyLength.HasValue && KdfParams.keyLength.Value != KeySize)
				throw new NotSupportedException("Key length not supported.");

			byte[] IV = new AsnReader(Params.encryptionScheme._rawparameters, AsnEncodingRules.BER).ReadOctetString();
			if (IV.Length != IvSize)
				throw new CryptographicException("Invalid initialization vector.");

			return this.Transform(CipherText, KdfParams.salt.specified,
				GetIterations(KdfParams.iterationCount), PseudoRandomFunction, KeySize, IV, false);
		}

		private static bool AreEqual(ObjectId Id1, ObjectId Id2)
		{
			return !(Id1 is null) && !(Id2 is null) && Id1.Oid == Id2.Oid;
		}

		/// <summary>
		/// Gets the key size of an encryption scheme.
		/// </summary>
		/// <param name="EncryptionScheme">Object Identity of encryption scheme.</param>
		/// <returns>Key size, in bytes.</returns>
		/// <exception cref="NotSupportedException">If the encryption scheme is not
		/// supported.</exception>
		private static int GetKeySize(ObjectId EncryptionScheme)
		{
			if (AreEqual(EncryptionScheme, _DefinedValues.aes128_CBC_PAD))
				return 16;
			else if (AreEqual(EncryptionScheme, _DefinedValues.aes192_CBC_PAD))
				return 24;
			else if (AreEqual(EncryptionScheme, _DefinedValues.aes256_CBC_PAD))
				return 32;
			else
				throw new NotSupportedException("Encryption scheme not supported.");
		}

		/// <summary>
		/// Gets the Object Identity of a pseudo-random function (§B.1, RFC 8018).
		/// </summary>
		/// <param name="HashFunction">Hash function of the HMAC pseudo-random function.</param>
		/// <returns>Object Identity.</returns>
		/// <exception cref="NotSupportedException">If the pseudo-random function is not
		/// supported.</exception>
		private static ObjectId GetPseudoRandomFunctionOID(HashFunction HashFunction)
		{
			switch (HashFunction)
			{
				case HashFunction.SHA1:
					return _DefinedValues.id_hmacWithSHA1;

				case HashFunction.SHA256:
					return _DefinedValues.id_hmacWithSHA256;

				case HashFunction.SHA384:
					return _DefinedValues.id_hmacWithSHA384;

				case HashFunction.SHA512:
					return _DefinedValues.id_hmacWithSHA512;

				default:
					throw new NotSupportedException("Pseudo-random function not supported: HMAC-" +
						HashFunction.ToString());
			}
		}

		/// <summary>
		/// Gets the hash function of a pseudo-random function (§B.1, RFC 8018).
		/// </summary>
		/// <param name="PseudoRandomFunction">Object Identity of the pseudo-random function,
		/// or null, if not available in the parameters (default value).</param>
		/// <returns>Hash function of the HMAC pseudo-random function.</returns>
		/// <exception cref="NotSupportedException">If the pseudo-random function is not
		/// supported.</exception>
		private static HashFunction GetPseudoRandomFunction(ObjectId PseudoRandomFunction)
		{
			if (PseudoRandomFunction is null || AreEqual(PseudoRandomFunction, _DefinedValues.id_hmacWithSHA1))
				return HashFunction.SHA1;   // Default value (§A.2, RFC 8018).
			else if (AreEqual(PseudoRandomFunction, _DefinedValues.id_hmacWithSHA256))
				return HashFunction.SHA256;
			else if (AreEqual(PseudoRandomFunction, _DefinedValues.id_hmacWithSHA384))
				return HashFunction.SHA384;
			else if (AreEqual(PseudoRandomFunction, _DefinedValues.id_hmacWithSHA512))
				return HashFunction.SHA512;
			else
				throw new NotSupportedException("Pseudo-random function not supported.");
		}

		private static HashAlgorithmName GetHashAlgorithmName(HashFunction HashFunction)
		{
			switch (HashFunction)
			{
				case HashFunction.SHA1:
					return HashAlgorithmName.SHA1;

				case HashFunction.SHA256:
					return HashAlgorithmName.SHA256;

				case HashFunction.SHA384:
					return HashAlgorithmName.SHA384;

				case HashFunction.SHA512:
					return HashAlgorithmName.SHA512;

				default:
					throw new NotSupportedException("Hash function not supported: " + HashFunction.ToString());
			}
		}

		private byte[] Transform(byte[] Data, byte[] Salt, int Iterations, HashFunction PseudoRandomFunction,
			int KeySize, byte[] IV, bool Encrypt)
		{
			byte[] PasswordBin = Encoding.UTF8.GetBytes(this.Password);
			byte[] Key = null;

			try
			{
				using (Rfc2898DeriveBytes Kdf = new Rfc2898DeriveBytes(PasswordBin, Salt, Iterations,
					GetHashAlgorithmName(PseudoRandomFunction)))
				{
					Key = Kdf.GetBytes(KeySize);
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
