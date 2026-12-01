using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.TransferEncodings
{
	/// <summary>
	/// A transfer encoding that outputs data as it is being generated, without any
	/// encoding, buffering or termination.
	/// </summary>
	public class IdempotentBackupEncoding : TransferEncoding
	{
		private readonly HttpServer.IdempotencyRecord record;
		private readonly TransferEncoding encoding;
		private FileStream file;
		private Aes aes;
		private ICryptoTransform cipher;
		private CryptoStream backup;
		private bool isEncoded;

		internal IdempotentBackupEncoding(HttpServer.IdempotencyRecord Record,
			TransferEncoding Encoding, HttpClientConnection ClientConnection,
			FileStream File, Aes Aes, ICryptoTransform Cipher, CryptoStream Backup)
			: base(null, ClientConnection)
		{
			this.record = Record;
			this.encoding = Encoding;
			this.file = File;
			this.aes = Aes;
			this.cipher = Cipher;
			this.backup = Backup;
			this.isEncoded = true;
		}

		internal IdempotentBackupEncoding(HttpServer.IdempotencyRecord Record,
			IBinaryTransmission Output, HttpClientConnection ClientConnection,
			FileStream File, Aes Aes, ICryptoTransform Cipher, CryptoStream Backup)
			: base(Output, ClientConnection)
		{
			this.record = Record;
			this.encoding = null;
			this.file = File;
			this.aes = Aes;
			this.cipher = Cipher;
			this.backup = Backup;
			this.isEncoded = false;
		}

		/// <inheritdoc/>
		public override void Dispose()
		{
			this.Close();
			base.Dispose();
		}

		private void Close()
		{
			this.backup?.Flush();
			this.backup?.Dispose();
			this.backup = null;

			this.cipher?.Dispose();
			this.cipher = null;

			this.aes?.Dispose();
			this.aes = null;

			this.file?.Flush();
			this.file?.Dispose();
			this.file = null;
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
		public override Task<ulong> DecodeAsync(bool ConstantBuffer, byte[] Data,
			int Offset, int NrRead)
		{
			if (this.isEncoded)
				return this.encoding.DecodeAsync(ConstantBuffer, Data, Offset, NrRead);
			else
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
		public override async Task<bool> EncodeAsync(bool ConstantBuffer, byte[] Data,
			int Offset, int NrBytes, bool LastData)
		{
			await this.backup.WriteAsync(Data, Offset, NrBytes);
			this.record.Length += NrBytes;

			if (this.isEncoded)
				return await this.encoding.EncodeAsync(ConstantBuffer, Data, Offset, NrBytes, LastData);
			else
				return await this.output.SendAsync(ConstantBuffer, Data, Offset, NrBytes);
		}

		/// <summary>
		/// Is called when the content has all been sent to the encoder. The method sends any cached data to the client.
		/// </summary>
		public override Task<bool> ContentSentAsync()
		{
			this.record.Completed = true;
			this.Close();

			if (this.isEncoded)
				return this.encoding.ContentSentAsync();
			else
				return this.output.FlushAsync();
		}

		/// <summary>
		/// Is called when the content has all been sent to the encoder. The method sends any cached data to the client.
		/// </summary>
		public override Task<bool> FlushAsync(bool EndOfData)
		{
			if (this.isEncoded)
				return this.encoding.FlushAsync(EndOfData);
			else
				return this.output.FlushAsync();
		}

		/// <summary>
		/// Is called when the header is complete, and before content is being transferred.
		/// </summary>
		/// <param name="Response">HTTP Response object.</param>
		/// <param name="ExpectContent">If content is expected.</param>
		public override Task BeforeContentAsync(HttpResponse Response, bool ExpectContent)
		{
			if (this.isEncoded)
				return this.encoding.BeforeContentAsync(Response, ExpectContent);
			else
				return Task.CompletedTask;
		}
	}
}
