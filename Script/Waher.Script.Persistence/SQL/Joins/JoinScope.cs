using System;
using System.Threading.Tasks;
using Waher.Runtime.Collections;
using Waher.Script.Exceptions;
using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Defines what names in a condition of a joined source refer to.
	/// </summary>
	internal class JoinScope
	{
		private readonly JoinPart part;
		private readonly JoinLeaf[] sources;
		private readonly Variables variables;

		/// <summary>
		/// Defines what names in a condition of a joined source refer to.
		/// </summary>
		/// <param name="Part">Part of the joined source the condition belongs to.</param>
		/// <param name="Sources">All sources of the joined source, in the order they are written.</param>
		/// <param name="Variables">Variables available outside of the search.</param>
		public JoinScope(JoinPart Part, JoinLeaf[] Sources, Variables Variables)
		{
			ChunkedList<JoinLeaf> InScope = new ChunkedList<JoinLeaf>();

			foreach (JoinLeaf Source in Sources)
			{
				if ((Source.Mask & Part.Mask) != 0)
					InScope.Add(Source);
			}

			this.part = Part;
			this.sources = InScope.ToArray();
			this.variables = Variables;
		}

		/// <summary>
		/// Part of the joined source the condition belongs to.
		/// </summary>
		public JoinPart Part => this.part;

		/// <summary>
		/// Sources that can be used in the condition, in the order they are written.
		/// </summary>
		public JoinLeaf[] Sources => this.sources;

		/// <summary>
		/// Finds a source, given its name.
		/// </summary>
		/// <param name="Name">Name</param>
		/// <returns>Source, or null if there is no source with that name.</returns>
		public JoinLeaf FindSource(string Name)
		{
			foreach (JoinLeaf Source in this.sources)
			{
				if (Source.Source.Name == Name)
					return Source;
			}

			foreach (JoinLeaf Source in this.sources)
			{
				if (string.Compare(Source.Source.Name, Name, true) == 0)
					return Source;
			}

			foreach (JoinLeaf Source in this.sources)
			{
				if (Source.Source.IsSource(Name))
					return Source;
			}

			return null;
		}

		/// <summary>
		/// Finds the sources that have a given column.
		/// </summary>
		/// <param name="Name">Name of column.</param>
		/// <returns>Sources that have the column, in the order they are written.</returns>
		public async Task<JoinLeaf[]> FindColumn(string Name)
		{
			ChunkedList<JoinLeaf> Result = null;

			foreach (JoinLeaf Source in this.sources)
			{
				if (Source.IsObjectId(Name) || await Source.Source.IsLabel(Name))
				{
					if (Result is null)
						Result = new ChunkedList<JoinLeaf>();

					Result.Add(Source);
				}
			}

			return Result?.ToArray() ?? Array.Empty<JoinLeaf>();
		}

		/// <summary>
		/// If there is a variable with a given name outside of the search.
		/// </summary>
		/// <param name="Name">Name</param>
		/// <returns>If there is such a variable.</returns>
		public bool IsVariable(string Name)
		{
			return this.variables.ContainsVariable(Name);
		}

		/// <summary>
		/// If a name is defined outside of the search. It can be a variable, a constant, a function, a type or a namespace.
		/// </summary>
		/// <param name="Reference">Reference to the name.</param>
		/// <returns>If the name is defined.</returns>
		public async Task<bool> IsDefined(VariableReference Reference)
		{
			try
			{
				await Reference.EvaluateAsync(this.variables);
				return true;
			}
			catch (ScriptAbortedException)
			{
				throw;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}
