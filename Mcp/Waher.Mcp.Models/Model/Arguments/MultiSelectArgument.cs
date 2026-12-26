using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using Waher.Content;
using Waher.Content.Xml;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a multi-select input argument.
	/// </summary>
	public class MultiSelectArgument : Argument
	{
		private readonly EnumValues values;

		/// <summary>
		/// Represents a multi-select input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public MultiSelectArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.values = new EnumValues(Xml);

			this.MinItems = Xml.HasAttribute("minItems")
				? XML.Attribute(Xml, "minItems", 0)
				: (int?)null;

			this.MaxItems = Xml.HasAttribute("maxItems")
				? XML.Attribute(Xml, "maxItems", int.MaxValue)
				: (int?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => this.values.Empty ? typeof(object[]) : typeof(string[]);

		/// <summary>
		/// Minimum number of items.
		/// </summary>
		public int? MinItems { get; }

		/// <summary>
		/// Maximum number of items.
		/// </summary>
		public int? MaxItems { get; }

		/// <summary>
		/// Possible values (keys), together with their titles. If empty, any values can be 
		/// used.
		/// </summary>
		public KeyValuePair<string, string>[] Values => this.values.Values;

		/// <summary>
		/// Values to choose from, or null if values are not limited to a set of values.
		/// </summary>
		internal override EnumValues? Options => this.values.Empty ? null : this.values;

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => null;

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
			Array Items;

			Parsed = null;

			if (this.values.Empty)
				Items = GetItems(Value).ToArray();
			else
			{
				ChunkedList<string> Selected = new ChunkedList<string>();

				foreach (object? Item in GetItems(Value))
				{
					if (!(Item is string s) || !this.values.Contains(s))
					{
						Reason = "Possible values: " + this.values.ToString() + ".";
						return false;
					}

					if (!Selected.Contains(s))
						Selected.Add(s);
				}

				Items = Selected.ToArray();
			}

			if (this.MinItems.HasValue && Items.Length < this.MinItems.Value)
			{
				Reason = "Minimum number of values: " + this.MinItems.Value.ToString() + ".";
				return false;
			}

			if (this.MaxItems.HasValue && Items.Length > this.MaxItems.Value)
			{
				Reason = "Maximum number of values: " + this.MaxItems.Value.ToString() + ".";
				return false;
			}

			Parsed = Items;
			Reason = null;
			return true;
		}

		private static ChunkedList<object?> GetItems(object Value)
		{
			ChunkedList<object?> Result = new ChunkedList<object?>();

			if (Value is string s && s.TrimStart().StartsWith('['))
			{
				try
				{
					Value = JSON.Parse(s);
				}
				catch (Exception)
				{
					// Not a JSON array. Treat it as a single string value.
				}
			}

			if (Value is IEnumerable Items && !(Value is string) && !(Value is IDictionary))
			{
				foreach (object? Item in Items)
					Result.Add(Item);
			}
			else
				Result.Add(Value);

			return Result;
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			Dictionary<string, object?> Items = new Dictionary<string, object?>();

			Schema["type"] = "array";
			Schema["items"] = Items;

			if (!this.values.Empty)
			{
				Items["type"] = "string";
				Items["anyOf"] = this.values.ToSchemas();
				Schema["uniqueItems"] = true;
			}

			if (this.MinItems.HasValue)
				Schema["minItems"] = this.MinItems.Value;

			if (this.MaxItems.HasValue)
				Schema["maxItems"] = this.MaxItems.Value;
		}

		/// <summary>
		/// Gets the rules values have to follow, as pairs of labels and values.
		/// </summary>
		/// <param name="Rules">Rules will be added here.</param>
		protected override void GetRules(ChunkedList<KeyValuePair<string, string>> Rules)
		{
			if (this.MinItems.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Minimum number of values", this.MinItems.Value.ToString()));

			if (this.MaxItems.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Maximum number of values", this.MaxItems.Value.ToString()));
		}
	}
}
