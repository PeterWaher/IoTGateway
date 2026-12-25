using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Compares script nodes by reference. Nodes representing the same script are not considered equal.
	/// </summary>
	internal class NodeComparer : IEqualityComparer<ScriptNode>
	{
		/// <summary>
		/// Instance of comparer.
		/// </summary>
		public static readonly NodeComparer Instance = new NodeComparer();

		/// <summary>
		/// Checks if two references refer to the same node.
		/// </summary>
		/// <param name="x">Node 1</param>
		/// <param name="y">Node 2</param>
		/// <returns>If they are the same node.</returns>
		public bool Equals(ScriptNode x, ScriptNode y) => ReferenceEquals(x, y);

		/// <summary>
		/// Gets a hash code for a node.
		/// </summary>
		/// <param name="Node">Node</param>
		/// <returns>Hash code</returns>
		public int GetHashCode(ScriptNode Node) => RuntimeHelpers.GetHashCode(Node);
	}
}
