using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using Waher.Content;
using Waher.Runtime.Collections;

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
			this.Min = (double?)this.ParseAttribute(Xml, "min");
			this.Max = (double?)this.ParseAttribute(Xml, "max");

			double? Step = (double?)this.ParseAttribute(Xml, "step");
			if (Step.HasValue && Step.Value <= 0)
				throw new Exception("Step size of argument " + this.Name + " must be positive.");

			this.Step = Step;
			this.Default = (double?)this.ParseAttribute(Xml, "default");
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => this.IsOptional && !this.Default.HasValue ?
			typeof(double?) : typeof(double);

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
		/// Step size between values, counted from the minimum value, or from zero, if no 
		/// minimum value is defined.
		/// </summary>
		public double? Step { get; }

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => this.Default;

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

			if (!ModelNumber.TryGetDouble(Value, out double d))
				Reason = "Expected a number.";
			else if (this.Min.HasValue && d < this.Min.Value)
				Reason = "Minimum value: " + CommonTypes.Encode(this.Min.Value) + ".";
			else if (this.Max.HasValue && d > this.Max.Value)
				Reason = "Maximum value: " + CommonTypes.Encode(this.Max.Value) + ".";
			else if (this.Step.HasValue && !IsMultiple(d - (this.Min ?? 0), this.Step.Value))
			{
				Reason = "Step size: " + CommonTypes.Encode(this.Step.Value) + ", from " +
					CommonTypes.Encode(this.Min ?? 0) + ".";
			}
			else
			{
				Parsed = d;
				Reason = null;
				return true;
			}

			return false;
		}

		private static bool IsMultiple(double Value, double Step)
		{
			double NrSteps = Value / Step;
			return Math.Abs(NrSteps - Math.Round(NrSteps)) <= 1e-9 * Math.Max(1, Math.Abs(NrSteps));
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			Schema["type"] = "number";

			if (this.Min.HasValue)
				Schema["minimum"] = this.Min.Value;

			if (this.Max.HasValue)
				Schema["maximum"] = this.Max.Value;

			if (this.Step.HasValue)
			{
				// Multiples are counted from zero in JSON schemas.

				if (IsMultiple(this.Min ?? 0, this.Step.Value))
					Schema["multipleOf"] = this.Step.Value;
				else
					Schema["description"] = this.GetTextDescription();
			}
		}

		/// <summary>
		/// Gets the rules values have to follow, as pairs of labels and values.
		/// </summary>
		/// <param name="Rules">Rules will be added here.</param>
		protected override void GetRules(ChunkedList<KeyValuePair<string, string>> Rules)
		{
			if (this.Min.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Minimum value", CommonTypes.Encode(this.Min.Value)));

			if (this.Max.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Maximum value", CommonTypes.Encode(this.Max.Value)));

			if (this.Step.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Step size", CommonTypes.Encode(this.Step.Value)));
		}
	}
}
