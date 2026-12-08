using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract
{
	/// <summary>
	/// Contains information about a party in a contract.
	/// </summary>
	public class Party
	{
		/// <summary>
		/// Contains information about a party in a contract.
		/// </summary>
		/// <param name="Role">Name of role.</param>
		/// <param name="LegalId">Legal Identifier of party, without the iotid URI 
		/// scheme prefix.</param>
		public Party(string Role, string LegalId)
		{
			this.Role = Role;
			this.LegalId = LegalId;
		}

		/// <summary>
		/// Name of role.
		/// </summary>
		[McpStringParameter("Role", "Name of role.")]
		public string Role { get; set; }

		/// <summary>
		/// Legal Identifier of party, without the iotid URI scheme prefix.
		/// </summary>
		[McpStringParameter("Legal ID", "Legal Identifier of party, without the " +
			"iotid URI scheme prefix.")]
		public string LegalId { get; set; }
	}
}
