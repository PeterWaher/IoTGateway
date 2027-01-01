using Waher.Runtime.Inventory;

namespace Waher.Security.JWT
{
	/// <summary>
	/// Interface for classes that limit users to the scope of a token.
	///
	/// The <see cref="ScopedUser"/> class does not know all interfaces that users can implement.
	/// A library that defines such an interface, or uses it, can use this interface to make sure
	/// limited users implement it as well.
	/// </summary>
	public interface IScopedUserFactory : IProcessingSupport<IUser>
	{
		/// <summary>
		/// Limits a user to the scope of a token.
		/// </summary>
		/// <param name="User">User itself.</param>
		/// <param name="Scope">Scope of the token: a space-separated list of scopes. If empty,
		/// the user does not have any privileges.</param>
		/// <returns>User object with limited privileges.</returns>
		ScopedUser Create(IUser User, string Scope);
	}
}