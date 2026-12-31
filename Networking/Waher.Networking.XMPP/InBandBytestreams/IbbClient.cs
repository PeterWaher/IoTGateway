using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.StanzaErrors;
using Waher.Runtime.Cache;
using Waher.Security;

namespace Waher.Networking.XMPP.InBandBytestreams
{
	/// <summary>
	/// Class sending and receiving binary streams over XMPP using XEP-0047: In-band Bytestreams:
	/// https://xmpp.org/extensions/xep-0047.html
	/// </summary>
	public class IbbClient : XmppExtension
	{
		/// <summary>
		/// http://jabber.org/protocol/ibb
		/// </summary>
		public const string Namespace = "http://jabber.org/protocol/ibb";

		private const int MaxRefusedMs = 3000;

		private Cache<string, IncomingStream> cache = null;
		private Dictionary<string, OutgoingStream> output = new Dictionary<string, OutgoingStream>();
		private readonly object synchObject = new object();
		private TaskCompletionSource<bool> streamExpected = NewSignal();
		private readonly int maxBlockSize;

		/// <summary>
		/// Class sending and receiving binary streams over XMPP using XEP-0047: In-band Bytestreams:
		/// https://xmpp.org/extensions/xep-0047.html
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="MaxBlockSize">Maximum block size in transfer.</param>
		public IbbClient(XmppClient Client, int MaxBlockSize)
			: base(Client)
		{
			this.maxBlockSize = MaxBlockSize;

			this.client.RegisterIqSetHandler("open", Namespace, this.OpenHandler, true);
			this.client.RegisterIqSetHandler("close", Namespace, this.CloseHandler, false);
			this.client.RegisterIqSetHandler("data", Namespace, this.DataHandler, false);
			this.client.RegisterMessageHandler("data", Namespace, this.DataHandler, false);
		}

		/// <inheritdoc/>
		public override void Dispose()
		{
			this.client.UnregisterIqSetHandler("open", Namespace, this.OpenHandler, true);
			this.client.UnregisterIqSetHandler("close", Namespace, this.CloseHandler, false);
			this.client.UnregisterIqSetHandler("data", Namespace, this.DataHandler, false);
			this.client.UnregisterMessageHandler("data", Namespace, this.DataHandler, false);

			if (!(this.cache is null))
			{
				this.cache.Dispose();
				this.cache = null;
			}

			OutgoingStream[] ToDispose = null;

			lock (this.synchObject)
			{
				if (!(this.output is null))
				{
					ToDispose = new OutgoingStream[this.output.Count];
					this.output.Values.CopyTo(ToDispose, 0);
					this.output = null;
				}
			}

			if (!(ToDispose is null))
			{
				foreach (OutgoingStream Output in ToDispose)
					Output.Dispose();
			}

			base.Dispose();
		}

		/// <summary>
		/// Implemented extensions.
		/// </summary>
		public override string[] Extensions => new string[] { "XEP-0047" };

		/// <summary>
		/// Opens a new binary stream.
		/// </summary>
		/// <param name="To">Recipient of stream.</param>
		/// <param name="BlockSize">Block size.</param>
		/// <param name="E2E">End-to-end encryption interface, if such is to be used.</param>
		/// <returns>Outgoing stream.</returns>
		public Task<OutgoingStream> OpenStream(string To, int BlockSize, IEndToEndEncryption E2E)
		{
			return this.OpenStream(To, BlockSize, null, E2E);
		}

		/// <summary>
		/// Opens a new binary stream.
		/// </summary>
		/// <param name="To">Recipient of stream.</param>
		/// <param name="BlockSize">Block size.</param>
		/// <param name="StreamId">Desired stream ID. If null or empty, one will be created. If provided, the stream is assumed to have been
		/// announced to the recipient, for instance in the response to a request.</param>
		/// <param name="E2E">End-to-end encryption interface, if such is to be used.</param>
		/// <returns>Outgoing stream.</returns>
		public async Task<OutgoingStream> OpenStream(string To, int BlockSize, string StreamId, IEndToEndEncryption E2E)
		{
			Stopwatch Announced = null;

			if (string.IsNullOrEmpty(StreamId))
				StreamId = Hashes.BinaryToString(XmppClient.GetRandomBytes(16));
			else
				Announced = Stopwatch.StartNew();

			OutgoingStream Result = new OutgoingStream(this.client, To, StreamId, BlockSize, E2E);

			Result.OnDisposed += (Sender, e) =>
			{
				lock (this.synchObject)
				{
					this.output?.Remove(StreamId);
				}
			};

			lock (this.synchObject)
			{
				if (this.output is null)
					throw new ObjectDisposedException(nameof(IbbClient));

				this.output[StreamId] = Result;
			}

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<open xmlns='");
			Xml.Append(Namespace);
			Xml.Append("' block-size='");
			Xml.Append(BlockSize.ToString());
			Xml.Append("' sid='");
			Xml.Append(XML.Encode(StreamId));
			Xml.Append("' stanza='iq'/>");

			try
			{
				await this.RequestOpen(Result, Xml.ToString(), Announced, 10);
			}
			catch (Exception)
			{
				Result.Dispose();
				throw;
			}

			return Result;
		}

		/// <summary>
		/// Asks the recipient to open a stream. If it has been announced, the question can arrive before the recipient has processed the
		/// announcement. Older recipients then refuse the stream at once. They are asked again, for a while.
		/// </summary>
		/// <param name="Stream">Stream</param>
		/// <param name="Xml">Request</param>
		/// <param name="Announced">Time since the stream was announced, or null, if it has not been announced.</param>
		/// <param name="DelayMs">Time to wait, before asking again.</param>
		private Task RequestOpen(OutgoingStream Stream, string Xml, Stopwatch Announced, int DelayMs)
		{
			return this.client.SendIqSet(Stream.To, Xml, async (Sender, e) =>
			{
				if (e.Ok)
				{
					await Stream.Opened(e);
					return;
				}

				if (e.StanzaError is NotAcceptableException && !(Announced is null) && Announced.ElapsedMilliseconds < MaxRefusedMs)
				{
					await Task.Delay(DelayMs);

					if (!Stream.Aborted)
					{
						try
						{
							await this.RequestOpen(Stream, Xml, Announced, 2 * DelayMs);
							return;
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
						}
					}
				}

				await Stream.Abort();
			}, null);
		}

		private async Task OpenHandler(object Sender, IqEventArgs e)
		{
			int BlockSize = XML.Attribute(e.Query, "block-size", 0);
			string StreamId = XML.Attribute(e.Query, "sid");
			string Stanza = XML.Attribute(e.Query, "stanza", "iq");

			if (Stanza != "message" && Stanza != "iq")
				throw new BadRequestException("Invalid stanza type.", e.IQ);

			if (BlockSize <= 0)
				throw new BadRequestException("Invalid block size.", e.IQ);

			if (BlockSize > this.maxBlockSize)
			{
				throw new ResourceConstraintException("Requested block size too large. Maximum acceptable is " +
					  this.maxBlockSize.ToString(), e.IQ);
			}

			ValidateStreamEventArgs e2 = new ValidateStreamEventArgs(this.client, e, StreamId, BlockSize);
			
			await this.OnOpen.Raise(this, e2, false);

			if (e2.DataCallback is null || e2.CloseCallback is null)
			{
				Task _ = Task.Run(() => this.AwaitStreamExpected(e, e2));	// Must not delay other stanzas.
			}
			else
				await this.AcceptStream(e, e2);
		}

		/// <summary>
		/// Can be called when a stream has been announced, for instance in the response to a request. The request to open the stream can be
		/// processed before that. It is then checked again at once, and not after a delay.
		/// </summary>
		public void StreamExpected()
		{
			Interlocked.Exchange(ref this.streamExpected, NewSignal()).TrySetResult(true);
		}

		private static TaskCompletionSource<bool> NewSignal()
		{
			return new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		}

		/// <summary>
		/// Streams can be announced in responses to requests. Such responses are processed in parallel with incoming requests. A request to
		/// open a stream can therefore be processed before the response that announces it. If a stream is not expected, the question is
		/// repeated for a while, before the stream is refused.
		/// </summary>
		private async Task AwaitStreamExpected(IqEventArgs e, ValidateStreamEventArgs e2)
		{
			try
			{
				Task Expected = this.streamExpected.Task;
				int Delay = 10;
				int TotalDelay = 0;

				await this.OnOpen.Raise(this, e2, false);

				if (e2.DataCallback is null || e2.CloseCallback is null)
				{
					await Task.WhenAny(Expected, Task.Delay(Delay));		// The response is normally processed at this moment.
					await this.OnOpen.Raise(this, e2, false);
				}

				while (e2.DataCallback is null || e2.CloseCallback is null)
				{
					if (TotalDelay >= 5000)
						throw new NotAcceptableException("Stream not expected.", e.IQ);

					await Task.Delay(Delay);
					TotalDelay += Delay;
					Delay <<= 1;

					await this.OnOpen.Raise(this, e2, false);
				}

				await this.AcceptStream(e, e2);
			}
			catch (Exception ex)
			{
				await e.IqError(ex);
			}
		}

		private async Task AcceptStream(IqEventArgs e, ValidateStreamEventArgs e2)
		{
			this.AssertCacheCreated();

			string Key = e.From + " " + e2.StreamId;

			if (this.cache.ContainsKey(Key))
				throw new NotAcceptableException("Stream already open.", e.IQ);

			IncomingStream Input = new IncomingStream(e2.DataCallback, e2.CloseCallback, e2.State, e2.BlockSize);

			this.cache[Key] = Input;

			await e.IqResult(string.Empty);
		}

		private async Task CloseHandler(object Sender, IqEventArgs e)
		{
			string StreamId = XML.Attribute(e.Query, "sid");
			string Key = e.From + " " + StreamId;
			IncomingStream Input = this.RemoveInput(Key);

			if (Input is null)
			{
				OutgoingStream Output = null;

				lock (this.synchObject)
				{
					if (!(this.output?.TryGetValue(StreamId, out Output) ?? false))
						throw new ItemNotFoundException("Stream not recognized.", e.Query);
				}

				await Output.Abort();
				await e.IqResult(string.Empty);
			}
			else
			{
				await Input.Enqueue(async () =>
				{
					await Input.Closed(CloseReason.Done);
					await e.IqResult(string.Empty);
				});
			}
		}

		/// <summary>
		/// Removes an incoming stream. The caller must close it.
		/// </summary>
		/// <param name="Key">Key of stream.</param>
		/// <returns>Stream, or null if not found.</returns>
		private IncomingStream RemoveInput(string Key)
		{
			lock (this.synchObject)
			{
				if (!(this.cache is null) && this.cache.TryGetValue(Key, out IncomingStream Input) && this.cache.Remove(Key))
					return Input;
				else
					return null;
			}
		}

		private void AssertCacheCreated()
		{
			lock (this.synchObject)
			{
				if (this.cache is null)
				{
					this.cache = new Cache<string, IncomingStream>(1000, TimeSpan.MaxValue, TimeSpan.FromMinutes(1), true);
					this.cache.Removed += this.Cache_Removed;
				}
			}
		}

		private Task Cache_Removed(object Sender, CacheItemEventArgs<string, IncomingStream> e)
		{
			lock (this.synchObject)
			{
				if (!(this.cache is null) && this.cache.Count == 0)
				{
					this.cache.Dispose();
					this.cache = null;
				}
			}

			switch (e.Reason)
			{
				case RemovedReason.Manual:
					// Handled somewhere else.
					break;

				case RemovedReason.NotUsed:
				case RemovedReason.Old:
					e.Value.Closed(CloseReason.Timeout);
					break;

				case RemovedReason.Replaced:
				case RemovedReason.Space:
					e.Value.Closed(CloseReason.Aborted);
					break;
			}

			return Task.CompletedTask;
		}

		/// <summary>
		/// Event raised when a remote entity tries to open an in-band bytestream for transmission of data to the client.
		/// A stream has to be accepted before data can be successfully received.
		/// </summary>
		public event EventHandlerAsync<ValidateStreamEventArgs> OnOpen = null;

		private Task DataHandler(object Sender, IqEventArgs e)
		{
			if (!this.TryGetInput(e.Query, e.From, out IncomingStream Input))
				throw new ItemNotFoundException("Stream not recognized.", e.Query);

			return Input.Enqueue(async () =>
			{
				if (await this.HandleIncomingData(Input, e.Query, e.From))
					await e.IqResult(string.Empty);
				else
					await e.IqError(new ItemNotFoundException("Stream not recognized.", e.Query));
			});
		}

		private Task DataHandler(object Sender, MessageEventArgs e)
		{
			if (!this.TryGetInput(e.Content, e.From, out IncomingStream Input))
				return Task.CompletedTask;

			return Input.Enqueue(() => this.HandleIncomingData(Input, e.Content, e.From));
		}

		private bool TryGetInput(XmlElement Data, string From, out IncomingStream Input)
		{
			lock (this.synchObject)
			{
				if (!(Data is null) && !(this.cache is null))
					return this.cache.TryGetValue(From + " " + XML.Attribute(Data, "sid"), out Input);
			}

			Input = null;
			return false;
		}

		private async Task<bool> HandleIncomingData(IncomingStream Input, XmlElement Data, string From)
		{
			int Seq = XML.Attribute(Data, "seq", 0);
			string StreamId = XML.Attribute(Data, "sid");
			byte[] Bin;

			try
			{
				Bin = Convert.FromBase64String(Data.InnerText);
				if (Bin.Length > Input.BlockSize)
					throw new Exception("Invalid block size");
			}
			catch (Exception)
			{
				Bin = null;
			}

			if (Bin is null || !await Input.DataReceived(true, Bin, Seq))
			{
				// The data is invalid, or blocks are missing. What follows cannot be used.

				if (this.RemoveInput(From + " " + StreamId) is null)
					return false;		// Has already been closed.

				await Input.Closed(CloseReason.Aborted);

				StringBuilder Xml = new StringBuilder();

				Xml.Append("<close xmlns='");
				Xml.Append(Namespace);
				Xml.Append("' sid='");
				Xml.Append(XML.Encode(StreamId));
				Xml.Append("'/>");

				await this.client.SendIqSet(From, Xml.ToString(), null, null);

				return false;
			}

			return true;
		}

	}
}
