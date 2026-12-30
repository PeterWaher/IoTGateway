using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
#if !WINDOWS_UWP
using System.Net.NetworkInformation;
#endif
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Getters;
using Waher.Events;
using Waher.Networking.Sniffers;
using Waher.Runtime.IO;
using Waher.Runtime.Queue;
using Waher.Script;
using Waher.Security;

namespace Waher.Networking.HTTP
{
	/// <summary>
	/// An HTTP Reverse proxy resource. Incoming requests are reverted to a another web server for processing. Responses
	/// are returned asynchronously as they are received.
	///
	/// The timeout limits the time the remote web server can be silent. If a request is not received over an HTTP connection, but over XMPP
	/// for instance, the proxy cannot see if the client disconnects, and other requests may have to wait. The timeout then limits the total
	/// time to wait for the remote web server, and the size of the response is limited to 2 GB.
	/// </summary>
	public class HttpReverseProxyResource : HttpAsynchronousResource, IHttpGetMethod, IHttpGetRangesMethod,
		IHttpPostMethod, IHttpPostRangesMethod, IHttpPutMethod, IHttpPutRangesMethod, IHttpOptionsMethod,
		IHttpDeleteMethod, IHttpPatchMethod, IHttpPatchRangesMethod, IHttpTraceMethod,
		ICommunicationLayer, IDisposableAsync
	{
		private static readonly SortedDictionary<string, string> httpHeaderFields = new SortedDictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
		{
			{ "A-IM", "A-IM" },
			{ "Accept", "Accept" },
			{ "Accept-CH", "Accept-CH" },
			{ "Accept-Charset", "Accept-Charset" },
			{ "Accept-Datetime", "Accept-Datetime" },
			{ "Accept-Encoding", "Accept-Encoding" },
			{ "Accept-Language", "Accept-Language" },
			{ "Accept-Patch", "Accept-Patch" },
			{ "Accept-Ranges", "Accept-Ranges" },
			{ "Access-Control-Allow-Credentials", "Access-Control-Allow-Credentials" },
			{ "Access-Control-Allow-Headers", "Access-Control-Allow-Headers" },
			{ "Access-Control-Allow-Methods", "Access-Control-Allow-Methods" },
			{ "Access-Control-Allow-Origin", "Access-Control-Allow-Origin" },
			{ "Access-Control-Expose-Headers", "Access-Control-Expose-Headers" },
			{ "Access-Control-Max-Age", "Access-Control-Max-Age" },
			{ "Access-Control-Request-Headers", "Access-Control-Request-Headers" },
			{ "Access-Control-Request-Method", "Access-Control-Request-Method" },
			{ "Age", "Age" },
			{ "Allow", "Allow" },
			{ "Alt-Svc", "Alt-Svc" },
			{ "Authorization", "Authorization" },
			{ "Cache-Control", "Cache-Control" },
			{ "Connection", "Connection" },
			{ "Content-Disposition", "Content-Disposition" },
			{ "Content-Encoding", "Content-Encoding" },
			{ "Content-Language", "Content-Language" },
			{ "Content-Length", "Content-Length" },
			{ "Content-Location", "Content-Location" },
			{ "Content-MD5", "Content-MD5" },
			{ "Content-Range", "Content-Range" },
			{ "Content-Security-Policy", "Content-Security-Policy" },
			{ "Content-Type", "Content-Type" },
			{ "Cookie", "Cookie" },
			{ "Correlation-ID", "Correlation-ID" },
			{ "Date", "Date" },
			{ "Delta-Base", "Delta-Base" },
			{ "DNT", "DNT" },
			{ "ETag", "ETag" },
			{ "Expect", "Expect" },
			{ "Expect-CT", "Expect-CT" },
			{ "Expires", "Expires" },
			{ "Forwarded", "Forwarded" },
			{ "From", "From" },
			{ "Front-End-Https", "Front-End-Https" },
			{ "Host", "Host" },
			{ "HTTP2-Settings", "HTTP2-Settings" },
			{ "If-Match", "If-Match" },
			{ "If-Modified-Since", "If-Modified-Since" },
			{ "If-None-Match", "If-None-Match" },
			{ "If-Range", "If-Range" },
			{ "If-Unmodified-Since", "If-Unmodified-Since" },
			{ "IM", "IM" },
			{ "Last-Modified", "Last-Modified" },
			{ "Link", "Link" },
			{ "Location", "Location" },
			{ "Max-Forwards", "Max-Forwards" },
			{ "NEL", "NEL" },
			{ "Origin", "Origin" },
			{ "P3P", "P3P" },
			{ "Permissions-Policy", "Permissions-Policy" },
			{ "Pragma", "Pragma" },
			{ "Prefer", "Prefer" },
			{ "Preference-Applied", "Preference-Applied" },
			{ "Proxy-Authenticate", "Proxy-Authenticate" },
			{ "Proxy-Authorization", "Proxy-Authorization" },
			{ "Proxy-Connection", "Proxy-Connection" },
			{ "Public-Key-Pins", "Public-Key-Pins" },
			{ "Range", "Range" },
			{ "Referer", "Referer" },
			{ "Refresh", "Refresh" },
			{ "Report-To", "Report-To" },
			{ "Retry-After", "Retry-After" },
			{ "Save-Data", "Save-Data" },
			{ "Sec-GPC", "Sec-GPC" },
			{ "Server", "Server" },
			{ "Set-Cookie", "Set-Cookie" },
			{ "Status", "Status" },
			{ "Strict-Transport-Security", "Strict-Transport-Security" },
			{ "TE", "TE" },
			{ "Timing-Allow-Origin", "Timing-Allow-Origin" },
			{ "Tk", "Tk" },
			{ "Trailer", "Trailer" },
			{ "Transfer-Encoding", "Transfer-Encoding" },
			{ "Upgrade", "Upgrade" },
			{ "Upgrade-Insecure-Requests", "Upgrade-Insecure-Requests" },
			{ "User-Agent", "User-Agent" },
			{ "Vary", "Vary" },
			{ "Via", "Via" },
			{ "Warning", "Warning" },
			{ "WWW-Authenticate", "WWW-Authenticate" },
			{ "X-ATT-DeviceId", "X-ATT-DeviceId" },
			{ "X-Content-Duration", "X-Content-Duration" },
			{ "X-Content-Security-Policy", "X-Content-Security-Policy" },
			{ "X-Content-Type-Options", "X-Content-Type-Options" },
			{ "X-Correlation-ID", "X-Correlation-ID" },
			{ "X-Csrf-Token", "X-Csrf-Token" },
			{ "X-Forwarded-For", "X-Forwarded-For" },
			{ "X-Forwarded-Host", "X-Forwarded-Host" },
			{ "X-Forwarded-Proto", "X-Forwarded-Proto" },
			{ "X-Frame-Options", "X-Frame-Options" },
			{ "X-Http-Method-Override", "X-Http-Method-Override" },
			{ "X-Powered-By", "X-Powered-By" },
			{ "X-Redirect-By", "X-Redirect-By" },
			{ "X-Redirect-By: Polylang", "X-Redirect-By: Polylang" },
			{ "X-Request-ID", "X-Request-ID" },
			{ "X-Requested-With", "X-Requested-With" },
			{ "X-UA-Compatible", "X-UA-Compatible" },
			{ "X-UIDH", "X-UIDH" },
			{ "X-Wap-Profile", "X-Wap-Profile" },
			{ "X-WebKit-CSP", "X-WebKit-CSP" },
			{ "X-XSS-Protection", "X-XSS-Protection" }
		};

		/// <summary>
		/// Maximum number of redirections to follow. (Same as the default value of <see cref="HttpClientHandler"/>.)
		/// </summary>
		private const int MaxRedirections = 50;

		/// <summary>
		/// Maximum number of bytes to read, before they are passed on.
		/// </summary>
		private const int BlockSize = 65536;

		/// <summary>
		/// Maximum number of bytes to read from the content of a request, before they are passed on. (Smaller blocks are sent more slowly.)
		/// </summary>
		private const int RequestBlockSize = 4 * BlockSize;

		/// <summary>
		/// Maximum number of bytes to read, before they are passed on, if the client does not use an HTTP connection, but XMPP for instance.
		/// </summary>
		private const int XmppBlockSize = 1024 * 1024;

		/// <summary>
		/// Maximum size of responses, if the client does not use an HTTP connection. The content may have to be stored, until the client has
		/// received it.
		/// </summary>
		private const long XmppMaxSize = int.MaxValue;

		private readonly HttpAuthenticationScheme[] authenticationSchemes;
		private readonly TimeSpan timeout;
		private readonly string baseUri;
		private readonly string privilege;
		private readonly bool baseUriEndsWithSlash;
		private readonly bool useSession;
		private readonly bool encryption;
		private readonly CommunicationLayer comLayer;
		private readonly bool authorization;
		private readonly bool requiresLogin;
		private readonly bool onlyAbsoluteUris;
		private readonly CancellationTokenSource closed = new CancellationTokenSource();
		private AsyncProcessor<RequestRec> processor = null;	// Null, if there is no rate limit.

		/// <summary>
		/// An HTTP Reverse proxy resource (of absolute links). Incoming requests are reverted 
		/// to a other web servers for processing. Responses are returned asynchronously as 
		/// they are received.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Timeout">Maximum time to wait for the remote web server, when it does not send or accept any data.</param>
		/// <param name="Sniffers">Sniffers</param>
		public HttpReverseProxyResource(string ResourceName, TimeSpan Timeout, params ISniffer[] Sniffers)
			: this(ResourceName, string.Empty, 0, string.Empty, true, Timeout,
				  false, null, null, Sniffers)
		{
		}

		/// <summary>
		/// An HTTP Reverse proxy resource (of absolute links). Incoming requests are reverted 
		/// to a other web servers for processing. Responses are returned asynchronously as 
		/// they are received.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Timeout">Maximum time to wait for the remote web server, when it does not send or accept any data.</param>
		/// <param name="UseProxySession">If the proxy resource should add a session requirement
		/// as well. This allows the proxy resource to forward user infomration to underlying
		/// services, etc. (Default=false)</param>
		/// <param name="Sniffers">Sniffers</param>
		public HttpReverseProxyResource(string ResourceName, TimeSpan Timeout,
			bool UseProxySession, params ISniffer[] Sniffers)
			: this(ResourceName, string.Empty, 0, string.Empty, true, Timeout,
				  UseProxySession, null, null, Sniffers)
		{
		}

		/// <summary>
		/// An HTTP Reverse proxy resource (of absolute links). Incoming requests are reverted 
		/// to a other web servers for processing. Responses are returned asynchronously as 
		/// they are received.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="Timeout">Maximum time to wait for the remote web server, when it does not send or accept any data.</param>
		/// <param name="UseProxySession">If the proxy resource should add a session requirement
		/// as well. This allows the proxy resource to forward user infomration to underlying
		/// services, etc. (Default=false)</param>
		/// <param name="AuthenticationSchemes">Optional set of authentication schemes.</param>
		/// <param name="RequiredPrivilege">Optional required privilege.</param>
		/// <param name="Sniffers">Sniffers</param>
		public HttpReverseProxyResource(string ResourceName, TimeSpan Timeout, bool UseProxySession,
			HttpAuthenticationScheme[] AuthenticationSchemes, string RequiredPrivilege,
			params ISniffer[] Sniffers)
			: this(ResourceName, string.Empty, 0, string.Empty, true, Timeout,
				  UseProxySession, AuthenticationSchemes, RequiredPrivilege, Sniffers)
		{
		}

		/// <summary>
		/// An HTTP Reverse proxy resource. Incoming requests are reverted to a another web server for processing. Responses
		/// are returned asynchronously as they are received.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="RemoteHost">Host of remote web server.</param>
		/// <param name="Port">Port number of remote web server.</param>
		/// <param name="RemoteFolder">Optional remote folder where remote content is hosted.</param>
		/// <param name="Encryption">If encryption (https) should be used.</param>
		/// <param name="Timeout">Maximum time to wait for the remote web server, when it does not send or accept any data.</param>
		/// <param name="Sniffers">Sniffers</param>
		public HttpReverseProxyResource(string ResourceName, string RemoteHost, int Port,
			string RemoteFolder, bool Encryption, TimeSpan Timeout, params ISniffer[] Sniffers)
			: this(ResourceName, RemoteHost, Port, RemoteFolder, Encryption, Timeout,
				  false, null, null, Sniffers)
		{
		}

		/// <summary>
		/// An HTTP Reverse proxy resource. Incoming requests are reverted to a another web server for processing. Responses
		/// are returned asynchronously as they are received.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="RemoteHost">Host of remote web server.</param>
		/// <param name="Port">Port number of remote web server.</param>
		/// <param name="RemoteFolder">Optional remote folder where remote content is hosted.</param>
		/// <param name="Encryption">If encryption (https) should be used.</param>
		/// <param name="Timeout">Maximum time to wait for the remote web server, when it does not send or accept any data.</param>
		/// <param name="UseProxySession">If the proxy resource should add a session requirement
		/// as well. This allows the proxy resource to forward user infomration to underlying
		/// services, etc. (Default=false)</param>
		/// <param name="Sniffers">Sniffers</param>
		public HttpReverseProxyResource(string ResourceName, string RemoteHost, int Port,
			string RemoteFolder, bool Encryption, TimeSpan Timeout, bool UseProxySession,
			params ISniffer[] Sniffers)
			: this(ResourceName, RemoteHost, Port, RemoteFolder, Encryption, Timeout,
				  UseProxySession, null, null, Sniffers)
		{
		}

		/// <summary>
		/// An HTTP Reverse proxy resource. Incoming requests are reverted to a another web server for processing. Responses
		/// are returned asynchronously as they are received.
		/// </summary>
		/// <param name="ResourceName">Name of resource.</param>
		/// <param name="RemoteHost">Host of remote web server.</param>
		/// <param name="Port">Port number of remote web server.</param>
		/// <param name="RemoteFolder">Optional remote folder where remote content is hosted.</param>
		/// <param name="Encryption">If encryption (https) should be used.</param>
		/// <param name="Timeout">Maximum time to wait for the remote web server, when it does not send or accept any data.</param>
		/// <param name="UseProxySession">If the proxy resource should add a session requirement
		/// as well. This allows the proxy resource to forward user infomration to underlying
		/// services, etc. (Default=false)</param>
		/// <param name="AuthenticationSchemes">Optional set of authentication schemes.</param>
		/// <param name="RequiredPrivilege">Optional required privilege.</param>
		/// <param name="Sniffers">Sniffers</param>
		public HttpReverseProxyResource(string ResourceName, string RemoteHost, int Port,
			string RemoteFolder, bool Encryption, TimeSpan Timeout, bool UseProxySession,
			HttpAuthenticationScheme[] AuthenticationSchemes, string RequiredPrivilege,
			params ISniffer[] Sniffers)
			: base(ResourceName)
		{
			this.timeout = Timeout;
			this.useSession = UseProxySession;
			this.authenticationSchemes = AuthenticationSchemes;
			this.privilege = RequiredPrivilege;
			this.authorization = !string.IsNullOrEmpty(RequiredPrivilege);
			this.requiresLogin = (AuthenticationSchemes?.Length ?? 0) > 0;
			this.onlyAbsoluteUris = string.IsNullOrEmpty(RemoteHost);
			this.encryption = Encryption;
			this.comLayer = new CommunicationLayer(true, Sniffers);

			this.RemoteHost = RemoteHost;
			this.RemotePort = Port;
			this.RemoteFolder = RemoteFolder;

			if (this.onlyAbsoluteUris)
			{
				this.baseUri = string.Empty;
				this.baseUriEndsWithSlash = false;
			}
			else
			{
				StringBuilder sb = new StringBuilder();
				int DefaultPort;

				sb.Append("http");
				if (Encryption)
				{
					sb.Append('s');
					DefaultPort = HttpServer.DefaultHttpsPort;
				}
				else
					DefaultPort = HttpServer.DefaultHttpPort;

				sb.Append("://");
				sb.Append(RemoteHost);

				if (Port != DefaultPort)
				{
					sb.Append(':');
					sb.Append(Port.ToString());
				}

				if (!string.IsNullOrEmpty(RemoteFolder))
					sb.Append(RemoteFolder);

				this.baseUri = sb.ToString();
				this.baseUriEndsWithSlash = this.baseUri.EndsWith('/');
			}
		}

		/// <summary>
		/// Host of remote web server.
		/// </summary>
		public string RemoteHost { get; }

		/// <summary>
		/// Port number of remote web server.
		/// </summary>
		public int RemotePort { get; }

		/// <summary>
		/// Optional remote folder where remote content is hosted.
		/// </summary>
		public string RemoteFolder { get; }

		/// <summary>
		/// If the resource uses user sessions.
		/// </summary>
		public override bool UserSessions => this.useSession;

		/// <summary>
		/// If the resource handles sub-paths.
		/// </summary>
		public override bool HandlesSubPaths => true;

		/// <summary>
		/// If the resource is a proxy.
		/// </summary>
		public override bool Proxy => true;

		/// <summary>
		/// If the resource handles the Idempotency-Key header itself. It is forwarded, and handled by the remote server.
		/// </summary>
		public override bool HandlesIdempotency => true;

		/// <summary>
		/// If forwarding is encrypted.
		/// </summary>
		public bool Encrypted => this.encryption;

		/// <summary>
		/// If only absolute URIs are allowed.
		/// </summary>
		public bool OnlyAbsoluteUris => this.onlyAbsoluteUris;

		/// <summary>
		/// If requests can be forwarded to local and private addresses, when the client selects the web server, i.e. if
		/// <see cref="OnlyAbsoluteUris"/> is true. The proxy can reach web servers that the client cannot reach itself, such as web
		/// servers on the same machine, or in the same local network. The default value is false, to avoid that clients use the proxy to
		/// access them. The property has no effect if the proxy forwards requests to a fixed host (<see cref="RemoteHost"/>).
		/// </summary>
		public bool AllowLocalAddresses { get; set; } = false;

		/// <summary>
		/// If the GET method is allowed.
		/// </summary>
		public bool AllowsGET => true;

		/// <summary>
		/// If the POST method is allowed.
		/// </summary>
		public bool AllowsPOST => true;

		/// <summary>
		/// If the PUT method is allowed.
		/// </summary>
		public bool AllowsPUT => true;

		/// <summary>
		/// If the DELETE method is allowed.
		/// </summary>
		public bool AllowsDELETE => true;

		/// <summary>
		/// If the PATCH method is allowed.
		/// </summary>
		public bool AllowsPATCH => true;

		/// <summary>
		/// If the TRACE method is allowed.
		/// </summary>
		public bool AllowsTRACE => true;

		/// <summary>
		/// Any authentication schemes used to authenticate users before access is granted to the corresponding resource.
		/// </summary>
		/// <param name="Request">Current request</param>
		/// <returns>Array of authentication schemes (possibly empty) available for
		/// authenticating the user making the request. If no default authentication
		/// is to be performed, null can be returned.</returns>
		public override HttpAuthenticationScheme[] GetAuthenticationSchemes(HttpRequest Request)
		{
			return this.authenticationSchemes;
		}

		/// <summary>
		/// Executes the GET method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task GET(HttpRequest Request, HttpResponse Response)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the ranged GET method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <param name="FirstInterval">First byte range interval.</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task GET(HttpRequest Request, HttpResponse Response, ByteRangeInterval FirstInterval)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the POST method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task POST(HttpRequest Request, HttpResponse Response)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the ranged POST method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <param name="Interval">Content byte range.</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task POST(HttpRequest Request, HttpResponse Response, ContentByteRangeInterval Interval)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the PUT method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task PUT(HttpRequest Request, HttpResponse Response)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the ranged PUT method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <param name="Interval">Content byte range.</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task PUT(HttpRequest Request, HttpResponse Response, ContentByteRangeInterval Interval)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the OPTIONS method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public override Task OPTIONS(HttpRequest Request, HttpResponse Response)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the DELETE method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task DELETE(HttpRequest Request, HttpResponse Response)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the PATCH method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task PATCH(HttpRequest Request, HttpResponse Response)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the ranged PATCH method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <param name="Interval">Content byte range.</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task PATCH(HttpRequest Request, HttpResponse Response, ContentByteRangeInterval Interval)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes the TRACE method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task TRACE(HttpRequest Request, HttpResponse Response)
		{
			return Task.CompletedTask;  // Never called. Request processed by custom Execute method below.
		}

		/// <summary>
		/// Executes a method on the resource. The default behaviour is to call the corresponding execution methods defined in the specialized
		/// interfaces <see cref="IHttpGetMethod"/>, <see cref="IHttpPostMethod"/>, <see cref="IHttpPutMethod"/> and <see cref="IHttpDeleteMethod"/>
		/// if they are defined for the resource.
		/// </summary>
		/// <param name="Server">HTTP Server</param>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		public override async Task Execute(HttpServer Server, HttpRequest Request, HttpResponse Response)
		{
			AsyncProcessor<RequestRec> Processor = this.processor;

			if (!(Processor is null))
			{
				RequestRec Rec = new RequestRec()
				{
					Resource = this,
					Server = Server,
					Request = Request,
					Response = Response
				};

				if (await Processor.Forward(Rec))
				{
					await Rec.Wait();		// The content of the request is disposed of, when the method returns.
					return;
				}
			}

			await this.DoExecute(Server, Request, Response);
		}

		/// <summary>
		/// Enables rate limiting of requests to the resource. Requests will be queued and 
		/// processed in order, with a maximum number of concurrent requests
		/// </summary>
		/// <param name="MaxConcurrentRequests">Maximum number of concurrent requests.</param>
		public async Task EnableRateLimit(int MaxConcurrentRequests)
		{
			await this.DisableRateLimit();

			this.processor = new AsyncProcessor<RequestRec>(MaxConcurrentRequests, this.ResourceName);
		}

		/// <summary>
		/// Disables rate limiting of requests to the resource.
		/// </summary>
		public async Task DisableRateLimit()
		{
			AsyncProcessor<RequestRec> Processor = this.processor;
			this.processor = null;

			if (!(Processor is null))
			{
				if (!Processor.Idle)
					await Processor.WaitUntilIdle();

				await Processor.DisposeAsync();
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		[Obsolete("Use the DisposeAsync() method.")]
		public void Dispose()
		{
			this.DisposeAsync().Wait();
		}

		/// <summary>
		/// Closes the proxy. Requests being processed are interrupted, as transfers may otherwise continue for a long time.
		/// </summary>
		public virtual async Task DisposeAsync()
		{
			AsyncProcessor<RequestRec> Processor = this.processor;
			this.processor = null;
			this.closed.Cancel();

			if (!(Processor is null))
				await Processor.DisposeAsync();
		}

		private class RequestRec : WorkItem
		{
			public HttpReverseProxyResource Resource;
			public HttpServer Server;
			public HttpRequest Request;
			public HttpResponse Response;

			public override async Task Execute(CancellationToken Cancel)
			{
				if (this.Response.ResponseSent)
					return;

				if (this.Response.ClientGone)
					await this.Response.DisposeAsync();
				else
					await this.Resource.DoExecute(this.Server, this.Request, this.Response);
			}
		}

		/// <summary>
		/// Limits the time the remote web server can be silent. The time starts again, every time it sends or accepts data. A transfer can
		/// therefore take longer than the limit. Alternatively, the total time to wait for the remote web server is limited.
		/// </summary>
		private sealed class TimeLimit : IDisposable
		{
			private readonly CancellationTokenSource source;
			private readonly CancellationToken cancel;
			private readonly TimeSpan timeout;
			private readonly Stopwatch total;		// Null, if only silence is limited.

			public TimeLimit(TimeSpan Timeout, bool LimitTotal, CancellationToken Cancel)
			{
				this.source = CancellationTokenSource.CreateLinkedTokenSource(Cancel);
				this.cancel = Cancel;
				this.timeout = Timeout;
				this.total = LimitTotal && Timeout > TimeSpan.Zero ? new Stopwatch() : null;
			}

			/// <summary>
			/// Token that is cancelled when the time limit has been exceeded.
			/// </summary>
			public CancellationToken Token => this.source.Token;

			/// <summary>
			/// If the time limit has been exceeded.
			/// </summary>
			public bool Exceeded => this.source.IsCancellationRequested && !this.cancel.IsCancellationRequested;

			/// <summary>
			/// Starts to count the time, from the beginning. If the total time is limited, the counting continues instead.
			/// </summary>
			public void Start()
			{
				if (this.total is null)
					this.source.CancelAfter(this.timeout);
				else if (!this.total.IsRunning)
				{
					TimeSpan Left = this.timeout - this.total.Elapsed;

					this.total.Start();
					this.source.CancelAfter(Left > TimeSpan.Zero ? Left : TimeSpan.Zero);
				}
			}

			/// <summary>
			/// Stops counting the time, when the proxy does not wait for the remote web server.
			/// </summary>
			public void Stop()
			{
				this.total?.Stop();
				this.source.CancelAfter(Timeout.InfiniteTimeSpan);
			}

			public void Dispose() => this.source.Dispose();
		}

		/// <summary>
		/// Content of a request, passed on in blocks. Large content is not loaded into memory, as it has been stored in a temporary file. The
		/// content can be sent several times, for instance if the remote web server redirects the request.
		/// </summary>
		private sealed class ForwardedContent : HttpContent
		{
			private readonly HttpReverseProxyResource proxy;
			private readonly HttpRequest request;
			private readonly Stream data;
			private readonly TimeLimit limit;

			public ForwardedContent(HttpReverseProxyResource Proxy, HttpRequest Request, TimeLimit Limit)
			{
				this.proxy = Proxy;
				this.request = Request;
				this.data = Request.DataStream;
				this.limit = Limit;
			}

			/// <summary>
			/// Creates a new object with the same content. (Requests dispose of their content objects, but not of the content of the client.)
			/// </summary>
			public ForwardedContent Copy() => new ForwardedContent(this.proxy, this.request, this.limit);

			protected override async Task SerializeToStreamAsync(Stream Output, TransportContext Context)
			{
				byte[] Buffer = new byte[(int)Math.Min(this.data.Length, RequestBlockSize)];
				DateTime LastPing = DateTime.UtcNow;
				DateTime TP;
				int NrBytes;

				this.data.Position = 0;

				while ((NrBytes = await this.data.ReadAsync(Buffer, 0, Buffer.Length)) > 0)
				{
					if (this.proxy.comLayer.HasSniffers)
						this.proxy.comLayer.TransmitBinary(false, Buffer, 0, NrBytes);

					await Output.WriteAsync(Buffer, 0, NrBytes);
					this.limit.Start();

					if (((TP = DateTime.UtcNow) - LastPing).TotalSeconds >= 1)
					{
						LastPing = TP;
						this.request.Ping();
					}
				}
			}

			protected override bool TryComputeLength(out long Length)
			{
				Length = this.data.Length;
				return true;
			}
		}

		private async Task DoExecute(HttpServer Server, HttpRequest Request, HttpResponse Response)
		{
			TimeLimit Limit = new TimeLimit(this.timeout, Response.InternalClientConnection is null, this.closed.Token);
			HttpResponseMessage ProxyResponse = null;

			try
			{
				this.closed.Token.ThrowIfCancellationRequested();

				string Method = Request.Header.Method.ToUpper();
				bool HideLogin = this.onlyAbsoluteUris && this.requiresLogin;

				if (HideLogin && Request.User is null)
				{
					// The web server does not authenticate users for OPTIONS requests. If the proxy would forward them, anyone could send
					// requests to any web server, without logging in. For this reason, the proxy responds to such requests itself.

					if (Method == "OPTIONS")
						await base.OPTIONS(Request, Response);
					else
						await Response.SendResponse(new ForbiddenException("Access denied."));

					return;
				}

				if (this.authorization)
				{
					IUser User = Request.User;
					if (!(User?.HasPrivilege(this.privilege) ?? false))
					{
						await Response.SendResponse(new ForbiddenException("Access denied."));
						return;
					}
				}

				SessionVariables Session = Request.Session;
				bool HasSniffers = this.comLayer.HasSniffers;
				StringBuilder Message = HasSniffers ? new StringBuilder() : null;

				if (this.useSession)
				{
					string HttpSessionID;

					if (Session is null)
					{
						HttpSessionID = GetSessionId(Request, Response);
						Request.Session = Session = Server.GetSession(HttpSessionID);
					}
					else if (Request.tempSession)
					{
						HttpSessionID = Convert.ToBase64String(Hashes.ComputeSHA512Hash(Guid.NewGuid().ToByteArray()));
						Response.SetCookie(new Cookie(HttpResource.HttpSessionID, HttpSessionID, null, "/", null, false, true));

						Session = Server.SetSession(HttpSessionID, Request.Session);
						Request.tempSession = false;
					}
				}
				else
					Session = null;

				StringBuilder sb = new StringBuilder();
				Uri RemoteUri;
				string s;

				if (this.onlyAbsoluteUris)
				{
					s = Request.SubPath ?? string.Empty;

					if (s.StartsWith('/'))
						s = s.Substring(1);

					s = WebUtility.UrlDecode(s);

					if (!Uri.TryCreate(s, UriKind.Absolute, out RemoteUri))
					{
						await Response.SendResponse(new BadRequestException());
						return;
					}
				}
				else
				{
					sb.Append(this.baseUri);

					if (this.baseUriEndsWithSlash && (Request.SubPath?.StartsWith('/') ?? false))
						sb.Append(Request.SubPath.Substring(1));
					else
						sb.Append(Request.SubPath);

					if (!string.IsNullOrEmpty(Request.Header.QueryString))
					{
						sb.Append('?');
						sb.Append(Request.Header.QueryString);
					}

					if (!Uri.TryCreate(sb.ToString(), UriKind.Absolute, out RemoteUri))
					{
						await Response.SendResponse(new BadRequestException());
						return;
					}

					sb.Clear();
				}

				// If someone listens to the event, the entire answer is loaded, as the event handler may read it.
				EventHandlerAsync<ProxyResponseEventArgs> BeforeForwardResponse = this.BeforeForwardResponse;
				bool OnlyHeader = Method == "HEAD";
				bool LoadAnswer = !(BeforeForwardResponse is null) && !OnlyHeader;
				HttpCompletionOption Completion = LoadAnswer ? HttpCompletionOption.ResponseContentRead : HttpCompletionOption.ResponseHeadersRead;

				HttpClientHandler Handler = WebGetter.GetClientHandler();
				bool OnlyPublicAddresses = this.onlyAbsoluteUris && !this.AllowLocalAddresses;

				if (OnlyPublicAddresses)
				{
					// Redirections and cookies are processed by SendToPublicServer. The client must not be able to use certificates that
					// belong to the server.

					Handler.AllowAutoRedirect = false;
					Handler.UseCookies = false;
					Handler.ClientCertificateOptions = ClientCertificateOption.Manual;
				}

				using (HttpClient HttpClient = new HttpClient(Handler, true)
				{
					Timeout = Timeout.InfiniteTimeSpan		// See TimeLimit
				})
				{
					using (HttpRequestMessage ProxyRequest = new HttpRequestMessage()
					{
						RequestUri = RemoteUri,
						Method = new HttpMethod(Method)
					})
					{
						bool CheckCase = !(Request.Http2Stream is null);
						string FieldName, FieldName2;

						if (HasSniffers)
						{
							Message.Append(Method);
							Message.Append(' ');
							Message.Append(RemoteUri.PathAndQuery);
							Message.Append(" HTTP");

							if (CheckCase)
								Message.Append("/2");
							else
								Message.Append(" 1.1");

							Message.AppendLine();
						}

						if (Request.HasData)
							ProxyRequest.Content = new ForwardedContent(this, Request, Limit);

						foreach (HttpField Field in Request.Header)
						{
							FieldName = Field.Key;

							// Header names are case insensitive. (HTTP/2 only uses lower-case names, but clients using HTTP/1.1 can do so too.)
							if (httpHeaderFields.TryGetValue(FieldName, out FieldName2))
								FieldName = FieldName2;

							// The client uses these headers to log in to the proxy. They must not be sent to web servers selected by clients.
							if (HideLogin && (FieldName == "Authorization" || FieldName == "Proxy-Authorization"))
								continue;

							switch (FieldName)
							{
								case "Accept":
									if (!ProxyRequest.Headers.Accept.TryParseAdd(Field.Value))
										throw new InvalidOperationException("Invalid Accept header value: " + Field.Value);
									break;

								case "Authorization":
									int i = Field.Value.IndexOf(' ');
									if (i < 0)
										ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue(Field.Value);
									else
										ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue(Field.Value.Substring(0, i), Field.Value.Substring(i + 1).TrimStart());
									break;

								case "Cookie":
									foreach (KeyValuePair<string, string> P in CommonTypes.ParseFieldValues(Field.Value))
									{
										if (this.useSession && P.Key == HttpSessionID && !(Session is null))
										{
											if (Session.TryGetVariable(SpacePrefixedHttpSessionID, out Variable v) &&
												v.ValueObject is Cookie ProxyCookie)
											{
												Handler.CookieContainer.Add(ProxyRequest.RequestUri, new System.Net.Cookie(ProxyCookie.Name, ProxyCookie.Value));
											}
										}
										else if (!this.onlyAbsoluteUris || P.Key != HttpSessionID)	// The session is a login to the proxy.
											Handler.CookieContainer.Add(ProxyRequest.RequestUri, new System.Net.Cookie(P.Key, P.Value));
									}
									break;

								case "Content-Encoding":
								case "Content-Length":
								case "Transfer-Encoding":
								case "Host":
								case "Accept-Encoding":
									// Igore; will be re-coded.
									break;

								case "Allow":
								case "Content-Disposition":
								case "Content-Language":
								case "Content-Location":
								case "Content-MD5":
								case "Content-Range":
								case "Content-Type":
								case "Last-Modified":
									ProxyRequest.Content?.Headers.Add(FieldName, Field.Value);
									break;

								default:
									if (!FieldName.StartsWith(':'))     // Avoid HTTP/2 pseudo-headers
										ProxyRequest.Headers.Add(FieldName, Field.Value);
									break;
							}
						}

						// Forwarded:			https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/Forwarded
						// X-Forwarded-Host:	https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/X-Forwarded-Host
						// X-Forwarded-For		https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/X-Forwarded-For
						// X-Forwarded-Proto	https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/X-Forwarded-Proto
						// Via					https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/Via

						sb.Append("by=");
						sb.Append(Request.LocalEndPoint);

						sb.Append(";for=");
						sb.Append(s = Request.RemoteEndPoint);

						if (Request.Header.TryGetHeaderField("X-Forwarded-For", out HttpField ForwardedFor))
							ProxyRequest.Headers.Add("X-Forwarded-For", s + ", " + ForwardedFor.Value);
						else
							ProxyRequest.Headers.Add("X-Forwarded-For", s);

						sb.Append(";proto=http");
						if (Request.Encrypted)
						{
							sb.Append('s');
							ProxyRequest.Headers.Add("X-Forwarded-Proto", "https");
						}
						else
							ProxyRequest.Headers.Add("X-Forwarded-Proto", "http");

						if (!(Request.Header.Host is null))
						{
							sb.Append(";host=");
							sb.Append(s = Request.Header.Host.Value);

							ProxyRequest.Headers.Add("X-Forwarded-Host", s);
							ProxyRequest.Headers.Add("Forwarded", sb.ToString());

							sb.Clear();

							sb.Append("HTTP/");
							sb.Append(CommonTypes.Encode(Request.Header.HttpVersion, 1));
							sb.Append(' ');
							sb.Append(s);

							if (Request.Header.TryGetHeaderField("Via", out HttpField Via))
							{
								sb.Append(", ");
								sb.Append(Via.Value);
							}

							ProxyRequest.Headers.Add("Via", sb.ToString());
						}
						else
							ProxyRequest.Headers.Add("Forwarded", sb.ToString());

						await this.BeforeForwardRequest.Raise(this, new ProxyRequestEventArgs(ProxyRequest, Request, Response), false);

						if (HasSniffers)
						{
							foreach (KeyValuePair<string, IEnumerable<string>> Header in ProxyRequest.Headers)
							{
								Message.Append(Header.Key);
								Message.Append(": ");
								Message.AppendLine(string.Join(", ", Header.Value));
							}

							if (!(ProxyRequest.Content is null))
							{
								foreach (KeyValuePair<string, IEnumerable<string>> Header in ProxyRequest.Content.Headers)
								{
									Message.Append(Header.Key);
									Message.Append(": ");
									Message.AppendLine(string.Join(", ", Header.Value));
								}
							}

							this.comLayer.TransmitText(Message.ToString());
							Message.Clear();
						}

						Limit.Start();

						ProxyResponse = OnlyPublicAddresses ?
							await this.SendToPublicServer(HttpClient, ProxyRequest, Completion, Limit, Handler.CookieContainer) :
							await HttpClient.SendAsync(ProxyRequest, Completion, Limit.Token);

						Limit.Stop();

						if (ProxyResponse.StatusCode == HttpStatusCode.SwitchingProtocols)
							throw new NotImplementedException("The proxy does not support protocol upgrades, for instance to web sockets.");

						Response.StatusCode = (int)ProxyResponse.StatusCode;
						Response.StatusMessage = ProxyResponse.ReasonPhrase;

						if (HasSniffers)
						{
							Message.Append(Response.StatusCode.ToString());
							Message.Append(' ');
							Message.AppendLine(Response.StatusMessage);
						}

						foreach (KeyValuePair<string, IEnumerable<string>> Header in ProxyResponse.Headers)
						{
							FieldName = Header.Key;

							if (CheckCase && httpHeaderFields.TryGetValue(FieldName, out FieldName2))
								FieldName = FieldName2;

							if (HasSniffers)
							{
								Message.Append(FieldName);
								Message.Append(": ");
								Message.AppendLine(string.Join(", ", Header.Value));
							}

							switch (FieldName)
							{
								case "Transfer-Encoding":
								case "X-Content-Type-Options":
									break;

								case "Set-Cookie":
									if (!(Session is null))
									{
										foreach (string Value in Header.Value)
										{
											Cookie Cookie = Cookie.FromSetCookie(Value);
											if (Cookie is null)
												continue;

											if (Cookie.Name == HttpSessionID)
												Session[SpacePrefixedHttpSessionID] = Cookie;
											else
												Response.SetCookie(Cookie);
										}
									}
									else
									{
										foreach (string Value in Header.Value)
										{
											Cookie Cookie = Cookie.FromSetCookie(Value);
											if (Cookie is null)
												continue;

											// A web server selected by the client must not be able to replace the session the client has with
											// the proxy.
											if (this.onlyAbsoluteUris && Cookie.Name == HttpSessionID)
												continue;

											Response.SetCookie(Cookie);
										}
									}
									break;

								case "Connection":
									if (Request.Http2Stream is null)    // Ignore if using HTTP/2
									{
										foreach (string Value in Header.Value)
											Response.SetHeader(FieldName, Value);
									}
									break;

								default:
									foreach (string Value in Header.Value)
										Response.SetHeader(FieldName, Value);
									break;
							}
						}

						HttpContent Content = ProxyResponse.Content;
						Stream ContentStream = null;

						if (!(Content is null))
						{
							foreach (KeyValuePair<string, IEnumerable<string>> Header in Content.Headers)
							{
								FieldName = Header.Key;

								if (CheckCase && httpHeaderFields.TryGetValue(FieldName, out FieldName2))
									FieldName = FieldName2;

								if (HasSniffers)
								{
									Message.Append(FieldName);
									Message.Append(": ");
									Message.AppendLine(string.Join(", ", Header.Value));
								}

								switch (FieldName)
								{
									case "Content-Length":
									case "Content-Encoding":
										break;

									default:
										foreach (string Value in Header.Value)
											Response.SetHeader(FieldName, Value);
										break;
								}
							}

							if (Response.StatusCode != 204 && Response.StatusCode != 304)		// Must not have content, and no length.
							{
								Response.ContentLength = Content.Headers.ContentLength;

								if (LoadAnswer)
									ContentStream = new MemoryStream(await Content.ReadAsByteArrayAsync());
								else if (!OnlyHeader)
									ContentStream = await Content.ReadAsStreamAsync();
							}
						}

						if (HasSniffers)
							this.ReceiveText(Message.ToString());

						await BeforeForwardResponse.Raise(this, new ProxyResponseEventArgs(ProxyResponse, Request, Response), false);

						if (ContentStream is null || await this.ReturnContent(ContentStream, Response, Limit))
							await Response.SendResponse();
						else
							await Response.DisposeAsync();
					}
				}
			}
			catch (HttpException ex)
			{
				try
				{
					await Response.SendResponse(ex);
				}
				catch (Exception)
				{
					// Ignore
				}
			}
			catch (Exception ex)
			{
				if (Limit.Exceeded)
				{
					ex = new TimeoutException("Timeout. The web server has not responded within " + this.timeout.TotalSeconds.ToString() +
						" seconds.", ex);
				}
				else if (this.closed.IsCancellationRequested)
					ex = new ServiceUnavailableException("The proxy has been closed.");

				try
				{
					await Response.SendResponse(ex);
				}
				catch (Exception)
				{
					// Ignore
				}
			}
			finally
			{
				ProxyResponse?.Dispose();
				Limit.Dispose();
			}
		}

		/// <summary>
		/// Returns content from the remote web server to the client, in blocks. The next block is not read, until the client has accepted the
		/// previous one.
		/// </summary>
		/// <param name="Content">Content from the remote web server.</param>
		/// <param name="Response">Response to the client.</param>
		/// <param name="Limit">Time limit for the remote web server.</param>
		/// <returns>If all content has been returned (true), or if the client has disconnected (false).</returns>
		private async Task<bool> ReturnContent(Stream Content, HttpResponse Response, TimeLimit Limit)
		{
			const string TooLarge = "The response is too large. It can only be returned over HTTP.";

			// Over XMPP, blocks are filled before they are sent. Short content is then sent together with the header, and if the remote web server
			// breaks off early, an error can still be returned.

			bool OverXmpp = Response.InternalClientConnection is null;
			byte[] Buffer = new byte[OverXmpp ? (int)Math.Min(Response.ContentLength ?? XmppBlockSize, XmppBlockSize) : BlockSize];
			long NrReturned = 0;

			if (OverXmpp && Response.ContentLength > XmppMaxSize)
				throw new IOException(TooLarge);

			while (true)
			{
				int NrBytes = 0;
				int NrRead;

				do
				{
					Limit.Start();
					Task<int> Read = Content.ReadAsync(Buffer, NrBytes, Buffer.Length - NrBytes, Limit.Token);

					if (!Read.IsCompleted && !OverXmpp && NrReturned > 0)
					{
						// The remote web server makes a pause. The client gets what has been received so far, for instance events.

						Limit.Stop();
						await Response.Flush(false);
						Limit.Start();
					}

					NrRead = await Read;
					Limit.Stop();

					NrBytes += NrRead;
				}
				while (OverXmpp && NrRead > 0 && NrBytes < Buffer.Length);

				if (NrBytes == 0)
					return true;

				if (OverXmpp && NrReturned + NrBytes > XmppMaxSize)
					throw new IOException(TooLarge);

				if (OverXmpp && NrRead == 0 && NrReturned == 0)
					Response.ContentLength = NrBytes;		// Everything has been read. Short content is then sent together with the header.

				if (this.comLayer.HasSniffers)
					this.comLayer.ReceiveBinary(false, Buffer, 0, NrBytes);

				await Response.Write(false, Buffer, 0, NrBytes);
				NrReturned += NrBytes;

				if (NrReturned == Response.ContentLength)
					return true;

				if (Response.ClientGone)
					return false;
			}
		}

		#region Web servers selected by clients

		/// <summary>
		/// Sends a request to a web server that has been selected by the client. The address of the web server is checked, to make sure
		/// the client does not use the proxy to reach web servers it is not able to reach itself. If the web server redirects the
		/// request, the new address is checked in the same way, before the redirection is followed.
		/// </summary>
		/// <param name="HttpClient">HTTP client. Automatic redirection and automatic processing of cookies must be disabled.</param>
		/// <param name="ProxyRequest">Request to send.</param>
		/// <param name="Completion">If the content of the response should be loaded.</param>
		/// <param name="Limit">Time limit for each web server.</param>
		/// <param name="Cookies">Cookies to use. Cookies in the responses are added.</param>
		/// <returns>Response.</returns>
		/// <exception cref="ForbiddenException">If a web server does not have a public address.</exception>
		private async Task<HttpResponseMessage> SendToPublicServer(HttpClient HttpClient, HttpRequestMessage ProxyRequest,
			HttpCompletionOption Completion, TimeLimit Limit, CookieContainer Cookies)
		{
			HttpMethod Method = ProxyRequest.Method;
			Uri RemoteUri = ProxyRequest.RequestUri;
			Func<HttpContent> CreateContent = null;		// Requests dispose of their content. They need new objects, when they are sent again.
			int NrRedirections = 0;

			if (ProxyRequest.Content is ForwardedContent Content)
				CreateContent = Content.Copy;
			else if (!(ProxyRequest.Content is null))
			{
				byte[] Data = await ProxyRequest.Content.ReadAsByteArrayAsync();
				CreateContent = () => new ByteArrayContent(Data);
			}

			while (true)
			{
				HttpResponseMessage ProxyResponse = await SendToPublicAddress(HttpClient, ProxyRequest, Method, RemoteUri,
					CreateContent, Completion, Cookies, NrRedirections > 0, Limit.Token);

				AddCookies(ProxyResponse, RemoteUri, Cookies);

				Uri Location = GetRedirection(ProxyResponse, RemoteUri);
				if (Location is null || ++NrRedirections > MaxRedirections)
					return ProxyResponse;

				if (RequiresGet(ProxyResponse, Method))
				{
					Method = HttpMethod.Get;
					CreateContent = null;
				}

				ProxyResponse.Dispose();
				RemoteUri = Location;
				Limit.Start();

				if (this.comLayer.HasSniffers)
					this.comLayer.Information("Redirected to " + RemoteUri.ToString());
			}
		}

		/// <summary>
		/// Sends a request to a web server, after having made sure it has a public address.
		/// </summary>
		/// <param name="HttpClient">HTTP client</param>
		/// <param name="ProxyRequest">Original request, containing the headers to send.</param>
		/// <param name="Method">Method to use.</param>
		/// <param name="RemoteUri">URI of resource.</param>
		/// <param name="CreateContent">Creates the content to send. Null, if none.</param>
		/// <param name="Completion">If the content of the response should be loaded.</param>
		/// <param name="Cookies">Cookies to use.</param>
		/// <param name="Redirected">If the request has been redirected.</param>
		/// <param name="Cancel">Cancellation token.</param>
		/// <returns>Response.</returns>
		/// <exception cref="ForbiddenException">If the web server does not have a public address.</exception>
		private async Task<HttpResponseMessage> SendToPublicAddress(HttpClient HttpClient, HttpRequestMessage ProxyRequest,
			HttpMethod Method, Uri RemoteUri, Func<HttpContent> CreateContent, HttpCompletionOption Completion, CookieContainer Cookies,
			bool Redirected, CancellationToken Cancel)
		{
			IPAddress[] Addresses = await GetPublicAddresses(RemoteUri);
			string CookieHeader = Cookies.GetCookieHeader(RemoteUri);
#if WINDOWS_UWP
			int NrAddresses = 1;
#else
			int NrAddresses = Addresses.Length;
			bool HasName = RemoteUri.HostNameType != UriHostNameType.IPv4 && RemoteUri.HostNameType != UriHostNameType.IPv6;
#endif
			int i = 0;

			while (true)
			{
				using (HttpRequestMessage Request = new HttpRequestMessage(Method, RemoteUri))
				{
					Request.Version = ProxyRequest.Version;

					foreach (KeyValuePair<string, IEnumerable<string>> Header in ProxyRequest.Headers)
					{
						if (Redirected && (Header.Key == "Authorization" || Header.Key == "Host"))
							continue;   // Only valid for the first web server.

						Request.Headers.TryAddWithoutValidation(Header.Key, Header.Value);
					}

					if (!string.IsNullOrEmpty(CookieHeader))
						Request.Headers.TryAddWithoutValidation("Cookie", CookieHeader);

					if (!(CreateContent is null))
					{
						Request.Content = CreateContent();

						foreach (KeyValuePair<string, IEnumerable<string>> Header in ProxyRequest.Content.Headers)
						{
							if (Header.Key != "Content-Length")
								Request.Content.Headers.TryAddWithoutValidation(Header.Key, Header.Value);
						}
					}

#if !WINDOWS_UWP
					if (HasName)
					{
						// The connection is made to the address that has been checked. If the name was used, it would be looked up again. The
						// owner of the name could then return another address. The Host header contains the name. It is also used when the
						// certificate of the web server is validated.

						if (string.IsNullOrEmpty(Request.Headers.Host))
						{
							Request.Headers.Host = RemoteUri.IsDefaultPort ? RemoteUri.IdnHost :
								RemoteUri.IdnHost + ":" + RemoteUri.Port.ToString();
						}

						Request.RequestUri = new UriBuilder(RemoteUri)
						{
							Host = Addresses[i].ToString()
						}.Uri;
					}
#endif
					try
					{
						return await HttpClient.SendAsync(Request, Completion, Cancel);
					}
					catch (HttpRequestException ex) when (ex.InnerException is SocketException && i < NrAddresses - 1)
					{
						i++;    // Unable to connect to the address. Try the next one.
					}
				}
			}
		}

		/// <summary>
		/// Gets the public addresses of a web server.
		/// </summary>
		/// <param name="RemoteUri">URI of resource on web server.</param>
		/// <returns>Public addresses. (At least one.)</returns>
		/// <exception cref="ForbiddenException">If the web server does not have a public address.</exception>
		private async Task<IPAddress[]> GetPublicAddresses(Uri RemoteUri)
		{
			if (RemoteUri.Scheme != Uri.UriSchemeHttp && RemoteUri.Scheme != Uri.UriSchemeHttps)
				throw new BadRequestException("The address must begin with http:// or https://.");

			IPAddress[] Addresses;

			if (IPAddress.TryParse(RemoteUri.DnsSafeHost, out IPAddress Address))
				Addresses = new IPAddress[] { Address };
			else
				Addresses = await Dns.GetHostAddressesAsync(RemoteUri.IdnHost);

			List<IPAddress> Result = new List<IPAddress>();

			foreach (IPAddress A in Addresses)
			{
				if (this.IsAddressAllowed(A))
					Result.Add(A);
			}

			if (Result.Count == 0)
				throw new ForbiddenException("The proxy only forwards requests to other web servers that have a public address on the Internet.");

			return Result.ToArray();
		}

		/// <summary>
		/// Checks if requests can be forwarded to an address, when the web server has been selected by the client, and local addresses are
		/// not allowed (<see cref="AllowLocalAddresses"/>).
		/// </summary>
		/// <param name="Address">Address of web server.</param>
		/// <returns>If requests can be forwarded to the address. By default, the address must be public, and must not belong to the machine
		/// itself.</returns>
		protected virtual bool IsAddressAllowed(IPAddress Address)
		{
			return IsPublicAddress(Address) && !IsOwnAddress(Address);
		}

		/// <summary>
		/// Checks if an address is one of the addresses of the machine itself. A public address is not enough to know that a service on the
		/// machine is available on the Internet: A firewall can protect it from others, but not from the machine itself.
		/// </summary>
		/// <param name="Address">Address to check.</param>
		/// <returns>If the address belongs to the machine itself.</returns>
		private static bool IsOwnAddress(IPAddress Address)
		{
#if !WINDOWS_UWP
			if (Address.IsIPv4MappedToIPv6)
				Address = Address.MapToIPv4();

			foreach (NetworkInterface Interface in NetworkInterface.GetAllNetworkInterfaces())
			{
				foreach (UnicastIPAddressInformation UnicastAddress in Interface.GetIPProperties().UnicastAddresses)
				{
					if (UnicastAddress.Address.Equals(Address))
						return true;
				}
			}
#endif
			return false;
		}

		/// <summary>
		/// Checks if an address is public, i.e. if it can be used to reach a machine from anywhere on the Internet. Loopback, private,
		/// link-local, shared and multicast addresses, and addresses reserved for special purposes, are not public.
		///
		/// References:
		/// https://www.iana.org/assignments/iana-ipv4-special-registry/iana-ipv4-special-registry.xhtml
		/// https://www.iana.org/assignments/iana-ipv6-special-registry/iana-ipv6-special-registry.xhtml
		/// </summary>
		/// <param name="Address">Address to check.</param>
		/// <returns>If the address is public.</returns>
		public static bool IsPublicAddress(IPAddress Address)
		{
			byte[] A = Address.GetAddressBytes();

			if (A.Length == 4)
				return IsPublicIPv4Address(A, 0);

			if (Address.IsIPv4MappedToIPv6)                                     // ::ffff:0:0/96, IPv4-mapped addresses
				return IsPublicIPv4Address(A, 12);

			int Part0 = (A[0] << 8) | A[1];
			int Part1 = (A[2] << 8) | A[3];

			if (Part0 == 0x0064 && Part1 == 0xff9b)                             // 64:ff9b::/96, translation to IPv4
			{
				for (int i = 4; i < 12; i++)
				{
					if (A[i] != 0)
						return false;                                           // 64:ff9b:1::/48, local translation to IPv4
				}

				return IsPublicIPv4Address(A, 12);
			}

			if ((Part0 & 0xe000) != 0x2000)                                     // 2000::/3 contains all global unicast addresses.
				return false;

			switch (Part0)
			{
				case 0x2001:
					return Part1 >= 0x0200 && Part1 != 0x0db8;                  // 2001::/23, protocols; 2001:db8::/32, documentation

				case 0x2002:                                                    // 2002::/16, 6to4
					return IsPublicIPv4Address(A, 2);

				case 0x3fff:
					return Part1 >= 0x1000;                                     // 3fff::/20, documentation

				default:
					return true;
			}
		}

		private static bool IsPublicIPv4Address(byte[] Address, int Offset)
		{
			byte A = Address[Offset];
			byte B = Address[Offset + 1];
			byte C = Address[Offset + 2];
			byte D = Address[Offset + 3];

			switch (A)
			{
				case 0:                                                         // 0.0.0.0/8, this network
				case 10:                                                        // 10.0.0.0/8, private
				case 127:                                                       // 127.0.0.0/8, loopback
					return false;

				case 100:
					return (B & 0xc0) != 64;                                    // 100.64.0.0/10, shared address space

				case 168:
					return B != 63 || C != 129 || D != 16;                      // 168.63.129.16, Azure, inside virtual machines

				case 169:
					return B != 254;                                            // 169.254.0.0/16, link-local

				case 172:
					return (B & 0xf0) != 16;                                    // 172.16.0.0/12, private

				case 192:
					switch (B)
					{
						case 0:
							return C != 0 && C != 2;                            // 192.0.0.0/24, protocols; 192.0.2.0/24, documentation

						case 88:
							return C != 99;                                     // 192.88.99.0/24, 6to4 relays

						case 168:
							return false;                                       // 192.168.0.0/16, private

						default:
							return true;
					}

				case 198:
					if (B == 18 || B == 19)
						return false;                                           // 198.18.0.0/15, benchmarking

					return B != 51 || C != 100;                                 // 198.51.100.0/24, documentation

				case 203:
					return B != 0 || C != 113;                                  // 203.0.113.0/24, documentation

				default:
					return A < 224;                                             // 224.0.0.0/4, multicast; 240.0.0.0/4, reserved
			}
		}

		/// <summary>
		/// Adds the cookies in a response.
		/// </summary>
		/// <param name="ProxyResponse">Response received.</param>
		/// <param name="RemoteUri">URI of request.</param>
		/// <param name="Cookies">Collection of cookies.</param>
		private static void AddCookies(HttpResponseMessage ProxyResponse, Uri RemoteUri, CookieContainer Cookies)
		{
			if (!ProxyResponse.Headers.TryGetValues("Set-Cookie", out IEnumerable<string> Values))
				return;

			foreach (string Value in Values)
			{
				try
				{
					Cookies.SetCookies(RemoteUri, Value);
				}
				catch (CookieException)
				{
					// Ignore invalid cookies, and cookies for other domains.
				}
			}
		}

		/// <summary>
		/// Gets the new address, if a response redirects a request. The rules are the same as for <see cref="HttpClientHandler"/>.
		/// </summary>
		/// <param name="ProxyResponse">Response received.</param>
		/// <param name="RemoteUri">URI of request.</param>
		/// <returns>New address, or null if the request has not been redirected, or if the redirection is not to be followed.</returns>
		private static Uri GetRedirection(HttpResponseMessage ProxyResponse, Uri RemoteUri)
		{
			switch ((int)ProxyResponse.StatusCode)
			{
				case 300:
				case 301:
				case 302:
				case 303:
				case 307:
				case 308:
					break;

				default:
					return null;
			}

			Uri Location = ProxyResponse.Headers.Location;
			if (Location is null)
				return null;

			if (!Location.IsAbsoluteUri)
				Location = new Uri(RemoteUri, Location);

			if (Location.Scheme == Uri.UriSchemeHttps ||
				(Location.Scheme == Uri.UriSchemeHttp && RemoteUri.Scheme == Uri.UriSchemeHttp))
			{
				return Location;
			}
			else
				return null;
		}

		/// <summary>
		/// If a redirected request is to be made using the GET method. The rules are the same as for <see cref="HttpClientHandler"/>.
		/// </summary>
		/// <param name="ProxyResponse">Response received.</param>
		/// <param name="Method">Method of request.</param>
		/// <returns>If the GET method is to be used.</returns>
		private static bool RequiresGet(HttpResponseMessage ProxyResponse, HttpMethod Method)
		{
			switch ((int)ProxyResponse.StatusCode)
			{
				case 300:
				case 301:
				case 302:
					return Method == HttpMethod.Post;

				case 303:
					return Method != HttpMethod.Get && Method != HttpMethod.Head;

				default:
					return false;
			}
		}

		#endregion

		/// <summary>
		/// Event raised before a request is forwarded
		/// </summary>
		public event EventHandlerAsync<ProxyRequestEventArgs> BeforeForwardRequest;

		/// <summary>
		/// Event raised before a response is forwarded
		/// </summary>
		public event EventHandlerAsync<ProxyResponseEventArgs> BeforeForwardResponse;

		#region ICommunicationLayer

		/// <summary>
		/// If events raised from the communication layer are decoupled, i.e. executed
		/// in parallel with the source that raised them.
		/// </summary>
		public bool DecoupledEvents => this.comLayer.DecoupledEvents;

		/// <summary>
		/// Adds a sniffer to the node.
		/// </summary>
		/// <param name="Sniffer">Sniffer to add.</param>
		public void Add(ISniffer Sniffer)
		{
			this.comLayer.Add(Sniffer);
		}

		/// <summary>
		/// Adds a range of sniffers to the node.
		/// </summary>
		/// <param name="Sniffers">Sniffers to add.</param>
		public void AddRange(IEnumerable<ISniffer> Sniffers)
		{
			this.comLayer.AddRange(Sniffers);
		}

		/// <summary>
		/// Removes a sniffer, if registered.
		/// </summary>
		/// <param name="Sniffer">Sniffer to remove.</param>
		/// <returns>If the sniffer was found and removed.</returns>
		public bool Remove(ISniffer Sniffer) => this.comLayer.Remove(Sniffer);

		/// <summary>
		/// Registered sniffers.
		/// </summary>
		public ISniffer[] Sniffers => this.comLayer.Sniffers;

		/// <summary>
		/// If there are sniffers registered on the object.
		/// </summary>
		public bool HasSniffers => this.comLayer.HasSniffers;

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		public IEnumerator<ISniffer> GetEnumerator() => this.comLayer.GetEnumerator();

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>An System.Collections.IEnumerator object that can be used to iterate through the collection.</returns>
		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => this.comLayer.GetEnumerator();

		/// <summary>
		/// Called when binary data has been received.
		/// </summary>
		/// <param name="Count">Number of bytes received.</param>
		public void ReceiveBinary(int Count) => this.comLayer.ReceiveBinary(Count);

		/// <summary>
		/// Called when binary data has been received.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary Data.</param>
		public void ReceiveBinary(bool ConstantBuffer, byte[] Data) => this.comLayer.ReceiveBinary(ConstantBuffer, Data);

		/// <summary>
		/// Called when binary data has been received.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary Data.</param>
		/// <param name="Offset">Offset into buffer where received data begins.</param>
		/// <param name="Count">Number of bytes received.</param>
		public void ReceiveBinary(bool ConstantBuffer, byte[] Data, int Offset, int Count) => this.comLayer.ReceiveBinary(ConstantBuffer, Data, Offset, Count);

		/// <summary>
		/// Called when binary data has been transmitted.
		/// </summary>
		/// <param name="Count">Number of bytes transmitted.</param>
		public void TransmitBinary(int Count) => this.comLayer.TransmitBinary(Count);

		/// <summary>
		/// Called when binary data has been transmitted.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary Data.</param>
		public void TransmitBinary(bool ConstantBuffer, byte[] Data) => this.comLayer.TransmitBinary(ConstantBuffer, Data);

		/// <summary>
		/// Called when binary data has been transmitted.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary Data.</param>
		/// <param name="Offset">Offset into buffer where transmitted data begins.</param>
		/// <param name="Count">Number of bytes transmitted.</param>
		public void TransmitBinary(bool ConstantBuffer, byte[] Data, int Offset, int Count) => this.comLayer.TransmitBinary(ConstantBuffer, Data, Offset, Count);

		/// <summary>
		/// Called when text has been received.
		/// </summary>
		/// <param name="Text">Text</param>
		public void ReceiveText(string Text) => this.comLayer.ReceiveText(Text);

		/// <summary>
		/// Called when text has been transmitted.
		/// </summary>
		/// <param name="Text">Text</param>
		public void TransmitText(string Text) => this.comLayer.TransmitText(Text);

		/// <summary>
		/// Called to inform the viewer of something.
		/// </summary>
		/// <param name="Comment">Comment.</param>
		public void Information(string Comment) => this.comLayer.Information(Comment);

		/// <summary>
		/// Called to inform the viewer of a warning state.
		/// </summary>
		/// <param name="Warning">Warning.</param>
		public void Warning(string Warning) => this.comLayer.Warning(Warning);

		/// <summary>
		/// Called to inform the viewer of an error state.
		/// </summary>
		/// <param name="Error">Error.</param>
		public void Error(string Error) => this.comLayer.Error(Error);

		/// <summary>
		/// Called to inform the viewer of an exception state.
		/// </summary>
		/// <param name="Exception">Exception.</param>
		public void Exception(Exception Exception) => this.comLayer.Exception(Exception);

		/// <summary>
		/// Called to inform the viewer of an exception state.
		/// </summary>
		/// <param name="Exception">Exception.</param>
		public void Exception(string Exception) => this.comLayer.Exception(Exception);

		/// <summary>
		/// Called when binary data has been received.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Count">Number of bytes received.</param>
		public void ReceiveBinary(DateTime Timestamp, int Count) => this.comLayer.ReceiveBinary(Timestamp, Count);

		/// <summary>
		/// Called when binary data has been received.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary Data.</param>
		public void ReceiveBinary(DateTime Timestamp, bool ConstantBuffer, byte[] Data) => this.comLayer.ReceiveBinary(Timestamp, ConstantBuffer, Data);

		/// <summary>
		/// Called when binary data has been received.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary Data.</param>
		/// <param name="Offset">Offset into buffer where received data begins.</param>
		/// <param name="Count">Number of bytes received.</param>
		public void ReceiveBinary(DateTime Timestamp, bool ConstantBuffer, byte[] Data, int Offset, int Count) => this.comLayer.ReceiveBinary(Timestamp, ConstantBuffer, Data, Offset, Count);

		/// <summary>
		/// Called when binary data has been transmitted.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Count">Number of bytes transmitted.</param>
		public void TransmitBinary(DateTime Timestamp, int Count) => this.comLayer.TransmitBinary(Timestamp, Count);

		/// <summary>
		/// Called when binary data has been transmitted.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary Data.</param>
		public void TransmitBinary(DateTime Timestamp, bool ConstantBuffer, byte[] Data) => this.comLayer.TransmitBinary(Timestamp, ConstantBuffer, Data);

		/// <summary>
		/// Called when binary data has been transmitted.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Binary Data.</param>
		/// <param name="Offset">Offset into buffer where transmitted data begins.</param>
		/// <param name="Count">Number of bytes transmitted.</param>
		public void TransmitBinary(DateTime Timestamp, bool ConstantBuffer, byte[] Data, int Offset, int Count) => this.comLayer.TransmitBinary(Timestamp, ConstantBuffer, Data, Offset, Count);

		/// <summary>
		/// Called when text has been received.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Text">Text</param>
		public void ReceiveText(DateTime Timestamp, string Text) => this.comLayer.ReceiveText(Timestamp, Text);

		/// <summary>
		/// Called when text has been transmitted.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Text">Text</param>
		public void TransmitText(DateTime Timestamp, string Text) => this.comLayer.TransmitText(Timestamp, Text);

		/// <summary>
		/// Called to inform the viewer of something.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Comment">Comment.</param>
		public void Information(DateTime Timestamp, string Comment) => this.comLayer.Information(Timestamp, Comment);

		/// <summary>
		/// Called to inform the viewer of a warning state.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Warning">Warning.</param>
		public void Warning(DateTime Timestamp, string Warning) => this.comLayer.Warning(Timestamp, Warning);

		/// <summary>
		/// Called to inform the viewer of an error state.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Error">Error.</param>
		public void Error(DateTime Timestamp, string Error) => this.comLayer.Error(Timestamp, Error);

		/// <summary>
		/// Called to inform the viewer of an exception state.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Exception">Exception.</param>
		public void Exception(DateTime Timestamp, string Exception) => this.comLayer.Exception(Timestamp, Exception);

		/// <summary>
		/// Called to inform the viewer of an exception state.
		/// </summary>
		/// <param name="Timestamp">Timestamp of event.</param>
		/// <param name="Exception">Exception.</param>
		public void Exception(DateTime Timestamp, Exception Exception) => this.comLayer.Exception(Timestamp, Exception);

		#endregion

	}
}
