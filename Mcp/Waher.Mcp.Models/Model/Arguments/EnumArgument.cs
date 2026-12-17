using System;
using System.Collections.Generic;
using System.Xml;
using Waher.Content.Xml;
using Waher.Runtime.Collections;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents an enumeration-valued input argument.
	/// </summary>
	public class EnumArgument : Argument
	{
		private readonly KeyValuePair<string, string>[] values;

		/// <summary>
		/// Represents an enumeration-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public EnumArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Default = Xml.HasAttribute("default")
				? XML.Attribute(Xml, "default")
				: (string?)null;

			ChunkedList<KeyValuePair<string, string>> Values = new ChunkedList<KeyValuePair<string, string>>();

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				if (E.LocalName == "EnumValue")
				{
					string Value = XML.Attribute(E, "value");
					string Title = XML.Attribute(E, "title");

					Values.Add(new KeyValuePair<string, string>(Value, Title));
				}
			}

			this.values = Values.ToArray();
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
			if (Value is string s)
			{
				foreach (KeyValuePair<string, string> P in this.values)
				{
					if (P.Key == s)
					{
						Variables[this.Name] = s;
						return;
					}
				}
			}
			
			throw new ArgumentException("Invalid enumeration value.", this.Name);
		}
	}
}
