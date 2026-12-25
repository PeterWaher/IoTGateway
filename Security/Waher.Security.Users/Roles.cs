using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Persistence.Filters;
using Waher.Runtime.Threading;

namespace Waher.Security.Users
{
	/// <summary>
	/// Maintains the collection of all roles in the system.
	/// </summary>
	public static class Roles
	{
		private static readonly Dictionary<string, Role> roles = new Dictionary<string, Role>();
		private static readonly MultiReadSingleWriteObject synchObj = new MultiReadSingleWriteObject(typeof(Roles));
		private static int version = 0;

		/// <summary>
		/// Version of the roles in memory. The version changes every time the roles are reloaded, or the cache is cleared. Anyone
		/// remembering roles, or decisions based on them, must discard them when the version changes. If not, privileges that have
		/// been withdrawn from a role can still be used.
		/// </summary>
		public static int Version => Volatile.Read(ref version);

		/// <summary>
		/// Gets the <see cref="Role"/> object corresponding to a Role ID.
		/// </summary>
		/// <param name="RoleId">Role ID.</param>
		/// <returns>Role object.</returns>
		public static Task<Role> GetRole(string RoleId)
		{
			return GetRole(RoleId, true);
		}

		/// <summary>
		/// Gets the <see cref="Role"/> object corresponding to a Role ID.
		/// </summary>
		/// <param name="RoleId">Role ID.</param>
		/// <param name="CreateIfNew">If role should be created, if it does not exist.</param>
		/// <returns>Role object.</returns>
		public static async Task<Role> GetRole(string RoleId, bool CreateIfNew)
		{
			await synchObj.BeginWrite();
			try
			{
				int LoadVersion = Version;
				Role Role;

				lock (roles)
				{
					if (roles.TryGetValue(RoleId, out Role))
						return Role;
				}

				Role = await Database.FindFirstDeleteRest<Role>(new FilterFieldEqualTo("Id", RoleId));
				if (Role is null)
				{
					if (!CreateIfNew)
						return null;

					Role = new Role()
					{
						Id = RoleId,
						Description = string.Empty,
						Privileges = Array.Empty<PrivilegePattern>()
					};

					await Database.Insert(Role);
				}

				lock (roles)
				{
					if (LoadVersion == Version)     // If not, the role may have been changed while it was being loaded.
						roles[RoleId] = Role;
				}
		
				return Role;
			}
			finally
			{
				await synchObj.EndWrite();
			}
		}

		/// <summary>
		/// Loads all roles
		/// </summary>
		public static async Task LoadAll()
		{
			IEnumerable<Role> Roles;

			await synchObj.BeginWrite();
			try
			{
				Roles = await Database.Find<Role>();

				lock (roles)
				{
					roles.Clear();
					foreach (Role Role in Roles)
						roles[Role.Id] = Role;

					Interlocked.Increment(ref version);
				}
			}
			finally
			{
				await synchObj.EndWrite();
			}
		}

		/// <summary>
		/// Clears internal caches. Must be called when a role has been changed, or deleted. Users, including users that are logged in,
		/// get the privileges of the changed role the next time a privilege is checked.
		/// </summary>
		public static void ClearCache()
		{
			lock (roles)
			{
				roles.Clear();
				Interlocked.Increment(ref version);
			}
		}

	}
}
