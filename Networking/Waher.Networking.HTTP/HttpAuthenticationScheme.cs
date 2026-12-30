using System.Text;
using System.Threading.Tasks;
using Waher.Security;

namespace Waher.Networking.HTTP
{
	/// <summary>
	/// Base class for all HTTP authentication schemes, as defined in RFC-7235:
	/// https://datatracker.ietf.org/doc/rfc7235/
	/// </summary>
	public abstract class HttpAuthenticationScheme
	{
		private readonly bool requireEncryption;
#if !WINDOWS_UWP
		private readonly int minStrength;
#endif
		/// <summary>
		/// Base class for all HTTP authentication schemes, as defined in RFC-7235:
		/// https://datatracker.ietf.org/doc/rfc7235/
		/// </summary>
		public HttpAuthenticationScheme()
#if WINDOWS_UWP
			: this(false)
#else
			: this(false, 0)
#endif
		{
		}

#if WINDOWS_UWP
		/// <summary>
		/// Base class for all HTTP authentication schemes, as defined in RFC-7235:
		/// https://datatracker.ietf.org/doc/rfc7235/
		/// </summary>
		/// <param name="RequireEncryption">If encryption is required.</param>
		public HttpAuthenticationScheme(bool RequireEncryption)
		{
			this.requireEncryption = RequireEncryption;
		}
#else
		/// <summary>
		/// Base class for all HTTP authentication schemes, as defined in RFC-7235:
		/// https://datatracker.ietf.org/doc/rfc7235/
		/// </summary>
		/// <param name="RequireEncryption">If encryption is required.</param>
		/// <param name="MinStrength">Minimum security strength of algorithms used.</param>
		public HttpAuthenticationScheme(bool RequireEncryption, int MinStrength)
		{
			this.requireEncryption = RequireEncryption;
			this.minStrength = MinStrength;
		}
#endif
		/// <summary>
		/// If scheme requires encryption.
		/// </summary>
		public bool RequireEncryption => this.requireEncryption;

#if !WINDOWS_UWP
		/// <summary>
		/// Minimum security strength of algorithms used.
		/// </summary>
		public int MinStrength => this.minStrength;
#endif
		/// <summary>
		/// If the authentication scheme uses user sessions.
		/// </summary>
		public virtual bool UserSessions => false;

		/// <summary>
		/// Display name for authentication scheme.
		/// </summary>
		public abstract string DisplayName { get; }

		/// <summary>
		/// Appends any encryption requirement to the display name.
		/// </summary>
		/// <param name="DisplayName">Display name being build.</param>
		protected virtual void AppendEncryptionRequirement(StringBuilder DisplayName)
		{
			if (this.requireEncryption)
			{
				DisplayName.Append(" (");
#if !WINDOWS_UWP
				if (this.minStrength > 0)
				{
					DisplayName.Append(this.minStrength.ToString());
					DisplayName.Append("+ bit ");
				}
#endif
				DisplayName.Append("Encryption)");
			}
		}

		/// <summary>
		/// Checks if the authentication scheme can be used by a request, i.e. if the connection is encrypted, if required.
		///
		/// Requests that are not received by the web server, such as requests received over XMPP, have no web connection whose
		/// encryption can be checked.
		/// </summary>
		/// <param name="Request">Request object.</param>
		/// <returns>If the authentication scheme can be used.</returns>
		internal bool CanBeUsed(HttpRequest Request)
		{
			if (!this.requireEncryption || Request.clientConnection is null)
				return true;

			if (!Request.Encrypted)
				return false;

#if !WINDOWS_UWP
			if (this.minStrength > Request.CipherStrength)
				return false;
#endif
			return true;
		}

		/// <summary>
		/// Gets available challenges for the authenticating client to respond to.
		/// </summary>
		/// <param name="Request">Request object.</param>
		/// <returns>Challenge strings.</returns>
		public abstract string[] GetChallenges(HttpRequest Request);

		/// <summary>
		/// Checks if the request is authorized.
		/// </summary>
		/// <param name="Request">Request object.</param>
		/// <returns>User object, if authenticated, or null otherwise.</returns>
		public abstract Task<IUser> IsAuthenticated(HttpRequest Request);
	}
}
