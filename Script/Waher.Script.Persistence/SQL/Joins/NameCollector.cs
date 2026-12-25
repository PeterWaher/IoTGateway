using System.Collections.Generic;
using Waher.Script.Model;
using Waher.Script.Operators.Membership;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Collects the names used in a condition of a joined source.
	/// </summary>
	internal class NameCollector
	{
		private readonly Dictionary<string, VariableReference> names = new Dictionary<string, VariableReference>();
		private readonly Dictionary<string, JoinLeaf> sources = new Dictionary<string, JoinLeaf>();
		private readonly Dictionary<ScriptNode, bool> operands = new Dictionary<ScriptNode, bool>(NodeComparer.Instance);
		private readonly Dictionary<ScriptNode, bool> inSearch = new Dictionary<ScriptNode, bool>(NodeComparer.Instance);
		private readonly Dictionary<string, bool> namesInSearch = new Dictionary<string, bool>();
		private readonly JoinScope scope;
		private bool containsSearch = false;

		/// <summary>
		/// Collects the names used in a condition of a joined source.
		/// </summary>
		/// <param name="Node">Script</param>
		/// <param name="Scope">Defines the names of sources.</param>
		public NameCollector(ScriptNode Node, JoinScope Scope)
		{
			this.scope = Scope;

			this.Check(Node, out ScriptNode _, null);
			Node.ForAllChildNodes(this.Check, null, SearchMethod.TreeOrder);

			// If a search inside the script uses the name for itself, for instance as the name of a source, that is what
			// it means.

			foreach (string Name in this.namesInSearch.Keys)
				this.sources.Remove(Name);

			foreach (string Name in this.sources.Keys)
				this.names.Remove(Name);
		}

		/// <summary>
		/// Names that are not names of sources, with one of the references to each.
		/// </summary>
		public Dictionary<string, VariableReference> Names => this.names;

		/// <summary>
		/// Names of sources, and the sources they refer to.
		/// </summary>
		public Dictionary<string, JoinLeaf> Sources => this.sources;

		/// <summary>
		/// If the script contains a search, that can use the row in ways that cannot be foreseen.
		/// </summary>
		public bool ContainsSearch => this.containsSearch;

		private bool Check(ScriptNode Node, out ScriptNode NewNode, object State)
		{
			NewNode = null;

			if (Node is VariableReference Reference)
			{
				string Name = Reference.VariableName;
				bool InSearch = this.inSearch.ContainsKey(Node);

				if (this.operands.ContainsKey(Node))
				{
					JoinLeaf Source = this.scope.FindSource(Name);

					if (!(Source is null))
					{
						this.sources[Name] = Source;
						return true;
					}
				}

				if (InSearch)
					this.namesInSearch[Name] = true;
				else
					this.names[Name] = Reference;
			}
			else if (Node is NamedMember Member)
			{
				if (Member.Operand is VariableReference Operand)
					this.operands[Operand] = true;
			}
			else if (Node is IEvaluateAsync)
			{
				this.containsSearch = true;
				Node.ForAllChildNodes(this.AddToSearch, null, SearchMethod.TreeOrder);
			}

			return true;
		}

		private bool AddToSearch(ScriptNode Node, out ScriptNode NewNode, object State)
		{
			NewNode = null;

			if (!(Node is null))
				this.inSearch[Node] = true;

			return true;
		}
	}
}
