using Waher.Mcp.Contract;
using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Contract.Contract
{
	/// <summary>
	/// Response to an MCP request returning a role.
	/// </summary>
	public class RoleResponse : DescriptionsResponse
	{
		/// <summary>
		/// Response to an MCP request returning a role.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public RoleResponse(string Message)
			: base(Message)
		{
			this.Name = null;
			this.MinCount = null;
			this.MaxCount = null;
			this.CanRevoke = null;
		}

		/// <summary>
		/// Response to an MCP request returning a role.
		/// </summary>
		/// <param name="Name">Name of the role.</param>
		/// <param name="MinCount">Minimum number of signatures required for this role for 
		/// the contract to be legally binding.</param>
		/// <param name="MaxCount">Maximum number of signatures required for this role for 
		/// the contract to be legally binding. Must be larger or equal to the minimum count.</param>
		/// <param name="CanRevoke">If parties signing under this role are allowed to 
		/// revoke their signatures once the contract has been signed.</param>
		/// <param name="Descriptions">Localized descriptions</param>
		/// <param name="TextType">If the descriptions are Markdown, or XML.</param>
		/// <param name="Message">Message associated with the response.</param>
		public RoleResponse(string Name, int MinCount, int MaxCount, bool CanRevoke,
			string[] Descriptions, TextType TextType, string Message)
			: base(Descriptions, TextType, Message)
		{
			this.Name = Name;
			this.MinCount = MinCount;
			this.MaxCount = MaxCount;
			this.CanRevoke = CanRevoke;
		}


		/// <summary>
		/// Name of the role.
		/// </summary>
		[McpStringParameter("Name", "Name of the role.")]
		public string? Name { get; set; }

		/// <summary>
		/// Smallest amount of signatures of this role required for a legally binding contract.
		/// </summary>
		[McpIntegerParameter("Minimum Count", "Minimum number of signatures required for this role for the contract to be legally binding.", 1, null)]
		public int? MinCount { get; set; }

		/// <summary>
		/// Largest amount of signatures of this role required for a legally binding contract.
		/// </summary>
		[McpIntegerParameter("Maximum Count", "Maximum number of signatures required for this role for the contract to be legally binding. Must be larger or equal to the minimum count.", 1, null)]
		public int? MaxCount { get; set; }

		/// <summary>
		/// If parts having this role, can revoke their signature, once signed.
		/// </summary>
		[McpParameter("Can Revoke", "If parties signing under this role are allowed to revoke their signatures once the contract has been signed.")]
		public bool? CanRevoke { get; set; }
	}
}
