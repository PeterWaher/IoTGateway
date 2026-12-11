using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Security.SHA3;

namespace Waher.Networking.HTTP.TransferEncodings
{
	/// <summary>
	/// Maintains information about a response for an idempotent request.
	/// </summary>
	internal class IdempotencyRecord : IDisposable
	{
		private readonly HttpRequest request;
		private readonly HttpResponse response;
		private readonly string key;
		private readonly byte[] encryptionKey;
		private readonly byte[] encryptionIV;
		private string responseFileName;
		private SemaphoreSlim fileSynchObj;
		private string fingerprint;
		private long length;
		private volatile bool completed;

		private FileStream outputFile = null;
		private Aes outputAes = null;
		private ICryptoTransform outputCipher = null;
		private CryptoStream outputCipherStream = null;

		private IdempotencyRecord(string Key, HttpRequest Request, HttpResponse Response)
		{
			this.key = Key;
			this.request = Request;
			this.response = Response;
			this.fileSynchObj = new SemaphoreSlim(1);
			this.encryptionKey = HttpServer.NextBytes(32);
			this.encryptionIV = HttpServer.NextBytes(16);
			this.length = 0;
			this.completed = false;
		}

		/// <summary>
		/// Creates an object instance of <see cref="IdempotencyRecord"/>.
		/// </summary>
		/// <param name="Key">Idempotency-Key</param>
		/// <param name="Request">HTTP Request object.</param>
		/// <param name="Response">HTTP Response object.</param>
		/// <returns>Object instance.</returns>
		public static async Task<IdempotencyRecord> Create(string Key, HttpRequest Request,
			HttpResponse Response)
		{
			string ResponseFileName = Path.GetTempFileName();
			FileStream f = File.Create(ResponseFileName);

			IdempotencyRecord Result = new IdempotencyRecord(Key, Request, Response)
			{
				fingerprint = await CalcRequestFingerprint(Request),
				responseFileName = ResponseFileName,
				outputFile = f,
				outputAes = Aes.Create()
			};

			Result.outputAes.BlockSize = 128;
			Result.outputAes.KeySize = 256;
			Result.outputAes.Mode = CipherMode.CBC;
			Result.outputAes.Padding = PaddingMode.Zeros;

			Result.outputCipher = Result.outputAes.CreateEncryptor(
				Result.encryptionKey, Result.encryptionIV);

			Result.outputCipherStream = new CryptoStream(f, Result.outputCipher, 
				CryptoStreamMode.Write, true);

			return Result;
		}

		/// <summary>
		/// Idempotency-Key
		/// </summary>
		public string Key => this.key;

		/// <summary>
		/// Length of content.
		/// </summary>
		public long Length => this.length;

		/// <summary>
		/// Request fingerprint.
		/// </summary>
		public string Fingerprint => this.fingerprint;

		/// <summary>
		/// If the generation of the response has been completed.
		/// </summary>
		public bool Completed => this.completed;

		/// <summary>
		/// HTTP Request object.
		/// </summary>
		public HttpRequest Request => this.request;

		/// <summary>
		/// HTTP Response object.
		/// </summary>
		public HttpResponse Response => this.response;

		/// <inheritdoc/>
		public void Dispose()
		{
			this.CloseOutput();

			this.fileSynchObj?.Dispose();
			this.fileSynchObj = null;

			if (!(this.encryptionKey is null))
				Array.Clear(this.encryptionKey, 0, this.encryptionKey.Length);

			if (!(this.encryptionIV is null))
				Array.Clear(this.encryptionIV, 0, this.encryptionIV.Length);

			if (!string.IsNullOrEmpty(this.responseFileName) &&
				File.Exists(this.responseFileName))
			{
				try
				{
					File.Delete(this.responseFileName);
					this.responseFileName = null;
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}
		}

		/// <summary>
		/// Closes the output, if open.
		/// </summary>
		public void CloseOutput()
		{
			this.outputCipherStream?.Flush();
			this.outputCipherStream?.Dispose();
			this.outputCipherStream = null;

			this.outputCipher?.Dispose();
			this.outputCipher = null;

			this.outputAes?.Dispose();
			this.outputAes = null;

			this.outputFile?.Flush();
			this.outputFile?.Dispose();
			this.outputFile = null;
		}

		/// <summary>
		/// Calculates a request fingerprint.
		/// </summary>
		/// <param name="Request">Request object.</param>
		/// <returns>Fingerprint identifying the request.</returns>
		public static async Task<string> CalcRequestFingerprint(HttpRequest Request)
		{
			using (MemoryStream ms = new MemoryStream())
			{
				Append(ms, Request.Header.UriScheme);
				Append(ms, Request.Header.Method);
				Append(ms, Request.Header.ResourcePart);
				Append(ms, Request.Header.QueryString);
				Append(ms, Request.Header.Accept?.Value);
				Append(ms, Request.Header.AcceptCharset?.Value);
				Append(ms, Request.Header.AcceptEncoding?.Value);
				Append(ms, Request.Header.AcceptLanguage?.Value);
				Append(ms, Request.Header.From?.Value);
				Append(ms, Request.Header.Host?.Value);
				Append(ms, Request.Header.Referer?.Value);
				Append(ms, Request.Header.Range?.Value);
				Append(ms, Request.Header.UserAgent?.Value);

				if (Request.HasData)
				{
					long Bak = Request.DataStream.Position;

					Request.DataStream.Position = 0;
					await Request.DataStream.CopyToAsync(ms);

					Request.DataStream.Position = Bak;
				}

				byte[] Bin = ms.ToArray();
				SHA3_256 H = new SHA3_256();

				return Convert.ToBase64String(H.ComputeVariable(Bin));
			}
		}

		private static void Append(MemoryStream ms, string Value)
		{
			if (!string.IsNullOrEmpty(Value))
			{
				byte[] Bin = Encoding.UTF8.GetBytes(Value);
				ms.Write(Bin, 0, Bin.Length);
			}
			else
				ms.WriteByte(0);
		}

		/// <summary>
		/// Locks access to the idempotency backup file.
		/// </summary>
		public Task Lock()
		{
			return this.fileSynchObj?.WaitAsync() ?? Task.CompletedTask;
		}

		/// <summary>
		/// Releases lock on access to the idempotency backup file.
		/// </summary>
		public void Unlock()
		{
			this.fileSynchObj?.Release();
		}

		/// <summary>
		/// Replays the stored response.
		/// </summary>
		/// <param name="Response">Response to which the stored response should be
		/// replayed.</param>
		/// <returns>If a response could be replayed.</returns>
		public async Task<bool> ReplayResponse(HttpResponse Response)
		{
			await this.Lock();
			try
			{
				if (!File.Exists(this.responseFileName))
					return false;

				FileStream InputFile = null;
				Aes InputAes = null;
				ICryptoTransform InputCipher = null;
				CryptoStream InputCipherStream = null;

				try
				{
					InputFile = File.OpenRead(this.responseFileName);

					InputAes = Aes.Create();
					InputAes.BlockSize = 128;
					InputAes.KeySize = 256;
					InputAes.Mode = CipherMode.CBC;
					InputAes.Padding = PaddingMode.Zeros;

					InputCipher = InputAes.CreateDecryptor(this.encryptionKey, this.encryptionIV);
					InputCipherStream = new CryptoStream(InputFile, InputCipher, CryptoStreamMode.Read, true);

					byte[] Buffer = new byte[HttpFolderResource.BufferSize];
					long BytesLeft = this.Length;
					int NrRead;

					Response.StatusCode = this.Response.StatusCode;
					Response.StatusMessage = this.Response.StatusMessage;

					foreach (KeyValuePair<string, string> Header in this.Response.GetHeaders())
						Response.SetHeader(Header.Key, Header.Value);

					while (BytesLeft > 0)
					{
						NrRead = await InputCipherStream.ReadAsync(Buffer, 0,
							(int)Math.Min(HttpFolderResource.BufferSize, BytesLeft));

						if (NrRead <= 0)
						{
							await Response.DisposeAsync();
							return true;
						}
						else
						{
							await Response.Write(false, Buffer, 0, NrRead);
							BytesLeft -= NrRead;
						}
					}

					await Response.SendResponse();
					return true;
				}
				finally
				{
					InputCipherStream?.Dispose();
					InputCipher?.Dispose();
					InputAes?.Dispose();
					InputFile?.Dispose();
				}
			}
			catch (Exception ex)
			{
				await Response.SendResponse(ex);
				return true;
			}
			finally
			{
				this.Unlock();
			}
		}

		/// <summary>
		/// Writes data to the backup
		/// </summary>
		/// <param name="Data">Data buffer.</param>
		/// <param name="Offset">Start of data to write.</param>
		/// <param name="NrBytes">Number of bytes to write.</param>
		public async Task Write(byte[] Data, int Offset, int NrBytes)
		{
			if (this.completed)
				return;

			await this.outputCipherStream.WriteAsync(Data, Offset, NrBytes);
			this.length += NrBytes;

			// A client can retry as soon as it receives the last Content-Length byte.
			if (this.length == this.response.ContentLength)
				this.OutputComplete();
		}

		/// <summary>
		/// Called when output is completed.
		/// </summary>
		public void OutputComplete()
		{
			if (!this.completed)
			{
				this.CloseOutput();
				this.completed = true;
			}
		}
	}
}
