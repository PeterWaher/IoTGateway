using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Runtime.Temporary;

namespace Waher.Networking.HTTP
{
	/// <summary>
	/// Receives the content of a request.
	///
	/// Small content is kept in memory, and the request is checked when all of it has been received. Before content is stored in a file, or
	/// more is received than clients can send without logging in, the request is checked: the resource must exist, the client must have logged
	/// in, if the resource requires it, and the content must not be too large. If the request will be refused, its content is not stored. The
	/// client gets the error when it has sent its content, as many clients do not read the response before that.
	/// </summary>
	internal class RequestContentStream : TemporaryStream
	{
		/// <summary>
		/// Content up to this size, in bytes, is always kept in memory.
		/// </summary>
		private const int minSizeInFile = 16384;

		private readonly object synchObj = new object();
		private readonly HttpRequest request;
		private readonly long maxSizeInMemory;
		private readonly long maxUncheckedSize;
		private HttpException error = null;
		private long size = 0;				// Number of bytes received, stored or not.
		private long maxSize = 0;
		private long nrInMemory = 0;		// Number of bytes counted by the server, while the content is in memory.
		private long nrAnonymous = 0;		// Number of bytes counted by the server, if the client is not known.
		private bool knownClient = false;
		private bool requestChecked = false;
		private bool inFile = false;
		private bool completed = false;
		private bool writing = false;
		private bool disposed = false;

		/// <summary>
		/// Receives the content of a request.
		/// </summary>
		/// <param name="Request">Request, without its content.</param>
		public RequestContentStream(HttpRequest Request)
			: this(Request, Math.Min(DefaultThreasholdBytes, HttpClientConnection.MaxInmemoryMessageSize))
		{
		}

		private RequestContentStream(HttpRequest Request, int MaxSizeInMemory)
			: base(MaxSizeInMemory)
		{
			this.request = Request;
			this.maxSizeInMemory = MaxSizeInMemory;
			this.maxUncheckedSize = Math.Min(MaxSizeInMemory, Request.Server.MaxAnonymousContentSize);
		}

		/// <summary>
		/// Releases what has been counted, if the stream has not been disposed.
		/// </summary>
		~RequestContentStream()
		{
			this.StopCounting();
		}

		/// <summary>
		/// Number of bytes received. They have not been stored, if there is an <see cref="Error"/>.
		/// </summary>
		public long Size => this.size;

		/// <summary>
		/// Why the content is not stored, or null, if it is.
		/// </summary>
		public HttpException Error => this.error;

		/// <summary>
		/// Is called when all content has been received. The content is then read from the start.
		/// </summary>
		/// <returns>If the content has been stored, and can be read.</returns>
		public bool Complete()
		{
			lock (this.synchObj)
			{
				this.completed = true;

				if (!(this.error is null) || this.disposed)
					return false;

				this.Position = 0;
				return true;
			}
		}

		/// <summary>
		/// Receives content.
		/// </summary>
		/// <param name="buffer">Buffer containing the content.</param>
		/// <param name="offset">Offset into buffer, where the content starts.</param>
		/// <param name="count">Number of bytes.</param>
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.completed)
				base.Write(buffer, offset, count);
			else
				this.WriteAsync(buffer, offset, count, CancellationToken.None).GetAwaiter().GetResult();
		}

		/// <summary>
		/// Receives content.
		/// </summary>
		/// <param name="buffer">Buffer containing the content.</param>
		/// <param name="offset">Offset into buffer, where the content starts.</param>
		/// <param name="count">Number of bytes.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (this.completed)
			{
				await base.WriteAsync(buffer, offset, count, cancellationToken);
				return;
			}

			lock (this.synchObj)
			{
				if (this.disposed)
					return;		// The client has disconnected.

				this.writing = true;
			}

			try
			{
				if (await this.Accept(count))
					await base.WriteAsync(buffer, offset, count, cancellationToken);
			}
			finally
			{
				bool Dispose;

				lock (this.synchObj)
				{
					this.writing = false;
					Dispose = this.disposed;
				}

				if (Dispose)
					this.RemoveContent();
			}
		}

		/// <summary>
		/// Checks if more content can be stored.
		/// </summary>
		/// <param name="NrBytes">Number of bytes received.</param>
		/// <returns>If the bytes are to be stored.</returns>
		private async Task<bool> Accept(int NrBytes)
		{
			this.size += NrBytes;

			if (!(this.error is null))
				return false;

			bool InMemory = !this.inFile && this.size <= this.maxSizeInMemory && this.KeepInMemory(NrBytes);

			if (InMemory && this.size <= this.maxUncheckedSize)
				return true;

			if (!this.requestChecked)
				await this.CheckRequest();

			if (this.error is null)
			{
				if (this.size > this.maxSize)
					this.error = this.ContentTooLarge();
				else if (!InMemory && !this.knownClient && !this.CountAnonymous(this.size - this.nrAnonymous))
				{
					this.error = new ServiceUnavailableException("The server receives too much content from clients that have not logged in. Please try again later.",
						new KeyValuePair<string, string>("Retry-After", "60"));
				}
			}

			if (!(this.error is null))
			{
				this.RemoveContent();
				return false;
			}

			if (!InMemory && !this.inFile)
				this.MoveToFile();

			return true;
		}

		private bool KeepInMemory(int NrBytes)
		{
			Interlocked.Add(ref this.nrInMemory, NrBytes);

			return this.request.Server.ContentInMemory(NrBytes) || this.size <= minSizeInFile;
		}

		private void MoveToFile()
		{
			this.inFile = true;

			if (this.size <= this.maxSizeInMemory)
			{
				// The base class moves the content to a file when it becomes too large.

				this.SetLength(this.maxSizeInMemory + 1);
				this.SetLength(this.Position);
			}

			this.StopCountingMemory();		// If the content is larger, it is moved when the bytes received are written.
		}

		private bool CountAnonymous(long NrBytes)
		{
			if (!this.request.Server.TryCountAnonymousContent(NrBytes))
				return false;

			Interlocked.Add(ref this.nrAnonymous, NrBytes);
			return true;
		}

		private void StopCountingMemory()
		{
			long NrBytes = Interlocked.Exchange(ref this.nrInMemory, 0);

			if (NrBytes > 0)
				this.request.Server.ContentInMemory(-NrBytes);
		}

		private void StopCounting()
		{
			this.StopCountingMemory();

			long NrBytes = Interlocked.Exchange(ref this.nrAnonymous, 0);

			if (NrBytes > 0)
				this.request.Server.AnonymousContentRemoved(NrBytes);
		}

		/// <summary>
		/// Checks the request, before its content is stored. The request is checked again when all content has been received.
		/// </summary>
		private async Task CheckRequest()
		{
			HttpServer Server = this.request.Server;

			try
			{
				if (!Server.TryGetResource(this.request, true, out HttpResource Resource, out string SubPath))
					throw new NotFoundException("Resource not found: " + Server.CheckResourceOverride(this.request.Header.Resource));

				this.request.Resource = Resource;
				this.request.SubPath = SubPath;

				HttpAuthenticationScheme[] AuthenticationSchemes = Resource.GetAuthenticationSchemes(this.request);

				if (HttpServer.RequiresLogin(this.request, AuthenticationSchemes))
				{
					HttpException LoginError = await Server.CheckLogin(this.request, Resource, AuthenticationSchemes);

					if (!(LoginError is null))
						throw LoginError;

					if (this.request.User is null)
						throw new UnauthorizedException("Unauthorized access prohibited.", Array.Empty<string>());	// See HttpServer.GetChallenges
				}

				Resource.Validate(this.request);

				this.CheckSize();
			}
			catch (HttpException ex)
			{
				this.error = ex;
			}
			catch (Exception ex)
			{
				this.error = new InternalServerErrorException(ex);
			}
			finally
			{
				this.requestChecked = true;
			}
		}

		/// <summary>
		/// Checks how much content the client can send to the resource of the request. If the resource requires a login, it must have been checked.
		/// </summary>
		/// <exception cref="HttpException">If the content cannot be accepted.</exception>
		public void CheckSize()
		{
			bool KnownClient = this.request.Server.IsLoggedIn(this.request);

			this.maxSize = Math.Min(this.request.Resource.GetMaxContentSize(this.request, ref KnownClient), HttpClientConnection.MaxEntitySize);
			this.knownClient = KnownClient;
			this.requestChecked = true;

			if ((this.request.Header.ContentLength?.ContentLength ?? 0) > this.maxSize)
				throw this.ContentTooLarge();
		}

		private HttpException ContentTooLarge()
		{
			string Max = this.maxSize > 0 && (this.maxSize & 0xfffff) == 0 ? (this.maxSize >> 20).ToString() + " MB" : this.maxSize.ToString() + " bytes";

			return new HttpException(413, "Content Too Large", "The content is too large. At most " + Max + " can be sent" +
				(this.knownClient ? "." : " without logging in."));
		}

		/// <summary>
		/// Removes the content. If content is being written, it is removed afterwards.
		/// </summary>
		/// <param name="disposing">If called from <see cref="IDisposable.Dispose"/>.</param>
		protected override void Dispose(bool disposing)
		{
			lock (this.synchObj)
			{
				this.disposed = true;

				if (this.writing)
					return;
			}

			this.RemoveContent();
		}

		private void RemoveContent()
		{
			try
			{
				base.Dispose(true);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
			finally
			{
				this.StopCounting();
			}
		}
	}
}
