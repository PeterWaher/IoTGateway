using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Events;
using Waher.Networking.XMPP.P2P;
using Waher.Networking.XMPP.P2P.SOCKS5;
using Waher.Security.EllipticCurves.E2EE;

namespace Waher.Networking.XMPP.RDP
{
	/// <summary>
	/// Receives the screen of a remote computer, and decrypts it. What is received is processed in the order it is received, once the
	/// session has started.
	///
	/// Over a peer-to-peer connection, or a SOCKS5 proxy, the screen is received as a stream of encrypted blocks. The contents of the
	/// blocks is a sequence of commands. Each command consists of its number (1 byte), the length of its data (3 bytes), two coordinates
	/// (2 bytes each) and its data. The least significant byte is sent first. Commands can span blocks.
	/// </summary>
	internal class ScreenReceiver
	{
		private const int MaxWaiting = 4096;            // Uses 128 MB, if blocks of 32 kB are waiting.
		private const int StoppedMessageTimeout = 5000;
		private const int CommandHeaderLength = 8;
		private const byte TileCommand = 0;
		private const byte ScanCompleteCommand = 1;

		private readonly RemoteDesktopSession session;
		private readonly EndpointSecurity security;
		private readonly Queue<Func<Task>> waiting = new Queue<Func<Task>>();
		private readonly TaskCompletionSource<bool> started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		private readonly TaskCompletionSource<bool> closed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		private readonly byte[] commandHeader = new byte[CommandHeaderLength];
		private bool processing = false;
		private bool isClosed = false;
		private bool encrypted = false;
		private int nrBlocks = 0;
		private int commandHeaderPos = 0;
		private byte[] commandData = null;
		private int commandDataPos = 0;
		private Socks5Client stream = null;
		private int streamAccepted = 0;
		private string streamFrom = null;
		private string streamTo = null;
		private byte[] streamBlock = null;
		private int streamBlockPos = 0;
		private int streamBlockLength = 0;
		private int nrLengthBytes = 0;

		/// <summary>
		/// Receives the screen of a remote computer, and decrypts it.
		/// </summary>
		/// <param name="Session">Remote Desktop Session</param>
		public ScreenReceiver(RemoteDesktopSession Session)
		{
			this.session = Session;

			// Each session has its own key. The public keys are exchanged in messages encrypted using the endpoints of the client, and of the
			// remote computer. The keys of the session do not change if these endpoints do, while the screen is being received.

			this.security = new EndpointSecurity(null, 128, new Curve25519Endpoint());
		}

		/// <summary>
		/// Appends the public key of the session, which the remote computer uses to encrypt the blocks it sends.
		/// </summary>
		/// <param name="Xml">XML output</param>
		public void AppendKeys(StringBuilder Xml)
		{
			this.security.AppendE2eInfo(Xml);
		}

		/// <summary>
		/// Starts processing what has been received, and what will be received.
		/// </summary>
		/// <param name="Keys">Public key of the remote computer for this session, or null if it does not encrypt what it sends over
		/// SOCKS5.</param>
		public void Start(XmlElement Keys)
		{
			if (this.started.Task.IsCompleted)
				return;

			if (!(Keys is null))
			{
				this.encrypted = true;  // Also if the key cannot be used. No block is accepted in that case.
				this.security.AddPeerPkiInfo(this.session.RemoteJid, Keys);
			}

			this.started.TrySetResult(true);
		}

		/// <summary>
		/// Stops processing what is received.
		/// </summary>
		public void Close()
		{
			bool Processing;

			lock (this.waiting)
			{
				if (this.isClosed)
					return;

				this.isClosed = true;
				this.waiting.Clear();
				Processing = this.processing;
			}

			this.started.TrySetResult(false);
			this.closed.TrySetResult(true);

			if (!Processing)
				this.security.Dispose();
		}

		/// <summary>
		/// Closes the SOCKS5 stream of the session, if there is one.
		/// </summary>
		public async Task CloseStream()
		{
			Socks5Client Stream = this.stream;
			this.stream = null;

			if (!(Stream is null))
			{
				try
				{
					await Stream.DisposeAsync();
				}
				catch (Exception ex)
				{
					Log.Exception(ex, this.session.SessionId, this.session.RemoteJid);
				}
			}
		}

		/// <summary>
		/// Processes something that has been received, when everything received before it has been processed.
		/// </summary>
		/// <param name="Received">Method that processes what has been received. The session ends if it throws an exception.</param>
		public async Task Process(Func<Task> Received)
		{
			bool TooSlow;
			bool Closed;

			lock (this.waiting)
			{
				if (this.isClosed)
					return;

				this.waiting.Enqueue(Received);
				TooSlow = this.waiting.Count > MaxWaiting;

				if (this.processing && !TooSlow)
					return;

				this.processing = true;
			}

			if (TooSlow)
			{
				await this.session.Client.EndSession(this.session, "The screen is received faster than it can be processed.");
				return;
			}

			await this.started.Task;

			while (true)
			{
				lock (this.waiting)
				{
					Closed = this.isClosed;

					if (Closed || !this.waiting.TryDequeue(out Received))
					{
						this.processing = false;
						break;
					}
				}

				try
				{
					await Received();
				}
				catch (Exception ex)
				{
					if (!(ex is InvalidDataException))
						Log.Exception(ex, this.session.SessionId, this.session.RemoteJid);

					await this.CloseStream();
					await this.session.Client.EndSession(this.session, ex.Message);
				}
			}

			if (Closed)
				this.security.Dispose();
		}

		/// <summary>
		/// Accepts a SOCKS5 stream offered by the remote computer.
		/// </summary>
		/// <param name="e">Event arguments of the offered stream.</param>
		public void AcceptStream(ValidateStreamEventArgs e)
		{
			if (this.isClosed || Interlocked.Exchange(ref this.streamAccepted, 1) != 0)
				return;     // There is only one stream per session.

			this.streamFrom = e.From;
			this.streamTo = e.Client.FullJID;

			e.AcceptStream(this.StreamDataReceived, this.StreamClosed, null);
		}

		/// <summary>
		/// Data received over SOCKS5. Each block starts with its length (2 bytes, most significant byte first). An empty block marks the end
		/// of the stream. The stream is not read while a block is being processed.
		/// </summary>
		private async Task StreamDataReceived(object Sender, DataReceivedEventArgs e)
		{
			byte[] Data = e.Buffer;
			int i = e.Offset;
			int End = i + e.Count;

			this.stream = e.Stream;

			while (i < End && !this.isClosed)
			{
				if (this.streamBlock is null)
				{
					this.streamBlockLength = (this.streamBlockLength << 8) | Data[i++];

					if (++this.nrLengthBytes == 2)
					{
						if (this.streamBlockLength > 0)
							this.streamBlock = new byte[this.streamBlockLength];

						this.streamBlockLength = 0;
						this.streamBlockPos = 0;
						this.nrLengthBytes = 0;
					}
				}
				else
				{
					int c = Math.Min(this.streamBlock.Length - this.streamBlockPos, End - i);

					Buffer.BlockCopy(Data, i, this.streamBlock, this.streamBlockPos, c);
					this.streamBlockPos += c;
					i += c;

					if (this.streamBlockPos == this.streamBlock.Length)
					{
						byte[] Block = this.streamBlock;
						this.streamBlock = null;

						await this.BlockReceived(Block, this.streamFrom, this.streamTo, RemoteDesktopTransport.Socks5);
					}
				}
			}
		}

		private Task StreamClosed(object Sender, StreamEventArgs e)
		{
			if (this.stream is null)
				return Task.CompletedTask;  // Closed by the client, or never used. The screen is then sent over XMPP instead.
			else
				return this.ConnectionClosed("The SOCKS5 stream from the remote computer has been closed.");
		}

		/// <summary>
		/// The connection over which the screen is received has been closed. This ends the session.
		/// </summary>
		/// <param name="Message">Message to log, if the remote computer does not report that it has ended the session.</param>
		public async Task ConnectionClosed(string Message)
		{
			// The remote computer closes its connection when it ends the session. Its message about this can arrive later than that.

			await Task.WhenAny(this.closed.Task, Task.Delay(StoppedMessageTimeout));
			await this.session.Client.EndSession(this.session, Message);
		}

		/// <summary>
		/// An encrypted block has been received.
		/// </summary>
		/// <param name="Block">Encrypted block</param>
		/// <param name="From">JID of the remote computer, as it is used when encrypting the block.</param>
		/// <param name="To">JID of the client, as it is used when encrypting the block.</param>
		/// <param name="Transport">How the block was received.</param>
		public Task BlockReceived(byte[] Block, string From, string To, RemoteDesktopTransport Transport)
		{
			return this.Process(() => this.ProcessBlock(Block, From, To, Transport));
		}

		private async Task ProcessBlock(byte[] Block, string From, string To, RemoteDesktopTransport Transport)
		{
			this.session.ReceivingScreen(Transport);

			int BlockNr = this.nrBlocks++;

			if (this.encrypted)
				Block = await this.Decrypt(BlockNr, Block, From, To);
			else if (Transport != RemoteDesktopTransport.Socks5)
				throw new InvalidDataException("The screen received is not encrypted.");
			else if (BlockNr == 0)
			{
				Log.Warning("The remote computer does not encrypt its screen when sending it over SOCKS5. It needs to be updated.",
					this.session.SessionId, this.session.RemoteJid);
			}

			int i = 0;
			int c = Block.Length;

			while (i < c)
			{
				if (this.commandData is null)
				{
					this.commandHeader[this.commandHeaderPos++] = Block[i++];

					if (this.commandHeaderPos < CommandHeaderLength)
						continue;

					this.commandHeaderPos = 0;
					this.commandData = new byte[this.commandHeader[1] | (this.commandHeader[2] << 8) | (this.commandHeader[3] << 16)];
					this.commandDataPos = 0;
				}

				int Len = Math.Min(this.commandData.Length - this.commandDataPos, c - i);

				Buffer.BlockCopy(Block, i, this.commandData, this.commandDataPos, Len);
				this.commandDataPos += Len;
				i += Len;

				if (this.commandDataPos == this.commandData.Length)
				{
					byte[] CommandData = this.commandData;
					this.commandData = null;

					await this.ProcessCommand(CommandData);
				}
			}
		}

		private async Task<byte[]> Decrypt(int BlockNr, byte[] Block, string From, string To)
		{
			byte[] Decrypted = null;

			try
			{
				// A block can only be decrypted using its number. Blocks that are missing or repeated are therefore noticed.

				Decrypted = await this.security.Decrypt(null, BlockNr.ToString(), this.session.SessionId, From, To, Block, null);
			}
			catch (Exception ex)
			{
				Log.Exception(ex, this.session.SessionId, this.session.RemoteJid);
			}

			return Decrypted ?? throw new InvalidDataException("The screen received could not be decrypted. Block: " + BlockNr.ToString());
		}

		private Task ProcessCommand(byte[] Data)
		{
			switch (this.commandHeader[0])
			{
				case TileCommand:
					this.session.UpdateTile(this.commandHeader[4] | (this.commandHeader[5] << 8), this.commandHeader[6] | (this.commandHeader[7] << 8), Data);
					break;

				case ScanCompleteCommand:
					return this.session.ScanCompleted();
			}

			return Task.CompletedTask;
		}
	}
}
