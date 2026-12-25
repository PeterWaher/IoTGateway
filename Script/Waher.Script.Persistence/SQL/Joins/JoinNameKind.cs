namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// What a name in a condition of a joined source refers to.
	/// </summary>
	internal enum JoinNameKind
	{
		/// <summary>
		/// A column of a source.
		/// </summary>
		Column,

		/// <summary>
		/// The object of a source.
		/// </summary>
		Source,

		/// <summary>
		/// Something defined outside of the search, such as a variable or a constant.
		/// </summary>
		Context,

		/// <summary>
		/// Something that can only be determined when the row is complete.
		/// </summary>
		Row
	}
}
