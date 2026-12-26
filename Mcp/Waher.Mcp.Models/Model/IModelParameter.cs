using System.Collections.Generic;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Interface for arguments and results described in a model.
	/// </summary>
	internal interface IModelParameter
	{
		/// <summary>
		/// A human-readable title.
		/// </summary>
		string Title { get; }

		/// <summary>
		/// A human-readable description.
		/// </summary>
		string Description { get; }

		/// <summary>
		/// Description, including the rules values have to follow, as Markdown.
		/// </summary>
		string MarkdownDescription { get; }

		/// <summary>
		/// Annotates the JSON schema shown to MCP clients.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		void Annotate(Dictionary<string, object?> Schema);
	}
}
