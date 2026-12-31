using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Binary;
using Waher.Content.Xml;
using Waher.Networking.HTTP;
using Waher.Networking.XMPP.Events;
using Waher.Runtime.Temporary;
using Waher.Security;
using Waher.Security.E2EE;

namespace Waher.Networking.XMPP.HTTPX
{
	/// <summary>
	/// Returns a response over XMPP. Large content is sent separately from the response, at the rate the recipient receives it. Only a small part
	/// of it is stored meanwhile.
	/// </summary>
	internal class HttpxResponse : TransferEncoding
	{
		private const int Socks5BlockSize = 49152;
		private const int MaxBytesWaiting = 2 * Socks5BlockSize;	// Content sent in messages, or posted to the recipient, is not included.
		private const int BytesPerPing = 65536;						// If content is sent in messages.
		private const int MaxPings = 4;
		private const int MaxWaitEndedMs = 600000;

		private readonly static Dictionary<string, HttpxResponse> activeStreams = new Dictionary<string, HttpxResponse>();

		private readonly TaskCompletionSource<bool> ended = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		private StringBuilder response = new StringBuilder();
		private readonly XmppClient client;
		private readonly IEndToEndEncryption e2e;
		private readonly InBandBytestreams.IbbClient ibbClient;
		private readonly P2P.SOCKS5.Socks5Proxy socks5Proxy;
		private readonly string id;
		private readonly string to;
		private readonly string from;
		private readonly string postResource;
		private readonly int maxChunkSize;
		private bool? chunked = null;
		private int nr = 0;
		private string streamId = null;
		private byte[] chunk = null;
		private SemaphoreSlim pings = null;					// If content is sent in messages.
		private int nrBytesSincePing = 0;
		private OutgoingByteStream stream = null;			// If content is sent in a stream.
		private PostBackContent postBack = null;			// If content is posted to the recipient.
		private HttpRequest request = null;
		private DateTime lastPing = DateTime.UtcNow;
		private int pos;
		private volatile bool cancelled = false;
		private bool contentSent = false;
		private byte[] tail = null;

		public HttpxResponse(XmppClient Client, IEndToEndEncryption E2e, string Id, string To, string From, int MaxChunkSize,
			string PostResource, InBandBytestreams.IbbClient IbbClient, P2P.SOCKS5.Socks5Proxy Socks5Proxy) : base()
		{
			this.client = Client;
			this.e2e = E2e;
			this.postResource = PostResource;
			this.ibbClient = IbbClient;
			this.socks5Proxy = Socks5Proxy;
			this.id = Id;
			this.to = To;
			this.from = From;
			this.maxChunkSize = MaxChunkSize;
		}

		/// <summary>
		/// Is completed when the XMPP client can process the next stanza, even if the response is not complete. It can be null.
		/// </summary>
		public TaskCompletionSource<bool> NextStanza { get; set; }

		/// <summary>
		/// How long to wait for the recipient to receive the next block of content, in milliseconds, before the response is interrupted.
		/// </summary>
		public int RecipientTimeoutMs { get; set; } = 120000;

		private string Key => this.from + " " + this.streamId;

		private void AssertNotCancelled()
		{
			if (this.cancelled)
				throw new IOException("Stream cancelled.");
		}

		public override async Task BeforeContentAsync(HttpResponse Response, bool ExpectContent)
		{
			this.response.Append("<resp xmlns='");
			this.response.Append(HttpxClient.Namespace);
			this.response.Append("' version='1.1' statusCode='");
			this.response.Append(Response.StatusCode.ToString());
			this.response.Append("' statusMessage='");
			this.response.Append(XML.Encode(Response.StatusMessage));
			this.response.Append("'><headers xmlns='");
			this.response.Append(HttpxClient.NamespaceHeaders);
			this.response.Append("'>");

			if (!ExpectContent)
			{
				// No contents follows. Either there is none, for instance if a file is empty, or only the headers have been requested.

				if (!Response.ContentLength.HasValue && (Response.StatusCode < 100 || Response.StatusCode > 199) &&
					Response.StatusCode != 204 && Response.StatusCode != 304)
				{
					this.response.Append("<header name='Content-Length'>0</header>");
				}
			}
			else if (Response.ContentLength.HasValue)
				this.chunked = (Response.ContentLength.Value > this.maxChunkSize);
			else
				this.chunked = true;

			foreach (KeyValuePair<string, string> P in Response.GetHeaders())
			{
				this.response.Append("<header name='");
				this.response.Append(XML.Encode(P.Key));
				this.response.Append("'>");
				this.response.Append(XML.Encode(P.Value));
				this.response.Append("</header>");
			}

			this.response.Append("</headers>");

			if (this.chunked.HasValue)
			{
				if (this.chunked.Value)
				{
					this.request = Response.Request;

					if (!string.IsNullOrEmpty(this.postResource))
					{
						this.postBack = new PostBackContent(XmppClient.GetBareJID(this.to), !(this.e2e is null));
						this.response.Append("<data><sha256");
						this.response.Append(" e2e='");
						this.response.Append(CommonTypes.Encode(!(this.e2e is null)));
						this.response.Append("'>");
					}
					else
					{
						this.streamId = Guid.NewGuid().ToString().Replace("-", string.Empty);

						lock (activeStreams)
						{
							activeStreams[this.Key] = this;		// The recipient can cancel the transfer, as soon as it has received the response.
						}

						if (!(this.socks5Proxy is null))
						{
							this.response.Append("<data><s5 sid='");
							this.response.Append(this.streamId);
							this.response.Append("' e2e='");
							this.response.Append(CommonTypes.Encode(!(this.e2e is null)));
							this.response.Append("'/></data>");
							await this.ReturnResponse();

							P2P.SOCKS5.OutgoingStream Output = new P2P.SOCKS5.OutgoingStream(this.streamId, this.from, this.to, Socks5BlockSize, this.e2e);

							this.SetStream(Output);

							await this.socks5Proxy.InitiateSession(this.to, this.streamId, this.InitiationCallback, Output);
						}
						else if (!(this.ibbClient is null))
						{
							this.response.Append("<data><ibb sid='");
							this.response.Append(this.streamId);
							this.response.Append("'/></data>");
							await this.ReturnResponse();

							this.SetStream(await this.ibbClient.OpenStream(this.to, this.maxChunkSize, this.streamId, this.e2e));
						}
						else
						{
							this.chunk = new byte[this.maxChunkSize];
							this.pings = new SemaphoreSlim(MaxPings);

							this.response.Append("<data><chunkedBase64 streamId='");
							this.response.Append(this.streamId);
							this.response.Append("'/></data>");
							await this.ReturnResponse();
						}
					}

					this.NextStanza?.TrySetResult(true);
				}
				else
					this.response.Append("<data><base64>");
			}
			else
			{
				await this.ReturnResponse();

				this.contentSent = true;
				this.End();
			}
		}

		private void SetStream(OutgoingByteStream Stream)
		{
			Stream.MaxBytesWaiting = MaxBytesWaiting;
			Stream.RecipientTimeoutMs = this.RecipientTimeoutMs;
			Stream.OnAbort += this.OnAbort;

			lock (activeStreams)
			{
				if (!this.cancelled)
				{
					this.stream = Stream;
					return;
				}
			}

			Stream.Dispose();
			this.AssertNotCancelled();
		}

		private Task InitiationCallback(object Sender, P2P.SOCKS5.StreamEventArgs e)
		{
			if (e.Ok)
				return ((P2P.SOCKS5.OutgoingStream)e.State).Opened(e.Stream);
			else
				return this.OnAbort(Sender, EventArgs.Empty);
		}

		private Task OnAbort(object Sender, EventArgs e)
		{
			this.Cancel();
			return Task.CompletedTask;
		}

		/// <summary>
		/// Is called when all content has been written. The method does not wait for the recipient, as it can be called while the XMPP client
		/// processes a stanza. The recipient could then not reply. Use <see cref="WaitEnded"/> to wait.
		/// </summary>
		public override async Task<bool> ContentSentAsync()
		{
			this.AssertNotCancelled();
			this.contentSent = true;

			if (!(this.postBack is null))
			{
				PostBackContent Content = this.postBack;
				this.postBack = null;

				Task _ = Task.Run(() => this.PostContent(Content));
			}
			else if (!(this.stream is null))
			{
				await this.stream.Close();

				Task _ = this.WaitStreamClosed();
			}
			else
			{
				if (string.IsNullOrEmpty(this.streamId))
					await this.ReturnResponse();
				else
					await this.SendChunk(true);

				this.End();
			}

			return true;
		}

		private async Task WaitStreamClosed()
		{
			await this.stream.WaitClosed();		// Aborts the stream, if the recipient does not receive the rest.
			this.End();
		}

		private async Task PostContent(PostBackContent Content)
		{
			try
			{
				Content.Stream.Position = 0;

				this.response.Append(Convert.ToBase64String(Hashes.ComputeSHA256Hash(Content.Stream)));
				this.response.Append("</sha256></data>");

				await SendPost(this.to, Content, this.postResource, this.client, this.e2e);
				await this.ReturnResponse();
			}
			catch (Exception ex)
			{
				this.client.Exception(ex);
			}
			finally
			{
				Content.Dispose();
				this.End();
			}
		}

		/// <summary>
		/// Is called when nothing more will be sent.
		/// </summary>
		private void End()
		{
			if (!string.IsNullOrEmpty(this.streamId))
			{
				lock (activeStreams)
				{
					activeStreams.Remove(this.Key);
				}
			}

			this.ended.TrySetResult(true);
		}

		/// <summary>
		/// Waits until everything has been sent, or until the response has been interrupted. Resources can return before their responses are
		/// complete. If such a response never ends, the method only waits for ten minutes.
		/// </summary>
		public async Task WaitEnded()
		{
			if (!this.ended.Task.IsCompleted)
			{
				using (CancellationTokenSource Cancel = new CancellationTokenSource())
				{
					await Task.WhenAny(this.ended.Task, Task.Delay(MaxWaitEndedMs, Cancel.Token));
					Cancel.Cancel();
				}
			}
		}

		private async Task ReturnResponse()
		{
			this.AssertNotCancelled();

			if (!(this.response is null))
			{
				StringBuilder Resp = this.response;
				this.response = null;

				if (this.chunked.HasValue && !this.chunked.Value)
				{
					if (!(this.tail is null))
						Resp.Append(Convert.ToBase64String(this.tail));

					Resp.Append("</base64></data>");
				}

				Resp.Append("</resp>");

				if (!(this.e2e is null))
					await this.e2e.SendIqResult(this.client, E2ETransmission.IgnoreIfNotE2E, this.id, this.to, Resp.ToString());
				else
					await this.client.SendIqResult(this.id, this.to, Resp.ToString());
			}
		}

		private static async Task SendPost(string To, PostBackContent Content, string Resource, XmppClient Client,
			IEndToEndEncryption E2e)
		{
			TemporaryStream Encrypted = null;

			try
			{
				using (HttpClient HttpClient = new HttpClient()
				{
					Timeout = TimeSpan.FromMilliseconds(InternetContent.DefaultTimeout)
				})
				{
					long DataLen = Content.Stream.Length;

					Content.Stream.Position = 0;

					using (HttpRequestMessage Request = new HttpRequestMessage()
					{
						RequestUri = new Uri(Resource),
						Method = HttpMethod.Post
					})
					{
						string Referer = null;

						if (!(E2e is null))
						{
							Encrypted = new TemporaryStream();

							IE2eEndpoint EndpointReference = await E2e.Encrypt(Resource, "POST", Client.FullJID, To, Content.Stream, Encrypted);
							if (EndpointReference is null)
							{
								Client.Error("Unable to encrypt response back to recipient.");
								return;
							}

							StringBuilder sb = new StringBuilder();

							if (EndpointReference.Namespace != E2eEndpoint.IoTHarmonizationE2ECurrent)
							{
								sb.Append(EndpointReference.Namespace);
								sb.Append('#');
							}
							
							sb.Append(EndpointReference.LocalName);
							sb.Append(':');

							IE2eSymmetricCipher SymmetricCipher = EndpointReference.DefaultSymmetricCipher;

							if (SymmetricCipher.Namespace != E2eEndpoint.IoTHarmonizationE2ECurrent)
							{
								sb.Append(SymmetricCipher.Namespace);
								sb.Append('#');
							}

							sb.Append(SymmetricCipher.LocalName);

							Request.Headers.Add("Referer", Referer = sb.ToString());

							Content.SetEncrypted(Encrypted);
							Encrypted = null;

							Content.Stream.Position = 0;
						}

						Request.Content = new StreamContent(Content.Stream);
						Request.Content.Headers.ContentType = new MediaTypeHeaderValue(BinaryCodec.DefaultContentType);
						Request.Content.Headers.Add("Origin", To);
						Request.Headers.Add("From", Client.FullJID);

						HttpResponseMessage Response2 = await HttpClient.SendAsync(Request);
						if (!Response2.IsSuccessStatusCode)
						{
							StringBuilder Msg = new StringBuilder();

							Msg.Append("Remote server responded with error: ");
							Msg.Append(await Response2.Content.ReadAsStringAsync());

							if (!(E2e is null))
							{
								Msg.Append(" Referer: ");
								Msg.Append(Referer);
								Msg.Append(", Id: ");
								Msg.Append(Resource);
								Msg.Append(", Type: POST, From: ");
								Msg.Append(Client.FullJID);
								Msg.Append(", To: ");
								Msg.Append(To);

								if (!(E2e is null))
								{
									Msg.Append(", Unencrypted bytes: ");
									Msg.Append(DataLen.ToString());
									Msg.Append(", Encrypted bytes: ");
								}
								else
									Msg.Append(", Bytes: ");

								Msg.Append(Content.Stream.Length.ToString());
							}

							Client.Error(Msg.ToString());
						}
					}
				}
			}
			catch (Exception ex)
			{
				Client.Exception(ex);
			}
			finally
			{
				Encrypted?.Dispose();
			}
		}

		public override Task<ulong> DecodeAsync(bool ConstantBuffer, byte[] Buffer, int Offset, int NrRead)
		{
			throw new NotSupportedException();   // Will not be called.
		}

		public override async Task<bool> EncodeAsync(bool ConstantBuffer, byte[] Buffer, int Offset, int NrBytes, bool LastData)
		{
			this.AssertNotCancelled();

			if (this.chunked.HasValue && this.chunked.Value)
			{
				if (!(this.postBack is null) || !(this.stream is null))
				{
					while (NrBytes > 0)
					{
						int NrBytesNow = Math.Min(NrBytes, Socks5BlockSize);

						if (!(this.postBack is null))
							await this.postBack.Write(Buffer, Offset, NrBytesNow);
						else
							await this.stream.Write(Buffer, Offset, NrBytesNow);

						Offset += NrBytesNow;
						NrBytes -= NrBytesNow;

						this.PingRequest();
					}
				}
				else
				{
					int NrLeft = this.maxChunkSize - this.pos;

					while (NrBytes > 0)
					{
						if (NrBytes <= NrLeft)
						{
							System.Buffer.BlockCopy(Buffer, Offset, this.chunk, this.pos, NrBytes);
							this.pos += NrBytes;
							NrBytes = 0;

							if (this.pos >= this.maxChunkSize)
								await this.SendChunk(false);
						}
						else
						{
							System.Buffer.BlockCopy(Buffer, Offset, this.chunk, this.pos, NrLeft);
							this.pos += NrLeft;
							Offset += NrLeft;
							NrBytes -= NrLeft;
							await this.SendChunk(false);
							NrLeft = this.maxChunkSize;
						}
					}
				}
			}
			else
			{
				int i = this.tail?.Length ?? 0;
				int c = i + NrBytes;
				int d = c % 3;

				if (this.tail is null && d == 0)
					this.response.Append(Convert.ToBase64String(Buffer, Offset, NrBytes));
				else
				{
					c -= d;

					byte[] Bin = new byte[c];
					int j;

					if (i > 0)
						System.Buffer.BlockCopy(this.tail, 0, Bin, 0, i);

					System.Buffer.BlockCopy(Buffer, Offset, Bin, i, j = c - i);

					if (d == 0)
						this.tail = null;
					else
					{
						if (this.tail is null || this.tail.Length != d)
							this.tail = new byte[d];

						System.Buffer.BlockCopy(Buffer, Offset + j, this.tail, 0, d);
					}

					this.response.Append(Convert.ToBase64String(Bin));
				}
			}

			return true;
		}

		/// <summary>
		/// The recipient can take a long time to receive content. The request must not time out meanwhile.
		/// </summary>
		private void PingRequest()
		{
			DateTime TP = DateTime.UtcNow;

			if (TP.Subtract(this.lastPing).TotalSeconds >= 1)
			{
				this.lastPing = TP;
				this.request?.Ping();
			}
		}

		private async Task SendChunk(bool Last)
		{
			if (this.client.State != XmppState.Connected)
				this.Cancel();

			this.AssertNotCancelled();
			this.PingRequest();

			if (this.nrBytesSincePing >= BytesPerPing && !Last)
				await this.PingRecipient();

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<chunk xmlns='");
			Xml.Append(HttpxClient.Namespace);
			Xml.Append("' streamId='");
			Xml.Append(this.streamId);
			Xml.Append("' nr='");
			Xml.Append(this.nr.ToString());

			if (Last)
				Xml.Append("' last='true");

			Xml.Append("'>");

			if (this.pos > 0)
				Xml.Append(Convert.ToBase64String(this.chunk, 0, this.pos));

			Xml.Append("</chunk>");

			TaskCompletionSource<bool> ChunkSent = new TaskCompletionSource<bool>();

			if (!(this.e2e is null))
			{
				await this.e2e.SendMessage(this.client, E2ETransmission.IgnoreIfNotE2E, QoSLevel.Unacknowledged, MessageType.Normal, string.Empty,
					this.to, Xml.ToString(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, this.MessageSent, ChunkSent);
			}
			else
			{
				await this.client.SendMessage(QoSLevel.Unacknowledged, MessageType.Normal, this.to, Xml.ToString(), string.Empty, string.Empty, string.Empty,
					string.Empty, string.Empty, this.MessageSent, ChunkSent);
			}

			await Task.WhenAny(ChunkSent.Task, Task.Delay(1000));    // Limit read speed to rate at which messages can be sent to the network.

			this.nr++;
			this.nrBytesSincePing += this.pos;
			this.pos = 0;
		}

		/// <summary>
		/// The recipient does not acknowledge messages. If it receives them slower than they are sent, they wait in the memory of the XMPP server.
		/// Pings are therefore sent between them. When a ping is answered, the recipient has received all messages sent before it. If too many
		/// pings are unanswered, the method waits.
		/// </summary>
		private async Task PingRecipient()
		{
			Task<bool> Answered = this.pings.WaitAsync(this.RecipientTimeoutMs);

			await Task.WhenAny(Answered, this.ended.Task);

			if (Answered.IsCompleted && !Answered.Result)
				this.Cancel();		// The recipient does not receive anything.

			this.AssertNotCancelled();
			this.nrBytesSincePing = 0;

			await this.client.SendIqGet(this.to, "<ping xmlns='" + XmppClient.NamespacePing + "'/>", this.PingAnswered, null, MaxWaitEndedMs, 0);
		}

		private Task PingAnswered(object Sender, IqResultEventArgs e)
		{
			if (e.StanzaError is StanzaErrors.ItemNotFoundException ||
				e.StanzaError is StanzaErrors.RecipientUnavailableException ||
				e.StanzaError is StanzaErrors.GoneException ||
				e.StanzaError is StanzaErrors.RemoteServerNotFoundException ||
				e.StanzaError is StanzaErrors.RemoteServerTimeoutException)
			{
				this.Cancel();		// The recipient has left. If it does not support pings, it returns other errors.
			}

			this.pings.Release();

			return Task.CompletedTask;
		}

		private Task MessageSent(object Sender, DeliveryEventArgs e)
		{
			TaskCompletionSource<bool> ChunkSent = (TaskCompletionSource<bool>)e.State;
			ChunkSent.TrySetResult(true);
			return Task.CompletedTask;
		}

		public override async Task<bool> FlushAsync(bool EndOfData)
		{
			if (this.pos > 0)
				await this.SendChunk(false);

			return true;
		}

		/// <summary>
		/// Is called when the response is interrupted. The client must not mistake the content it has received for being complete.
		/// </summary>
		/// <returns>If the transfer has been interrupted.</returns>
		public override async Task<bool> InterruptAsync()
		{
			bool ResponseReturned = this.response is null;

			// If a SOCKS5 connection is closed without the end marker, the client knows that the content is incomplete. If content is sent in
			// messages, or in-band, nothing tells the client. It has to wait, until its request times out.

			this.Cancel();
			this.response = null;

			try
			{
				if (!ResponseReturned)
				{
					Exception ex = new StanzaErrors.InternalServerErrorException("Response interrupted.", null);

					if (!(this.e2e is null))
						await this.e2e.SendIqError(this.client, E2ETransmission.IgnoreIfNotE2E, this.id, this.to, ex);
					else
						await this.client.SendIqError(this.id, this.to, ex);
				}
			}
			catch (Exception ex)
			{
				this.client.Exception(ex);
			}

			return true;
		}

		/// <summary>
		/// Stops sending content, and releases what is stored. If the resource writes more content, it gets an <see cref="IOException"/>.
		/// </summary>
		private void Cancel()
		{
			lock (activeStreams)
			{
				this.cancelled = true;
			}

			this.stream?.Dispose();
			this.postBack?.Dispose();

			this.End();
		}

		public static void CancelChunkedTransfer(string To, string From, string StreamId)
		{
			HttpxResponse Response;

			lock (activeStreams)
			{
				if (!activeStreams.TryGetValue(From + " " + StreamId, out Response) || Response.to != To)
					return;
			}

			Response.Cancel();
		}

		/// <summary>
		/// Cancels all transfers of an XMPP client.
		/// </summary>
		/// <param name="Client">XMPP client sending the content.</param>
		public static void CancelTransfers(XmppClient Client)
		{
			LinkedList<HttpxResponse> Responses = new LinkedList<HttpxResponse>();

			lock (activeStreams)
			{
				foreach (HttpxResponse Response in activeStreams.Values)
				{
					if (Response.client == Client)
						Responses.AddLast(Response);
				}
			}

			foreach (HttpxResponse Response in Responses)
				Response.Cancel();
		}

		/// <inheritdoc/>
		public override void Dispose()
		{
			if (!this.contentSent)
				this.Cancel();

			base.Dispose();
		}
	}
}
