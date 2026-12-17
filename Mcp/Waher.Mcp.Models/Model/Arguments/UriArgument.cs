using System;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a URI-valued input argument.
	/// </summary>
	public class UriArgument : StringArgument 
	{
		/// <summary>
		/// Represents a URI-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public UriArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.ContentType = Xml.HasAttribute("contentType") 
				? XML.Attribute(Xml, "contentType")
				: (string?)null;
		}

		/// <summary>
		/// Content-Type of resource.
		/// </summary>
		public string? ContentType { get; }

		/// <summary>
		/// Sets the value of the argument in a set of variables.
		/// </summary>
		public override void SetArgument(McpVariables Variables, object? Value)
		{
			if (Value is Uri TypedValue)
				Variables[this.Name] = TypedValue;
			if (Value is string s)
				Variables[this.Name] = new Uri(s);
			else
				throw new ArgumentException("Invalid URI value.", this.Name);
		}
	}
}
