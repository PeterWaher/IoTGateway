using System;
using System.Text;
using System.Threading.Tasks;
using Waher.Networking.HTTP.HTTP2;

namespace Waher.Networking.HTTP.TransferEncodings
{
	/// <summary>
	/// Implements HTTP/2 transfer, in accordance with RFC 7540.
	/// </summary>
	public class Http2TransferEncoding : TransferEncoding
	{
		private readonly byte[] buffer;
		private readonly int bufferSize;
		private readonly Http2Stream stream;
		private readonly bool leaveStreamOpen;
		private readonly bool onlyHeader;
		private Encoding dataEncoding = null;
		private long? contentLength;
		private long contentTransmitted = 0;
		private int pos = 0;
		private bool ended = false;

		/// <summary>
		/// Implements HTTP/2 transfer, in accordance with RFC 7540.
		/// </summary>
		/// <param name="Stream">HTTP/2 stream.</param>
		/// <param name="ContentLength">Content-Length, if known.</param>
		/// <param name="LeaveStreamOpen">If stream should be left open after transmission.</param>
		public Http2TransferEncoding(Http2Stream Stream, long? ContentLength,
			bool LeaveStreamOpen)
			: base(null, Stream.Connection)
		{
			this.stream = Stream;
			this.onlyHeader = Stream.Headers?.Method == "HEAD";
			this.contentLength = ContentLength;

			this.bufferSize = Stream.Connection.LocalSettings.MaxFrameSize;
			if (ContentLength.HasValue && ContentLength.Value < this.bufferSize)
				this.bufferSize = (int)ContentLength.Value;

			this.buffer = new byte[this.bufferSize];
			this.leaveStreamOpen = LeaveStreamOpen;
		}

		/// <summary>
		/// If transmitted data is text.
		/// </summary>
		public Encoding DataEncoding
		{
			get => this.dataEncoding;
			internal set => this.dataEncoding = value;
		}

		/// <summary>
		/// Content-Length, if known.
		/// </summary>
		public long? ContentLength
		{
			get => this.contentLength;
			internal set => this.contentLength = value;
		}

		/// <summary>
		/// If stream should be left open after transmission.
		/// </summary>
		public bool LeaveStreamOpen => this.leaveStreamOpen;

		/// <summary>
		/// Is called when new binary data has been received that needs to be decoded.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Data buffer.</param>
		/// <param name="Offset">Offset where binary data begins.</param>
		/// <param name="NrRead">Number of bytes read.</param>
		/// <returns>
		/// Bits 0-31: Number of bytes accepted by the transfer encoding. If less than <paramref name="NrRead"/>, the rest is part of a separate message.
		/// Bit 32: If decoding has completed.
		/// Bit 33: If transmission to underlying stream failed.
		/// </returns>
		public override Task<ulong> DecodeAsync(bool ConstantBuffer, byte[] Data, int Offset, int NrRead)
		{
			return Task.FromResult(0UL);
		}

		/// <summary>
		/// Is called when new binary data is to be sent and needs to be encoded.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Data">Data buffer.</param>
		/// <param name="Offset">Offset where binary data begins.</param>
		/// <param name="NrBytes">Number of bytes to encode.</param>
		/// <param name="LastData">If no more data is expected.</param>
		public override async Task<bool> EncodeAsync(bool ConstantBuffer, byte[] Data, int Offset, int NrBytes, bool LastData)
		{
			if (this.ended || this.onlyHeader)
				return true;

			if (NrBytes > 1000)
				this.dataEncoding = null;

			bool TooMany = this.contentLength.HasValue && NrBytes > this.contentLength.Value - this.contentTransmitted;

			if (TooMany)
				NrBytes = (int)(this.contentLength.Value - this.contentTransmitted);

			this.contentTransmitted += NrBytes;
			this.ended = (this.contentLength.HasValue && this.contentTransmitted >= this.contentLength.Value) || LastData;

			int NrToWrite;
			int NrWritten;
			bool Last;

			if (TooMany && NrBytes == 0)		// No content was announced.
				await this.stream.TryWriteData(true, Array.Empty<byte>(), 0, 0, true, null);

			while (NrBytes > 0)
			{
				NrToWrite = Math.Min(NrBytes, this.bufferSize - this.pos);
				Last = this.ended && NrBytes == NrToWrite;

				if (NrToWrite == this.bufferSize ||     // Means this.pos == 0
					(Last && this.pos == 0))
				{
					NrWritten = await this.stream.TryWriteData(ConstantBuffer, Data, Offset, NrToWrite, Last, this.dataEncoding);
					if (NrWritten < 0)
						return false;
				}
				else
				{
					Buffer.BlockCopy(Data, Offset, this.buffer, this.pos, NrToWrite);
					this.pos += NrToWrite;

					if (this.pos == this.bufferSize || Last)
					{
						NrWritten = await this.stream.TryWriteData(false, this.buffer, 0, this.pos, Last, this.dataEncoding);
						if (NrWritten < 0)
							return false;

						if (NrWritten < this.pos)
						{
							int RestBytes = this.pos - NrWritten;

							Buffer.BlockCopy(this.buffer, NrWritten, this.buffer, 0, RestBytes);
							this.pos = RestBytes;
						}
						else
							this.pos = 0;
					}

					NrWritten = NrToWrite;
				}

				Offset += NrWritten;
				NrBytes -= NrWritten;
			}

			if (TooMany)
				throw new Exception("More bytes written than specified in Content-Length.");

			return true;
		}

		/// <summary>
		/// Sends any remaining data to the client.
		/// </summary>
		/// <param name="EndOfData">If no more data is expected.</param>
		public override async Task<bool> FlushAsync(bool EndOfData)
		{
			if (this.onlyHeader)
				return true;

			if (EndOfData)
				this.ended = true;

			if (this.pos > 0)
			{
				int i = 0;
				int j;

				while (i < this.pos)
				{
					j = await this.stream.TryWriteData(false, this.buffer, i, this.pos - i, this.ended, this.dataEncoding);
					if (j < 0)
						return false;

					i += j;
				}

				this.pos = 0;
			}
			else if (EndOfData && this.stream.State != StreamState.Closed)
			{
				this.clientConnection.LastFrame(this.stream);

				if (!await this.clientConnection.SendHttp2Frame(FrameType.Data, 1, false, this.stream.StreamId, this.stream, Array.Empty<byte>()))
					return false;
			}

			return true;
		}

		/// <summary>
		/// Is called when the content has all been sent to the encoder. The method sends any cached data to the client.
		/// </summary>
		public override async Task<bool> ContentSentAsync()
		{
			if (!this.ended)
			{
				if (!this.leaveStreamOpen)
					this.ended = true;
			}

			return await this.FlushAsync(true);
		}
	}
}
