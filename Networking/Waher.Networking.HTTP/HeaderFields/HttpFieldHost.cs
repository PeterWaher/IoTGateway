namespace Waher.Networking.HTTP.HeaderFields
{
	/// <summary>
	/// Host HTTP Field header. (RFC 2616, §14.23)
	/// </summary>
	public class HttpFieldHost : HttpField
	{
		private const string hostCharacters = "-._~%:[]";
		private const string jidCharacters = hostCharacters + "@/\\+=!$*,;";

		/// <summary>
		/// Host HTTP Field header. (RFC 2616, §14.23)
		/// </summary>
		/// <param name="Key">HTTP Field Name</param>
		/// <param name="Value">HTTP Field Value</param>
		public HttpFieldHost(string Key, string Value)
			: base(Key, Value)
		{
		}

		/// <summary>
		/// If the value only contains characters used in host names and IP addresses, with an optional port
		/// number. The value becomes part of URLs presented on web pages. Characters that have a special
		/// meaning in HTML, Markdown or script are therefore not accepted. The value can be empty
		/// (RFC 9110, §7.2).
		/// </summary>
		public bool IsValidHost => ContainsOnly(this.Value, hostCharacters);

		/// <summary>
		/// If the value only contains characters used in host names, IP addresses and XMPP addresses (JIDs).
		/// XMPP addresses are used in requests sent over XMPP (XEP-0332).
		/// </summary>
		public bool IsValidJid => ContainsOnly(this.Value, jidCharacters);

		private static bool ContainsOnly(string Value, string Characters)
		{
			if (Value is null)
				return true;

			foreach (char ch in Value)
			{
				// International characters (from 0x80) have no special meaning. Some clients send international
				// domain names without encoding them.

				if (ch < 0x80 &&
					!(ch >= 'a' && ch <= 'z') &&
					!(ch >= 'A' && ch <= 'Z') &&
					!(ch >= '0' && ch <= '9') &&
					Characters.IndexOf(ch) < 0)
				{
					return false;
				}
			}

			return true;
		}
	}
}
