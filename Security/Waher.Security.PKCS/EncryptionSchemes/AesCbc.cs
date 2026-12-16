using System;
using System.Formats.Asn1;
using System.Security.Cryptography;
using Waher.Security.PKCS.Pfx;

namespace Waher.Security.PKCS.EncryptionSchemes
{
	/// <summary>
	/// Abstract base class for AES in CBC mode, with the padding defined in §B.2.5, RFC 8018.
	/// The scheme parameters contain the initialization vector (AES-IV).
	/// </summary>
	public abstract class AesCbc : EncryptionScheme
	{
		/// <summary>
		/// Size of initialization vectors (the AES block size), in bytes.
		/// </summary>
		public const int IvSize = 16;

		private readonly int keySize;

		/// <summary>
		/// Abstract base class for AES in CBC mode, with the padding defined in §B.2.5,
		/// RFC 8018.
		/// </summary>
		/// <param name="KeySize">Size of keys, in bytes: 16, 24 or 32.</param>
		public AesCbc(int KeySize)
			: base()
		{
			if (KeySize != 16 && KeySize != 24 && KeySize != 32)
				throw new ArgumentException("Invalid AES key size.", nameof(KeySize));

			this.keySize = KeySize;
		}

		/// <summary>
		/// Size of keys, in bytes.
		/// </summary>
		public override int KeySize => this.keySize;

		/// <summary>
		/// If the scheme should be supported by the operating system. AES is supported, if
		/// the cipher is available on the platform.
		/// </summary>
		public override bool SupportedByOS
		{
			get
			{
				try
				{
					using (Aes Aes = Aes.Create())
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
		/// Encrypts data. A new random initialization vector is generated for each call.
		/// </summary>
		/// <param name="PlainText">Data to encrypt.</param>
		/// <param name="Key">Key, of <see cref="KeySize"/> bytes.</param>
		/// <param name="Parameters">DER encoding of the scheme parameters (AES-IV), to be used
		/// in the AlgorithmIdentifier identifying the scheme.</param>
		/// <returns>Encrypted data.</returns>
		public override byte[] Encrypt(byte[] PlainText, byte[] Key, out byte[] Parameters)
		{
			byte[] IV = PfxEncoder.GetRandomBytes(IvSize);
			byte[] Result = this.Transform(PlainText, Key, IV, true);

			Parameters = PfxEncoder.EncodeOctetString(IV);   // AES-IV ::= OCTET STRING (SIZE(16)) (§B.2.5, RFC 8018)

			return Result;
		}

		/// <summary>
		/// Decrypts data.
		/// </summary>
		/// <param name="CipherText">Encrypted data.</param>
		/// <param name="Key">Key, of <see cref="KeySize"/> bytes.</param>
		/// <param name="Parameters">DER encoding of the scheme parameters (AES-IV), as available
		/// in the AlgorithmIdentifier identifying the scheme.</param>
		/// <returns>Decrypted data.</returns>
		/// <exception cref="CryptographicException">If data could not be decrypted, for
		/// instance, if the key is incorrect.</exception>
		public override byte[] Decrypt(byte[] CipherText, byte[] Key, byte[] Parameters)
		{
			if (Parameters is null)
				throw new ArgumentNullException(nameof(Parameters));

			byte[] IV = new AsnReader(Parameters, AsnEncodingRules.BER).ReadOctetString();
			if (IV.Length != IvSize)
				throw new CryptographicException("Invalid initialization vector.");

			return this.Transform(CipherText, Key, IV, false);
		}

		private byte[] Transform(byte[] Data, byte[] Key, byte[] IV, bool Encrypt)
		{
			if (Key is null)
				throw new ArgumentNullException(nameof(Key));

			if (Key.Length != this.keySize)
				throw new ArgumentException("Invalid key size.", nameof(Key));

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
	}
}
