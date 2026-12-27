using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Runtime.Inventory;
using Waher.Security;
using Waher.Security.JWT;

namespace Waher.Networking.HTTP.OAuth
{
	/// <summary>
	/// User source for web services that accept access tokens issued by the OAuth 2.0
	/// environment. It contains the users of the default user source, and all other users that
	/// can log in to the environment, such as users with accounts on a broker.
	/// </summary>
	/// <remarks>
	/// Only use this source to find the users of access tokens, not to check passwords or
	/// certificates.
	///
	/// The user sources are looked up each time a user is requested. Web services can therefore
	/// be registered before the environment gets its user source.
	/// </remarks>
	public class OAuthUserSource : IUserSource
	{
		/// <summary>
		/// Instance that can be shared by all web services.
		/// </summary>
		public static readonly OAuthUserSource Instance = new OAuthUserSource();

		/// <summary>
		/// User source for web services that accept access tokens issued by the OAuth 2.0
		/// environment. It contains the users of the default user source, and all other users
		/// that can log in to the environment, such as users with accounts on a broker.
		/// </summary>
		public OAuthUserSource()
		{
		}

		/// <summary>
		/// Tries to get the user of an access token.
		/// </summary>
		/// <param name="UserName">Subject of the access token.</param>
		/// <returns>User, if found, null otherwise. An <see cref="OAuthUser"/> object is
		/// returned, if the user is not known by the default user source.</returns>
		public async Task<IUser?> TryGetUser(string UserName)
		{
			if (!Types.TryGetModuleParameter("Users", out IUserSource DefaultSource))
				DefaultSource = Security.Users.Users.Source; // Default users source

			IUser? User = await DefaultSource.TryGetUser(UserName);
			if (!(User is null))
				return User;

			if (!Types.TryGetModuleParameter<OAuth2Environment>("OAUTH2", out OAuth2Environment? Environment) ||
				Environment.Disposed ||
				!Environment.HasUserSource ||
				Environment.UserSource == DefaultSource)
			{
				return null;
			}

			if (!(await Environment.UserSource.TryGetUser(UserName) is IUserWithClaims UserWithClaims))
				return null;

			// Tokens are valid until they expire, also if the user has been disabled or removed
			// since. A disabled user has no claims. If the subject is another than the one of the
			// user found, the token was issued to another user with a similar name.

			IEnumerable<KeyValuePair<string, object>>? Claims = await UserWithClaims.CreateClaims(false);
			if (Claims is null)
				return null;

			foreach (KeyValuePair<string, object> Claim in Claims)
			{
				if (Claim.Key == JwtClaims.Subject)
					return Claim.Value is string Subject && Subject == UserName ? new OAuthUser(UserWithClaims) : null;
			}

			return null;
		}
	}
}
