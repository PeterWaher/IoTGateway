using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking;
using Waher.Networking.Sniffers;
using Waher.Runtime.Cache;
using Waher.Runtime.Inventory;
using Waher.Runtime.Timing;

namespace Waher.Security.DTLS
{
    /// <summary>
    /// DTLS endpoint class. Manages a client or server DTLS endpoint connection, as defined
    /// in RFC 6347: https://tools.ietf.org/html/rfc6347.
    /// </summary>
    public class DtlsEndpoint : CommunicationLayer, IDisposable
	{
		private const int MaxPlaintextLength = 1 << 14;

		private static ICipher[] ciphers = null;
		private static Dictionary<ushort, ICipher> ciphersPerCode = null;

		private Cache<object, EndpointState> states;
		private Scheduler timeouts;
		internal readonly DtlsMode mode;
		private RandomNumberGenerator rnd;
		private ICommunicationLayer comLayer;
		private readonly IUserSource users;
		private readonly string requiredPrivilege;
		private readonly Dictionary<string, EndpointState> statesByConnectionId = new Dictionary<string, EndpointState>();
		private readonly Dictionary<int, int> nrConnectionIdsByLength = new Dictionary<int, int>();
		private double probabilityPacketLoss = 0;
		private int? connectionIdLength = null;

		static DtlsEndpoint()
		{
			InitCiphers();
			Types.OnInvalidated += (Sender, e) => InitCiphers();
		}

		private static void InitCiphers()
		{
			List<ICipher> Ciphers = new List<ICipher>();
			Dictionary<ushort, ICipher> PerCode = new Dictionary<ushort, ICipher>();

			foreach (Type T in Types.GetTypesImplementingInterface(typeof(ICipher)))
			{
				ConstructorInfo CI = Types.GetDefaultConstructor(T);
				if (CI is null)
					continue;

				try
				{
					ICipher Cipher = (ICipher)CI.Invoke(Types.NoParameters);
					Ciphers.Add(Cipher);
					PerCode[Cipher.IanaCipherSuite] = Cipher;
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}

			Ciphers.Sort((x, y) => y.Priority - x.Priority);
			ciphers = Ciphers.ToArray();
			ciphersPerCode = PerCode;
		}

		/// <summary>
		/// DTLS endpoint class. Manages a client or server DTLS endpoint connection, as defined
		/// in RFC 6347: https://tools.ietf.org/html/rfc6347.
		/// </summary>
		/// <param name="Mode">DTLS Mode of operation.</param>
		/// <param name="ComLayer">Communication layer.</param>
		/// <param name="Sniffers">Sniffers.</param>
		public DtlsEndpoint(DtlsMode Mode, ICommunicationLayer ComLayer, params ISniffer[] Sniffers)
			: this(Mode, ComLayer, null, null, Sniffers)
		{
		}

		/// <summary>
		/// DTLS endpoint class. Manages a client or server DTLS endpoint connection, as defined
		/// in RFC 6347: https://tools.ietf.org/html/rfc6347.
		/// </summary>
		/// <param name="Mode">DTLS Mode of operation.</param>
		/// <param name="ComLayer">Communication layer.</param>
		/// <param name="Users">User data source, if pre-shared keys should be allowed by a DTLS server endpoint.</param>
		/// <param name="Sniffers">Sniffers.</param>
		public DtlsEndpoint(DtlsMode Mode, ICommunicationLayer ComLayer, IUserSource Users,
			params ISniffer[] Sniffers)
			: this(Mode, ComLayer, Users, null, Sniffers)
		{
		}

		/// <summary>
		/// DTLS endpoint class. Manages a client or server DTLS endpoint connection, as defined
		/// in RFC 6347: https://tools.ietf.org/html/rfc6347.
		/// </summary>
		/// <param name="Mode">DTLS Mode of operation.</param>
		/// <param name="ComLayer">Communication layer.</param>
		/// <param name="Users">User data source, if pre-shared keys should be allowed by a DTLS server endpoint.</param>
		/// <param name="RequiredPrivilege">Required privilege, for the user to be acceptable
		/// in PSK handshakes.</param>
		/// <param name="Sniffers">Sniffers.</param>
		public DtlsEndpoint(DtlsMode Mode, ICommunicationLayer ComLayer, IUserSource Users,
			string RequiredPrivilege, params ISniffer[] Sniffers)
			: this(Mode, ComLayer, Users, RequiredPrivilege, (int?)null, Sniffers)
		{
		}

		/// <summary>
		/// DTLS endpoint class. Manages a client or server DTLS endpoint connection, as defined
		/// in RFC 6347: https://tools.ietf.org/html/rfc6347, using Connection IDs (CID), as defined
		/// in RFC 9146: https://tools.ietf.org/html/rfc9146.
		/// </summary>
		/// <param name="Mode">DTLS Mode of operation.</param>
		/// <param name="ComLayer">Communication layer.</param>
		/// <param name="ConnectionIdLength">Length, in bytes (0-255), of the Connection IDs the endpoint 
		/// generates and asks remote endpoints to include in records sent to it. A value of 0 means 
		/// Connection IDs are supported, without asking remote endpoints to include one. This is
		/// a suitable choice for clients. See <see cref="ConnectionIdLength"/> for details.</param>
		/// <param name="Sniffers">Sniffers.</param>
		/// <exception cref="ArgumentOutOfRangeException">If <paramref name="ConnectionIdLength"/> is
		/// outside of the valid range.</exception>
		public DtlsEndpoint(DtlsMode Mode, ICommunicationLayer ComLayer, int ConnectionIdLength,
			params ISniffer[] Sniffers)
			: this(Mode, ComLayer, null, null, (int?)ConnectionIdLength, Sniffers)
		{
		}

		/// <summary>
		/// DTLS endpoint class. Manages a client or server DTLS endpoint connection, as defined
		/// in RFC 6347: https://tools.ietf.org/html/rfc6347, using Connection IDs (CID), as defined
		/// in RFC 9146: https://tools.ietf.org/html/rfc9146.
		/// </summary>
		/// <param name="Mode">DTLS Mode of operation.</param>
		/// <param name="ComLayer">Communication layer.</param>
		/// <param name="Users">User data source, if pre-shared keys should be allowed by a DTLS server endpoint.</param>
		/// <param name="ConnectionIdLength">Length, in bytes (0-255), of the Connection IDs the endpoint 
		/// generates and asks remote endpoints to include in records sent to it. A value of 0 means 
		/// Connection IDs are supported, without asking remote endpoints to include one. Servers 
		/// typically use a positive value. See <see cref="ConnectionIdLength"/> for details.</param>
		/// <param name="Sniffers">Sniffers.</param>
		/// <exception cref="ArgumentOutOfRangeException">If <paramref name="ConnectionIdLength"/> is
		/// outside of the valid range.</exception>
		public DtlsEndpoint(DtlsMode Mode, ICommunicationLayer ComLayer, IUserSource Users,
			int ConnectionIdLength, params ISniffer[] Sniffers)
			: this(Mode, ComLayer, Users, null, (int?)ConnectionIdLength, Sniffers)
		{
		}

		/// <summary>
		/// DTLS endpoint class. Manages a client or server DTLS endpoint connection, as defined
		/// in RFC 6347: https://tools.ietf.org/html/rfc6347, using Connection IDs (CID), as defined
		/// in RFC 9146: https://tools.ietf.org/html/rfc9146.
		/// </summary>
		/// <param name="Mode">DTLS Mode of operation.</param>
		/// <param name="ComLayer">Communication layer.</param>
		/// <param name="Users">User data source, if pre-shared keys should be allowed by a DTLS server endpoint.</param>
		/// <param name="RequiredPrivilege">Required privilege, for the user to be acceptable
		/// in PSK handshakes.</param>
		/// <param name="ConnectionIdLength">Length, in bytes (0-255), of the Connection IDs the endpoint 
		/// generates and asks remote endpoints to include in records sent to it. A value of 0 means 
		/// Connection IDs are supported, without asking remote endpoints to include one. Servers 
		/// typically use a positive value. See <see cref="ConnectionIdLength"/> for details.</param>
		/// <param name="Sniffers">Sniffers.</param>
		/// <exception cref="ArgumentOutOfRangeException">If <paramref name="ConnectionIdLength"/> is
		/// outside of the valid range.</exception>
		public DtlsEndpoint(DtlsMode Mode, ICommunicationLayer ComLayer, IUserSource Users,
			string RequiredPrivilege, int ConnectionIdLength, params ISniffer[] Sniffers)
			: this(Mode, ComLayer, Users, RequiredPrivilege, (int?)ConnectionIdLength, Sniffers)
		{
		}

		private DtlsEndpoint(DtlsMode Mode, ICommunicationLayer ComLayer, IUserSource Users,
			string RequiredPrivilege, int? ConnectionIdLength, ISniffer[] Sniffers)
			: base(false, Sniffers)
		{
			CheckConnectionIdLength(ConnectionIdLength);

			this.mode = Mode;
			this.users = Users;
			this.requiredPrivilege = RequiredPrivilege;
			this.connectionIdLength = ConnectionIdLength;
			this.rnd = RandomNumberGenerator.Create();
			this.timeouts = new Scheduler();
			this.states = new Cache<object, EndpointState>(int.MaxValue, TimeSpan.MaxValue, TimeSpan.FromHours(1), true);

			this.states.Removed += this.States_Removed;

			this.comLayer = ComLayer;
			this.comLayer.PacketReceived += this.DataReceived;
		}

		private async Task States_Removed(object Sender, CacheItemEventArgs<object, EndpointState> e)
		{
			if (!e.Key.Equals(e.Value.remoteEndpoint))
				return;     // Remote endpoint has changed (RFC 9146). State lives on under its new key.

			if (e.Value.state == DtlsState.SessionEstablished ||
				e.Value.state == DtlsState.Handshake)
			{
				await e.Value.SetState(DtlsState.Closed);
				await this.SendAlert(AlertLevel.fatal, AlertDescription.close_notify, e.Value);
			}

			this.UnregisterConnectionId(e.Value);
			e.Value.Dispose();
		}

		/// <summary>
		/// User data source, if pre-shared keys should be allowed by a DTLS server endpoint.
		/// </summary>
		public IUserSource Users => this.users;

		/// <summary>
		/// Required privilege, for the user to be acceptable in PSK handshakes.
		/// </summary>
		public string RequiredPrivilege => this.requiredPrivilege;

		/// <summary>
		/// Probability of packet loss. Is by default 0.
		/// Can be used to simulate lossy network.
		/// </summary>
		public double ProbabilityPacketLoss
		{
			get { return this.probabilityPacketLoss; }
			set
			{
				if (value < 0 || value > 1)
				{
					throw new ArgumentOutOfRangeException("Valid probabilities lie between 0 and 1.",
						nameof(this.ProbabilityPacketLoss));
				}

				this.probabilityPacketLoss = value;
			}
		}

		/// <summary>
		/// Controls the use of Connection IDs (CID), as defined in RFC 9146. Connection IDs allow
		/// a DTLS session to survive changes in the address of the remote endpoint, for instance
		/// due to NAT rebinding.
		///
		/// The value is the length, in bytes (0-255), of the Connection IDs the endpoint generates
		/// and asks remote endpoints to include in records they send to it. A value of 0 means the
		/// endpoint supports Connection IDs, and includes the Connection ID of the remote endpoint
		/// in records it sends, if the remote endpoint so requests, but does not ask the remote
		/// endpoint to include a Connection ID in records sent to it. This is a suitable choice for
		/// clients. Servers typically use a positive value.
		///
		/// The default value is null, meaning Connection IDs are not used, and the endpoint behaves
		/// as defined in RFC 6347. Changes only affect handshakes made after the change.
		/// </summary>
		/// <exception cref="ArgumentOutOfRangeException">If set to a value outside of the valid range.</exception>
		public int? ConnectionIdLength
		{
			get { return this.connectionIdLength; }
			set
			{
				CheckConnectionIdLength(value);
				this.connectionIdLength = value;
			}
		}

		/// <summary>
		/// Checks if a Connection ID length is valid.
		/// </summary>
		/// <param name="ConnectionIdLength">Connection ID length, or null if Connection IDs are not used.</param>
		/// <exception cref="ArgumentOutOfRangeException">If the length is outside of the valid range.</exception>
		internal static void CheckConnectionIdLength(int? ConnectionIdLength)
		{
			if (ConnectionIdLength.HasValue && (ConnectionIdLength.Value < 0 || ConnectionIdLength.Value > byte.MaxValue))
			{
				throw new ArgumentOutOfRangeException(nameof(ConnectionIdLength),
					"Valid Connection ID lengths lie between 0 and 255.");
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			if (!(this.timeouts is null))
			{
				this.timeouts.Dispose();
				this.timeouts = null;
			}

			if (!(this.states is null))
			{
				this.states.Clear();
				this.states.Dispose();
				this.states = null;
			}

			lock (this.statesByConnectionId)
			{
				this.statesByConnectionId.Clear();
				this.nrConnectionIdsByLength.Clear();
			}

			if (!(this.comLayer is null))
			{
				this.comLayer.PacketReceived -= this.DataReceived;
				this.comLayer = null;
			}

			if (!(this.rnd is null))
			{
				this.rnd.Dispose();
				this.rnd = null;
			}
		}

		private double NextDouble()
		{
			byte[] A = new byte[4];

			lock (this.rnd)
			{
				this.rnd.GetBytes(A);
			}

			double d = BitConverter.ToUInt32(A, 0);
			d /= uint.MaxValue;

			return d;
		}

		private bool PacketLost()
		{
			return (this.NextDouble() <= this.probabilityPacketLoss);
		}

		private async Task DataReceived(bool ConstantBuffer, byte[] Data, object RemoteEndpoint)
		{
			try
			{
				int Pos = 0;
				int Len = Data.Length;
				int Start;

				if (this.probabilityPacketLoss > 0 && this.PacketLost())
				{
					if (this.HasSniffers)
						this.Warning(DateTime.Now.ToString("T") + " Received packet lost.");

					return;
				}

				this.ReceiveBinary(ConstantBuffer, Data);

				EndpointState AddressState = null;
				EndpointState State;
				bool First = true;

				while (Pos + 13 <= Len)
				{
					Start = Pos;

					DTLSPlaintext Rec = new DTLSPlaintext()
					{
						type = (ContentType)Data[Pos],
						version = new ProtocolVersion()
						{
							major = Data[Pos + 1],
							minor = Data[Pos + 2]
						},
						epoch = GetUInt16(Data, Pos + 3),
						sequence_number = GetUInt48(Data, Pos + 5),
						length = 0,
						fragment = null,
						datagram = Data,
						recordOffset = Pos,
						cid = null,
						remoteEndpoint = RemoteEndpoint
					};

					Pos += 11;

					if (Rec.type == ContentType.tls12_cid)
					{
						// §3, RFC 9146: The Connection ID is used to look up the connection and
						// the security association. Records with Connection IDs must not create
						// new states, as they are only used once a session has been negotiated.

						State = this.GetStateByConnectionId(Data, Pos, Len, out Rec.cid);
						if (State is null)
						{
							this.Error(DateTime.Now.ToString("T") + " Packet dropped. Unknown connection ID.");
							break;  // Length of record unknown. Remaining records cannot be parsed.
						}

						Pos += Rec.cid.Length;
					}
					else
					{
						if (AddressState is null)
							AddressState = this.GetState(RemoteEndpoint, false);

						State = AddressState;
					}

					Rec.length = GetUInt16(Data, Pos);

					Pos += 2;
					if (Pos + Rec.length > Len)
						break;

					// TLSCiphertext can exceed TLSPlaintext by at most 2048 bytes.
					if (Rec.length > MaxPlaintextLength + 2048)
					{
						Pos += Rec.length;
						continue;
					}

					Rec.fragment = new byte[Rec.length];
					Buffer.BlockCopy(Data, Pos, Rec.fragment, 0, Rec.length);
					Pos += Rec.length;

					if (await this.RecordReceived(Rec, Data, Start, State, First))
						First = false;

					if (State.state == DtlsState.Failed || State.state == DtlsState.Closed)
						break;
				}
			}
			catch (Exception ex)
			{
				this.Exception(ex);
			}
		}

		internal async Task<bool> RecordReceived(DTLSPlaintext Record, byte[] RecordData, int Start,
			EndpointState State, bool StartOfFlight)
		{
			if (Record.version.major != 254)
			{
				this.Error(DateTime.Now.ToString("T") + " Packet dropped. Protocol version not recognized.");
				return false; // Not DTLS 1.x
			}

			if (Record.type == ContentType.application_data && Record.epoch == 0)
				return false;

			// Anti-replay §4.1.2.6

			if (Record.epoch != State.readEpoch)
			{
				this.Error(DateTime.Now.ToString("T") + " Packet dropped. Unexpected epoch (" +
					Record.epoch + ", expected " + State.readEpoch.ToString() + ").");
				return false;
			}

			// §3, RFC 9146: Once encryption is enabled, records carry a Connection ID, if a
			// non-zero-length Connection ID has been negotiated for the direction. Otherwise, the
			// record format defined in RFC 6347 is used.

			byte[] ReadConnectionId = Record.epoch > 0 ? State.GetReadConnectionId(Record.epoch) : null;
			bool ConnectionIdExpected = !(ReadConnectionId is null) && ReadConnectionId.Length > 0;

			if (Record.type == ContentType.tls12_cid)
			{
				if (!ConnectionIdExpected || !AreEqual(Record.cid, ReadConnectionId))
				{
					this.Error(DateTime.Now.ToString("T") + " Packet dropped. Unexpected connection ID.");
					return false;
				}
			}
			else if (ConnectionIdExpected)
			{
				this.Error(DateTime.Now.ToString("T") + " Packet dropped. Connection ID expected.");
				return false;
			}

			bool PreviousEpoch = Record.epoch != State.currentEpoch;
			ulong LeftEdge = PreviousEpoch ? State.previousLeftEdgeSeqNr : State.leftEdgeSeqNr;
			ulong Window = PreviousEpoch ? State.previousReceivedPacketsWindow : State.receivedPacketsWindow;
			long Offset = (long)(Record.sequence_number - LeftEdge);

			if (Offset < 0)
			{
				this.Error(DateTime.Now.ToString("T") + " Packet dropped. Old sequence number.");
				return false;
			}

			if (Offset < 64 && (Window & (1UL << (int)Offset)) != 0)
			{
				this.Error(DateTime.Now.ToString("T") + " Packet dropped. Sequence number already processed.");
				return false;
			}

			if (Record.epoch > 0)
			{
				try
				{
					ICipher Cipher = PreviousEpoch ? State.previousCipher : State.currentCipher;

					if (Record.type == ContentType.tls12_cid)
					{
						// The header of a record carrying a Connection ID does not encode the
						// length of the Connection ID, so the cipher receives the header separately.

						byte[] Header = new byte[13 + Record.cid.Length];
						Buffer.BlockCopy(RecordData, Start, Header, 0, Header.Length);

						Record.fragment = Cipher.Decrypt(Record.fragment, Header, 0, State);
					}
					else
						Record.fragment = Cipher.Decrypt(Record.fragment, RecordData, Start, State);
				}
				catch (Exception ex)
				{
					this.Exception(ex);
					Record.fragment = null;
				}

				if (Record.fragment is null)
				{
					this.Error(DateTime.Now.ToString("T") + " Packet dropped. Decryption failed.");
					return false;
				}

				if (Record.fragment.Length > MaxPlaintextLength)
					return false;

				if (Record.type == ContentType.tls12_cid && !this.GetInnerPlaintext(ref Record))
					return false;

				Record.length = (ushort)Record.fragment.Length;

				// §6, RFC 9146: The address of the remote endpoint is only updated, if the record
				// has been cryptographically verified, and is newer than any previously received
				// record. The application is informed of the change using the
				// OnRemoteEndpointChanged event, so it can validate the new address.

				ulong RecordNumber = Record.epoch;
				RecordNumber <<= 48;
				RecordNumber |= Record.sequence_number;

				if (RecordNumber > State.newestRecordNumber)
				{
					State.newestRecordNumber = RecordNumber;

					if (!(Record.cid is null) && !(Record.remoteEndpoint is null) &&
						!Record.remoteEndpoint.Equals(State.remoteEndpoint))
					{
						await this.UpdateRemoteEndpoint(State, Record.remoteEndpoint);
					}
				}

				if (this.HasSniffers)
				{
					byte[] NewRecord = new byte[13 + Record.length];
					Buffer.BlockCopy(Record.datagram, Record.recordOffset, NewRecord, 0, 11);
					Buffer.BlockCopy(Record.fragment, 0, NewRecord, 13, Record.length);

					NewRecord[0] = (byte)Record.type;  // Real content type, if Connection ID is used.
					NewRecord[11] = (byte)(Record.length >> 8);
					NewRecord[12] = (byte)Record.length;

					Record.datagram = NewRecord;
					Record.recordOffset = 0;
				}
			}

			else if (Record.fragment.Length > MaxPlaintextLength)
				return false;

			if ((Record.type == ContentType.handshake && Record.fragment.Length < 12) ||
				(Record.type == ContentType.alert && Record.fragment.Length < 2))
				return false;

			if (this.HasSniffers)
				this.SniffMsg(Record.datagram, Record.recordOffset, true, Record.cid);

			if (Record.type == ContentType.handshake)
			{
				if (!await this.ReceiveHandshakeFragments(Record, State, StartOfFlight))
					return false;
			}
			else if (!await this.ProcessRecord(Record, State, StartOfFlight))
				return false;

			// Dispatch can advance the epoch or receive more records before returning.
			if (Record.epoch == State.currentEpoch)
				MarkReceived(Record.sequence_number, ref State.leftEdgeSeqNr, ref State.receivedPacketsWindow);
			else if (Record.epoch == State.currentEpoch - 1)
				MarkReceived(Record.sequence_number, ref State.previousLeftEdgeSeqNr, ref State.previousReceivedPacketsWindow);

			return true;
		}

		/// <summary>
		/// Extracts the content and the real content type of a record carrying a Connection ID,
		/// from the DTLSInnerPlaintext structure defined in §4 of RFC 9146.
		/// </summary>
		/// <param name="Record">Record, whose fragment contains the decrypted DTLSInnerPlaintext
		/// structure. The record will be updated with the content and real content type.</param>
		/// <returns>If the structure was valid.</returns>
		private bool GetInnerPlaintext(ref DTLSPlaintext Record)
		{
			// struct {
			//     opaque content[length];
			//     ContentType real_type;
			//     uint8 zeros[length_of_padding];
			// } DTLSInnerPlaintext;

			byte[] InnerPlaintext = Record.fragment;
			int i = InnerPlaintext.Length;

			while (i > 0 && InnerPlaintext[i - 1] == 0)
				i--;

			if (i == 0)
			{
				this.Error(DateTime.Now.ToString("T") + " Packet dropped. Content type missing.");
				return false;
			}

			ContentType RealType = (ContentType)InnerPlaintext[--i];
			if (RealType == ContentType.tls12_cid)
			{
				this.Error(DateTime.Now.ToString("T") + " Packet dropped. Invalid content type.");
				return false;
			}

			Record.type = RealType;
			Record.fragment = new byte[i];
			Buffer.BlockCopy(InnerPlaintext, 0, Record.fragment, 0, i);

			return true;
		}

		/// <summary>
		/// Updates the remote endpoint of a session, after a cryptographically verified record,
		/// newer than any previously received record, carrying a Connection ID, has been received
		/// from a new remote endpoint (§6, RFC 9146).
		/// </summary>
		/// <param name="State">Endpoint state.</param>
		/// <param name="NewRemoteEndpoint">New remote endpoint.</param>
		private async Task UpdateRemoteEndpoint(EndpointState State, object NewRemoteEndpoint)
		{
			object OldRemoteEndpoint = State.remoteEndpoint;
			Cache<object, EndpointState> States = this.states;

			if (States is null)
				return;

			// Never take over the address of another active session.

			if (States.TryGetValue(NewRemoteEndpoint, out EndpointState Prev) &&
				Prev != State && IsActive(Prev))
			{
				if (this.HasSniffers)
				{
					this.Warning(DateTime.Now.ToString("T") + " Remote endpoint not changed to " +
						NewRemoteEndpoint.ToString() + ", as it is used by another session.");
				}

				return;
			}

			State.remoteEndpoint = NewRemoteEndpoint;

			States.Add(NewRemoteEndpoint, State);     // Replaces any inactive state.
			States.Remove(OldRemoteEndpoint);

			if (this.HasSniffers)
			{
				this.Information(DateTime.Now.ToString("T") + " Remote endpoint changed from " +
					OldRemoteEndpoint.ToString() + " to " + NewRemoteEndpoint.ToString() + ".");
			}

			await this.OnRemoteEndpointChanged.Raise(this, new RemoteEndpointChangedEventArgs(State, OldRemoteEndpoint));
		}

		/// <summary>
		/// If an endpoint state is used by a session that is established, or being negotiated.
		/// </summary>
		/// <param name="State">Endpoint state.</param>
		/// <returns>If state is in use.</returns>
		private static bool IsActive(EndpointState State)
		{
			switch (State.state)
			{
				case DtlsState.SessionEstablished:
				case DtlsState.Handshake:
					return true;

				case DtlsState.Created:
					return !(State.handshake_client_hello is null);

				default:
					return false;
			}
		}

		/// <summary>
		/// Event raised when the remote endpoint of a session has changed, for instance due to
		/// NAT rebinding. Such changes are only detected if Connection IDs (CID) are used, as
		/// defined in RFC 9146 (see <see cref="ConnectionIdLength"/>). The remote endpoint is only
		/// changed after a cryptographically verified record, newer than any previously received
		/// record, has been received from a new address. Applications requiring protection
		/// against address spoofing can use this event to validate the new address, for instance
		/// using an application-level request/response exchange, and close the session if
		/// validation fails (§6, RFC 9146).
		/// </summary>
		public event EventHandlerAsync<RemoteEndpointChangedEventArgs> OnRemoteEndpointChanged = null;

		private static void MarkReceived(ulong SequenceNumber, ref ulong LeftEdge, ref ulong Window)
		{
			if (SequenceNumber < LeftEdge)
				return;

			long Offset = (long)(SequenceNumber - LeftEdge);
			if (Offset >= 64)
			{
				ulong Diff = (ulong)(Offset - 63);

				if (Diff >= 64)
					Window = 0;
				else
					Window >>= (int)Diff;

				LeftEdge += Diff;
				Offset -= (long)Diff;
			}

			Window |= 1UL << (int)Offset;
		}

		private string TlsVersion(byte[] Data, int Offset)
		{
			StringBuilder Version = new StringBuilder();

			byte Major = Data[Offset++];
			byte Minor = Data[Offset++];

			if (Major >= 128)
			{
				Version.Append('D');

				Major ^= 255;
				Minor ^= 255;
			}

			Version.Append("TLS ");
			Version.Append(Major.ToString());
			Version.Append('.');
			Version.Append(Minor.ToString());

			return Version.ToString();
		}

		private void SniffMsg(byte[] Data, int Offset, bool Rx, byte[] ConnectionId)
		{
			StringBuilder Msg = new StringBuilder();

			Msg.Append(DateTime.Now.ToString("T"));

			if (Rx)
				Msg.Append(" RX: ");
			else
				Msg.Append(" TX: ");

			ContentType ContentType = (ContentType)Data[Offset];
			string Ver = this.TlsVersion(Data, Offset + 1);
			ushort Epoch = GetUInt16(Data, Offset + 3);
			ulong SeqNr = GetUInt48(Data, Offset + 5);
			uint? MsgNr = null;
			int? Len = null;
			int? FOffset = null;
			int? FLen = null;

			Msg.Append(ContentType.ToString());
			Msg.Append(", ");

			switch (ContentType)
			{
				case ContentType.handshake:
					HandshakeType HandshakeType = (HandshakeType)Data[Offset + 13];
					Len = GetUInt24(Data, Offset + 14);
					MsgNr = GetUInt16(Data, Offset + 17);
					FOffset = GetUInt24(Data, Offset + 19);
					FLen = GetUInt24(Data, Offset + 22);

					Msg.Append(HandshakeType.ToString());
					break;

				case ContentType.alert:
					AlertLevel AlertLevel = (AlertLevel)Data[Offset + 13];
					AlertDescription AlertDescription = (AlertDescription)Data[Offset + 14];

					Msg.Append(AlertLevel.ToString());
					Msg.Append(", ");
					Msg.Append(AlertDescription.ToString());
					break;
			}

			Msg.Append(" (");
			Msg.Append(Ver);
			Msg.Append(", Epoch: ");
			Msg.Append(Epoch.ToString());
			Msg.Append(", seq: ");
			Msg.Append(SeqNr.ToString());

			if (!(ConnectionId is null))
			{
				Msg.Append(", cid: ");
				Msg.Append(Hashes.BinaryToString(ConnectionId));
			}

			if (MsgNr.HasValue)
			{
				Msg.Append(", msg: ");
				Msg.Append(MsgNr.Value.ToString());
				Msg.Append(", len: ");
				Msg.Append(Len.Value.ToString());
				Msg.Append(", foffs: ");
				Msg.Append(FOffset.Value.ToString());
				Msg.Append(", flen: ");
				Msg.Append(FLen.Value.ToString());
			}

			Msg.Append(')');

			this.Information(Msg.ToString());
		}

		private async Task<bool> ReceiveHandshakeFragments(DTLSPlaintext Record, EndpointState State, bool StartOfFlight)
		{
			byte[] Data = Record.fragment;
			int Pos = 0;

			while (Pos < Data.Length)
			{
				if (Data.Length - Pos < 12)
					return false;

				int Length = GetUInt24(Data, Pos + 1);
				int Offset = GetUInt24(Data, Pos + 6);
				int Count = GetUInt24(Data, Pos + 9);
				if (Count > Data.Length - Pos - 12 || Offset > Length - Count || (Count == 0 && Length != 0))
					return false;

				int Size = 12 + Count;
				ushort Sequence = GetUInt16(Data, Pos + 4);
				HandshakeType Type = (HandshakeType)Data[Pos];
				bool First = StartOfFlight;
				HandshakeReassembly Pending = State.pendingHandshake;

				if (Count != Length || (!(Pending is null) && Sequence == State.next_receive_seq))
				{
					// Buffer only the expected message. A future message can be retransmitted.
					if (Sequence != State.next_receive_seq)
						return false;

					if (Pending is null)
					{
						Pending = new HandshakeReassembly(Record.epoch, Sequence, Type, Length, First);
						State.pendingHandshake = Pending;
					}

					if (!Pending.Matches(Record.epoch, Sequence, Type, Length) ||
						!Pending.Add(Data, Pos + 12, Offset, Count))
						return false;

					if (Pending.Complete)
					{
						Record.fragment = Pending.GetMessage(Data, Pos);
						First = Pending.StartOfFlight;
						State.pendingHandshake = null;
					}
					else
					{
						Pos += Size;
						StartOfFlight = false;
						continue;
					}
				}
				else if (Size == Data.Length)
					Record.fragment = Data;
				else
				{
					Record.fragment = new byte[Size];
					Buffer.BlockCopy(Data, Pos, Record.fragment, 0, Size);
				}

				if (!await this.ProcessRecord(Record, State, First))
					return false;

				Pos += Size;
				StartOfFlight = false;
			}

			return true;
		}

		private async Task<bool> ProcessRecord(DTLSPlaintext Record, EndpointState State, bool StartOfFlight)
		{
			try
			{
				switch (Record.type)
				{
					case ContentType.handshake:
						HandshakeType HandshakeType = (HandshakeType)Record.fragment[0];

						int MessageSeqNr = Record.fragment[4];
						MessageSeqNr <<= 8;
						MessageSeqNr |= Record.fragment[5];

						if (!State.isClient && State.state == DtlsState.SessionEstablished &&
							Record.epoch > 0 && HandshakeType == HandshakeType.finished &&
							AreEqual(Record.fragment, State.handshake_client_finished) &&
							!(State.serverFinishedMessage is null))
						{
							await this.SendRecord(ContentType.change_cipher_spec, new byte[] { 1 }, true,
								false, State, (ushort)(Record.epoch - 1));
							await this.SendRecord(ContentType.handshake, State.serverFinishedMessage, false,
								false, State, Record.epoch);
							break;
						}

						if (MessageSeqNr != State.next_receive_seq)
						{
							if (MessageSeqNr != 0)
							{
								this.Error(DateTime.Now.ToString("T") +
									" Packet dropped. Expected message number " +
									State.next_receive_seq.ToString() + ", but was " +
									MessageSeqNr.ToString() + ".");

								return false;  // Not the expected handshake sequence number.
							}
							else if (HandshakeType == HandshakeType.client_hello ||
							   HandshakeType == HandshakeType.hello_request)
							{
								State.message_seq = 0;
								State.next_receive_seq = 0;
							}
							else
							{
								this.Error(DateTime.Now.ToString("T") +
									" Packet dropped. Expected message number " +
									State.next_receive_seq.ToString() + ", but was " +
									MessageSeqNr.ToString() + ".");

								return false;  // Not the expected handshake sequence number.
							}
						}

						if (StartOfFlight)
						{
							lock (State.lastFlight)
							{
								State.flightNr++;
								State.lastFlight.Clear();
								State.timeoutSeconds = 1;
							}
						}

						State.pendingHandshake = null;
						State.next_receive_seq++;

						int Pos = 12;

						this.AddHandshakeMessageToHash(HandshakeType, Record.fragment, 0,
							Record.fragment.Length, State, false);

						switch (HandshakeType)
						{
							case HandshakeType.hello_verify_request:
								if (this.mode == DtlsMode.Server)
									break;

								if (Record.fragment[Pos++] != 254)  // Major version.
									await this.HandshakeFailure(State, "DTLS version mismatch.", AlertDescription.protocol_version);
								else
								{
									Pos++;  // Minor version.

									int Len = Record.fragment[Pos++];
									State.cookie = new byte[Len + 1];
									Buffer.BlockCopy(Record.fragment, Pos - 1, State.cookie, 0, Len + 1);
									Pos += Len;

									await this.SendClientHello(State);
								}
								break;

							case HandshakeType.server_hello:
								if (this.mode == DtlsMode.Server)
									break;

								if (Record.fragment[Pos++] != 254 || Record.fragment[Pos++] != 253)  // Protocol version.
									await this.HandshakeFailure(State, "DTLS version mismatch.", AlertDescription.protocol_version);
								else
								{
									State.serverRandom = new byte[32];
									Buffer.BlockCopy(Record.fragment, Pos, State.serverRandom, 0, 32);
									Pos += 32;

									byte[] PrevSessionId = State.sessionId;

									int Len = Record.fragment[Pos++];
									State.sessionId = new byte[Len];
									Buffer.BlockCopy(Record.fragment, Pos, State.sessionId, 0, Len);
									Pos += Len;

									ushort CipherSuite = Record.fragment[Pos++];
									CipherSuite <<= 8;
									CipherSuite |= Record.fragment[Pos++];

									byte CompressionMethod = Record.fragment[Pos++];

									// TODO: Compression methods.

									State.pendingCipher = null;

									if (!ciphersPerCode.TryGetValue(CipherSuite, out State.pendingCipher))
										State.pendingCipher = null;

									if (State.pendingCipher is null || CompressionMethod != 0)
									{
										await this.HandshakeFailure(State, "Cipher and compression mode agreement not reached.",
											AlertDescription.handshake_failure);
									}
									else if (!(State.pendingReadConnectionId is null))
									{
										// Extensions are only processed if the client offered
										// Connection IDs, as no other extensions are offered.

										await this.ProcessServerHelloExtensions(Record.fragment, Pos, State);
									}
								}
								break;

							case HandshakeType.server_hello_done:
								if (this.mode == DtlsMode.Server)
									break;

								await State.pendingCipher.SendClientKeyExchange(this, State);
								break;

							case HandshakeType.server_key_exchange:
								if (this.mode == DtlsMode.Server)
									break;

								State.pendingCipher?.ServerKeyExchange(Record.fragment, ref Pos, State);
								break;

							case HandshakeType.client_hello:
								if (this.mode == DtlsMode.Client)
									break;

								if (Record.fragment[Pos++] != 254)  // Major version.
									break;

								Pos++;  // Minor version.

								byte[] ClientRandom = new byte[32];
								Buffer.BlockCopy(Record.fragment, Pos, ClientRandom, 0, 32);
								Pos += 32;

								byte SessionIdLen = Record.fragment[Pos++];
								byte[] SessionId = new byte[SessionIdLen];
								Buffer.BlockCopy(Record.fragment, Pos, SessionId, 0, SessionIdLen);
								Pos += SessionIdLen;

								byte CookieLen = Record.fragment[Pos++];
								byte[] Cookie = new byte[CookieLen];
								Buffer.BlockCopy(Record.fragment, Pos, Cookie, 0, CookieLen);
								Pos += CookieLen;

								int CipherPos = Pos;
								ushort NrCiphers = Record.fragment[Pos++];
								NrCiphers <<= 1;
								NrCiphers |= Record.fragment[Pos++];

								if ((NrCiphers & 1) != 0)
									break;

								NrCiphers >>= 1;

								int i;
								ushort CipherCode = 0;
								ICipher Cipher = null;

								for (i = 0; i < NrCiphers; i++)
								{
									CipherCode = Record.fragment[Pos++];
									CipherCode <<= 8;
									CipherCode |= Record.fragment[Pos++];

									if (ciphersPerCode.TryGetValue(CipherCode, out Cipher))
									{
										Pos += (NrCiphers - i - 1) << 1;
										break;
									}
								}

								int CompressionPos = Pos;
								byte NrCompressionMethods = Record.fragment[Pos++];
								bool NullCompression = false;

								for (i = 0; i < NrCompressionMethods; i++)
								{
									if (Record.fragment[Pos++] == 0)
									{
										NullCompression = true;
										Pos += (NrCompressionMethods - i - 1);
										break;
									}
								}

								if (Cipher is null || !NullCompression)
								{
									await this.SendAlert(AlertLevel.warning, AlertDescription.handshake_failure, State);
									break;
								}

								// TODO: Session resumption (RFC 6347, § 4.2.4, Figure 2).

								using (IncrementalHash CookieHash = IncrementalHash.CreateHMAC(
									HashAlgorithmName.SHA256, State.cookieRandom))
								{
									CookieHash.AppendData(Encoding.UTF8.GetBytes(State.remoteEndpoint.ToString()));
									CookieHash.AppendData(Record.fragment, 0, 2);   // Version.
									CookieHash.AppendData(ClientRandom);
									CookieHash.AppendData(Record.fragment, CipherPos, 2 + (NrCiphers << 1));
									CookieHash.AppendData(Record.fragment, CompressionPos, 1 + NrCompressionMethods);

									byte[] Cookie2 = CookieHash.GetHashAndReset();
									byte CookieLen2 = (byte)Cookie2.Length;

									if (CookieLen == 0 || !AreEqual(Cookie, Cookie2))
									{
										byte[] HelloVerifyRequest = new byte[3 + CookieLen2];
										HelloVerifyRequest[0] = 254;
										HelloVerifyRequest[1] = 253;
										HelloVerifyRequest[2] = (byte)CookieLen2;

										Buffer.BlockCopy(Cookie2, 0, HelloVerifyRequest, 3, CookieLen2);

										await this.SendHandshake(HandshakeType.hello_verify_request,
											HelloVerifyRequest, false, true, State);

										break;
									}
								}

								// Extensions (§7.4.1.4, RFC 5246) are only processed if Connection IDs
								// (RFC 9146) are enabled, as no other extensions are supported.

								byte[] ClientConnectionId = null;

								if (this.connectionIdLength.HasValue)
								{
									Dictionary<ushort, byte[]> Extensions = ParseExtensions(Record.fragment, Pos);

									if (Extensions is null ||
										(Extensions.TryGetValue((ushort)ExtensionType.connection_id, out byte[] ExtensionData) &&
										!TryParseConnectionId(ExtensionData, out ClientConnectionId)))
									{
										await this.SendAlert(AlertLevel.fatal, AlertDescription.decode_error, State);
										break;
									}
								}

								SessionIdLen = 32;
								SessionId = new byte[32];

								State.serverRandom = new byte[32];

								lock (this.rnd)
								{
									this.rnd.GetBytes(SessionId);
									this.rnd.GetBytes(State.serverRandom);
								}

								await this.OnIncomingHandshakeStarted.Raise(this, new RemoteEndpointEventArgs(State), false);

								this.SetUnixTime(State.serverRandom, 0);

								// §3, RFC 9146: The server responds with the Connection ID it wishes
								// to receive, if the client offered Connection IDs.

								byte[] ServerHelloExtensions;

								if (ClientConnectionId is null)
								{
									State.pendingReadConnectionId = null;
									State.pendingWriteConnectionId = null;
									ServerHelloExtensions = null;
								}
								else
								{
									State.pendingReadConnectionId = this.GetLocalConnectionId(State);
									State.pendingWriteConnectionId = ClientConnectionId;
									ServerHelloExtensions = EncodeConnectionIdExtension(State.pendingReadConnectionId);
								}

								byte[] ServerHello = new byte[70 + (ServerHelloExtensions?.Length ?? 0)];
								State.sessionId = SessionId;
								State.clientRandom = ClientRandom;

								ServerHello[0] = 254;
								ServerHello[1] = 253;
								Buffer.BlockCopy(State.serverRandom, 0, ServerHello, 2, 32);
								ServerHello[34] = 32;
								Buffer.BlockCopy(SessionId, 0, ServerHello, 35, 32);
								ServerHello[67] = (byte)(CipherCode >> 8);
								ServerHello[68] = (byte)CipherCode;
								ServerHello[69] = 0;

								if (!(ServerHelloExtensions is null))
									Buffer.BlockCopy(ServerHelloExtensions, 0, ServerHello, 70, ServerHelloExtensions.Length);

								State.pendingCipher = Cipher;
								State.clientFinished = false;
								State.serverFinished = false;

								await this.SendHandshake(HandshakeType.server_hello, ServerHello,
									true, true, State);
								await Cipher.SendServerKeyExchange(this, State);
								break;

							case HandshakeType.client_key_exchange:
								if (this.mode == DtlsMode.Client)
									break;

								if (!(State.pendingCipher is null))
									Pos = await State.pendingCipher.ClientKeyExchange(Record.fragment, Pos, State);
								break;

							case HandshakeType.finished:
								if (Record.epoch == 0 || Record.epoch != State.currentEpoch || State.currentCipher is null)
									return false;

								byte[] VerifyData = new byte[12];
								Buffer.BlockCopy(Record.fragment, Pos, VerifyData, 0, 12);
								Pos += 12;

								if (!State.currentCipher.VerifyFinished(VerifyData, State))
								{
									await this.HandshakeFailure(State, "Verify data not valid.", AlertDescription.decrypt_error);
									break;
								}

								if (State.isClient)
									State.serverFinished = true;
								else
									State.clientFinished = true;

								if (State.clientFinished && State.serverFinished)
									await this.HandshakeSuccess(State);
								else
								{
									await this.SendRecord(ContentType.change_cipher_spec,
										new byte[] { 1 }, true, false, State, (ushort)(State.currentEpoch - 1));

									await State.currentCipher.SendFinished(this, State, false);
								}
								break;

							case HandshakeType.hello_request:
								if (this.mode == DtlsMode.Server)
									break;

								if (State.state == DtlsState.SessionEstablished)
								{
									await State.SetState(DtlsState.Handshake);
									await this.StartHandshake(State.remoteEndpoint);
								}
								break;

							case HandshakeType.certificate:             // TODO
							case HandshakeType.certificate_request:     // TODO
							case HandshakeType.certificate_verify:      // TODO
								break;
						}
						break;

					case ContentType.change_cipher_spec:

						// Make sure the hash of the other side is calculated before 
						// the finished message is received.

						if (Record.fragment.Length != 1 || Record.fragment[0] != 1 ||
							State.pendingCipher is null || State.masterSecret is null ||
							State.state == DtlsState.SessionEstablished)
							return false;

						if (State.isClient)
							State.CalcServerHandshakeHash();
						else
							State.CalcClientHandshakeHash();

						if (State.readEpoch == State.currentEpoch)
							this.ChangeCipherSpec(State, State.isClient);

						State.pendingHandshake = null;
						State.readEpoch++;
						break;

					case ContentType.alert:
						if (Record.fragment.Length >= 2)
						{
							AlertLevel Level = (AlertLevel)Record.fragment[0];
							AlertDescription Description = (AlertDescription)Record.fragment[1];

							if (Description == AlertDescription.close_notify)
							{
								if (this.HasSniffers)
									this.Information(DateTime.Now.ToString("T") + " Session closed.");

								if (State.state == DtlsState.Handshake ||
									State.state == DtlsState.SessionEstablished)
								{
									await this.SendAlert(Level, Description, State);  // Send close notification back.
								}

								await State.SetState(DtlsState.Closed);
								this.states.Remove(State.remoteEndpoint);
							}
							else if (Description == AlertDescription.handshake_failure)
							{
								await this.HandshakeFailure(State, "Handshake failed.", Description);
							}
							else if (Level == AlertLevel.fatal)
							{
								if (State.state == DtlsState.Handshake)
									await this.HandshakeFailure(State, "Fatal error.", Description);
								else
									await this.SessionFailure(State, "Fatal error.", Description);
							}
							else if (this.HasSniffers)
							{
								this.Warning(DateTime.Now.ToString("T") + " Non-fatal alert received: " +
									Description.ToString());
							}
						}
						break;

					case ContentType.application_data:
						if (State.State != DtlsState.SessionEstablished)
							break;

						await this.OnApplicationDataReceived.Raise(this, new ApplicationDataEventArgs(State, Record.fragment));
						break;

					default:
						break;
				}

				return true;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				await this.HandshakeFailure(State, "Unexpected error: " + ex.Message, AlertDescription.internal_error);
				return false;
			}
		}

		/// <summary>
		/// Event raised when application data has been received.
		/// </summary>
		public event EventHandlerAsync<ApplicationDataEventArgs> OnApplicationDataReceived = null;

		internal Task SendAlert(AlertLevel Level, AlertDescription Description, EndpointState State)
		{
			return this.SendRecord(ContentType.alert, new byte[] { (byte)Level, (byte)Description }, false, false, State);
		}

		internal static bool AreEqual(byte[] A1, byte[] A2)
		{
			if ((A1 is null) ^ (A2 is null))
				return false;

			if (A1 is null)
				return true;

			return A1.Length == A2.Length && Ciphers.Cipher.FixedTimeEquals(A1, A2, 0);
		}

		internal async Task HandshakeSuccess(EndpointState State)
		{
			lock (State.lastFlight)
			{
				State.flightNr++;
				State.lastFlight.Clear();
			}

			await State.SetState(DtlsState.SessionEstablished);

			await this.OnHandshakeSuccessful.Raise(this, new RemoteEndpointEventArgs(State));
		}

		/// <summary>
		/// Event raised when handshake has been successful.
		/// </summary>
		public event EventHandlerAsync<RemoteEndpointEventArgs> OnHandshakeSuccessful = null;

		/// <summary>
		/// Event raised when an incoming handshake has begun.
		/// </summary>
		public event EventHandlerAsync<RemoteEndpointEventArgs> OnIncomingHandshakeStarted = null;

		private async Task HandshakeFailure(EndpointState State, string Reason, AlertDescription Descripton)
		{
			await State.SetState(DtlsState.Failed);

			await this.OnHandshakeFailed.Raise(this, new FailureEventArgs(State, Reason, Descripton));

			this.states?.Remove(State.remoteEndpoint);
		}

		/// <summary>
		/// Event raised when handshake fails.
		/// </summary>
		public event EventHandlerAsync<FailureEventArgs> OnHandshakeFailed = null;

		private async Task SessionFailure(EndpointState State, string Reason, AlertDescription Descripton)
		{
			await State.SetState(DtlsState.Failed);

			await this.OnSessionFailed.Raise(this, new FailureEventArgs(State, Reason, Descripton));

			this.states?.Remove(State.remoteEndpoint);
		}

		/// <summary>
		/// Event raised when session fails.
		/// </summary>
		public event EventHandlerAsync<FailureEventArgs> OnSessionFailed = null;

		/// <summary>
		/// Event raised, when DTLS state is changed.
		/// </summary>
		public event EventHandlerAsync<StateChangedEventArgs> OnStateChanged = null;

		internal Task StateChanged(EndpointState State, DtlsState NewState)
		{
			return this.OnStateChanged.Raise(this, new StateChangedEventArgs(State, NewState));
		}

		private static ushort GetUInt16(byte[] Data, int Pos)
		{
			ushort Result = Data[Pos++];
			Result <<= 8;
			Result |= Data[Pos];

			return Result;
		}

		private static int GetUInt24(byte[] Data, int Pos)
		{
			int Result = Data[Pos++];
			Result <<= 8;
			Result |= Data[Pos++];
			Result <<= 8;
			Result |= Data[Pos];

			return Result;
		}

		private static ulong GetUInt48(byte[] Data, int Pos)
		{
			ulong Result = 0;
			int i;

			for (i = 0; i < 6; i++)
			{
				Result <<= 8;
				Result |= Data[Pos++];
			}

			return Result;
		}

		/// <summary>
		/// Sends a DTLS-encoded record.
		/// </summary>
		/// <param name="Type">Record type.</param>
		/// <param name="Fragment">Fragment.</param>
		/// <param name="More">If more records is to be included in the same datagram.</param>
		/// <param name="Resendable">If flight is resendable.</param>
		/// <param name="State">Endpoint state.</param>
		internal Task SendRecord(ContentType Type, byte[] Fragment, bool More, bool Resendable,
			EndpointState State)
		{
			return this.SendRecord(Type, Fragment, More, Resendable, State, State.currentEpoch);
		}

		private async Task SendRecord(ContentType Type, byte[] Fragment, bool More, bool Resendable,
			EndpointState State, ushort Epoch)
		{
			// §3, RFC 6655, defines seq_num: In DTLS, the 64-bit seq_num is the 16-bit epoch concatenated with the 48 - bit seq_num.

			if (Fragment.Length > MaxPlaintextLength)
				throw new ArgumentOutOfRangeException(nameof(Fragment), "DTLS plaintext records are limited to 16384 bytes.");

			// §3, RFC 9146: Once encryption is enabled, records carry the Connection ID of the
			// remote endpoint, if a non-zero-length Connection ID has been negotiated for the
			// direction. The length of the DTLSInnerPlaintext structure, which includes the
			// content type, must not exceed 2^14 (§5, RFC 9146).

			byte[] ConnectionId = Epoch > 0 ? State.GetWriteConnectionId(Epoch) : null;

			if (!(ConnectionId is null))
			{
				if (ConnectionId.Length == 0)
					ConnectionId = null;
				else if (Fragment.Length >= MaxPlaintextLength)
				{
					throw new ArgumentOutOfRangeException(nameof(Fragment),
						"DTLS plaintext records sent using Connection IDs are limited to 16383 bytes.");
				}
			}

			ResendableRecord Rec;

			if (Resendable)
			{
				lock (State.lastFlight)
				{
					Rec = new ResendableRecord()
					{
						Epoch = Epoch,
						Type = Type,
						Fragment = Fragment,
						More = More
					};

					State.lastFlight.AddLast(Rec);
				}
			}
			else
				Rec = null;

			ulong SequenceNr;
			ICipher Cipher;

			if (Epoch == State.currentEpoch)
			{
				SequenceNr = State.currentSeqNr;
				Cipher = State.currentCipher;
			}
			else if (Epoch == State.currentEpoch - 1)
			{
				SequenceNr = State.previousSeqNr;
				Cipher = State.previousCipher;
			}
			else
				throw new DtlsException("No write state for record epoch.");

			if (SequenceNr > 0xffffffffffff)
				throw new DtlsException("Record sequence number exhausted.");

			if (Epoch == State.currentEpoch)
				State.currentSeqNr++;
			else
				State.previousSeqNr++;

			ulong SeqNum = Epoch;
			SeqNum <<= 48;
			SeqNum |= SequenceNr;

			byte[] Plaintext = Fragment;
			int HeaderLength = 13;
			byte[] Header;
			byte[] Payload;
			int i;

			if (ConnectionId is null)
			{
				Header = new byte[HeaderLength];
				Header[0] = (byte)Type;
			}
			else
			{
				// §4, RFC 9146: The real content type is moved into the encrypted
				// DTLSInnerPlaintext structure (content + real_type + zeros). No padding is used.

				Plaintext = new byte[Fragment.Length + 1];
				Buffer.BlockCopy(Fragment, 0, Plaintext, 0, Fragment.Length);
				Plaintext[Fragment.Length] = (byte)Type;

				HeaderLength += ConnectionId.Length;
				Header = new byte[HeaderLength];
				Header[0] = (byte)ContentType.tls12_cid;
				Buffer.BlockCopy(ConnectionId, 0, Header, 11, ConnectionId.Length);
			}

			ushort Length = (ushort)Plaintext.Length;

			Header[1] = 254;
			Header[2] = 253;

			for (i = 7; i >= 0; i--)
			{
				Header[3 + i] = (byte)SeqNum;
				SeqNum >>= 8;
			}

			Header[HeaderLength - 2] = (byte)(Length >> 8);
			Header[HeaderLength - 1] = (byte)Length;

			if (Epoch > 0)
			{
				Payload = Cipher.Encrypt(Plaintext, Header, 0, State);
				Length = (ushort)Payload.Length;

				Header[HeaderLength - 2] = (byte)(Length >> 8);
				Header[HeaderLength - 1] = (byte)Length;
			}
			else
				Payload = Fragment;

			if (Payload.Length == 0 || Payload.Length > ushort.MaxValue)
				throw new ArgumentException("Fragment too large to be encoded.", nameof(Fragment));

			byte[] Record = new byte[Length + HeaderLength];

			Buffer.BlockCopy(Header, 0, Record, 0, HeaderLength);
			Buffer.BlockCopy(Payload, 0, Record, HeaderLength, Length);

			if (this.HasSniffers)
			{
				byte[] Readable = new byte[13 + Fragment.Length];

				Buffer.BlockCopy(Record, 0, Readable, 0, 11);
				Buffer.BlockCopy(Fragment, 0, Readable, 13, Fragment.Length);

				Readable[0] = (byte)Type;
				Readable[11] = (byte)(Fragment.Length >> 8);
				Readable[12] = (byte)Fragment.Length;

				this.SniffMsg(Readable, 0, false, ConnectionId);
			}

			if (More && State.buffer is null)
				State.buffer = new MemoryStream();

			State.buffer?.Write(Record, 0, Record.Length);

			if (!More)
			{
				if (!(State.buffer is null))
				{
					Record = State.buffer.ToArray();
					State.buffer = null;
				}

				long FlightNr = State.flightNr;
				this.TransmitBinary(true, Record);

				if (this.probabilityPacketLoss == 0 || !this.PacketLost())
					await this.comLayer.SendPacket(true, Record, State.remoteEndpoint);
				else if (this.HasSniffers)
					this.Warning(DateTime.Now.ToString("T") + " Transmitted packet lost.");

				if (!(Rec is null))
				{
					this.timeouts.Add(DateTime.Now.AddSeconds(State.timeoutSeconds + this.NextDouble()),
						this.CheckResend, new object[] { State, FlightNr });
				}
			}
		}

		private async Task CheckResend(object P)
		{
			object[] A = (object[])P;
			EndpointState State = (EndpointState)A[0];
			long FlightNr = (long)A[1];
			LinkedList<ResendableRecord> Resend;

			if (FlightNr != State.flightNr)
				return;
			else if (State.timeoutSeconds >= 8)
			{
				if (this.HasSniffers)
					this.Error(DateTime.Now.ToString("T") + " Timeout. No response.");

				await this.HandshakeFailure(State, "Timeout. No response.", AlertDescription.handshake_failure);
				return;
			}

			lock (State.lastFlight)
			{
				Resend = new LinkedList<ResendableRecord>();

				foreach (ResendableRecord Rec in State.lastFlight)
					Resend.AddLast(Rec);

				State.lastFlight.Clear();
			}

			State.timeoutSeconds <<= 1;

			if (this.HasSniffers)
				this.Warning(DateTime.Now.ToString("T") + " Resending last flight.");

			foreach (ResendableRecord Rec in Resend)
				await this.SendRecord(Rec.Type, Rec.Fragment, Rec.More, true, State, Rec.Epoch);
		}

		/// <summary>
		/// Sends a handshake message.
		/// </summary>
		/// <param name="Type">Type of handshake message.</param>
		/// <param name="Payload">Payload.</param>
		/// <param name="More">If more records is to be included in the same datagram.</param>
		/// <param name="Resendable">If flight of records is resendable.</param>
		/// <param name="State">Endpoint state.</param>
		internal Task SendHandshake(HandshakeType Type, byte[] Payload, bool More, bool Resendable, EndpointState State)
		{
			// TODO: Fragmentation of handshake message.

			byte[] Fragment = new byte[12 + Payload.Length];
			int Len = Payload.Length;

			if (Len > 0xffffff)
				throw new ArgumentException("Payload too big.", nameof(Payload));

			Fragment[0] = (byte)Type;

			Fragment[3] = (byte)Len;
			Len >>= 8;
			Fragment[2] = (byte)Len;
			Len >>= 8;
			Fragment[1] = (byte)Len;

			ushort MessageSeq = State.message_seq++;

			Fragment[4] = (byte)(MessageSeq >> 8);
			Fragment[5] = (byte)MessageSeq;

			Fragment[6] = 0;    // Fragment offset.
			Fragment[7] = 0;
			Fragment[8] = 0;

			Fragment[9] = Fragment[1];  // Fragment length.
			Fragment[10] = Fragment[2];
			Fragment[11] = Fragment[3];

			Buffer.BlockCopy(Payload, 0, Fragment, 12, Payload.Length);

			this.AddHandshakeMessageToHash(Type, Fragment, 0, Fragment.Length, State, true);

			return this.SendRecord(ContentType.handshake, Fragment, More, Resendable, State);
		}

		/// <summary>
		/// HelloRequest is a simple notification that the client should begin
		/// the negotiation process anew.
		/// </summary>
		/// <param name="RemoteEndpoint">Remote endpoint.</param>
		/// <exception cref="DtlsException">If DTLS endpoint in client mode.</exception>
		public Task SendHelloRequest(object RemoteEndpoint)
		{
			if (this.mode == DtlsMode.Client)
				throw new DtlsException("DTLS endpoints in client mode cannot request a party to start handshaking.");

			return this.SendHandshake(HandshakeType.hello_request, Array.Empty<byte>(), 
				false, true, this.GetState(RemoteEndpoint, false));
		}

		/// <summary>
		/// Starts connecting to the remote endpoint.
		/// </summary>
		/// <param name="RemoteEndpoint">Remote endpoint.</param>
		public Task StartHandshake(object RemoteEndpoint)
		{
			return this.StartHandshake(RemoteEndpoint, null);
		}

		/// <summary>
		/// Starts connecting to the remote endpoint.
		/// </summary>
		/// <param name="RemoteEndpoint">Remote endpoint.</param>
		/// <param name="Credentials">Credentials.</param>
		public Task StartHandshake(object RemoteEndpoint, IDtlsCredentials Credentials)
		{
			if (this.mode == DtlsMode.Server)
				throw new DtlsException("DTLS server endpoints cannot start handshakes.");

			EndpointState State = this.GetState(RemoteEndpoint, true);
			State.pendingHandshake = null;
			State.credentials = Credentials;
			lock (this.rnd)
			{
				this.rnd.GetBytes(State.clientRandom);
			}
			this.SetUnixTime(State.clientRandom, 0);

			// §3, RFC 9146: Connection ID the client wishes to receive. Is retained if the
			// ClientHello needs to be resent in response to a HelloVerifyRequest.

			State.pendingReadConnectionId = this.connectionIdLength.HasValue ? this.GetLocalConnectionId(State) : null;
			State.pendingWriteConnectionId = null;

			return this.SendClientHello(State);
		}

		internal EndpointState GetState(object RemoteEndpoint, bool IsClient)
		{
			if (!this.states.TryGetValue(RemoteEndpoint, out EndpointState Result))
			{
				Result = new EndpointState(this, RemoteEndpoint)
				{
					isClient = IsClient
				};

				lock (this.rnd)
				{
					if (!IsClient)
						this.rnd.GetBytes(Result.serverRandom);

					this.rnd.GetBytes(Result.cookieRandom);
				}

				this.states.Add(RemoteEndpoint, Result);
			}

			return Result;
		}

		internal bool TryGetState(object RemoteEndpoint, out EndpointState State)
		{
			State = null;
			return this.states?.TryGetValue(RemoteEndpoint, out State) ?? false;
		}

		/// <summary>
		/// Gets the Connection ID (RFC 9146) the local endpoint wishes to receive in records
		/// sent by the remote endpoint. A new Connection ID is generated and registered, if
		/// necessary.
		/// </summary>
		/// <param name="State">Endpoint state.</param>
		/// <returns>Connection ID. Can be empty.</returns>
		/// <exception cref="DtlsException">If a unique Connection ID could not be generated.</exception>
		private byte[] GetLocalConnectionId(EndpointState State)
		{
			int Length = this.connectionIdLength ?? 0;
			byte[] Result = State.localConnectionId;

			if (Length == 0)
				return Array.Empty<byte>();

			if (!(Result is null) && Result.Length == Length)
				return Result;

			Result = new byte[Length];

			lock (this.statesByConnectionId)
			{
				string Key;
				int NrAttempts = 0;

				do
				{
					if (++NrAttempts > 1000)
						throw new DtlsException("Unable to generate a unique Connection ID.");

					lock (this.rnd)
					{
						this.rnd.GetBytes(Result);
					}

					Key = Hashes.BinaryToString(Result);
				}
				while (!this.IsConnectionIdAvailableLocked(Key));

				this.UnregisterConnectionIdLocked(State);

				this.statesByConnectionId[Key] = State;

				if (this.nrConnectionIdsByLength.TryGetValue(Length, out int Count))
					this.nrConnectionIdsByLength[Length] = Count + 1;
				else
					this.nrConnectionIdsByLength[Length] = 1;

				State.localConnectionId = Result;
			}

			return Result;
		}

		/// <summary>
		/// Checks if a new Connection ID can be registered. Connection IDs are not only unique.
		/// They also need to be self-delineating, if Connection IDs of different lengths are in
		/// use (§4, RFC 9146). This is ensured by never registering a Connection ID that is the
		/// prefix of another, which makes the lookup of incoming records unambiguous.
		/// </summary>
		/// <param name="Key">Hexadecimal representation of new Connection ID.</param>
		/// <returns>If the Connection ID can be registered.</returns>
		private bool IsConnectionIdAvailableLocked(string Key)
		{
			foreach (int Length in this.nrConnectionIdsByLength.Keys)
			{
				int HexLength = Length << 1;

				if (HexLength <= Key.Length)
				{
					if (this.statesByConnectionId.ContainsKey(Key.Substring(0, HexLength)))
						return false;
				}
				else
				{
					foreach (string Registered in this.statesByConnectionId.Keys)
					{
						if (Registered.Length == HexLength && Registered.StartsWith(Key, StringComparison.Ordinal))
							return false;
					}
				}
			}

			return true;
		}

		/// <summary>
		/// Unregisters any Connection ID generated for an endpoint state.
		/// </summary>
		/// <param name="State">Endpoint state.</param>
		private void UnregisterConnectionId(EndpointState State)
		{
			if (State.localConnectionId is null)
				return;

			lock (this.statesByConnectionId)
			{
				this.UnregisterConnectionIdLocked(State);
			}
		}

		private void UnregisterConnectionIdLocked(EndpointState State)
		{
			byte[] ConnectionId = State.localConnectionId;
			if (ConnectionId is null)
				return;

			string Key = Hashes.BinaryToString(ConnectionId);

			if (this.statesByConnectionId.TryGetValue(Key, out EndpointState Registered) &&
				Registered == State)
			{
				this.statesByConnectionId.Remove(Key);

				int Length = ConnectionId.Length;

				if (this.nrConnectionIdsByLength.TryGetValue(Length, out int Count))
				{
					if (Count <= 1)
						this.nrConnectionIdsByLength.Remove(Length);
					else
						this.nrConnectionIdsByLength[Length] = Count - 1;
				}
			}

			State.localConnectionId = null;
		}

		/// <summary>
		/// Finds the endpoint state of a record carrying a Connection ID (RFC 9146).
		/// </summary>
		/// <param name="Data">Datagram.</param>
		/// <param name="Offset">Offset of Connection ID in datagram.</param>
		/// <param name="End">End of datagram.</param>
		/// <param name="ConnectionId">Connection ID found in the record, if any.</param>
		/// <returns>Endpoint state, if found, null otherwise.</returns>
		private EndpointState GetStateByConnectionId(byte[] Data, int Offset, int End,
			out byte[] ConnectionId)
		{
			EndpointState Result = null;

			ConnectionId = null;

			lock (this.statesByConnectionId)
			{
				// Connection IDs generated by the endpoint normally have the same length. They
				// may differ, if the length has been changed during the life-time of the endpoint.
				// As registered Connection IDs are prefix-free, at most one can match.

				foreach (int Length in this.nrConnectionIdsByLength.Keys)
				{
					if (Offset + Length + 2 > End)  // Connection ID + length field.
						continue;

					byte[] Candidate = new byte[Length];
					Buffer.BlockCopy(Data, Offset, Candidate, 0, Length);

					if (this.statesByConnectionId.TryGetValue(Hashes.BinaryToString(Candidate), out Result))
					{
						ConnectionId = Candidate;
						break;
					}
				}
			}

			if (!(Result is null))
				this.states?.Ping(Result.remoteEndpoint);	// Prevents removal of active sessions.

			return Result;
		}

		/// <summary>
		/// Encodes the extensions of a hello message containing a "connection_id" extension,
		/// as defined in §3 of RFC 9146.
		/// </summary>
		/// <param name="ConnectionId">Connection ID the sender wishes to receive.</param>
		/// <returns>Encoded extensions, including the length prefix.</returns>
		internal static byte[] EncodeConnectionIdExtension(byte[] ConnectionId)
		{
			// struct {
			//     opaque cid<0..2^8-1>;
			// } ConnectionId;

			int Len = ConnectionId.Length;
			int ExtensionsLen = 5 + Len;
			int ExtensionLen = 1 + Len;
			byte[] Result = new byte[2 + ExtensionsLen];

			Result[0] = (byte)(ExtensionsLen >> 8);
			Result[1] = (byte)ExtensionsLen;
			Result[2] = (byte)((int)ExtensionType.connection_id >> 8);
			Result[3] = (byte)ExtensionType.connection_id;
			Result[4] = (byte)(ExtensionLen >> 8);
			Result[5] = (byte)ExtensionLen;
			Result[6] = (byte)Len;

			Buffer.BlockCopy(ConnectionId, 0, Result, 7, Len);

			return Result;
		}

		/// <summary>
		/// Parses the extensions of a hello message (§7.4.1.4, RFC 5246).
		/// </summary>
		/// <param name="Message">Hello message, including the handshake header.</param>
		/// <param name="Pos">Position of the extensions in the message.</param>
		/// <returns>Extension data, by extension type, or null if the extensions are malformed.</returns>
		internal static Dictionary<ushort, byte[]> ParseExtensions(byte[] Message, int Pos)
		{
			Dictionary<ushort, byte[]> Result = new Dictionary<ushort, byte[]>();
			int End = Message.Length;

			if (Pos == End)
				return Result;  // No extensions present.

			if (Pos + 2 > End || Pos + 2 + GetUInt16(Message, Pos) != End)
				return null;

			Pos += 2;

			while (Pos < End)
			{
				if (Pos + 4 > End)
					return null;

				ushort Type = GetUInt16(Message, Pos);
				int Len = GetUInt16(Message, Pos + 2);
				Pos += 4;

				if (Pos + Len > End || Result.ContainsKey(Type))
					return null;    // Truncated extension, or same extension present more than once.

				byte[] Data = new byte[Len];
				Buffer.BlockCopy(Message, Pos, Data, 0, Len);
				Pos += Len;

				Result[Type] = Data;
			}

			return Result;
		}

		/// <summary>
		/// Parses the data of a "connection_id" extension (§3, RFC 9146).
		/// </summary>
		/// <param name="ExtensionData">Extension data.</param>
		/// <param name="ConnectionId">Connection ID, if valid.</param>
		/// <returns>If the extension data was valid.</returns>
		internal static bool TryParseConnectionId(byte[] ExtensionData, out byte[] ConnectionId)
		{
			if (ExtensionData.Length == 0 || ExtensionData[0] != ExtensionData.Length - 1)
			{
				ConnectionId = null;
				return false;
			}

			ConnectionId = new byte[ExtensionData.Length - 1];
			Buffer.BlockCopy(ExtensionData, 1, ConnectionId, 0, ConnectionId.Length);

			return true;
		}

		/// <summary>
		/// Processes the extensions of a ServerHello message, received in response to a
		/// ClientHello message offering Connection IDs (RFC 9146).
		/// </summary>
		/// <param name="Message">ServerHello message, including the handshake header.</param>
		/// <param name="Pos">Position of the extensions in the message.</param>
		/// <param name="State">Endpoint state.</param>
		private async Task ProcessServerHelloExtensions(byte[] Message, int Pos, EndpointState State)
		{
			Dictionary<ushort, byte[]> Extensions = ParseExtensions(Message, Pos);
			byte[] ConnectionId = null;

			if (Extensions is null)
			{
				await this.SendAlert(AlertLevel.fatal, AlertDescription.decode_error, State);
				await this.HandshakeFailure(State, "Invalid extensions.", AlertDescription.decode_error);
				return;
			}

			foreach (KeyValuePair<ushort, byte[]> Extension in Extensions)
			{
				if (Extension.Key != (ushort)ExtensionType.connection_id)
				{
					// §7.4.1.4, RFC 5246: Only extensions offered by the client may be returned.

					await this.SendAlert(AlertLevel.fatal, AlertDescription.unsupported_extension, State);
					await this.HandshakeFailure(State, "Unsupported extension.", AlertDescription.unsupported_extension);
					return;
				}

				if (!TryParseConnectionId(Extension.Value, out ConnectionId))
				{
					await this.SendAlert(AlertLevel.fatal, AlertDescription.decode_error, State);
					await this.HandshakeFailure(State, "Invalid Connection ID extension.", AlertDescription.decode_error);
					return;
				}
			}

			if (ConnectionId is null)
				State.pendingReadConnectionId = null;   // Server does not support Connection IDs.

			State.pendingWriteConnectionId = ConnectionId;
		}

		/// <summary>
		/// Sends the Client Hello message.
		/// </summary>
		/// <param name="State">Endpoint state.</param>
		private Task SendClientHello(EndpointState State)
		{
			LinkedList<ICipher> Ciphers = new LinkedList<ICipher>();
			ushort CipherLen = 0;

			foreach (ICipher Cipher in ciphers)
			{
				if (Cipher.CanBeUsed(State))
				{
					Ciphers.AddLast(Cipher);
					CipherLen += 2;
				}
			}

			byte[] Extensions = State.pendingReadConnectionId is null ? null :
				EncodeConnectionIdExtension(State.pendingReadConnectionId);
			byte[] ClientHello = new byte[39 + State.sessionId.Length + State.cookie.Length + CipherLen +
				(Extensions?.Length ?? 0)];
			int Pos;
			ushort i16;

			ClientHello[0] = 254;   // Protocol version.
			ClientHello[1] = 253;

			Buffer.BlockCopy(State.clientRandom, 0, ClientHello, 2, 32);

			Pos = 34;

			ClientHello[Pos++] = (byte)State.sessionId.Length;
			Buffer.BlockCopy(State.sessionId, 0, ClientHello, Pos, State.sessionId.Length);
			Pos += State.sessionId.Length;

			Buffer.BlockCopy(State.cookie, 0, ClientHello, Pos, State.cookie.Length);
			Pos += State.cookie.Length;

			ClientHello[Pos++] = (byte)(CipherLen >> 8);
			ClientHello[Pos++] = (byte)CipherLen;

			foreach (ICipher Cipher in Ciphers)
			{
				i16 = Cipher.IanaCipherSuite;
				ClientHello[Pos++] = (byte)(i16 >> 8);
				ClientHello[Pos++] = (byte)i16;
			}

			ClientHello[Pos++] = 1;     // Compression method length 1
			ClientHello[Pos++] = 0;     // null compression.

			if (!(Extensions is null))
				Buffer.BlockCopy(Extensions, 0, ClientHello, Pos, Extensions.Length);

			State.clientFinished = false;
			State.serverFinished = false;

			return this.SendHandshake(HandshakeType.client_hello, ClientHello, false, true, State);
		}

		private void SetUnixTime(byte[] Rec, int Pos)
		{
			int UnixTime = (int)((DateTime.UtcNow - UnixEpoch).TotalSeconds + 0.5);

			Rec[Pos + 3] = (byte)UnixTime;
			UnixTime >>= 8;
			Rec[Pos + 2] = (byte)UnixTime;
			UnixTime >>= 8;
			Rec[Pos + 1] = (byte)UnixTime;
			UnixTime >>= 8;
			Rec[Pos] = (byte)UnixTime;
		}

		/// <summary>
		/// Unix epoch
		/// </summary>
		public static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		/// <summary>
		/// Adds a handshake message to the hash computation.
		/// </summary>
		/// <param name="Type">Handshake type.</param>
		/// <param name="Msg">Binary Message</param>
		/// <param name="Offset">Start of handshake section.</param>
		/// <param name="Count">Number of bytes.</param>
		/// <param name="State">Endpoint state.</param>
		/// <param name="Sending">If handshake message was sent (true), or received (false).</param>
		private void AddHandshakeMessageToHash(HandshakeType Type, byte[] Msg, int Offset, int Count,
			EndpointState State, bool Sending)
		{
			byte[] HashMsg;

			if (Offset == 0 && Count == Msg.Length)
				HashMsg = Msg;
			else
			{
				HashMsg = new byte[Count];
				Buffer.BlockCopy(Msg, Offset, HashMsg, 0, Count);
			}

			switch (Type)
			{
				case HandshakeType.client_hello:
					State.handshake_client_hello = HashMsg;
					State.handshake_server_hello = null;
					State.handshake_server_certificate = null;
					State.handshake_server_key_exchange = null;
					State.handshake_certificate_request = null;
					State.handshake_server_hello_done = null;
					State.handshake_client_certificate = null;
					State.handshake_client_key_exchange = null;
					State.handshake_certificate_verify = null;
					State.handshake_client_finished = null;
					break;

				case HandshakeType.server_hello:
					State.handshake_server_hello = HashMsg;
					break;

				case HandshakeType.certificate:
					if (Sending)
					{
						if (State.isClient)
							State.handshake_client_certificate = HashMsg;
						else
							State.handshake_server_certificate = HashMsg;
					}
					else
					{
						if (State.isClient)
							State.handshake_server_certificate = HashMsg;
						else
							State.handshake_client_certificate = HashMsg;
					}
					break;

				case HandshakeType.server_key_exchange:
					State.handshake_server_key_exchange = HashMsg;
					break;

				case HandshakeType.certificate_request:
					State.handshake_certificate_request = HashMsg;
					break;

				case HandshakeType.server_hello_done:
					State.handshake_server_hello_done = HashMsg;
					break;

				case HandshakeType.client_key_exchange:
					State.handshake_client_key_exchange = HashMsg;
					break;

				case HandshakeType.certificate_verify:
					State.handshake_certificate_verify = HashMsg;
					break;

				case HandshakeType.finished:
					if (Sending)
					{
						if (State.isClient)
							State.handshake_client_finished = HashMsg;
						else
							State.serverFinishedMessage = HashMsg;
					}
					else
					{
						if (!State.isClient)
							State.handshake_client_finished = HashMsg;
					}
					break;
			}
		}

		/// <summary>
		/// Chooses the pending cipher as the current cipher, and increases the epoch by one.
		/// </summary>
		/// <param name="State">Endpoint state.</param>
		/// <param name="IsClient">If the endpoint is a client.</param>
		internal void ChangeCipherSpec(EndpointState State, bool IsClient)
		{
			State.previousCipher = State.currentCipher;
			State.previousLeftEdgeSeqNr = State.leftEdgeSeqNr;
			State.previousReceivedPacketsWindow = State.receivedPacketsWindow;
			State.previousSeqNr = State.currentSeqNr;

			State.currentEpoch++;
			State.currentSeqNr = 0;
			State.leftEdgeSeqNr = 0;
			State.receivedPacketsWindow = 0;

			State.currentCipher = State.pendingCipher;
			State.isClient = IsClient;

			// Connection IDs (RFC 9146) negotiated in the handshake apply to the new epoch.

			State.previousReadConnectionId = State.currentReadConnectionId;
			State.previousWriteConnectionId = State.currentWriteConnectionId;
			State.currentReadConnectionId = State.pendingReadConnectionId;
			State.currentWriteConnectionId = State.pendingWriteConnectionId;
		}

		/// <summary>
		/// Sends application data to a remote endpoint.
		/// </summary>
		/// <param name="ApplicationData">Application data to send.</param>
		/// <param name="RemoteEndpoint">Remote endpoint to send the data to.</param>
		/// <exception cref="DtlsException">Thrown, if there's no session established to the 
		/// remote endpoint.</exception>
		public Task SendApplicationData(byte[] ApplicationData, object RemoteEndpoint)
		{
			if (!this.states.TryGetValue(RemoteEndpoint, out EndpointState State) ||
				State.state != DtlsState.SessionEstablished)
			{
				throw new DtlsException("No DTLS session established with " +
					  RemoteEndpoint.ToString());
			}

			return this.SendRecord(ContentType.application_data, ApplicationData, false, false, State);
		}

		/// <summary>
		/// Closes a session to a remote endpoint.
		/// </summary>
		/// <param name="RemoteEndpoint">Remote endpoint.</param>
		public void CloseSession(object RemoteEndpoint)
		{
			this.states.Remove(RemoteEndpoint);
		}

	}
}
