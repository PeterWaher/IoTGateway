using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using Waher.Content.Xml;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a DateTime-valued input argument.
	/// </summary>
	public class DateTimeArgument : Argument
	{
		private static readonly Regex format = new Regex(
			@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}(:\d{2}(\.\d{1,7})?)?(Z|[+-]\d{2}:\d{2})?\z",
			RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

		/// <summary>
		/// Represents a DateTime-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public DateTimeArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Min = (DateTime?)this.ParseAttribute(Xml, "min");
			this.Max = (DateTime?)this.ParseAttribute(Xml, "max");
			this.Default = (DateTime?)this.ParseAttribute(Xml, "default");
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => this.IsOptional && !this.Default.HasValue ?
			typeof(DateTime?) : typeof(DateTime);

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
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => this.Default;

		/// <summary>
		/// Default value of argument, as it is shown in JSON schemas.
		/// </summary>
		protected override object? JsonDefaultValue => this.Default.HasValue ?
			XML.Encode(this.Default.Value) : null;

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

			if (!TryParseDateTime(Value, out DateTime TP))
			{
				Reason = "Expected a date and time in the format YYYY-MM-DDThh:mm:ss, followed " +
					"by Z for UTC, or the offset to UTC.";
			}
			else if (this.Min.HasValue && TP.ToUniversalTime() < this.Min.Value.ToUniversalTime())
				Reason = "Minimum value: " + XML.Encode(this.Min.Value) + ".";
			else if (this.Max.HasValue && TP.ToUniversalTime() > this.Max.Value.ToUniversalTime())
				Reason = "Maximum value: " + XML.Encode(this.Max.Value) + ".";
			else
			{
				Parsed = TP;
				Reason = null;
				return true;
			}

			return false;
		}

		private static bool TryParseDateTime(object Value, out DateTime Timestamp)
		{
			if (Value is DateTime TP)
			{
				Timestamp = TP;
				return true;
			}

			if (!(Value is string s) || !format.IsMatch(s) ||
				!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind,
				out Timestamp))
			{
				Timestamp = DateTime.MinValue;
				return false;
			}

			if (Timestamp.Kind == DateTimeKind.Local)   // An offset has been provided.
				Timestamp = Timestamp.ToUniversalTime();

			return true;
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			Schema["type"] = "string";
			Schema["format"] = "date-time";
			Schema["description"] = this.GetTextDescription();
		}

		/// <summary>
		/// Gets the rules values have to follow, as pairs of labels and values.
		/// </summary>
		/// <param name="Rules">Rules will be added here.</param>
		protected override void GetRules(ChunkedList<KeyValuePair<string, string>> Rules)
		{
			Rules.Add(new KeyValuePair<string, string>("Format", "YYYY-MM-DDThh:mm:ssZ"));

			if (this.Min.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Minimum value", XML.Encode(this.Min.Value)));

			if (this.Max.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Maximum value", XML.Encode(this.Max.Value)));
		}
	}
}
