using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Waher.Security;

namespace Waher.Networking.HTTP.TransferEncodings
{
	/// <summary>
	/// Information about a request with an Idempotency-Key, and its response. The contents are protected by the lock of the cache.
	/// </summary>
	internal class IdempotencyRecord
	{
		private readonly IdempotencyCache cache;
		private readonly string key;
		private readonly string client;
		private readonly string fingerprint;
		private volatile IdempotentResponse response = null;
		private volatile MemoryStream content = new MemoryStream();
		private volatile bool completed = false;

		/// <summary>
		/// Information about a request with an Idempotency-Key, and its response.
		/// </summary>
		/// <param name="Cache">Cache containing the record.</param>
		/// <param name="Key">Key identifying the request.</param>
		/// <param name="Client">Client sending the request.</param>
		/// <param name="Fingerprint">Fingerprint of the request.</param>
		public IdempotencyRecord(IdempotencyCache Cache, string Key, string Client, string Fingerprint)
		{
			this.cache = Cache;
			this.key = Key;
			this.client = Client;
			this.fingerprint = Fingerprint;
		}

		/// <summary>
		/// Key identifying the request.
		/// </summary>
		public string Key => this.key;

		/// <summary>
		/// Client sending the request.
		/// </summary>
		public string Client => this.client;

		/// <summary>
		/// Fingerprint of the request.
		/// </summary>
		public string Fingerprint => this.fingerprint;

		/// <summary>
		/// If the request has been processed.
		/// </summary>
		public bool Completed
		{
			get => this.completed;
			internal set => this.completed = value;
		}

		/// <summary>
		/// Response to repeat, or null, if the request has not been processed, or if the response is not available.
		/// </summary>
		public IdempotentResponse Response
		{
			get => this.response;
			internal set => this.response = value;
		}

		/// <summary>
		/// Content saved, while the request is being processed. Is null, if the content is not saved.
		/// </summary>
		internal MemoryStream Content
		{
			get => this.content;
			set => this.content = value;
		}

		/// <summary>
		/// Number of bytes saved.
		/// </summary>
		public long Size { get; internal set; }

		/// <summary>
		/// When the record is removed.
		/// </summary>
		internal DateTime Expires { get; set; }

		/// <summary>
		/// Position among the requests that have been processed.
		/// </summary>
		internal LinkedListNode<IdempotencyRecord> Node { get; set; }

		/// <summary>
		/// If everything written so far has been saved.
		/// </summary>
		public bool Saved => this.completed ? !(this.response is null) : !(this.content is null);

		/// <summary>
		/// Saves content of the response.
		/// </summary>
		/// <param name="Data">Data buffer.</param>
		/// <param name="Offset">Start of content in buffer.</param>
		/// <param name="Count">Number of bytes.</param>
		/// <param name="ContentLength">Length of the entire content, if known.</param>
		public void Write(byte[] Data, int Offset, int Count, long? ContentLength)
		{
			this.cache.Write(this, Data, Offset, Count, ContentLength);
		}

		/// <summary>
		/// Is called when another response will be sent, instead of the one that has been saved so far.
		/// </summary>
		public void Restart()
		{
			this.cache.Restart(this);
		}

		/// <summary>
		/// Is called when the response is complete.
		/// </summary>
		/// <param name="Response">Response, without its content.</param>
		public void Complete(IdempotentResponse Response)
		{
			this.cache.Complete(this, Response);
		}

		/// <summary>
		/// Is called when the response was interrupted, and will not be completed. Has no effect, if the response is complete.
		/// </summary>
		public void Interrupted()
		{
			this.cache.Complete(this, null);
		}

		/// <summary>
		/// Calculates a fingerprint of a request, by which it can be seen if a key is used for another request.
		/// </summary>
		/// <param name="Request">Request object.</param>
		/// <param name="Authorization">Authorization of the request, if the client has not been identified by it. Can be null.</param>
		/// <returns>Fingerprint of the request.</returns>
		public static string CalcFingerprint(HttpRequest Request, string Authorization)
		{
			HttpRequestHeader Header = Request.Header;
			string ContentDigest = null;

			if (Request.HasData)
			{
				Stream Data = Request.DataStream;
				long Bak = Data.Position;

				Data.Position = 0;
				ContentDigest = Hashes.ComputeSHA256HashString(Data);
				Data.Position = Bak;
			}

			// User-Agent and Referer are not included, as they can change without the request being another one.

			return CalcHash(Header.UriScheme, Header.Method, Header.ResourcePart, Header.Host?.Value, Header.From?.Value, Authorization,
				Header.Accept?.Value, Header.AcceptCharset?.Value, Header.AcceptEncoding?.Value, Header.AcceptLanguage?.Value,
				Header.ContentType?.Value, Header.ContentEncoding?.Value, ContentDigest);
		}

		/// <summary>
		/// Calculates a hash of a sequence of strings.
		/// </summary>
		/// <param name="Values">Strings. Can be null.</param>
		/// <returns>Hash.</returns>
		public static string CalcHash(params string[] Values)
		{
			using (MemoryStream ms = new MemoryStream())
			{
				using (BinaryWriter w = new BinaryWriter(ms, Encoding.UTF8))
				{
					foreach (string Value in Values)
					{
						w.Write(Value is null);
						w.Write(Value ?? string.Empty);     // Includes the length, so the end of one string cannot be moved to the next.
					}

					w.Flush();

					return Hashes.ComputeSHA256HashString(ms.ToArray());
				}
			}
		}
	}
}
