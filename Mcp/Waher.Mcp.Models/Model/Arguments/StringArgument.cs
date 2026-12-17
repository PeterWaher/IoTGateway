using System;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a String-valued input argument.
	/// </summary>
	public class StringArgument : Argument
	{
		/// <summary>
		/// Represents a String-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public StringArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Default = Xml.HasAttribute("default") 
				? XML.Attribute(Xml, "default")
				: (string?)null;

			this.Pattern = Xml.HasAttribute("pattern")
				? XML.Attribute(Xml, "pattern")
				: (string?)null;

			this.MinLength = Xml.HasAttribute("minLength")
				? XML.Attribute(Xml, "minLength", 0)
				: (int?)null;

			this.MaxLength = Xml.HasAttribute("maxLength")
				? XML.Attribute(Xml, "maxLength", 0)
				: (int?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(string);

		/// <summary>
		/// Default value.
		/// </summary>
		public string? Default { get; }

		/// <summary>
		/// Regular expression pattern.
		/// </summary>
		public string? Pattern { get; }

		/// <summary>
		/// Minimum length of string value.
		/// </summary>
		public int? MinLength { get; }

		/// <summary>
		/// Maximum length of string value.
		/// </summary>
		public int? MaxLength { get; }

		/// <summary>
		/// If argument has a default value.
		/// </summary>
		public override bool HasDefaultValue => !(this.Default is null);

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => this.Default;

		/// <summary>
		/// Sets the value of the argument in a set of variables.
		/// </summary>
		public override void SetArgument(McpVariables Variables, object? Value)
		{
			if (Value is string TypedValue)
				Variables[this.Name] = TypedValue;
			else
				throw new ArgumentException("Invalid string value.", this.Name);
		}
	}
}
