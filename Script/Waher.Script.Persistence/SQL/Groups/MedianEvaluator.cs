using Waher.Runtime.Collections;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Functions.Vectors;
using Waher.Script.Model;
using Waher.Script.Operators.Vectors;

namespace Waher.Script.Persistence.SQL.Groups
{
	/// <summary>
	/// Calculates the median of the values in a group.
	/// </summary>
	internal class MedianEvaluator : UnaryIterativeEvaluator
	{
		private readonly ChunkedList<IElement> elements = new ChunkedList<IElement>();
		private readonly Median median;

		/// <summary>
		/// Calculates the median of the values in a group.
		/// </summary>
		/// <param name="Median">Median function.</param>
		public MedianEvaluator(Median Median)
			: base(Median.Argument)
		{
			this.median = Median;
		}

		/// <summary>
		/// Restarts the evaluator.
		/// </summary>
		public override void RestartEvaluator()
		{
			this.elements.Clear();
		}

		/// <summary>
		/// Aggregates one new element.
		/// </summary>
		/// <param name="Element">Element.</param>
		public override void AggregateElement(IElement Element)
		{
			this.elements.Add(Element);
		}

		/// <summary>
		/// Gets the aggregated result.
		/// </summary>
		public override IElement GetAggregatedResult()
		{
			return this.median.Evaluate(VectorDefinition.Encapsulate(this.elements.ToArray(), false, this.median), null);
		}
	}
}
