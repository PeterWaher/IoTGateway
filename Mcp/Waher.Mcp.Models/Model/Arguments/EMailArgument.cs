using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents an e-mail-valued input argument.
	/// </summary>
	public class EMailArgument : StringArgument
	{
		/// <summary>
		/// Represents an e-mail-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public EMailArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
		}

		/// <summary>
		/// If an empty string is a value. If not, an empty string means the argument has not 
		/// been given a value.
		/// </summary>
		protected override bool EmptyStringIsValue => false;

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
			if (Value is string s && s.IndexOf('@') > 0)
				return base.TryParse(s, out Parsed, out Reason);

			Parsed = null;
			Reason = "Expected an e-mail address.";
			return false;
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			base.AnnotateSchema(Schema);
			Schema["format"] = "email";
		}
	}
}
