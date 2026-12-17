using System.Collections.Generic;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Defines a property in structured output.
	/// </summary>
	public class OutputProperty
	{
		/// <summary>
		/// Defines a property in structured output.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public OutputProperty(XmlElement Xml)
		{
			this.Name = XML.Attribute(Xml, "name");
			this.Optional = XML.Attribute(Xml, "optional", false);
			this.Variable = XML.Attribute(Xml, "variable");
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
		}

		/// <summary>
		/// Name of property
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// If output is optional
		/// </summary>
		public bool Optional { get; }

		/// <summary>
		/// Variable containing value, if defined.
		/// </summary>
		public string Variable { get; }

		/// <summary>
		/// Title of property
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// Description of property
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Gets the value of the property.
		/// </summary>
		/// <param name="Variables">Variables</param>
		/// <param name="Parameters">Parameters</param>
		public void GetProperty(McpVariables Variables, Dictionary<string, object?> Parameters)
		{
			if (!string.IsNullOrEmpty(this.Variable) &&
				Variables.TryGetVariable(this.Variable, out Variable v))
			{
				Parameters[this.Name] = v.ValueObject;
			}
		}
	}
}
