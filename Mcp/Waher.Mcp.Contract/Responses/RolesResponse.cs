using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning a list of role names.
	/// </summary>
	public class RolesResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning a list of role names.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public RolesResponse(string Message)
			: base(false, Message)
		{
			this.Roles = null;
		}

		/// <summary>
		/// Response to an MCP request returning a list of role names.
		/// </summary>
		/// <param name="Roles">Role names in contract.</param>
		/// <param name="Message">Message associated with the response.</param>
		public RolesResponse(string[] Roles, string Message)
			: base(true, Message)
		{
			this.Roles = Roles;
		}


		/// <summary>
		/// Name of the role.
		/// </summary>
		[McpParameter("Roles", "Role names in contract.")]
		public string[]? Roles { get; set; }
	}
}
