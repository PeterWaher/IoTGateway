using System.Collections.Generic;
using System.Xml;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a password-valued input argument.
	/// </summary>
	public class PasswordArgument : StringArgument
	{
		/// <summary>
		/// Represents a password-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public PasswordArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			base.AnnotateSchema(Schema);
			Schema["writeOnly"] = true;
		}
	}
}
