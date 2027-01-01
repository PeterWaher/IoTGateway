using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Binary;
using Waher.Content.Text;
using Waher.Events;
using Waher.Networking.HTTP.ContentEncodings;
using Waher.Networking.HTTP.HeaderFields;
using Waher.Networking.HTTP.HTTP2;
using Waher.Networking.HTTP.TransferEncodings;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;

namespace Waher.Networking.HTTP
{
	/// <summary>
	/// Represets a response of an HTTP client request.
	/// </summary>
	public class HttpResponse : IDisposableAsync
	{
		private const int DefaultChunkSize = 32768;

		private HttpClientConnection clientConnection;
		private Dictionary<string, string> customHeaders = null;
		private LinkedList<Cookie> cookies = null;
		private List<string> challenges = null;
		private readonly Encoding encoding = Encoding.UTF8;
		private readonly Http2Stream http2Stream;
		private readonly bool onlyHeader = false;
		private bool encodingUsed = false;
		private DateTimeOffset date = DateTimeOffset.UtcNow;
		private DateTimeOffset? expires = null;
		private DateTime lastPing = DateTime.UtcNow;
		private string server = null;
		private string contentLanguage = null;
		private string contentType = null;
		private string eTag = null;
		private string statusMessage = "OK";
		private long? contentLength = null;
		private long contentWritten = 0;
		private int statusCode = 200;
		private bool responseSent = false;
		private bool disposed = false;
		private bool closeAfterResponse = false;
		private bool clientLost = false;	// If the client has disconnected, while the response is being saved.
		private bool headerSent = false;	// If the header had been sent, when the response was disposed.
		private bool completed = false;		// If the response is complete, or has been interrupted.
		private bool endedByClosing = false;	// If the content ends when the connection is closed.
		private bool txText = false;

		private TransferEncoding transferEncoding = null;
		private ContentLengthEncoding contentLengthEncoding = null;	// HTTP/1.x content, without content encoding, sent with Content-Length.
		private IBinaryTransmission responseStream;
		private ICodecProgress progress;
		private TransferEncoding desiredTransferEncoding = null;
		private readonly HttpServer httpServer;
		private readonly HttpRequest httpRequest;

		/// <summary>
		/// Represets a response of an HTTP client request.
		/// </summary>
		public HttpResponse()
		{
			this.responseStream = null;
			this.clientConnection = null;
			this.httpServer = null;
			this.httpRequest = null;
			this.http2Stream = null;
			this.onlyHeader = false;
		}

		/// <summary>
		/// Represets a response of an HTTP client request.
		/// </summary>
		/// <param name="TransferEncoding">Transfer encoding to use for transfering content to client.</param>
		/// <param name="HttpServer">HTTP Server serving the request.</param>
		/// <param name="Request">Request being served.</param>
		public HttpResponse(TransferEncoding TransferEncoding, HttpServer HttpServer, HttpRequest Request)
		{
			this.responseStream = null;
			this.clientConnection = Request?.clientConnection;
			this.desiredTransferEncoding = TransferEncoding;
			this.httpServer = HttpServer;
			this.httpRequest = Request;
			this.http2Stream = Request?.Http2Stream;
			this.onlyHeader = Request?.Header?.Method == "HEAD";

			if (!(Request is null))
			{
				Request.Response = this;

				if (HttpRequestHeader.HasOption(Request.Header.Connection?.Value, "close"))
					this.SetHeader("Connection", "close");
			}
		}

		/// <summary>
		/// Represets a response of an HTTP client request.
		/// </summary>
		/// <param name="ResponseStream">Underlying response stream.</param>
		/// <param name="ClientConnection">Client connection.</param>
		/// <param name="HttpServer">HTTP Server serving the request.</param>
		/// <param name="Request">Request being served.</param>
		internal HttpResponse(IBinaryTransmission ResponseStream, HttpClientConnection ClientConnection, HttpServer HttpServer, HttpRequest Request)
		{
			this.responseStream = ResponseStream;
			this.clientConnection = ClientConnection;
			this.httpServer = HttpServer;
			this.httpRequest = Request;
			this.http2Stream = Request?.Http2Stream;
			this.onlyHeader = Request?.Header?.Method == "HEAD";

			if (!(Request is null))
			{
				Request.Response = this;
				this.closeAfterResponse = this.http2Stream is null && (Request.Header?.CloseConnection ?? false);
			}
		}

		private void AssertHeaderOpen()
		{
			if (!(this.transferEncoding is null))
				throw new Exception("Response header written, and cannot be changed.");
		}

		/// <summary>
		/// The Date general-header field represents the date and time at which the message was originated.
		/// </summary>
		public DateTimeOffset Date
		{
			get => this.date;
			set
			{
				this.AssertHeaderOpen();
				this.date = value;
			}
		}

		/// <summary>
		/// The Expires entity-header field gives the date/time after which the response is considered stale.
		/// </summary>
		public DateTimeOffset? Expires
		{
			get => this.expires;
			set
			{
				this.AssertHeaderOpen();
				this.expires = value;
			}
		}

		/// <summary>
		/// The Server response-header field contains information about the software used by the origin server to handle the request.
		/// </summary>
		public string Server
		{
			get => this.server;
			set
			{
				this.AssertHeaderOpen();
				this.server = value;
			}
		}

		/// <summary>
		/// The Content-Language entity-header field describes the natural language(s) of the intended audience for the enclosed entity.
		/// </summary>
		public string ContentLanguage
		{
			get => this.contentLanguage;
			set
			{
				this.AssertHeaderOpen();
				this.contentLanguage = value;
			}
		}

		/// <summary>
		/// The Content-Type entity-header field indicates the media type of the entity-body sent to the recipient or, in the case of the HEAD method, 
		/// the media type that would have been sent had the request been a GET. 
		/// </summary>
		public string ContentType
		{
			get => this.contentType;
			set
			{
				this.AssertHeaderOpen();

				// Clients specify if they accept the type of the resource, not the container used to send several ranges of it.

				if (!string.IsNullOrEmpty(value) && this.statusCode >= 200 && this.statusCode < 300 &&
					!(this.statusCode == 206 && value.StartsWith("multipart/byteranges", StringComparison.OrdinalIgnoreCase)))
				{
					this.httpRequest.Header.AssertAcceptable(value);
				}

				// Line breaks are not permitted, for the same reason as in SetHeader.
				this.contentType = value?.Replace('\r', ' ').Replace('\n', ' ').Replace('\0', ' ');
			}
		}

		/// <summary>
		/// The Content-Length entity-header field indicates the size of the entity-body, in decimal number of OCTETs, sent to the recipient or, 
		/// in the case of the HEAD method, the size of the entity-body that would have been sent had the request been a GET. 
		/// </summary>
		public long? ContentLength
		{
			get => this.contentLength;
			set
			{
				this.AssertHeaderOpen();
				this.contentLength = value;
			}
		}

		/// <summary>
		/// HTTP Status code.
		/// </summary>
		public int StatusCode
		{
			get => this.statusCode;
			set
			{
				this.AssertHeaderOpen();
				this.statusCode = value;
			}
		}

		/// <summary>
		/// HTTP Status Message.
		/// </summary>
		public string StatusMessage
		{
			get => this.statusMessage;
			set
			{
				this.AssertHeaderOpen();
				this.statusMessage = value;
			}
		}

		/// <summary>
		/// If only the header is of interest.
		/// </summary>
		public bool OnlyHeader => this.onlyHeader;

		/// <summary>
		/// Optional progress reporting of encoding/decoding. Can be null.
		/// </summary>
		public ICodecProgress Progress
		{
			get => this.progress;
			internal set => this.progress = value;
		}

		/// <summary>
		/// Corresponding HTTP Request
		/// </summary>
		public HttpRequest Request => this.httpRequest;

		/// <summary>
		/// Available cookies.
		/// </summary>
		internal LinkedList<Cookie> Cookies => this.cookies;

		/// <summary>
		/// Sets a custom header field value.
		/// </summary>
		/// <param name="FieldName">HTTP Header field name.</param>
		/// <param name="Value">Field value.</param>
		public void SetHeader(string FieldName, string Value)
		{
			this.AssertHeaderOpen();

			// A line break in the value would add another field to the header, or end the header. Line breaks and
			// null characters are replaced by spaces (RFC 9110, §5.5).

			Value = Value?.Replace('\r', ' ').Replace('\n', ' ').Replace('\0', ' ');

			switch (FieldName.ToLower())
			{
				case "date":
					DateTimeOffset DTO;
					if (CommonTypes.TryParseRfc822(Value, out DTO))
						this.date = DTO;
					else if (int.TryParse(Value, out int i))
						this.date = DateTimeOffset.UtcNow.AddSeconds(i);
					else
					{
						Log.Error("Value does not conform to RFC 822: " + Value, this.httpRequest.Resource.ResourceName,
							new KeyValuePair<string, object>("Header", FieldName),
							new KeyValuePair<string, object>("Value", Value));

						if (this.customHeaders is null)
							this.customHeaders = new Dictionary<string, string>();

						this.customHeaders[FieldName] = Value;
					}
					break;

				case "expires":
					if (CommonTypes.TryParseRfc822(Value, out DTO))
						this.expires = DTO;
					else if (int.TryParse(Value, out int i))
						this.expires = DateTimeOffset.UtcNow.AddSeconds(i);
					else
					{
						Log.Error("Value does not conform to RFC 822: " + Value, this.httpRequest.Resource.ResourceName,
							new KeyValuePair<string, object>("Header", FieldName),
							new KeyValuePair<string, object>("Value", Value));

						if (this.customHeaders is null)
							this.customHeaders = new Dictionary<string, string>();

						this.customHeaders[FieldName] = Value;
					}
					break;

				case "server":
					this.server = Value;
					break;

				case "content-language":
					this.contentLanguage = Value;
					break;

				case "content-type":
					this.contentType = Value;
					break;

				case "content-length":
					this.contentLength = long.Parse(Value);
					break;

				case "www-authenticate":
					if (this.challenges is null)
						this.challenges = new List<string>();

					this.challenges.Add(Value);
					break;

				case "etag":
					if (Value.Length > 1 && Value[0] == '"' && Value[Value.Length - 1] == '"')
						this.eTag = Value.Substring(1, Value.Length - 2);
					else
						this.eTag = Value;
					break;

				case "set-cookie":
					if (this.cookies is null)
						this.cookies = new LinkedList<Cookie>();

					this.cookies.AddLast(Cookie.FromSetCookie(Value));
					break;

				case "connection":
					// If the client is told that the connection is closed, it must be closed (RFC 9112, §9.6).
					if (this.http2Stream is null && HttpRequestHeader.HasOption(Value, "close"))
						this.closeAfterResponse = true;

					goto default;

				default:
					if (this.customHeaders is null)
						this.customHeaders = new Dictionary<string, string>();

					this.customHeaders[FieldName] = Value;
					break;
			}
		}

		/// <summary>
		/// Returns a collection of headers available in the response.
		/// </summary>
		/// <returns>HTTP Headers</returns>
		public KeyValuePair<string, string>[] GetHeaders()
		{
			List<KeyValuePair<string, string>> Headers = new List<KeyValuePair<string, string>>()
			{
				new KeyValuePair<string, string>("Date", CommonTypes.EncodeRfc822(this.date))
			};

			if (this.expires.HasValue)
				Headers.Add(new KeyValuePair<string, string>("Expires", CommonTypes.EncodeRfc822(this.expires.Value)));

			if (!string.IsNullOrEmpty(this.server))
				Headers.Add(new KeyValuePair<string, string>("Server", this.server));

			if (!string.IsNullOrEmpty(this.contentLanguage))
				Headers.Add(new KeyValuePair<string, string>("Content-Language", this.contentLanguage));

			if (!string.IsNullOrEmpty(this.contentType))
				Headers.Add(new KeyValuePair<string, string>("Content-Type", this.contentType));

			if (this.contentLength.HasValue)
				Headers.Add(new KeyValuePair<string, string>("Content-Length", this.contentLength.Value.ToString()));

			if (!(this.challenges is null))
			{
				foreach (string Challenge in this.challenges)
					Headers.Add(new KeyValuePair<string, string>("WWW-Authenticate", Challenge));
			}

			if (!string.IsNullOrEmpty(this.eTag))
				Headers.Add(new KeyValuePair<string, string>("ETag", this.eTag));

			if (!(this.customHeaders is null))
			{
				foreach (KeyValuePair<string, string> P in this.customHeaders)
					Headers.Add(P);
			}

			if (!(this.cookies is null))
			{
				foreach (Cookie Cookie in this.cookies)
					Headers.Add(new KeyValuePair<string, string>("Set-Cookie", Cookie.ToString()));
			}

			return Headers.ToArray();
		}

		/// <summary>
		/// Gets the first header value matching a given header field name.
		/// </summary>
		/// <param name="FieldName">Header field name.</param>
		/// <returns>First header value correspondig to <paramref name="FieldName"/>.</returns>
		public string GetFirstHeader(string FieldName)
		{
			switch (FieldName.ToUpper())
			{
				case "DATE": return CommonTypes.EncodeRfc822(this.date);
				case "EXPIRES": return this.expires.HasValue ? CommonTypes.EncodeRfc822(this.expires.Value) : null;
				case "SERVER": return this.server;
				case "CONTENT-LANGUAGE": return this.contentLanguage;
				case "CONTENT-TYPE": return this.contentType;
				case "CONTENT-LENGTH": return this.contentLength.HasValue ? this.contentLength.Value.ToString() : null;
				case "ETAG": return this.eTag;

				case "SET-COOKIE":
					if (!(this.cookies is null))
					{
						foreach (Cookie Cookie in this.cookies)
							return Cookie.ToString();
					}

					return null;

				case "WWW-AUTHENTICATE":
					return this.challenges?[0];

				default:
					if (!(this.customHeaders is null))
					{
						foreach (KeyValuePair<string, string> P in this.customHeaders)
						{
							if (string.Compare(P.Key, FieldName, true) == 0)
								return P.Value;
						}
					}

					return null;
			}
		}

		/// <summary>
		/// Gets the System.Text.Encoding in which the output is written.
		/// </summary>
		public Encoding Encoding => this.encoding;

		/// <summary>
		/// If the connection should be closed after the response has been sent. Is true, if the client asks for it. The client is told so, in
		/// the Connection header field of the response.
		/// </summary>
		public bool CloseAfterResponse
		{
			get => this.closeAfterResponse;
			set => this.closeAfterResponse = value;
		}

		/// <summary>
		/// If the connection is closed after this response. An informational (1xx) response is followed by the final response, or, if
		/// switching protocols, by the new protocol.
		/// </summary>
		private bool ClosesConnection => this.closeAfterResponse && (this.statusCode < 100 || this.statusCode > 199);

		/// <summary>
		/// If the connection is kept open after this response. An HTTP/2 connection is used by other requests also.
		/// </summary>
		private bool KeepsConnection => !(this.http2Stream is null) || !(this.ClosesConnection || this.endedByClosing);

		/// <summary>
		/// If the client is told how much content to expect, and the resource has written less than that.
		/// </summary>
		private bool IsContentMissing => this.contentWritten < this.contentLength && !this.onlyHeader &&
			(!(this.contentLengthEncoding is null) || this.transferEncoding is Http2TransferEncoding);

		/// <summary>
		/// If the client cannot receive the response, because it has disconnected, or cancelled the request. Is always false, if the response
		/// is not sent over a connection of its own (for instance over XMPP).
		/// </summary>
		public bool ClientGone => !(this.clientConnection is null) && (this.clientConnection.Disposed ||
			(!(this.http2Stream is null) && !this.clientConnection.IsStreamOpen(this.http2Stream.StreamId)));

		/// <summary>
		/// Releases the unmanaged resources used by the System.IO.StreamWriter and optionally releases the managed resources.
		/// </summary>
		/// <exception cref="EncoderFallbackException">The current encoding does not support displaying half of a Unicode surrogate pair.</exception>
		[Obsolete("Use the DisposeAsync() method.")]
		public void Dispose()
		{
			this.DisposeAsync().Wait();
		}

		/// <summary>
		/// Disposes of all resources. If the response has not been completed, it is interrupted, so that the client does not mistake it for a
		/// complete response.
		/// </summary>
		public async Task DisposeAsync()
		{
			this.disposed = true;

			// Content that ends when the connection is closed, for instance a stream of events, is ended by disposing of the response.

			if ((this.HeaderSent && !this.endedByClosing) || (this.ClosesConnection && !(this.http2Stream is null)))
				await this.Interrupt("Response disposed before it was complete.");		// Has no effect, if the response is complete.
			else
				this.IdempotencyRecord?.Interrupted();		// Has no effect, if the response is complete.

			if (!this.KeepsConnection && !(this.clientConnection is null))
			{
				await this.clientConnection.DisposeAsync();
				this.clientConnection = null;
			}

			this.EndResponse();

			this.headerSent = this.HeaderSent;
			this.transferEncoding?.Dispose();
			this.transferEncoding = null;

			this.httpRequest?.responded?.TrySetResult(this.KeepsConnection);
		}

		/// <summary>
		/// Is called when nothing more will be sent, if the resource has not completed the response.
		/// </summary>
		private void EndResponse()
		{
			if (!this.responseSent)
			{
				this.responseSent = true;

				if (!(this.httpServer is null) && !(this.httpRequest is null))
					this.httpServer.RequestResponded(this.httpRequest, this.HeaderSent ? this.statusCode : 0);
			}
		}

		/// <summary>
		/// Interrupts a response that cannot be completed. The client must be able to see it, and must not wait for the rest. Over HTTP/2, the
		/// stream is reset, which does not affect other requests on the connection. Otherwise, the connection is closed before the content
		/// ends. If the response is complete, nothing happens.
		/// </summary>
		/// <param name="Reason">Reason for interrupting the response.</param>
		internal async Task Interrupt(string Reason)
		{
			this.IdempotencyRecord?.Interrupted();		// Has no effect, if the response is complete.

			if (this.completed || this.Interim)
				return;

			if (this.clientConnection is null)
			{
				if (!(this.transferEncoding is null) && await this.transferEncoding.InterruptAsync())
				{
					this.completed = true;
					this.EndResponse();
				}

				return;
			}

			this.completed = true;
			this.EndResponse();

			try
			{
				if (!(this.http2Stream is null))
				{
					if (this.clientConnection.IsStreamOpen(this.http2Stream.StreamId))
					{
						Task<bool> Reset = this.clientConnection.ReturnHttp2Error(Http2Error.InternalError, this.http2Stream.StreamId, Reason,
							this.http2Stream.StreamThread);

						if (!Reset.IsCompleted)
						{
							Task _ = this.clientConnection.CloseIfNotReceived(() => !Reset.IsCompleted);
						}

						await Reset;
					}
				}
				else if (this.HeaderSent && (this.onlyHeader || this.contentLengthEncoding?.BytesLeft == 0))
				{
					// The client has received everything it expects.

					this.httpRequest?.responded?.TrySetResult(this.KeepsConnection);

					if (!this.KeepsConnection)
						await this.clientConnection.DisposeAsync();
				}
				else
				{
					this.clientConnection.Error(Reason);
					this.httpRequest?.responded?.TrySetResult(false);

					if (this.endedByClosing)
						await this.clientConnection.ResetConnection();		// The client must not mistake it for the end of the content.
					else
						await this.clientConnection.DisposeAsync();
				}
			}
			catch (Exception ex)
			{
				this.clientConnection.Exception(ex);
			}
		}

		/// <summary>
		/// Clears all buffers for the current writer and causes any buffered data to be written to the underlying stream.
		/// </summary>
		/// <param name="EndOfData">If no more data is expected. The response is not complete until <see cref="SendResponse()"/> is called.</param>
		/// <exception cref="ObjectDisposedException">The current writer is closed.</exception>
		/// <exception cref="IOException">An I/O error has occurred.</exception>
		/// <exception cref="EncoderFallbackException">The current encoding does not support displaying half of a Unicode surrogate pair.</exception>
		public async Task Flush(bool EndOfData)
		{
			if (this.transferEncoding is null || this.clientLost)
				return;

			try
			{
				// Over HTTP/2, the end of the data also ends the response, and it would look complete to the client, if it is then interrupted.

				await this.transferEncoding.FlushAsync(EndOfData && this.clientConnection is null);
			}
			catch (Exception ex) when (this.IsClientLost(ex))
			{
				this.clientLost = true;
			}
		}

		/// <summary>
		/// Asynchronously clears all buffers for the current writer and causes any buffered data to be written to the underlying device.
		/// </summary>
		/// <param name="EndOfData">If no more data is expected.</param>
		/// <returns>A task that represents the asynchronous flush operation.</returns>
		/// <exception cref="ObjectDisposedException">The text writer is disposed.</exception>
		/// <exception cref="InvalidOperationException">The writer is currently in use by a previous write operation.</exception>
		[Obsolete("Use Flush() method instead.")]
		public Task FlushAsync(bool EndOfData)
		{
			return this.Flush(EndOfData);
		}

		/// <summary>
		/// If the header has been sent.
		/// </summary>
		public bool HeaderSent => this.headerSent || !(this.transferEncoding is null);

		/// <summary>
		/// If the response has been sent.
		/// </summary>
		public bool ResponseSent => this.responseSent;

		/// <summary>
		/// If the response has been disposed.
		/// </summary>
		public bool Disposed => this.disposed;

		/// <summary>
		/// Current client connection
		/// </summary>
		public BinaryTcpClient ClientConnection => this.clientConnection?.Client;

		/// <summary>
		/// Internal HTTP Client connection
		/// </summary>
		internal HttpClientConnection InternalClientConnection => this.clientConnection;

		/// <summary>
		/// HTTP Server object reference.
		/// </summary>
		public HttpServer HttpServer => this.httpServer;

		/// <summary>
		/// If the response contains any WWW-Authenticate challenges.
		/// </summary>
		public bool HasChallenges => !(this.challenges is null);

		/// <summary>
		/// If HTTP 1 is used.
		/// </summary>
		public bool IsHttp1 => this.http2Stream is null;

		/// <summary>
		/// Gets available WWW-Authenticate challenges returned in the response.
		/// </summary>
		/// <returns>Challenges</returns>
		public string[] GetChallenges()
		{
			return this.challenges?.ToArray() ?? Array.Empty<string>();
		}

		/// <summary>
		/// Transfer encoding in response.
		/// </summary>
		public TransferEncoding TransferEncoding
		{
			get => this.transferEncoding ?? this.desiredTransferEncoding;
			internal set => this.transferEncoding = value;
		}

		/// <summary>
		/// Enables direct transfer to output of written data, with no encoding, buffering
		/// or limit.
		/// </summary>
		/// <exception cref="InvalidOperationException">If transfer encoding has already
		/// been defined.</exception>
		public void EnableDirectTransfer()
		{
			if (!string.IsNullOrEmpty(this.contentType))
				this.txText = HttpClientConnection.IsSniffableTextType(this.contentType);

			this.desiredTransferEncoding = new DirectOutputTransfer(this.responseStream,
				this.clientConnection, this.txText, this.encoding);
		}

		/// <summary>
		/// Sends the response back to the client. If the resource is synchronous, there's no need to call this method. Only asynchronous
		/// resources need to call this method explicitly.
		/// </summary>
		public async Task SendResponse()
		{
			if (!this.responseSent && this.transferEncoding is null)
			{
				try
				{
					this.AssertContentAllowed(false);		// Before anything is changed, as an error can still be returned.
				}
				catch (Exception ex)
				{
					await this.SendResponse(ex);		// The client must get a response, even if the resource ignores the exception.
					throw;
				}
			}

			await this.DoSendResponse();
		}

		private async Task DoSendResponse()
		{
			try
			{
				if (!this.responseSent)
				{
					this.responseSent = true;

					this.httpServer?.RequestResponded(this.httpRequest, this.statusCode);

					if (this.transferEncoding is null)
						await this.StartSendResponse(false);
					else if (!this.IsContentMissing)
					{
						this.CompleteRecord();		// The client can send the request again, as soon as it has received the end of the response.

						if (!this.clientLost)
							await this.transferEncoding.ContentSentAsync();
					}

					if (this.IsContentMissing)
						await this.Interrupt("Fewer bytes written than specified in Content-Length.");	// Otherwise, the client waits for the rest.
					else
						this.completed = true;

					await this.OnResponseSent.Raise(this, EventArgs.Empty);
				}

				this.CompleteRecord();
			}
			catch (Exception ex)
			{
				await this.Interrupt(ex.Message);
				throw;
			}
			finally
			{
				if (!this.Interim)		// After an interim response, the request is not yet responded to.
				{
					Http2Stream Stream = this.httpRequest?.Http2Stream;

					if (!(Stream is null) && !Stream.UpgradedToWebSocket)
					{
						Stream.State = StreamState.Closed;
						this.clientConnection.FlowControl?.RemoveStream(Stream);
					}

					this.httpRequest?.responded?.TrySetResult(this.KeepsConnection);

					// Asynchronous resources do not have to dispose of the response.

					if (!this.KeepsConnection && !(this.clientConnection is null))
						await this.clientConnection.DisposeAsync();		// Closes the connection when everything has been sent.
				}
			}
		}

		/// <summary>
		/// Sends an error response back to the client. If a response has already begun, it is too late to return an error. The response is then
		/// interrupted instead, so that the client does not mistake it for a complete response.
		/// </summary>
		/// <param name="ex">Exception</param>
		public async Task SendResponse(Exception ex)
		{
			ex = Log.UnnestException(ex);

			if (this.HeaderSent)
			{
				this.clientConnection?.Error(ex.Message);
				await this.Interrupt("Response interrupted.");
			}
			else
			{
				try
				{
					this.IdempotencyRecord?.Restart();

					this.ContentLength = null;
					this.ContentType = null;
					this.ContentLanguage = null;

					byte[] Content = null;
					string ContentType = null;

					if (ex is HttpException ex2)
					{
						this.StatusCode = ex2.StatusCode;
						this.StatusMessage = ex2.Message;

						if (!(ex2.Content is null))
						{
							ContentType = ex2.ContentType;
							Content = ex2.Content;
						}
						else
						{
							object ContentObject = await ex2.GetContentObjectAsync();

							if (ContentObject is string s)
							{
								Content = Encoding.UTF8.GetBytes(s);
								ContentType = PlainTextCodec.DefaultContentType + "; charset=utf-8";
							}
							else if (!(ContentObject is null))
							{
								EncodingResult Result = await this.TryEncode(ContentObject);
								if (!(Result is null))
								{
									Content = Result.Data;
									ContentType = Result.ContentType;
								}
							}
						}

						if (!(ex2.HeaderFields is null))
						{
							foreach (KeyValuePair<string, string> P in ex2.HeaderFields)
							{
								if (string.Compare(P.Key, "Content-Type", true) == 0)
								{
									if (string.IsNullOrEmpty(ContentType))
										ContentType = P.Value;

									continue;
								}

								this.SetHeader(P.Key, P.Value);
							}
						}
					}
					else
					{
						this.clientConnection?.Error(ex.Message);

						if (ex is System.NotImplementedException)
						{
							this.StatusCode = 501;
							this.StatusMessage = "Not Implemented";
						}
						else if (ex is IOException)
						{
							int Win32ErrorCode = ex.HResult & 0xFFFF;
							if (Win32ErrorCode == 0x27 || Win32ErrorCode == 0x70)   // ERROR_HANDLE_DISK_FULL, ERROR_DISK_FULL
							{
								this.StatusCode = 507;
								this.StatusMessage = "Insufficient Storage";
							}
							else
							{
								this.StatusCode = 500;
								this.StatusMessage = "Internal Server Error";
							}
						}
						else
						{
							this.StatusCode = 500;
							this.StatusMessage = "Internal Server Error";
						}

						if (Content is null && !string.IsNullOrEmpty(ex.Message) &&
							((this.statusCode < 100 || this.statusCode > 199) && this.statusCode != 204 && this.statusCode != 304))
						{
							Content = Encoding.UTF8.GetBytes(ex.Message);
							ContentType = PlainTextCodec.DefaultContentType + "; charset=utf-8";
						}
					}

					if (this.statusCode >= 400 && !(this.httpServer is null) && this.httpServer.HasCustomErrors)
					{
						CustomErrorEventArgs e = new CustomErrorEventArgs(this.statusCode, this.statusMessage, ContentType, Content,
							this.httpRequest, this);

						await this.httpServer.CustomizeError(e);
						Content = e.Content;
						ContentType = e.ContentType;
					}

					if (!(Content is null))
					{
						this.ContentType = string.IsNullOrEmpty(ContentType) ? BinaryCodec.DefaultContentType : ContentType;
						this.ContentLength = Content.Length;

						await this.Write(true, Content);
					}

					await this.DoSendResponse();
				}
				catch (Exception ex2)
				{
					this.clientConnection?.Error(ex.Message);
					this.clientConnection?.Error(ex2.Message);

					await this.Interrupt("Unable to return the error.");
				}
			}
		}

		internal async Task<bool> StartSendResponse(bool ExpectContent)
		{
			if (this.transferEncoding is null)
			{
				if (this.headerSent)
					return false;		// The response has been disposed.

				this.AssertContentAllowed(ExpectContent);

				if (this.http2Stream is null)
				{
					if (this.desiredTransferEncoding is null)
					{
						byte[] HeaderBin = this.GenerateHttp11ResponseHeader(ExpectContent);

						if (this.clientConnection.Disposed)
							return false;

						if (!await (this.responseStream?.SendAsync(true, HeaderBin, 0, HeaderBin.Length) ?? Task.FromResult(false)))
							return false;

						this.clientConnection.Server.DataTransmitted(HeaderBin.Length);
					}
					else
					{
						this.transferEncoding = this.desiredTransferEncoding;
						this.CompleteHeaderOnlyRecord(ExpectContent);
						await this.transferEncoding.BeforeContentAsync(this, ExpectContent);
					}
				}
				else
				{
					if (!this.clientConnection.IsStreamOpen(this.http2Stream.StreamId))
						return false;

					byte[] HeaderBin = await this.GenerateHttp2ResponseHeader(ExpectContent);
					if (HeaderBin is null)
						return await this.clientConnection.ReturnHttp2Error(Http2Error.InternalError, 0, "Unable to get access to HTTP/2 header reader.", this.http2Stream?.StreamThread);
					else if (HeaderBin.Length == 0)
						return false;

					this.clientConnection.Server.DataTransmitted(HeaderBin.Length);
				}
			}

			return true;
		}

		/// <summary>
		/// Where the response is saved, if the request has an Idempotency-Key. If another response object has been created for the request,
		/// for instance to return an error, the response is saved by that object instead.
		/// </summary>
		private IdempotencyRecord IdempotencyRecord => this.httpRequest?.Response == this ? this.httpRequest.idempotencyRecord : null;

		/// <summary>
		/// If an error when sending the response is due to the client having disconnected, and the resource can continue to generate the
		/// response, as it is saved. The client gets it, if it sends the request again. If the response is not sent over a connection of its
		/// own (for instance over XMPP), a lost client is reported as an <see cref="IOException"/>.
		/// </summary>
		private bool IsClientLost(Exception ex)
		{
			return (this.clientConnection?.Disposed ?? ex is IOException) && (this.IdempotencyRecord?.Saved ?? false);
		}

		private void CompleteHeaderOnlyRecord(bool ExpectContent)
		{
			if (!ExpectContent || this.contentLength == 0)
				this.CompleteRecord();
		}

		private void CompleteRecord()
		{
			IdempotencyRecord Record = this.IdempotencyRecord;

			if (Record is null || Record.Completed || this.Interim)
				return;

			if (this.contentLength.HasValue && this.contentLength.Value != Record.Size)
			{
				Record.Interrupted();
				return;
			}

			List<KeyValuePair<string, string>> Headers = new List<KeyValuePair<string, string>>();
			List<Cookie> Cookies = new List<Cookie>();

			foreach (KeyValuePair<string, string> P in this.GetHeaders())
			{
				if (string.Compare(P.Key, "Connection", true) != 0 &&		// Depends on the request.
					string.Compare(P.Key, "Set-Cookie", true) != 0)
				{
					Headers.Add(P);
				}
			}

			if (!(this.cookies is null))
			{
				foreach (Cookie Cookie in this.cookies)
				{
					if (Cookie.Name != HttpResource.HttpSessionID)		// Would give access to the session.
						Cookies.Add(Cookie);
				}
			}

			Record.Complete(new IdempotentResponse()
			{
				StatusCode = this.statusCode,
				StatusMessage = this.statusMessage,
				Headers = Headers.ToArray(),
				Cookies = Cookies.ToArray(),
				EncodingUsed = this.encodingUsed
			});
		}

		/// <summary>
		/// Sends a saved response again.
		/// </summary>
		/// <param name="SavedResponse">Saved response.</param>
		internal async Task Repeat(IdempotentResponse SavedResponse)
		{
			this.StatusCode = SavedResponse.StatusCode;
			this.StatusMessage = SavedResponse.StatusMessage;
			this.encodingUsed = SavedResponse.EncodingUsed;

			foreach (KeyValuePair<string, string> P in SavedResponse.Headers)
				this.SetHeader(P.Key, P.Value);

			foreach (Cookie Cookie in SavedResponse.Cookies)
				this.SetCookie(Cookie);

			if (SavedResponse.Content.Length > 0)
				await this.Write(true, SavedResponse.Content);

			await this.SendResponse();
			await this.DisposeAsync();
		}

		private bool ContentAllowed => (this.statusCode < 100 || this.statusCode > 199) &&
			this.statusCode != 204 && this.statusCode != 304;

		/// <summary>
		/// Checks that the status code permits the content of the response. This is done before the header is generated, so that an error can
		/// be returned instead.
		/// </summary>
		/// <param name="ExpectContent">If the resource will write content.</param>
		private void AssertContentAllowed(bool ExpectContent)
		{
			if ((ExpectContent || this.contentLength.HasValue) && !this.ContentAllowed && !(this.clientConnection is null))
			{
				throw new Exception("Content not allowed for status codes " + this.statusCode.ToString());

				// When message bodies are required:
				// http://stackoverflow.com/questions/299628/is-an-entity-body-allowed-for-an-http-delete-request
			}
		}

		/// <summary>
		/// If the response is interim: an informational (1xx) response, sent before the final response (RFC 9110, §15.2).
		/// 101 (Switching Protocols) ends the HTTP/1.1 exchange on the connection, and is not used in HTTP/2.
		/// </summary>
		private bool Interim => this.statusCode >= 100 && this.statusCode <= 199 && this.statusCode != 101;

		internal byte[] GenerateHttp11ResponseHeader(bool ExpectContent)
		{
			StringBuilder Output = new StringBuilder();

			Output.Append("HTTP/1.1 ");
			Output.Append(this.statusCode.ToString());
			Output.Append(' ');
			Output.Append(this.statusMessage);

			Output.Append("\r\nDate: ");
			Output.Append(CommonTypes.EncodeRfc822(this.date));

			if (this.expires.HasValue)
			{
				Output.Append("\r\nExpires: ");
				Output.Append(CommonTypes.EncodeRfc822(this.expires.Value));
			}

			if (!string.IsNullOrEmpty(this.server))
			{
				Output.Append("\r\nServer: ");
				Output.Append(this.server);
			}
			else if (!string.IsNullOrEmpty(this.httpServer?.Name))
			{
				Output.Append("\r\nServer: ");
				Output.Append(this.httpServer.Name);
			}

			Output.Append("\r\nAlt-Svc: h2");
			if (!this.clientConnection.Encrypted)
				Output.Append('c');
			Output.Append("=\":");
			Output.Append(this.clientConnection.Port.ToString());
			Output.Append("\"; ma=3600");

			if (!string.IsNullOrEmpty(this.contentLanguage))
			{
				Output.Append("\r\nContent-Language: ");
				Output.Append(this.contentLanguage);
			}

			if (!string.IsNullOrEmpty(this.contentType))
			{
				Output.Append("\r\nContent-Type: ");
				Output.Append(this.contentType);

				if (!this.encodingUsed && this.contentType.StartsWith("text/"))
					this.encodingUsed = true;

				if (this.encodingUsed && !this.contentType.Contains("charset="))
				{
					Output.Append("; charset=");
					Output.Append(this.encoding.WebName);
					this.txText = true;
				}
				else if (this.clientConnection?.HasSniffers ?? false)
					this.txText = HttpClientConnection.IsSniffableTextType(this.contentType);
				else
					this.txText = false;

				Output.Append("\r\nX-Content-Type-Options: nosniff");
			}

			IContentEncoding ContentEncoding = this.GetContentEncoding();
			bool Http10 = this.httpRequest?.Header?.HttpVersion < 1.1;

			if (Http10 && !this.CanCompressContent)
				ContentEncoding = null;		// If the length is known, the client gets it, instead of the connection being closed.

			bool TxText = ContentEncoding is null && this.txText;

			if (!(this.transferEncoding is null))
			{
				if (this.contentLength.HasValue)
				{
					Output.Append("\r\nContent-Length: ");
					Output.Append(this.contentLength.Value.ToString());
				}
				else if (ExpectContent)
					this.closeAfterResponse = this.endedByClosing = true;		// The client is not told where the content ends.
			}
			else if (this.contentLength.HasValue && ContentEncoding is null)
			{
				Output.Append("\r\nContent-Length: ");
				Output.Append(this.contentLength.Value.ToString());

				this.transferEncoding = this.contentLengthEncoding = new ContentLengthEncoding(this.onlyHeader ? null : this.responseStream,
					this.contentLength.Value, this.clientConnection, TxText, this.encoding);
			}
			else if (ExpectContent || (this.onlyHeader && this.ContentAllowed))
			{
				if (!(ContentEncoding is null) && this.CanCompressContent)
				{
					Output.Append("\r\nContent-Encoding: ");
					Output.Append(ContentEncoding.Label);

					FileStream PrecompressedFile = PrecompressedFileReturner.TryOpen(ContentEncoding.TryGetPrecompressedFile(this.StaticContentETag));

					if (!(PrecompressedFile is null))
					{
						TxText = false;

						Output.Append("\r\nContent-Length: ");
						Output.Append(PrecompressedFile.Length.ToString());

						this.transferEncoding = new ContentLengthEncoding(this.onlyHeader ? null : this.responseStream,
							PrecompressedFile.Length, this.clientConnection, TxText, this.encoding);

						this.transferEncoding = new PrecompressedFileReturner(PrecompressedFile, this.transferEncoding);
					}
					else
					{
						this.transferEncoding = this.CreateUnknownLengthEncoding(Output, TxText);
						this.transferEncoding = ContentEncoding.GetEncoder(this.transferEncoding, this.contentLength, this.StaticContentETag);
					}
				}
				else
					this.transferEncoding = this.CreateUnknownLengthEncoding(Output, TxText);
			}
			else
			{
				if (this.ContentAllowed)
					Output.Append("\r\nContent-Length: 0");

				this.transferEncoding = new ContentLengthEncoding(this.onlyHeader ? null : this.responseStream, 0,
					this.clientConnection, TxText, this.encoding);
			}

			if (!(this.challenges is null))
			{
				foreach (string Challenge in this.challenges)
				{
					Output.Append("\r\nWWW-Authenticate: ");
					Output.Append(Challenge);
				}
			}

			if (!string.IsNullOrEmpty(this.eTag))
			{
				Output.Append("\r\nETag: ");
				Output.Append(this.eTag);
			}

			// HTTP/1.0 clients that ask for the connection to be kept open, expect it to be closed, if they do not get a confirmation.

			string Connection = this.ClosesConnection ? "close" : this.httpRequest?.Header?.HttpVersion < 1.1 ? "keep-alive" : null;

			if (!(Connection is null))
			{
				Output.Append("\r\nConnection: ");
				Output.Append(Connection);
			}

			if (!(this.customHeaders is null))
			{
				foreach (KeyValuePair<string, string> P in this.customHeaders)
				{
					if (!(Connection is null) && string.Compare(P.Key, "Connection", true) == 0)
						continue;

					Output.Append("\r\n");
					Output.Append(P.Key);
					Output.Append(": ");
					Output.Append(P.Value);
				}
			}

			if (!(this.cookies is null))
			{
				foreach (Cookie Cookie in this.cookies)
				{
					Output.Append("\r\nSet-Cookie: ");
					Output.Append(Cookie.ToString());
				}
			}

			Output.Append("\r\n\r\n");

			string Header = Output.ToString();

			if (this.clientConnection.HasSniffers)
				this.clientConnection.TransmitText(Header);

			this.CompleteHeaderOnlyRecord(ExpectContent);
			return InternetContent.ISO_8859_1.GetBytes(Header);
		}

		/// <summary>
		/// Gets the best way to compress the content, of the ones accepted by the client.
		/// </summary>
		/// <returns>Content encoding, or null if the content should not be compressed.</returns>
		private IContentEncoding GetContentEncoding()
		{
			if (this.statusCode == 206)
				return null;		// Ranges refer to the content before it is compressed.

			return this.httpRequest?.Header?.AcceptEncoding?.TryGetBestContentEncoder(this.StaticContentETag);
		}

		/// <summary>
		/// Identifies static content, whose compressed version can be used in other responses. Parts of the content, and errors, can have the
		/// same ETag. They must not be mistaken for the content.
		/// </summary>
		private string StaticContentETag => this.statusCode == 200 && this.contentLength.HasValue ? this.eTag : null;

		/// <summary>
		/// If the content can be compressed, when the client accepts it.
		/// </summary>
		private bool CanCompressContent => !(this.Request?.Resource?.Proxy ?? false) &&
			(!this.contentLength.HasValue || (this.contentLength.Value >= 128 && this.contentLength.Value < 128 * 1024 * 1024)) &&
			(string.IsNullOrEmpty(this.contentType) ||
			!(this.contentType.StartsWith("image/") ||
			this.contentType.StartsWith("audio/") ||
			this.contentType.StartsWith("video/") ||
			this.contentType == BinaryCodec.DefaultContentType));

		/// <summary>
		/// Creates a transfer encoding for HTTP/1.x content, whose length is not known when the header is sent.
		/// </summary>
		/// <param name="Header">Header being generated.</param>
		/// <param name="TxText">If the content is text, that can be shown in sniffers.</param>
		/// <returns>Transfer encoding.</returns>
		private TransferEncoding CreateUnknownLengthEncoding(StringBuilder Header, bool TxText)
		{
			IBinaryTransmission Output = this.onlyHeader ? null : this.responseStream;

			if (this.httpRequest?.Header?.HttpVersion < 1.1)
			{
				// Chunks must not be sent to HTTP/1.0 clients (RFC 9112, §6.1). The content ends when the connection is closed (§6.3).

				if (!this.onlyHeader)
					this.closeAfterResponse = this.endedByClosing = true;

				return new DirectOutputTransfer(Output, DefaultChunkSize, this.clientConnection, TxText, this.encoding);
			}
			else
			{
				Header.Append("\r\nTransfer-Encoding: chunked");

				return new ChunkedTransferEncoding(Output, DefaultChunkSize, this.clientConnection, TxText, this.encoding);
			}
		}

		internal async Task<byte[]> GenerateHttp2ResponseHeader(bool ExpectContent)
		{
			bool LeaveOpen = this.http2Stream.UpgradedToWebSocket;
			Http2TransferEncoding Http2TransferEncoding = new Http2TransferEncoding(this.http2Stream, this.contentLength, LeaveOpen);
			this.transferEncoding = Http2TransferEncoding;

			HeaderWriter w = this.http2Stream.Connection.HttpHeaderWriter;
			StringBuilder sb = this.clientConnection.HasSniffers ? new StringBuilder() : null;

			byte[] HeaderBin;

			if (!await w.TryLock(10000))
				return null;

			try
			{
				w.Reset(sb);
				w.WriteHeader(":status", this.statusCode.ToString(), IndexMode.Indexed, true);
				w.WriteHeader("date", CommonTypes.EncodeRfc822(this.date), IndexMode.NotIndexed, true);

				if (this.expires.HasValue)
					w.WriteHeader("expires", CommonTypes.EncodeRfc822(this.expires.Value), IndexMode.NotIndexed, true);

				if (!string.IsNullOrEmpty(this.server))
					w.WriteHeader("server", this.server, IndexMode.Indexed, true);
				else if (!string.IsNullOrEmpty(this.httpServer?.Name))
					w.WriteHeader("server", this.httpServer.Name, IndexMode.Indexed, true);

				if (!string.IsNullOrEmpty(this.contentLanguage))
					w.WriteHeader("content-language", this.contentLanguage, IndexMode.Indexed, true);

				if (!string.IsNullOrEmpty(this.contentType))
				{
					string s = this.contentType;

					if (!this.encodingUsed && s.StartsWith("text/"))
						this.encodingUsed = true;

					if (this.encodingUsed && !s.Contains("charset="))
					{
						s += "; charset=" + this.encoding.WebName;
						this.txText = true;
					}
					else if (this.clientConnection?.HasSniffers ?? false)
						this.txText = HttpClientConnection.IsSniffableTextType(s);
					else
						this.txText = false;

					w.WriteHeader("content-type", s, IndexMode.Indexed, true);
					w.WriteHeader("x-content-type-options", "nosniff", IndexMode.Indexed, true);
				}

				IContentEncoding ContentEncoding = this.GetContentEncoding();

				if (ContentEncoding is null && this.txText)
					Http2TransferEncoding.DataEncoding = this.encoding;

				if (this.contentLength.HasValue && ContentEncoding is null)
					w.WriteHeader("content-length", this.contentLength.Value.ToString(), IndexMode.NotIndexed, true);
				else if (ExpectContent || (this.onlyHeader && this.ContentAllowed))
				{
					if (!(ContentEncoding is null) && this.CanCompressContent)
					{
						w.WriteHeader("content-encoding", ContentEncoding.Label, IndexMode.Indexed, true);

						FileStream PrecompressedFile = PrecompressedFileReturner.TryOpen(ContentEncoding.TryGetPrecompressedFile(this.StaticContentETag));

						if (!(PrecompressedFile is null))
						{
							Http2TransferEncoding.DataEncoding = null;

							w.WriteHeader("content-length", PrecompressedFile.Length.ToString(), IndexMode.NotIndexed, true);
							Http2TransferEncoding.ContentLength = PrecompressedFile.Length;

							this.transferEncoding = new PrecompressedFileReturner(PrecompressedFile, this.transferEncoding);
						}
						else
						{
							Http2TransferEncoding.ContentLength = null;		// The length of the compressed content is not known.

							this.transferEncoding = ContentEncoding.GetEncoder(this.transferEncoding, this.contentLength, this.StaticContentETag);
						}
					}
					else if (this.contentLength.HasValue)
						w.WriteHeader("content-length", this.contentLength.Value.ToString(), IndexMode.NotIndexed, true);
				}
				else
				{
					if (this.ContentAllowed)
						w.WriteHeader("content-length", "0", IndexMode.Indexed, true);
				}

				if (!(this.challenges is null))
				{
					foreach (string Challenge in this.challenges)
						w.WriteHeader("www-authenticate", Challenge, IndexMode.NotIndexed, true);
				}

				if (!string.IsNullOrEmpty(this.eTag))
					w.WriteHeader("etag", this.eTag, IndexMode.NotIndexed, true);

				if (!(this.customHeaders is null))
				{
					foreach (KeyValuePair<string, string> P in this.customHeaders)
						w.WriteHeaderCheckCookie(P.Key.ToLower(), P.Value, IndexMode.NotIndexed, true);
				}

				if (!(this.cookies is null))
				{
					foreach (Cookie Cookie in this.cookies)
						w.WriteHeader("set-cookie", Cookie.ToString(), IndexMode.NotIndexed, true);
				}

				HeaderBin = w.ToArray();

				if (this.clientConnection.Disposed)
					return Array.Empty<byte>();

				this.CompleteHeaderOnlyRecord(ExpectContent);

				// An interim response does not end the stream, as the final response follows (RFC 9113, §8.1).
				if (!await this.http2Stream.WriteHeaders(HeaderBin, this.Interim || (!this.onlyHeader && (ExpectContent || LeaveOpen))))
					return Array.Empty<byte>();

				if (this.clientConnection.HasSniffers && !(sb is null))
					this.clientConnection.TransmitText(sb.ToString());
			}
			finally
			{
				w.Release();
			}

			return HeaderBin;
		}

		/// <summary>
		/// Returns an error to the client.
		/// </summary>
		/// <param name="ex">Exception object.</param>
		[Obsolete("Use SendResponse(Exception ex) method instead.")]
		public Task Return(Exception ex)
		{
			return this.SendResponse(ex);
		}

		/// <summary>
		/// Returns an object to the client. This method can only be called once per response, and only as the only method that returns a response
		/// to the client.
		/// </summary>
		/// <param name="Object">Object to return. Object will be encoded using Internet Content encoders, as defined in <see cref="Waher.Content"/>.</param>
		public async Task Return(object Object)
		{
			if (Object is FileReference Ref)
				await this.Return(Ref);
			else
			{
				EncodingResult Result = await this.TryEncode(Object);

				if (Result is null)
					await this.SendResponse(new NotAcceptableException());
				else
				{
					this.ContentType = Result.ContentType;
					this.ContentLength = Result.Data.Length;

					await this.Write(true, Result.Data);
					await this.SendResponse();
				}
			}
		}

		/// <summary>
		/// Returns an encoded object to the client. This method can only be called once per response, and only as the only method 
		/// that returns a response to the client.
		/// </summary>
		/// <param name="ContentType">Internet Content-Type of binary data.</param>
		/// <param name="Data">Data buffer.</param>
		[Obsolete("Use overload with ConstantBuffer argument, for performance.")]
		public Task Return(string ContentType, byte[] Data)
		{
			return this.Return(ContentType, false, Data);
		}

		/// <summary>
		/// Returns an encoded object to the client. This method can only be called once per response, and only as the only method 
		/// that returns a response to the client.
		/// </summary>
		/// <param name="ContentType">Internet Content-Type of binary data.</param>
		/// <param name="Data">Data buffer.</param>
		/// <param name="Offset">Offset into buffer where data to return begins.</param>
		/// <param name="Count">Number of bytes to return.</param>
		[Obsolete("Use overload with ConstantBuffer argument, for performance.")]
		public Task Return(string ContentType, byte[] Data, int Offset, int Count)
		{
			return this.Return(ContentType, false, Data, Offset, Count);
		}

		/// <summary>
		/// Returns an encoded object to the client. This method can only be called once per response, and only as the only method 
		/// that returns a response to the client.
		/// </summary>
		/// <param name="ContentType">Internet Content-Type of binary data.</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Data buffer.</param>
		public Task Return(string ContentType, bool ConstantBuffer, byte[] Data)
		{
			return this.Return(ContentType, ConstantBuffer, Data, 0, Data.Length);
		}

		/// <summary>
		/// Returns an encoded object to the client. This method can only be called once per response, and only as the only method 
		/// that returns a response to the client.
		/// </summary>
		/// <param name="ContentType">Internet Content-Type of binary data.</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Data buffer.</param>
		/// <param name="Offset">Offset into buffer where data to return begins.</param>
		/// <param name="Count">Number of bytes to return.</param>
		public async Task Return(string ContentType, bool ConstantBuffer, byte[] Data, int Offset, int Count)
		{
			this.ContentType = ContentType;
			this.ContentLength = Count;

			await this.Write(ConstantBuffer, Data, Offset, Count);
			await this.SendResponse();
		}

		/// <summary>
		/// Returns a file.
		/// </summary>
		/// <param name="FileRef">File reference.</param>
		public async Task Return(FileReference FileRef)
		{
			using (FileStream f = File.OpenRead(FileRef.FileName))
			{
				long Pos = 0;
				long Len = f.Length;
				int BufSize = (int)Math.Min(Len, 65536 * 4);
				byte[] Buf = new byte[BufSize];
				int c;

				this.contentType = FileRef.ContentType;
				this.ContentLength = Len;

				while (Pos < Len)
				{
					c = (int)Math.Min(BufSize, Len - Pos);
					await f.ReadAllAsync(Buf, 0, c);
					await this.Write(false, Buf, 0, c);
					Pos += c;
				}

				await this.SendResponse();
			}
		}

		private class EncodingResult
		{
			public byte[] Data;
			public string ContentType;
		}

		private async Task<EncodingResult> TryEncode(object Object)
		{
			HttpFieldAccept Accept = this.httpRequest?.Header?.Accept;

			if (Accept is null)
			{
				ContentResponse P = await InternetContent.EncodeAsync(Object, this.encoding);
				if (P.HasError)
					return null;

				this.encodingUsed |= P.ContentType.StartsWith("text/");

				return new EncodingResult()
				{
					Data = P.Encoded,
					ContentType = P.ContentType
				};
			}
			else
			{
				string ContentType = null;
				byte[] Data = null;

				foreach (AcceptRecord Rec in Accept.Records)
				{
					switch (Rec.Detail)
					{
						case 0: // Wildcard
							ContentResponse P = await InternetContent.EncodeAsync(Object, this.encoding);
							if (P.HasError)
								return null;

							this.encodingUsed |= P.ContentType.StartsWith("text/");
							Data = P.Encoded;
							ContentType = P.ContentType;
							break;

						case 1: // Top Type only
							IContentEncoder Best = null;
							double BestQuality = 0;
							string BestContentType = null;

							foreach (IContentEncoder Encoder2 in InternetContent.Encoders)
							{
								foreach (string ContentType2 in Encoder2.ContentTypes)
								{
									if (Rec.IsAcceptable(ContentType2, out double Quality, out AcceptanceLevel Acceptance))
									{
										if ((Best is null || Quality > BestQuality) && Encoder2.Encodes(Object, out Grade Grade, ContentType2))
										{
											Best = Encoder2;
											BestQuality = Quality;
											BestContentType = ContentType2;
										}
									}
								}
							}

							if (!(Best is null))
							{
								P = await Best.EncodeAsync(Object, this.encoding, this.progress, ContentType, BestContentType);
								this.encodingUsed |= P.ContentType.StartsWith("text/");
								Data = P.Encoded;
								ContentType = P.ContentType;
							}
							break;

						case 2: // Top & Sub Type
						case 3: // Top & Sub Type, and parameters
							if (InternetContent.Encodes(Object, out Grade Grade2, out IContentEncoder Encoder, Rec.Item))
							{
								P = await Encoder.EncodeAsync(Object, this.encoding, this.progress, ContentType, Rec.Item);
								if (P.HasError)
									return null;

								this.encodingUsed |= P.ContentType.StartsWith("text/");
								Data = P.Encoded;
								ContentType = P.ContentType;
							}
							break;
					}

					if (!(Data is null))
					{
						return new EncodingResult()
						{
							Data = Data,
							ContentType = ContentType
						};
					}
				}
			}

			return null;
		}

		/// <summary>
		/// Returns binary data in the response.
		/// </summary>
		/// <param name="Data">Binary data.</param>
		[Obsolete("Use overload with ConstantBuffer argument, for performance.")]
		public Task Write(byte[] Data)
		{
			return this.Write(false, Data);
		}

		/// <summary>
		/// Returns binary data in the response.
		/// </summary>
		/// <param name="Data">Binary data.</param>
		/// <param name="Offset">Offset into buffer where data to write starts.</param>
		/// <param name="Count">Number of bytes to write.</param>
		[Obsolete("Use overload with ConstantBuffer argument, for performance.")]
		public Task Write(byte[] Data, int Offset, int Count)
		{
			return this.Write(false, Data, Offset, Count);
		}

		/// <summary>
		/// Returns binary data in the response.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary data.</param>
		public Task Write(bool ConstantBuffer, byte[] Data)
		{
			return this.Write(ConstantBuffer, Data, 0, Data.Length);
		}

		/// <summary>
		/// Returns binary data in the response.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary data.</param>
		/// <param name="Offset">Offset into buffer where data to write starts.</param>
		/// <param name="Count">Number of bytes to write.</param>
		public async Task Write(bool ConstantBuffer, byte[] Data, int Offset, int Count)
		{
			IdempotencyRecord Record = this.IdempotencyRecord;
			bool Started = true;
			DateTime TP;

			if (this.transferEncoding is null)
			{
				try
				{
					Started = await this.StartSendResponse(true);
				}
				catch (Exception ex) when (this.HeaderSent && this.IsClientLost(ex))
				{
					this.clientLost = true;
				}
			}

			if (!this.Interim)
				this.contentWritten += Count;

			if (!(Record is null) && !this.Interim)
			{
				Record.Write(Data, Offset, Count, this.contentLength);

				if (Record.Size == this.contentLength)
					this.CompleteRecord();		// The client can send the request again, as soon as it has received the last byte.
			}

			if (!Started || this.clientLost)
			{
				// The resource continues to generate the response, as long as it is saved.

				if (!(Record?.Saved ?? false))
				{
					if (this.clientLost)
						throw new IOException("Client has disconnected.");

					return;
				}
			}
			else
			{
				try
				{
					await this.transferEncoding.EncodeAsync(ConstantBuffer, Data, Offset, Count, false);
				}
				catch (Exception ex) when (this.IsClientLost(ex))
				{
					this.clientLost = true;
				}

				// When the last Content-Length byte has been sent, the client has the complete response, and can send the next
				// request on the connection, even if the resource has not finished processing (RFC 9112, §9.3.2).

				if (!(this.contentLengthEncoding is null) && this.contentLengthEncoding.BytesLeft == 0)
					this.httpRequest?.responded?.TrySetResult(this.KeepsConnection);
			}

			if (!(this.httpServer is null) && ((TP = DateTime.UtcNow) - this.lastPing).TotalSeconds >= 1)
			{
				this.lastPing = TP;
				this.httpServer?.PingRequest(this.httpRequest);
			}
		}

		internal async Task<bool> WriteRawAsync(bool ConstantBuffer, byte[] Data)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();

			if (!await (this.responseStream?.SendAsync(ConstantBuffer, Data, 0, Data.Length, (Sender, e) =>
			{
				Result.TrySetResult(e.Ok);
				return Task.CompletedTask;
			}, null) ?? Task.FromResult(false)))
			{
				Result.TrySetResult(false);
			}

			return await Result.Task;
		}

		/// <summary>
		/// Writes a character to the stream.
		/// </summary>
		/// <param name="value">The character to write to the text stream.</param>
		/// <exception cref="IOException">An I/O error occurs.</exception>
		/// <exception cref="ObjectDisposedException">System.IO.StreamWriter.AutoFlush is true or the System.IO.StreamWriter buffer is full, 
		/// and current writer is closed.</exception>
		/// <exception cref="NotSupportedException">System.IO.StreamWriter.AutoFlush is true or the System.IO.StreamWriter buffer
		/// is full, and the contents of the buffer cannot be written to the underlying fixed size stream because the System.IO.StreamWriter 
		/// is at the end the stream.</exception>
		public Task Write(char value)
		{
			this.encodingUsed = true;
			return this.Write(true, this.encoding.GetBytes(new char[] { value }));
		}

		/// <summary>
		/// Writes a character array to the stream.
		/// </summary>
		/// <param name="buffer">A character array containing the data to write. If buffer is null, nothing is written.</param>
		/// <exception cref="IOException">An I/O error occurs.</exception>
		/// <exception cref="ObjectDisposedException">System.IO.StreamWriter.AutoFlush is true or the System.IO.StreamWriter buffer
		/// is full, and current writer is closed.</exception>
		/// <exception cref="NotSupportedException">System.IO.StreamWriter.AutoFlush is true or the System.IO.StreamWriter buffer
		/// is full, and the contents of the buffer cannot be written to the underlying fixed size stream because the System.IO.StreamWriter 
		/// is at the end the stream.</exception>
		public Task Write(char[] buffer)
		{
			this.encodingUsed = true;
			return this.Write(true, this.encoding.GetBytes(buffer));
		}

		/// <summary>
		/// Writes a string to the stream.
		/// </summary>
		/// <param name="value">The string to write to the stream. If value is null, nothing is written.</param>
		/// <exception cref="ObjectDisposedException">System.IO.StreamWriter.AutoFlush is true or the System.IO.StreamWriter buffer
		/// is full, and current writer is closed.</exception>
		/// <exception cref="NotSupportedException">System.IO.StreamWriter.AutoFlush is true or the System.IO.StreamWriter buffer
		/// is full, and the contents of the buffer cannot be written to the underlying fixed size stream because the System.IO.StreamWriter 
		/// is at the end the stream.</exception>
		/// <exception cref="IOException">An I/O error occurs.</exception>
		public Task Write(string value)
		{
			this.encodingUsed = true;
			return this.Write(true, this.encoding.GetBytes(value));
		}

		/// <summary>
		/// Writes a subarray of characters to the stream.
		/// </summary>
		/// <param name="buffer">A character array containing the data to write.</param>
		/// <param name="index">The index into buffer at which to begin writing.</param>
		/// <param name="count">The number of characters to read from buffer.</param>
		/// <exception cref="ArgumentNullException">buffer is null.</exception>
		/// <exception cref="ArgumentException">The buffer length minus index is less than count.</exception>
		/// <exception cref="ArgumentOutOfRangeException">index or count is negative.</exception>
		/// <exception cref="IOException">An I/O error occurs.</exception>
		/// <exception cref="ObjectDisposedException">System.IO.StreamWriter.AutoFlush is true or the System.IO.StreamWriter buffer
		/// is full, and current writer is closed.</exception>
		/// <exception cref="NotSupportedException">System.IO.StreamWriter.AutoFlush is true or the System.IO.StreamWriter buffer
		/// is full, and the contents of the buffer cannot be written to the underlying fixed size stream because the System.IO.StreamWriter 
		/// is at the end the stream.</exception>
		public Task Write(char[] buffer, int index, int count)
		{
			this.encodingUsed = true;
			return this.Write(true, this.encoding.GetBytes(buffer, index, count));
		}

		/// <summary>
		/// Sets a cookie in the response.
		/// </summary>
		/// <param name="Cookie">Cookie.</param>
		public void SetCookie(Cookie Cookie)
		{
			if (this.cookies is null)
				this.cookies = new LinkedList<Cookie>();
			else
			{
				LinkedListNode<Cookie> Loop = this.cookies.First;
				while (!(Loop is null))
				{
					if (Loop.Value.Name == Cookie.Name)
					{
						Loop.Value = Cookie;
						return;
					}

					Loop = Loop.Next;
				}
			}

			this.cookies.AddLast(Cookie);
		}

		/// <summary>
		/// Sets the response stream of the response. Can only be set, if not set before.
		/// </summary>
		/// <param name="ResponseStream">New response stream.</param>
		/// <exception cref="Exception">If a response stream has already been set.</exception>
		public void SetResponseStream(Stream ResponseStream)
		{
			if (!(this.responseStream is null))
				throw new Exception("Response stream already set.");

			this.responseStream = new BinaryOutputStream(ResponseStream);
		}

		/// <summary>
		/// Event raised when the response has been sent.
		/// </summary>
		public EventHandlerAsync OnResponseSent = null;

		#region TextWriter analogies

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public Task Write(ulong value)
		{
			return this.Write(value.ToString());
		}

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public Task Write(uint value)
		{
			return this.Write(value.ToString());
		}

		/// <summary>
		/// Writes a formatted string to the stream.
		/// </summary>
		/// <param name="format">Format</param>
		/// <param name="arg">Arguments</param>
		public Task Write(string format, params object[] arg)
		{
			return this.Write(string.Format(format, arg));
		}

		/// <summary>
		/// Writes a formatted string to the stream.
		/// </summary>
		/// <param name="format">Format</param>
		/// <param name="arg0">First argument</param>
		public Task Write(string format, object arg0)
		{
			return this.Write(string.Format(format, arg0));
		}

		/// <summary>
		/// Writes a formatted string to the stream.
		/// </summary>
		/// <param name="format">Format</param>
		/// <param name="arg0">First argument</param>
		/// <param name="arg1">Second argument</param>
		public Task Write(string format, object arg0, object arg1)
		{
			return this.Write(string.Format(format, arg0, arg1));
		}

		/// <summary>
		/// Writes a formatted string to the stream.
		/// </summary>
		/// <param name="format">Format</param>
		/// <param name="arg0">First argument</param>
		/// <param name="arg1">Second argument</param>
		/// <param name="arg2">Third argument</param>
		public Task Write(string format, object arg0, object arg1, object arg2)
		{
			return this.Write(string.Format(format, arg0, arg1, arg2));
		}

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public Task Write(float value)
		{
			return this.Write(value.ToString());
		}

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public Task Write(long value)
		{
			return this.Write(value.ToString());
		}

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public Task Write(int value)
		{
			return this.Write(value.ToString());
		}

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public Task Write(double value)
		{
			return this.Write(value.ToString());
		}

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public Task Write(decimal value)
		{
			return this.Write(value.ToString());
		}

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public Task Write(bool value)
		{
			return this.Write(value.ToString());
		}

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public Task Write(object value)
		{
			if (value is byte[] Bin)
				return this.Write(false, Bin);
			else if (value is string s)
				return this.Write(s);
			else if (value is char ch)
				return this.Write(ch);
			else
				return this.Write(value.ToString());
		}

		/// <summary>
		/// Writes a value to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		[Obsolete("Use Write() instead.")]
		public Task WriteAsync(string value)
		{
			return this.Write(value);
		}

		/// <summary>
		/// Writes characters to the stream.
		/// </summary>
		/// <param name="buffer">Character buffer</param>
		/// <param name="index">Index to first character</param>
		/// <param name="count">Number of characters to output</param>
		[Obsolete("Use Write() instead.")]
		public Task WriteAsync(char[] buffer, int index, int count)
		{
			return this.Write(buffer, index, count);
		}

		/// <summary>
		/// Writes characters to the stream.
		/// </summary>
		/// <param name="buffer">Character buffer</param>
		[Obsolete("Use Write() instead.")]
		public Task WriteAsync(char[] buffer)
		{
			return this.Write(buffer);
		}

		/// <summary>
		/// Writes a character to the stream.
		/// </summary>
		/// <param name="value">Character</param>
		[Obsolete("Use Write() instead.")]
		public Task WriteAsync(char value)
		{
			return this.Write(value);
		}

		/// <summary>
		/// Writes a new line character sequence (CRLF).
		/// </summary>
		public Task WriteLine()
		{
			return this.Write(true, CRLF);
		}

		private static readonly byte[] CRLF = new byte[] { (byte)'\r', (byte)'\n' };

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(ulong value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(uint value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a formatted string, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="format">Format</param>
		/// <param name="arg">Arguments</param>
		public async Task WriteLine(string format, params object[] arg)
		{
			await this.Write(format, arg);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a formatted string, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="format">Format</param>
		/// <param name="arg0">First argument</param>
		public async Task WriteLine(string format, object arg0)
		{
			await this.Write(format, arg0);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a formatted string, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="format">Format</param>
		/// <param name="arg0">First argument</param>
		/// <param name="arg1">Sceond argument</param>
		public async Task WriteLine(string format, object arg0, object arg1)
		{
			await this.Write(format, arg0, arg1);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a formatted string, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="format">Format</param>
		/// <param name="arg0">First argument</param>
		/// <param name="arg1">Sceond argument</param>
		/// <param name="arg2">Third argument</param>
		public async Task WriteLine(string format, object arg0, object arg1, object arg2)
		{
			await this.Write(format, arg0, arg1, arg2);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(string value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(float value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(long value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(int value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(double value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(decimal value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a sequence of characters, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="buffer">Characters</param>
		/// <param name="index">Index to the first character to write</param>
		/// <param name="count">Number of characters to write</param>
		public async Task WriteLine(char[] buffer, int index, int count)
		{
			await this.Write(buffer, index, count);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a sequence of characters, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="buffer">Characters</param>
		public async Task WriteLine(char[] buffer)
		{
			await this.Write(buffer);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a character, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Character</param>
		public async Task WriteLine(char value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(object value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		public async Task WriteLine(bool value)
		{
			await this.Write(value);
			await this.WriteLine();
		}

		/// <summary>
		/// Writes a new line character sequence (CRLF).
		/// </summary>
		[Obsolete("Use WriteLine() instead.")]
		public Task WriteLineAsync()
		{
			return this.WriteLine();
		}

		/// <summary>
		/// Writes a character, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Character</param>
		[Obsolete("Use WriteLine() instead.")]
		public Task WriteLineAsync(char value)
		{
			return this.WriteLine(value);
		}

		/// <summary>
		/// Writes a sequence of characters, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="buffer">Characters</param>
		[Obsolete("Use WriteLine() instead.")]
		public Task WriteLineAsync(char[] buffer)
		{
			return this.WriteLine(buffer);
		}

		/// <summary>
		/// Writes a sequence of characters, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="buffer">Characters</param>
		/// <param name="index">Index to the first character to write</param>
		/// <param name="count">Number of characters to write</param>
		[Obsolete("Use WriteLine() instead.")]
		public Task WriteLineAsync(char[] buffer, int index, int count)
		{
			return this.WriteLine(buffer, index, count);
		}

		/// <summary>
		/// Writes a value, followed by a carriage return and linefeed, to the stream.
		/// </summary>
		/// <param name="value">Value</param>
		[Obsolete("Use WriteLine() instead.")]
		public Task WriteLineAsync(string value)
		{
			return this.WriteLine(value);
		}

		#endregion

	}
}
