using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Xml;
using Waher.Content.Xml;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a Date-valued input argument.
	/// </summary>
	public class DateArgument : Argument
	{
		/// <summary>
		/// Represents a Date-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public DateArgument(XmlElement Xml, int Position)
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
			XML.Encode(this.Default.Value, true) : null;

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

			if (!TryParseDate(Value, out DateTime TP))
				Reason = "Expected a date in the format YYYY-MM-DD.";
			else if (this.Min.HasValue && TP < this.Min.Value)
				Reason = "Minimum value: " + XML.Encode(this.Min.Value, true) + ".";
			else if (this.Max.HasValue && TP > this.Max.Value)
				Reason = "Maximum value: " + XML.Encode(this.Max.Value, true) + ".";
			else
			{
				Parsed = TP;
				Reason = null;
				return true;
			}

			return false;
		}

		private static bool TryParseDate(object Value, out DateTime Date)
		{
			if (Value is string s)
			{
				return DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture,
					DateTimeStyles.None, out Date);
			}
			else if (Value is DateTime TP)
			{
				Date = TP;
				return TP.TimeOfDay == TimeSpan.Zero;
			}
			else
			{
				Date = DateTime.MinValue;
				return false;
			}
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			Schema["type"] = "string";
			Schema["format"] = "date";
			Schema["description"] = this.GetTextDescription();
		}

		/// <summary>
		/// Gets the rules values have to follow, as pairs of labels and values.
		/// </summary>
		/// <param name="Rules">Rules will be added here.</param>
		protected override void GetRules(ChunkedList<KeyValuePair<string, string>> Rules)
		{
			Rules.Add(new KeyValuePair<string, string>("Format", "YYYY-MM-DD"));

			if (this.Min.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Minimum value", XML.Encode(this.Min.Value, true)));

			if (this.Max.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Maximum value", XML.Encode(this.Max.Value, true)));
		}
	}
}
