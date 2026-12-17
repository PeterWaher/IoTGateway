using System;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a FloatingPoint-valued input argument.
	/// </summary>
	public class FloatingPointArgument : Argument
	{
		/// <summary>
		/// Represents a FloatingPoint-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public FloatingPointArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Default = Xml.HasAttribute("default")
				? XML.Attribute(Xml, "default", 0.0)
				: (double?)null;

			this.Min = Xml.HasAttribute("min")
				? XML.Attribute(Xml, "min", 0.0)
				: (double?)null;

			this.Max = Xml.HasAttribute("max")
				? XML.Attribute(Xml, "max", 0.0)
				: (double?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(double);

		/// <summary>
		/// Default value.
		/// </summary>
		public double? Default { get; }

		/// <summary>
		/// Minimum value.
		/// </summary>
		public double? Min { get; }

		/// <summary>
		/// Maximum value.
		/// </summary>
		public double? Max { get; }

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
			if (Value is double TypedValue)
				Variables[this.Name] = TypedValue;
			else if (Value is float TypedValue2)
				Variables[this.Name] = TypedValue2;
			else if (Value is decimal TypedValue3)
				Variables[this.Name] = TypedValue3;
			else if (Value is sbyte Int8)
				Variables[this.Name] = (double)Int8;
			else if (Value is short Int16)
				Variables[this.Name] = (double)Int16;
			else if (Value is int Int32)
				Variables[this.Name] = (double)Int32;
			else if (Value is long Int64)
				Variables[this.Name] = (double)Int64;
			else if (Value is byte UInt8)
				Variables[this.Name] = (double)UInt8;
			else if (Value is ushort UInt16)
				Variables[this.Name] = (double)UInt16;
			else if (Value is uint UInt32)
				Variables[this.Name] = (double)UInt32;
			else if (Value is ulong UInt64)
				Variables[this.Name] = (double)UInt64;
			else
				throw new ArgumentException("Invalid floating-point value.", this.Name);
		}
	}
}
