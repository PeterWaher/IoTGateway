using System;
using Waher.Content;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.XMPP.Contracts;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning a list of properties defined in a contract
	/// header.
	/// </summary>
	public class ContractHeaderResponse : GenericResponse
	{
		/// <summary>
		/// Response to an MCP request returning a list of properties defined in a contract
		/// header.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public ContractHeaderResponse(string Message)
			: base(false, Message)
		{
			this.Visibility = null;
			this.CanActAsTemplate = null;
			this.Duration = null;
			this.ArchiveRequired = null;
			this.ArchiveOptional = null;
			this.SignAfter = null;
			this.SignBefore = null;
		}

		/// <summary>
		/// Response to an MCP request returning a list of properties defined in a contract
		/// header.
		/// </summary>
		/// <param name="Contract">Contract reference.</param>
		/// <param name="Message">Message associated with the response.</param>
		public ContractHeaderResponse(Networking.XMPP.Contracts.Contract Contract,
			string Message)
			: base(true, Message)
		{
			this.Visibility = Contract.Visibility;
			this.CanActAsTemplate = Contract.CanActAsTemplate;
			this.Duration = Contract.Duration;
			this.ArchiveRequired = Contract.ArchiveRequired;
			this.ArchiveOptional = Contract.ArchiveOptional;
			this.SignAfter = Contract.SignAfter;
			this.SignBefore = Contract.SignBefore;
		}

		/// <summary>
		/// Visibility of contract.
		/// </summary>
		[McpParameter("Visibility", "Visibility of contract.")]
		[McpEnumValue(ContractVisibility.CreatorAndParts, "Only the creator and its parties can see the contract.")]
		[McpEnumValue(ContractVisibility.DomainAndParts, "Only users connected to the same domain as the contract, and the parties of the contract, can see the contract.")]
		[McpEnumValue(ContractVisibility.Public, "Everyone can see the contract, if they have the identifier. The contract is not searchable.")]
		[McpEnumValue(ContractVisibility.PublicSearchable, "Everyone can see the contract, and the contract is searchable.")]
		public ContractVisibility? Visibility { get; set; }

		/// <summary>
		/// If the contract can act as a template for other contracts.
		/// </summary>
		[McpParameter("Can act as Template", "If the contract can act as a template for other contracts.")]
		public bool? CanActAsTemplate { get; set; }

		/// <summary>
		/// Duration of the contract, counted from the time it gets signed and legally binding.
		/// </summary>
		[McpParameter("Duration", "Duration of the contract, counted from the time it gets signed and legally binding.")]
		public Duration? Duration { get; set; }

		/// <summary>
		/// The time the contract is archived, once its duration elapses.
		/// </summary>
		[McpParameter("Required Archiving Time", "The time the contract is archived, once its duration elapses.")]
		public Duration? ArchiveRequired { get; set; }

		/// <summary>
		/// Any additional time the contract is archived, once its required archiving time elapses. During this time, the contract can be deleted.
		/// </summary>
		[McpParameter("Optional Archiving Time", "Any additional time the contract is archived, once its required archiving time elapses. During this time, the contract can be deleted.")]
		public Duration? ArchiveOptional { get; set; }

		/// <summary>
		/// Signatures may only be received after this point in time (in UTC), if defined.
		/// </summary>
		[McpParameter("Sign After", "Signatures may only be received after this point in time (in UTC), if defined.")]
		public DateTime? SignAfter { get; set; }

		/// <summary>
		/// Signatures may only be received until this point in time (in UTC), if defined.
		/// </summary>
		[McpParameter("Sign Before", "Signatures may only be received until this point in time (in UTC), if defined.")]
		public DateTime? SignBefore { get; set; }
	}
}
