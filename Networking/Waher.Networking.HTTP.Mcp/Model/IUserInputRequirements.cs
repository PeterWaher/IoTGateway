namespace Waher.Networking.HTTP.Mcp.Model
{
	/// <summary>
	/// Interface for user input objects, where the values the user is required to provide
	/// depend on more than how the fields and properties of the object are declared. An
	/// example is when the recipient of the information decides what is required.
	/// </summary>
	public interface IUserInputRequirements
	{
		/// <summary>
		/// Checks if the user is required to provide a value.
		/// </summary>
		/// <param name="Name">Name of field or property.</param>
		/// <returns>If the user is required to provide a value.</returns>
		bool IsRequired(string Name);
	}
}