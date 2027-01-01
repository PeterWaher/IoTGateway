using System.Threading.Tasks;
using Waher.Security.JWT;
using Waher.Things;

namespace Waher.Security.Users
{
	/// <summary>
	/// A user with claims that has been authenticated using a token with a limited scope, and
	/// that can be the origin of requests.
	/// </summary>
	public class ScopedRequestOriginWithClaims : ScopedUserWithClaims, IRequestOrigin
	{
		private readonly IRequestOrigin origin;

		/// <summary>
		/// A user with claims that has been authenticated using a token with a limited scope, and
		/// that can be the origin of requests.
		/// </summary>
		/// <param name="User">User itself.</param>
		/// <param name="Origin">User itself, as the origin of requests.</param>
		/// <param name="Scope">Scope of the token: a space-separated list of scopes.</param>
		internal ScopedRequestOriginWithClaims(IUserWithClaims User, IRequestOrigin Origin,
			string Scope)
			: base(User, Scope)
		{
			this.origin = Origin;
		}

		/// <summary>
		/// Origin of request.
		/// </summary>
		public Task<RequestOrigin> GetOrigin()
		{
			return ScopedRequestOrigin.GetOrigin(this.origin, this);
		}
	}
}