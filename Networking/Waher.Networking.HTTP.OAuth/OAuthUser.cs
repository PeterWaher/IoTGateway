using Waher.Security;

namespace Waher.Networking.HTTP.OAuth
{
	/// <summary>
	/// User known by the user source of the OAuth 2.0 environment, but not by the default
	/// user source. An example is a user that has logged in using an account on a broker.
	/// </summary>
	/// <remarks>
	/// Different user sources can contain different users with the same name. Web services use
	/// the user name to find information that belongs to the user, such as files. The federated
	/// name is therefore used as user name, to avoid that the user gets access to information
	/// that belongs to a user with the same name in the default user source.
	/// </remarks>
	public class OAuthUser : IUser
	{
		private readonly IUser user;

		/// <summary>
		/// User known by the user source of the OAuth 2.0 environment, but not by the default
		/// user source. An example is a user that has logged in using an account on a broker.
		/// </summary>
		/// <param name="User">User, as defined by the user source of the environment.</param>
		public OAuthUser(IUser User)
		{
			this.user = User;
		}

		/// <summary>
		/// User, as defined by the user source of the environment.
		/// </summary>
		public IUser User => this.user;

		/// <summary>
		/// User Name. It is the same as the <see cref="FederatedUserName"/>.
		/// </summary>
		public string UserName => this.user.FederatedUserName;

		/// <summary>
		/// Full Federated User Name.
		/// </summary>
		public string FederatedUserName => this.user.FederatedUserName;

		/// <summary>
		/// Friendly name of the user, for display purposes.
		/// </summary>
		public string FriendlyName => this.user.FriendlyName;

		/// <summary>
		/// Password Hash
		/// </summary>
		public string PasswordHash => this.user.PasswordHash;

		/// <summary>
		/// Type of password hash. The empty stream means a clear-text password.
		/// </summary>
		public string PasswordHashType => this.user.PasswordHashType;

		/// <summary>
		/// If the user has a given privilege.
		/// </summary>
		/// <param name="Privilege">Privilege.</param>
		/// <returns>If the user has the corresponding privilege.</returns>
		public bool HasPrivilege(string Privilege)
		{
			return this.user.HasPrivilege(Privilege);
		}
	}
}
