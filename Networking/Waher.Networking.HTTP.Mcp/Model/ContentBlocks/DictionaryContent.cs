using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.Mcp.Model.ContentBlocks
{
	/// <summary>
	/// Dictionary Content Block
	/// </summary>
	public class DictionaryContent : ContentBlock 
	{
		/// <summary>
		/// Dictionary Content Block
		/// </summary>
		public DictionaryContent()
			: base()
		{
		}

		/// <summary>
		/// What types the content block encodes.
		/// </summary>
		public override Type[] Encodes => new Type[] 
		{ 
			typeof(Dictionary<string, object?>)
		};

		/// <summary>
		/// If the content block is encoded as structured content.
		/// </summary>
		public override bool IsStructuredContent => true;

		/// <summary>
		/// Encodes a content block, given the content to encode and available
		/// annotations and meta-data.
		/// </summary>
		/// <param name="Content">Content to encode.</param>
		/// <returns>MCP-encoded content block.</returns>
		public override Task<Dictionary<string, object?>> Encode(object Content)
		{
			Dictionary<string, object?> Result = new Dictionary<string, object?>()
			{
				{ "type", "object" },
				{ "properties", Content }
			};

			this.Annotate(Result);

			return Task.FromResult(Result);
		}
	}
}
