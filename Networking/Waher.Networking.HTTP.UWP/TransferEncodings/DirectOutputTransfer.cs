using System;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.TransferEncodings
{
	/// <summary>
	/// A transfer encoding that outputs data without any encoding or termination.
	/// Data is output as it is being generated, or collected in a buffer first.
	/// </summary>
	public class DirectOutputTransfer : TransferEncoding
	{
		private readonly Encoding textEncoding;
		private readonly byte[] buffer;
		private int pos = 0;
		private bool txText;

		/// <summary>
		/// A transfer encoding that outputs data as it is being generated, without any
		/// encoding, buffering or termination.
		/// </summary>
		/// <param name="Output">Output.</param>
		/// <param name="ClientConnection">Client connection.</param>
		/// <param name="TxText">If text is transmitted (true), or binary data (false).</param>
		/// <param name="TextEncoding">Text encoding used (if any).</param>
		internal DirectOutputTransfer(IBinaryTransmission Output, HttpClientConnection ClientConnection,
			bool TxText, Encoding TextEncoding)
			: base(Output, ClientConnection)
		{
			this.textEncoding = TextEncoding;
			this.txText = TxText;
			this.buffer = null;
		}

		/// <summary>
		/// A transfer encoding that collects data in a buffer, and outputs it without any
		/// encoding or termination.
		/// </summary>
		/// <param name="Output">Output.</param>
		/// <param name="BufferSize">Size of buffer.</param>
		/// <param name="ClientConnection">Client connection.</param>
		/// <param name="TxText">If text is transmitted (true), or binary data (false).</param>
		/// <param name="TextEncoding">Text encoding used (if any).</param>
		internal DirectOutputTransfer(IBinaryTransmission Output, int BufferSize, HttpClientConnection ClientConnection,
			bool TxText, Encoding TextEncoding)
			: this(Output, ClientConnection, TxText, TextEncoding)
		{
			this.buffer = new byte[BufferSize];
		}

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
			if (this.buffer is null)
				return await this.Send(ConstantBuffer, Data, Offset, NrBytes);

			while (NrBytes > 0)
			{
				int c = Math.Min(NrBytes, this.buffer.Length - this.pos);

				Buffer.BlockCopy(Data, Offset, this.buffer, this.pos, c);
				this.pos += c;
				Offset += c;
				NrBytes -= c;

				if (this.pos == this.buffer.Length && !await this.SendBuffer())
					return false;
			}

			return true;
		}

		private Task<bool> SendBuffer()
		{
			int c = this.pos;

			this.pos = 0;

			return c == 0 ? Task.FromResult(true) : this.Send(false, this.buffer, 0, c);
		}

		private Task<bool> Send(bool ConstantBuffer, byte[] Data, int Offset, int NrBytes)
		{
			if (this.output is null)
				return Task.FromResult(false);

			if (!(this.clientConnection is null))
			{
				if (this.clientConnection.HasSniffers)
				{
					if (this.txText && NrBytes <= ContentLengthEncoding.MaxTextLength)
						this.clientConnection.TransmitText(this.textEncoding.GetString(Data, Offset, NrBytes));
					else
					{
						this.clientConnection.TransmitBinary(NrBytes);

						if (!(this.buffer is null))
							this.txText = false;    // Without a buffer, each piece is an event of its own.
					}
				}

				this.clientConnection.Server.DataTransmitted(NrBytes);
			}

			return this.output.SendAsync(ConstantBuffer, Data, Offset, NrBytes);
		}

		/// <summary>
		/// Is called when the content has all been sent to the encoder. The method sends any cached data to the client.
		/// </summary>
		public override Task<bool> ContentSentAsync()
		{
			return this.SendBuffer();
		}

		/// <summary>
		/// Sends any cached data to the client.
		/// </summary>
		/// <param name="EndOfData">If no more data is expected.</param>
		public override async Task<bool> FlushAsync(bool EndOfData)
		{
			return await this.SendBuffer() && !(this.output is null) && await this.output.FlushAsync();
		}

		/// <summary>
		/// Is called when the header is complete, and before content is being transferred.
		/// </summary>
		/// <param name="Response">HTTP Response object.</param>
		/// <param name="ExpectContent">If content is expected.</param>
		public override async Task BeforeContentAsync(HttpResponse Response, bool ExpectContent)
		{
			if (Response.IsHttp1)
			{
				byte[] HeaderBin = Response.GenerateHttp11ResponseHeader(ExpectContent);

				await this.output.SendAsync(true, HeaderBin);

				this.clientConnection.Server.DataTransmitted(HeaderBin.Length);
			}
			else
			{
				byte[] HeaderBin = await Response.GenerateHttp2ResponseHeader(ExpectContent);
				if (!(HeaderBin is null))
					this.clientConnection.Server.DataTransmitted(HeaderBin.Length);
			}
		}
	}
}
