using System;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a multi-select input argument.
	/// </summary>
	public class MultiSelectArgument : Argument
	{
		/// <summary>
		/// Represents a multi-select input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public MultiSelectArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.MinItems = Xml.HasAttribute("minItems")
				? XML.Attribute(Xml, "minItems", 0)
				: (int?)null;

			this.MaxItems = Xml.HasAttribute("maxItems")
				? XML.Attribute(Xml, "maxItems", 0)
				: (int?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(Array);

		/// <summary>
		/// Minimum length of string value.
		/// </summary>
		public int? MinItems { get; }

		/// <summary>
		/// Maximum length of string value.
		/// </summary>
		public int? MaxItems { get; }

		/// <summary>
		/// If argument has a default value.
		/// </summary>
		public override bool HasDefaultValue => false;

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => null;

		/// <summary>
		/// Sets the value of the argument in a set of variables.
		/// </summary>
		public override void SetArgument(McpVariables Variables, object? Value)
		{
			if (Value is Array TypedValue)
				Variables[this.Name] = TypedValue;
			else
				Variables[this.Name] = new object?[] { Value };
		}
	}
}
