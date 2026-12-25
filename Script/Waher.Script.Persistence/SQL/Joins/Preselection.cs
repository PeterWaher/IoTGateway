using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// What a condition of a joined source requires of the objects in one of the sources, before they are searched for.
	/// </summary>
	internal class Preselection
	{
		/// <summary>
		/// No object can fulfill the condition.
		/// </summary>
		public static readonly Preselection None = new Preselection(null, true, false);

		/// <summary>
		/// All objects fulfill the condition.
		/// </summary>
		public static readonly Preselection All = new Preselection(null, true, false);

		/// <summary>
		/// Any object may fulfill the condition. Each one has to be checked.
		/// </summary>
		public static readonly Preselection Any = new Preselection(null, false, false);

		private readonly ScriptNode filter;
		private readonly bool isExact;
		private readonly bool isObjectId;

		/// <summary>
		/// What a condition of a joined source requires of the objects in one of the sources, before they are searched for.
		/// </summary>
		/// <param name="Filter">Filter to use when searching for objects.</param>
		/// <param name="IsExact">If all objects found fulfill the condition (true), or if each one has to be checked (false).</param>
		/// <param name="IsObjectId">If the filter selects an object by its ID.</param>
		public Preselection(ScriptNode Filter, bool IsExact, bool IsObjectId)
		{
			this.filter = Filter;
			this.isExact = IsExact;
			this.isObjectId = IsObjectId;
		}

		/// <summary>
		/// Filter to use when searching for objects. Is null, if there is none.
		/// </summary>
		public ScriptNode Filter => this.filter;

		/// <summary>
		/// If all objects found fulfill the condition (true), or if each one has to be checked (false).
		/// </summary>
		public bool IsExact => this.isExact;

		/// <summary>
		/// If the filter selects an object by its ID. Such a filter is never combined with other conditions, since databases do not
		/// store the ID as an ordinary property of the object.
		/// </summary>
		public bool IsObjectId => this.isObjectId;

		/// <summary>
		/// Combines the requirements of two conditions, if both have to be fulfilled.
		/// </summary>
		/// <param name="Left">Requirements of first condition.</param>
		/// <param name="Right">Requirements of second condition.</param>
		/// <returns>Combined requirements.</returns>
		public static Preselection And(Preselection Left, Preselection Right)
		{
			if (Left == None || Right == None)
				return None;
			else if (Left == All)
				return Right;
			else if (Right == All)
				return Left;
			else if (Left.isObjectId || Right.isObjectId)
				return new Preselection(Left.isObjectId ? Left.filter : Right.filter, false, true);

			ScriptNode Filter;

			if (Left.filter is null)
				Filter = Right.filter;
			else if (Right.filter is null)
				Filter = Left.filter;
			else
				Filter = new Operators.Logical.And(Left.filter, Right.filter, 0, 0, Left.filter.Expression);

			return Filter is null ? Any : new Preselection(Filter, Left.isExact && Right.isExact, false);
		}

		/// <summary>
		/// Combines the requirements of two conditions, if at least one has to be fulfilled.
		/// </summary>
		/// <param name="Left">Requirements of first condition.</param>
		/// <param name="Right">Requirements of second condition.</param>
		/// <returns>Combined requirements.</returns>
		public static Preselection Or(Preselection Left, Preselection Right)
		{
			if (Left == All || Right == All)
				return All;
			else if (Left == None)
				return Right;
			else if (Right == None)
				return Left;
			else if (Left.filter is null || Right.filter is null || Left.isObjectId || Right.isObjectId)
				return Any;

			return new Preselection(new Operators.Logical.Or(Left.filter, Right.filter, 0, 0, Left.filter.Expression),
				Left.isExact && Right.isExact, false);
		}
	}
}
