using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Waher.Security.DTLS
{
	/// <summary>
	/// Maintains the communication state for a remote endpoint.
	/// </summary>
	public class EndpointState : IDisposable
	{
		internal object remoteEndpoint;
		internal ICipher pendingCipher = null;
		internal ICipher currentCipher = null;
		internal ICipher previousCipher = null;
		internal MemoryStream buffer = null;
		internal DtlsState state = DtlsState.Created;
		internal DtlsEndpoint localEndpoint;
		internal IDtlsCredentials credentials;
		internal byte[] handshake_client_hello = null;
		internal byte[] handshake_server_hello = null;
		internal byte[] handshake_server_certificate = null;
		internal byte[] handshake_server_key_exchange = null;
		internal byte[] handshake_certificate_request = null;
		internal byte[] handshake_server_hello_done = null;
		internal byte[] handshake_client_certificate = null;
		internal byte[] handshake_client_key_exchange = null;
		internal byte[] handshake_certificate_verify = null;
		internal byte[] handshake_client_finished = null;
		internal byte[] psk_identity_hint = null;
		internal byte[] cookie = new byte[1] { 0 };
		internal byte[] sessionId = new byte[1] { 0 };
		internal byte[] cookieRandom = new byte[32];
		internal byte[] clientRandom = new byte[32];
		internal byte[] serverRandom = Array.Empty<byte>();
		internal byte[] clientHandshakeHash = null;
		internal byte[] serverHandshakeHash = null;
		internal byte[] masterSecret = null;
		internal byte[] client_write_MAC_key = null;
		internal byte[] server_write_MAC_key = null;
		internal byte[] client_write_key = null;
		internal byte[] server_write_key = null;
		internal byte[] client_write_IV = null;
		internal byte[] server_write_IV = null;
		internal ulong nonceCount = 0;
		internal ulong receivedPacketsWindow = 0;
		internal ulong leftEdgeSeqNr = 0;
		internal ulong currentSeqNr = 0;
		internal ulong previousReceivedPacketsWindow = 0;
		internal ulong previousLeftEdgeSeqNr = 0;
		internal ulong previousSeqNr = 0;
		internal ushort currentEpoch = 0;
		internal ushort readEpoch = 0;
		internal byte[] serverFinishedMessage = null;
		internal ushort message_seq = 0;
		internal ushort next_receive_seq = 0;
		internal HandshakeReassembly pendingHandshake;
		internal bool isClient = true;
		internal bool clientFinished = false;
		internal bool serverFinished = false;
		internal int timeoutSeconds = 1;
		internal long flightNr = 0;
		internal LinkedList<ResendableRecord> lastFlight = new LinkedList<ResendableRecord>();
		internal DateTime timeout = DateTime.MinValue;
		internal byte[] localConnectionId = null;
		internal byte[] pendingReadConnectionId = null;
		internal byte[] pendingWriteConnectionId = null;
		internal byte[] currentReadConnectionId = null;
		internal byte[] currentWriteConnectionId = null;
		internal byte[] previousReadConnectionId = null;
		internal byte[] previousWriteConnectionId = null;
		internal ulong newestRecordNumber = 0;

		/// <summary>
		/// Maintains the communication state for a remote endpoint.
		/// </summary>
		/// <param name="LocalEndpoint">Local endpoint.</param>
		/// <param name="RemoteEndpoint">Remote endpoint.</param>
		public EndpointState(DtlsEndpoint LocalEndpoint, object RemoteEndpoint)
		{
			this.localEndpoint = LocalEndpoint;
			this.remoteEndpoint = RemoteEndpoint;
		}

		/// <summary>
		/// If pre-shared keys (PSK) are used.
		/// </summary>
		internal bool UsesPsk
		{
			get
			{
				if (this.credentials is PresharedKey Psk)
					return !(Psk.Identity is null) && !(Psk.Key is null);
				else
					return false;
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			if (!(this.buffer is null))
			{
				this.buffer.Dispose();
				this.buffer = null;
			}

			this.clientHandshakeHash = null;
			this.serverHandshakeHash = null;
		}

		/// <summary>
		/// Remote endpoint.
		/// </summary>
		public object RemoteEndpoint => this.remoteEndpoint;

		/// <summary>
		/// Current DTLS state.
		/// </summary>
		public DtlsState State => this.state;

		/// <summary>
		/// If the use of Connection IDs (CID), as defined in RFC 9146, has been negotiated
		/// for the current epoch.
		/// </summary>
		public bool ConnectionIdNegotiated => !(this.currentReadConnectionId is null);

		/// <summary>
		/// Connection ID (CID), as defined in RFC 9146, the remote endpoint includes in records
		/// it sends to the local endpoint. The local endpoint uses it to identify the connection,
		/// regardless of the address of the remote endpoint. An empty array means the remote
		/// endpoint does not include a Connection ID in its records. Returns null, if Connection
		/// IDs have not been negotiated.
		/// </summary>
		public byte[] LocalConnectionId => (byte[])this.currentReadConnectionId?.Clone();

		/// <summary>
		/// Connection ID (CID), as defined in RFC 9146, the local endpoint includes in records
		/// it sends to the remote endpoint. An empty array means the local endpoint does not
		/// include a Connection ID in its records. Returns null, if Connection IDs have not been
		/// negotiated.
		/// </summary>
		public byte[] RemoteConnectionId => (byte[])this.currentWriteConnectionId?.Clone();

		/// <summary>
		/// Gets the Connection ID the remote endpoint includes in records of a given epoch.
		/// </summary>
		/// <param name="Epoch">Record epoch.</param>
		/// <returns>Connection ID, or null if Connection IDs are not used in the epoch.</returns>
		internal byte[] GetReadConnectionId(ushort Epoch)
		{
			if (Epoch == this.currentEpoch)
				return this.currentReadConnectionId;
			else if (Epoch == this.currentEpoch - 1)
				return this.previousReadConnectionId;
			else
				return null;
		}

		/// <summary>
		/// Gets the Connection ID the local endpoint includes in records of a given epoch.
		/// </summary>
		/// <param name="Epoch">Record epoch.</param>
		/// <returns>Connection ID, or null if Connection IDs are not used in the epoch.</returns>
		internal byte[] GetWriteConnectionId(ushort Epoch)
		{
			if (Epoch == this.currentEpoch)
				return this.currentWriteConnectionId;
			else if (Epoch == this.currentEpoch - 1)
				return this.previousWriteConnectionId;
			else
				return null;
		}

		/// <summary>
		/// Sets the current DTLS state.
		/// </summary>
		internal async Task SetState(DtlsState NewState)
		{
			if (this.state != NewState)
			{
				this.state = NewState;
				await this.localEndpoint.StateChanged(this, NewState);
			}
		}

		internal void CalcClientHandshakeHash()
		{
			if (this.clientHandshakeHash is null)
			{
				using (IncrementalHash H = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
				{
					this.AppendClient(H);
					this.clientHandshakeHash = H.GetHashAndReset();
				}
			}
		}

		private void AppendClient(IncrementalHash H)
		{
			this.Append(this.handshake_client_hello, H);
			this.Append(this.handshake_server_hello, H);
			this.Append(this.handshake_server_certificate, H);
			this.Append(this.handshake_server_key_exchange, H);
			this.Append(this.handshake_certificate_request, H);
			this.Append(this.handshake_server_hello_done, H);
			this.Append(this.handshake_client_certificate, H);
			this.Append(this.handshake_client_key_exchange, H);
			this.Append(this.handshake_certificate_verify, H);
		}

		internal void CalcServerHandshakeHash()
		{
			if (this.serverHandshakeHash is null)
			{
				using (IncrementalHash H = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
				{
					this.AppendClient(H);
					this.Append(this.handshake_client_finished, H);
					this.serverHandshakeHash = H.GetHashAndReset();
				}
			}
		}

		private void Append(byte[] Msg, IncrementalHash H)
		{
			if (!(Msg is null))
				H.AppendData(Msg);
		}

	}
}
