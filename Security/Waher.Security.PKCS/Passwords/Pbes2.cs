using System;
using System.Formats.Asn1;
using System.Security.Cryptography;
using System.Text;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS.Certificates.PKCS5v2_1;
using Waher.Security.PKCS.EncryptionSchemes;
using Waher.Security.PKCS.Pfx;
using Waher.Security.PKCS.PseudoRandomFunctions;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018), using PBKDF2
	/// (§5.2, RFC 8018) as key derivation function.
	/// </summary>
	/// <remarks>
	/// Data is encrypted using the encryption scheme and pseudo-random function selected when
	/// the object is created. Data is decrypted using the encryption scheme and pseudo-random
	/// function identified by the algorithm parameters. Other schemes and functions than those
	/// selected are found by Object Identifier, among the types implementing
	/// <see cref="IEncryptionScheme"/> and <see cref="IPseudoRandomFunction"/>, in the
	/// inventory of types maintained by <see cref="Types"/>.
	/// </remarks>
	public abstract class Pbes2 : PasswordEncryption
	{
		/// <summary>
		/// Size of generated salts, in bytes.
		/// </summary>
		public const int SaltSize = 16;

		private readonly IEncryptionScheme encryptionScheme;
		private readonly IPseudoRandomFunction pseudoRandomFunction;

		/// <summary>
		/// Implements the PBES2 password-based encryption scheme (§6.2, RFC 8018).
		/// </summary>
		/// <param name="Password">Password. The password is encoded using UTF-8 before being
		/// used as input to PBKDF2.</param>
		/// <param name="Iterations">Number of iterations</param>
		/// <param name="EncryptionScheme">Encryption scheme used when encrypting data.</param>
		/// <param name="PseudoRandomFunction">Pseudo-random function used by PBKDF2 when
		/// encrypting data.</param>
		public Pbes2(string Password, int Iterations, IEncryptionScheme EncryptionScheme,
			IPseudoRandomFunction PseudoRandomFunction)
			: base(Password, Iterations)
		{
			this.encryptionScheme = EncryptionScheme ?? throw new ArgumentNullException(nameof(EncryptionScheme));
			this.pseudoRandomFunction = PseudoRandomFunction ?? throw new ArgumentNullException(nameof(PseudoRandomFunction));
		}

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public override string AlgorithmOID => _DefinedValues.id_PBES2.Oid;

		/// <summary>
		/// Encryption scheme used when encrypting data.
		/// </summary>
		public IEncryptionScheme EncryptionScheme => this.encryptionScheme;

		/// <summary>
		/// Pseudo-random function used by PBKDF2 when encrypting data.
		/// </summary>
		public IPseudoRandomFunction PseudoRandomFunction => this.pseudoRandomFunction;

		/// <summary>
		/// If the algorithm should be supported by the operating system, i.e. if its
		/// encryption scheme and pseudo-random function are supported by the operating system.
		/// </summary>
		public override bool SupportedByOS
		{
			get => this.encryptionScheme.SupportedByOS && this.pseudoRandomFunction.SupportedByOS;
		}

		/// <summary>
		/// How well the algorithm supports an Object Identifier. Data protected using PBES2
		/// can be decrypted by any of the PBES2 algorithms. Of these, algorithms using 256-bit
		/// keys are preferred, when algorithms are found by Object Identifier.
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the algorithm supports the Object Identifier.</returns>
		public override Grade Supports(ObjectId Oid)
		{
			Grade Result = base.Supports(Oid);

			if (Result > Grade.Barely && this.encryptionScheme.KeySize < 32)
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
			byte[] Key = this.DeriveKeyFromPassword(this.pseudoRandomFunction, Salt, this.Iterations,
				this.encryptionScheme.KeySize);
			byte[] SchemeParameters;
			byte[] Result;

			try
			{
				Result = this.encryptionScheme.Encrypt(PlainText, Key, out SchemeParameters);
			}
			finally
			{
				Array.Clear(Key, 0, Key.Length);
			}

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
						prf = this.pseudoRandomFunction.AlgorithmOID == _DefinedValues.id_hmacWithSHA1.Oid ? null :  // Default value, omitted in DER (§A.2, RFC 8018).
							new AlgorithmIdentifier()
							{
								algorithm = new ObjectId(this.pseudoRandomFunction.AlgorithmOID),
								_rawparameters = PfxEncoder.Asn1Null
							}
					}
				},
				encryptionScheme = new AlgorithmIdentifier()
				{
					algorithm = new ObjectId(this.encryptionScheme.AlgorithmOID),
					_rawparameters = SchemeParameters
				}
			});

			return Result;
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
		/// that are not found.</exception>
		public override byte[] Decrypt(byte[] CipherText, byte[] Parameters)
		{
			PBES2_params Params = PBES2_params.Create(new AsnReader(Parameters, AsnEncodingRules.BER));

			if (!AreEqual(Params.keyDerivationFunc?.algorithm, _DefinedValues.id_PBKDF2))
				throw new NotSupportedException("Key derivation function not supported.");

			PBKDF2_params KdfParams = PBKDF2_params.Create(new AsnReader(
				Params.keyDerivationFunc._rawparameters, AsnEncodingRules.BER));

			if (KdfParams.salt._choice != PBKDF2_params.saltChoice._Options.specified)
				throw new NotSupportedException("Salt source not supported.");

			IPseudoRandomFunction PseudoRandomFunction = this.FindPseudoRandomFunction(
				KdfParams.prf?.algorithm ?? _DefinedValues.id_hmacWithSHA1);   // Default value (§A.2, RFC 8018).
			IEncryptionScheme EncryptionScheme = this.FindEncryptionScheme(Params.encryptionScheme?.algorithm);

			if (KdfParams.keyLength.HasValue && KdfParams.keyLength.Value != EncryptionScheme.KeySize)
				throw new NotSupportedException("Key length not supported.");

			byte[] Key = this.DeriveKeyFromPassword(PseudoRandomFunction, KdfParams.salt.specified,
				GetIterations(KdfParams.iterationCount), EncryptionScheme.KeySize);

			try
			{
				return EncryptionScheme.Decrypt(CipherText, Key, Params.encryptionScheme._rawparameters);
			}
			finally
			{
				Array.Clear(Key, 0, Key.Length);
			}
		}

		private static bool AreEqual(ObjectId Id1, ObjectId Id2)
		{
			return !(Id1 is null) && !(Id2 is null) && Id1.Oid == Id2.Oid;
		}

		/// <summary>
		/// Finds the pseudo-random function identified by an Object Identifier.
		/// </summary>
		/// <param name="AlgorithmOID">Object Identifier of the pseudo-random function.</param>
		/// <returns>Pseudo-random function.</returns>
		/// <exception cref="NotSupportedException">If the pseudo-random function is not
		/// found.</exception>
		private IPseudoRandomFunction FindPseudoRandomFunction(ObjectId AlgorithmOID)
		{
			if (AlgorithmOID.Oid == this.pseudoRandomFunction.AlgorithmOID)
				return this.pseudoRandomFunction;
			else if (Primitives.TryFindAlgorithm(AlgorithmOID, out IPseudoRandomFunction Result))
				return Result;
			else
				throw new NotSupportedException("Pseudo-random function not supported: " + AlgorithmOID.Oid);
		}

		/// <summary>
		/// Finds the encryption scheme identified by an Object Identifier.
		/// </summary>
		/// <param name="AlgorithmOID">Object Identifier of the encryption scheme.</param>
		/// <returns>Encryption scheme.</returns>
		/// <exception cref="NotSupportedException">If the encryption scheme is not
		/// found.</exception>
		private IEncryptionScheme FindEncryptionScheme(ObjectId AlgorithmOID)
		{
			if (AlgorithmOID is null)
				throw new NotSupportedException("Encryption scheme not supported.");
			else if (AlgorithmOID.Oid == this.encryptionScheme.AlgorithmOID)
				return this.encryptionScheme;
			else if (Primitives.TryFindAlgorithm(AlgorithmOID, out IEncryptionScheme Result))
				return Result;
			else
				throw new NotSupportedException("Encryption scheme not supported: " + AlgorithmOID.Oid);
		}

		private byte[] DeriveKeyFromPassword(IPseudoRandomFunction PseudoRandomFunction, byte[] Salt,
			int Iterations, int KeySize)
		{
			byte[] PasswordBin = Encoding.UTF8.GetBytes(this.Password);

			try
			{
				return DeriveKey(PseudoRandomFunction, PasswordBin, Salt, Iterations, KeySize);
			}
			finally
			{
				Array.Clear(PasswordBin, 0, PasswordBin.Length);
			}
		}

		/// <summary>
		/// Derives a key from a password, using the key derivation function PBKDF2 (§5.2,
		/// RFC 8018).
		/// </summary>
		/// <param name="PseudoRandomFunction">Underlying pseudo-random function.</param>
		/// <param name="Password">Password, as an octet string.</param>
		/// <param name="Salt">Salt.</param>
		/// <param name="Iterations">Iteration count.</param>
		/// <param name="NrBytes">Number of bytes to derive.</param>
		/// <returns>Derived key.</returns>
		public static byte[] DeriveKey(IPseudoRandomFunction PseudoRandomFunction, byte[] Password,
			byte[] Salt, int Iterations, int NrBytes)
		{
			if (PseudoRandomFunction is null)
				throw new ArgumentNullException(nameof(PseudoRandomFunction));

			if (Password is null)
				throw new ArgumentNullException(nameof(Password));

			if (Salt is null)
				throw new ArgumentNullException(nameof(Salt));

			if (Iterations <= 0)
				throw new ArgumentException("Must be positive.", nameof(Iterations));

			if (NrBytes < 0)
				throw new ArgumentException("Must be non-negative.", nameof(NrBytes));

			int SaltSize = Salt.Length;
			byte[] Block = new byte[SaltSize + 4];   // S || INT(i)
			byte[] Result = new byte[NrBytes];
			uint BlockIndex = 0;
			int Pos = 0;
			int i, j, c;

			Buffer.BlockCopy(Salt, 0, Block, 0, SaltSize);

			while (Pos < NrBytes)
			{
				BlockIndex++;

				Block[SaltSize] = (byte)(BlockIndex >> 24);
				Block[SaltSize + 1] = (byte)(BlockIndex >> 16);
				Block[SaltSize + 2] = (byte)(BlockIndex >> 8);
				Block[SaltSize + 3] = (byte)BlockIndex;

				byte[] U = PseudoRandomFunction.Compute(Password, Block);   // U_1
				byte[] T = (byte[])U.Clone();

				try
				{
					c = T.Length;
					if (c == 0)
						throw new CryptographicException("Pseudo-random function returned no output.");

					for (i = 1; i < Iterations; i++)
					{
						byte[] Previous = U;

						U = PseudoRandomFunction.Compute(Password, Previous);   // U_(i+1)
						Array.Clear(Previous, 0, Previous.Length);

						if (U.Length != c)
							throw new CryptographicException("Pseudo-random function returned output of varying size.");

						for (j = 0; j < c; j++)
							T[j] ^= U[j];
					}

					j = Math.Min(c, NrBytes - Pos);
					Buffer.BlockCopy(T, 0, Result, Pos, j);
					Pos += j;
				}
				finally
				{
					Array.Clear(U, 0, U.Length);
					Array.Clear(T, 0, T.Length);
				}
			}

			return Result;
		}
	}
}
