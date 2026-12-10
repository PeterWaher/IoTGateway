using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Waher.Security.DTLS.Ciphers
{
	/// <summary>
	/// AES CCM cipher:
	/// http://nvlpubs.nist.gov/nistpubs/Legacy/SP/nistspecialpublication800-38c.pdf
	/// </summary>
	public abstract class AesCcmCipher : PskCipher
	{
		private readonly int t;
		private AesCcm aesCcm;

		/// <summary>
		/// AES CCM cipher:
		/// http://nvlpubs.nist.gov/nistpubs/Legacy/SP/nistspecialpublication800-38c.pdf
		/// </summary>
		/// <param name="EncKeyLength">Encryption key size.</param>
		/// <param name="FixedIvLength">Fixed IV length.</param>
		/// <param name="TagLength">Tag length.</param>
		public AesCcmCipher(int EncKeyLength, int FixedIvLength, int TagLength)
			: base(0, EncKeyLength, FixedIvLength)
		{
			this.t = TagLength;
			this.aesCcm = new AesCcm(EncKeyLength * 8, TagLength, 12);
		}

		/// <inheritdoc/>
		public override void Dispose()
		{
			base.Dispose();

			if (!(this.aesCcm is null))
			{
				this.aesCcm.Dispose();
				this.aesCcm = null;
			}
		}

		/// <summary>
		/// Encrypts data according to the cipher settings.
		/// </summary>
		/// <param name="Data">Data to encrypt.</param>
		/// <param name="Header">Record header.</param>
		/// <param name="Start">Start offset of header.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>Encrypted data.</returns>
		public override byte[] Encrypt(byte[] Data, byte[] Header, int Start, EndpointState State)
		{
			lock (this.aesCcm)
			{
				byte[] AeadCipher;
				byte[] CipherText;
				byte[] Nonce;
				byte[] AD = GetAdditionalData(Header, Start, Data.Length);

				if (State.isClient)
				{
					Nonce = this.CreateNonce(true, State);
					CipherText = this.aesCcm.Encrypt(Data, AD, Nonce, State.client_write_key);
				}
				else
				{
					Nonce = this.CreateNonce(false, State);
					CipherText = this.aesCcm.Encrypt(Data, AD, Nonce, State.server_write_key);
				}

				// On AEAD ciphers, see RFC 5246, §6.2.3.3

				int RecordIvLength = Nonce.Length - this.fixedIvLength;
				int N = CipherText.Length;

				AeadCipher = new byte[RecordIvLength + N];

				Buffer.BlockCopy(Nonce, this.fixedIvLength, AeadCipher, 0, RecordIvLength);
				Buffer.BlockCopy(CipherText, 0, AeadCipher, RecordIvLength, N);

				return AeadCipher;
			}
		}

		/// <summary>
		/// Decrypts data according to the cipher settings.
		/// </summary>
		/// <param name="Data">Data to decrypt.</param>
		/// <param name="Header">Record header.</param>
		/// <param name="Start">Start offset of header.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>Decrypted data, or null if authentication failed.</returns>
		public override byte[] Decrypt(byte[] Data, byte[] Header, int Start, EndpointState State)
		{
			lock (this.aesCcm)
			{
				// On AEAD ciphers, see RFC 5246, §6.2.3.3

				int RecordIvLength = 12 - this.fixedIvLength;
				int N = Data.Length - RecordIvLength;

				if (N <= this.t)
					return null;

				byte[] CipherText = new byte[N];
				byte[] Nonce = new byte[12];
				byte[] AD = GetAdditionalData(Header, Start, N - this.t);
				byte[] PlainText;

				Buffer.BlockCopy(Data, 0, Nonce, this.fixedIvLength, RecordIvLength);
				Buffer.BlockCopy(Data, RecordIvLength, CipherText, 0, N);

				if (State.isClient)
				{
					Buffer.BlockCopy(State.server_write_IV, 0, Nonce, 0, this.fixedIvLength);
					PlainText = this.aesCcm.AuthenticateAndDecrypt(CipherText, AD, Nonce, 
						State.server_write_key);
				}
				else
				{
					Buffer.BlockCopy(State.client_write_IV, 0, Nonce, 0, this.fixedIvLength);
					PlainText = this.aesCcm.AuthenticateAndDecrypt(CipherText, AD, Nonce, 
						State.client_write_key);
				}

				return PlainText;
			}
		}
	}
}
