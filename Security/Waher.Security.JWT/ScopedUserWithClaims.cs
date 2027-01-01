using System.Collections.Generic;
using System.Threading.Tasks;

namespace Waher.Security.JWT
{
	/// <summary>
	/// A user with claims, that has been authenticated using a token with a limited scope.
	/// Tokens created for the user never have a larger scope.
	/// </summary>
	public class ScopedUserWithClaims : ScopedUser, IUserWithClaims
	{
		private readonly IUserWithClaims user;

		/// <summary>
		/// A user with claims, that has been authenticated using a token with a limited scope.
		/// </summary>
		/// <param name="User">User itself.</param>
		/// <param name="Scope">Scope of the token: a space-separated list of scopes.</param>
		protected internal ScopedUserWithClaims(IUserWithClaims User, string Scope)
			: base(User, Scope)
		{
			this.user = User;
		}

		/// <summary>
		/// Creates a set of claims identifying the user. The scope of the token is included.
		/// </summary>
		/// <param name="Encrypted">If communication is encrypted.</param>
		/// <returns>Set of claims.</returns>
		public async Task<IEnumerable<KeyValuePair<string, object>>> CreateClaims(bool Encrypted)
		{
			IEnumerable<KeyValuePair<string, object>> Claims = await this.user.CreateClaims(Encrypted);
			if (Claims is null)
				return null;

			return JwtFactory.JoinClaims(Claims, this.ScopeClaim);
		}

		/// <summary>
		/// Creates a JWT Token referencing the user object. If no scope is provided, the new
		/// token gets the scope of the token used to authenticate the user.
		/// </summary>
		/// <param name="Factory">JWT Factory.</param>
		/// <param name="Encrypted">If communication is encrypted.</param>
		/// <param name="AdditionalClaims">Additional claims to include in the token.</param>
		/// <returns>Token, if able to create a token, null otherwise, for instance if the scope
		/// requested is larger than the scope of the token used to authenticate the user.</returns>
		public async Task<string> CreateToken(JwtFactory Factory, bool Encrypted,
			params KeyValuePair<string, object>[] AdditionalClaims)
		{
			int i, c = AdditionalClaims?.Length ?? 0;
			bool HasScope = false;

			for (i = 0; i < c; i++)
			{
				if (AdditionalClaims[i].Key != JwtClaims.Scope)
					continue;

				if (!(AdditionalClaims[i].Value is string Scope) || !this.IncludesScope(Scope))
					return null;

				HasScope = true;
			}

			if (!HasScope)
			{
				KeyValuePair<string, object>[] Claims = new KeyValuePair<string, object>[c + 1];

				AdditionalClaims?.CopyTo(Claims, 0);
				Claims[c] = this.ScopeClaim;
				AdditionalClaims = Claims;
			}

			return await this.user.CreateToken(Factory, Encrypted, AdditionalClaims);
		}

		private KeyValuePair<string, object> ScopeClaim => new KeyValuePair<string, object>(JwtClaims.Scope, this.Scope);
	}
}