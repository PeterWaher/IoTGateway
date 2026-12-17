using System;
using System.Collections.Generic;
using System.Xml;
using Waher.Content.Xml;
using Waher.Runtime.Collections;
using Waher.Script;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents the output of an MCP tool
	/// </summary>
	public class Output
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
			this.IsVoid = true;
		}

		/// <summary>
		/// Represents the output of an MCP tool
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public Output(XmlElement Xml)
		{
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
			this.IsVoid = false;

			ChunkedList<OutputProperty> Properties = new ChunkedList<OutputProperty>();

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				if (E.LocalName == "Property")
					Properties.Add(new OutputProperty(E));
			}

			this.outputProperties = Properties.ToArray();
		}

		/// <summary>
		/// If there is not response
		/// </summary>
		public bool IsVoid { get; }

		/// <summary>
		/// Title of response
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// Description of response.
		/// </summary>
		public string Description { get; }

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
	}
}
