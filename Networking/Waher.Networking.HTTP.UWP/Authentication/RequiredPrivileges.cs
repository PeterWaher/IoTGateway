using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Collections;
using Waher.Security;
using Waher.Security.Authorization;

namespace Waher.Networking.HTTP.Authentication
{
	/// <summary>
	/// Represents an HTTP authentication scheme that embeds a collection of authentication
	/// schemes, and adds an additional requirement, that the authenticated user has one or
	/// more specified privileges.
	/// </summary>
	public class RequiredPrivileges : HttpAuthenticationScheme
	{
		private readonly HttpAuthenticationScheme[] authenticationSchemes;
		private readonly IAuthorization<HttpRequest> authorization;
		private readonly int nrAuthenticationSchemes;

		/// <summary>
		/// Represents an HTTP authentication scheme that embeds a collection of authentication
		/// schemes, and adds an additional requirement, that the authenticated user has one or
		/// more specified privileges.
		/// </summary>
		/// <param name="AuthenticationSchemes">Authentication schemes.</param>
		/// <param name="Privileges">Required privileges.</param>
		public RequiredPrivileges(HttpAuthenticationScheme[] AuthenticationSchemes,
			params string[] Privileges)
			: this(AuthenticationSchemes, GetAuthorization(Privileges))
		{
		}

		/// <summary>
		/// Represents an HTTP authentication scheme that embeds a collection of authentication
		/// schemes, and adds an additional requirement, that the authenticated user has one or
		/// more specified privileges.
		/// </summary>
		/// <param name="AuthenticationSchemes">Authentication schemes.</param>
		/// <param name="Authorization">Resource authorization</param>
		public RequiredPrivileges(HttpAuthenticationScheme[] AuthenticationSchemes,
			IAuthorization<HttpRequest> Authorization)
		{
			this.authenticationSchemes = AuthenticationSchemes;
			this.authorization = Authorization;
			this.nrAuthenticationSchemes = AuthenticationSchemes?.Length ?? 0;
		}

		/// <summary>
		/// Embedded authentication schemes.
		/// </summary>
		public HttpAuthenticationScheme[] EmbeddedSchemes => this.authenticationSchemes;

		/// <summary>
		/// Display name for authentication scheme.
		/// </summary>
		public override string DisplayName
		{
			get
			{
				StringBuilder sb = new StringBuilder();
				bool First = true;

				foreach (HttpAuthenticationScheme Scheme in this.authenticationSchemes)
				{
					if (First)
						First = false;
					else
						sb.Append(", ");

					sb.Append(Scheme.DisplayName);
				}

				this.AppendEncryptionRequirement(sb);

				return sb.ToString();
			}
		}

		/// <summary>
		/// Gets an authorization object, based on the privileges specified. 
		/// </summary>
		/// <param name="Privileges">Privileges to authorize.</param>
		/// <returns>Authorization object.</returns>
		public static IAuthorization<HttpRequest> GetAuthorization(string[] Privileges)
		{
			if (Privileges.Length == 1)
				return new SinglePrivilege<HttpRequest>(Privileges[0]);
			else
				return new MultiplePrivileges<HttpRequest>(Privileges);
		}

		/// <summary>
		/// Checks if an embedded authentication scheme can be used by a request. The web server only checks the requirements of the
		/// embedding scheme, since it does not know about the embedded schemes. If the requirements of the embedded schemes would
		/// not be checked, passwords would be both requested and accepted over unencrypted connections.
		///
		/// Requests that are not received by the web server, such as requests received over XMPP, have no web connection whose
		/// encryption can be checked.
		/// </summary>
		/// <param name="Scheme">Embedded authentication scheme.</param>
		/// <param name="Request">Request object.</param>
		/// <returns>If the authentication scheme can be used.</returns>
		private static bool CanBeUsed(HttpAuthenticationScheme Scheme, HttpRequest Request)
		{
			if (!Scheme.RequireEncryption || Request.clientConnection is null)
				return true;

			if (!Request.Encrypted)
				return false;

#if !WINDOWS_UWP
			if (Scheme.MinStrength > Request.CipherStrength)
				return false;
#endif
			return true;
		}

		/// <summary>
		/// Gets available challenges for the authenticating client to respond to.
		/// </summary>
		/// <param name="Request">Request object.</param>
		/// <returns>Challenge strings.</returns>
		public override string[] GetChallenges(HttpRequest Request)
		{
			ChunkedList<string> Result = new ChunkedList<string>();
			HttpAuthenticationScheme Scheme;
			string[] Challenges;
			int i;

			for (i = 0; i < this.nrAuthenticationSchemes; i++)
			{
				Scheme = this.authenticationSchemes[i];
				if (!CanBeUsed(Scheme, Request))
					continue;

				Challenges = Scheme.GetChallenges(Request);
				if (!(Challenges is null))
					Result.AddRange(Challenges);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Checks if the request is authorized.
		/// </summary>
		/// <param name="Request">Request object.</param>
		/// <returns>User object, if authenticated, or null otherwise.</returns>
		public override async Task<IUser> IsAuthenticated(HttpRequest Request)
		{
			HttpAuthenticationScheme Scheme;
			IUser User;
			int i;

			for (i = 0; i < this.nrAuthenticationSchemes; i++)
			{
				Scheme = this.authenticationSchemes[i];
				if (!CanBeUsed(Scheme, Request))
					continue;

				User = await Scheme.IsAuthenticated(Request);
				if (User is null)
					continue;

				if (this.authorization.IsAuthorized(Request, User))
					return User;
			}

			return null;
		}
	}
}
