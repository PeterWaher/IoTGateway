using System.Threading.Tasks;
using Waher.Script.Model;

namespace Waher.Mcp.Publish.Validation
{
	/// <summary>
	/// Abstract base class for script authenticators
	/// </summary>
	public abstract class ScriptAuthenticator
	{
		/// <summary>
		/// If script is valid
		/// </summary>
		public abstract bool Valid { get; }

		/// <summary>
		/// Any error message
		/// </summary>
		public abstract string? Message { get; }

		/// <summary>
		/// Processes a script node.
		/// </summary>
		/// <param name="Node">Script node.</param>
		/// <param name="NewNode">If the node should be replaced by a new node.</param>
		/// <param name="State">State object.</param>
		/// <returns>If processing should continue.</returns>
		public abstract bool Process(ScriptNode Node, out ScriptNode? NewNode, object State);

		/// <summary>
		/// Analyzes the full contents.
		/// </summary>
		/// <param name="Contents">Contents.</param>
		public virtual Task AnalyzeContents(string Contents)
		{
			return Task.CompletedTask;
		}
	}
}
