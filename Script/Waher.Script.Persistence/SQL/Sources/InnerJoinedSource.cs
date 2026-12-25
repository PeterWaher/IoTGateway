using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Sources
{
	/// <summary>
	/// Data source formed through an INNER JOIN of two sources.
	/// </summary>
	public class InnerJoinedSource : JoinedSource
	{
		/// <summary>
		/// Data source formed through an INNER JOIN of two sources.
		/// </summary>
		/// <param name="Left">Left source</param>
		/// <param name="Right">Right source</param>
		/// <param name="Conditions">Conditions for join.</param>
		public InnerJoinedSource(IDataSource Left, IDataSource Right, ScriptNode Conditions)
			: base(Left, Right, Conditions)
		{
		}
	}
}