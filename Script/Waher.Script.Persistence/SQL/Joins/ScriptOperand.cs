using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// An operand defined by script.
	/// </summary>
	internal class ScriptOperand : JoinOperand
	{
		private readonly ScriptNode node;
		private readonly Dictionary<string, JoinName> names;
		private readonly JoinPart scope;
		private readonly long references;

		/// <summary>
		/// An operand defined by script.
		/// </summary>
		/// <param name="Node">Script</param>
		/// <param name="Names">Names used in the script, and what they refer to.</param>
		/// <param name="Scope">Part of the joined source the script belongs to.</param>
		/// <param name="References">Sources needed to evaluate the script, one bit per source.</param>
		public ScriptOperand(ScriptNode Node, Dictionary<string, JoinName> Names, JoinPart Scope, long References)
		{
			this.node = Node;
			this.names = Names;
			this.scope = Scope;
			this.references = References;
		}

		/// <inheritdoc/>
		public override long References => this.references;

		/// <inheritdoc/>
		public override async Task<IElement> Evaluate(JoinRow Row)
		{
			Row.SetNames(this.names, this.scope);

			try
			{
				if (this.node.IsAsynchronous)
					return await this.node.EvaluateAsync(Row);
				else
					return this.node.Evaluate(Row);
			}
			catch (ScriptAbortedException)
			{
				throw;
			}
			catch (Exception)
			{
				return null;
			}
		}
	}
}
