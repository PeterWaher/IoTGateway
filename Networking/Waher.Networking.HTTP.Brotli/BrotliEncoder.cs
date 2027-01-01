using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Runtime.IO;

namespace Waher.Networking.HTTP.Brotli
{
	/// <summary>
	/// Class performing br encoding and decoding.
	/// </summary>
	public class BrotliEncoder : TransferEncoding
	{
		private readonly string? compressedFileName;
		private TransferEncoding? uncompressedStream;
		private MemoryStream? ms = null;
		private BrotliStream? brEncoder = null;
		private BrotliStream? brDecoder = null;
		private long? bytesLeft;
		private int pos = 0;
		private bool dataWritten = false;
		private bool finished = false;

		/// <summary>
		/// Class performing br encoding and decoding.
		/// </summary>
		/// <param name="CompressedFileName">File name of compressed file to generate.</param>
		/// <param name="UncompressedStream">Output stream.</param>
		/// <param name="ExpectedContentLength">Expected content length, if known.</param>
		public BrotliEncoder(string? CompressedFileName, TransferEncoding UncompressedStream, long? ExpectedContentLength)
			: base(null, UncompressedStream)
		{
			this.compressedFileName = CompressedFileName;
			this.uncompressedStream = UncompressedStream;
			this.bytesLeft = ExpectedContentLength;
		}

		/// <summary>
		/// Prepares the encoder for compression
		/// </summary>
		public void PrepareForCompression()
		{
			this.ms = new MemoryStream();
			this.brEncoder = new BrotliStream(this.ms, CompressionMode.Compress, true);
		}

		/// <summary>
		/// Is called when the header is complete, and before content is being transferred.
		/// </summary>
		/// <param name="Response">HTTP Response object.</param>
		/// <param name="ExpectContent">If content is expected.</param>
		public override Task BeforeContentAsync(HttpResponse Response, bool ExpectContent)
		{
			return this.uncompressedStream!.BeforeContentAsync(Response, ExpectContent);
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
			return Task.FromResult(0x100000000UL);  // TODO: Support Content-Encoding in POST, PUT and PATCH, etc.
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
			if (NrBytes > 0)
			{
				if (this.finished)
					return false;

				this.dataWritten = true;

				if (this.bytesLeft.HasValue)
				{
					if (NrBytes > this.bytesLeft.Value)
						NrBytes = (int)this.bytesLeft.Value;

					await this.brEncoder!.WriteAsync(Data, Offset, NrBytes);

					this.bytesLeft -= NrBytes;
					if (this.bytesLeft <= 0)
					{
						this.finished = true;
						await this.FlushAsync(LastData);
					}
				}
				else
					await this.brEncoder!.WriteAsync(Data, Offset, NrBytes);
			}

			return true;
		}

		/// <summary>
		/// Sends any remaining data to the client.
		/// </summary>
		/// <param name="EndOfData">If no more data is expected.</param>
		public override async Task<bool> FlushAsync(bool EndOfData)
		{
			if (this.dataWritten)
			{
				await this.brEncoder!.FlushAsync();
				this.dataWritten = false;

				byte[] Data = this.ms!.ToArray();
				int c = Data.Length;
				if (this.pos < c)
				{
					c -= this.pos;
					if (!await this.uncompressedStream!.EncodeAsync(true, Data, this.pos, c, EndOfData))
						return false;

					this.pos += c;
				}

				if (!await this.uncompressedStream!.FlushAsync(EndOfData))
					return false;

				if (this.finished && !string.IsNullOrEmpty(this.compressedFileName))
					await SaveCompressedFile(this.compressedFileName, Data);
			}

			return true;
		}

		/// <summary>
		/// Saves compressed content, for use in other responses. They use the file as soon as it exists. It is therefore given its name when it
		/// is complete. The content has already been sent to the client. If it cannot be saved, the response is not affected.
		/// </summary>
		/// <param name="FileName">File name of compressed file.</param>
		/// <param name="Data">Compressed content.</param>
		private static async Task SaveCompressedFile(string FileName, byte[] Data)
		{
			if (File.Exists(FileName))
				return;		// Saved by another response.

			string TempFileName = FileName + "." + Guid.NewGuid().ToString("N") + ".tmp";

			try
			{
				await Files.WriteAllBytesAsync(TempFileName, Data);
				File.Move(TempFileName, FileName);
			}
			catch (Exception ex)
			{
				if (!File.Exists(FileName))		// Otherwise, another response was faster.
					Log.Error("Unable to save compressed file: " + ex.Message, FileName);

				try
				{
					File.Delete(TempFileName);
				}
				catch (Exception)
				{
					// Ignore. Deleted later, when old.
				}
			}
		}

		/// <summary>
		/// Is called when the content has all been sent to the encoder. The method sends any cached data to the client.
		/// </summary>
		public override async Task<bool> ContentSentAsync()
		{
			await this.FlushAsync(true);
			return await this.uncompressedStream!.ContentSentAsync();
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public override void Dispose()
		{
			this.uncompressedStream?.Dispose();
			this.uncompressedStream = null;

			this.brEncoder?.Dispose();
			this.brEncoder = null;

			this.brDecoder?.Dispose();
			this.brDecoder = null;

			this.ms?.Dispose();
			this.ms = null;

			base.Dispose();
		}

		/// <summary>
		/// If encoding of data was invalid.
		/// </summary>
		public override bool InvalidEncoding => this.uncompressedStream!.InvalidEncoding;

		/// <summary>
		/// If the transfer failed.
		/// </summary>
		public override bool TransferError => this.uncompressedStream!.TransferError;
	}
}
