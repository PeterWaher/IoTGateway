using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents an enumeration-valued input argument.
	/// </summary>
	public class EnumArgument : Argument
	{
		private readonly EnumValues values;

		/// <summary>
		/// Represents an enumeration-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public EnumArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.values = new EnumValues(Xml);
			this.Default = (string?)this.ParseAttribute(Xml, "default");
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
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => this.Default;

		/// <summary>
		/// Possible values (keys), together with their titles.
		/// </summary>
		public KeyValuePair<string, string>[] Values => this.values.Values;

		/// <summary>
		/// Values to choose from, or null if values are not limited to a set of values.
		/// </summary>
		internal override EnumValues? Options => this.values;

		/// <summary>
		/// If an empty string is a value. If not, an empty string means the argument has not 
		/// been given a value.
		/// </summary>
		protected override bool EmptyStringIsValue => this.values.Contains(string.Empty);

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
			if (Value is string s && this.values.Contains(s))
			{
				Parsed = s;
				Reason = null;
				return true;
			}
			else
			{
				Parsed = null;
				Reason = "Possible values: " + this.values.ToString() + ".";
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
			Schema["type"] = "string";
			Schema["oneOf"] = this.values.ToSchemas();
		}
	}
}
