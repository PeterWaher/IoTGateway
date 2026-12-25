using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Sources
{
	/// <summary>
	/// Data source formed through an LEFT [OUTER] JOIN of two sources.
	/// </summary>
	public class LeftOuterJoinedSource : JoinedSource
	{
		/// <summary>
		/// Data source formed through an LEFT [OUTER] JOIN of two sources.
		/// </summary>
		/// <param name="Left">Left source</param>
		/// <param name="Right">Right source</param>
		/// <param name="Conditions">Conditions for join.</param>
		public LeftOuterJoinedSource(IDataSource Left, IDataSource Right, ScriptNode Conditions)
			: base(Left, Right, Conditions)
		{
		}

		/// <summary>
		/// If sources should be flipped in the <see cref="JoinedObject"/> instances created.
		/// </summary>
		protected virtual bool Flipped => false;

		/// <summary>
		/// If the left source is written to the right of the right source.
		/// </summary>
		internal override bool IsFlipped => this.Flipped;

		/// <summary>
		/// If objects in the left source are kept, when there are no matching objects in the right source.
		/// </summary>
		internal override bool KeepsLeft => true;
	}
}
