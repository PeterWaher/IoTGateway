using System;
using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents an Boolean-valued input argument.
	/// </summary>
	public class BooleanArgument : Argument
	{
		/// <summary>
		/// Represents an Boolean-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public BooleanArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Default = Xml.HasAttribute("default") 
				? XML.Attribute(Xml, "default", false)
				: (bool?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(bool);

		/// <summary>
		/// Default value.
		/// </summary>
		public bool? Default { get; }

		/// <summary>
		/// If argument has a default value.
		/// </summary>
		public override bool HasDefaultValue => this.Default.HasValue;

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => this.Default;

		/// <summary>
		/// Sets the value of the argument in a set of variables.
		/// </summary>
		public override void SetArgument(McpVariables Variables, object? Value)
		{
			if (Value is bool TypedValue)
				Variables[this.Name] = TypedValue;
			else
				throw new ArgumentException("Invalid Boolean value.", this.Name);
		}
	}
}
