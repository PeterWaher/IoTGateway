using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Events;
using Waher.Networking.HTTP.WebSockets;
using Waher.Runtime.Profiling;
using Waher.Runtime.Temporary;

namespace Waher.Networking.HTTP.HTTP2
{
	/// <summary>
	/// HTTP/2 stream
	/// </summary>
	public class Http2Stream : ICodecProgress
	{
		/// <summary>
		/// Default priority (urgency) of a stream, as defined in RFC 9218.
		/// </summary>
		internal const int DefaultRfc9218Priority = 3;

		private static readonly char[] invalidCharacters = new char[] { '\0', '\r', '\n' };	// RFC 9113, §8.2.1

		private readonly int streamId;
		private readonly HttpClientConnection connection;
		private readonly int headerInputWindowSize;
		private readonly int dataInputWindowSize0;
		private readonly object synchObj = new object();
		private HttpRequestHeader headers = null;
		private MemoryStream buildingHeaders = null;
		private HttpRequest request = null;			// Created when content is received.
		private TemporaryStream inputDataStream = null;
		private StreamState state = StreamState.Idle;
		private WebSocket webSocket = null;
		private ProfilerThread streamThread;
		private string protocol = null;
		private int rfc9218Priority = DefaultRfc9218Priority;
		private bool rfc9218Incremental = false;
		private bool upgradedToWebSocket = false;
		private bool requestReceived = false;       // If the request has been received, and passed on.
		private bool endedByClient = false;         // If the client has ended its part of the stream.
		private bool endedByServer = false;         // If the server has ended its part of the stream.
		private bool isReset = false;               // If the client, or the server, has reset the stream.
		private int headerBytesReceived = 0;
		private long dataBytesReceived = 0;
		private long dataBytesTransmitted = 0;
		private long? contentLength = null;
		private int dataInputWindowSize;
		private bool regularHeaderFieldsReported = false;

		/// <summary>
		/// HTTP/2 stream, for testing purposes.
		/// </summary>
		/// <param name="StreamId">Stream ID</param>
		/// <param name="LocalSettings">Local Settings.</param>
		internal Http2Stream(int StreamId, ConnectionSettings LocalSettings)
		{
			this.streamId = StreamId;
			this.connection = null;
			this.streamThread = null;
			this.headerInputWindowSize = LocalSettings.MaxHeaderListSize;
			this.dataInputWindowSize0 = LocalSettings.InitialStreamWindowSize;
			this.dataInputWindowSize = this.dataInputWindowSize0;
		}

		/// <summary>
		/// HTTP/2 stream
		/// </summary>
		/// <param name="StreamId">Stream ID</param>
		/// <param name="Connection">Connection</param>
		/// <param name="StreamThread">Profiler Thread for stream, if available.</param>
		internal Http2Stream(int StreamId, HttpClientConnection Connection, ProfilerThread StreamThread)
		{
			this.streamId = StreamId;
			this.connection = Connection;
			this.streamThread = StreamThread;
			this.headerInputWindowSize = Connection.LocalSettings.MaxHeaderListSize;
			this.dataInputWindowSize0 = this.connection.LocalSettings.InitialStreamWindowSize;
			this.dataInputWindowSize = this.dataInputWindowSize0;

			this.streamThread?.NewState(this.state.ToString());
		}

		/// <summary>
		/// Stream ID
		/// </summary>
		public int StreamId => this.streamId;

		/// <summary>
		/// If headers are being built using multiple frames.
		/// </summary>
		public bool IsBuildingHeaders => !(this.buildingHeaders is null);

		/// <summary>
		/// Headers being built.
		/// </summary>
		public HttpRequestHeader Headers => this.headers;

		/// <summary>
		/// Header input window size.
		/// </summary>
		public int HeaderInputWindowSize => this.headerInputWindowSize;

		/// <summary>
		/// Header bytes received
		/// </summary>
		public int HeadersBytesReceived => this.headerBytesReceived;

		/// <summary>
		/// Data bytes received
		/// </summary>
		public long DataBytesReceived => this.dataBytesReceived;

		/// <summary>
		/// Data bytes transmitted
		/// </summary>
		public long DataBytesTransmitted => this.dataBytesTransmitted;

		/// <summary>
		/// Data Input window size, i.e. the number of bytes the client is currently permitted to send on the stream.
		/// </summary>
		public int DataInputWindowSize => this.dataInputWindowSize;

		/// <summary>
		/// Input data stream, if defined. It belongs to the request, once the request has been received. Large content is not stored, if the
		/// request will be refused.
		/// </summary>
		public TemporaryStream InputDataStream => this.inputDataStream;

		/// <summary>
		/// HTTP/2 connection.
		/// </summary>
		internal HttpClientConnection Connection => this.connection;

		/// <summary>
		/// Profiler thread for stream, if available.
		/// </summary>
		internal ProfilerThread StreamThread => this.streamThread;

		/// <summary>
		/// If the stream has been upgraded to a web-socket.
		/// </summary>
		public bool UpgradedToWebSocket => this.upgradedToWebSocket;

		/// <summary>
		/// Value of protocol pseudo-header.
		/// </summary>
		public string Protocol => this.protocol;

		/// <summary>
		/// Priority, as defined in RFC 9218
		/// </summary>
		public int Rfc9218Priority
		{
			get => this.rfc9218Priority;
			internal set => this.rfc9218Priority = value;
		}

		/// <summary>
		/// Incremental, as defined in RFC 9218
		/// </summary>
		public bool Rfc9218Incremental
		{
			get => this.rfc9218Incremental;
			internal set => this.rfc9218Incremental = value;
		}

		/// <summary>
		/// Stream state.
		/// </summary>
		public StreamState State
		{
			get => this.state;
			internal set
			{
				ProfilerThread StreamThread;

				lock (this.synchObj)
				{
					if (this.state == value || this.state == StreamState.Closed)
						return;

					this.state = value;
					StreamThread = this.streamThread;

					if (value == StreamState.Closed)
						this.streamThread = null;
				}

				StreamThread?.NewState(value.ToString());

				if (value == StreamState.Closed)
				{
					StreamThread?.Stop();
					this.DisposeInputData();
				}
			}
		}

		/// <summary>
		/// If the client has ended its part of the stream.
		/// </summary>
		internal bool EndedByClient => this.endedByClient;

		/// <summary>
		/// If the server has ended its part of the stream.
		/// </summary>
		internal bool EndedByServer => this.endedByServer;

		/// <summary>
		/// If the client, or the server, has reset the stream.
		/// </summary>
		internal bool IsReset => this.isReset;

		/// <summary>
		/// If a CONNECT request has been received on the stream. Only DATA frames, and frames managing the stream, can be received after it.
		/// </summary>
		internal bool ConnectReceived => this.requestReceived && this.headers?.Method == "CONNECT";

		/// <summary>
		/// Builds headers from multiple frames.
		/// </summary>
		/// <param name="Buffer">Buffer containing header payload.</param>
		/// <param name="Position">Position into buffer where header payload starts.</param>
		/// <param name="Count">Number of header bytes.</param>
		/// <returns>If successful adding headers to the stream.</returns>
		public bool BuildHeaders(byte[] Buffer, int Position, int Count)
		{
			this.headerBytesReceived += Count;
			if (this.headerBytesReceived < 0 || this.headerBytesReceived > this.headerInputWindowSize)
			{
				this.State = StreamState.Closed;
				return false;
			}
			else
			{
				if (this.buildingHeaders is null)
					this.buildingHeaders = new MemoryStream();

				this.buildingHeaders.Write(Buffer, Position, Count);
				return true;
			}
		}

		/// <summary>
		/// Finish building headers.
		/// </summary>
		/// <returns>Concatenation of headers fragments.</returns>
		public byte[] FinishBuildingHeaders()
		{
			byte[] Payload = this.buildingHeaders.ToArray();
			this.buildingHeaders.Dispose();
			this.buildingHeaders = null;
			return Payload;
		}

		/// <summary>
		/// Adds a parsed header.
		/// </summary>
		/// <param name="Name">Name</param>
		/// <param name="Value">Value</param>
		/// <returns>Error message, if invalid.</returns>
		public string AddParsedHeader(string Name, string Value)
		{
			if (this.headers is null)
				this.headers = new HttpRequestHeader(2.0);

			if (string.IsNullOrEmpty(Name))
				return "Empty header.";

			bool IsPseudoHeader = Name[0] == ':';
			if (IsPseudoHeader)
			{
				if (this.regularHeaderFieldsReported)
					return "Pseudo-header fields cannot appear after regular header fields";
			}
			else
				this.regularHeaderFieldsReported = true;

			if (Name.ToLower() != Name)
				return "Header not in lower-case";

			if (Name.IndexOfAny(invalidCharacters) >= 0 || (Value?.IndexOfAny(invalidCharacters) ?? -1) >= 0)
				return "Line breaks and null characters are not permitted in headers.";

			switch (Name)
			{
				case ":method":
					if (!string.IsNullOrEmpty(this.headers.Method))
						return "Method defined multiple times.";

					this.headers.Method = Value;
					break;

				case ":authority":
					this.headers.AddField("host", Value, true);
					break;

				case ":path":
					if (string.IsNullOrEmpty(Value))
						return "Empty path.";

					if (!string.IsNullOrEmpty(this.headers.ResourcePart))
						return "Path defined multiple times.";

					this.headers.SetResource(Value, this.connection.Server.VanityResources);
					break;

				case ":scheme":
					if (!string.IsNullOrEmpty(this.headers.UriScheme))
						return "Scheme defined multiple times.";

					if (!IsValidScheme(Value))
						return "Invalid scheme.";

					this.headers.UriScheme = Value;
					break;

				case ":protocol":
					if (!string.IsNullOrEmpty(this.protocol))
						return "Protocol defined multiple times.";

					this.protocol = Value;
					break;

				case ":status":
					return "Status is a response header field.";

				case "priority":
					this.headers.AddField(Name, Value, true);

					foreach (KeyValuePair<string, string> P in CommonTypes.ParseFieldValues(Value))
					{
						switch (P.Key)
						{
							case "u":
								if (int.TryParse(P.Value, out int i) && i >= 0 && i <= 7)
									this.rfc9218Priority = i;
								break;

							case "i":
								this.rfc9218Incremental = true;
								break;
						}
					}
					break;

				case "connection":
				case "proxy-connection":
				case "keep-alive":
				case "transfer-encoding":
				case "upgrade":
					return "Connection-specific header fields prohibited.";

				case "te":
					if (Value != "trailers")
						return "Invalid TE header field value: " + Value;

					this.headers.AddField(Name, Value, true);
					return null;

				default:
					if (IsPseudoHeader)
						return "Unknown pseudo-header: " + Name;

					this.headers.AddField(Name, Value, true);
					break;
			}

			return null;
		}

		/// <summary>
		/// Checks if a URI scheme is valid, as defined in RFC 3986, §3.1. The scheme becomes part of the URL of
		/// the request.
		/// </summary>
		/// <param name="Scheme">URI scheme.</param>
		/// <returns>If the scheme is valid.</returns>
		private static bool IsValidScheme(string Scheme)
		{
			if (string.IsNullOrEmpty(Scheme))
				return false;

			foreach (char ch in Scheme)
			{
				if (!(ch >= 'a' && ch <= 'z') &&
					!(ch >= 'A' && ch <= 'Z') &&
					!(ch >= '0' && ch <= '9') &&
					ch != '+' &&
					ch != '-' &&
					ch != '.')
				{
					return false;
				}
			}

			return true;
		}

		/// <summary>
		/// Reports data payload received on stream.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Buffer">Buffer containing data payload.</param>
		/// <param name="Position">Position into buffer where data payload starts.</param>
		/// <param name="Count">Number of data bytes.</param>
		/// <returns>If data was received ok (true), or if data was more than allowed and therefore
		/// rejected (false).</returns>
		public Task<bool> DataReceived(bool ConstantBuffer, byte[] Buffer, int Position, int Count)
		{
			return this.DataReceived(ConstantBuffer, Buffer, Position, Count, 0);
		}

		/// <summary>
		/// Reports data payload received on stream.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Buffer">Buffer containing data payload.</param>
		/// <param name="Position">Position into buffer where data payload starts.</param>
		/// <param name="Count">Number of data bytes.</param>
		/// <param name="Padding">Number of bytes in the frame used for padding. They also count as sent by the client
		/// (RFC 9113, §6.9.1).</param>
		/// <returns>If data was received ok (true), or if data was more than allowed and therefore
		/// rejected (false).</returns>
		internal async Task<bool> DataReceived(bool ConstantBuffer, byte[] Buffer, int Position, int Count, int Padding)
		{
			int NrProcessed = Padding;
			bool TooMuch;

			lock (this.synchObj)
			{
				TooMuch = Count + Padding > this.dataInputWindowSize;

				if (!TooMuch)
				{
					this.dataInputWindowSize -= Count + Padding;
					this.dataBytesReceived += Count;
				}
			}

			if (TooMuch)
			{
				this.State = StreamState.Closed;
				return false;
			}

			if (Count > 0)
			{
				if (!this.upgradedToWebSocket)
				{
					await this.StoreData(Buffer, Position, Count);
					NrProcessed += Count;
				}
				else if (!this.webSocket.StreamDataReceived(ConstantBuffer, Buffer, Position, Count))
					NrProcessed += Count;		// Ignored
			}

			// The client can replace what has been processed. A web-socket processes its data later, see ReturnInputWindow.

			if (NrProcessed > 0 && !this.endedByClient)
				this.connection?.FlowControl?.AddPendingIncrement(this, NrProcessed);

			return true;
		}

		private async Task StoreData(byte[] Buffer, int Position, int Count)
		{
			TemporaryStream Data;

			lock (this.synchObj)
			{
				if (this.requestReceived || this.state == StreamState.Closed)
					return;     // A client cannot send data to a web-socket until it has been accepted (RFC 6455, §4.1).

				if (this.inputDataStream is null)
				{
					if (this.connection is null)
						this.inputDataStream = new TemporaryStream();	// Testing
					else
					{
						this.request = this.connection.CreateRequest(this.headers, this);
						this.inputDataStream = this.request.GetContentStream();
					}
				}

				Data = this.inputDataStream;
			}

			await Data.WriteAsync(Buffer, Position, Count);		// If the stream is closed meanwhile, the data is removed when it has been written.
		}

		/// <summary>
		/// Removes received data, when the stream is closed before the request has been received. Large content is stored in a temporary file.
		/// </summary>
		private void DisposeInputData()
		{
			TemporaryStream Data;

			lock (this.synchObj)
			{
				if (this.requestReceived)
					return;     // Belongs to the request.

				Data = this.inputDataStream;
				this.inputDataStream = null;
			}

			try
			{
				Data?.Dispose();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Called when the request has been received, and is passed on. If the stream is closed after this, the request can still be processed.
		/// </summary>
		/// <returns>Request, with its content, or null, if no content has been received.</returns>
		internal HttpRequest RequestReceived()
		{
			lock (this.synchObj)
			{
				this.requestReceived = true;
				return this.request;
			}
		}

		/// <summary>
		/// Content-Length in <see cref="Headers"/>, if any.
		/// </summary>
		public long? ContentLength
		{
			get
			{
				if (!this.contentLength.HasValue &&
					!(this.headers?.ContentLength is null) &&
					long.TryParse(this.headers.ContentLength.Value, out long Length))
				{
					this.contentLength = Length;
				}

				return this.contentLength;
			}
		}

		/// <summary>
		/// Sets the input window size increment for stream, modified using the
		/// WINDOW_UPDATE frame.
		/// </summary>
		public bool SetInputWindowSizeIncrement(uint Increment)
		{
			lock (this.synchObj)
			{
				long Size = this.dataInputWindowSize + Increment;

				if (Size < 0 || Size > int.MaxValue)
					return false;

				this.dataInputWindowSize = (int)Size;
			}

			return true;
		}

		/// <summary>
		/// Number of bytes a web-socket can process, before the client should be permitted to replace them. If too many, the client has to wait.
		/// </summary>
		internal int InputWindowThreshold => Math.Max(this.dataInputWindowSize0 >> 1, 1);

		/// <summary>
		/// Permits the client to send more data on the stream, when data received by a web-socket has been processed.
		/// </summary>
		/// <param name="NrBytes">Number of bytes processed.</param>
		internal async Task ReturnInputWindow(int NrBytes)
		{
			if (NrBytes <= 0 || this.endedByClient || this.isReset || this.state == StreamState.Closed)
				return;

			if (!this.SetInputWindowSizeIncrement((uint)NrBytes))
				return;

			try
			{
				await this.connection.SendHttp2Frame(FrameType.WindowUpdate, 0, true, this.streamId, this,
					(byte)(NrBytes >> 24),
					(byte)(NrBytes >> 16),
					(byte)(NrBytes >> 8),
					(byte)NrBytes);
			}
			catch (Exception)
			{
				// Connection closed.
			}
		}

		/// <summary>
		/// Writes HEADERS to the remote party.
		/// </summary>
		/// <param name="Headers">Binary headers</param>
		/// <param name="ExpectData">If data is expected.</param>
		/// <returns>If headers was written.</returns>
		public async Task<bool> WriteHeaders(byte[] Headers, bool ExpectData)
		{
			if (this.state == StreamState.Idle)
				this.State = StreamState.Open;

			if (!ExpectData)
				this.connection.LastFrame(this);

			int MaxFrameSize = this.connection.RemoteSettings.MaxFrameSize;
			byte Flags = (byte)(ExpectData ? 0 : 1);    // END_STREAM
			int Len = Headers.Length;

			if (Len <= MaxFrameSize)
			{
				Flags |= 4; // END_HEADERS

				return await this.connection.SendHttp2Frame(FrameType.Headers, Flags, false, this.streamId, this, Headers);
			}
			else
			{
				FrameType Type = FrameType.Headers;
				int Pos = 0;
				int Diff;

				while ((Diff = Len - Pos) > 0)
				{
					if (Diff > MaxFrameSize)
						Diff = MaxFrameSize;
					else
						Flags = 4; // END_HEADERS

					if (!await this.connection.SendHttp2Frame(Type, Flags, false, this.streamId, this, Headers, Pos, Diff, null))
						return false;

					Pos += Diff;
					Type = FrameType.Continuation;
					Flags = 0;
				}

				return true;
			}
		}

		/// <summary>
		/// Tries to write DATA to the remote party. Flow control might restrict the number
		/// of bytes written.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary data</param>
		/// <param name="Offset">Offset into buffer where data begins.</param>
		/// <param name="Count">Number of bytes to write.</param>
		/// <param name="Last">If it is the last data to be written for this stream.</param>
		/// <param name="DataEncoding">Optional encoding, if data is text.</param>
		/// <returns>Number of bytes written. If negative, request failed.</returns>
		public async Task<int> TryWriteData(bool ConstantBuffer, byte[] Data, int Offset, int Count, bool Last,
			Encoding DataEncoding)
		{
			int NrBytes = await this.connection.TryWriteData(this, ConstantBuffer, Data, Offset, Count, Last, DataEncoding);
			if (NrBytes < 0)
				return -1;

			this.dataBytesTransmitted += NrBytes;

			if (Last && NrBytes == Count)
			{
				if (this.webSocket is null)
					this.State = StreamState.Closed;
				else
					this.ServerEnded();
			}

			return NrBytes;
		}

		/// <summary>
		/// Tries to write all DATA to the remote party. Flow control might require multiple
		/// frames to be sent to send all data.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary data</param>
		/// <param name="Offset">Offset into buffer where data begins.</param>
		/// <param name="Count">Number of bytes to write.</param>
		/// <param name="Last">If it is the last data to be written for this stream.</param>
		/// <param name="DataEncoding">Optional encoding, if data is text.</param>
		/// <returns>If successful in sending all data.</returns>
		public async Task<bool> TryWriteAllData(bool ConstantBuffer, byte[] Data, int Offset, int Count, bool Last,
			Encoding DataEncoding)
		{
			int NrWritten;

			while (Count > 0)
			{
				NrWritten = await this.TryWriteData(ConstantBuffer, Data, Offset, Count, Last, DataEncoding);
				if (NrWritten < 0)
					return false;

				Offset += NrWritten;
				Count -= NrWritten;
			}

			return true;
		}

		/// <summary>
		/// Upgrades the stream to a web-socket.
		/// </summary>
		/// <param name="WebSocket">Web-socket</param>
		internal Task Upgrade(WebSocket WebSocket)
		{
			bool Connected = this.connection.AddWebSocket(WebSocket);
			bool Ended;

			lock (this.synchObj)
			{
				this.webSocket = WebSocket;
				this.upgradedToWebSocket = true;

				Ended = this.endedByClient;

				if (this.isReset || this.state == StreamState.Closed)
					Connected = false;
			}

			// The client might have disconnected while the request was being processed.

			if (!Connected)
				return WebSocket.ReceptionEnded(true);
			else if (Ended)
				return WebSocket.ReceptionEnded(false);
			else
				return Task.CompletedTask;
		}

		/// <summary>
		/// Called when the client has ended its part of the stream.
		/// </summary>
		internal void ClientEnded()
		{
			WebSocket Socket;
			StreamState NewState;

			lock (this.synchObj)
			{
				this.endedByClient = true;
				Socket = this.webSocket;
				NewState = this.endedByServer ? StreamState.Closed : StreamState.HalfClosedRemote;
			}

			this.State = NewState;

			if (!(Socket is null))
				Task.Run(() => Socket.ReceptionEnded(false));
		}

		/// <summary>
		/// Called when the client has reset the stream.
		/// </summary>
		internal void ClientReset()
		{
			WebSocket Socket;

			lock (this.synchObj)
			{
				this.isReset = true;
				Socket = this.webSocket;
			}

			this.State = StreamState.Closed;

			if (!(Socket is null))
				Task.Run(() => Socket.ReceptionEnded(true));
		}

		/// <summary>
		/// Called when the server has ended its part of the stream of a web-socket.
		/// </summary>
		private void ServerEnded()
		{
			StreamState NewState;

			lock (this.synchObj)
			{
				this.endedByServer = true;
				NewState = this.endedByClient ? StreamState.Closed : StreamState.HalfClosedLocal;
			}

			this.State = NewState;
		}

		/// <summary>
		/// Ends the server's part of the stream of a web-socket, or resets the stream.
		/// </summary>
		/// <param name="ErrorCode">Error code, if the stream is to be reset.</param>
		internal async void End(Http2Error? ErrorCode)	// Starts parallel task
		{
			try
			{
				if (ErrorCode.HasValue)
				{
					int i = (int)ErrorCode.Value;

					this.isReset = true;
					this.State = StreamState.Closed;

					await this.connection.SendHttp2Frame(FrameType.ResetStream, 0, false, this.streamId, this,
						(byte)(i >> 24),
						(byte)(i >> 16),
						(byte)(i >> 8),
						(byte)i);
				}
				else
				{
					this.ServerEnded();

					await this.connection.SendHttp2Frame(FrameType.Data, 1, false, this.streamId, this);	// END_STREAM
				}
			}
			catch (Exception)
			{
				// Connection closed.
			}
		}

		/// <summary>
		/// Called when the client has made an error on the stream.
		/// </summary>
		/// <param name="ErrorCode">Error code to return to the client.</param>
		/// <returns>If the stream has been upgraded to a web-socket. The web-socket returns the error to the client in that case, after the
		/// frame it is currently sending.</returns>
		internal bool Abort(Http2Error ErrorCode)
		{
			WebSocket Socket;

			lock (this.synchObj)
			{
				Socket = this.webSocket;

				if (Socket is null)
				{
					this.isReset = true;
					return false;
				}
			}

			Task.Run(() => Socket.Abort(ErrorCode));

			return true;
		}

		/// <summary>
		/// Reports an early hint of a resource the recipient may need to
		/// process, in order to be able to process the current content item
		/// being processed.
		/// 
		/// For more information:
		/// https://datatracker.ietf.org/doc/html/rfc8297
		/// https://datatracker.ietf.org/doc/html/rfc8288
		/// https://www.iana.org/assignments/link-relations/link-relations.xhtml
		/// https://developer.mozilla.org/en-US/docs/Web/HTML/Attributes/rel
		/// </summary>
		/// <param name="Resource">Referenced resource.</param>
		/// <param name="Relation">Resource relation to the current content item
		/// being processed.</param>
		/// <param name="AdditionalParameters">Additional parameters that might
		/// be of interest. Array may be null.</param>
		public Task EarlyHint(string Resource, string Relation,
			params KeyValuePair<string, string>[] AdditionalParameters)
		{
			if (Resource.Length > 256)
				return Task.CompletedTask;

			if (this.earlyHintsSent is null)
				this.earlyHintsSent = new Dictionary<string, EarlyHintRec>();

			if (this.earlyHintsSent.ContainsKey(Resource))
				return Task.CompletedTask;

			if (this.earlyHintsReported is null)
				this.earlyHintsReported = new Dictionary<string, EarlyHintRec>();

			this.earlyHintsReported[Resource] = new EarlyHintRec()
			{
				Relation = Relation,
				AdditionalParameters = AdditionalParameters
			};

			if (++this.nrHeaderHintsToSend >= 10)
				return this.SendReportedEarlyHints();
			else
				return Task.CompletedTask;
		}

		private Dictionary<string, EarlyHintRec> earlyHintsReported = null;
		private Dictionary<string, EarlyHintRec> earlyHintsSent = null;
		private int nrHeaderHintsToSend = 0;

		private class EarlyHintRec
		{
			public string Relation;
			public KeyValuePair<string, string>[] AdditionalParameters;
		}

		/// <summary>
		/// Called when the header has been processed.
		/// </summary>
		public Task HeaderProcessed()
		{
			return this.SendReportedEarlyHints();
		}

		/// <summary>
		/// Called when the body has been processed.
		/// </summary>
		public Task BodyProcessed()
		{
			return this.SendReportedEarlyHints();
		}

		/// <summary>
		/// Reports a dependency timestamp.
		/// </summary>
		/// <param name="Timestamp">Timestamp.</param>
		public void DependencyTimestamp(DateTime Timestamp)
		{
			// Do nothing.
		}

		private async Task SendReportedEarlyHints()
		{
			if (this.nrHeaderHintsToSend > 0)
			{
				this.nrHeaderHintsToSend = 0;

				HeaderWriter w = this.connection.HttpHeaderWriter;

				if (await w.TryLock(1000))
				{
					byte[] HeaderBin;
					StringBuilder sb;

					try
					{
						StringBuilder Value = null;

						sb = this.connection.HasSniffers ? new StringBuilder() : null;

						w.Reset(sb);
						w.WriteHeader(":status", "103", IndexMode.Indexed, true);

						foreach (KeyValuePair<string, EarlyHintRec> P in this.earlyHintsReported)
						{
							this.earlyHintsSent[P.Key] = P.Value;

							if (Value is null)
								Value = new StringBuilder();
							else
								Value.Clear();

							Value.Append('<');
							Value.Append(P.Key);
							Value.Append(">; rel=preload");

							foreach (KeyValuePair<string, string> P2 in P.Value.AdditionalParameters)
							{
								Value.Append("; ");
								Value.Append(P2.Key);
								Value.Append('=');
								Value.Append(P2.Value);
							}

							w.WriteHeader("link", Value.ToString(), IndexMode.NotIndexed, true);
						}

						HeaderBin = w.ToArray();

						this.earlyHintsReported.Clear();

						if (this.connection.Disposed)
							return;

						if (!await this.WriteHeaders(HeaderBin, true))
							return;
					}
					finally
					{
						w.Release();
					}

					this.connection.Server.DataTransmitted(HeaderBin.Length);

					if (!(sb is null))
						this.connection.TransmitText(sb.ToString());
				}
			}
		}
	}
}
