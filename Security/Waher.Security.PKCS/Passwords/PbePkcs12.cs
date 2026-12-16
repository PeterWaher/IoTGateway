using System;
using System.Formats.Asn1;
using System.Numerics;
using System.Security.Cryptography;
using Waher.Security.PKCS.Certificates.PKCS5v2_1;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Pfx;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Implements a password-based encryption algorithm, as defined in §C, RFC 7292 (PKCS#12).
	/// Keys and initialization vectors are derived from the password using the key derivation
	/// function defined in §B.2, RFC 7292.
	/// </summary>
	public abstract class PbePkcs12 : PasswordEncryption
	{
		/// <summary>
		/// Size of generated salts, in bytes.
		/// </summary>
		public const int SaltSize = 8;

		private readonly IHashAlgorithm hashAlgorithm;
		private readonly int keySize;
		private readonly int ivSize;

		/// <summary>
		/// Implements a password-based encryption algorithm, as defined in §C, RFC 7292 (PKCS#12).
		/// </summary>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations</param>
		/// <param name="KeySize">Size of derived keys, in bytes.</param>
		/// <param name="IvSize">Size of derived initialization vectors, in bytes.</param>
		/// <param name="HashAlgorithm">Hash algorithm used when deriving keys and
		/// initialization vectors.</param>
		public PbePkcs12(string Password, int Iterations, int KeySize, int IvSize, IHashAlgorithm HashAlgorithm)
			: base(Password, Iterations)
		{
			if (KeySize <= 0)
				throw new ArgumentException("Must be positive.", nameof(KeySize));

			if (IvSize <= 0)
				throw new ArgumentException("Must be positive.", nameof(IvSize));

			this.keySize = KeySize;
			this.ivSize = IvSize;
			this.hashAlgorithm = HashAlgorithm ?? throw new ArgumentNullException(nameof(HashAlgorithm));
		}

		/// <summary>
		/// Size of derived keys, in bytes.
		/// </summary>
		public int KeySize => this.keySize;

		/// <summary>
		/// Size of derived initialization vectors, in bytes.
		/// </summary>
		public int IvSize => this.ivSize;

		/// <summary>
		/// Hash algorithm used when deriving keys and initialization vectors.
		/// </summary>
		public IHashAlgorithm HashAlgorithm => this.hashAlgorithm;

		/// <summary>
		/// Creates the symmetric cipher used to encrypt and decrypt data.
		/// </summary>
		/// <returns>Symmetric cipher.</returns>
		protected abstract SymmetricAlgorithm CreateCipher();

		/// <summary>
		/// If the algorithm should be supported by the operating system. The password-based
		/// encryption algorithms of PKCS#12 are supported, if the cipher is available on the
		/// platform, and the hash algorithm is supported by the operating system.
		/// </summary>
		public override bool SupportedByOS
		{
			get
			{
				if (!this.hashAlgorithm.SupportedByOS)
					return false;

				try
				{
					using (SymmetricAlgorithm Cipher = this.CreateCipher())
					{
						return true;
					}
				}
				catch (PlatformNotSupportedException)
				{
					return false;
				}
			}
		}

		/// <summary>
		/// Encrypts data. A new random salt is generated for each call.
		/// </summary>
		/// <param name="PlainText">Data to encrypt.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters, to be used in
		/// the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Encrypted data.</returns>
		public override byte[] Encrypt(byte[] PlainText, out byte[] Parameters)
		{
			byte[] Salt = PfxEncoder.GetRandomBytes(SaltSize);

			Parameters = PfxEncoder.Encode(new PBEParameter()   // Same encoding as pkcs-12PbeParams (§C, RFC 7292).
			{
				salt = Salt,
				iterationCount = this.Iterations
			});

			return this.Transform(PlainText, Salt, this.Iterations, true);
		}

		/// <summary>
		/// Decrypts data.
		/// </summary>
		/// <param name="CipherText">Encrypted data.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters, as available in
		/// the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Decrypted data.</returns>
		/// <exception cref="CryptographicException">If data could not be decrypted, for
		/// instance, if the password is incorrect.</exception>
		public override byte[] Decrypt(byte[] CipherText, byte[] Parameters)
		{
			// pkcs-12PbeParams ::= SEQUENCE { salt OCTET STRING, iterations INTEGER }
			// Salts of any size are accepted when decrypting.

			AsnReader Reader = new AsnReader(Parameters, AsnEncodingRules.BER).ReadSequence();
			byte[] Salt = Reader.ReadOctetString();
			BigInteger Iterations = Reader.ReadInteger();
			Reader.ThrowIfNotEmpty();

			return this.Transform(CipherText, Salt, GetIterations(Iterations), false);
		}

		private byte[] Transform(byte[] Data, byte[] Salt, int Iterations, bool Encrypt)
		{
			byte[] FormattedPassword = PfxEncoder.FormatPassword(this.Password);
			byte[] Key = null;
			byte[] IV = null;

			try
			{
				Key = PfxEncoder.DeriveKey(this.hashAlgorithm, FormattedPassword, Salt, Iterations,
					PfxEncoder.KeyMaterial, this.keySize);
				IV = PfxEncoder.DeriveKey(this.hashAlgorithm, FormattedPassword, Salt, Iterations,
					PfxEncoder.InitializationVector, this.ivSize);

				using (SymmetricAlgorithm Cipher = this.CreateCipher())
				{
					Cipher.Mode = CipherMode.CBC;
					Cipher.Padding = PaddingMode.PKCS7;

					using (ICryptoTransform Transform = Encrypt ?
						Cipher.CreateEncryptor(Key, IV) : Cipher.CreateDecryptor(Key, IV))
					{
						return Transform.TransformFinalBlock(Data, 0, Data.Length);
					}
				}
			}
			finally
			{
				Array.Clear(FormattedPassword, 0, FormattedPassword.Length);

				if (!(Key is null))
					Array.Clear(Key, 0, Key.Length);
			}
		}
	}
}
