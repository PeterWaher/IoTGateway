namespace Waher.Script.Persistence.SQL
{
	/// <summary>
	/// Interface for rows that know the names of their values, also if a value is missing (null).
	/// </summary>
	internal interface INamedValues
	{
		/// <summary>
		/// Tries to get a value, given its name.
		/// </summary>
		/// <param name="Name">Name of value.</param>
		/// <param name="Value">Value, if found. Can be null, if the value is missing in the row.</param>
		/// <returns>If the row has a value with the given name.</returns>
		bool TryGetValue(string Name, out object Value);
	}
}
