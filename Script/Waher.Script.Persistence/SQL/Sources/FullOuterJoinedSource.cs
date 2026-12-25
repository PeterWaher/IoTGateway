using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Sources
{
	/// <summary>
	/// Data source formed through an (FULL [OUTER]|OUTER) JOIN of two sources.
	/// </summary>
	public class FullOuterJoinedSource : JoinedSource
	{
		/// <summary>
		/// Data source formed through an (FULL [OUTER]|OUTER) JOIN of two sources.
		/// </summary>
		/// <param name="Left">Left source</param>
		/// <param name="Right">Right source</param>
		/// <param name="Conditions">Conditions for join.</param>
		public FullOuterJoinedSource(IDataSource Left, IDataSource Right,
			ScriptNode Conditions)
			: base(Left, Right, Conditions)
		{
		}

		/// <summary>
		/// If objects in the left source are kept, when there are no matching objects in the right source.
		/// </summary>
		internal override bool KeepsLeft => true;

		/// <summary>
		/// If objects in the right source are kept, when there are no matching objects in the left source.
		/// </summary>
		internal override bool KeepsRight => true;
	}
}
