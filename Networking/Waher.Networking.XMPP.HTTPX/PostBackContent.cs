using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Waher.Runtime.Temporary;

namespace Waher.Networking.XMPP.HTTPX
{
	/// <summary>
	/// Content of a response that is posted back to the client that sent the request. All of it is stored first, as the client also gets its
	/// digest. The amount of content stored at the same time is limited, in total and per client. If there is no room for more, writing has to
	/// wait. The clients then take turns, and the one whose turn it is can store all of its content, however large it is.
	/// </summary>
	public sealed class PostBackContent : IDisposable
	{
		private const long MaxBytesStored = 100 * 1024 * 1024;
		private const long MaxBytesStoredPerClient = 25 * 1024 * 1024;

		private static readonly Dictionary<string, ClientContent> clients = new Dictionary<string, ClientContent>(StringComparer.OrdinalIgnoreCase);
		private static readonly LinkedList<ClientContent> turns = new LinkedList<ClientContent>();		// The first one can always continue.
		private static TaskCompletionSource<bool> released = null;
		private static long nrBytesStored = 0;

		private readonly ClientContent client;
		private readonly Stopwatch silence = Stopwatch.StartNew();
		private TemporaryStream stream = new TemporaryStream();
		private long nrBytes = 0;
		private int nrCopies;
		private bool disposed = false;

		private class ClientContent
		{
			public readonly LinkedList<PostBackContent> Contents = new LinkedList<PostBackContent>();
			public string Client;
			public long NrBytes = 0;
		}

		/// <summary>
		/// Content of a response that is posted back to the client that sent the request. All of it is stored first, as the client also gets
		/// its digest. The amount of content stored at the same time is limited, in total and per client. If there is no room for more, writing
		/// has to wait. The clients then take turns, and the one whose turn it is can store all of its content, however large it is.
		/// </summary>
		/// <param name="Client">Client that sent the request, for instance its bare JID.</param>
		/// <param name="Encrypt">If the content will be encrypted, before it is posted. The encrypted copy also needs room.</param>
		public PostBackContent(string Client, bool Encrypt)
		{
			this.nrCopies = Encrypt ? 2 : 1;

			lock (clients)
			{
				if (!clients.TryGetValue(Client, out this.client))
				{
					this.client = new ClientContent()
					{
						Client = Client
					};

					clients[Client] = this.client;
					turns.AddLast(this.client);
				}

				this.client.Contents.AddLast(this);
			}
		}

		/// <summary>
		/// If others have to wait, how long nothing can be stored by the one whose turn it is, in milliseconds. Its content is then disposed, as
		/// its resource does not complete the response. The default value is ten minutes. (It takes less time to post the content.)
		/// </summary>
		public static int MaxSilenceMs { get; set; } = 600000;

		/// <summary>
		/// Stored content.
		/// </summary>
		public TemporaryStream Stream => this.stream;

		/// <summary>
		/// Stores content. If there is no room for it, the method waits until other content has been posted.
		/// </summary>
		/// <param name="Data">Data</param>
		/// <param name="Offset">Offset into array where writing is to start.</param>
		/// <param name="Count">Number of bytes to write.</param>
		/// <exception cref="IOException">If the content has been disposed.</exception>
		public async Task Write(byte[] Data, int Offset, int Count)
		{
			while (Count > 0)
			{
				Task Released = null;
				int NrBytes;

				lock (clients)
				{
					if (this.disposed)
						throw new IOException("Content has been disposed.");

					NrBytes = this.IsTurnLocked ? Count : (int)Math.Min(Count, this.NrBytesFreeLocked);

					if (NrBytes > 0)
					{
						this.AddLocked((long)NrBytes * this.nrCopies);
						this.silence.Restart();
					}
					else
					{
						if (released is null)
							released = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

						Released = released.Task;
					}
				}

				if (Released is null)
				{
					await this.stream.WriteAsync(Data, Offset, NrBytes);

					Offset += NrBytes;
					Count -= NrBytes;
				}
				else
					await WaitReleased(Released);
			}
		}

		private static async Task WaitReleased(Task Released)
		{
			using (CancellationTokenSource Cancel = new CancellationTokenSource())
			{
				await Task.WhenAny(Released, Task.Delay(MaxSilenceMs, Cancel.Token));
				Cancel.Cancel();
			}

			PostBackContent First;

			lock (clients)
			{
				First = turns.First?.Value.Contents.First.Value;

				if (First is null || First.silence.ElapsedMilliseconds < MaxSilenceMs)
					return;
			}

			First.Dispose();
		}

		/// <summary>
		/// Replaces the content with its encrypted form.
		/// </summary>
		/// <param name="Encrypted">Encrypted content. It is disposed together with this object.</param>
		public void SetEncrypted(TemporaryStream Encrypted)
		{
			TaskCompletionSource<bool> Released = null;
			TemporaryStream Old = null;

			lock (clients)
			{
				if (!this.disposed)
				{
					Old = this.stream;
					this.stream = Encrypted;

					if (this.nrCopies > 1)
					{
						this.nrCopies = 1;
						this.AddLocked(-this.nrBytes / 2);
						Released = GetReleasedLocked();
					}
				}
			}

			(Old ?? Encrypted).Dispose();
			Released?.TrySetResult(true);
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			TaskCompletionSource<bool> Released;

			lock (clients)
			{
				if (this.disposed)
					return;

				this.disposed = true;

				bool IsTurn = this.IsTurnLocked;

				this.AddLocked(-this.nrBytes);
				this.client.Contents.Remove(this);

				if (this.client.Contents.First is null)
				{
					clients.Remove(this.client.Client);
					turns.Remove(this.client);
				}
				else if (IsTurn)
				{
					turns.RemoveFirst();
					turns.AddLast(this.client);
				}

				if (IsTurn)
					turns.First?.Value.Contents.First.Value.silence.Restart();		// The next one may have waited for a long time.

				Released = GetReleasedLocked();
			}

			this.stream.Dispose();
			Released?.TrySetResult(true);
		}

		private bool IsTurnLocked => turns.First.Value == this.client && this.client.Contents.First.Value == this;

		private long NrBytesFreeLocked => Math.Max(0, Math.Min(MaxBytesStored - nrBytesStored, MaxBytesStoredPerClient - this.client.NrBytes) / this.nrCopies);

		/// <summary>
		/// What a client stores above its limit, when it is its turn, is not counted in the total. Others can then still store content.
		/// </summary>
		private void AddLocked(long NrBytes)
		{
			nrBytesStored -= Math.Min(this.client.NrBytes, MaxBytesStoredPerClient);

			this.nrBytes += NrBytes;
			this.client.NrBytes += NrBytes;

			nrBytesStored += Math.Min(this.client.NrBytes, MaxBytesStoredPerClient);
		}

		private static TaskCompletionSource<bool> GetReleasedLocked()
		{
			TaskCompletionSource<bool> Result = released;
			released = null;
			return Result;
		}
	}
}