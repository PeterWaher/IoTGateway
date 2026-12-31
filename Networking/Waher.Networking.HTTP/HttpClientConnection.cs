//#define INFO_IN_SNIFFERS

using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content;
using Waher.Content.Json;
using Waher.Content.Text;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.HTTP.HeaderFields;
using Waher.Networking.HTTP.HTTP2;
using Waher.Networking.HTTP.Interfaces;
using Waher.Networking.HTTP.TransferEncodings;
using Waher.Networking.HTTP.WebSockets;
using Waher.Networking.Sniffers;
using Waher.Runtime.IO;
using Waher.Runtime.Profiling;
#if WINDOWS_UWP
using Windows.Networking.Sockets;
#endif

namespace Waher.Networking.HTTP
{
	/// <summary>
	/// Class managing a remote client connection to a local <see cref="HttpServer"/>.
	/// </summary>
	internal class HttpClientConnection : CommunicationLayer, IDisposableAsync
	{
		internal const byte CR = 13;
		internal const byte LF = 10;
		internal const int MaxHeaderSize = 65536;
		internal const int MaxInmemoryMessageSize = 1024 * 1024;        // 1 MB
		private const int maxSmallContentSize = 65536;
		private const int SecondsToReceive = 60;		// How long a client can stop receiving, when the connection is being closed.
		internal const long MaxEntitySize = 10L * 1024 * 1024 * 1024;   // 10 GB

		private readonly object synchObj = new object();
		private Guid id = Guid.NewGuid();
		private MemoryStream headerStream = null;
		private Stream dataStream = null;							// Receives small HTTP/1.x content.
		private HttpRequest request = null;							// Receives other HTTP/1.x content.
		private TransferEncoding transferEncoding = null;
		private readonly HttpServer server;
		private BinaryTcpClient client;
		private HttpRequestHeader header = null;
		private TaskCompletionSource<bool> http1Responded = null;	// Response to the HTTP/1.x request being processed.
		private WebSocket webSocket = null;
		private Encoding rxEncoding = null;
		private HTTP2.BinaryReader reader = null;
		private byte b1 = 0;
		private byte b2 = 0;
		private byte b3 = 0;
		private readonly bool encrypted;
		private readonly int port;
		private bool disposed = false;
		private bool rxText = false;

		// HTTP/2
		private int http2State = 0;
		private int http2FrameLength = 0;
		private int http2StreamId = 0;
		private int http2LastCreatedStreamId = 0;
		private int http2LastPermittedStreamId = int.MaxValue;
		private int http2FramePos = 0;
		private int http2BuildingHeadersOnStream = 0;
		private Http2Stream http2RejectedStream = null;     // Decodes a header block that has been rejected.
		private Http2Error http2RejectedCode = Http2Error.NoError;
		private string http2RejectedReason = null;
		private int http2InitialMaxFrameSize = int.MaxValue;
		private readonly Profiler http2Profiler;
		private readonly bool http2Profiling;
		private readonly IWebApplicationFirewall webApplicationFirewall;
		private FrameType http2FrameType = 0;
		private ConnectionSettings localSettings = null;
		private ConnectionSettings remoteSettings = null;
		private FlowControlConnection flowControl = null;
		private HeaderReader http2HeaderReader = null;
		private HeaderWriter http2HeaderWriter = null;
		private Dictionary<int, PrioritySettings> rfc9218PrioritySettings = null;
		private Dictionary<int, WebSocket> http2WebSockets = null;	// Web-sockets, by stream ID.
		private int http2DataReceived = 0;                          // Size of DATA frames the client has not been permitted to replace yet.
		private byte http2FrameFlags = 0;
		private byte[] http2Frame = null;
		private bool http1 = true;

		internal ConnectionSettings LocalSettings => this.localSettings;
		internal ConnectionSettings RemoteSettings => this.remoteSettings;
		internal HeaderReader HttpHeaderReader => this.http2HeaderReader;
		internal HeaderWriter HttpHeaderWriter => this.http2HeaderWriter;

		internal HttpClientConnection(HttpServer Server, BinaryTcpClient Client,
			bool Encrypted, int Port, bool Profiler, params ISniffer[] Sniffers)
			: base(false, Sniffers)
		{
			this.server = Server;
			this.client = Client;
			this.encrypted = Encrypted;
			this.port = Port;

			this.webApplicationFirewall = Server.WebApplicationFirewall;

			if (this.http2Profiling = Profiler)
			{
				this.http2Profiler = new Profiler();
				this.http2Profiler.Start();
			}

			this.client.OnDisconnected += this.Client_OnDisconnected;
			this.client.OnError += this.Client_OnError;
			this.client.OnReceived += this.Client_OnReceivedHttp1;
		}

		private Task<bool> Client_OnReceivedHttp1(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			this.server.DataReceived(Count);

			if (this.header is null)
				return this.BinaryHeader1Received(ConstantBuffer, Buffer, Offset, Count);
			else
				return this.BinaryData1Received(ConstantBuffer, Buffer, Offset, Count);
		}

		private async Task<bool> BinaryHeader1Received(bool ConstantBuffer, byte[] Data, int Offset, int NrRead)
		{
			string Header;
			int i, c;
			byte b;

			if (!(this.http1Responded is null))
			{
				// Responses are sent in the order the requests are received (RFC 9112, §9.3.2). The next request is read
				// when the previous request has been responded to.

				bool KeepOpen = await this.http1Responded.Task;
				this.http1Responded = null;

				if (!KeepOpen)
					return false;
			}

			if (this.disposed)
				return false;	// The connection was closed after the previous request.

			c = Offset + NrRead;	// End of the received bytes. A request can start after the start of the buffer (pipelining).

			for (i = Offset; i < c; i++)
			{
				b = Data[i];

				if (this.b1 == CR && this.b2 == LF && this.b3 == CR && b == LF) // RFC 2616, §2.2
				{
					if (this.headerStream is null)
						Header = InternetContent.ISO_8859_1.GetString(Data, Offset, i - Offset - 3);
					else
					{
						this.headerStream.Write(Data, Offset, i - Offset - 3);

						Header = InternetContent.ISO_8859_1.GetString(this.headerStream.ToArray(), 0, (int)this.headerStream.Position);
						this.headerStream = null;
					}
				}
				else if (this.b3 == LF && b == LF)  // RFC 2616, §19.3
				{
					if (this.headerStream is null)
						Header = InternetContent.ISO_8859_1.GetString(Data, Offset, i - Offset - 1);
					else
					{
						this.headerStream.Write(Data, Offset, i - Offset - 1);
						Header = InternetContent.ISO_8859_1.GetString(this.headerStream.ToArray(), 0, (int)this.headerStream.Position);
						this.headerStream = null;
					}
				}
				else
				{
					this.b1 = this.b2;
					this.b2 = this.b3;
					this.b3 = b;
					continue;
				}

				this.header = new HttpRequestHeader(Header, this.server.VanityResources, this.encrypted ? "https" : "http");

				if (this.HasSniffers)
				{
					this.ReceiveText(Header);

					HttpFieldContentType ContentType = this.header.ContentType;
					if (ContentType is null)
						this.rxText = false;
					else
					{
						if (!string.IsNullOrEmpty(ContentType.CharacterSet))
						{
							this.rxText = true;
							this.rxEncoding = ContentType.Encoding;
						}
						else
						{
							if (IsSniffableTextType(ContentType.Value))
							{
								this.rxText = true;
								this.rxEncoding = Encoding.UTF8;
							}
							else
								this.rxText = false;
						}
					}
				}

				if (this.header.HttpVersion < 0)
				{
					await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Invalid connection preface", null);
					return false;
				}
				else if (this.header.HttpVersion < 1)
				{
					await this.SendResponse(null, null, new HttpException(505, "HTTP Version Not Supported",
						"At least HTTP Version 1.0 is required."), this.http1);
					return !this.http1; // Closes only if HTTP 1 or 1.1
				}

				if (!(this.header.ContentLength is null) && (this.header.ContentLength.ContentLength > MaxEntitySize))
				{
					await this.SendResponse(null, null, new HttpException(413, "Content Too Large", "Content larger than maximum entity size."), this.http1);
					return !this.http1; // Closes only if HTTP 1 or 1.1
				}

				if (string.IsNullOrEmpty(this.header.Method))
				{
					await this.SendResponse(null, null, new HttpException(405, "Method Not Allowed", "Empty method."), this.http1);
					return !this.http1; // Closes only if HTTP 1 or 1.1
				}

				foreach (char ch in this.header.Method)
				{
					if (!((ch >= 'A' && ch <= 'Z') || ch == '-' || ch == '_'))
					{
						await this.SendResponse(null, null, new HttpException(405, "Method Not Allowed", "Invalid method."), this.http1);
						return !this.http1; // Closes only if HTTP 1 or 1.1
					}
				}

				if (this.header.Method == "PRI" && this.server.Http2Enabled)
				{
					this.client.OnReceivedReset(this.Client_OnReceivedHttp2Init);

					this.localSettings = new ConnectionSettings(
						this.server.Http2InitialStreamWindowSize,
						this.server.Http2MaxFrameSize,
						this.server.Http2MaxConcurrentStreams,
						this.server.Http2HeaderTableSize,
						this.server.Http2EnablePush,
						this.server.Http2NoRfc7540Priorities);

					if (i + 1 < c)
						return await this.Client_OnReceivedHttp2Init(null, ConstantBuffer, Data, i + 1, c - i - 1);
					else
						return true;
				}
				else
				{
					if (!(this.header.Upgrade is null) &&
						this.header.Upgrade.Value == "h2c" &&
						this.server.Http2Enabled &&
						HttpRequestHeader.HasOption(this.header.Connection?.Value, "Upgrade") &&
						this.header.TryGetHeaderField("HTTP2-Settings", out HttpField Http2Settings))
					{
						try
						{
							byte[] Bin = Convert.FromBase64String(Http2Settings.Value);
							ConnectionSettings Settings = null;

							if (ConnectionSettings.TryParse(true, Bin, ref Settings))
							{
								this.remoteSettings = Settings;
								this.http2InitialMaxFrameSize = this.remoteSettings.MaxFrameSize;
								this.localSettings = new ConnectionSettings(
									this.server.Http2InitialStreamWindowSize,
									this.server.Http2MaxFrameSize,
									this.server.Http2MaxConcurrentStreams,
									this.server.Http2HeaderTableSize,
									this.server.Http2EnablePush && this.remoteSettings.EnablePush,
									this.server.Http2NoRfc7540Priorities || this.remoteSettings.NoRfc7540Priorities);

								this.client.OnReceivedReset(this.Client_OnReceivedHttp2Live);

								if (this.localSettings.NoRfc7540Priorities)
									this.flowControl = new FlowControlRfc9218(this.localSettings, this.remoteSettings, this, this.http2Profiler);
								else
									this.flowControl = new FlowControlRfc7540(this.localSettings, this.remoteSettings, this, this.http2Profiler);

								this.http1 = false;

								using (HttpResponse Response = new HttpResponse(this.client, this, this.server, null)
								{
									StatusCode = 101,
									StatusMessage = "Switching Protocols",
									ContentLength = null,
									ContentType = null,
									ContentLanguage = null
								})
								{
									Response.SetHeader("Upgrade", "h2c");
									Response.SetHeader("Connection", "Upgrade");

									await Response.SendResponse();
								}

								if (i + 1 < c)
									return await this.Client_OnReceivedHttp2Live(null, ConstantBuffer, Data, i + 1, c - i - 1);
								else
									return true;
							}
						}
						catch (Exception)
						{
							// Ignore
						}
					}

					if (i + 1 < c)
					{
						// Without Content-Length and Transfer-Encoding, the request has no content (RFC 9112, §6.3), and the
						// bytes that follow are the next request (pipelining, RFC 9112, §9.3.2).

						if (this.header.ContentLength is null && this.header.TransferEncoding is null)
						{
							if (!await this.RequestReceived(false))
								return false;

							return await this.BinaryHeader1Received(ConstantBuffer, Data, i + 1, c - i - 1);
						}
						else
							return await this.BinaryData1Received(ConstantBuffer, Data, i + 1, c - i - 1);
					}

					if (!this.header.HasMessageBody)
						return await this.RequestReceived(false);

					return true;
				}
			}

			if (this.headerStream is null)
				this.headerStream = new MemoryStream();

			this.headerStream.Write(Data, Offset, NrRead);

			if (this.headerStream.Position < MaxHeaderSize)
				return true;
			else
			{
				if (this.HasSniffers)
				{
					int d = (int)this.headerStream.Position;
					byte[] Data2 = new byte[d];
					this.headerStream.Position = 0;
					await this.headerStream.ReadAllAsync(Data2, 0, d);
					this.ReceiveBinary(true, Data2);
				}

				await this.SendResponse(null, null, new HttpException(431, "Request Header Fields Too Large",
					"Max Header Size: " + MaxHeaderSize.ToString()), this.http1);
				return !this.http1; // Closes only if HTTP 1 or 1.1
			}
		}

		private async Task<bool> BinaryData1Received(bool ConstantBuffer, byte[] Data, int Offset, int NrRead)
		{
			if (this.transferEncoding is null)
			{
				bool IsText = false;

				if (this.HasSniffers)
					IsText = IsSniffableTextType(this.header.ContentType?.Value);

				HttpFieldTransferEncoding TransferEncoding = this.header.TransferEncoding;
				if (!(TransferEncoding is null))
				{
					if (TransferEncoding.Value == "chunked")
					{
						if (this.request is null)
							this.request = this.CreateRequest(this.header, null);

						this.transferEncoding = new ChunkedTransferEncoding(new BinaryOutputStream(this.request.GetContentStream()), null, IsText, null);
					}
					else
					{
						await this.SendResponse(null, null, new HttpException(NotImplementedException.Code,
							NotImplementedException.StatusMessage, "Transfer encoding not implemented."), this.http1);
						return !this.http1; // Closes only if HTTP 1 or 1.1
					}
				}
				else
				{
					HttpFieldContentLength ContentLength = this.header.ContentLength;
					if (!(ContentLength is null))
					{
						long l = ContentLength.ContentLength;
						if (l < 0)
						{
							await this.SendResponse(null, null, new HttpException(BadRequestException.Code,
								BadRequestException.StatusMessage, "Negative content lengths invalid."), this.http1);
							return !this.http1; // Closes only if HTTP 1 or 1.1
						}

						Stream Content;

						if (l <= maxSmallContentSize && l <= this.server.MaxAnonymousContentSize && this.request is null)
							Content = this.dataStream = new MemoryStream((int)l);
						else
						{
							if (this.request is null)
								this.request = this.CreateRequest(this.header, null);

							Content = this.request.GetContentStream();
						}

						this.transferEncoding = new ContentLengthEncoding(new BinaryOutputStream(Content), l, null, IsText, null);
					}
					else
					{
						await this.SendResponse(null, null, new HttpException(411, "Length Required",
							"Content Length required."), this.http1);
						return !this.http1; // Closes only if HTTP 1 or 1.1
					}
				}
			}

			ulong DecodingResponse = await this.transferEncoding.DecodeAsync(ConstantBuffer, Data, Offset, NrRead);
			int NrAccepted = (int)DecodingResponse;
			bool Complete = (DecodingResponse & 0x100000000) != 0;

			if (this.HasSniffers)
			{
				if (this.rxText)
					this.ReceiveText(this.rxEncoding.GetString(Data, Offset, NrAccepted));
				else
					this.ReceiveBinary(false, Data, Offset, NrAccepted);
			}

			if (Complete)
			{
				if (this.transferEncoding.InvalidEncoding)
				{
					await this.SendResponse(null, null, new HttpException(BadRequestException.Code,
						BadRequestException.StatusMessage, "Invalid transfer encoding."), this.http1);
					return !this.http1; // Closes only if HTTP 1 or 1.1
				}
				else if (this.transferEncoding.TransferError)
				{
					await this.SendResponse(null, null, new HttpException(InternalServerErrorException.Code,
						InternalServerErrorException.StatusMessage, "Unable to transfer content to resource."), this.http1);
					return !this.http1; // Closes only if HTTP 1 or 1.1
				}
				else
				{
					Offset += NrAccepted;
					NrRead -= NrAccepted;

					if (!await this.RequestReceived(true))
						return false;

					if (NrRead > 0)
						return await this.BinaryHeader1Received(ConstantBuffer, Data, Offset, NrRead);
					else
						return true;
				}
			}
			else if (this.request?.ContentSize > MaxEntitySize)
			{
				this.request?.Dispose();
				this.request = null;

				await this.SendResponse(null, null, new HttpException(413, "Request Entity Too Large",
					"Maximum Entity Size: " + MaxEntitySize.ToString()), this.http1);
				return !this.http1; // Closes only if HTTP 1 or 1.1
			}
			else
				return true;
		}

		private async Task<bool> Client_OnReceivedHttp2Init(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			if (!(Sender is null))
				this.server.DataReceived(Count);

			int i, c;
			byte b;

			c = Offset + Count;

			for (i = Offset; i < c; i++)
			{
				b = Buffer[i];

				if (b != http2Preface[this.localSettings.InitStep++])
				{
					if (this.HasSniffers && i > Offset)
						this.ReceiveText(InternetContent.ISO_8859_1.GetString(Buffer, Offset, i - Offset));

					await this.SendResponse(null, null, new HttpException(405, "Method Not Allowed",
						"Invalid HTTP/2 connection preface."), this.http1);
					return !this.http1;	// Closes only if HTTP 1 or 1.1
				}

				if (this.localSettings.InitStep == 6)
				{
					this.client.OnReceivedReset(this.Client_OnReceivedHttp2Live);

					if (this.HasSniffers)
						this.ReceiveText("\r\nSM\r\n");

					if (i + 1 < c)
						return await this.Client_OnReceivedHttp2Live(null, ConstantBuffer, Buffer, i + 1, c - i - 1);
					else
					{
						if (!this.localSettings.AcknowledgedOrSent)
						{
							this.localSettings.AcknowledgedOrSent = true;

							StringBuilder sb = this.HasSniffers ? new StringBuilder() : null;

							if (!await this.SendHttp2Frame(FrameType.Settings, 0, false, 0, null, this.localSettings.ToArray(sb)))
							{
								await this.DisposeAsync();
								return false;
							}

							if (!(sb is null))
								this.TransmitText(sb.ToString().Trim());
						}

						return true;
					}
				}
			}

			return true;
		}

		private static readonly char[] http2Preface = new char[] { 'S', 'M', '\r', '\n', '\r', '\n' };

		private async Task<bool> Client_OnReceivedHttp2Live(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			if (!(Sender is null))
				this.server.DataReceived(Count);

			if (this.HasSniffers)
				this.ReceiveBinary(ConstantBuffer, Buffer, Offset, Count);

			if (await this.ProcessHttp2Data(ConstantBuffer, Buffer, Offset, Count))
				return true;

			await this.DisposeAsync();	// Nothing more is read from the connection, so it would not be noticed when the client disconnects.
			return false;
		}

		private async Task<bool> ProcessHttp2Data(bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			int End = Offset + Count;
			int i;
			bool FramesProcessed = false;

			while (Offset < End)
			{
				switch (this.http2State)
				{
					case 0: // Frame length MSB
						if (End - Offset >= 9)  // Entire header in buffer
						{
							this.http2FrameLength = Buffer[Offset++];
							this.http2FrameLength <<= 8;
							this.http2FrameLength |= Buffer[Offset++];
							this.http2FrameLength <<= 8;
							this.http2FrameLength |= Buffer[Offset++];

							this.http2FrameType = (FrameType)Buffer[Offset++];
							this.http2FrameFlags = Buffer[Offset++];

							this.http2StreamId = Buffer[Offset++] & 127;
							this.http2StreamId <<= 8;
							this.http2StreamId |= Buffer[Offset++];
							this.http2StreamId <<= 8;
							this.http2StreamId |= Buffer[Offset++];
							this.http2StreamId <<= 8;
							this.http2StreamId |= Buffer[Offset++];

							if (this.http2FrameLength == 0)
							{
								if (!await this.ProcessHttp2Frame(true, emptyFrame, 0, 0))
									return false;

								FramesProcessed = true;
							}
							else
							{
								if (this.http2FrameLength > this.localSettings.MaxFrameSize)
									this.http2State = 10;
								else
								{
									i = End - Offset;
									if (i > 0)
									{
										i = Math.Min(i, this.http2FrameLength);

										if (i >= this.http2FrameLength)
										{
											if (!await this.ProcessHttp2Frame(ConstantBuffer, Buffer, Offset, i))
												return false;

											Offset += i;
											FramesProcessed = true;
										}
										else
										{
											if (this.http2Frame is null)
												this.http2Frame = new byte[this.localSettings.MaxFrameSize];

											System.Buffer.BlockCopy(Buffer, Offset, this.http2Frame, 0, i);
											Offset += i;
											this.http2FramePos = i;
											this.http2State = 9;
										}
									}
									else
									{
										if (this.http2Frame is null)
											this.http2Frame = new byte[this.localSettings.MaxFrameSize];

										this.http2State = 9;
										this.http2FramePos = 0;
									}
								}
							}
						}
						else
						{
							this.http2FrameLength = Buffer[Offset++];
							this.http2State++;
						}
						break;

					case 1: // Frame length, bytes 2 & 3
					case 2:
						this.http2FrameLength <<= 8;
						this.http2FrameLength |= Buffer[Offset++];
						this.http2State++;
						break;

					case 3: // Frame type
						this.http2FrameType = (FrameType)Buffer[Offset++];
						this.http2State++;
						break;

					case 4: // Frame flags
						this.http2FrameFlags = Buffer[Offset++];
						this.http2State++;
						break;

					case 5: // Stream ID, MSB
						this.http2StreamId = Buffer[Offset++] & 127;
						this.http2State++;
						break;

					case 6: // Stream ID, bytes 2 & 3
					case 7:
						this.http2StreamId <<= 8;
						this.http2StreamId |= Buffer[Offset++];
						this.http2State++;
						break;

					case 8: // Stream ID, byte 4
						this.http2StreamId <<= 8;
						this.http2StreamId |= Buffer[Offset++];

						if (this.http2FrameLength == 0)
						{
							this.http2State = 0;
							if (!await this.ProcessHttp2Frame(true, emptyFrame, 0, 0))
								return false;

							FramesProcessed = true;
						}
						else
						{
							if (this.http2FrameLength > this.localSettings.MaxFrameSize)
								this.http2State += 2;
							else
							{
								i = End - Offset;
								if (i > 0)
								{
									i = Math.Min(i, this.http2FrameLength);

									if (i >= this.http2FrameLength)
									{
										if (!await this.ProcessHttp2Frame(ConstantBuffer, Buffer, Offset, i))
											return false;

										Offset += i;
										FramesProcessed = true;
										this.http2State = 0;
									}
									else
									{
										if (this.http2Frame is null)
											this.http2Frame = new byte[this.localSettings.MaxFrameSize];

										System.Buffer.BlockCopy(Buffer, Offset, this.http2Frame, 0, i);
										Offset += i;
										this.http2FramePos = i;
										this.http2State++;
									}
								}
								else
								{
									if (this.http2Frame is null)
										this.http2Frame = new byte[this.localSettings.MaxFrameSize];

									this.http2State++;
									this.http2FramePos = 0;
								}
							}
						}
						break;

					case 9: // Frame payload
						i = Math.Min(End - Offset, this.http2FrameLength - this.http2FramePos);
						System.Buffer.BlockCopy(Buffer, Offset, this.http2Frame, this.http2FramePos, i);
						Offset += i;
						this.http2FramePos += i;

						if (this.http2FramePos >= this.http2FrameLength)
						{
							this.http2State = 0;

							if (!await this.ProcessHttp2Frame(false, this.http2Frame, 0, this.http2FramePos))
								return false;

							FramesProcessed = true;
						}
						break;

					case 10:    // Skip Frame payload and return error.
						i = Math.Min(End - Offset, this.http2FrameLength - this.http2FramePos);
						Offset += i;
						this.http2FramePos += i;

						if (this.http2FramePos >= this.http2FrameLength)
						{
							this.http2State = 0;

							if (!await this.ReturnHttp2Error(Http2Error.FrameSizeError, 0, "Frame too large.", null))
								return false;
						}
						break;

					default:
						return false;
				}
			}

			if (FramesProcessed)
				return await this.SendPendingWindowUpdates();
			else
				return true;
		}

		private Task<bool> Client_OnReceivedWebSocket(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			this.server.DataReceived(Count);

			return this.webSocket?.WebSocketDataReceived(ConstantBuffer, Buffer, Offset, Count) ?? Task.FromResult(false);
		}

		private Task<bool> Client_OnReceivedClosed(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			this.server.DataReceived(Count);

			return Task.FromResult(false);
		}

		private Task Client_OnError(object Sender, Exception Exception)
		{
			return this.DisposeAsync();
		}

		private Task Client_OnDisconnected(object Sender, EventArgs e)
		{
			return this.DisposeAsync();
		}

		/// <summary>
		/// Closes the connection and disposes of all resources.
		/// </summary>
		[Obsolete("Use the DisposeAsync() method.")]
		public void Dispose()
		{
			this.DisposeAsync().Wait();
		}

		/// <summary>
		/// Closes the connection and disposes of all resources.
		/// </summary>
		public async Task DisposeAsync()
		{
			WebSocket[] WebSockets;

			lock (this.synchObj)
			{
				if (this.disposed)
					return;

				this.disposed = true;
				WebSockets = this.GetWebSocketsLocked(0);
			}

			this.http2Profiler?.Stop();

			this.headerStream?.Dispose();
			this.headerStream = null;

			this.dataStream?.Dispose();
			this.dataStream = null;

			this.request?.Dispose();
			this.request = null;

			this.CloseClient();

			this.http1Responded?.TrySetResult(false);

			await this.server.Remove(this);

			this.flowControl?.Dispose();
			this.flowControl = null;

			await EndWebSockets(WebSockets);

			this.webSocket = null;
		}

		/// <summary>
		/// Closes the connection to the client, when everything has been sent. A client that does not receive it, could otherwise keep the
		/// connection open, and what is being sent in the memory of the server. The connection is therefore closed anyway, if nothing has been
		/// sent for a while.
		/// </summary>
		private void CloseClient()
		{
			BinaryTcpClient Client = this.client;
			this.client = null;

			if (!(Client is null))
			{
				Client.DisposeWhenDone();

				Task _ = CloseIfNotReceived(Client);
			}
		}

		private static async Task CloseIfNotReceived(BinaryTcpClient Client)
		{
			try
			{
				int QueueSize = Client.OutputQueueSize;
				int Seconds = 0;

				while (Seconds < SecondsToReceive)
				{
					await Task.Delay(1000);

					if (!Client.Connected)
						return;

					int NewQueueSize = Client.OutputQueueSize;

					if (NewQueueSize == QueueSize)
						Seconds++;
					else
					{
						QueueSize = NewQueueSize;
						Seconds = 0;
					}
				}

				await Client.DisposeAsync();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Closes the connection, if the client has not received something after a while, that has to be sent before a stream can be ended.
		/// Nothing else can be sent on the connection then, and what is being sent would remain in memory, as long as the client keeps the
		/// connection open.
		/// </summary>
		/// <param name="IsSending">If it is still being sent.</param>
		internal async Task CloseIfNotReceived(Func<bool> IsSending)
		{
			try
			{
				for (int i = 0; i < SecondsToReceive; i++)
				{
					await Task.Delay(1000);

					if (!IsSending())
						return;
				}

				await this.ResetConnection();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Gets the web-sockets of the connection.
		/// </summary>
		/// <param name="LastStreamId">Only web-sockets on HTTP/2 streams with a higher ID than this are returned. If 0, all are returned.</param>
		/// <returns>Array of web-sockets.</returns>
		private WebSocket[] GetWebSocketsLocked(int LastStreamId)
		{
			List<WebSocket> Result = new List<WebSocket>();

			if (LastStreamId == 0 && !(this.webSocket is null))
				Result.Add(this.webSocket);

			if (!(this.http2WebSockets is null))
			{
				foreach (KeyValuePair<int, WebSocket> P in this.http2WebSockets)
				{
					if (P.Key > LastStreamId)
						Result.Add(P.Value);
				}
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Ends web-sockets whose HTTP/2 streams have been removed.
		/// </summary>
		/// <param name="LastStreamId">Web-sockets on streams with a higher ID than this are ended.</param>
		private void EndWebSockets(int LastStreamId)
		{
			WebSocket[] WebSockets;

			lock (this.synchObj)
			{
				if (this.http2WebSockets is null)
					return;

				WebSockets = this.GetWebSocketsLocked(LastStreamId);
			}

			Task.Run(() => EndWebSockets(WebSockets));
		}

		/// <summary>
		/// Ends web-sockets, when their client has disconnected.
		/// </summary>
		/// <param name="WebSockets">Web-sockets.</param>
		private static Task EndWebSockets(WebSocket[] WebSockets)
		{
			int i, c = WebSockets.Length;

			if (c == 0)
				return Task.CompletedTask;
			else if (c == 1)
				return WebSockets[0].ReceptionEnded(true);

			Task[] Tasks = new Task[c];

			for (i = 0; i < c; i++)
			{
				WebSocket Socket = WebSockets[i];
				Tasks[i] = Task.Run(() => Socket.ReceptionEnded(true));
			}

			return Task.WhenAll(Tasks);
		}

		internal Guid Id => this.id;
		internal HttpServer Server => this.server;
		internal bool Disposed => this.disposed;
		internal BinaryTcpClient Client => this.client;
		internal bool Encrypted => this.encrypted;
		internal int Port => this.port;
		internal IFlowControl FlowControl => this.flowControl;
		internal Profiler Http2Profiler => this.http2Profiler;

#if INFO_IN_SNIFFERS
		private static void AppendFlags(FrameType Type, byte Flags, StringBuilder sb)
		{
			switch (Type)
			{
				case FrameType.Data:
					if ((Flags & 1) != 0)
						sb.Append(", End Stream");

					if ((Flags & 8) != 0)
						sb.Append(", Padded");
					break;

				case FrameType.Headers:
				case FrameType.Continuation:
					if ((Flags & 1) != 0)
						sb.Append(", End Stream");

					if ((Flags & 4) != 0)
						sb.Append(", End Headers");

					if ((Flags & 8) != 0)
						sb.Append(", Padded");

					if ((Flags & 32) != 0)
						sb.Append(", Priority");
					break;

				case FrameType.ResetStream:
					break;

				case FrameType.Settings:
					if ((Flags & 1) != 0)
						sb.Append(", ACK");
					break;

				case FrameType.Ping:
					if ((Flags & 1) != 0)
						sb.Append(", ACK");
					break;

				case FrameType.Priority:
				case FrameType.WindowUpdate:
				case FrameType.PriorityUpdate:
				case FrameType.GoAway:
					// No flags.
					break;

				case FrameType.PushPromise:
				// TODO: process frame and return response.
				default:
					sb.Append(", Flags ");
					sb.Append(Flags.ToString("X2"));
					break;
			}
		}
#endif

		private static readonly byte[] emptyFrame = Array.Empty<byte>();

		private async Task<bool> ProcessHttp2Frame(bool ConstantBuffer, byte[] FramePayload, int Offset, int Count)
		{
			ProfilerThread StreamThread = null;

			try
			{
#if INFO_IN_SNIFFERS
				StringBuilder sb = null;
#else
				StringBuilder sb;
#endif

#if INFO_IN_SNIFFERS
				if (this.HasSniffers)
				{
					sb = new StringBuilder();

					if (this.http2StreamId > this.http2LastPermittedStreamId)
						sb.Append("Ignoring: ");
					else
						sb.Append("RX: ");

					sb.Append(this.http2FrameType.ToString());
					AppendFlags(this.http2FrameType, this.http2FrameFlags, sb);
					sb.Append(", Stream ");
					sb.Append(this.http2StreamId.ToString());
					sb.Append(", Size ");
					sb.Append(this.http2FrameLength.ToString());
					sb.Append(" bytes");

					if (this.http2FrameType != FrameType.Data && this.http2FrameType != FrameType.WindowUpdate)
						this.Information(sb.ToString());
				}
#endif
				if (this.http2Profiling)
				{
					string s = this.http2StreamId.ToString();

					StreamThread = this.http2Profiler.TryGetThread(s);

					if (StreamThread is null && this.http2FrameType != FrameType.ResetStream)
						StreamThread = this.CreateProfilerThread(this.http2StreamId);
				}

				if (this.http2FrameType == FrameType.Data)
					this.http2DataReceived += Count;    // Also if ignored, or with padding (RFC 9113, §6.9).

				if (this.http2StreamId > this.http2LastPermittedStreamId)
				{
					StreamThread?.Event("Ignored", "Stream ID higher than permitted.");
					return true;
				}

				if (this.reader is null)
					this.reader = new HTTP2.BinaryReader(ConstantBuffer, FramePayload, Offset, Count);
				else
					this.reader.Reset(ConstantBuffer, FramePayload, Offset, Count);

				if (this.http2BuildingHeadersOnStream > 0 && this.http2FrameType != FrameType.Continuation)
					return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Expected continuation frame.", StreamThread);

				switch (this.http2FrameType)
				{
					case FrameType.Data:
						if (this.http2StreamId == 0)
						{
#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
								this.Information(sb.ToString());
#endif
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream is 0", StreamThread);
						}

						if (!this.flowControl.TryGetStream(this.http2StreamId, out Http2Stream Stream))
						{
#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
								this.Information(sb.ToString());
#endif
							if (Count == 0 && (this.http2FrameFlags & 1) != 0 && this.flowControl.HasBeenRemoved(this.http2StreamId))
								break;	// The client ends its part of a stream the server has ended already.

							if (this.http2StreamId <= this.http2LastCreatedStreamId)
								return await this.ReturnHttp2Error(Http2Error.StreamClosed, this.http2StreamId, "Stream no longer under flow control.", StreamThread);
							else
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream not under flow control.", StreamThread);
						}

						if (Stream.State != StreamState.Open && Stream.State != StreamState.HalfClosedLocal)
						{
#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
								this.Information(sb.ToString());
#endif
							return await this.ReturnHttp2Error(Http2Error.StreamClosed, this.http2StreamId, "Stream state is " + Stream.State.ToString(), StreamThread);
						}

						bool EndStream = (this.http2FrameFlags & 1) != 0;
						bool Padded = (this.http2FrameFlags & 8) != 0;
						byte PaddingLen = Padded ? this.reader.NextByte() : (byte)0;

						int DataSize = this.reader.BytesLeft - PaddingLen;
						if (DataSize < 0)
						{
#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
								this.Information(sb.ToString());
#endif
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Padding length larger than available data.", StreamThread);
						}

#if INFO_IN_SNIFFERS
						if (this.HasSniffers)
						{
							sb.Append(" (total received: ");
							sb.Append((Stream.DataBytesReceived + DataSize).ToString());
							sb.Append(')');

							this.Information(sb.ToString());
						}
#endif
						if (Count > 0)
						{
							if (!await Stream.DataReceived(this.reader.ConstantBuffer, this.reader.Buffer, this.reader.Position, DataSize, Count - DataSize))
								return await this.ReturnHttp2Error(Http2Error.EnhanceYourCalm, this.http2StreamId, "Not sufficient resources available in stream.", StreamThread);

							if (Stream.DataBytesReceived > (Stream.ContentLength ?? long.MaxValue))
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, this.http2StreamId, "Data exceeds Content-Length.", StreamThread);

							if (Stream.DataBytesReceived > MaxEntitySize && !Stream.ConnectReceived)
							{
								Stream.State = StreamState.Closed;
								return await this.ReturnHttp2Error(Http2Error.EnhanceYourCalm, this.http2StreamId, "Content larger than maximum entity size.", StreamThread);
							}
						}

						if (EndStream)
						{
							Stream.ClientEnded();

							if (!Stream.ConnectReceived)
							{
								if (this.http2HeaderWriter is null)
								{
									this.http2HeaderWriter = new HeaderWriter(this.localSettings.HeaderTableSize,
										this.localSettings.HeaderTableSize);
								}

								if (!await this.RequestReceived(Stream))
									return false;
							}
						}
						break;

					case FrameType.Headers:
					case FrameType.Continuation:
						if (this.http2StreamId == 0)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream is 0", StreamThread);

						if ((this.http2StreamId & 1) == 0)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Client can only use odd numbered stream IDs.", StreamThread);

						bool StreamCreated = false;
						bool ResetHeader = true;

						if (this.http2FrameType == FrameType.Headers)
						{
							if (this.http2BuildingHeadersOnStream != 0)
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Headers for stream " + this.http2BuildingHeadersOnStream.ToString() + " not ended.", StreamThread);

							if (!(this.flowControl?.TryGetStream(this.http2StreamId, out Stream) ?? false))
							{
								if (this.http2StreamId < this.http2LastCreatedStreamId)
									return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream no longer under flow control.", StreamThread);
								else if (this.http2StreamId == this.http2LastCreatedStreamId || this.flowControl is null)
									return await this.ReturnHttp2Error(Http2Error.StreamClosed, 0, "Stream no longer under flow control.", StreamThread);

								Stream = new Http2Stream(this.http2StreamId, this, StreamThread);
								StreamCreated = true;
								this.http2BuildingHeadersOnStream = this.http2StreamId;
							}
						}
						else
						{
							if (this.http2StreamId != this.http2BuildingHeadersOnStream)
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Building headers on stream " + this.http2BuildingHeadersOnStream.ToString(), StreamThread);

							if (!(this.http2RejectedStream is null))
								Stream = this.http2RejectedStream;
							else if (!this.flowControl.TryGetStream(this.http2StreamId, out Stream))
								return await this.ReturnHttp2Error(Http2Error.StreamClosed, 0, "Stream not under flow control.", StreamThread);
						}

						if (Stream.State == StreamState.Idle)
							Stream.State = StreamState.Open;
						else if (Stream.State == StreamState.Open)
							ResetHeader = false;
						else if (this.http2FrameType != FrameType.Continuation)
							Stream = this.RejectHeaders(Http2Error.StreamClosed, "Stream state: " + Stream.State.ToString());
						else if (Stream.State != StreamState.HalfClosedRemote)
							return await this.ReturnHttp2Error(Http2Error.StreamClosed, 0, "Stream state: " + Stream.State.ToString(), StreamThread);

						string s;
						bool EndHeaders = (this.http2FrameFlags & 4) != 0;
						uint StreamIdDependency = 0;    // Root
						byte Weight = 15;               // Default weight (16, sent as 15), §5.3.5 RFC 7540
						bool Priority = false;
						bool Exclusive = false;

						EndStream = (this.http2FrameFlags & 1) != 0;

						if (this.http2FrameType == FrameType.Headers)
						{
							Priority = (this.http2FrameFlags & 32) != 0;
							Padded = (this.http2FrameFlags & 8) != 0;
							PaddingLen = Padded ? this.reader.NextByte() : (byte)0;

							if (Priority)
							{
								StreamIdDependency = this.reader.NextUInt32();

								Exclusive = (StreamIdDependency & 0x80000000) != 0;
								StreamIdDependency &= 0x7fffffff;
								Weight = this.reader.NextByte();
#if INFO_IN_SNIFFERS
								if (this.HasSniffers)
								{
									sb.Clear();
									sb.Append("Stream ");
									sb.Append(this.http2StreamId.ToString());
									sb.Append(" priority: Dependency: ");
									sb.Append(StreamIdDependency.ToString());
									sb.Append(", Exclusive: ");
									sb.Append(Exclusive.ToString());
									sb.Append(", Weight: ");
									sb.Append(Weight.ToString());

									this.Information(sb.ToString());
								}
#endif
								if (StreamIdDependency == this.http2StreamId && this.http2RejectedStream is null)
									Stream = this.RejectHeaders(Http2Error.ProtocolError, "Dependency unto itself prohibited.");
							}
						}
						else
							PaddingLen = 0;

						int HeaderSize = this.reader.BytesLeft - PaddingLen;
						if (HeaderSize < 0)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Padding length larger than available data in frame.", StreamThread);

						if (!(this.http2RejectedStream is null))
						{
							// Only the header block is processed.
						}
						else if (StreamCreated)
						{
							int OutputWindow = this.flowControl.AddStream(Stream, Weight, (int)StreamIdDependency, Exclusive);
							if (OutputWindow < 0)
								Stream = this.RejectHeaders(Http2Error.RefusedStream, "Too many streams open.");
							else
								this.http2LastCreatedStreamId = this.http2StreamId;

#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
							{
								sb.Clear();
								sb.Append("Stream ");
								sb.Append(this.http2StreamId);
								sb.Append(" created. (Window input/output size: ");
								sb.Append(Stream.DataInputWindowSize.ToString());
								sb.Append('/');
								sb.Append(OutputWindow.ToString());
								sb.Append(')');

								this.Information(sb.ToString());
							}
#endif
						}
						else
						{
							if (Priority && this.flowControl is FlowControlRfc7540 FlowControlRfc7540_2)
								FlowControlRfc7540_2.UpdatePriority(Stream, Weight, (int)StreamIdDependency, Exclusive);

							if (EndHeaders && !EndStream && this.http2FrameType == FrameType.Headers)
								Stream = this.RejectHeaders(Http2Error.ProtocolError, "Second headers frame on stream lacks END_STREAM.");

#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
							{
								sb.Clear();
								sb.Append("Stream ");
								sb.Append(this.http2StreamId);
								sb.Append(" updated. (Window input size: ");
								sb.Append(Stream.DataInputWindowSize.ToString());
								sb.Append(')');

								this.Information(sb.ToString());
							}
#endif
						}

						if (EndHeaders)
						{
							string HeaderError = null;
							byte[] Buf;
							int Start;
							int Count2;

							this.http2BuildingHeadersOnStream = 0;

							if (Stream.IsBuildingHeaders)
							{
								if (!Stream.BuildHeaders(this.reader.Buffer, this.reader.Position, HeaderSize))
									return await this.ReturnHttp2Error(Http2Error.EnhanceYourCalm, 0, "Headers too large.", StreamThread);

								Buf = Stream.FinishBuildingHeaders();
								Start = 0;
								Count2 = Buf.Length;
							}
							else
							{
								Buf = this.reader.Buffer;
								Start = this.reader.Position;
								Count2 = HeaderSize;
							}

							if (this.http2HeaderReader is null)
							{
								this.http2HeaderReader = new HeaderReader(Buf, Start, Count2,
									this.localSettings.HeaderTableSize, this.localSettings.HeaderTableSize);
								ResetHeader = false;
							}
							else
								this.http2HeaderReader.Reset(Buf, Start, Count2);
#if INFO_IN_SNIFFERS
							sb?.Clear();
#else
							sb = new StringBuilder();
#endif
							if (!await this.http2HeaderReader.TryLock(10000))
								return await this.ReturnHttp2Error(Http2Error.InternalError, 0, "Unable to get access to HTTP/2 header reader.", StreamThread);

							try
							{
								if (ResetHeader)
									this.http2HeaderReader.Reset(Buf, Start, Count2);

								string Cookie = null;   // Ref: §8.1.2.5, RFC 7540

								// If there is an error in the header, the rest of the header block still has to be decoded, as later requests on
								// the connection can refer to it (RFC 9113, §4.3).

								while (this.http2HeaderReader.HasMore)
								{
									if (!this.http2HeaderReader.ReadHeader(out string HeaderName, out string HeaderValue, out _))
										return await this.ReturnHttp2Error(Http2Error.CompressionError, 0, "Unable to decode headers.", StreamThread);

									if (this.HasSniffers)
									{
										sb.Append(HeaderName);
										sb.Append(": ");
										sb.AppendLine(HeaderValue);
									}

									if (HeaderName == "cookie")
									{
										if (Cookie is null)
											Cookie = HeaderValue;
										else
											Cookie += "; " + HeaderValue;
									}
									else if (HeaderError is null)
									{
										HeaderError = Stream.AddParsedHeader(HeaderName, HeaderValue);

										if (this.http2Profiling && HeaderName == ":path")
											this.flowControl.SetProfilerStreamLabel(this.http2StreamId, HeaderValue);
									}
								}

								if (!string.IsNullOrEmpty(Cookie) && HeaderError is null)
									HeaderError = Stream.AddParsedHeader("cookie", Cookie);
							}
							finally
							{
								this.http2HeaderReader.Release();
							}

							if (this.HasSniffers)
								this.ReceiveText(sb.ToString());

							if (!(this.http2RejectedStream is null))
							{
								this.http2RejectedStream = null;
								return await this.ReturnHttp2Error(this.http2RejectedCode, this.http2StreamId, this.http2RejectedReason, StreamThread);
							}

							if (!(HeaderError is null))
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, this.http2StreamId, HeaderError, StreamThread);

							this.ApplyPriority(Stream);
						}
						else if (!Stream.BuildHeaders(this.reader.Buffer, this.reader.Position, HeaderSize))
							return await this.ReturnHttp2Error(Http2Error.EnhanceYourCalm, 0, "Headers too large.", StreamThread);

						if (EndHeaders)
						{
							if (Stream.ConnectReceived)	// RFC 9113, §8.5
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, this.http2StreamId, "Headers received on connected stream.", StreamThread);

							if (string.IsNullOrEmpty(Stream.Headers?.Method))
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, this.http2StreamId, "Missing method.", StreamThread);

							if (string.IsNullOrEmpty(Stream.Headers.UriScheme))
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, this.http2StreamId, "Missing scheme.", StreamThread);

							if (string.IsNullOrEmpty(Stream.Headers.ResourcePart))
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, this.http2StreamId, "Missing path.", StreamThread);
						}

						if (EndStream)
						{
							Stream.ClientEnded();

							if (this.http2HeaderWriter is null)
							{
								this.http2HeaderWriter = new HeaderWriter(this.localSettings.HeaderTableSize,
									this.localSettings.HeaderTableSize);
							}

							if (EndHeaders)
							{
								if (!await this.RequestReceived(Stream))
									return false;
							}
						}
						else if (EndHeaders)
						{
							if (this.http2HeaderWriter is null)
							{
								this.http2HeaderWriter = new HeaderWriter(this.localSettings.HeaderTableSize,
									this.localSettings.HeaderTableSize);
							}

							if (Stream.State == StreamState.HalfClosedRemote)
							{
								// END_STREAM was set on the HEADERS frame, and the header block ends with this CONTINUATION frame.

								if (!await this.RequestReceived(Stream))
									return false;
							}
							else if (Stream.Headers.Method == "CONNECT")
							{
								if (Stream.Protocol != "websocket" ||
									!this.server.TryGetResource(Stream.Headers, out HttpResource Resource, out string SubPath) ||
									!(Resource is WebSocketListener WebSocketListener) ||
									(!string.IsNullOrEmpty(SubPath) && !Resource.HandlesSubPaths))
								{
									return await this.ReturnHttp2Error(Http2Error.Cancel, this.http2StreamId, "Unrecognized protocol, or not a web socket resource.", StreamThread);
								}

								if (!await this.RequestReceived(Stream))
									return false;
							}
							else if (Stream.Headers.Expect?.Continue100 ?? false)
							{
								// Content is to come. The request is processed when the stream ends (RFC 9113, §8.1).
								await this.SendContinue(Stream);
							}
						}
						break;

					case FrameType.Priority:
						if (this.http2StreamId == 0)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream is 0", StreamThread);

						if (this.reader.BytesLeft != 5)
							return await this.ReturnHttp2Error(Http2Error.FrameSizeError, 0, "Expected exactly 5 bytes of data.", StreamThread);

						StreamIdDependency = this.reader.NextUInt32();
						Exclusive = (StreamIdDependency & 0x80000000) != 0;
						Weight = this.reader.NextByte();
						StreamIdDependency &= 0x7fffffff;

						if (StreamIdDependency == this.http2StreamId)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, this.http2StreamId, "Dependency unto itself prohibited.", StreamThread);

						if (this.flowControl is FlowControlRfc7540 FlowControlRfc7540 &&
							this.flowControl.TryGetStream(this.http2StreamId, out Stream))
						{
							if (Stream.Headers is null)
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Priority frame sent on stream where headers have not been completed.", StreamThread);

							FlowControlRfc7540.UpdatePriority(Stream, Weight, (int)StreamIdDependency, Exclusive);
						}
						break;

					case FrameType.ResetStream:
						if (this.http2StreamId == 0)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream is 0", StreamThread);

						if (this.reader.BytesLeft != 4)
							return await this.ReturnHttp2Error(Http2Error.FrameSizeError, 0, "Expected exactly 4 bytes of data.", StreamThread);

						Http2Error? Error = (Http2Error)this.reader.NextUInt32();

						s = "Client reset the stream.";

						if (this.reader.BytesLeft > 0)
							s += " (" + Encoding.UTF8.GetString(this.reader.NextBytes()) + ")";

						this.LogError(Error.Value, s, this.http2StreamId, StreamThread);
						StreamThread?.NewState(StreamState.Closed.ToString());

						if (this.flowControl.TryGetStream(this.http2StreamId, out Stream))
							Stream.ClientReset();

						if (!this.flowControl.RemoveStream(this.http2StreamId) &&
							!this.flowControl.HasBeenRemoved(this.http2StreamId))
						{
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream not under flow control.", StreamThread);
						}

						if (this.http2StreamId == this.http2BuildingHeadersOnStream)
							this.http2BuildingHeadersOnStream = 0;
						break;

					case FrameType.Settings:
						// SETTINGS, §6.5, RFC 7540: https://datatracker.ietf.org/doc/html/rfc7540#section-6.5

						if (this.http2StreamId != 0)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream is non-zero", StreamThread);

						if ((this.http2FrameFlags & 1) != 0)    // ACK
						{
							if (this.http2FrameLength > 0)
								return await this.ReturnHttp2Error(Http2Error.FrameSizeError, 0, "Expected no data in ACK frame.", StreamThread);

							if (!(this.remoteSettings is null))
								break;

#if INFO_IN_SNIFFERS
							sb?.Clear();
#else
							sb = new StringBuilder();
#endif
							this.remoteSettings = new ConnectionSettings();
							this.http2InitialMaxFrameSize = this.remoteSettings.MaxFrameSize;
						}
						else
						{
#if INFO_IN_SNIFFERS
							sb?.Clear();
#else
							sb = new StringBuilder();
#endif
							Error = ConnectionSettings.TryParse(this.reader, sb, ref this.remoteSettings);

							if (!(sb is null))
							{
								this.ReceiveText(sb.ToString().Trim());
								sb.Clear();
							}

							if (Error.HasValue)
								return await this.ReturnHttp2Error(Error.Value, 0, "Invalid settings received.", StreamThread);

							if (this.http2InitialMaxFrameSize == int.MaxValue)
								this.http2InitialMaxFrameSize = this.remoteSettings.MaxFrameSize;
							else if (this.remoteSettings.MaxFrameSize < this.http2InitialMaxFrameSize)
								return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Maximum frame size cannot be less than originally stated.", StreamThread);

							this.localSettings.EnablePush &= this.remoteSettings.EnablePush;
							this.localSettings.NoRfc7540Priorities |= this.remoteSettings.NoRfc7540Priorities;
						}

						if (this.flowControl is null)
						{
							if (this.localSettings.NoRfc7540Priorities)
								this.flowControl = new FlowControlRfc9218(this.localSettings, this.remoteSettings, this, this.http2Profiler);
							else
								this.flowControl = new FlowControlRfc7540(this.localSettings, this.remoteSettings, this, this.http2Profiler);

							this.http1 = false;
						}
						else
							this.flowControl.RemoteSettingsUpdated();

						if (!this.localSettings.AcknowledgedOrSent)
						{
							this.localSettings.AcknowledgedOrSent = true;

							if (!await this.SendHttp2Frame(FrameType.Settings, 0, false, 0, null, this.localSettings.ToArray(sb)))
								return false;

							if (!(sb is null))
								this.TransmitText(sb.ToString().Trim());
						}

						if (!await this.SendHttp2Frame(FrameType.Settings, 1, false, 0, null))   // Ack
							return false;

						if (this.flowControl.RxConnectionWindowSize != this.server.Http2InitialConnectionWindowSize)
						{
							int Diff = this.server.Http2InitialConnectionWindowSize - this.flowControl.RxConnectionWindowSize;
							HTTP2.BinaryWriter w = new HTTP2.BinaryWriter(4);

							w.WriteUInt32((uint)Diff);

							if (!await this.SendHttp2Frame(FrameType.WindowUpdate, 0, false, 0, null, w.ToArray()))
								return false;

							this.flowControl.RxConnectionWindowSize = this.server.Http2InitialConnectionWindowSize;
						}
						break;

					case FrameType.PushPromise:
						return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Client not allowed to send push promises", StreamThread);

					case FrameType.Ping:
						if (this.http2StreamId != 0)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream is non-zero", StreamThread);

						if (this.reader.BytesLeft != 8)
							return await this.ReturnHttp2Error(Http2Error.FrameSizeError, 0, "Expected exactly 8 bytes of data.", StreamThread);

						if ((this.http2FrameFlags & 1) == 0)    // No ACK
						{
							byte[] Data = this.reader.NextBytes(8);
							await this.SendHttp2Frame(FrameType.Ping, 1, true, 0, null, Data);
						}
						break;

					case FrameType.GoAway:
						if (this.http2StreamId != 0)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream is non-zero", StreamThread);

						if (this.reader.BytesLeft < 8)
							return await this.ReturnHttp2Error(Http2Error.FrameSizeError, 0, "Expected at least 8 bytes data payload.", StreamThread);

						this.http2LastPermittedStreamId = (int)(this.reader.NextUInt32() & 0x7fffffff);
						Error = (Http2Error)this.reader.NextUInt32();

						s = "Client requested connection to close.";

						if (this.reader.BytesLeft > 0)
							s += " (" + Encoding.UTF8.GetString(this.reader.NextBytes()) + ")";

						this.LogError(Error.Value, s, 0, StreamThread);

						this.flowControl?.GoingAway(this.http2LastPermittedStreamId);
						this.EndWebSockets(this.http2LastPermittedStreamId);
						break;

					case FrameType.WindowUpdate:
						// WINDOW_UPDATE, §6.9, RFC 7540: https://datatracker.ietf.org/doc/html/rfc7540#section-6.9

						if (this.reader.BytesLeft != 4)
						{
#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
								this.Information(sb.ToString());
#endif
							return await this.ReturnHttp2Error(Http2Error.FrameSizeError, 0, "Expected exactly 4 bytes of data.", StreamThread);
						}

						uint Increment = this.reader.NextUInt32() & 0x7fffffff;

						if (Increment == 0)
						{
#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
								this.Information(sb.ToString());
#endif
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, this.http2StreamId, "Increment set to 0.", StreamThread);
						}

						if (this.http2StreamId == 0)
						{
#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
							{
								sb.Append(", Connection Window +");
								sb.Append(Increment.ToString());

								this.Information(sb.ToString());
							}
#endif
							int NewSize = this.flowControl?.ReleaseConnectionResources((int)Increment) ?? -1;
							if (NewSize < 0)
							{
#if INFO_IN_SNIFFERS
								if (this.HasSniffers)
									this.Information(sb.ToString());
#endif
								return await this.ReturnHttp2Error(Http2Error.FlowControlError, 0, "Unable to release connection resources.", StreamThread);
							}
						}
						else
						{
#if INFO_IN_SNIFFERS
							if (this.HasSniffers)
							{
								sb.Append(", Stream Window +");
								sb.Append(Increment.ToString());

								this.Information(sb.ToString());
							}
#endif
							switch (this.flowControl?.ReleaseStreamResources(this.http2StreamId, (int)Increment) ?? -1)
							{
								case -1:
									if (this.http2StreamId > this.http2LastCreatedStreamId)
										return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream not under flow control.", StreamThread);
									break;

								case -2:
									return await this.ReturnHttp2Error(Http2Error.FlowControlError, this.http2StreamId, "Window size overflow.", StreamThread);
							}
						}
						break;

					case FrameType.PriorityUpdate:
						if (this.http2StreamId != 0)
							return await this.ReturnHttp2Error(Http2Error.ProtocolError, 0, "Stream is non-zero", StreamThread);

						while (this.reader.HasMore)
						{
							if (this.reader.BytesLeft < 4)
								return await this.ReturnHttp2Error(Http2Error.FrameSizeError, 0, "Expected at least 4 bytes of data payload.", StreamThread);

							StreamIdDependency = this.reader.NextUInt32();
							StreamIdDependency &= 0x7fffffff;

							s = this.reader.NextString(Encoding.ASCII);

							int PrioritizedStreamId = (int)StreamIdDependency;
							int Rfc9218Priority = Http2Stream.DefaultRfc9218Priority;     // The frame contains all parameters. Others have
							bool Rfc9218Incremental = false;                              // their default values (RFC 9218, §7).

							foreach (KeyValuePair<string, string> P in CommonTypes.ParseFieldValues(s))
							{
								switch (P.Key)
								{
									case "u":
										if (int.TryParse(P.Value, out int i) && i >= 0 && i <= 7)
											Rfc9218Priority = i;
										break;

									case "i":
										Rfc9218Incremental = true;
										break;
								}
							}

							if (this.flowControl is FlowControlRfc9218 FlowControlRfc9218)
							{
								if (this.flowControl.TryGetStream(PrioritizedStreamId, out Stream))
									FlowControlRfc9218.UpdatePriority(Stream, Rfc9218Priority, Rfc9218Incremental);
								else if (PrioritizedStreamId > this.http2LastCreatedStreamId)
								{
									if (this.rfc9218PrioritySettings is null)
										this.rfc9218PrioritySettings = new Dictionary<int, PrioritySettings>();

									if (this.rfc9218PrioritySettings.Count < this.localSettings.MaxConcurrentStreams ||
										this.rfc9218PrioritySettings.ContainsKey(PrioritizedStreamId))
									{
										this.rfc9218PrioritySettings[PrioritizedStreamId] = new PrioritySettings()
										{
											Rfc9218Priority = Rfc9218Priority,
											Rfc9218Incremental = Rfc9218Incremental
										};
									}
								}
							}
							break;
						}
						break;

					default:
						return await this.SendHttp2Frame(FrameType.Ping, 1, false, 0, null, new byte[8]);
				}

				return true;
			}
			catch (Exception ex)
			{
				if (this.HasSniffers)
					this.Exception(ex);

				return await this.ReturnHttp2Error(Http2Error.InternalError, 0, ex.Message, StreamThread);
			}
		}

		internal ProfilerThread CreateProfilerThread(int StreamId)
		{
			string s = StreamId.ToString();
			ProfilerThread StreamThread = this.http2Profiler.CreateThread(s, ProfilerThreadType.StateMachine);

			if (StreamId == 0)
				StreamThread.Label = "Connection";
			else
				StreamThread.Label = "Stream " + s;

			StreamThread.Start();

			return StreamThread;
		}

		internal static ProfilerThread CreateProfilerWindowThread(Profiler Profiler, int StreamId)
		{
			if (Profiler is null)
				return null;

			string s = StreamId.ToString();
			ProfilerThread WindowThread = Profiler.CreateThread(s + "W", ProfilerThreadType.Analog);

			if (StreamId == 0)
				WindowThread.Label = "Connection Window";
			else
				WindowThread.Label = "Stream " + s + " Window";

			WindowThread.Start();

			return WindowThread;
		}

		internal static ProfilerThread CreateProfilerDataThread(Profiler Profiler, int StreamId)
		{
			if (Profiler is null)
				return null;

			string s = StreamId.ToString();
			ProfilerThread DataThread = Profiler.CreateThread(s + "D", ProfilerThreadType.AnalogDelta);

			if (StreamId == 0)
				DataThread.Label = "Connection Data";
			else
				DataThread.Label = "Stream " + s + " Data";

			DataThread.Start();

			return DataThread;
		}

		private async Task<bool> SendPendingWindowUpdates()
		{
			FlowControlConnection FlowControl = this.flowControl;
			int Total = this.http2DataReceived;

			if (FlowControl is null || Total == 0)
				return true;

			this.http2DataReceived = 0;

			MemoryStream Output = new MemoryStream();
			StringBuilder sb = null;
			int i, j;

			if (this.HasSniffers)
			{
				sb = new StringBuilder();
				sb.Append("TX: WindowUpdate");
			}

			foreach (PendingWindowIncrement Increment in FlowControl.GetPendingIncrements())
			{
				i = Increment.NrBytes;

				if (!Increment.Stream.SetInputWindowSizeIncrement((uint)i))
					return false;

				j = Increment.Stream.StreamId;

				Output.WriteByte(0);                // 4 bytes payload
				Output.WriteByte(0);
				Output.WriteByte(4);
				Output.WriteByte((byte)FrameType.WindowUpdate);
				Output.WriteByte(0);                // Flags
				Output.WriteByte((byte)(j >> 24));  // Stream ID
				Output.WriteByte((byte)(j >> 16));
				Output.WriteByte((byte)(j >> 8));
				Output.WriteByte((byte)j);
				Output.WriteByte((byte)(i >> 24));  // Payload
				Output.WriteByte((byte)(i >> 16));
				Output.WriteByte((byte)(i >> 8));
				Output.WriteByte((byte)i);

				if (!(sb is null))
				{
					sb.Append(", Stream ");
					sb.Append(j);
					sb.Append(" +");
					sb.Append(i);
				}
			}

			Output.WriteByte(0);                // 4 bytes payload
			Output.WriteByte(0);
			Output.WriteByte(4);
			Output.WriteByte((byte)FrameType.WindowUpdate);
			Output.WriteByte(0);                // Flags
			Output.WriteByte(0);                // Stream ID = 0, Connection
			Output.WriteByte(0);
			Output.WriteByte(0);
			Output.WriteByte(0);
			Output.WriteByte((byte)(Total >> 24));  // Payload
			Output.WriteByte((byte)(Total >> 16));
			Output.WriteByte((byte)(Total >> 8));
			Output.WriteByte((byte)Total);

			if (!(sb is null))
			{
				sb.Append(", Connection +");
				sb.Append(Total);
			}

			BinaryTcpClient Client = this.client;
			if (Client is null)
				return false;

			byte[] Data = Output.ToArray();
			if (!await Client.SendAsync(true, Data, true))
				return false;

			if (!(sb is null))
			{
#if INFO_IN_SNIFFERS
				this.Information(sb.ToString());
#endif
				this.TransmitBinary(true, Data);
			}

			return true;
		}

		private static bool IsError(Http2Error Error)
		{
			switch (Error)
			{
				case Http2Error.NoError:
				case Http2Error.StreamClosed:
					return false;

				default:
					return true;
			}
		}

		private void LogError(Http2Error ErrorCode, string Reason, int StreamId, ProfilerThread StreamThread)
		{
			StreamThread?.Event(ErrorCode.ToString(), Reason);

			if (this.HasSniffers)
			{
				StringBuilder sb = new StringBuilder();

				sb.Append(ErrorCode.ToString());
				sb.Append(": ");
				sb.Append(Reason);

				if (StreamId != 0)
				{
					sb.Append(" (Stream ");
					sb.Append(StreamId.ToString());
					sb.Append(')');
				}

				if (IsError(ErrorCode))
					this.Error(sb.ToString());
				else
					this.Information(sb.ToString());
			}
		}

		/// <summary>
		/// Rejects the headers being received on the current stream. The header block still has to be decoded, as later requests on the
		/// connection can refer to it (RFC 9113, §4.3). The error is returned to the client after that.
		/// </summary>
		/// <param name="ErrorCode">Error code to return.</param>
		/// <param name="Reason">Reason</param>
		/// <returns>Object that receives the headers. It is not under flow control.</returns>
		private Http2Stream RejectHeaders(Http2Error ErrorCode, string Reason)
		{
			this.http2RejectedCode = ErrorCode;
			this.http2RejectedReason = Reason;
			this.http2RejectedStream = new Http2Stream(this.http2StreamId, this, null)
			{
				State = StreamState.Open
			};

			this.http2BuildingHeadersOnStream = this.http2StreamId;

			if (this.http2StreamId > this.http2LastCreatedStreamId)
				this.http2LastCreatedStreamId = this.http2StreamId;

			this.flowControl.StreamRemoved(this.http2StreamId);     // Other frames might already have been sent on the stream.

			return this.http2RejectedStream;
		}

		/// <summary>
		/// Applies the priority of a request (RFC 9218), when its header has been received.
		/// </summary>
		/// <param name="Stream">Stream of request.</param>
		private void ApplyPriority(Http2Stream Stream)
		{
			if (!(this.flowControl is FlowControlRfc9218 FlowControl))
				return;

			int Priority = Stream.Rfc9218Priority;
			bool Incremental = Stream.Rfc9218Incremental;

			if (!(this.rfc9218PrioritySettings is null) && this.rfc9218PrioritySettings.Count > 0)
			{
				// If the client sent PRIORITY_UPDATE before the request, it overrides what the header says (RFC 9218, §7).

				if (this.rfc9218PrioritySettings.TryGetValue(Stream.StreamId, out PrioritySettings PrioritySettings))
				{
					Priority = PrioritySettings.Rfc9218Priority;
					Incremental = PrioritySettings.Rfc9218Incremental;
				}

				// Streams with lower IDs that have not been opened, can no longer be opened (RFC 9113, §5.1.1).

				LinkedList<int> ToRemove = new LinkedList<int>();

				foreach (int StreamId in this.rfc9218PrioritySettings.Keys)
				{
					if (StreamId <= Stream.StreamId)
						ToRemove.AddLast(StreamId);
				}

				foreach (int StreamId in ToRemove)
					this.rfc9218PrioritySettings.Remove(StreamId);
			}

			FlowControl.UpdatePriority(Stream, Priority, Incremental);
		}

		internal async Task<bool> ReturnHttp2Error(Http2Error ErrorCode, int StreamId, string Reason, ProfilerThread StreamThread)
		{
			bool ConnectionError = StreamId == 0;

			this.LogError(ErrorCode, Reason, StreamId, StreamThread);

			int i = (int)ErrorCode;

			if (ConnectionError)
			{
				byte[] ReasonBin = Encoding.UTF8.GetBytes(Reason);
				int c = ReasonBin.Length;
				byte[] Payload = new byte[c + 8];

				Payload[0] = (byte)(this.http2LastCreatedStreamId >> 24);
				Payload[1] = (byte)(this.http2LastCreatedStreamId >> 16);
				Payload[2] = (byte)(this.http2LastCreatedStreamId >> 8);
				Payload[3] = (byte)this.http2LastCreatedStreamId;
				Payload[4] = (byte)(i >> 24);
				Payload[5] = (byte)(i >> 16);
				Payload[6] = (byte)(i >> 8);
				Payload[7] = (byte)i;
				Buffer.BlockCopy(ReasonBin, 0, Payload, 8, c);

				await this.SendHttp2Frame(FrameType.GoAway, 0, false, 0, null, Payload);

				this.client?.OnReceivedReset(this.Client_OnReceivedClosed);

				this.CloseConnection();
				return false;
			}
			else
			{
				if (this.flowControl?.TryGetStream(StreamId, out Http2Stream Stream) ?? false)
				{
					if (Stream.Abort(ErrorCode))
						return true;    // A web-socket ends its stream itself.

					this.flowControl?.RemoveStream(Stream);
				}

				return await this.SendHttp2Frame(FrameType.ResetStream, 0, false, StreamId, null,
					(byte)(i >> 24),
					(byte)(i >> 16),
					(byte)(i >> 8),
					(byte)i);
			}
		}

		internal bool IsStreamOpen(int StreamId)
		{
			return this.flowControl?.TryGetStream(StreamId, out _) ?? false;
		}

		/// <summary>
		/// Tries to write DATA to the remote party. Flow control might restrict the number
		/// of bytes written.
		/// </summary>
		/// <param name="Stream">Stream sending data.</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary data</param>
		/// <param name="Offset">Offset into buffer where data begins.</param>
		/// <param name="Count">Number of bytes to write.</param>
		/// <param name="Last">If it is the last data to be written for this stream.</param>
		/// <param name="DataEncoding">Optional encoding, if data is text.</param>
		/// <returns>Number of bytes written. If negative, request failed.</returns>
		internal async Task<int> TryWriteData(Http2Stream Stream, bool ConstantBuffer, byte[] Data, int Offset, int Count, bool Last,
			Encoding DataEncoding)
		{
			int StreamId = Stream.StreamId;

			if (Count == 0)
			{
				if (Last)
				{
					this.LastFrame(Stream);

					if (!await this.SendHttp2Frame(FrameType.Data, 1, false, StreamId, Stream, Data, Offset, 0, DataEncoding))   // END_STREAM
						return -1;
				}

				return 0;
			}

			FlowControlConnection FlowControl = this.flowControl;
			BinaryTcpClient Client = this.client;

			if (FlowControl is null || Client is null)
				return -1;

			int NrBytes;

#if INFO_IN_SNIFFERS
			if (this.HasSniffers)
			{
				Task<int> T = FlowControl.RequestResources(StreamId, Count,
					Client.CurrentCancellationToken);

				if (!T.IsCompleted)
				{
					Stream.StreamThread?.Event("Pause");
					this.Information("Output paused for stream " + StreamId.ToString());
					NrBytes = await T;
					Stream.StreamThread?.Event("Resume");
					this.Information("Output resumed for stream " + StreamId.ToString());
				}
				else
					NrBytes = await T;
			}
			else
			{
				NrBytes = await FlowControl.RequestResources(StreamId, Count,
					Client.CurrentCancellationToken);
			}
#else
			NrBytes = await FlowControl.RequestResources(StreamId, Count,
				Client.CurrentCancellationToken);
#endif
			if (NrBytes <= 0)
				return NrBytes;
			else if (NrBytes < Count)
				Last = false;

			if (Last)
				this.LastFrame(Stream);

			if (!await this.SendHttp2Frame(FrameType.Data, Last ? (byte)1 : (byte)0, false,
				StreamId, Stream, Data, Offset, NrBytes, DataEncoding))
			{
				return -1;
			}

			return NrBytes;
		}

		/// <summary>
		/// Called before the last frame of a response is sent. The stream is removed before the client receives the frame, as the client can
		/// open another stream when it does, also if it has as many streams open as it is permitted to have.
		/// </summary>
		/// <param name="Stream">Stream. A web-socket removes its stream itself.</param>
		internal void LastFrame(Http2Stream Stream)
		{
			if (!Stream.UpgradedToWebSocket)
				this.flowControl?.RemoveStream(Stream);
		}

		internal Task<bool> SendHttp2Frame(FrameType Type, byte Flags, bool Priority,
			int StreamId, Http2Stream Stream, params byte[] Payload)
		{
			return this.SendHttp2Frame(Type, Flags, Priority, StreamId, Stream, Payload, 0, Payload.Length, null);
		}

		internal async Task<bool> SendHttp2Frame(FrameType Type, byte Flags, bool Priority,
			int StreamId, Http2Stream Stream, byte[] Payload, int Offset, int Count, Encoding DataEncoding)
		{
			if (Count > 0x00ffffff)
				return false;

			byte[] Data = new byte[9 + Count];

			Data[0] = (byte)(Count >> 16);
			Data[1] = (byte)(Count >> 8);
			Data[2] = (byte)Count;
			Data[3] = (byte)Type;
			Data[4] = Flags;
			Data[5] = (byte)(StreamId >> 24);
			Data[6] = (byte)(StreamId >> 16);
			Data[7] = (byte)(StreamId >> 8);
			Data[8] = (byte)StreamId;

			if (Count > 0)
				Buffer.BlockCopy(Payload, Offset, Data, 9, Count);

			BinaryTcpClient Client = this.client;
			if (Client is null)
				return false;

			if (!await Client.SendAsync(true, Data, Priority))
				return false;

			if (this.HasSniffers)
			{
#if INFO_IN_SNIFFERS
				StringBuilder sb = new StringBuilder();

				sb.Append("TX: ");
				sb.Append(Type.ToString());
				AppendFlags(Type, Flags, sb);
				sb.Append(", Stream ");
				sb.Append(StreamId.ToString());
				sb.Append(", Size ");
				sb.Append(Count.ToString());
				sb.Append(" bytes");

				switch (Type)
				{
					case FrameType.Data:
						if (!(Stream is null))
						{
							sb.Append(" (total transmitted: ");
							sb.Append((Stream.DataBytesTransmitted + Count).ToString());
							sb.Append(')');
						}
						break;

					case FrameType.WindowUpdate:
						if (Count == 4)
						{
							int i = Payload[Offset];
							i <<= 8;
							i |= Payload[Offset + 1];
							i <<= 8;
							i |= Payload[Offset + 2];
							i <<= 8;
							i |= Payload[Offset + 3];

							sb.Append(" (");
							if (i > 0)
								sb.Append("+");

							sb.Append(i);
							sb.Append(')');
						}
						break;
				}

				this.Information(sb.ToString());
#endif

				if (DataEncoding is null)
					this.TransmitBinary(true, Data);
				else
				{
					string s = DataEncoding.GetString(Payload, Offset, Count);

					if (ContainsControlCharacters(s))
						this.TransmitBinary(true, Data);
					else
					{
						this.TransmitBinary(true, Data, 0, 9);
						this.TransmitText(s);
					}
				}
			}

			return true;
		}

		internal static bool IsSniffableTextType(string ContentType)
		{
			if (string.IsNullOrEmpty(ContentType))
				return false;

			ContentType = ContentType.ToLower();
			int j = ContentType.IndexOf('/');
			if (j < 0)
				return false;

			string s = ContentType.Substring(0, j);

			int i = ContentType.IndexOf(';', j + 1);
			if (i > j)
				ContentType = ContentType.Substring(0, i).TrimEnd();

			// TODO: Customizable.

			switch (s)
			{
				case "text":
					switch (ContentType)
					{
						case PlainTextCodec.DefaultContentType:
						case CsvCodec.ContentType:
						case "text/x-json":
						case "text/tab-separated-values":
						case "text/xml":
						default:
							return true;

						case "text/css":
						case "text/x-cssx":
						case "text/html":
						case "text/markdown":
						case "text/xsl":
							return false;
					}

				case "application":
					switch (ContentType)
					{
						case "application/x-www-form-urlencoded":
						case JsonCodec.DefaultContentType:
						case JsonCodec.JsonRpcContentType:
						case "application/xml":
						case "application/link-format":
						case "application/vnd.oma.lwm2m+json":
						case "application/vnd.oma.lwm2m+tlv":
						case "application/jose+json":
						case "application/jwt":
							return true;

						case "application/javascript":
						case "application/xhtml+xml":
						case "application/xslt+xml":
						default:
							return false;
					}

				case "multipart":
					return ContentType == "multipart/form-data";

				default:
					return false;
			}
		}

		/// <summary>
		/// Creates a request, whose content has not been received.
		/// </summary>
		/// <param name="Header">Header of request.</param>
		/// <param name="Http2Stream">HTTP/2 stream, or null if HTTP/1.x.</param>
		/// <returns>Request object.</returns>
		internal HttpRequest CreateRequest(HttpRequestHeader Header, Http2Stream Http2Stream)
		{
			BinaryTcpClient Client = this.client;	// null, if the connection has been closed.

			return new HttpRequest(this.server, Header, null, Client?.RemoteEndPoint ?? string.Empty, Client?.LocalEndPoint ?? string.Empty, Http2Stream)
			{
				clientConnection = this
			};
		}

		/// <summary>
		/// Is called when an HTTP/1.x request has been received.
		/// </summary>
		/// <param name="ContentReceived">If its content has been received. If false, the request has no content, or content is to come after
		/// 100 (Continue).</param>
		private Task<bool> RequestReceived(bool ContentReceived)
		{
			HttpRequest Request = this.request ?? this.CreateRequest(this.header, null);
			Stream DataStream = this.dataStream;

			// Cleared before the request is processed: a request waiting for its content, after 100 (Continue), sets
			// the header and the request again.
			this.header = null;
			this.request = null;
			this.dataStream = null;
			this.transferEncoding = null;

			if (ContentReceived)
			{
				if (DataStream is null)
					Request.EndOfContent();
				else
					Request.EndOfContent(DataStream);
			}

			return this.RequestReceived(Request);
		}

		/// <summary>
		/// Is called when an HTTP/2 request has been received.
		/// </summary>
		/// <param name="Stream">HTTP/2 stream.</param>
		private Task<bool> RequestReceived(Http2Stream Stream)
		{
			HttpRequest Request = Stream.RequestReceived() ?? this.CreateRequest(Stream.Headers ?? new HttpRequestHeader(2.0), Stream);

			Request.EndOfContent();

			return this.RequestReceived(Request);
		}

		private async Task<bool> RequestReceived(HttpRequest Request)
		{
			bool? Queued = await this.QueueRequest(Request);

			if (!Queued.HasValue)
				return true;

			if (!Queued.Value)
				Request.Dispose();

			return Queued.Value;
		}

		/// <summary>
		/// Sends 100 (Continue) on an HTTP/2 stream, when the header block of a request with content has been received
		/// (RFC 9110, §10.1.1). The stream is not ended, as the final response follows.
		/// </summary>
		/// <param name="Stream">HTTP/2 stream.</param>
		private Task SendContinue(Http2Stream Stream)
		{
			HttpRequest Request = new HttpRequest(this.server, Stream.Headers, null,
				this.client.RemoteEndPoint, this.client.LocalEndPoint, Stream);
			Request.clientConnection = this;

			return this.SendResponse(Request, null, new HttpException(100, "Continue", Request, null), false);
		}

		private async Task<bool?> QueueRequest(HttpRequest Request)
		{
			// HTTP/1.x content that has not been read, as the request waits for 100 (Continue). After a final response,
			// the connection is closed, as the content would otherwise be read as the next request (RFC 9112, §9.3).
			bool ContentUnread = ContentToCome(Request);
			bool Result;

			try
			{
				if (this.disposed || this.client is null)
				{
					Request.Dispose();
					return false;
				}

				if (NetworkingModule.Stopping)
				{
					await this.SendResponse(Request, null, new ServiceUnavailableException("Service is shutting down. Please try again later."), this.http1,
						new KeyValuePair<string, string>("Retry-After", "300"));    // Try again in 5 minutes.
					Request.Dispose();
					return false;
				}

				if (!this.server.TryGetResource(Request, true, out HttpResource Resource, out string SubPath))
				{
					Resource = null;
					SubPath = null;
				}

				Request.Resource = Resource;
				Request.SubPath = SubPath;

				if (!Request.Header.HasValidHost)	// RFC 9112, §3.2
				{
					await this.SendResponse(Request, null, new BadRequestException("Invalid Host header field."), ContentUnread);

					Request.Dispose();
					return !ContentUnread;
				}

				if (!(this.webApplicationFirewall is null))
				{
					WafResult WafResult = await this.webApplicationFirewall.Review(Request, Resource);

					switch (WafResult)
					{
						case WafResult.Allow:
							break;

						case WafResult.Forbid:
							await this.SendResponse(Request, null, new ForbiddenException(), this.http1);
							Request.Dispose();
							return true;

						case WafResult.NotFound:
							await this.SendResponse(Request, null, new NotFoundException(), this.http1);
							Request.Dispose();
							return true;

						case WafResult.RateLimited:
							await this.SendResponse(Request, null, new TooManyRequestsException(), this.http1);
							Request.Dispose();
							return true;

						case WafResult.Ignore:
							Request.Dispose();
							return !ContentUnread;

						case WafResult.Close:
							Request.Dispose();
							await this.DisposeAsync();
							return false;

						default:
							if (this.webApplicationFirewall.TryGetRedirection(WafResult, out HttpException Redirection))
								await this.SendResponse(Request, null, Redirection, ContentUnread);
							else
								await this.SendResponse(Request, null, new ForbiddenException(), this.http1);

							Request.Dispose();
							return !ContentUnread;
					}
				}

				if (Resource is null)
				{
					this.server.RequestReceived(Request, this.client.RemoteEndPoint, null, Request.Header.Resource);

					await this.SendResponse(Request, null, new NotFoundException("Resource not found: " + this.server.CheckResourceOverride(Request.Header.Resource)), ContentUnread);

					Request.Dispose();
					return !ContentUnread;
				}

				this.server.RequestReceived(Request, this.client.RemoteEndPoint, Resource, SubPath);

				HttpAuthenticationScheme[] AuthenticationSchemes = Resource.GetAuthenticationSchemes(Request);
				if (HttpServer.RequiresLogin(Request, AuthenticationSchemes))
				{
					HttpException LoginError = await this.server.CheckLogin(Request, Resource, AuthenticationSchemes);
					if (!(LoginError is null))
					{
						await this.SendResponse(Request, null, LoginError, this.http1);
						Request.Dispose();
						return true;
					}

					if (Request.User is null)
					{
						await this.SendResponse(Request, null, new HttpException(401, UnauthorizedException.StatusMessage, Request,
							(await Resource.DefaultErrorContent(401)) ?? "Unauthorized access prohibited."), ContentUnread,
							HttpServer.GetChallenges(Request, AuthenticationSchemes));
						Request.Dispose();
						return !ContentUnread;
					}
				}

				if (!(Request.ContentError is null))
					throw Request.ContentError;		// Large content is checked before it is stored. This content was not.

				Resource.Validate(Request);

				// TODO: Support Content-Encoding in POST, PUT and PATCH, etc.
				// The content has been read, unless the client waits for 100 (Continue), so the client gets the error, and can continue to
				// use the connection.

				if (!(Request.Header.ContentEncoding is null) && Request.Http2Stream is null && (ContentUnread || Request.HasData))
					throw new UnsupportedMediaTypeException("Content-Encoding not supported.");

				if (!(Request.Header.Expect is null))
				{
					if (Request.Header.Expect.Continue100)
					{
						// 100 (Continue) is sent only if content is to come. A request without content, according to its
						// framing, is processed directly (RFC 9110, §10.1.1). Content follows after 100 (Continue), or
						// earlier, if the client does not wait. (In HTTP/2, 100 (Continue) is sent when the header block
						// has been received, and the request is processed when the stream ends.)

						if (ContentUnread)
						{
							HttpRequest ContinuedRequest = Request.Continue();

							ContinuedRequest.GetContentStream().CheckSize();

							this.header = Request.Header;	// The content is read as the content of this request.
							this.request = ContinuedRequest;

							Request.Header.continue100Sent = true;

							await this.SendResponse(Request, null, new HttpException(100, "Continue", Request, null), false);
							return null;
						}
					}
					else
					{
						await this.SendResponse(Request, null, new HttpException(417, "Expectation Failed", Request,
							(await Resource.DefaultErrorContent(417)) ?? "Unable to parse Expect header."), this.http1);
						Request.Dispose();
						return !this.http1; // Closes only if HTTP 1 or 1.1
					}
				}

				if (Request.Http2Stream is null)
				{
					this.http1Responded = Request.responded = new TaskCompletionSource<bool>(
						TaskCreationOptions.RunContinuationsAsynchronously);
				}

				Task _ = Task.Run(() => this.ProcessRequest(Request, Resource));
				return true;
			}
			catch (HttpException ex)
			{
				Result = !ContentUnread;
				await this.SendResponse(Request, null, ex, !Result, ex.HeaderFields);
			}
			catch (System.NotImplementedException ex)
			{
				Result = !ContentUnread;

				this.Exception(ex);

				await this.SendResponse(Request, null, new NotImplementedException(ex.Message), !Result && this.http1);
			}
			catch (IOException ex)
			{
				this.Exception(ex);

				int Win32ErrorCode = ex.HResult & 0xFFFF;
				if (Win32ErrorCode == 0x27 || Win32ErrorCode == 0x70)   // ERROR_HANDLE_DISK_FULL, ERROR_DISK_FULL
				{
					await this.SendResponse(Request, null, new HttpException(InsufficientStorageException.Code,
						InsufficientStorageException.StatusMessage, Request, "Insufficient space."), this.http1);
				}
				else
					await this.SendResponse(Request, null, new InternalServerErrorException(ex), this.http1);

				Result = false;
			}
			catch (XmlException ex)
			{
				Result = !ContentUnread;

				ex = XML.AnnotateException(ex);
				this.Exception(ex);

				await this.SendResponse(Request, null, new InternalServerErrorException(ex), !Result && this.http1);
			}
			catch (Exception ex)
			{
				Result = !ContentUnread;

				this.Exception(ex);

				await this.SendResponse(Request, null, new InternalServerErrorException(ex), !Result && this.http1);
			}

			Request.Dispose();
			return Result;
		}

		/// <summary>
		/// If HTTP/1.x content of a request is to come: it has content, according to its framing, and none has been
		/// received. Content is declared by Content-Length or Transfer-Encoding (RFC 9112, §6.3). (HTTP/2 requests
		/// with content are processed when their streams end, RFC 9113, §8.1.)
		/// </summary>
		/// <param name="Request">Request</param>
		/// <returns>If content is to come.</returns>
		private static bool ContentToCome(HttpRequest Request)
		{
			if (Request.contentReceived || !(Request.Http2Stream is null))
				return false;
			else
				return (Request.Header.ContentLength?.ContentLength ?? 0) > 0 || !(Request.Header.TransferEncoding is null);
		}

		private async Task ProcessRequest(HttpRequest Request, HttpResource Resource)
		{
			HttpResponse Response = null;

			try
			{
#if !WINDOWS_UWP
				HttpRequestHeader Header = Request.Header;
				string HostNoPort;
				int? UpgradePort = null;

				if (!this.encrypted &&
					(Header.UpgradeInsecureRequests?.Upgrade ?? false) &&
					!(Header.Host is null) &&
					string.Compare(HostNoPort = Header.Host.Value.RemovePortNumber(), "localhost", true) != 0 &&
					(UpgradePort = this.server.UpgradePort).HasValue)
				{
					StringBuilder Location = new StringBuilder();
					string s;

					Location.Append("https://");
					Location.Append(HostNoPort);

					if (!(UpgradePort is null) && UpgradePort.Value != HttpServer.DefaultHttpsPort)
					{
						Location.Append(':');
						Location.Append(UpgradePort.Value.ToString());
					}

					Location.Append(Header.Resource);

					if (!string.IsNullOrEmpty(s = Header.QueryString))
					{
						Location.Append('?');
						Location.Append(s);
					}

					if (!string.IsNullOrEmpty(s = Header.Fragment))
					{
						Location.Append('#');
						Location.Append(s);
					}

					await this.SendResponse(Request, Response, new HttpException(TemporaryRedirectException.Code, TemporaryRedirectException.StatusMessage, Request,
						new KeyValuePair<string, string>("Location", Location.ToString()),
						new KeyValuePair<string, string>("Vary", "Upgrade-Insecure-Requests")), false);
				}
				else
#endif
				{
					Response = new HttpResponse(this.client, this, this.server, Request)
					{
						Progress = Request.Http2Stream
					};

					await this.server.ExecuteRequest(Resource, Request, Response, null);
				}
			}
			catch (HttpException ex)
			{
				if (Response is null || !Response.HeaderSent)
				{
					try
					{
						await this.SendResponse(Request, Response, ex, false, ex.HeaderFields);
					}
					catch (Exception)
					{
						await this.InterruptResponse(Request, Response);
					}
				}
				else
				{
					this.Error(ex.Message);
					await this.InterruptResponse(Request, Response);
				}
			}
			catch (System.NotImplementedException ex)
			{
				this.Exception(ex);

				if (Response is null || !Response.HeaderSent)
				{
					try
					{
						await this.SendResponse(Request, Response, new NotImplementedException(ex.Message), this.http1);
					}
					catch (Exception)
					{
						await this.InterruptResponse(Request, Response);
					}
				}
				else
					await this.InterruptResponse(Request, Response);
			}
			catch (IOException ex)
			{
				this.Exception(ex);

				if (Response is null || !Response.HeaderSent)
				{
					try
					{
						int Win32ErrorCode = ex.HResult & 0xFFFF;
						if (Win32ErrorCode == 0x27 || Win32ErrorCode == 0x70)   // ERROR_HANDLE_DISK_FULL, ERROR_DISK_FULL
						{
							await this.SendResponse(Request, null, new HttpException(InsufficientStorageException.Code,
								InsufficientStorageException.StatusMessage, Request, "Insufficient space."), this.http1);
						}
						else
							await this.SendResponse(Request, null, new InternalServerErrorException(ex), this.http1);
					}
					catch (Exception)
					{
						await this.InterruptResponse(Request, Response);
					}
				}
				else
					await this.InterruptResponse(Request, Response);
			}
			catch (XmlException ex)
			{
				ex = XML.AnnotateException(ex);
				this.Exception(ex);

				if (Response is null || !Response.HeaderSent)
				{
					try
					{
						await this.SendResponse(Request, Response, new InternalServerErrorException(ex), this.http1);
					}
					catch (Exception)
					{
						await this.InterruptResponse(Request, Response);
					}
				}
				else
					await this.InterruptResponse(Request, Response);
			}
			catch (Exception ex)
			{
				this.Exception(ex);

				if (Response is null || !Response.HeaderSent)
				{
					try
					{
						await this.SendResponse(Request, Response, new InternalServerErrorException(ex), this.http1);
					}
					catch (Exception)
					{
						await this.InterruptResponse(Request, Response);
					}
				}
				else
					await this.InterruptResponse(Request, Response);
			}
			finally
			{
				Request.Dispose();
			}
		}

		/// <summary>
		/// Is called when the processing of a request fails, and it is too late to return an error. Other requests on an HTTP/2 connection are
		/// not affected.
		/// </summary>
		/// <param name="Request">Request being processed.</param>
		/// <param name="Response">Response, if any.</param>
		private async Task InterruptResponse(HttpRequest Request, HttpResponse Response)
		{
			const string Reason = "Response interrupted.";
			Http2Stream Stream = Request.Http2Stream;

			if (!(Response is null) && this.webSocket is null && !(Stream?.UpgradedToWebSocket ?? false))
				await Response.Interrupt(Reason);
			else if (Stream is null)
				this.CloseConnection();
			else if (this.IsStreamOpen(Stream.StreamId))
				await this.ReturnHttp2Error(Http2Error.InternalError, Stream.StreamId, Reason, Stream.StreamThread);
		}

		private void CloseConnection()
		{
			this.CloseClient();
			this.http1Responded?.TrySetResult(false);
		}

		/// <summary>
		/// Closes the connection, so that the client sees it as an error. If it is closed in the normal way, the client can mistake it for the
		/// end of the content, if it has not been told how much content to expect.
		/// </summary>
		internal Task ResetConnection()
		{
#if !WINDOWS_UWP
			try
			{
				this.client?.Client?.Client?.Close(0);
			}
			catch (Exception)
			{
				// Already closed.
			}
#endif
			return this.DisposeAsync();
		}

		private async Task SendResponse(HttpRequest Request, HttpResponse Response, HttpException ex,
			bool CloseAfterTransmission, params KeyValuePair<string, string>[] HeaderFields)
		{
			bool DisposeResponse;

			if (Response is null)
			{
				Response = new HttpResponse(this.client, this, this.server, Request)
				{
					StatusCode = ex.StatusCode,
					StatusMessage = ex.Message,
					ContentLength = null,
					ContentType = null,
					ContentLanguage = null
				};

				DisposeResponse = true;
			}
			else
			{
				Response.StatusCode = ex.StatusCode;
				Response.StatusMessage = ex.Message;
				Response.ContentLength = null;
				Response.ContentType = null;
				Response.ContentLanguage = null;

				DisposeResponse = false;
			}

			try
			{
				foreach (KeyValuePair<string, string> P in HeaderFields)
					Response.SetHeader(P.Key, P.Value);

				if (CloseAfterTransmission && this.http1)
					Response.CloseAfterResponse = true;

				// HTTP/2 responses are sent from a separate task, as flow control can wait for frames received on the
				// connection. An interim (1xx) response is only a HEADERS frame, which is not flow controlled. It is sent
				// directly, before the frames that follow are processed, so it precedes the final response.

				if (Request?.Http2Stream is null || Response.StatusCode < 200)
				{
					if (ex is null)
						await Response.SendResponse();
					else
						await Response.SendResponse(ex);
				}
				else
				{
					bool DisposeResponse2 = DisposeResponse;
					DisposeResponse = false;

					Task _ = Task.Run(async () =>
					{
						try
						{
							if (ex is null)
								await Response.SendResponse();
							else
								await Response.SendResponse(ex);
						}
						catch (Exception)
						{
							// Ignore
						}
						finally
						{
							if (DisposeResponse2)
								await Response.DisposeAsync();
						}
					});
				}
			}
			finally
			{
				if (DisposeResponse)
					await Response.DisposeAsync();
			}
		}

		/// <summary>
		/// Upgrades an HTTP/1.1 connection to a web-socket.
		/// </summary>
		/// <param name="Socket">Web-socket</param>
		internal Task Upgrade(WebSocket Socket)
		{
			lock (this.synchObj)
			{
				if (!this.disposed)
				{
					this.webSocket = Socket;
					this.client?.OnReceivedReset(this.Client_OnReceivedWebSocket);

					return Task.CompletedTask;
				}
			}

			return Socket.ReceptionEnded(true);
		}

		/// <summary>
		/// Adds a web-socket that is streamed over the HTTP/2 connection.
		/// </summary>
		/// <param name="Socket">Web-socket</param>
		/// <returns>If added. If not, the client has disconnected.</returns>
		internal bool AddWebSocket(WebSocket Socket)
		{
			lock (this.synchObj)
			{
				if (this.disposed)
					return false;

				if (this.http2WebSockets is null)
					this.http2WebSockets = new Dictionary<int, WebSocket>();

				this.http2WebSockets[Socket.HttpStream.StreamId] = Socket;

				return true;
			}
		}

		/// <summary>
		/// Removes a web-socket that is streamed over the HTTP/2 connection, and its stream.
		/// </summary>
		/// <param name="Socket">Web-socket</param>
		internal void RemoveWebSocket(WebSocket Socket)
		{
			lock (this.synchObj)
			{
				this.http2WebSockets?.Remove(Socket.HttpStream.StreamId);
			}

			this.flowControl?.RemoveStream(Socket.HttpStream);
		}

		/// <summary>
		/// If the connection has been upgraded to a web socket, or if web-sockets are streamed over it.
		/// </summary>
		public bool HasWebSocket
		{
			get
			{
				lock (this.synchObj)
				{
					return !(this.webSocket is null) || (this.http2WebSockets?.Count ?? 0) > 0;
				}
			}
		}

		/// <summary>
		/// Checks if the connection is live.
		/// </summary>
		/// <returns>If the connection is still live.</returns>
		internal bool CheckLive()
		{
			try
			{
				if (this.disposed)
					return false;

				if (!this.client.Connected)
					return false;

#if WINDOWS_UWP
				return true;
#else

				// https://msdn.microsoft.com/en-us/library/system.net.sockets.socket.connected.aspx

				Socket Socket = this.client.Client.Client;
				bool BlockingBak = Socket.Blocking;
				try
				{
					byte[] Temp = new byte[1];

					Socket.Blocking = false;
					Socket.Send(Temp, 0, 0);

					return true;
				}
				catch (SocketException ex)
				{
					int Win32ErrorCode = ex.HResult & 0xFFFF;

					if (Win32ErrorCode == 10035)    // WSAEWOULDBLOCK
						return true;
					else
						return false;
				}
				finally
				{
					Socket.Blocking = BlockingBak;
				}
#endif
			}
			catch (Exception)
			{
				return false;
			}
		}

	}
}
