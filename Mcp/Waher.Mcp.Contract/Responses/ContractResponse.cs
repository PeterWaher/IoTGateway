using System.Text;
using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Publish.Contract
{
	/// <summary>
	/// Response to an MCP request returning a Contract ID.
	/// </summary>
	public class ContractResponse : XmlResponse
	{
		/// <summary>
		/// Response to an MCP request returning a Contract ID.
		/// </summary>
		/// <param name="Success">Indicates if the operation was successful.</param>
		/// <param name="Message">Message associated with the response.</param>
		public ContractResponse(bool Success, string Message)
			: base(Success, Message)
		{
			this.ContractId = null;
		}

		/// <summary>
		/// Response to an MCP request returning a Contract ID.
		/// </summary>
		/// <param name="Contract">Contract to return.</param>
		/// <param name="Message">Message associated with the response.</param>
		public ContractResponse(Networking.XMPP.Contracts.Contract Contract, string Message)
			: base(ToXml(Contract), Message)
		{
			this.ContractId = Contract.ContractId;
		}

		/// <summary>
		/// Converts a Contract to XML
		/// </summary>
		/// <param name="Contract">Contract to return.</param>
		/// <returns>XML representation of contract.</returns>
		public static string ToXml(Networking.XMPP.Contracts.Contract Contract)
		{
			StringBuilder Xml = new StringBuilder();
			Contract.Serialize(Xml, true, true, true, true, true, true, true);
			return Xml.ToString();
		}

		/// <summary>
		/// Contract ID response.
		/// </summary>
		[McpParameter("ContractId", "Contract Identifier.")]
		public string? ContractId { get; set; }
	}
}
