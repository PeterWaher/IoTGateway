using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
#if !WINDOWS_UWP
using System.Security.Cryptography.X509Certificates;
#endif
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Binary;
using Waher.Networking.HTTP.HeaderFields;
using Waher.Networking.HTTP.HTTP2;
using Waher.Networking.HTTP.TransferEncodings;
using Waher.Runtime.IO;
using Waher.Security;

namespace Waher.Networking.HTTP
{
	/// <summary>
	/// Represents an HTTP request.
	/// </summary>
	public class HttpRequest : IDisposable, IHostReference
	{
		private Dictionary<string, object> metaData = null;
		private readonly HttpRequestHeader header;
		private readonly HttpServer server;
		private readonly string remoteEndPoint;
		private readonly string localEndPoint;
		private readonly Http2Stream http2Stream;
		private string subPath = string.Empty;
		private Stream dataStream;
		private RequestContentStream content = null;			// Receives the content, if it is received after the request has been created.
		private IUser user = null;
		private SessionVariables session = null;
		private HttpResource resource = null;
		private HttpResponse response = null;
		private Guid? requestId = null;
		private ContentResponse decoded = null;
		internal HttpClientConnection clientConnection = null;
		internal TaskCompletionSource<bool> responded = null;	// HTTP/1.x: Completed when the request has been responded to, with true, if the connection is kept open.
		internal IdempotencyRecord idempotencyRecord = null;	// Where the response is saved, if the request has an Idempotency-Key.
		internal HttpResource loginResource = null;				// Resource for which the login has been checked.
		internal HttpException loginError = null;				// Why the client was not permitted to log in.
		internal bool contentReceived = false;					// If the content has been received, stored or not.
		internal bool tempSession = false;
		internal bool defaultEncrypted = false;

		/// <summary>
		/// Represents an HTTP request.
		/// </summary>
		/// <param name="Server">HTTP Server receiving the request.</param>
		/// <param name="Header">HTTP Request header.</param>
		/// <param name="Data">Stream to data content, if available, or null, if request does not have a message body.</param>
		/// <param name="RemoteEndPoint">Remote end-point.</param>
		/// <param name="LocalEndPoint">Local end-point.</param>
		public HttpRequest(HttpServer Server, HttpRequestHeader Header, Stream Data, string RemoteEndPoint,
			string LocalEndPoint)
			: this(Server, Header, Data, RemoteEndPoint, LocalEndPoint, false, null)
		{
		}

		/// <summary>
		/// Represents an HTTP request.
		/// </summary>
		/// <param name="Server">HTTP Server receiving the request.</param>
		/// <param name="Header">HTTP Request header.</param>
		/// <param name="Data">Stream to data content, if available, or null, if request does not have a message body.</param>
		/// <param name="RemoteEndPoint">Remote end-point.</param>
		/// <param name="LocalEndPoint">Local end-point.</param>
		/// <param name="Http2Stream">HTTP/2 stream</param>
		public HttpRequest(HttpServer Server, HttpRequestHeader Header, Stream Data, string RemoteEndPoint,
			string LocalEndPoint, Http2Stream Http2Stream)
			: this(Server, Header, Data, RemoteEndPoint, LocalEndPoint, false, Http2Stream)
		{
		}

		/// <summary>
		/// Represents an HTTP request.
		/// </summary>
		/// <param name="Server">HTTP Server receiving the request.</param>
		/// <param name="Header">HTTP Request header.</param>
		/// <param name="Data">Stream to data content, if available, or null, if request does not have a message body.</param>
		/// <param name="RemoteEndPoint">Remote end-point.</param>
		/// <param name="LocalEndPoint">Local end-point.</param>
		/// <param name="DefaultEncrypted">If underlying transport is encrypted by default.</param>
		public HttpRequest(HttpServer Server, HttpRequestHeader Header, Stream Data, string RemoteEndPoint,
			string LocalEndPoint, bool DefaultEncrypted)
			: this(Server, Header, Data, RemoteEndPoint, LocalEndPoint, DefaultEncrypted, null)
		{
		}

		/// <summary>
		/// Represents an HTTP request.
		/// </summary>
		/// <param name="Server">HTTP Server receiving the request.</param>
		/// <param name="Header">HTTP Request header.</param>
		/// <param name="Data">Stream to data content, if available, or null, if request does not have a message body.</param>
		/// <param name="RemoteEndPoint">Remote end-point.</param>
		/// <param name="LocalEndPoint">Local end-point.</param>
		/// <param name="DefaultEncrypted">If underlying transport is encrypted by default.</param>
		/// <param name="Http2Stream">HTTP/2 stream</param>
		public HttpRequest(HttpServer Server, HttpRequestHeader Header, Stream Data, string RemoteEndPoint,
			string LocalEndPoint, bool DefaultEncrypted, Http2Stream Http2Stream)
		{
			this.server = Server;
			this.header = Header;
			this.dataStream = Data;
			this.remoteEndPoint = RemoteEndPoint;
			this.localEndPoint = LocalEndPoint;
			this.defaultEncrypted = DefaultEncrypted;
			this.http2Stream = Http2Stream;

			if (!(this.dataStream is null))
				this.dataStream.Position = 0;
		}

		/// <summary>
		/// If the request has data.
		/// </summary>
		public bool HasData => !(this.dataStream is null);

		/// <summary>
		/// Number of bytes of content received with the request. The content is not stored if the request is refused.
		/// <see cref="HasData"/> is then false, and <see cref="ContentError"/> contains the reason.
		/// </summary>
		public long ContentSize => this.content?.Size ?? this.dataStream?.Length ?? 0;

		/// <summary>
		/// Why the content of the request has not been stored, or null, if it has, or if there is none. The error is to be returned to the client.
		/// </summary>
		public HttpException ContentError => this.content?.Error;

		/// <summary>
		/// Receives content of the request, if the request was created without it. Small content is kept in memory. Before more is stored, the
		/// request is checked. If it will be refused, for instance because the client has to log in first, its content is not stored.
		/// Call <see cref="EndOfContent()"/> when all content has been received.
		/// </summary>
		/// <param name="Data">Buffer containing content.</param>
		/// <param name="Offset">Offset into buffer, where the content starts.</param>
		/// <param name="Count">Number of bytes.</param>
		public Task ContentReceived(byte[] Data, int Offset, int Count)
		{
			return this.GetContentStream().WriteAsync(Data, Offset, Count);
		}

		/// <summary>
		/// Is called when all content has been received using <see cref="ContentReceived(byte[], int, int)"/>. The content then becomes
		/// available, if it has been stored. If not, <see cref="ContentError"/> contains the reason.
		/// </summary>
		public void EndOfContent()
		{
			this.contentReceived = true;
			this.decoded = null;

			if (this.content?.Complete() ?? false)
				this.dataStream = this.content;
		}

		/// <summary>
		/// Is called when all content has been received in another stream.
		/// </summary>
		/// <param name="Data">Stream containing the content. It belongs to the request from now on.</param>
		internal void EndOfContent(Stream Data)
		{
			this.contentReceived = true;
			this.dataStream = Data;
			this.dataStream.Position = 0;
		}

		/// <summary>
		/// Gets the stream receiving the content of the request.
		/// </summary>
		/// <returns>Stream</returns>
		internal RequestContentStream GetContentStream()
		{
			if (this.content is null)
				this.content = new RequestContentStream(this);

			return this.content;
		}

		/// <summary>
		/// Creates the request again, to receive its content after 100 (Continue). The result of the login is kept, as some logins, for instance
		/// digests, can only be used once.
		/// </summary>
		/// <returns>New request object.</returns>
		internal HttpRequest Continue()
		{
			return new HttpRequest(this.server, this.header, null, this.remoteEndPoint, this.localEndPoint, this.defaultEncrypted, this.http2Stream)
			{
				clientConnection = this.clientConnection,
				resource = this.resource,
				subPath = this.subPath,
				user = this.user,
				session = this.session,
				tempSession = this.tempSession,
				loginResource = this.loginResource,
				loginError = this.loginError
			};
		}

		/// <summary>
		/// HTTP Server receiving the request.
		/// </summary>
		public HttpServer Server => this.server;

		/// <summary>
		/// HTTP/2 stream
		/// </summary>
		public Http2Stream Http2Stream => this.http2Stream;

		/// <summary>
		/// Decodes data sent in request.
		/// </summary>
		/// <returns>Decoded data.</returns>
		[Obsolete("Use DecodeDataAsync() instead, for better performance processing asynchronous elements in parallel environments.")]
		public ContentResponse DecodeData()
		{
			return this.DecodeDataAsync().Result;
		}

		/// <summary>
		/// Decodes data sent in request.
		/// </summary>
		/// <returns>Decoded data.</returns>
		public async Task<ContentResponse> DecodeDataAsync()
		{
			if (!(this.decoded is null))
				return this.decoded;

			byte[] Data = await this.ReadDataAsync();
			if (Data is null)
			{
				Data = Array.Empty<byte>();
				this.decoded = new ContentResponse(BinaryCodec.DefaultContentType, Data, Data);
				return this.decoded;
			}

			HttpFieldContentType ContentType = this.header.ContentType;
			if (ContentType is null)
			{
				this.decoded = new ContentResponse(BinaryCodec.DefaultContentType, Data, Data);
				return this.decoded;
			}

			try
			{
				this.decoded = await InternetContent.DecodeAsync(ContentType.Type, Data,
					ContentType.Encoding, ContentType.Fields, new Uri(this.header.GetURL(false, false)));
			}
			catch (Exception ex)
			{
				this.decoded = new ContentResponse(ex);
			}

			return this.decoded;
		}

		/// <summary>
		/// Reads posted binary data
		/// </summary>
		/// <returns>Binary data, undecoded.</returns>
		/// <exception cref="OutOfMemoryException">If posted object is too large for in-memory processing.</exception>
		public async Task<byte[]> ReadDataAsync()
		{
			if (this.dataStream is null)
				return null;

			this.dataStream.Position = 0;
			return await this.dataStream.ReadAllAsync();
		}

		/// <summary>
		/// Request header.
		/// </summary>
		public HttpRequestHeader Header => this.header;

		/// <summary>
		/// Data stream, if data is available, or null if data is not available.
		/// </summary>
		public Stream DataStream => this.dataStream;

		/// <summary>
		/// Sub-path. If a resource is found handling the request, this property contains the trailing sub-path of the full path,
		/// relative to the path of the resource object.
		/// </summary>
		public string SubPath
		{
			get => this.subPath;
			set => this.subPath = value;
		}

		/// <summary>
		/// Authenticated user, if available, or null if not available.
		/// </summary>
		public IUser User
		{
			get => this.user;
			set => this.user = value;
		}

		/// <summary>
		/// Contains session states, if the resource requires sessions, or null otherwise.
		/// </summary>
		public SessionVariables Session
		{
			get => this.session;
			set => this.session = value;
		}

		/// <summary>
		/// Resource being accessed.
		/// </summary>
		public HttpResource Resource
		{
			get => this.resource;
			set => this.resource = value;
		}

		/// <summary>
		/// ID of request.
		/// </summary>
		public Guid RequestId
		{
			get
			{
				if (!this.requestId.HasValue)
					this.requestId = Guid.NewGuid();

				return this.requestId.Value;
			}
		}

		/// <summary>
		/// Remote end-point.
		/// </summary>
		public string RemoteEndPoint => this.remoteEndPoint;

		/// <summary>
		/// Local end-point.
		/// </summary>
		public string LocalEndPoint => this.localEndPoint;

		/// <summary>
		/// HTTP Response object, if one has been assigned to the request.
		/// </summary>
		public HttpResponse Response
		{
			get => this.response;
			internal set => this.response = value;
		}

		/// <summary>
		/// Host reference. (Value of Host header, without the port number)
		/// </summary>
		public string Host
		{
			get
			{
				string s = this.header?.Host?.Value;
				if (string.IsNullOrEmpty(s))
					return s;

				return s.RemovePortNumber();
			}
		}

#if WINDOWS_UWP
		/// <summary>
		/// If the connection is encrypted or not.
		/// </summary>
		public bool Encrypted => this.defaultEncrypted;

		/// <summary>
		/// Cipher strength
		/// </summary>
		public int CipherStrength => 0;
#else
		/// <summary>
		/// Remote client certificate, if any, associated with the request.
		/// </summary>
		public X509Certificate RemoteCertificate => this.clientConnection?.Client?.RemoteCertificate;

		/// <summary>
		/// If the Remote client certificate, if any, is valid.
		/// </summary>
		public bool RemoteCertificateValid => this.clientConnection?.Client?.RemoteCertificateValid ?? false;

		/// <summary>
		/// If the connection is encrypted or not.
		/// </summary>
		public bool Encrypted => this.clientConnection?.Encrypted ?? this.defaultEncrypted;

		/// <summary>
		/// Cipher strength
		/// </summary>
		public int CipherStrength
		{
			get
			{
				BinaryTcpClient Client = this.clientConnection.Client;
				if (Client is null)
					return 0;

				int Strength = Client.CipherStrength;
				int KeyExchangeStrength = Client.KeyExchangeStrength;

				if (KeyExchangeStrength > 0 &&
					KeyExchangeStrength < Strength)
				{
					Strength = KeyExchangeStrength;
				}

				return Strength;
			}
		}
#endif
		/// <summary>
		/// Tries to get a file name for a resource, if local.
		/// </summary>
		/// <param name="Resource">Resource</param>
		/// <param name="Host">Optional host, if available.</param>
		/// <param name="FileName">File name, if resource identified as a local resource.</param>
		/// <returns>If successful in identifying a local file name for the resource.</returns>
		public bool TryGetLocalResourceFileName(string Resource, string Host, out string FileName)
		{
			if (string.IsNullOrEmpty(Host))
				Host = this.Host;

			return this.server.TryGetLocalResourceFileName(Resource, Host, out FileName);
		}

		/// <summary>
		/// Disposes of the request.
		/// </summary>
		public void Dispose()
		{
			this.dataStream?.Dispose();
			this.dataStream = null;

			this.content?.Dispose();	// If the content is not available: it is being received, or has not been stored.
		}

		/// <summary>
		/// Keeps the request alive, without timing out
		/// </summary>
		/// <returns>If request found among current requests.</returns>
		public bool Ping()
		{
			return this.server?.PingRequest(this) ?? false;
		}

		/// <summary>
		/// Gets the session variables from the cookie, if available.
		/// </summary>
		/// <returns>Session variables, if cookie found. If no session is found, a
		/// temporary session is created.</returns>
		public SessionVariables GetSessionFromCookie()
		{
			if (this.session is null)
			{
				string HttpSessionID = HttpResource.GetSessionId(this, this.response);

				if (!string.IsNullOrEmpty(HttpSessionID))
					this.session = this.server.GetSession(HttpSessionID);

				if (this.session is null)
				{
					this.session = HttpServer.CreateSessionVariables();
					this.tempSession = true;
				}
			}

			return this.session;
		}

		/// <summary>
		/// Gets the session variables again, if they were used before the content of the request was received. The session can have ended
		/// since then.
		/// </summary>
		internal void RenewSession()
		{
			if (!(this.session is null) && !this.tempSession)
			{
				this.session = null;
				this.GetSessionFromCookie();
			}
		}

		/// <summary>
		/// Adds meta-data to a request for later use.
		/// </summary>
		/// <param name="Key">Meta-data key.</param>
		/// <param name="Value">Meta-data value.</param>
		public void AddMetaData(string Key, object Value)
		{
			if (this.metaData is null)
				this.metaData = new Dictionary<string, object>();

			this.metaData[Key] = Value;
		}

		/// <summary>
		/// Checks if meta-data has been added to the request.
		/// </summary>
		/// <param name="Key">Meta-data key.</param>
		/// <returns>If meta-data with the given key has been added.</returns>
		public bool HasMetaData(string Key)
		{
			return this.metaData?.ContainsKey(Key) ?? false;
		}

		/// <summary>
		/// Tries to get meta-data from the request.
		/// </summary>
		/// <param name="Key">Meta-data key.</param>
		/// <param name="Value">Meta-data value, if found, null otherwise.</param>
		/// <returns>If meta-data was found having the given key.</returns>
		public bool TryGetMetaData(string Key,
#if !WINDOWS_UWP
			[NotNullWhen(true)]
#endif
			out object Value)
		{
			if (this.metaData is null)
			{
				Value = null;
				return false;
			}
			else
				return this.metaData.TryGetValue(Key, out Value);
		}
	}
}
