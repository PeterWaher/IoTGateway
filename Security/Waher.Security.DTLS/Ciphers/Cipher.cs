using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;

namespace Waher.Security.DTLS.Ciphers
{
	/// <summary>
	/// Base class for all ciphers used in (D)TLS.
	/// </summary>
	public abstract class Cipher : ICipher
	{
		/// <summary>
		/// Size of MAC keys, in bytes.
		/// </summary>
		protected int macKeyLength;

		/// <summary>
		/// Size of encryption keys, in bytes.
		/// </summary>
		protected int encKeyLength;

		/// <summary>
		/// Sized of fixed IV part of nonces, in bytes.
		/// </summary>
		protected int fixedIvLength;

		/// <summary>
		/// Base class for all ciphers used in (D)TLS.
		/// </summary>
		/// <param name="MacKeyLength">MAC key length.</param>
		/// <param name="EncKeyLength">Encryption key size.</param>
		/// <param name="FixedIvLength">Fixed IV length.</param>
		public Cipher(int MacKeyLength, int EncKeyLength, int FixedIvLength)
		{
			this.macKeyLength = MacKeyLength;
			this.encKeyLength = EncKeyLength;
			this.fixedIvLength = FixedIvLength;
		}

		/// <summary>
		/// Cipher name.
		/// </summary>
		public abstract string Name
		{
			get;
		}

		/// <summary>
		/// IANA cipher suite code:
		/// https://www.iana.org/assignments/tls-parameters/tls-parameters.xml#tls-parameters-4
		/// </summary>
		public abstract ushort IanaCipherSuite
		{
			get;
		}

		/// <summary>
		/// Priority. The higher the number, the higher priority.
		/// </summary>
		public abstract int Priority
		{
			get;
		}

		/// <summary>
		/// Sets the master secret for the session.
		/// </summary>
		/// <param name="Value">Master secret.</param>
		/// <param name="State">Endpoint state.</param>
		public virtual void SetMasterSecret(byte[] Value, EndpointState State)
		{
			State.masterSecret = Value;

			// Key calculation: RFC 5246 §6.3:

			byte[] KeyBlock = this.PRF(State.masterSecret, "key expansion",
				State.serverRandom.Join(State.clientRandom),
				(uint)((this.macKeyLength + this.encKeyLength + this.fixedIvLength) << 1));

			int Pos = 0;

			State.client_write_MAC_key = new byte[this.macKeyLength];
			Buffer.BlockCopy(KeyBlock, Pos, State.client_write_MAC_key, 0, this.macKeyLength);
			Pos += this.macKeyLength;

			State.server_write_MAC_key = new byte[this.macKeyLength];
			Buffer.BlockCopy(KeyBlock, Pos, State.server_write_MAC_key, 0, this.macKeyLength);
			Pos += this.macKeyLength;

			State.client_write_key = new byte[this.encKeyLength];
			Buffer.BlockCopy(KeyBlock, Pos, State.client_write_key, 0, this.encKeyLength);
			Pos += this.encKeyLength;

			State.server_write_key = new byte[this.encKeyLength];
			Buffer.BlockCopy(KeyBlock, Pos, State.server_write_key, 0, this.encKeyLength);
			Pos += this.encKeyLength;

			State.client_write_IV = new byte[this.fixedIvLength];
			Buffer.BlockCopy(KeyBlock, Pos, State.client_write_IV, 0, this.fixedIvLength);
			Pos += this.fixedIvLength;

			State.server_write_IV = new byte[this.fixedIvLength];
			Buffer.BlockCopy(KeyBlock, Pos, State.server_write_IV, 0, this.fixedIvLength);
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public virtual void Dispose()
		{
		}

		/// <summary>
		/// If the cipher can be used by the endpoint.
		/// </summary>
		/// <param name="State">Endpoint state.</param>
		/// <returns>If the cipher can be used.</returns>
		public abstract bool CanBeUsed(EndpointState State);

		/// <summary>
		/// Sends the Client Key Exchange message flight.
		/// </summary>
		/// <param name="Endpoint">Endpoint.</param>
		/// <param name="State">Endpoint state.</param>
		public abstract Task SendClientKeyExchange(DtlsEndpoint Endpoint, EndpointState State);

		/// <summary>
		/// Sends the Server Key Exchange message flight.
		/// </summary>
		/// <param name="Endpoint">Endpoint.</param>
		/// <param name="State">Endpoint state.</param>
		public abstract Task SendServerKeyExchange(DtlsEndpoint Endpoint, EndpointState State);

		/// <summary>
		/// Pseudo-random function for the cipher, as defined in §5 of RFC 5246:
		/// https://tools.ietf.org/html/rfc5246#section-5
		/// </summary>
		/// <param name="Secret">Secret</param>
		/// <param name="Label">Label</param>
		/// <param name="Seed">Seed</param>
		/// <param name="NrBytes">Number of bytes to generate.</param>
		public virtual byte[] PRF(byte[] Secret, string Label, byte[] Seed, uint NrBytes)
		{
			// RFC 5246, §5, HMAC and the Pseudorandom Function:

			byte[] Result = new byte[NrBytes];
			byte[] A, P;
			int Pos = 0;
			uint BytesLeft = NrBytes;

			Seed = Encoding.UTF8.GetBytes(Label).Join(Seed);
			A = Seed;

			using (HMACSHA256 Hmac = new HMACSHA256(Secret))
			{
				while (BytesLeft > 0)
				{
					A = Hmac.ComputeHash(A);
					P = Hmac.ComputeHash(A.Join(Seed));

					if (BytesLeft < P.Length)
					{
						Buffer.BlockCopy(P, 0, Result, Pos, (int)BytesLeft);
						Pos += (int)BytesLeft;
						BytesLeft = 0;
					}
					else
					{
						Buffer.BlockCopy(P, 0, Result, Pos, P.Length);
						Pos += P.Length;
						BytesLeft -= (uint)P.Length;
					}
				}
			}

			return Result;
		}

		/// <summary>
		/// Finishes the handshake.
		/// </summary>
		/// <param name="Endpoint">Endpoint.</param>
		/// <param name="State">Endpoint state.</param>
		/// <param name="Resendable">If flight of records is resendable.</param>
		public virtual async Task SendFinished(DtlsEndpoint Endpoint, EndpointState State, bool Resendable)
		{
			if (State.masterSecret is null)
				await Endpoint.SendAlert(AlertLevel.fatal, AlertDescription.handshake_failure, State);
			else
			{
				string Label;
				byte[] HandshakeHash;
				byte[] VerifyData;

				if (State.isClient)
				{
					State.clientFinished = true;
					Label = "client finished";
					State.CalcClientHandshakeHash();
					HandshakeHash = State.clientHandshakeHash;
				}
				else
				{
					State.serverFinished = true;
					Label = "server finished";
					State.CalcServerHandshakeHash();
					HandshakeHash = State.serverHandshakeHash;
				}

				VerifyData = this.PRF(State.masterSecret, Label, HandshakeHash, 12);

				await Endpoint.SendHandshake(HandshakeType.finished, VerifyData, false, Resendable, State);

				if (State.clientFinished && State.serverFinished)
					await Endpoint.HandshakeSuccess(State);
			}
		}

		/// <summary>
		/// Verifies the claims in a finished message.
		/// </summary>
		/// <param name="VerifyData">Verify data in finished message.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>If the <paramref name="VerifyData"/> is valid or not.</returns>
		public virtual bool VerifyFinished(byte[] VerifyData, EndpointState State)
		{
			if (State.masterSecret is null)
				return false;

			string Label;
			byte[] HandshakeHash;
			byte[] VerifyData0;

			if (State.isClient)
			{
				Label = "server finished";
				State.CalcServerHandshakeHash();
				HandshakeHash = State.serverHandshakeHash;
			}
			else
			{
				Label = "client finished";
				State.CalcClientHandshakeHash();
				HandshakeHash = State.clientHandshakeHash;
			}

			VerifyData0 = this.PRF(State.masterSecret, Label, HandshakeHash, 12);

			return DtlsEndpoint.AreEqual(VerifyData0, VerifyData);
		}

		/// <summary>
		/// Computes the additional data used by AEAD ciphers to authenticate the record header.
		/// For records carrying a Connection ID (CID), i.e. records of type
		/// <see cref="ContentType.tls12_cid"/>, the additional data is computed as defined in §5.3 of
		/// RFC 9146. Such record headers do not encode the length of the Connection ID, so the
		/// <paramref name="Header"/> array must end where the record header ends. For other records,
		/// the additional data is computed as defined in §6.2.3.3 of RFC 5246.
		/// </summary>
		/// <param name="Header">Record header.</param>
		/// <param name="Start">Start offset of header.</param>
		/// <param name="Length">Length of plaintext. For records carrying a Connection ID, this is
		/// the length of the DTLSInnerPlaintext structure.</param>
		/// <returns>Additional data.</returns>
		protected static byte[] GetAdditionalData(byte[] Header, int Start, int Length)
		{
			byte[] AdditionalData;

			if (Header[Start] == (byte)ContentType.tls12_cid)
			{
				// §5.3, RFC 9146:
				// additional_data = seq_num_placeholder + tls12_cid + cid_length + tls12_cid +
				//                   DTLSCiphertext.version + epoch + sequence_number + cid +
				//                   length_of_DTLSInnerPlaintext;

				int CidLength = Header.Length - Start - 13;
				int i;

				if (CidLength <= 0 || CidLength > byte.MaxValue)
					throw new ArgumentException("Invalid Connection ID record header.", nameof(Header));

				AdditionalData = new byte[23 + CidLength];

				for (i = 0; i < 8; i++)
					AdditionalData[i] = 0xff;	// seq_num_placeholder

				AdditionalData[8] = (byte)ContentType.tls12_cid;
				AdditionalData[9] = (byte)CidLength;
				AdditionalData[10] = (byte)ContentType.tls12_cid;

				Buffer.BlockCopy(Header, Start + 1, AdditionalData, 11, 10 + CidLength);	// version, epoch, sequence_number, cid
			}
			else
			{
				// §6.2.3.3, RFC 5246:
				// additional_data = seq_num + TLSCompressed.type + TLSCompressed.version + TLSCompressed.length;

				AdditionalData = new byte[13];

				Buffer.BlockCopy(Header, Start + 3, AdditionalData, 0, 8);	// seq_num
				Buffer.BlockCopy(Header, Start, AdditionalData, 8, 3);		// Type, version
			}

			int c = AdditionalData.Length;

			AdditionalData[c - 2] = (byte)(Length >> 8);
			AdditionalData[c - 1] = (byte)Length;

			return AdditionalData;
		}

		// Compare every byte, regardless of where the first difference occurs.
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		internal static bool FixedTimeEquals(byte[] Expected, byte[] Data, int Offset)
		{
			int Difference = 0;
			for (int i = 0; i < Expected.Length; i++)
				Difference |= Expected[i] ^ Data[Offset + i];

			return Difference == 0;
		}

		/// <summary>
		/// Creates a new Nonce value.
		/// </summary>
		/// <param name="ClientSender">If the client is the sender (true), or the server (false).</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>New nonce value.</returns>
		protected byte[] CreateNonce(bool ClientSender, EndpointState State)
		{
			// Nonce calculation defind in RFC 5288, §3.

			byte[] Nonce = new byte[12];

			if (ClientSender)
				Buffer.BlockCopy(State.client_write_IV, 0, Nonce, 0, this.fixedIvLength);
			else
				Buffer.BlockCopy(State.server_write_IV, 0, Nonce, 0, this.fixedIvLength);

			ulong c = State.nonceCount++;
			int Pos = 12;
			int i;

			for (i = 0; i < 8; i++)
			{
				Nonce[--Pos] = (byte)c;
				c >>= 8;
			}

			return Nonce;
		}

		/// <summary>
		/// Allows the cipher to process any server key information sent by the DTLS server.
		/// </summary>
		/// <param name="Data">Binary data.</param>
		/// <param name="Offset">Offset where data begins.</param>
		/// <param name="State">Endpoint state.</param>
		public abstract void ServerKeyExchange(byte[] Data, ref int Offset, EndpointState State);

		/// <summary>
		/// Allows the cipher to process any client key information sent by the DTLS client.
		/// </summary>
		/// <param name="Data">Binary data.</param>
		/// <param name="Offset">Offset where data begins.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>New offset after operation.</returns>
		public abstract Task<int> ClientKeyExchange(byte[] Data, int Offset, EndpointState State);

		/// <summary>
		/// Encrypts data according to the cipher settings.
		/// </summary>
		/// <param name="Data">Data to encrypt.</param>
		/// <param name="Header">Record header.</param>
		/// <param name="Start">Start offset of header.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>Encrypted data.</returns>
		public abstract byte[] Encrypt(byte[] Data, byte[] Header, int Start, EndpointState State);

		/// <summary>
		/// Decrypts data according to the cipher settings.
		/// </summary>
		/// <param name="Data">Data to decrypt.</param>
		/// <param name="Header">Record header.</param>
		/// <param name="Start">Start offset of header.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>Decrypted data, or null if authentication failed.</returns>
		public abstract byte[] Decrypt(byte[] Data, byte[] Header, int Start, EndpointState State);
	}
}
