namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Types of properties in structured output.
	/// </summary>
	public enum OutputType
	{
		/// <summary>
		/// String
		/// </summary>
		String,

		/// <summary>
		/// Integer
		/// </summary>
		Integer,

		/// <summary>
		/// Number, that can have decimals.
		/// </summary>
		Number,

		/// <summary>
		/// Boolean value
		/// </summary>
		Boolean,

		/// <summary>
		/// Date, returned as a string.
		/// </summary>
		Date,

		/// <summary>
		/// Date and time, returned as a string, in UTC.
		/// </summary>
		DateTime,

		/// <summary>
		/// Absolute URI, returned as a string.
		/// </summary>
		Uri,

		/// <summary>
		/// Object
		/// </summary>
		Object
	}
}
