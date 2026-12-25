using System;
using System.Collections.Generic;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Groups
{
	/// <summary>
	/// Represents a collection of objects grouped together useing a GROUP BY construct.
	/// </summary>
	public class GroupObject : INamedValues
	{
		private readonly object[] groupByValues;
		private readonly IElement[] aggregates;
		private readonly Variables variables;
		private readonly Dictionary<string, object> groupedValues = new Dictionary<string, object>();
		private readonly int groupCount;

		/// <summary>
		/// Represents a collection of objects grouped together useing a GROUP BY construct.
		/// </summary>
		/// <param name="GroupByValues">Grouped values that are constant in the group.</param>
		/// <param name="Aggregates">Aggregates that are calculated for the group.</param>
		/// <param name="GroupNames">Names of the grouped values.</param>
		/// <param name="Variables">Current set of variables.</param>
		public GroupObject(object[] GroupByValues, IElement[] Aggregates,
			ScriptNode[] GroupNames, Variables Variables)
		{
			this.variables = Variables;
			this.groupByValues = GroupByValues;
			this.aggregates = Aggregates;

			int i;

			this.groupCount = GroupNames.Length;
			if (GroupByValues.Length != this.groupCount)
				throw new ArgumentException("Length mismatch.", nameof(GroupByValues));

			string Name;
			ScriptNode Node;
			IElement E;

			for (i = 0; i < this.groupCount; i++)
			{
				Node = GroupNames[i];
				if (Node is null)
					continue;

				if (Node is VariableReference Ref)
					Name = Ref.VariableName;
				else
				{
					E = Node.Evaluate(Variables);	// TODO: Async
					Name = ScriptNode.ToString(E);
				}

				if (!string.IsNullOrEmpty(Name))
					this.groupedValues[Name] = GroupByValues[i];
			}
		}

		/// <summary>
		/// Access to grouped properties.
		/// </summary>
		/// <param name="Name">Named property</param>
		/// <returns>Property value.</returns>
		public object this[string Name]
		{
			get
			{
				return this.TryGetValue(Name, out object Value) ? Value : null;
			}

			set
			{
				this.groupedValues[Name] = value;
			}
		}

		private bool TryGetValue(string Name, out object Value)
		{
			if (this.groupedValues.TryGetValue(Name, out Value))
				return true;
			else if (this.variables.TryGetVariable(Name, out Variable v))
			{
				Value = v.ValueObject;
				return true;
			}
			else
				return false;
		}

		/// <inheritdoc/>
		bool INamedValues.TryGetValue(string Name, out object Value)
		{
			return this.TryGetValue(Name, out Value);
		}

		/// <summary>
		/// Aggregates calculated for the group.
		/// </summary>
		public IElement[] Aggregates => this.aggregates;

		/// <summary>
		/// Row, if the object only adds calculated columns to it. Null if the object represents a group.
		/// </summary>
		internal object Row
		{
			get;
			set;
		}

		/// <summary>
		/// Values that all objects in the group have in common.
		/// </summary>
		internal object[] GroupByValues => this.groupByValues;
	}
}
