using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content;
using Waher.Content.Text;
using Waher.Content.Xml;
using Waher.Content.Xml.Text;
using Waher.Networking.HTTP;
using Waher.Networking.XMPP.Events;
using Waher.Runtime.Temporary;
using Waher.Security;

namespace Waher.Networking.XMPP.HTTPX
{
	/// <summary>
	/// HTTPX server.
	/// </summary>
	public class HttpxServer : XmppExtension, IDisposable
	{
		/// <summary>
		/// String identifying the extension on the client.
		/// </summary>
		public const string ExtensionId = "XEP-0332-s";

		private readonly HttpServer server;
		private InBandBytestreams.IbbClient ibbClient = null;
		private P2P.SOCKS5.Socks5Proxy socks5Proxy = null;
		private readonly int maxChunkSize;
		private readonly HashSet<XmppClient> additionalClients = new HashSet<XmppClient>();
		private readonly HashSet<string> requests = new HashSet<string>();
		private readonly RequestLimiter limiter = new RequestLimiter();
		private int recipientTimeoutMs = 120000;
		private bool requiresE2e = false;

		/// <summary>
		/// HTTPX server.
		/// </summary>
		/// <param name="Client">XMPP Client.</param>
		/// <param name="Server">HTTP Server.</param>
		/// <param name="MaxChunkSize">Max Chunk Size to use.</param>
		public HttpxServer(XmppClient Client, HttpServer Server, int MaxChunkSize)
			: base(Client)
		{
			this.server = Server;
			this.maxChunkSize = MaxChunkSize;

			this.RegisterHandlersLocked(this.client);
		}

		/// <summary>
		/// Registers HTTPX server handlers on an additional XMPP client, such as a peer-to-peer
		/// client created by <see cref="P2P.XmppServerlessMessaging"/>. Requests received on that
		/// client are responded to on the same client.
		/// </summary>
		/// <param name="Client">Additional XMPP client.</param>
		public void RegisterHandlers(XmppClient Client)
		{
			if (Client is null || Client == this.client)
				return;

			lock (this.additionalClients)
			{
				if (!this.additionalClients.Add(Client))
					return;
			}

			this.RegisterHandlersLocked(Client);
		}

		/// <summary>
		/// Unregisters HTTPX server handlers from an additional XMPP client, registered using
		/// <see cref="RegisterHandlers(XmppClient)"/>.
		/// </summary>
		/// <param name="Client">Additional XMPP client.</param>
		public void UnregisterHandlers(XmppClient Client)
		{
			if (Client is null || Client == this.client)
				return;

			lock (this.additionalClients)
			{
				if (!this.additionalClients.Remove(Client))
					return;
			}

			this.UnregisterHandlersLocked(Client);
		}

		private void RegisterHandlersLocked(XmppClient Client)
		{
			HttpxChunks.RegisterChunkReceiver(Client);

			Client.RegisterIqSetHandler("req", HttpxClient.Namespace, this.ReqReceived, true);
			Client.RegisterIqGetHandler("req", HttpxClient.Namespace, this.ReqReceived, false);
			Client.RegisterMessageHandler("cancel", HttpxClient.Namespace, this.CancelReceived, false);
		}

		private void UnregisterHandlersLocked(XmppClient Client)
		{
			HttpxChunks.UnregisterChunkReceiver(Client);

			Client.UnregisterIqSetHandler("req", HttpxClient.Namespace, this.ReqReceived, true);
			Client.UnregisterIqGetHandler("req", HttpxClient.Namespace, this.ReqReceived, false);
			Client.UnregisterMessageHandler("cancel", HttpxClient.Namespace, this.CancelReceived, false);

			HttpxResponse.CancelTransfers(Client);
		}

		/// <summary>
		/// Associated HTTP server.
		/// </summary>
		public HttpServer HttpServer => this.server;

		/// <summary>
		/// Implemented extensions.
		/// </summary>
		public override string[] Extensions => new string[] { ExtensionId };

		/// <summary>
		/// If end-to-end encryption is required to be able to access web content via HTTPX.
		/// Default is false.
		/// </summary>
		public bool RequiresE2e
		{
			get => this.requiresE2e;
			set => this.requiresE2e = value;
		}

		/// <summary>
		/// Large content is sent in streams, at the rate the recipient receives it. Only a small part of it is stored meanwhile. If the
		/// recipient does not receive any more content during this time, in milliseconds, the transfer is interrupted. The default value is
		/// two minutes.
		/// </summary>
		public int RecipientTimeoutMs
		{
			get => this.recipientTimeoutMs;
			set => this.recipientTimeoutMs = value;
		}

		/// <summary>
		/// In-band bytestream client, if supported.
		/// </summary>
		public InBandBytestreams.IbbClient IbbClient
		{
			get => this.ibbClient;
			set => this.ibbClient = value;
		}

		/// <summary>
		/// SOCKS5 Proxy, if supported.
		/// </summary>
		public P2P.SOCKS5.Socks5Proxy Socks5Proxy
		{
			get => this.socks5Proxy;
			set => this.socks5Proxy = value;
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public override void Dispose()
		{
			this.UnregisterHandlersLocked(this.client);

			XmppClient[] Additional;

			lock (this.additionalClients)
			{
				Additional = new XmppClient[this.additionalClients.Count];
				this.additionalClients.CopyTo(Additional);
				this.additionalClients.Clear();
			}

			foreach (XmppClient Client in Additional)
				this.UnregisterHandlersLocked(Client);

			base.Dispose();
		}

		private async Task ReqReceived(object Sender, IqEventArgs e)
		{
			// Respond on the client the request was received on (for instance a peer-to-peer client).
			XmppClient Client = Sender as XmppClient ?? this.client;

			if (this.requiresE2e && !e.UsesE2eEncryption)
			{
				await e.IqError(new StanzaErrors.ForbiddenException("End-to-end encryption required.", e.IQ));
				return;
			}

			string Method = XML.Attribute(e.Query, "method");
			string Resource = XML.Attribute(e.Query, "resource");
			string Version = XML.Attribute(e.Query, "version");
			int MaxChunkSize = XML.Attribute(e.Query, "maxChunkSize", 0);
			string PostResource = XML.Attribute(e.Query, "post");
			bool Sipub = XML.Attribute(e.Query, "sipub", true);
			bool Ibb = XML.Attribute(e.Query, "ibb", true);
			bool Socks5 = XML.Attribute(e.Query, "s5", true);
			bool Jingle = XML.Attribute(e.Query, "jingle", true);
			Stream DataStream = null;
			List<KeyValuePair<string, string>> HeaderFields = new List<KeyValuePair<string, string>>();
			HttpRequestHeader Header = null;
			PendingChunkRecord PendingRecord = null;
			ServerChunkRecord Record = null;

			if (MaxChunkSize <= 0 || MaxChunkSize > this.maxChunkSize)
				MaxChunkSize = this.maxChunkSize;

			foreach (XmlNode N in e.Query.ChildNodes)
			{
				switch (N.LocalName)
				{
					case "headers":
						foreach (XmlNode N2 in N.ChildNodes)
						{
							if (N2.LocalName == "header")
							{
								string Key = XML.Attribute((XmlElement)N2, "name");
								string Value = N2.InnerText;

								HeaderFields.Add(new KeyValuePair<string, string>(Key, Value));
							}
						}
						break;

					case "data":
						Header = new HttpRequestHeader(Method, Resource, Version, HttpxGetter.HttpxUriScheme,
							this.server.VanityResources, HeaderFields.ToArray());

						foreach (XmlNode N2 in N.ChildNodes)
						{
							switch (N2.LocalName)
							{
								case "text":
									MemoryStream ms = new MemoryStream();

									if (Header.ContentType is null)
										Header.Add(new HttpField("Content-Type", PlainTextCodec.DefaultContentType));

									byte[] Data = Header.ContentType.Encoding.GetBytes(N2.InnerText);
									ms.Write(Data, 0, Data.Length);
									DataStream = ms;
									break;

								case "xml":
									ms = new MemoryStream();

									if (Header.ContentType is null)
										Header.Add(new HttpField("Content-Type", XmlCodec.DefaultContentType));

									Data = Header.ContentType.Encoding.GetBytes(N2.InnerText);
									ms.Write(Data, 0, Data.Length);
									ms.Position = 0;
									DataStream = ms;
									break;

								case "base64":
									ms = new MemoryStream();
									Data = Convert.FromBase64String(N2.InnerText);
									ms.Write(Data, 0, Data.Length);
									ms.Position = 0;
									DataStream = ms;
									break;

								case "chunkedBase64":
									string StreamId = XML.Attribute((XmlElement)N2, "streamId");

									Header ??= new HttpRequestHeader(Method, Resource, Version, HttpxGetter.HttpxUriScheme,
										this.server.VanityResources, HeaderFields.ToArray());

									Record = new ServerChunkRecord(this, Client, e.Id, e.From, e.To,
										new HttpRequest(this.server, Header, null, e.From, e.To, e.UsesE2eEncryption),
										e.E2eEncryption, e.E2eReference, MaxChunkSize, Sipub, Ibb, Socks5, Jingle, PostResource);

									PendingRecord = await HttpxChunks.Add(e.From + " " + StreamId, Record);

									if (!(PendingRecord is null))
									{
										// Chunks received before the request. Receiving the last chunk executes the request.

										Task _ = Task.Run(async () =>
										{
											try
											{
												await PendingRecord.Replay(Record);
											}
											catch (Exception ex)
											{
												Client.Exception(ex);
											}
										});
									}

									return;

								case "sipub":
									// TODO: Implement File Transfer support.
									break;

								case "ibb":
									// TODO: Implement In-band byte streams support.
									break;

								case "s5":
									// TODO: Implement SOCKS5 streams support.
									break;

								case "jingle":
									// TODO: Implement Jingle support.
									break;
							}
						}
						break;
				}
			}

			Header ??= new HttpRequestHeader(Method, Resource, Version, HttpxGetter.HttpxUriScheme,
				this.server.VanityResources, HeaderFields.ToArray());

			await this.ReceiveRequest(Client, e.Id, e.From, e.To, new HttpRequest(this.server, Header, DataStream, e.From, e.To, e.UsesE2eEncryption),
				e.E2eEncryption, e.E2eReference, MaxChunkSize, PostResource, Ibb, Socks5);
		}

		/// <summary>
		/// Processes a request received in one stanza. The XMPP client does not process the next stanza until the method returns. Short
		/// responses are sent first, so that requests are processed in order. The method does not wait for large content to be sent. It takes
		/// time, and the recipient may have to reply on the same connection, before more can be sent.
		/// </summary>
		private async Task ReceiveRequest(XmppClient Client, string Id, string From, string To, HttpRequest Request, IEndToEndEncryption E2e,
			string EndpointReference, int MaxChunkSize, string PostResource, bool Ibb, bool Socks5)
		{
			TaskCompletionSource<bool> NextStanza = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			string Key = From + " " + Id;

			lock (this.requests)
			{
				if (!this.requests.Add(Key))
				{
					Request.Dispose();		// The sender repeats a request that is being processed. It will get the response.
					return;
				}
			}

			Task Processing = Task.Run(async () =>
			{
				try
				{
					await this.Process(Client, Id, From, To, Request, E2e, EndpointReference, MaxChunkSize, PostResource, Ibb, Socks5, NextStanza);
				}
				catch (Exception ex) when (NextStanza.Task.IsCompleted)
				{
					Client.Exception(ex);
				}
				finally
				{
					lock (this.requests)
					{
						this.requests.Remove(Key);
					}
				}
			});

			await await Task.WhenAny(Processing, NextStanza.Task);
		}

		/// <summary>
		/// Processes a request, and waits until its response has been sent. If the XMPP client can process the next stanza before that,
		/// NextStanza is completed, if provided.
		/// </summary>
		internal async Task Process(XmppClient Client, string Id, string From, string To, HttpRequest Request, IEndToEndEncryption E2e,
			string EndpointReference, int MaxChunkSize, string PostResource, bool Ibb, bool Socks5, TaskCompletionSource<bool> NextStanza)
		{
			string Sender = XmppClient.GetBareJID(From);

			if (!this.limiter.TryEnter(Sender, Request.ContentSize, out Task Turn))
			{
				this.server.RequestReceived(Request, From, null, null);
				await this.SendQuickResponse(Client, Request, E2e, EndpointReference, Id, From, To, TooManyRequestsException.Code,
					TooManyRequestsException.StatusMessage, false, MaxChunkSize, new KeyValuePair<string, string>("Retry-After", "60"));
				Request.Dispose();
				return;
			}

			try
			{
				if (!(Turn is null))
				{
					NextStanza?.TrySetResult(true);
					await Turn;
				}

				await this.ProcessRequest(Client, Id, From, To, Request, E2e, EndpointReference, MaxChunkSize, PostResource, Ibb, Socks5, NextStanza);
			}
			finally
			{
				this.limiter.Leave(Sender);
			}
		}

		private async Task ProcessRequest(XmppClient Client, string Id, string From, string To, HttpRequest Request, IEndToEndEncryption E2e,
			string EndpointReference, int MaxChunkSize, string PostResource, bool Ibb, bool Socks5, TaskCompletionSource<bool> NextStanza)
		{
			HttpAuthenticationScheme[] AuthenticationSchemes;
			bool Result;

			try
			{
				if (NetworkingModule.Stopping)
				{
					this.server.RequestReceived(Request, From, null, null);
					await this.SendQuickResponse(Client, Request, E2e, EndpointReference, Id, From, To,
						ServiceUnavailableException.Code, ServiceUnavailableException.StatusMessage,
						false, MaxChunkSize, new KeyValuePair<string, string>("Retry-After", "300"));
					Result = false;
				}
				else if (this.server.TryGetResource(Request, true, out HttpResource Resource, out string SubPath))
				{
					Request.Resource = Resource;

					this.server.RequestReceived(Request, From, Resource, SubPath);

					Request.SubPath = SubPath;

					AuthenticationSchemes = Resource.GetAuthenticationSchemes(Request);
					if (HttpServer.RequiresLogin(Request, AuthenticationSchemes))
					{
						HttpException LoginError = await this.server.CheckLogin(Request, Resource, AuthenticationSchemes);
						if (!(LoginError is null))
							throw LoginError;

						if (Request.User is null)
						{
							await this.SendQuickResponse(Client, Request, E2e, EndpointReference, Id, From, To, 401, "Unauthorized", false, MaxChunkSize,
								HttpServer.GetChallenges(Request, AuthenticationSchemes));
							Request.Dispose();
							return;
						}
					}

					if (!(Request.ContentError is null))
						throw Request.ContentError;		// Large content is checked before it is stored. This content was not.

					Resource.Validate(Request);

					if (!(Request.Header.Expect is null))
					{
						if (Request.Header.Expect.Continue100)
						{
							if (!Request.HasData)
							{
								await this.SendQuickResponse(Client, Request, E2e, EndpointReference, Id, From, To, 100, "Continue", false, MaxChunkSize);
								return;
							}
						}
						else
						{
							await this.SendQuickResponse(Client, Request, E2e, EndpointReference, Id, From, To, 417, "Expectation Failed", true, MaxChunkSize);
							Request.Dispose();
							return;
						}
					}

					await this.ExecuteRequest(Client, E2e, EndpointReference, Id, From, To, MaxChunkSize, PostResource, Ibb, Socks5, Request, Resource,
						NextStanza);
					return;
				}
				else
				{
					this.server.RequestReceived(Request, From, null, null);
					await this.SendQuickResponse(Client, Request, E2e, EndpointReference, Id, From, To, 404, "Not Found", false, MaxChunkSize);
					Result = true;
				}
			}
			catch (Exception ex)
			{
				Result = (Request.Header.Expect is null || !Request.Header.Expect.Continue100 || Request.HasData);
				await this.SendQuickResponse(Client, Request, E2e, EndpointReference, Id, From, To, ex, !Result, MaxChunkSize, PostResource, NextStanza);
			}

			Request.Dispose();
		}

		/// <summary>
		/// Refuses a request, if its content has not been received correctly.
		/// </summary>
		internal async Task Refuse(XmppClient Client, string Id, string From, string To, HttpRequest Request, IEndToEndEncryption E2e,
			string EndpointReference, int MaxChunkSize, string PostResource, HttpException Reason)
		{
			this.server.RequestReceived(Request, From, null, null);
			await this.SendQuickResponse(Client, Request, E2e, EndpointReference, Id, From, To, Reason, true, MaxChunkSize, PostResource, null);
			Request.Dispose();
		}

		private async Task ExecuteRequest(XmppClient Client, IEndToEndEncryption E2e, string EndpointReference, string Id, string From, string To,
			int MaxChunkSize, string PostResource, bool Ibb, bool Socks5, HttpRequest Request, HttpResource Resource,
			TaskCompletionSource<bool> NextStanza)
		{
			HttpResponse Response = null;
			HttpxResponse Output;

			try
			{
				P2P.SOCKS5.Socks5Proxy Socks5Proxy = Socks5 ? this.socks5Proxy : null;

				if (!(Socks5Proxy is null) && !Socks5Proxy.HasProxy)
					Socks5Proxy = null;     // No proxy has been found.

				// If there is no stream both support, contents is sent in messages instead, which all clients support. This is also done if the
				// request was received on an additional client. In-band streams are opened by the main client, and might not reach the recipient.

				InBandBytestreams.IbbClient IbbClient = Ibb && Socks5Proxy is null && this.ibbClient?.Client == Client ? this.ibbClient : null;

				Output = new HttpxResponse(Client, E2e, Id, From, To, MaxChunkSize, PostResource, IbbClient, Socks5Proxy)
				{
					RecipientTimeoutMs = this.recipientTimeoutMs,
					NextStanza = NextStanza
				};

				Response = new HttpResponse(Output, this.server, Request);

				await this.server.ExecuteRequest(Resource, Request, Response, XmppClient.GetBareJID(From));
			}
			catch (Exception ex)
			{
				if (Response is null || !Response.HeaderSent)
				{
					await this.SendQuickResponse(Client, Request, E2e, EndpointReference, Id, From, To, ex, true, MaxChunkSize, PostResource,
						NextStanza);
				}
				else
					await Response.DisposeAsync();		// Interrupts the response, if it is not complete.

				return;
			}
			finally
			{
				Request.Dispose();
			}

			NextStanza?.TrySetResult(true);		// Resources can return before their responses are complete.
			await Output.WaitEnded();
		}

		private Task SendQuickResponse(XmppClient Client, HttpRequest Request, IEndToEndEncryption E2e, string EndpointReference, string Id, string To,
			string From, int Code, string Message, bool CloseAfterTransmission, int MaxChunkSize, params KeyValuePair<string, string>[] HeaderFields)
		{
			HttpResponse Response = new HttpResponse(new HttpxResponse(Client, E2e, Id, To, From, MaxChunkSize, null, null, null), this.server, Request)
			{
				StatusCode = Code,
				StatusMessage = Message,
				ContentLength = null,
				ContentType = null,
				ContentLanguage = null
			};

			foreach (KeyValuePair<string, string> P in HeaderFields)
				Response.SetHeader(P.Key, P.Value);

			if (CloseAfterTransmission)
				Response.SetHeader("Connection", "close");

			return Response.SendResponse();
		}

		private Task SendQuickResponse(XmppClient Client, HttpRequest Request, IEndToEndEncryption E2e, string EndpointReference, string Id, string To,
			string From, Exception Exception, bool CloseAfterTransmission, int MaxChunkSize, string PostResource,
			TaskCompletionSource<bool> NextStanza)
		{
			HttpxResponse Output = new HttpxResponse(Client, E2e, Id, To, From, MaxChunkSize, PostResource, null, null)
			{
				RecipientTimeoutMs = this.recipientTimeoutMs,
				NextStanza = NextStanza		// Error pages can be large.
			};
			HttpResponse Response = new HttpResponse(Output, this.server, Request);

			if (CloseAfterTransmission)
				Response.SetHeader("Connection", "close");

			return Response.SendResponse(Exception);
		}

		private Task CancelReceived(object Sender, MessageEventArgs e)
		{
			if (this.requiresE2e && !e.UsesE2eEncryption)
				return Task.CompletedTask;

			string StreamId = XML.Attribute(e.Content, "streamId");

			HttpxResponse.CancelChunkedTransfer(e.From, e.To, StreamId);

			return Task.CompletedTask;
		}

		internal async Task<ContentStreamResponse> GetLocalTempStreamAsync(string LocalUrl, TemporaryStream Destination)
		{
			using SessionVariables v = new SessionVariables();
			Tuple<int, string, byte[]> T = await this.server.GET(LocalUrl, v);
			int Code = T.Item1;
			string ContentType = T.Item2;
			byte[] Bin = T.Item3;

			if (Code < 200 || Code >= 300)
				return new ContentStreamResponse(new HttpException(Code, HttpException.GetStatusMessage(Code), Bin, ContentType));

			bool DestinationCreated = false;

			if (Destination is null)
			{
				Destination = new TemporaryStream();
				DestinationCreated = true;
			}

			try
			{
				await Destination.WriteAsync(Bin, 0, Bin.Length);
			}
			catch (Exception ex)
			{
				if (DestinationCreated)
					Destination.Dispose();

				return new ContentStreamResponse(ex);
			}

			return new ContentStreamResponse(ContentType, Destination);
		}

	}
}
