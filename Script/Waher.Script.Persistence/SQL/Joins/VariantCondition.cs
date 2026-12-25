using System.Threading.Tasks;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition using names of columns that several sources have. The condition has to be fulfilled for each one of the
	/// sources that has an object in the row. This class represents the condition for one of the sources.
	/// </summary>
	internal class VariantCondition : JoinCondition
	{
		private readonly JoinCondition condition;
		private readonly JoinLeaf source;
		private readonly long sources;
		private readonly bool isFirst;
		private long references;

		/// <summary>
		/// Condition using names of columns that several sources have. The condition has to be fulfilled for each one of the
		/// sources that has an object in the row. This class represents the condition for one of the sources.
		/// </summary>
		/// <param name="Condition">Condition for the source.</param>
		/// <param name="Source">Source</param>
		/// <param name="Sources">All sources having the columns, one bit per source.</param>
		/// <param name="IsFirst">If it is the first of the sources. Its condition is also used if none of the sources has an
		/// object in the row.</param>
		public VariantCondition(JoinCondition Condition, JoinLeaf Source, long Sources, bool IsFirst)
		{
			this.condition = Condition;
			this.source = Source;
			this.sources = Sources;
			this.isFirst = IsFirst;
			this.references = Condition.References | Source.Mask | (IsFirst ? Sources : 0);
		}

		/// <inheritdoc/>
		public override long References => this.references;

		/// <inheritdoc/>
		public override void SetOptional(long Optional)
		{
			this.condition.SetOptional(Optional);
			this.references = this.condition.References | this.source.Mask;

			if (this.isFirst && (this.sources & Optional) == this.sources)
				this.references |= this.sources;
		}

		/// <inheritdoc/>
		public override Task<bool?> Evaluate(JoinRow Row)
		{
			if (Row.IsPresent(this.source) || (this.isFirst && (Row.Present & this.sources) == 0))
				return this.condition.Evaluate(Row);
			else
				return True;
		}

		/// <inheritdoc/>
		public override Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, bool Negated)
		{
			if (Negated)
				return base.Preselect(Row, Source, Negated);
			else if (Source == this.source || Row.IsPresent(this.source))
				return this.condition.Preselect(Row, Source, Negated);
			else if (!Row.IsBound(this.source.Mask))
				return Task.FromResult(Preselection.Any);
			else if (!this.isFirst || (Row.Present & this.sources) != 0 || (Source.Mask & this.sources) != 0)
				return Task.FromResult(Preselection.All);
			else if (Row.IsBound(this.sources))
				return this.condition.Preselect(Row, Source, Negated);
			else
				return Task.FromResult(Preselection.Any);
		}
	}
}
