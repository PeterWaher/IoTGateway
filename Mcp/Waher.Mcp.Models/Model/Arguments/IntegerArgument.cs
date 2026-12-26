using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Xml;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents an Integer-valued input argument.
	/// </summary>
	public class IntegerArgument : Argument
	{
		// Largest integer script can represent without loss, as an ordinary number.
		private const long MaxExactNumber = 1L << 53;

		/// <summary>
		/// Represents an Integer-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public IntegerArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Min = ToInteger(this.ParseAttribute(Xml, "min"));
			this.Max = ToInteger(this.ParseAttribute(Xml, "max"));
			this.Default = ToInteger(this.ParseAttribute(Xml, "default"));
		}

		private static BigInteger? ToInteger(object? Value)
		{
			if (!(Value is null) && ModelNumber.TryGetInteger(Value, out BigInteger Result))
				return Result;
			else
				return null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => this.IsOptional && !this.Default.HasValue ?
			typeof(BigInteger?) : typeof(BigInteger);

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
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => this.Default.HasValue ? 
			ToScriptValue(this.Default.Value) : null;

		/// <summary>
		/// Default value of argument, as it is shown in JSON schemas.
		/// </summary>
		protected override object? JsonDefaultValue => this.Default.HasValue ? 
			ModelNumber.ToJson(this.Default.Value) : null;

		private static object ToScriptValue(BigInteger Value)
		{
			if (Value >= -MaxExactNumber && Value <= MaxExactNumber)
				return (long)Value;
			else
				return Value;
		}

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
			Parsed = null;

			if (!ModelNumber.TryGetInteger(Value, out BigInteger i))
				Reason = "Expected an integer.";
			else if (this.Min.HasValue && i < this.Min.Value)
				Reason = "Minimum value: " + this.Min.Value.ToString() + ".";
			else if (this.Max.HasValue && i > this.Max.Value)
				Reason = "Maximum value: " + this.Max.Value.ToString() + ".";
			else
			{
				Parsed = ToScriptValue(i);
				Reason = null;
				return true;
			}

			return false;
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			Schema["type"] = "integer";

			if (this.Min.HasValue)
				Schema["minimum"] = ModelNumber.ToJson(this.Min.Value);

			if (this.Max.HasValue)
				Schema["maximum"] = ModelNumber.ToJson(this.Max.Value);
		}

		/// <summary>
		/// Gets the rules values have to follow, as pairs of labels and values.
		/// </summary>
		/// <param name="Rules">Rules will be added here.</param>
		protected override void GetRules(ChunkedList<KeyValuePair<string, string>> Rules)
		{
			if (this.Min.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Minimum value", this.Min.Value.ToString()));

			if (this.Max.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Maximum value", this.Max.Value.ToString()));
		}
	}
}
