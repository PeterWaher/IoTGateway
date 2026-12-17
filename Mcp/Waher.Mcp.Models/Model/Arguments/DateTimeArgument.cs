using System;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a DateTime-valued input argument.
	/// </summary>
	public class DateTimeArgument : Argument
	{
		/// <summary>
		/// Represents a DateTime-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public DateTimeArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Default = Xml.HasAttribute("default") 
				? XML.Attribute(Xml, "default", DateTime.MinValue)
				: (DateTime?)null;

			this.Min = Xml.HasAttribute("min")
				? XML.Attribute(Xml, "min", DateTime.MinValue)
				: (DateTime?)null;

			this.Max = Xml.HasAttribute("max")
				? XML.Attribute(Xml, "max", DateTime.MinValue)
				: (DateTime?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(DateTime);

		/// <summary>
		/// Default value.
		/// </summary>
		public DateTime? Default { get; }

		/// <summary>
		/// Minimum value.
		/// </summary>
		public DateTime? Min { get; }

		/// <summary>
		/// Maximum value.
		/// </summary>
		public DateTime? Max { get; }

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
			if (Value is DateTime TypedValue)
				Variables[this.Name] = TypedValue;
			else
				throw new ArgumentException("Invalid date and time value.", this.Name);
		}
	}
}
