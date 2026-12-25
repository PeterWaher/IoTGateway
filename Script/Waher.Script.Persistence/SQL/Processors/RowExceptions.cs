using System;
using System.Runtime.ExceptionServices;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Script.Operators.Membership;
using Waher.Script.Persistence.SQL.Groups;
using Waher.Script.Persistence.SQL.Sources;

namespace Waher.Script.Persistence.SQL.Processors
{
	/// <summary>
	/// Keeps track of script that cannot be evaluated on a row. If a value is missing in a row, what is calculated from it is
	/// missing also. But if the script cannot be evaluated on any row, for other reasons, the script is wrong.
	/// </summary>
	internal class RowExceptions
	{
		private readonly ScriptNode[] scripts;
		private readonly Exception[] exceptions;
		private readonly bool[] evaluated;
		private readonly int count;

		/// <summary>
		/// Keeps track of script that cannot be evaluated on a row. If a value is missing in a row, what is calculated from it is
		/// missing also. But if the script cannot be evaluated on any row, for other reasons, the script is wrong.
		/// </summary>
		/// <param name="Scripts">Scripts evaluated on each row.</param>
		public RowExceptions(ScriptNode[] Scripts)
		{
			this.scripts = Scripts;
			this.count = Scripts.Length;
			this.exceptions = new Exception[this.count];
			this.evaluated = new bool[this.count];
		}

		/// <summary>
		/// Reports that script has been evaluated on a row.
		/// </summary>
		/// <param name="Index">Index of script.</param>
		public void Evaluated(int Index)
		{
			this.evaluated[Index] = true;
		}

		/// <summary>
		/// Reports that script could not be evaluated on a row.
		/// </summary>
		/// <param name="Index">Index of script.</param>
		/// <param name="Row">Row</param>
		/// <param name="Exception">Exception thrown.</param>
		public void NotEvaluated(int Index, ObjectProperties Row, Exception Exception)
		{
			if (Exception is ScriptAbortedException)
				ExceptionDispatchInfo.Capture(Exception).Throw();

			if (!this.evaluated[Index] &&
				this.exceptions[Index] is null &&
				!IsMissingObjects(Row.Object) &&
				!UsesMissingValue(this.scripts[Index], Row, false))
			{
				this.exceptions[Index] = Exception;
			}
		}

		/// <summary>
		/// Throws an exception, if script could not be evaluated on any row.
		/// </summary>
		public void Check()
		{
			for (int i = 0; i < this.count; i++)
			{
				if (!this.evaluated[i] && !(this.exceptions[i] is null))
					ExceptionDispatchInfo.Capture(this.exceptions[i]).Throw();
			}
		}

		/// <summary>
		/// If a value cannot be calculated, because the row lacks an object from at least one of the sources of a joined search.
		/// The value is missing also.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="Exception">Exception thrown.</param>
		/// <returns>If the value is missing.</returns>
		public static bool IsMissing(object Row, Exception Exception)
		{
			return !(Exception is ScriptAbortedException) && IsMissingObjects(Row);
		}

		/// <summary>
		/// If a value cannot be calculated, because the row lacks an object from at least one of the sources of a joined search,
		/// or because there are no values in the group. The value is missing also.
		/// </summary>
		/// <param name="Script">Script</param>
		/// <param name="Row">Row</param>
		/// <param name="Exception">Exception thrown.</param>
		/// <returns>If the value is missing.</returns>
		public static bool IsMissing(ScriptNode Script, ObjectProperties Row, Exception Exception)
		{
			return
				IsMissing(Row.Object, Exception) ||
				(Row.Object is GroupObject && !(Exception is ScriptAbortedException) && UsesMissingValue(Script, Row, true));
		}

		private static bool IsMissingObjects(object Row)
		{
			if (Row is GroupObject WithColumns)
				Row = WithColumns.Row;

			return Row is JoinedObject Joined && Joined.IsMissingObjects;
		}

		private static bool UsesMissingValue(ScriptNode Script, ObjectProperties Row, bool OnlyGroupValues)
		{
			bool HasValue(ScriptNode Node, out ScriptNode NewNode, object State)
			{
				NewNode = null;

				if (!(Node is GroupIteratorValue) &&
					!(Node is GroupValue) &&
					(OnlyGroupValues || (!(Node is VariableReference) && !(Node is NamedMember))))
				{
					return true;
				}

				try
				{
					return !(Node.Evaluate(Row).AssociatedObjectValue is null);
				}
				catch (Exception)
				{
					return true;    // The name is wrong. This is not a missing value.
				}
			}

			return !HasValue(Script, out ScriptNode _, null) || !Script.ForAllChildNodes(HasValue, null, SearchMethod.TreeOrder);
		}
	}
}
