using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Waher.Content.Markdown;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents the output of an MCP tool
	/// </summary>
	public class Output : IModelParameter
	{
		private readonly OutputProperty[] outputProperties;

		/// <summary>
		/// Represents the output of an MCP tool
		/// </summary>
		public Output()
		{
			this.outputProperties = Array.Empty<OutputProperty>();
			this.Title = string.Empty;
			this.Description = string.Empty;
		}

		/// <summary>
		/// Represents the output of an MCP tool
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public Output(XmlElement Xml)
		{
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
			this.outputProperties = OutputProperty.Parse(Xml, Xml2 => new OutputProperty(Xml2));
		}

		/// <summary>
		/// If there is no response
		/// </summary>
		public bool IsVoid => this.outputProperties.Length == 0;

		/// <summary>
		/// Title of response
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// Description of response.
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Properties of the response.
		/// </summary>
		public OutputProperty[] Properties => this.outputProperties;

		/// <summary>
		/// Gets the properties of the output.
		/// </summary>
		/// <param name="Variables">Variables</param>
		/// <param name="Properties">Parameters</param>
		public void GetProperties(McpVariables Variables, Dictionary<string, object?> Properties)
		{
			foreach (OutputProperty Property in this.outputProperties)
				Property.GetProperty(Variables, Properties);
		}

		string IModelParameter.MarkdownDescription
		{
			get
			{
				StringBuilder sb = new StringBuilder();

				sb.AppendLine(MarkdownDocument.Encode(this.Description));
				OutputProperty.AppendMarkdown(sb, this.outputProperties, string.Empty);

				return sb.ToString();
			}
		}

		void IModelParameter.Annotate(Dictionary<string, object?> Schema)
		{
			OutputProperty.AddSchemas(Schema, this.outputProperties);
		}
	}
}
