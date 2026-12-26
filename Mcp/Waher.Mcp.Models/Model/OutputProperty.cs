using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Xml;
using Waher.Content.Markdown;
using Waher.Content.Xml;
using Waher.Mcp.Models.Model.Arguments;
using Waher.Runtime.Collections;
using Waher.Script;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Defines a property in structured output.
	/// </summary>
	public class OutputProperty
	{
		private readonly OutputProperty[] properties;
		private readonly string path;

		/// <summary>
		/// Defines a property in structured output.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public OutputProperty(XmlElement Xml)
			: this(Xml, string.Empty)
		{
			this.Variable = XML.Attribute(Xml, "variable");

			if (string.IsNullOrEmpty(this.Variable))
				throw new Exception("No variable defined for the output property " + this.Name + ".");
		}

		/// <summary>
		/// Defines a property in structured output.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="ParentPath">Path of the object containing the property.</param>
		private OutputProperty(XmlElement Xml, string ParentPath)
		{
			this.Name = XML.Attribute(Xml, "name");
			this.Optional = XML.Attribute(Xml, "optional", false);
			this.Variable = string.Empty;
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
			this.IsArray = XML.Attribute(Xml, "array", false);
			this.path = ParentPath + this.Name;
			this.properties = Parse(Xml, Xml2 => new OutputProperty(Xml2, this.path + "."));

			if (Xml.HasAttribute("type"))
				this.Type = XML.Attribute(Xml, "type", OutputType.String);
			else if (this.properties.Length > 0)
				this.Type = OutputType.Object;

			if (this.properties.Length > 0 && this.Type != OutputType.Object)
				throw new Exception("Only objects can have properties. Output property: " + this.path);
		}

		/// <summary>
		/// Parses the properties defined in an element.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Create">Method creating a property from its definition.</param>
		/// <returns>Array of properties.</returns>
		internal static OutputProperty[] Parse(XmlElement Xml, Func<XmlElement, OutputProperty> Create)
		{
			ChunkedList<OutputProperty> Properties = new ChunkedList<OutputProperty>();
			HashSet<string> Names = new HashSet<string>();

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E) || E.LocalName != "Property")
					continue;

				OutputProperty Property = Create(E);

				if (!Names.Add(Property.Name))
					throw new Exception("Output property defined more than once: " + Property.path);

				Properties.Add(Property);
			}

			return Properties.ToArray();
		}

		/// <summary>
		/// Name of property
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// If output is optional
		/// </summary>
		public bool Optional { get; }

		/// <summary>
		/// Variable containing value, if defined. Properties of objects are taken from the 
		/// object.
		/// </summary>
		public string Variable { get; }

		/// <summary>
		/// Title of property
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// Description of property
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Type of property, or of the items, if the property is an array. If null, any type
		/// can be returned.
		/// </summary>
		public OutputType? Type { get; }

		/// <summary>
		/// If the property is an array.
		/// </summary>
		public bool IsArray { get; }

		/// <summary>
		/// Properties, if the property is an object, or an array of objects.
		/// </summary>
		public OutputProperty[] Properties => this.properties;

		/// <summary>
		/// Gets the value of the property.
		/// </summary>
		/// <param name="Variables">Variables</param>
		/// <param name="Parameters">Parameters</param>
		public void GetProperty(McpVariables Variables, Dictionary<string, object?> Parameters)
		{
			bool Found = Variables.TryGetVariable(this.Variable, out Variable v);
			this.Add(Parameters, Found, Found ? v.ValueObject : null);
		}

		private void Add(Dictionary<string, object?> Parameters, bool Found, object? Value)
		{
			object? Converted = this.Convert(Value);

			if (!(Converted is null) || (Found && !this.Type.HasValue && !this.Optional))
				Parameters[this.Name] = Converted;
			else if (!this.Optional)
				throw new Exception("No value available for the output property " + this.path + ".");
		}

		private object? Convert(object? Value)
		{
			if (!this.IsArray)
				return this.ConvertItem(Value);

			if (OutputValue.Unwrap(Value) is null)
				return null;

			ChunkedList<object?> Items = new ChunkedList<object?>();

			foreach (object? Item in OutputValue.GetItems(Value))
			{
				object? Converted = this.ConvertItem(Item);

				if (!(Converted is null) || !this.Type.HasValue)
					Items.Add(Converted);
			}

			return Items.ToArray();
		}

		private object? ConvertItem(object? Value)
		{
			Value = OutputValue.Unwrap(Value);

			if (Value is null)
				return null;

			switch (this.Type)
			{
				case OutputType.String:
					return OutputValue.ToText(Value);

				case OutputType.Integer:
					if (ModelNumber.TryGetInteger(Value, out BigInteger i))
						return ModelNumber.ToJson(i);
					break;

				case OutputType.Number:
					if (Value is decimal)
						return Value;

					if (ModelNumber.TryGetDouble(Value, out double d))
						return d;
					break;

				case OutputType.Boolean:
					if (Value is bool)
						return Value;
					break;

				case OutputType.Date:
					if (Value is DateTime Date)
						return Date == DateTime.MinValue ? null : XML.Encode(Date, true);
					break;

				case OutputType.DateTime:
					if (Value is DateTimeOffset TPO)
						Value = TPO.UtcDateTime;

					if (Value is DateTime TP)
						return OutputValue.ToText(TP);
					break;

				case OutputType.Uri:
					string s = Value is Uri Uri ? Uri.OriginalString : Value.ToString() ?? string.Empty;

					if (UriArgument.TryParseUri(s, out Uri? Parsed))
						return Parsed.AbsoluteUri;
					break;

				case OutputType.Object:
					if (this.properties.Length > 0)
						return this.ConvertObject(Value);

					if (OutputValue.Normalize(Value) is Dictionary<string, object?> Object)
						return Object;
					break;

				default:
					return OutputValue.Normalize(Value);
			}

			throw new Exception("The value of the output property " + this.path +
				" is not of the type " + this.Type.ToString() + ".");
		}

		private Dictionary<string, object?> ConvertObject(object Value)
		{
			Dictionary<string, object?> Result = new Dictionary<string, object?>();

			foreach (OutputProperty Property in this.properties)
			{
				bool Found = OutputValue.TryGetMember(Value, Property.Name, out object? Member);
				Property.Add(Result, Found, Member);
			}

			return Result;
		}

		/// <summary>
		/// Adds the schemas of a set of properties to the schema of the object containing them.
		/// </summary>
		/// <param name="Schema">Schema of object.</param>
		/// <param name="Properties">Properties of object.</param>
		internal static void AddSchemas(Dictionary<string, object?> Schema, OutputProperty[] Properties)
		{
			Dictionary<string, object?> Schemas = new Dictionary<string, object?>();
			ChunkedList<string> Required = new ChunkedList<string>();

			foreach (OutputProperty Property in Properties)
			{
				Schemas[Property.Name] = Property.GetSchema();

				if (!Property.Optional)
					Required.Add(Property.Name);
			}

			Schema["type"] = "object";
			Schema["properties"] = Schemas;
			Schema["required"] = Required.ToArray();
		}

		private Dictionary<string, object?> GetSchema()
		{
			Dictionary<string, object?> Schema = new Dictionary<string, object?>();

			switch (this.Type)
			{
				case OutputType.String:
					Schema["type"] = "string";
					break;

				case OutputType.Integer:
					Schema["type"] = "integer";
					break;

				case OutputType.Number:
					Schema["type"] = "number";
					break;

				case OutputType.Boolean:
					Schema["type"] = "boolean";
					break;

				case OutputType.Date:
					Schema["type"] = "string";
					Schema["format"] = "date";
					break;

				case OutputType.DateTime:
					Schema["type"] = "string";
					Schema["format"] = "date-time";
					break;

				case OutputType.Uri:
					Schema["type"] = "string";
					Schema["format"] = "uri";
					break;

				case OutputType.Object:
					if (this.properties.Length > 0)
						AddSchemas(Schema, this.properties);
					else
						Schema["type"] = "object";
					break;
			}

			if (this.IsArray)
			{
				Schema = new Dictionary<string, object?>()
				{
					{ "type", "array" },
					{ "items", Schema }
				};
			}

			Schema["title"] = this.Title;
			Schema["description"] = this.Description;

			return Schema;
		}

		/// <summary>
		/// Appends a list describing a set of properties, as Markdown.
		/// </summary>
		/// <param name="Markdown">Markdown is appended here.</param>
		/// <param name="Properties">Properties to describe.</param>
		/// <param name="Indentation">Indentation of the list.</param>
		internal static void AppendMarkdown(StringBuilder Markdown, OutputProperty[] Properties,
			string Indentation)
		{
			foreach (OutputProperty Property in Properties)
			{
				Markdown.AppendLine();
				Markdown.Append(Indentation);
				Markdown.Append("* **");
				Markdown.Append(MarkdownDocument.Encode(Property.Name));
				Markdown.Append("** (");

				if (Property.IsArray)
					Markdown.Append("array, ");

				if (Property.Type.HasValue)
					Markdown.Append(Property.Type.Value.ToString());
				else
					Markdown.Append("any type");

				if (Property.Optional)
					Markdown.Append(", optional");

				Markdown.Append(") - ");
				Markdown.Append(MarkdownDocument.Encode(Property.Description));

				AppendMarkdown(Markdown, Property.properties, Indentation + "\t");
			}
		}
	}
}
