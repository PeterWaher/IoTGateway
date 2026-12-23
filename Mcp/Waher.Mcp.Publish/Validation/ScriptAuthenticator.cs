using System;
using System.Threading.Tasks;
using Waher.Script;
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
		/// Describes what in the contents can run script that is not known when the contents
		/// are published, or null, if there is no such thing.
		/// </summary>
		public virtual string? UnknownScript => null;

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
		/// <param name="Contents">Contents, without script that has already been processed.</param>
		/// <param name="HasScript">If script has already been processed.</param>
		/// <returns>Script found in the contents, that remains to be processed.</returns>
		public virtual Task<Expression[]> AnalyzeContents(string Contents, bool HasScript)
		{
			return Task.FromResult(Array.Empty<Expression>());
		}
	}
}
