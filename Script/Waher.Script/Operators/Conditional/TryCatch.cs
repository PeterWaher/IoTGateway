using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;

namespace Waher.Script.Operators.Conditional
{
	/// <summary>
	/// Try-Catch operator.
	/// </summary>
	public class TryCatch : BinaryOperator
	{
		/// <summary>
		/// Try-Catch operator.
		/// </summary>
		/// <param name="Statement">Statement.</param>
		/// <param name="CatchStatement">Catch statement.</param>
		/// <param name="Start">Start position in script expression.</param>
		/// <param name="Length">Length of expression covered by node.</param>
		/// <param name="Expression">Expression containing script.</param>
		public TryCatch(ScriptNode Statement, ScriptNode CatchStatement, int Start, int Length, Expression Expression)
			: base(Statement, CatchStatement, Start, Length, Expression)
		{
		}

		/// <summary>
		/// Evaluates the node, using the variables provided in the <paramref name="Variables"/> collection.
		/// </summary>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Result.</returns>
		public override IElement Evaluate(Variables Variables)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack(); // Handling an exception uses much of the stack, and nodes can be nested.

            try
            {
                return this.left.Evaluate(Variables);
            }
            catch (Exception ex)
            {
                object Bak = Variables["Exception"];
				Variables["Exception"] = Log.UnnestException(ex);
				try
				{
                    return this.right.Evaluate(Variables);
                }
                finally
                {
                    if (Bak is null)
                        Variables.Remove("Exception");
                    else
                        Variables["Exception"] = Bak;
                }
            }
		}

		/// <summary>
		/// Evaluates the node, using the variables provided in the <paramref name="Variables"/> collection.
		/// </summary>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Result.</returns>
		public override async Task<IElement> EvaluateAsync(Variables Variables)
		{
			if (!this.isAsync)
				return this.Evaluate(Variables);

			try
			{
				return await this.left.EvaluateAsync(Variables);
			}
			catch (Exception ex)
			{
				object Bak = Variables["Exception"];
				Variables["Exception"] = Log.UnnestException(ex);
				try
				{
					return await this.right.EvaluateAsync(Variables);
				}
				finally
				{
					if (Bak is null)
						Variables.Remove("Exception");
					else
						Variables["Exception"] = Bak;
				}
			}
		}
	}
}
