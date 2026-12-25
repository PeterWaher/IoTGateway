namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Part of a joined source: Either a single source, or two parts that are joined.
	/// </summary>
	internal abstract class JoinPart
	{
		private readonly long mask;

		/// <summary>
		/// Part of a joined source: Either a single source, or two parts that are joined.
		/// </summary>
		/// <param name="Mask">Sources in the part, one bit per source.</param>
		public JoinPart(long Mask)
		{
			this.mask = Mask;
		}

		/// <summary>
		/// Sources in the part, one bit per source.
		/// </summary>
		public long Mask => this.mask;

		/// <summary>
		/// Creates an object representing the part in a row.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <returns>Object. If the row lacks an object from a source, an object without columns is used.</returns>
		public abstract object CreateObject(JoinRow Row);
	}
}
