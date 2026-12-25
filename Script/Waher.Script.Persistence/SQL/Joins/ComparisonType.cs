namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Types of comparisons in conditions of joined sources.
	/// </summary>
	internal enum ComparisonType
	{
		/// <summary>
		/// Values are equal.
		/// </summary>
		Equal,

		/// <summary>
		/// Values are not equal.
		/// </summary>
		NotEqual,

		/// <summary>
		/// Values are equal, and of the same type.
		/// </summary>
		Identical,

		/// <summary>
		/// The first value is lesser than the second.
		/// </summary>
		Lesser,

		/// <summary>
		/// The first value is lesser than, or equal to, the second.
		/// </summary>
		LesserOrEqual,

		/// <summary>
		/// The first value is greater than the second.
		/// </summary>
		Greater,

		/// <summary>
		/// The first value is greater than, or equal to, the second.
		/// </summary>
		GreaterOrEqual
	}
}
