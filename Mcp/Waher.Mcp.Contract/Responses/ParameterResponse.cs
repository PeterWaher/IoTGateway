using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.XMPP.Contracts;

namespace Waher.Mcp.Contract.Responses
{
	/// <summary>
	/// Response to an MCP request returning a parameter.
	/// </summary>
	public class ParameterResponse : DescriptionsResponse
	{
		/// <summary>
		/// Response to an MCP request returning a parameter.
		/// </summary>
		/// <param name="Message">Message associated with the response.</param>
		public ParameterResponse(string Message)
			: base(Message)
		{
			this.Name = null;
			this.Guide = null;
			this.Expression = null;
			this.Protection = null;
		}

		/// <summary>
		/// Response to an MCP request returning a parameter.
		/// </summary>
		/// <param name="Name">Name of the parameter.</param>
		/// <param name="Guide">Guide text for the input field, when it lacks a value.</param>
		/// <param name="Expression">Optional script expression to use to validate the 
		/// input field. Script use common operators and constant syntax, and can 
		/// reference other parameters in the contract by their names.</param>
		/// <param name="Protection">Protection level of parameter.</param>
		/// <param name="Descriptions">Localized descriptions</param>
		/// <param name="TextType">If the descriptions are Markdown, or XML.</param>
		/// <param name="Message">Message associated with the response.</param>
		public ParameterResponse(string Name, string Guide, string Expression, 
			ProtectionLevel Protection, string[] Descriptions, TextType TextType, 
			string Message)
			: base(Descriptions, TextType, Message)
		{
			this.Name = Name;
			this.Guide = Guide;
			this.Expression = Expression;
			this.Protection = Protection;
		}

		/// <summary>
		/// Name of the parameter.
		/// </summary>
		[McpStringParameter("Name", "Name of the parameter.")]
		public string? Name { get; set; }

		/// <summary>
		/// Guide text for the input field, when it lacks a value.
		/// </summary>
		[McpStringParameter("Guide", "Guide text for the input field, when it lacks a value.")]
		public string? Guide { get; set; }

		/// <summary>
		/// Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.
		/// </summary>
		[McpStringParameter("Expression", "Optional script expression to use to validate the input field. Script use common operators and constant syntax, and can reference other parameters in the contract by their names.")]
		public string? Expression { get; set; }

		/// <summary>
		/// Protection level of parameter.
		/// </summary>
		[McpStringParameter("Protection", "Protection level of parameter.")]
		[McpEnumValue(ProtectionLevel.Normal, "Normal parameter. Values are encoded as-is into the contract.")]
		[McpEnumValue(ProtectionLevel.Encrypted, "Encrypted parameter. Values are encoded in encrypted form into the contract.")]
		[McpEnumValue(ProtectionLevel.Transient, "Transient parameter. Values are not encoded into the contract. They are delivered outside the scope of the contract. GUIDs are encoded instead of contract values.")]
		public ProtectionLevel? Protection { get; set; }

		/// <summary>
		/// Optional predefined value of the parameter.
		/// </summary>
		[McpStringParameter("Value", "Optional predefined value of the parameter.")]
		public object? Value { get; set; }

		/// <summary>
		/// Optional regular expression used to validate the value of the parameter.
		/// </summary>
		[McpStringParameter("RegEx", "Optional regular expression used to validate the value of the parameter.")]
		public string? RegEx { get; set; }

		/// <summary>
		/// Optional minimum value of the parameter.
		/// </summary>
		[McpStringParameter("Minimum Value", "Optional minimum value of the parameter.")]
		public object? Min { get; set; }

		/// <summary>
		/// If the optional minimum value of the parameter is included in the valid range.
		/// </summary>
		[McpStringParameter("Minimum Value Included", "If the optional minimum value of the parameter is included in the valid range.")]
		public bool? MinIncluded { get; set; }

		/// <summary>
		/// Optional maximum value of the parameter.
		/// </summary>
		[McpStringParameter("Maximum Value", "Optional maximum value of the parameter.")]
		public object? Max { get; set; }

		/// <summary>
		/// If the optional maximum value of the parameter is included in the valid range.
		/// </summary>
		[McpStringParameter("Maximum Value", "If the optional maximum value of the parameter is included in the valid range.")]
		public bool? MaxIncluded { get; set; }

		/// <summary>
		/// Optional minimum length of the value of the parameter.
		/// </summary>
		[McpIntegerParameter("Minimum Length", "Optional minimum length of the value of the parameter.")]
		public int? MinLength { get; set; }

		/// <summary>
		/// Optional maximum length of the value of the parameter.
		/// </summary>
		[McpIntegerParameter("Maximum Length", "Optional maximum length of the value of the parameter.")]
		public int? MaxLength { get; set; }
	}
}
