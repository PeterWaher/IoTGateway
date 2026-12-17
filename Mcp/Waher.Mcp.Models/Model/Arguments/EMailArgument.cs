using System;
using System.Xml;
using Waher.Script;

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
		/// Sets the value of the argument in a set of variables.
		/// </summary>
		public override void SetArgument(McpVariables Variables, object? Value)
		{
			if (Value is string TypedValue)
				Variables[this.Name] = TypedValue;
			else
				throw new ArgumentException("Invalid e-mail value.", this.Name);
		}
	}
}
