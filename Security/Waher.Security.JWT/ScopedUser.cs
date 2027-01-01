using System;
using Waher.Runtime.Inventory;

namespace Waher.Security.JWT
{
	/// <summary>
	/// A user that has been authenticated using a token with a limited scope, as defined in
	/// RFC 6749, §3.3: https://www.rfc-editor.org/rfc/rfc6749#section-3.3
	///
	/// A scope permits a client to act on behalf of a user, within limits. The user therefore
	/// only has a privilege if the scope of the token includes it, and the user itself has it.
	///
	/// The scope MCP:Calendar:Tools corresponds to the privilege OAUTH.Scope.MCP.Calendar.Tools.
	/// The scope includes this privilege, and those below it, for instance
	/// OAUTH.Scope.MCP.Calendar.Tools.DaysBetween. Privileges that do not begin with OAUTH.Scope
	/// are not included in any scope.
	/// </summary>
	public class ScopedUser : IUser
	{
		/// <summary>
		/// Prefix of privileges that correspond to scopes.
		/// </summary>
		public const string ScopePrivilegePrefix = "OAUTH.Scope.";

		private static readonly char[] space = new char[] { ' ' };

		private readonly IUser user;
		private readonly string scope;
		private readonly string[] scopePrivileges;

		/// <summary>
		/// A user that has been authenticated using a token with a limited scope.
		/// </summary>
		/// <param name="User">User itself.</param>
		/// <param name="Scope">Scope of the token: a space-separated list of scopes.</param>
		protected internal ScopedUser(IUser User, string Scope)
		{
			this.user = User;
			this.scope = Scope;
			this.scopePrivileges = GetPrivileges(Scope);
		}

		/// <summary>
		/// Limits a user to the scope of a token.
		/// </summary>
		/// <param name="User">User itself.</param>
		/// <param name="Scope">Scope of the token: a space-separated list of scopes. If empty,
		/// the user does not have any privileges.</param>
		/// <returns>User object with limited privileges.</returns>
		public static ScopedUser Create(IUser User, string Scope)
		{
			IScopedUserFactory Factory = Types.FindBest<IScopedUserFactory, IUser>(User);

			if (!(Factory is null))
				return Factory.Create(User, Scope);
			else if (User is IUserWithClaims UserWithClaims)
				return new ScopedUserWithClaims(UserWithClaims, Scope);
			else
				return new ScopedUser(User, Scope);
		}

		/// <summary>
		/// User itself, without the limits of the scope.
		/// </summary>
		public IUser User => this.user;

		/// <summary>
		/// Scope of the token: a space-separated list of scopes.
		/// </summary>
		public string Scope => this.scope;

		/// <summary>
		/// User Name.
		/// </summary>
		public string UserName => this.user.UserName;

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
		/// If the scope of the token includes a given privilege, and the user itself has it.
		/// </summary>
		/// <param name="Privilege">Privilege.</param>
		/// <returns>If the user has the corresponding privilege.</returns>
		public bool HasPrivilege(string Privilege)
		{
			return (string.IsNullOrEmpty(Privilege) || this.IsInScope(Privilege)) &&
				this.user.HasPrivilege(Privilege);
		}

		/// <summary>
		/// If the scope of the token includes a given privilege.
		/// </summary>
		/// <param name="Privilege">Privilege.</param>
		/// <returns>If the privilege is included in the scope. The user itself might lack
		/// it.</returns>
		public bool IsInScope(string Privilege)
		{
			foreach (string ScopePrivilege in this.scopePrivileges)
			{
				if (Includes(ScopePrivilege, Privilege))
					return true;
			}

			return false;
		}

		private static bool Includes(string ScopePrivilege, string Privilege)
		{
			return Privilege.StartsWith(ScopePrivilege, StringComparison.Ordinal) &&
				(Privilege.Length == ScopePrivilege.Length || Privilege[ScopePrivilege.Length] == '.');
		}

		/// <summary>
		/// If the scope of the token includes another scope.
		/// </summary>
		/// <param name="Scope">Space-separated list of scopes.</param>
		/// <returns>If all scopes in the list are included in the scope of the token.</returns>
		internal bool IncludesScope(string Scope)
		{
			foreach (string ScopePrivilege in GetPrivileges(Scope))
			{
				if (!this.IsInScope(ScopePrivilege))
					return false;
			}

			return true;
		}

		private static string[] GetPrivileges(string Scope)
		{
			string[] Result = Scope.Split(space, StringSplitOptions.RemoveEmptyEntries);
			int i, c = Result.Length;

			for (i = 0; i < c; i++)
				Result[i] = GetPrivilege(Result[i]);

			return Result;
		}

		/// <summary>
		/// Gets the privilege that corresponds to a scope.
		/// </summary>
		/// <param name="Scope">Scope, for instance MCP:Calendar:Tools</param>
		/// <returns>Privilege, for instance OAUTH.Scope.MCP.Calendar.Tools</returns>
		public static string GetPrivilege(string Scope)
		{
			return ScopePrivilegePrefix + Scope.Replace(':', '.');
		}

		/// <summary>
		/// Tries to get the scope a client needs to be able to use a privilege of a user.
		/// </summary>
		/// <param name="Privilege">Privilege, for instance
		/// OAUTH.Scope.MCP.Calendar.Tools.DaysBetween</param>
		/// <param name="SupportedScopes">Scopes offered to clients, for instance
		/// MCP:Calendar:Tools, if known.</param>
		/// <param name="Scope">The most limited scope offered, that includes the privilege. If
		/// none of them does, the scope that corresponds to the privilege itself.</param>
		/// <returns>If a scope can include the privilege.</returns>
		public static bool TryGetScope(string Privilege, string[] SupportedScopes, out string Scope)
		{
			Scope = null;

			if (Privilege is null ||
				Privilege.Length == ScopePrivilegePrefix.Length ||
				!Privilege.StartsWith(ScopePrivilegePrefix, StringComparison.Ordinal))
			{
				return false;
			}

			if (!(SupportedScopes is null))
			{
				foreach (string Supported in SupportedScopes)
				{
					if (Includes(GetPrivilege(Supported), Privilege) &&
						(Scope is null || Supported.Length > Scope.Length))
					{
						Scope = Supported;
					}
				}
			}

			if (Scope is null)
				Scope = Privilege.Substring(ScopePrivilegePrefix.Length).Replace('.', ':');

			return true;
		}

		/// <summary>
		/// Gets the user itself, without the limits of any scope. Should only be used after
		/// checking that the scope permits what the client is about to do on behalf of the
		/// user.
		/// </summary>
		/// <param name="User">User object, if any, with or without a limited scope.</param>
		/// <returns>User itself, if any.</returns>
		public static IUser GetUser(IUser User)
		{
			while (User is ScopedUser Limited)
				User = Limited.user;

			return User;
		}
	}
}