using System;
using System.Threading.Tasks;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;
using Waher.Script.Objects;

namespace Waher.Script.FullTextSearch.Functions
{
	/// <summary>
	/// Reindexes the full-text-search index defined by `Index`, or all indices, if no index is provided.
	/// </summary>
	public class ReindexFts : FunctionMultiVariate
	{
		/// <summary>
		/// Reindexes all full-text-search indices.
		/// </summary>
		/// <param name="Start">Start position in script expression.</param>
		/// <param name="Length">Length of expression covered by node.</param>
		/// <param name="Expression">Expression.</param>
		public ReindexFts(int Start, int Length, Expression Expression)
			: base(Array.Empty<ScriptNode>(), argumentTypes0, Start, Length, Expression)
		{
		}

		/// <summary>
		/// Reindexes the full-text-search index defined by `Index`.
		/// </summary>
		/// <param name="IndexCollection">Name of index collection.</param>
		/// <param name="Start">Start position in script expression.</param>
		/// <param name="Length">Length of expression covered by node.</param>
		/// <param name="Expression">Expression.</param>
		public ReindexFts(ScriptNode IndexCollection, int Start, int Length, Expression Expression)
			: base(new ScriptNode[] { IndexCollection }, argumentTypes1Scalar, Start, Length, Expression)
		{
		}

		/// <summary>
		/// Name of the function
		/// </summary>
		public override string FunctionName => nameof(ReindexFts);

		/// <summary>
		/// Default Argument names
		/// </summary>
		public override string[] DefaultArgumentNames => new string[] { "Index" };

		/// <summary>
		/// If the node (or its decendants) include asynchronous evaluation. Asynchronous nodes should be evaluated using
		/// <see cref="ScriptNode.EvaluateAsync(Variables)"/>.
		/// </summary>
		public override bool IsAsynchronous => true;

		/// <summary>
		/// Evaluates the function.
		/// </summary>
		/// <param name="Arguments">Function arguments.</param>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Function result.</returns>
		public override IElement Evaluate(IElement[] Arguments, Variables Variables)
		{
			return this.EvaluateAsync(Arguments, Variables).Result;
		}

		/// <summary>
		/// Evaluates the function.
		/// </summary>
		/// <param name="Arguments">Function arguments.</param>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Function result.</returns>
		public override async Task<IElement> EvaluateAsync(IElement[] Arguments, Variables Variables)
		{
			long NrObjects;

			if (Arguments.Length == 0)
				NrObjects = await Waher.Persistence.FullTextSearch.Search.ReindexCollections();
			else
				NrObjects = await Waher.Persistence.FullTextSearch.Search.ReindexCollection(ToString(Arguments[0]));

			return new DoubleNumber(NrObjects);
		}
	}
}
