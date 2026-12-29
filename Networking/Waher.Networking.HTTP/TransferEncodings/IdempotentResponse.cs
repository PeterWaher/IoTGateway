using System.Collections.Generic;

namespace Waher.Networking.HTTP.TransferEncodings
{
	/// <summary>
	/// Response to a request with an Idempotency-Key, saved so it can be sent again.
	/// </summary>
	internal class IdempotentResponse
	{
		/// <summary>
		/// Status code.
		/// </summary>
		public int StatusCode;

		/// <summary>
		/// Status message.
		/// </summary>
		public string StatusMessage;

		/// <summary>
		/// Header fields, except cookies.
		/// </summary>
		public KeyValuePair<string, string>[] Headers;

		/// <summary>
		/// Cookies.
		/// </summary>
		public Cookie[] Cookies;

		/// <summary>
		/// If the content is text that was encoded by the response.
		/// </summary>
		public bool EncodingUsed;

		/// <summary>
		/// Content, before any transfer encoding or content encoding. Is set when the response is complete.
		/// </summary>
		public byte[] Content;

		/// <summary>
		/// Number of bytes used by header fields and cookies, approximately.
		/// </summary>
		public int HeaderSize
		{
			get
			{
				int Size = 0;

				foreach (KeyValuePair<string, string> P in this.Headers)
					Size += P.Key.Length + (P.Value?.Length ?? 0);

				foreach (Cookie Cookie in this.Cookies)
					Size += Cookie.ToString().Length;

				return Size * sizeof(char);
			}
		}
	}
}
