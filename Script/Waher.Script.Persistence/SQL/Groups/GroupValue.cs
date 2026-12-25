using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Groups
{
	/// <summary>
	/// Returns a value that all rows in a group have in common.
	/// </summary>
	internal class GroupValue : ScriptNode
	{
		private readonly ScriptNode node;
		private readonly int index;

		/// <summary>
		/// Returns a value that all rows in a group have in common.
		/// </summary>
		/// <param name="Node">Script that calculates the value for a row.</param>
		/// <param name="Index">Index of value, among the values rows are grouped by.</param>
		public GroupValue(ScriptNode Node, int Index)
			: base(Node.Start, Node.Length, Node.Expression)
		{
			this.node = Node;
			this.index = Index;
		}

		/// <summary>
		/// Calls the callback method for all child nodes.
		/// </summary>
		/// <param name="Callback">Callback method to call.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		/// <param name="Order">Order to traverse the nodes.</param>
		/// <returns>If the process was completed.</returns>
		public override bool ForAllChildNodes(ScriptNodeEventHandler Callback, object State, SearchMethod Order)
		{
			return true;
		}

		/// <summary>
		/// Evaluates the node, using the variables provided in the <paramref name="Variables"/> collection.
		/// This method should be used for nodes whose <see cref="ScriptNode.IsAsynchronous"/> is false.
		/// </summary>
		/// <param name="Variables">Variables collection.</param>
		/// <returns>Result.</returns>
		public override IElement Evaluate(Variables Variables)
		{
			if (Variables is ObjectProperties ObjectProperties &&
				ObjectProperties.Object is GroupObject GroupObject &&
				this.index < GroupObject.GroupByValues.Length)
			{
				return Expression.Encapsulate(GroupObject.GroupByValues[this.index]);
			}
			else
				return this.node.Evaluate(Variables);
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return "Group(" + base.ToString() + ")";
		}
	}
}
