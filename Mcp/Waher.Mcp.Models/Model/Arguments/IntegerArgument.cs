using System;
using System.Numerics;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents an Integer-valued input argument.
	/// </summary>
	public class IntegerArgument : Argument
	{
		/// <summary>
		/// Represents an Integer-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public IntegerArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Default = Xml.HasAttribute("default") 
				? XML.Attribute(Xml, "default", BigInteger.Zero)
				: (BigInteger?)null;

			this.Min = Xml.HasAttribute("min")
				? XML.Attribute(Xml, "min", BigInteger.Zero)
				: (BigInteger?)null;

			this.Max = Xml.HasAttribute("max")
				? XML.Attribute(Xml, "max", BigInteger.Zero)
				: (BigInteger?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(BigInteger);

		/// <summary>
		/// Default value.
		/// </summary>
		public BigInteger? Default { get; }

		/// <summary>
		/// Minimum value.
		/// </summary>
		public BigInteger? Min { get; }

		/// <summary>
		/// Maximum value.
		/// </summary>
		public BigInteger? Max { get; }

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
			if (Value is BigInteger TypedValue)
				Variables[this.Name] = TypedValue;
			else if (Value is sbyte Int8)
				Variables[this.Name] = Int8;
			else if (Value is short Int16)
				Variables[this.Name] = Int16;
			else if (Value is int Int32)
				Variables[this.Name] = Int32;
			else if (Value is long Int64)
				Variables[this.Name] = Int64;
			else if (Value is byte UInt8)
				Variables[this.Name] = UInt8;
			else if (Value is ushort UInt16)
				Variables[this.Name] = UInt16;
			else if (Value is uint UInt32)
				Variables[this.Name] = UInt32;
			else if (Value is ulong UInt64)
				Variables[this.Name] = UInt64;
			else if (Value is double d && (Math.Floor(d) == d))
				Variables[this.Name] = d;
			else if (Value is decimal d2 && (Math.Floor(d2) == d2))
				Variables[this.Name] = d2;
			else if (Value is float d3 && (Math.Floor(d3) == d3))
				Variables[this.Name] = d3;
			else
				throw new ArgumentException("Invalid integer value.", this.Name);
		}
	}
}
