using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning a list of explicit party definitions.
	/// </summary>
	public class PartiesResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning a list of explicit party definitions.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public PartiesResponse(string Message)
			: base(false, Message)
		{
			this.Parties = null;
		}

		/// <summary>
		/// Response to an MCP request returning a list of explicit party definitions.
		/// </summary>
		/// <param name="Parties">Explicit party definitions in contract.</param>
		/// <param name="Message">Message associated with the response.</param>
		public PartiesResponse(Party[] Parties, string Message)
			: base(true, Message)
		{
			this.Parties = Parties;
		}

		/// <summary>
		/// Explicit party definitions in contract.
		/// </summary>
		[McpParameter("Parties", "Explicit party definitions in contract.")]
		public Party[]? Parties { get; set; }
	}
}
