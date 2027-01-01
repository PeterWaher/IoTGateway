using Waher.Runtime.Inventory;
using Waher.Security.JWT;
using Waher.Things;

namespace Waher.Security.Users
{
	/// <summary>
	/// Limits users that can be the origin of requests, to the scope of a token.
	///
	/// The limited user must also be able to be the origin of requests. Otherwise, script that
	/// for instance asks for a node, would not recognize the user.
	/// </summary>
	public class ScopedRequestOriginFactory : IScopedUserFactory
	{
		/// <summary>
		/// Limits users that can be the origin of requests, to the scope of a token.
		/// </summary>
		public ScopedRequestOriginFactory()
		{
		}

		/// <summary>
		/// If the factory supports a given user.
		/// </summary>
		/// <param name="User">User</param>
		/// <returns>How well the factory supports the user.</returns>
		public Grade Supports(IUser User)
		{
			return User is IRequestOrigin ? Grade.Excellent : Grade.NotAtAll;
		}

		/// <summary>
		/// Limits a user to the scope of a token.
		/// </summary>
		/// <param name="User">User itself.</param>
		/// <param name="Scope">Scope of the token: a space-separated list of scopes. If empty,
		/// the user does not have any privileges.</param>
		/// <returns>User object with limited privileges.</returns>
		public ScopedUser Create(IUser User, string Scope)
		{
			IRequestOrigin Origin = (IRequestOrigin)User;

			if (User is IUserWithClaims UserWithClaims)
				return new ScopedRequestOriginWithClaims(UserWithClaims, Origin, Scope);
			else
				return new ScopedRequestOrigin(User, Origin, Scope);
		}
	}
}