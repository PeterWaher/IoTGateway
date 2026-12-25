namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// A name in a condition of a joined source.
	/// </summary>
	internal class JoinName
	{
		/// <summary>
		/// A name defined outside of the search, such as a variable or a constant.
		/// </summary>
		public static readonly JoinName Context = new JoinName(JoinNameKind.Context, null);

		/// <summary>
		/// A name that can only be determined when the row is complete.
		/// </summary>
		public static readonly JoinName Row = new JoinName(JoinNameKind.Row, null);

		private readonly JoinNameKind kind;
		private readonly JoinLeaf source;

		/// <summary>
		/// A name in a condition of a joined source.
		/// </summary>
		/// <param name="Kind">What the name refers to.</param>
		/// <param name="Source">Source, if the name refers to a source or one of its columns.</param>
		public JoinName(JoinNameKind Kind, JoinLeaf Source)
		{
			this.kind = Kind;
			this.source = Source;
		}

		/// <summary>
		/// What the name refers to.
		/// </summary>
		public JoinNameKind Kind => this.kind;

		/// <summary>
		/// Source, if the name refers to a source or one of its columns.
		/// </summary>
		public JoinLeaf Source => this.source;
	}
}
