using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Content.Semantic;
using Waher.Content.Semantic.Model.Literals;
using Waher.Runtime.Collections;

namespace Waher.Script.Persistence.SPARQL.Patterns
{
	/// <summary>
	/// Complement of a pattern (right) in another (left).
	/// </summary>
	public class ComplementPattern : BinaryOperatorPattern
	{
		/// <summary>
		/// Complement of a pattern (right) in another (left).
		/// </summary>
		/// <param name="Left">Left pattern</param>
		/// <param name="Right">Right pattern</param>
		public ComplementPattern(ISparqlPattern Left, ISparqlPattern Right)
			: base(Left, Right)
		{
		}

		/// <summary>
		/// Searches for the pattern on information in a semantic cube.
		/// </summary>
		/// <param name="Cube">Semantic cube.</param>
		/// <param name="Variables">Script variables.</param>
		/// <param name="ExistingMatches">Existing matches.</param>
		/// <param name="Query">SPARQL-query being executed.</param>
		/// <returns>Matches.</returns>
		public override async Task<IEnumerable<Possibility>> Search(ISemanticCube Cube, Variables Variables,
			IEnumerable<Possibility> ExistingMatches, SparqlQuery Query)
		{
			ExistingMatches = await this.Left.Search(Cube, Variables, ExistingMatches, Query);
			if (ExistingMatches is null)
				return null;

			// MINUS evaluates the right pattern independently of the left solutions.
			IEnumerable<Possibility> RightMatches = await this.Right.Search(Cube, Variables, null, Query);
			if (RightMatches is null)
				return ExistingMatches;

			ChunkedList<Possibility> Result = null;

			foreach (Possibility P in ExistingMatches)
			{
				bool Remove = false;

				foreach (Possibility P2 in RightMatches)
				{
					if (HasCompatibleBindings(P, P2))
					{
						Remove = true;
						break;
					}
				}

				if (!Remove)
				{
					if (Result is null)
						Result = new ChunkedList<Possibility>();

					Result.Add(P);
				}
			}

			return Result;
		}

		private static bool HasCompatibleBindings(Possibility Left, Possibility Right)
		{
			bool Shared = false;

			while (!(Right is null))
			{
				ISemanticElement Value = Left.GetValue(Right.Name);
				if (!(Value is null) && !(Value is NullValue) &&
					!(Right.Value is null) && !(Right.Value is NullValue))
				{
					if (!Value.Equals(Right.Value))
						return false;

					Shared = true;
				}

				Right = Right.NextVariable;
			}

			return Shared;
		}
	}
}
