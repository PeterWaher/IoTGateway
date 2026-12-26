using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using Waher.Content;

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
			this.Default = (bool?)this.ParseAttribute(Xml, "default");
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => this.IsOptional && !this.Default.HasValue ?
			typeof(bool?) : typeof(bool);

		/// <summary>
		/// Default value.
		/// </summary>
		public bool? Default { get; }

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => this.Default;

		/// <summary>
		/// Tries to parse a value received from a client.
		/// </summary>
		/// <param name="Value">Value received.</param>
		/// <param name="Parsed">Parsed value.</param>
		/// <param name="Reason">Reason why the value could not be parsed.</param>
		/// <returns>If the value could be parsed.</returns>
		protected override bool TryParse(object Value, out object? Parsed,
			[NotNullWhen(false)] out string? Reason)
		{
			if (Value is bool b || (Value is string s && CommonTypes.TryParse(s, out b)))
			{
				Parsed = b;
				Reason = null;
				return true;
			}
			else
			{
				Parsed = null;
				Reason = "Expected true or false.";
				return false;
			}
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			Schema["type"] = "boolean";
		}
	}
}
