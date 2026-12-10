using System;
using System.Threading.Tasks;

namespace Waher.Security.DTLS
{
	/// <summary>
	/// Interface for ciphers recognized by the DTLS class library.
	/// </summary>
    public interface ICipher : IDisposable
    {
		/// <summary>
		/// Cipher name.
		/// </summary>
		string Name
		{
			get;
		}

		/// <summary>
		/// IANA cipher suite code:
		/// https://www.iana.org/assignments/tls-parameters/tls-parameters.xml#tls-parameters-4
		/// </summary>
		ushort IanaCipherSuite
		{
			get;
		}

		/// <summary>
		/// Priority. The higher the number, the higher priority.
		/// </summary>
		int Priority
		{
			get;
		}
		
		/// <summary>
		/// Sets the master secret for the session.
		/// </summary>
		/// <param name="Value">Master secret.</param>
		/// <param name="State">Endpoint state.</param>
		void SetMasterSecret(byte[] Value, EndpointState State);

		/// <summary>
		/// If the cipher can be used by the endpoint.
		/// </summary>
		/// <param name="State">Endpoint state.</param>
		/// <returns>If the cipher can be used.</returns>
		bool CanBeUsed(EndpointState State);

		/// <summary>
		/// Sends the Client Key Exchange message flight.
		/// </summary>
		/// <param name="Endpoint">Endpoint.</param>
		/// <param name="State">Endpoint state.</param>
		Task SendClientKeyExchange(DtlsEndpoint Endpoint, EndpointState State);

		/// <summary>
		/// Sends the Server Key Exchange message flight.
		/// </summary>
		/// <param name="Endpoint">Endpoint.</param>
		/// <param name="State">Endpoint state.</param>
		Task SendServerKeyExchange(DtlsEndpoint Endpoint, EndpointState State);

		/// <summary>
		/// Pseudo-random function for the cipher, as defined in §5 of RFC 5246:
		/// https://tools.ietf.org/html/rfc5246#section-5
		/// </summary>
		/// <param name="Secret">Secret</param>
		/// <param name="Label">Label</param>
		/// <param name="Seed">Seed</param>
		/// <param name="NrBytes">Number of bytes to generate.</param>
		byte[] PRF(byte[] Secret, string Label, byte[] Seed, uint NrBytes);

		/// <summary>
		/// Finishes the handshake.
		/// </summary>
		/// <param name="Endpoint">Endpoint.</param>
		/// <param name="State">Endpoint state.</param>
		/// <param name="Resendable">If flight of records is resendable.</param>
		Task SendFinished(DtlsEndpoint Endpoint, EndpointState State, bool Resendable);

		/// <summary>
		/// Verifies the claims in a finished message.
		/// </summary>
		/// <param name="VerifyData">Verify data in finished message.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>If the <paramref name="VerifyData"/> is valid or not.</returns>
		bool VerifyFinished(byte[] VerifyData, EndpointState State);

		/// <summary>
		/// Encrypts data according to the cipher settings.
		/// </summary>
		/// <param name="Data">Data to encrypt.</param>
		/// <param name="Header">Record header. For records carrying a Connection ID (CID), i.e.
		/// records of type <see cref="ContentType.tls12_cid"/> (RFC 9146), the array ends where
		/// the record header ends, as the header does not encode the length of the Connection ID.</param>
		/// <param name="Start">Start offset of header.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>Encrypted data.</returns>
		byte[] Encrypt(byte[] Data, byte[] Header, int Start, EndpointState State);

		/// <summary>
		/// Decrypts data according to the cipher settings.
		/// </summary>
		/// <param name="Data">Data to decrypt.</param>
		/// <param name="Header">Record header. For records carrying a Connection ID (CID), i.e.
		/// records of type <see cref="ContentType.tls12_cid"/> (RFC 9146), the array ends where
		/// the record header ends, as the header does not encode the length of the Connection ID.</param>
		/// <param name="Start">Start offset of header.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>Decrypted data, or null if authentication failed.</returns>
		byte[] Decrypt(byte[] Data, byte[] Header, int Start, EndpointState State);

		/// <summary>
		/// Allows the cipher to process any server key information sent by the DTLS server.
		/// </summary>
		/// <param name="Data">Binary data.</param>
		/// <param name="Offset">Offset where data begins.</param>
		/// <param name="State">Endpoint state.</param>
		void ServerKeyExchange(byte[] Data, ref int Offset, EndpointState State);

		/// <summary>
		/// Allows the cipher to process any client key information sent by the DTLS client.
		/// </summary>
		/// <param name="Data">Binary data.</param>
		/// <param name="Offset">Offset where data begins.</param>
		/// <param name="State">Endpoint state.</param>
		/// <returns>New offset after operation.</returns>
		Task<int> ClientKeyExchange(byte[] Data, int Offset, EndpointState State);
	}
}
