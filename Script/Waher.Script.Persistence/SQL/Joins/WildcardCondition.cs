using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Operators.Comparisons;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Condition that requires the text in a column of the object database to match a text with wildcards (%).
	/// </summary>
	internal class WildcardCondition : JoinCondition
	{
		private readonly ColumnOperand column;
		private readonly JoinOperand pattern;
		private readonly ScriptNode node;
		private string lastPattern = null;
		private Regex lastRegex = null;
		private Regex lastRegexIgnoreCase = null;

		/// <summary>
		/// Condition that requires the text in a column of the object database to match a text with wildcards (%).
		/// </summary>
		/// <param name="Column">Column</param>
		/// <param name="Pattern">Text with wildcards.</param>
		/// <param name="Node">Script node containing the condition.</param>
		public WildcardCondition(ColumnOperand Column, JoinOperand Pattern, ScriptNode Node)
		{
			this.column = Column;
			this.pattern = Pattern;
			this.node = Node;
		}

		/// <inheritdoc/>
		public override long References => this.column.References | this.pattern.References;

		/// <inheritdoc/>
		public override async Task<bool?> Evaluate(JoinRow Row)
		{
			if (!this.column.TryGetValue(Row, out object Value))
				return null;

			if (Value is IElement Element)
				Value = Element.AssociatedObjectValue;

			if (Value is null || !(await this.pattern.Evaluate(Row) is StringValue Pattern))
				return null;

			string Text;
			bool IgnoreCase = false;

			if (Value is CaseInsensitiveString CaseInsensitive)
			{
				Text = CaseInsensitive.Value;
				IgnoreCase = true;
			}
			else
				Text = Value as string ?? Value.ToString();

			if (Text is null)
				return null;

			Match M = this.GetRegex(Pattern.Value, IgnoreCase).Match(Text);

			return M.Success && M.Index == 0 && M.Length == Text.Length;
		}

		private Regex GetRegex(string Pattern, bool IgnoreCase)
		{
			if (this.lastPattern != Pattern)
			{
				this.lastPattern = Pattern;
				this.lastRegex = null;
				this.lastRegexIgnoreCase = null;
			}

			if (IgnoreCase)
			{
				if (this.lastRegexIgnoreCase is null)
				{
					this.lastRegexIgnoreCase = new Regex(Database.WildcardToRegex(Pattern, "%"),
						RegexOptions.Singleline | RegexOptions.IgnoreCase);
				}

				return this.lastRegexIgnoreCase;
			}
			else
			{
				if (this.lastRegex is null)
					this.lastRegex = new Regex(Database.WildcardToRegex(Pattern, "%"), RegexOptions.Singleline);

				return this.lastRegex;
			}
		}

		/// <inheritdoc/>
		public override async Task<Preselection> Preselect(JoinRow Row, JoinLeaf Source, bool Negated)
		{
			if (this.column.Source != Source || !Row.IsBound(this.pattern.References))
				return await base.Preselect(Row, Source, Negated);

			if (!(await this.pattern.Evaluate(Row) is StringValue Pattern))
				return Preselection.None;

			if (!this.column.IsStored || this.column.IsObjectId)
				return Preselection.Any;

			int Start = this.node.Start;
			int Length = this.node.Length;
			Expression Expression = this.node.Expression;
			ScriptNode Left = new VariableReference(this.column.Name, Start, Length, Expression);
			ScriptNode Right = new ConstantElement(new StringValue(Pattern.Value), Start, Length, Expression);
			ScriptNode Filter;

			if (Negated)
				Filter = new NotLike(Left, Right, Start, Length, Expression);
			else
				Filter = new Like(Left, Right, Start, Length, Expression);

			return new Preselection(Filter, false, false);
		}
	}
}
