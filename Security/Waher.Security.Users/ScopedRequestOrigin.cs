using System.Threading.Tasks;
using Waher.Security.JWT;
using Waher.Things;

namespace Waher.Security.Users
{
	/// <summary>
	/// A user that has been authenticated using a token with a limited scope, and that can be
	/// the origin of requests.
	/// </summary>
	public class ScopedRequestOrigin : ScopedUser, IRequestOrigin
	{
		private readonly IRequestOrigin origin;

		/// <summary>
		/// A user that has been authenticated using a token with a limited scope, and that can be
		/// the origin of requests.
		/// </summary>
		/// <param name="User">User itself.</param>
		/// <param name="Origin">User itself, as the origin of requests.</param>
		/// <param name="Scope">Scope of the token: a space-separated list of scopes.</param>
		internal ScopedRequestOrigin(IUser User, IRequestOrigin Origin, string Scope)
			: base(User, Scope)
		{
			this.origin = Origin;
		}

		/// <summary>
		/// Origin of request.
		/// </summary>
		public Task<RequestOrigin> GetOrigin()
		{
			return GetOrigin(this.origin, this);
		}

		/// <summary>
		/// Gets the origin of requests made by a limited user. Requests come from the user itself,
		/// but only have the privileges of the limited user.
		/// </summary>
		/// <param name="User">User itself.</param>
		/// <param name="LimitedUser">User with limited privileges.</param>
		/// <returns>Origin of request.</returns>
		internal static async Task<RequestOrigin> GetOrigin(IRequestOrigin User,
			IRequestOrigin LimitedUser)
		{
			RequestOrigin Origin = await User.GetOrigin();

			return new RequestOrigin(Origin.From, Origin.DeviceTokens, Origin.ServiceTokens,
				Origin.UserTokens, LimitedUser);
		}
	}
}