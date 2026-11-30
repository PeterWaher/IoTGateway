namespace Waher.Networking.HTTP.HeaderFields
{
	/// <summary>
	/// Idempotency-Key HTTP Field header.
	/// https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/
	/// </summary>
	public class HttpFieldIdempotencyField : HttpField
	{
		/// <summary>
		/// Idempotency-Key HTTP Field header.
		/// https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/
		/// </summary>
		/// <param name="Key">HTTP Field Name</param>
		/// <param name="Value">HTTP Field Value</param>
		public HttpFieldIdempotencyField(string Key, string Value)
			: base(Key, Value)
		{
		}
	}
}
