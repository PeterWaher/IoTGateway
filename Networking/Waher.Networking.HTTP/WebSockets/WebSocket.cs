using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking.HTTP.HTTP2;
using Waher.Runtime.Collections;
using Waher.Runtime.IO;
using Waher.Runtime.Temporary;

namespace Waher.Networking.HTTP.WebSockets
{
	/// <summary>
	/// Class handling a web-socket.
	/// </summary>
	public class WebSocket : IDisposableAsync
	{
		/// <summary>
		/// Time a client has to disconnect after having broken the protocol, or to answer when the server closes a web-socket streamed over
		/// HTTP/2. If the web-socket ended at once, a client that is still sending data might not receive the reason.
		/// </summary>
		private const int DisconnectTimeoutMs = 5000;

		private object tag = null;

		private readonly WebSocketListener listener;
		private readonly HttpRequest httpRequest;
		private readonly HttpResponse httpResponse;
		private readonly Http2Stream http2Stream;
		private readonly byte[] mask = new byte[4];
		private readonly bool http2;
		private readonly object synchObj = new object();
		private HttpClientConnection connection;
		private WebSocketOpcode opCode;
		private WebSocketOpcode controlOpCode;
		private Stream payload = null;
		private Stream payloadBak = null;
		private byte[] pendingData = null;                                  // Data received, but not processed.
		private int nrPending = 0;                                          // Number of bytes in pendingData.
		private TaskCompletionSource<bool> pendingDataProcessed = null;     // Set, if the connection waits until pending data has been processed.
		private int state = 0;
		private int payloadLen;
		private int payloadOffset;
		private byte rsv;
		private bool fin;
		private bool masked;
		private bool controlFrame;
		private bool writingFragments = false;
		private bool connected = false;             // If the application has been informed about the web-socket.
		private bool processing = false;            // If received data is being processed.
		private bool processingPending = false;     // If it is pending data that is being processed.
		private bool receptionStopped = false;      // If received data is ignored.
		private bool receptionEnded = false;        // If nothing more will be received.
		private bool disconnected = false;          // If nothing more can be sent either.
		private bool disposedRaised = false;        // If the application has been informed that the web-socket has been disposed.
		private volatile int nrFrames = 0;          // Number of frames processed.
		private volatile bool closeReceived = false;
		private volatile bool closed = false;
		private volatile bool disposed = false;

		internal WebSocket(WebSocketListener WebSocketListener, HttpRequest Request,
			HttpResponse Response)
		{
			this.listener = WebSocketListener;
			this.httpRequest = Request;
			this.httpResponse = Response;
			this.http2Stream = null;
			this.connection = Request.clientConnection;
			this.http2 = false;
		}

		internal WebSocket(WebSocketListener WebSocketListener, Http2Stream Stream,
			HttpRequest Request, HttpResponse Response)
		{
			this.listener = WebSocketListener;
			this.httpRequest = Request;
			this.httpResponse = Response;
			this.http2Stream = Stream;
			this.connection = Stream.Connection;
			this.http2 = true;
		}

		/// <summary>
		/// Original HTTP request made to upgrade the connection to a WebSocket connection.
		/// </summary>
		public HttpRequest HttpRequest => this.httpRequest;

		/// <summary>
		/// Original HTTP response used when connection was upgrades to a WebSocket connection.
		/// </summary>
		public HttpResponse HttpResponse => this.httpResponse;

		/// <summary>
		/// HTTP/2 stream upgraded to a WebSocket.
		/// </summary>
		public Http2Stream HttpStream => this.http2Stream;

		/// <summary>
		/// If Web Socket is streamed over an HTTP/2 stream.
		/// </summary>
		public bool Http2 => this.http2;

		/// <summary>
		/// Applications can use this property to attach a value of any type to the 
		/// websocket connection.
		/// </summary>
		public object Tag
		{
			get => this.tag;
			set => this.tag = value;
		}

#if !WINDOWS_UWP
		/// <summary>
		/// If the web-socket is encrypted or not.
		/// </summary>
		public bool Encrypted
		{
			get { return this.httpRequest?.clientConnection?.Encrypted ?? false; }
		}
#endif
		/// <summary>
		/// Current client connection
		/// </summary>
		public BinaryTcpClient ClientConnection => this.connection?.Client;

		/// <summary>
		/// Disposes the object.
		/// </summary>
		[Obsolete("Use the DisposeAsync() method.")]
		public void Dispose()
		{
			this.DisposeAsync().Wait();
		}

		/// <summary>
		/// Closes the connection and disposes of all resources. If the web-socket is streamed over HTTP/2, only its stream is closed, as the
		/// connection is shared with other streams.
		/// </summary>
		public async Task DisposeAsync()
		{
			HttpClientConnection Connection;
			bool RaiseDisposed;
			bool Sending;

			lock (this.synchObj)
			{
				if (this.disposed)
					return;

				this.disposed = true;
				this.closed = true;
				this.receptionStopped = true;
				this.pendingDataProcessed?.TrySetResult(true);

				// If the application has not registered its event handlers yet, the event is raised when it has.
				RaiseDisposed = this.connected || !(this.Disposed is null);
				this.disposedRaised = RaiseDisposed;

				Connection = this.connection;
			}

			this.ClearPayload();
			this.EndOutput(null);
			await this.ClearQueue();		// Will not be sent. Those who wait for it do not have to wait until the frame being sent has been received.

			if (!this.http2)
			{
				if (!(Connection is null))
					await Connection.DisposeAsync();
			}
			else
			{
				lock (this.queue)
				{
					Sending = this.sending;
				}

				if (Sending)
				{
					Task _ = this.http2Stream.Connection.CloseIfNotReceived(() =>
					{
						lock (this.queue)
						{
							return this.sending;
						}
					});
				}
			}

			this.connection = null;

			if (RaiseDisposed)
				await this.Disposed.Raise(this, EventArgs.Empty, false);
		}

		/// <summary>
		/// Removes what has been received of a message, when the rest of it will not be processed. A large message is stored in a temporary
		/// file.
		/// </summary>
		private void ClearPayload()
		{
			Stream Payload;
			Stream PayloadBak;

			lock (this.synchObj)
			{
				if (this.processing)
					return;     // Called again when the data has been processed.

				Payload = this.payload;
				PayloadBak = this.payloadBak;

				this.payload = null;
				this.payloadBak = null;
			}

			try
			{
				Payload?.Dispose();
				PayloadBak?.Dispose();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Event raised when socket has been disposed.
		/// </summary>
		public event EventHandlerAsync Disposed = null;

		/// <summary>
		/// Called when data has been received over HTTP/1.1. The connection is only used by the web-socket, so the data is processed before
		/// more data is read.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Data buffer.</param>
		/// <param name="Offset">Offset into buffer where received data begins.</param>
		/// <param name="NrRead">Number of bytes received.</param>
		/// <returns>If the connection should continue to read data.</returns>
		internal async Task<bool> WebSocketDataReceived(bool ConstantBuffer, byte[] Data, int Offset, int NrRead)
		{
			Task Processed = null;

			this.SniffReceivedData(ConstantBuffer, Data, Offset, NrRead);

			lock (this.synchObj)
			{
				if (this.receptionStopped)
					return true;	// If data was not read, a disconnected client would not be noticed.

				if (this.connected && !this.processing)
					this.processing = true;
				else
				{
					// Applications register event handlers when the listener raises its Connected event, after the response has been sent. Data
					// received before that is processed afterwards, so that it is not lost.

					this.AddPendingDataLocked(Data, Offset, NrRead);

					if (this.pendingDataProcessed is null)
						this.pendingDataProcessed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

					Processed = this.pendingDataProcessed.Task;
				}
			}

			if (!(Processed is null))
			{
				await Processed;
				return true;
			}

			bool Continue = await this.TryProcessData(Data, Offset, NrRead);
			bool Stopped;

			lock (this.synchObj)
			{
				if (!Continue)
					this.receptionStopped = true;

				this.processing = false;
				Stopped = this.receptionStopped;
			}

			if (Stopped)
				this.ClearPayload();

			if (!Continue)
				await this.StopReception();

			return true;
		}

		/// <summary>
		/// Called when data has been received over HTTP/2. The connection is shared, and does not wait until the data has been processed: If an
		/// event handler has to wait, frames sent to other streams must still be received, and also the frames in which the client accepts more
		/// data.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Data buffer.</param>
		/// <param name="Offset">Offset into buffer where received data begins.</param>
		/// <param name="NrRead">Number of bytes received.</param>
		/// <returns>If the data will be processed. If so, the client can send more data on the stream when that has been done. This limits the
		/// amount of data that has to be kept in memory.</returns>
		internal bool StreamDataReceived(bool ConstantBuffer, byte[] Data, int Offset, int NrRead)
		{
			if (NrRead <= 0)
				return true;

			this.SniffReceivedData(ConstantBuffer, Data, Offset, NrRead);

			lock (this.synchObj)
			{
				if (this.receptionStopped)
					return false;

				this.AddPendingDataLocked(Data, Offset, NrRead);

				if (!this.connected || this.processing)
					return true;

				this.processing = true;
				this.processingPending = true;
			}

			Task _ = this.ProcessPendingData();		// Not awaited.

			return true;
		}

		private void SniffReceivedData(bool ConstantBuffer, byte[] Data, int Offset, int NrRead)
		{
			HttpClientConnection Connection = this.connection;

			if (Connection?.HasSniffers ?? false)
				Connection.ReceiveBinary(ConstantBuffer, Data, Offset, NrRead);
		}

		private void AddPendingDataLocked(byte[] Data, int Offset, int NrRead)
		{
			int Size = this.nrPending + NrRead;

			if (this.pendingData is null)
				this.pendingData = new byte[Size];
			else if (Size > this.pendingData.Length)
				Array.Resize(ref this.pendingData, Math.Max(Size, this.pendingData.Length * 2));

			Buffer.BlockCopy(Data, Offset, this.pendingData, this.nrPending, NrRead);
			this.nrPending = Size;
		}

		/// <summary>
		/// Called after the <see cref="WebSocketListener.Connected"/> event has been raised, when the application can receive events. Data
		/// received before that is processed now.
		/// </summary>
		internal Task ApplicationReady()
		{
			bool RaiseDisposed = false;

			lock (this.synchObj)
			{
				this.connected = true;

				if (!this.disposed)
				{
					this.processing = true;
					this.processingPending = true;
				}
				else if (this.disposedRaised)
					return Task.CompletedTask;
				else
				{
					this.disposedRaised = true;
					RaiseDisposed = true;
				}
			}

			if (RaiseDisposed)
				return this.Disposed.Raise(this, EventArgs.Empty, false);

			Task Result = this.ProcessPendingData();

			return this.http2 ? Task.CompletedTask : Result;
		}

		/// <summary>
		/// Processes pending data, until there is none left. If the client has disconnected, the web-socket is disposed afterwards.
		/// </summary>
		private async Task ProcessPendingData()
		{
			try
			{
				byte[] Data;
				int NrBytes;
				int Offset;
				int Count;
				bool Continue = true;
				bool Stopped;
				bool Ended;

				while (true)
				{
					lock (this.synchObj)
					{
						Data = this.pendingData;
						NrBytes = this.nrPending;

						this.pendingData = null;
						this.nrPending = 0;

						if (this.receptionStopped || NrBytes == 0)
						{
							this.processing = false;
							this.processingPending = false;

							this.pendingDataProcessed?.TrySetResult(true);
							this.pendingDataProcessed = null;

							Stopped = this.receptionStopped;
							Ended = this.receptionEnded;
							break;
						}
					}

					for (Offset = 0; Offset < NrBytes; Offset += Count)
					{
						Count = NrBytes - Offset;

						if (Continue)
						{
							if (this.http2)
								Count = Math.Min(Count, this.http2Stream.InputWindowThreshold);

							Continue = await this.TryProcessData(Data, Offset, Count);

							if (!Continue)
							{
								lock (this.synchObj)
								{
									this.receptionStopped = true;	// The rest is ignored.
								}
							}
						}

						if (this.http2)
							await this.http2Stream.ReturnInputWindow(Count);
					}
				}

				if (Stopped)
				{
					this.ClearPayload();

					if (this.http2)
						await this.http2Stream.ReturnInputWindow(NrBytes);	// Ignored
				}

				if (!Continue)
					await this.StopReception();

				if (Ended)
					await this.DisposeAfterReception();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Stops receiving data, as close frames have been exchanged, or as the client has broken the protocol. The server closes the
		/// connection, or the stream (RFC 6455, §7.1.1).
		/// </summary>
		private Task StopReception()
		{
			if (this.closeReceived)
				return this.DisposeWhenSent();

			this.DisposeLater();

			return Task.CompletedTask;
		}

		/// <summary>
		/// Called when nothing more will be received from the client. The web-socket is disposed when the application has received the events
		/// for the data that was received before that.
		/// </summary>
		/// <param name="Disconnected">If nothing more can be sent either, as the connection (or the stream) no longer exists, or as it should
		/// be closed.</param>
		internal Task ReceptionEnded(bool Disconnected)
		{
			bool First;

			lock (this.synchObj)
			{
				if (this.disposed)
					return Task.CompletedTask;

				First = !this.receptionEnded;
				this.receptionEnded = true;

				if (Disconnected)
				{
					this.disconnected = true;
					this.closed = true;
				}
			}

			if (Disconnected)
				this.EndOutput(null);	// An event handler might be waiting for the client to receive a message.

			lock (this.synchObj)
			{
				if (this.IsApplicationBusyLocked)
				{
					if (First)
						Task.Run(() => this.DisposeIfStalled());

					return Task.CompletedTask;
				}
			}

			return this.DisposeAfterReception();
		}

		/// <summary>
		/// If the application is not ready yet, or is processing data received earlier.
		/// </summary>
		private bool IsApplicationBusyLocked => !this.connected || this.processingPending;

		/// <summary>
		/// Disposes the web-socket when the application makes no progress. An event handler can, for instance, send data until it is informed
		/// that the web-socket has been disposed.
		/// </summary>
		private async Task DisposeIfStalled()
		{
			int Nr;

			do
			{
				Nr = this.nrFrames;
				await Task.Delay(DisconnectTimeoutMs);

				lock (this.synchObj)
				{
					if (this.disposed || !this.IsApplicationBusyLocked)
						return;
				}
			}
			while (this.nrFrames != Nr);

			await this.DisposeAsync();
		}

		private Task DisposeAfterReception()
		{
			// The answer to a close frame, or the reason why the web-socket has been closed, is sent first.

			if (this.receptionStopped && !this.disconnected)
				return this.DisposeWhenSent();
			else
				return this.DisposeAsync();
		}

		/// <summary>
		/// Disposes the web-socket, when all queued frames have been sent.
		/// </summary>
		private Task DisposeWhenSent()
		{
			lock (this.queue)
			{
				if (this.writing)
				{
					this.disposeWhenSent = true;
					return Task.CompletedTask;
				}
			}

			return this.DisposeAsync();
		}

		/// <summary>
		/// Disposes the web-socket after some time, if the client has not disconnected before that.
		/// </summary>
		private void DisposeLater()
		{
			Task.Delay(DisconnectTimeoutMs).ContinueWith((_) => this.ReceptionEnded(true));
		}

		private async Task<bool> TryProcessData(byte[] Data, int Offset, int NrRead)
		{
			try
			{
				return await this.ProcessData(Data, Offset, NrRead);
			}
			catch (Exception ex)
			{
				if (!this.disposed)
				{
					// Part of a message is missing, for instance because the disk is full.

					Log.Exception(ex);
					await this.Close(WebSocketCloseStatus.UnexpectedCondition, "Unable to process message.");
				}

				return false;
			}
		}

		private async Task<bool> ProcessData(byte[] Data, int Offset, int NrRead)
		{
			int End = Offset + NrRead;
			bool Again = false;

			while ((Offset < End || Again) && !this.disposed)	// An event handler can dispose the web-socket.
			{
				switch (this.state)
				{
					case 0: // Waiting for first byte
						byte b = Data[Offset++];

						this.fin = (b & 128) != 0;
						this.rsv = (byte)(b & 0x70);
						this.opCode = (WebSocketOpcode)(b & 15);
						this.controlFrame = (b & 8) != 0;
						this.payload = null;
						this.state++;

						if (this.controlFrame)
							this.controlOpCode = this.opCode;

						if (this.rsv != 0)
						{
							await this.Close(WebSocketCloseStatus.ProtocolError, "RSV must be 0.");
							return false;
						}

						if (this.controlFrame && !this.fin)
						{
							await this.Close(WebSocketCloseStatus.ProtocolError, "FIN must be 1 in control frames.");
							return false;
						}

						break;

					case 1: // Waiting for payload length
						b = Data[Offset++];

						this.masked = (b & 128) != 0;
						this.payloadLen = b & 127;

						if (!this.masked)
						{
							await this.Close(WebSocketCloseStatus.ProtocolError, "Payload must be masked.");
							return false;
						}

						if (this.controlFrame && this.payloadLen >= 126)
						{
							await this.Close(WebSocketCloseStatus.ProtocolError, "Control frame too large.");
							return false;
						}

						switch (this.payloadLen)
						{
							case 126:
								this.payloadLen = 0;
								this.state += 7;
								break;

							case 127:
								this.payloadLen = 0;
								this.state++;
								break;

							default:
								this.state += 9;
								break;
						}
						break;

					case 2: // Waiting for extended payload length
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 8:
					case 9:
						if (this.payloadLen > int.MaxValue >> 8)
						{
							await this.Close(WebSocketCloseStatus.TooBig, "Payload larger than maximum allowed payload.");
							return false;
						}

						this.payloadLen <<= 8;
						this.payloadLen |= Data[Offset++];

						if (++this.state == 10)
							Again = true;
						break;

					case 10:    // Creating payload recipient
						Again = false;
						if (this.controlFrame)
						{
							this.payloadBak = this.payload;

							if (this.payloadLen > 0)
								this.payload = new MemoryStream(new byte[this.payloadLen]);
							else
								this.payload = null;
						}
						else
						{
							// The limit applies to the entire message. The message can consist of any number of frames.

							if ((this.payload?.Length ?? 0) + this.payloadLen > this.MaximumPayloadSize)
							{
								await this.Close(WebSocketCloseStatus.TooBig, "Payload larger than maximum allowed payload.");
								return false;
							}

							if (this.payload is null)
							{
								if (!this.fin || this.payloadLen >= 65536)
									this.payload = new TemporaryStream();
								else
									this.payload = new MemoryStream(new byte[this.payloadLen]);
							}
						}

						this.payloadOffset = 0;

						if (this.masked)
							this.state++;
						else
						{
							this.state += 5;
							Again = true;
						}
						break;

					case 11:    // Receiving bit-mask
					case 12:
					case 13:
					case 14:
						this.mask[this.state - 11] = Data[Offset++];
						Again = ++this.state == 15;		// A frame without payload is complete.
						break;

					case 15:    // Checking if there's any payload to receive in the frame.
						if (this.payloadLen == 0)
							this.state += 2;
						else
						{
							this.state++;
							Again = false;
						}
						break;

					case 16:    // Receiving payload
						int i = End - Offset;
						int j = this.payloadLen - this.payloadOffset;
						if (i > j)
							i = j;

						if (this.masked)
						{
							int i1 = Offset;
							int i2 = this.payloadOffset & 3;

							for (j = 0; j < i; j++)
							{
								Data[i1++] ^= this.mask[i2++];
								i2 &= 3;
							}
						}

						this.payload.Write(Data, Offset, i);

						Offset += i;
						this.payloadOffset += i;

						if (this.payloadOffset >= this.payloadLen)
						{
							this.state++;
							Again = true;
						}
						break;

					case 17:    // Process payload
						Again = false;
						this.nrFrames++;

						if (this.controlFrame)
						{
							switch (this.controlOpCode)
							{
								case WebSocketOpcode.Close:
									this.closeReceived = true;

									if (!(this.payload is null))
										this.payload.Position = 0;

									ushort? Code = null;
									string Reason = null;

									if (this.payloadLen >= 2)
									{
										i = this.payload.ReadByte();
										i <<= 8;
										i |= this.payload.ReadByte();
										Code = (ushort)i;

										if (this.payloadLen > 2)
										{
											byte[] Bin = new byte[this.payloadLen - 2];
											await this.payload.ReadAllAsync(Bin);
											Reason = Encoding.UTF8.GetString(Bin);
										}
									}

									await this.RaiseClosed(Code, Reason);

									if (!this.closed)
									{
										if (Code.HasValue)
											await this.Close(Code.Value, Reason);
										else
											await this.Close();
									}

									return false;

								case WebSocketOpcode.Ping:
									await this.Pong();
									await this.RaiseHeartbeat();
									break;

								case WebSocketOpcode.Pong:
									await this.RaiseHeartbeat();
									break;
							}

							this.payload?.Dispose();
							this.payload = this.payloadBak;
							this.payloadBak = null;

							if (!(this.payload is null))
								this.state++;
							else
								this.state = 0;
						}
						else if (this.fin)
						{
							try
							{
								this.payload.Position = 0;

								i = (int)this.payload.Length;

								switch (this.opCode)
								{
									case WebSocketOpcode.Text:
										if (i > this.listener.MaximumTextPayloadSize)
											await this.RaiseBinaryReceived(this.payload);
										else
										{
											byte[] Bin = new byte[i];
											await this.payload.ReadAllAsync(Bin, 0, i);
											string Text = Encoding.UTF8.GetString(Bin);
											await this.RaiseTextReceived(Text);
										}
										break;

									case WebSocketOpcode.Binary:
										await this.RaiseBinaryReceived(this.payload);
										break;
								}
							}
							finally
							{
								this.state = 0;

								this.payload?.Dispose();
								this.payload = null;
							}
						}
						else
							this.state++;
						break;

					case 18:    // Receiving first byte of next fragment
						b = Data[Offset++];

						this.fin = (b & 128) != 0;
						this.rsv = (byte)(b & 0x70);
						this.controlFrame = (b & 8) != 0;

						if (this.controlFrame)
							this.controlOpCode = (WebSocketOpcode)(b & 15);

						this.state = 1;

						if (this.rsv != 0)
						{
							await this.Close(WebSocketCloseStatus.ProtocolError, "RSV must be 0.");
							return false;
						}
						break;
				}
			}

			return true;
		}

		/// <summary>
		/// Maximum size of the message being received. Text that is too long to be received as text, is received as binary data.
		/// </summary>
		private int MaximumPayloadSize
		{
			get
			{
				int Result = this.listener.MaximumBinaryPayloadSize;

				if (this.opCode == WebSocketOpcode.Text)
					Result = Math.Max(Result, this.listener.MaximumTextPayloadSize);

				return Result;
			}
		}

		/// <summary>
		/// Event raised when a remote party closed a connection.
		/// </summary>
		public event EventHandlerAsync<WebSocketClosedEventArgs> Closed = null;

		private Task RaiseClosed(ushort? Code, string Reason)
		{
			return this.Closed.Raise(this, new WebSocketClosedEventArgs(this, Code, Reason), false);
		}

		/// <summary>
		/// Event raised when binary payload has been received.
		/// </summary>
		public event EventHandlerAsync<WebSocketBinaryEventArgs> BinaryReceived = null;

		private Task RaiseBinaryReceived(Stream Payload)
		{
			return this.BinaryReceived.Raise(this, new WebSocketBinaryEventArgs(this, Payload));
		}

		/// <summary>
		/// Event raised when text payload has been received.
		/// </summary>
		public event EventHandlerAsync<WebSocketTextEventArgs> TextReceived = null;

		internal Task RaiseTextReceived(string Payload)
		{
			return this.TextReceived.Raise(this, new WebSocketTextEventArgs(this, Payload));
		}

		/// <summary>
		/// Sends a frame. If another frame is being sent, the frame is queued, and sent afterwards.
		/// </summary>
		/// <param name="Frame">Binary encoding of frame.</param>
		/// <param name="Last">If it is a close frame. Nothing can be sent after it.</param>
		/// <param name="Callback">Method to call when the frame has been sent, or if it could not be sent.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		/// <returns>If the frame has been sent, or queued.</returns>
		private async Task<bool> BeginWriteRaw(byte[] Frame, bool Last, EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			OutputRec Rec = new OutputRec()
			{
				Data = Frame,
				Last = Last,
				Callback = Callback,
				State = State
			};

			bool Refused = false;

			lock (this.queue)
			{
				if (this.lastQueued)
					Refused = true;
				else
				{
					this.lastQueued = Last;

					if (this.writing)
					{
						this.queue.Add(Rec);
						return true;
					}

					this.writing = true;
					this.sending = true;
				}
			}

			if (Refused)
			{
				await this.RaiseSent(Rec, false);
				return false;
			}

			if (!await this.SendFrame(Rec))
			{
				await this.OutputFailed();
				return false;
			}

			bool More;

			lock (this.queue)
			{
				More = this.queue.HasFirstItem;
			}

			// The sender of this frame does not have to wait for frames sent by others.

			if (More)
			{
				Task _ = Task.Run(() => this.SendQueue());
			}
			else
				await this.SendQueue();

			return true;
		}

		private async Task SendQueue()
		{
			try
			{
				OutputRec Rec;
				bool Ended;
				bool Dispose;

				while (true)
				{
					lock (this.queue)
					{
						Ended = this.outputEnded;

						if (Ended || !this.queue.HasFirstItem)
						{
							this.writing = false;
							Dispose = this.disposeWhenSent;
							break;
						}

						Rec = this.queue.RemoveFirst();
						this.sending = true;
					}

					if (!await this.SendFrame(Rec))
					{
						await this.OutputFailed();
						return;
					}
				}

				if (Ended)
					await this.ClearQueue();

				if (Dispose)
					await this.DisposeAsync();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private async Task<bool> SendFrame(OutputRec Rec)
		{
			bool Sent;
			bool Ended;

			try
			{
				if (this.http2)
					Sent = await this.http2Stream.TryWriteAllData(true, Rec.Data, 0, Rec.Data.Length, Rec.Last, null);
				else
					Sent = await this.httpResponse.WriteRawAsync(true, Rec.Data);
			}
			catch (Exception)
			{
				Sent = false;	// Connection closed.
			}

			lock (this.queue)
			{
				this.sending = false;
				this.interrupted = !Sent;
				Ended = this.outputEnded;
			}

			if (this.http2)
			{
				if (Ended)
					this.EndStream();           // The web-socket was disposed while the frame was being sent.
				else if (Sent && Rec.Last && !this.closeReceived)
					this.DisposeLater();        // If the client does not answer.
			}

			await this.RaiseSent(Rec, Sent);

			return Sent;
		}

		private Task RaiseSent(OutputRec Rec, bool Sent)
		{
			if (Rec.Callback is null)
				return Task.CompletedTask;
			else
				return Rec.Callback.Raise(this, new DeliveryEventArgs(Rec.State, Sent));
		}

		private async Task OutputFailed()
		{
			this.EndOutput(null);

			await this.ClearQueue();
			await this.ReceptionEnded(true);
		}

		private async Task ClearQueue()
		{
			OutputRec[] Records;

			lock (this.queue)
			{
				Records = this.queue.ToArray();
				this.queue.Clear();
			}

			foreach (OutputRec Rec in Records)
				await this.RaiseSent(Rec, false);
		}

		/// <summary>
		/// Ends the output of the web-socket. If it is streamed over HTTP/2, the stream is ended. If a frame is being sent, this is done by the
		/// thread sending it, as nothing can be sent on a stream that has ended.
		/// </summary>
		/// <param name="ErrorCode">Error code to return to the client, if it has made an error on the stream.</param>
		private void EndOutput(Http2Error? ErrorCode)
		{
			bool Sending;

			lock (this.queue)
			{
				if (this.outputEnded)
					return;

				this.outputEnded = true;
				this.lastQueued = true;
				this.streamError = ErrorCode;

				Sending = this.sending;
			}

			if (this.http2)
			{
				this.http2Stream.Connection.RemoveWebSocket(this);	// A frame waiting for the client to accept more data is interrupted.

				if (!Sending)
					this.EndStream();
			}
		}

		/// <summary>
		/// Informs the client that the HTTP/2 stream of the web-socket has ended, unless the client already knows.
		/// </summary>
		private void EndStream()
		{
			Http2Error? ErrorCode = this.streamError;

			if (!ErrorCode.HasValue)
			{
				if (this.http2Stream.IsReset)
					return;

				if (this.http2Stream.EndedByServer)
				{
					if (this.closeReceived || this.http2Stream.EndedByClient)
						return;

					ErrorCode = Http2Error.NoError;		// The client should end its part of the stream also, but has made no error (RFC 9113, §8.1).
				}
				else if (this.interrupted)
					ErrorCode = Http2Error.Cancel;		// Corresponds to an interrupted TCP connection (RFC 8441, §5).
			}

			this.http2Stream.End(ErrorCode);
		}

		/// <summary>
		/// Ends the web-socket, as the client has made an error on its HTTP/2 stream.
		/// </summary>
		/// <param name="ErrorCode">Error code to return to the client.</param>
		internal Task Abort(Http2Error ErrorCode)
		{
			this.EndOutput(ErrorCode);
			return this.ReceptionEnded(true);
		}

		private readonly ChunkedList<OutputRec> queue = new ChunkedList<OutputRec>();
		private Http2Error? streamError = null;
		private bool writing = false;               // If a task sends frames. Other tasks add frames to the queue.
		private bool sending = false;               // If a frame is being sent.
		private bool interrupted = false;           // If the client has not received an entire frame.
		private bool lastQueued = false;            // If no more frames can be sent.
		private bool outputEnded = false;           // If queued frames are not sent either.
		private bool disposeWhenSent = false;

		private class OutputRec
		{
			public byte[] Data;
			public bool Last;
			public EventHandlerAsync<DeliveryEventArgs> Callback;
			public object State;
		}

		/// <summary>
		/// Sends a text payload, possibly in multiple frames.
		/// </summary>
		/// <param name="Payload">Text to send.</param>
		/// <param name="MaxFrameLength">Maximum number of characters in each frame.</param>
		/// <returns>If able to send payload.</returns>
		public async Task<bool> Send(string Payload, int MaxFrameLength)
		{
			int c = Payload.Length;

			if (c <= MaxFrameLength)
				return await this.Send(Payload, false);
			else
			{
				int i = 0;
				while (i < c)
				{
					int j = Math.Min(i + MaxFrameLength, c);
					string s = Payload.Substring(i, j - i);
					i = j;
					if (!await this.Send(s, i < c))
						return false;
				}

				return true;
			}
		}

		/// <summary>
		/// Sends a text payload.
		/// </summary>
		/// <param name="Payload">Text to send.</param>
		/// <returns>If able to send payload.</returns>
		public Task<bool> Send(string Payload)
		{
			return this.Send(Payload, false, null, null);
		}

		/// <summary>
		/// Sends a text payload.
		/// </summary>
		/// <param name="Payload">Text to send.</param>
		/// <param name="More">If text is fragmented, and more is to come.</param>
		/// <returns>If able to send payload.</returns>
		public Task<bool> Send(string Payload, bool More)
		{
			return this.Send(Payload, More, null, null);
		}

		/// <summary>
		/// Sends a text payload.
		/// </summary>
		/// <param name="Payload">Text to send.</param>
		/// <param name="More">If text is fragmented, and more is to come.</param>
		/// <param name="Callback">Method to call when callback has been sent.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		/// <returns>If able to send payload.</returns>
		public async Task<bool> Send(string Payload, bool More, EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			if (this.disposed || this.closed)
			{
				if (!(Callback is null))
					await Callback.Raise(this, new DeliveryEventArgs(State, false));

				return false;
			}

			byte[] Frame = this.CreateFrame(Payload, More);
			if (!await this.BeginWriteRaw(Frame, false, Callback, State))
				return false;

			this.connection?.Server?.DataTransmitted(Frame.Length);
			this.connection?.TransmitText(Payload);

			return true;
		}

		/// <summary>
		/// Sends a text payload.
		/// </summary>
		/// <param name="Payload">Text to send.</param>
		/// <returns>If able to send payload.</returns>
		public Task<bool> SendAsync(string Payload)
		{
			return this.SendAsync(Payload, false);
		}

		/// <summary>
		/// Sends a text payload.
		/// </summary>
		/// <param name="Payload">Text to send.</param>
		/// <param name="More">If text is fragmented, and more is to come.</param>
		/// <returns>If able to send payload.</returns>
		public async Task<bool> SendAsync(string Payload, bool More)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

			if (!await this.Send(Payload, More, (Sender, e) =>
			{
				Result.TrySetResult(e.Ok);
				return Task.CompletedTask;
			}, null))
			{
				return false;
			}

			return await Result.Task;
		}

		/// <summary>
		/// Sends a binary payload, possibly in multiple frames.
		/// </summary>
		/// <param name="Payload">Data to send.</param>
		/// <param name="MaxFrameSize">Maximum number of bytes in each frame.</param>
		/// <returns>If able to send payload.</returns>
		public async Task<bool> Send(byte[] Payload, int MaxFrameSize)
		{
			int c = Payload.Length;

			if (c <= MaxFrameSize)
				return await this.Send(Payload, false);
			else
			{
				int i = 0;

				while (i < c)
				{
					int j = Math.Min(i + MaxFrameSize, c);
					byte[] Bin = new byte[j - i];
					Buffer.BlockCopy(Payload, i, Bin, 0, j - i);
					i = j;

					if (!await this.Send(Bin, i < c))
						return false;
				}

				return true;
			}
		}

		/// <summary>
		/// Sends a binary payload.
		/// </summary>
		/// <param name="Payload">Data to send.</param>
		/// <returns>If able to send payload.</returns>
		public Task<bool> Send(byte[] Payload)
		{
			return this.Send(Payload, false, null, null);
		}

		/// <summary>
		/// Sends a binary payload.
		/// </summary>
		/// <param name="Payload">Data to send.</param>
		/// <param name="More">If the data is fragmented, and more is to come.</param>
		/// <returns>If able to send payload.</returns>
		public Task<bool> Send(byte[] Payload, bool More)
		{
			return this.Send(Payload, More, null, null);
		}

		/// <summary>
		/// Sends a binary payload.
		/// </summary>
		/// <param name="Payload">Data to send.</param>
		/// <param name="More">If the data is fragmented, and more is to come.</param>
		/// <param name="Callback">Method to call when callback has been sent.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		/// <returns>If able to send payload.</returns>
		public async Task<bool> Send(byte[] Payload, bool More, EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			if (this.disposed || this.closed)
			{
				if (!(Callback is null))
					await Callback.Raise(this, new DeliveryEventArgs(State, false));

				return false;
			}

			byte[] Frame = this.CreateFrame(Payload, More);
			if (!await this.BeginWriteRaw(Frame, false, Callback, State))
				return false;

			this.connection?.Server?.DataTransmitted(Frame.Length);
			this.connection?.TransmitBinary(true, Frame);

			return true;
		}

		/// <summary>
		/// Sends a binary payload.
		/// </summary>
		/// <param name="Payload">Data to send.</param>
		/// <returns>If able to send payload.</returns>
		public Task<bool> SendAsync(byte[] Payload)
		{
			return this.SendAsync(Payload, false);
		}

		/// <summary>
		/// Sends a binary payload.
		/// </summary>
		/// <param name="Payload">Data to send.</param>
		/// <param name="More">If the data is fragmented, and more is to come.</param>
		/// <returns>If able to send payload.</returns>
		public async Task<bool> SendAsync(byte[] Payload, bool More)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

			if (!await this.Send(Payload, More, (Sender, e) =>
			{
				Result.TrySetResult(e.Ok);
				return Task.CompletedTask;
			}, null))
			{
				return false;
			}

			return await Result.Task;
		}

		private byte[] CreateFrame(string Payload, bool More)
		{
			return this.CreateFrame(Encoding.UTF8.GetBytes(Payload), WebSocketOpcode.Text, More);
		}

		private byte[] CreateFrame(byte[] Payload, bool More)
		{
			return this.CreateFrame(Payload, WebSocketOpcode.Binary, More);
		}

		private byte[] CreateFrame(byte[] Bin, WebSocketOpcode OpCode, bool More)
		{
			if (this.connection?.HasSniffers ?? false)
				this.connection?.Information("WebSocket Frame: " + OpCode.ToString());

			int Len = Bin?.Length ?? 0;
			int c;

			c = Len + 2;
			if (Len >= 126)
			{
				c += 2;
				if (Len >= 65536)
					c += 6;
			}

			byte[] Packet = new byte[c];
			int i, j;
			bool ControlFrame = (int)OpCode >= 8;

			if (this.writingFragments && !ControlFrame)
				Packet[0] = 0;
			else
				Packet[0] = (byte)OpCode;

			if (More)
			{
				if (!ControlFrame)
					this.writingFragments = true;
			}
			else
			{
				Packet[0] |= 0x80;

				if (!ControlFrame)
					this.writingFragments = false;
			}

			if (Len < 126)
			{
				Packet[1] = (byte)Len;
				i = 2;
			}
			else if (Len < 65536)
			{
				Packet[1] = 126;
				Packet[2] = (byte)(Len >> 8);
				Packet[3] = (byte)Len;
				i = 4;
			}
			else
			{
				Packet[1] = 127;

				i = 2;
				for (j = 0; j < 4; j++)
					Packet[i++] = 0;

				i = Len;

				for (j = 0; j < 4; j++)
				{
					Packet[9 - j] = (byte)i;
					i >>= 8;
				}

				i = 10;
			}

			if (Len > 0)
				Buffer.BlockCopy(Bin, 0, Packet, i, Len);

			return Packet;
		}

		/// <summary>
		/// Closes the connection.
		/// </summary>
		public Task Close()
		{
			return this.Close(null, null);
		}

		/// <summary>
		/// Closes the connection.
		/// </summary>
		/// <param name="Callback">Method to call when callback has been sent.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Close(EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			return this.SendClose(this.CreateFrame(null, WebSocketOpcode.Close, false), Callback, State);
		}

		private async Task SendClose(byte[] Frame, EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			this.closed = true;

			if (await this.BeginWriteRaw(Frame, true, Callback, State))
			{
				this.connection?.Server?.DataTransmitted(Frame.Length);
				this.connection?.TransmitBinary(true, Frame);
			}
		}

		/// <summary>
		/// Closes the connection.
		/// </summary>
		/// <param name="Code">Code</param>
		/// <param name="Reason">Reason</param>
		public Task Close(WebSocketCloseStatus Code, string Reason)
		{
			if (this.connection?.HasSniffers ?? false)
				this.LogError(Code, Reason);

			return this.Close((ushort)Code, Reason, null, null);
		}

		private void LogError(WebSocketCloseStatus Code, string Reason)
		{
			switch (Code)
			{
				case WebSocketCloseStatus.Normal:
				case WebSocketCloseStatus.GoingAway:
					this.connection?.Information("WebSocket closed (" + Code.ToString() + "): " + Reason);
					break;

				case WebSocketCloseStatus.ProtocolError:
				case WebSocketCloseStatus.NotAcceptable:
				case WebSocketCloseStatus.NotConsistent:
				case WebSocketCloseStatus.PolicyViolation:
				case WebSocketCloseStatus.TooBig:
				case WebSocketCloseStatus.MissingExtension:
				case WebSocketCloseStatus.UnexpectedCondition:
				default:
					this.connection?.Error("WebSocket closed (" + Code.ToString() + "): " + Reason);
					break;
			}
		}

		/// <summary>
		/// Closes the connection.
		/// </summary>
		/// <param name="Code">Code</param>
		/// <param name="Reason">Reason</param>
		public Task Close(ushort Code, string Reason)
		{
			return this.Close(Code, Reason, null, null);
		}

		/// <summary>
		/// Closes the connection.
		/// </summary>
		/// <param name="Code">Code</param>
		/// <param name="Reason">Reason</param>
		/// <param name="Callback">Method to call when callback has been sent.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Close(WebSocketCloseStatus Code, string Reason, EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			if (this.connection?.HasSniffers ?? false)
				this.LogError(Code, Reason);

			return this.Close((ushort)Code, Reason, Callback, State);
		}

		/// <summary>
		/// Closes the connection.
		/// </summary>
		/// <param name="Code">Code</param>
		/// <param name="Reason">Reason</param>
		/// <param name="Callback">Method to call when callback has been sent.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Close(ushort Code, string Reason, EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			return this.SendClose(this.Encode(Code, Reason), Callback, State);
		}

		/// <summary>
		/// Closes the connection.
		/// </summary>
		public async Task CloseAsync()
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			await this.Close((Sender, e) =>
			{
				Result.TrySetResult(true);
				return Task.CompletedTask;
			}, null);
			await Result.Task;
		}

		/// <summary>
		/// Closes the connection.
		/// </summary>
		/// <param name="Code">Code</param>
		/// <param name="Reason">Reason</param>
		public Task CloseAsync(WebSocketCloseStatus Code, string Reason)
		{
			if (this.connection?.HasSniffers ?? false)
				this.LogError(Code, Reason);

			return this.CloseAsync((ushort)Code, Reason);
		}

		/// <summary>
		/// Closes the connection.
		/// </summary>
		/// <param name="Code">Code</param>
		/// <param name="Reason">Reason</param>
		public async Task CloseAsync(ushort Code, string Reason)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			await this.Close(Code, Reason, (Sender, e) =>
			{
				Result.TrySetResult(true);
				return Task.CompletedTask;
			}, null);
			await Result.Task;
		}

		private byte[] Encode(ushort Code, string Reason)
		{
			byte[] Bin = Encoding.UTF8.GetBytes(Reason ?? string.Empty);
			int c = Bin.Length;
			byte[] Payload = new byte[c + 2];

			Payload[0] = (byte)(Code >> 8);
			Payload[1] = (byte)Code;
			Buffer.BlockCopy(Bin, 0, Payload, 2, c);

			return this.CreateFrame(Payload, WebSocketOpcode.Close, false);
		}

		private async Task Pong()
		{
			byte[] Frame;
			byte[] Bin;

			if (this.payload is null)
				Bin = null;
			else
			{
				int c = (int)this.payload.Length;
				Bin = new byte[c];
				this.payload.Position = 0;
				this.payload.ReadAll(Bin, 0, c);
			}

			Frame = this.CreateFrame(Bin, WebSocketOpcode.Pong, false);

			if (await this.BeginWriteRaw(Frame, false, null, null))
			{
				this.connection?.Server?.DataTransmitted(Frame.Length);
				this.connection?.TransmitBinary(true, Frame);
			}
		}

		/// <summary>
		/// Checks if the connection is live.
		/// </summary>
		/// <returns>If the connection is still live.</returns>
		public bool CheckLive()
		{
			return this.connection?.CheckLive() ?? false;
		}

		/// <summary>
		/// Event raised when a client heart-beat has been received.
		/// </summary>
		public event EventHandlerAsync<WebSocketEventArgs> Heartbeat = null;

		internal Task RaiseHeartbeat()
		{
			return this.Heartbeat.Raise(this, new WebSocketEventArgs(this));
		}

	}
}
