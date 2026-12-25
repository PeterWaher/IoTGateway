using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Step in the search for rows of a joined source.
	/// </summary>
	internal abstract class JoinStep
	{
		/// <summary>
		/// Executes the step, for the objects found so far, and then the steps that follow.
		/// </summary>
		/// <returns>If the search is to continue (true), or if no more rows are needed (false).</returns>
		public abstract Task<bool> Execute();
	}
}
