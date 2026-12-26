using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Waher.Content.Markdown;
using Waher.Content.Xml;
using Waher.Networking.HTTP.JsonRpc.Methods;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Abstract base class for input arguments.
	/// </summary>
	public abstract class Argument : IProtectedParameterConverter, IModelParameter
	{
		// Script accesses arguments as variables.
		private static readonly Regex variableName = new Regex(
			@"^(?!(?:true|false|null|_meta)\z)_*\p{L}[\p{L}\p{Nd}_]*\z",
			RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

		private readonly int position;

		/// <summary>
		/// Abstract base class for input arguments.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public Argument(XmlElement Xml, int Position)
		{
			this.position = Position;
			this.Name = XML.Attribute(Xml, "name");
			this.IsOptional = XML.Attribute(Xml, "optional", false);
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");

			if (!variableName.IsMatch(this.Name))
				throw new Exception("Argument name cannot be used as a variable name: " + this.Name);
		}

		/// <summary>
		/// Name of argument
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// If argument is optional
		/// </summary>
		public bool IsOptional { get; }

		/// <summary>
		/// Title of argument
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// Description of argument
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Type of argument
		/// </summary>
		public abstract Type ParameterType { get; }

		/// <summary>
		/// Position of parameter in argument list.
		/// </summary>
		public int Position => this.position;

		/// <summary>
		/// If argument has a default value. Optional arguments without a specific default
		/// value have the default value null.
		/// </summary>
		public bool HasDefaultValue => this.IsOptional || !(this.DefaultValue is null);

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public abstract object? DefaultValue { get; }

		/// <summary>
		/// Default value of argument, as it is shown in JSON schemas.
		/// </summary>
		protected virtual object? JsonDefaultValue => this.DefaultValue;

		/// <summary>
		/// If the parameter represents a (JSON-RPC) meta-data argument in the method call.
		/// </summary>
		public bool IsMetaDataArgument => false;

		/// <summary>
		/// If the parameter represents a (JSON-RPC) ID argument in the method call.
		/// </summary>
		public bool IsIdArgument => false;

		/// <summary>
		/// If an empty string is a value. If not, an empty string means the argument has not 
		/// been given a value.
		/// </summary>
		protected virtual bool EmptyStringIsValue => false;

		/// <summary>
		/// Tries to convert a value received from a client to the value used in script. The 
		/// value must follow the rules defined for the argument. Clients send arguments of 
		/// prompts as strings.
		/// </summary>
		/// <param name="Value">Value received.</param>
		/// <param name="Converted">Converted value.</param>
		/// <param name="Reason">Reason why the value could not be converted.</param>
		/// <returns>If the value could be converted.</returns>
		public bool TryConvert(object? Value, out object? Converted,
			[NotNullWhen(false)] out string? Reason)
		{
			if (this.IsEmpty(Value))
			{
				Converted = this.DefaultValue;

				if (this.HasDefaultValue)
				{
					Reason = null;
					return true;
				}

				Reason = "A value must be provided.";
			}
			else if (this.TryParse(Value!, out Converted, out Reason))
				return true;

			Converted = null;
			Reason = "Invalid value for parameter " + this.Name + ". " + Reason;

			return false;
		}

		private bool IsEmpty(object? Value)
		{
			if (Value is null)
				return true;

			if (Value is string s)
				return string.IsNullOrEmpty(s) && !this.EmptyStringIsValue;

			return this.HasDefaultValue &&
				Value is Dictionary<string, object?> Object &&
				Object.Count == 0;
		}

		/// <summary>
		/// Tries to parse a value received from a client.
		/// </summary>
		/// <param name="Value">Value received.</param>
		/// <param name="Parsed">Parsed value.</param>
		/// <param name="Reason">Reason why the value could not be parsed.</param>
		/// <returns>If the value could be parsed.</returns>
		protected abstract bool TryParse(object Value, out object? Parsed,
			[NotNullWhen(false)] out string? Reason);

		/// <summary>
		/// Parses a value in the definition of the argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="AttributeName">Name of attribute containing the value.</param>
		/// <returns>Parsed value, or null if not defined.</returns>
		protected object? ParseAttribute(XmlElement Xml, string AttributeName)
		{
			if (!Xml.HasAttribute(AttributeName))
				return null;

			if (!this.TryParse(Xml.GetAttribute(AttributeName), out object? Parsed, out string? Reason))
			{
				throw new Exception("Invalid value of attribute " + AttributeName +
					" for argument " + this.Name + ". " + Reason);
			}

			return Parsed;
		}

		/// <summary>
		/// Sets the value of the argument in a set of variables.
		/// </summary>
		/// <param name="Variables">Variables</param>
		/// <param name="Value">Value of argument.</param>
		public virtual void SetArgument(McpVariables Variables, object? Value)
		{
			if (!this.TryConvert(Value, out object? Converted, out string? Reason))
				throw new ArgumentException(Reason, this.Name);

			Variables[this.Name] = Converted;
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected abstract void AnnotateSchema(Dictionary<string, object?> Schema);

		/// <summary>
		/// Gets the rules values have to follow, as pairs of labels and values. Rules that
		/// cannot be expressed in the JSON schema need to be part of its description.
		/// </summary>
		/// <param name="Rules">Rules will be added here.</param>
		protected virtual void GetRules(ChunkedList<KeyValuePair<string, string>> Rules)
		{
		}

		/// <summary>
		/// Values to choose from, or null if values are not limited to a set of values.
		/// </summary>
		internal virtual EnumValues? Options => null;

		void IModelParameter.Annotate(Dictionary<string, object?> Schema)
		{
			if (!Schema.ContainsKey("type"))
			{
				// Arguments of prompts are only described by a text.

				Schema["description"] = this.GetTextDescription();
				return;
			}

			this.AnnotateSchema(Schema);

			object? Default = this.JsonDefaultValue;

			if (Default is null)
				Schema.Remove("default");
			else
				Schema["default"] = Default;
		}

		string IModelParameter.MarkdownDescription
		{
			get
			{
				StringBuilder sb = new StringBuilder();

				sb.Append(MarkdownDocument.Encode(this.Description));

				foreach (KeyValuePair<string, string> P in this.GetRules())
				{
					sb.Append(sb.Length > 0 ? " " : string.Empty);
					sb.Append(P.Key);
					sb.Append(": ");
					sb.Append(MarkdownDocument.Encode(P.Value));
					sb.Append('.');
				}

				this.Options?.AppendMarkdown(sb);

				return sb.ToString();
			}
		}

		/// <summary>
		/// Gets a description, including the rules values have to follow, as text.
		/// </summary>
		/// <returns>Description</returns>
		protected string GetTextDescription()
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(this.Description);

			foreach (KeyValuePair<string, string> P in this.GetRules())
				AppendRule(sb, P.Key, P.Value);

			if (!(this.Options is null))
				AppendRule(sb, "Possible values", this.Options.ToString());

			if (!(this.JsonDefaultValue is null))
				AppendRule(sb, "Default value", OutputValue.ToText(this.JsonDefaultValue));

			return sb.ToString();
		}

		private static void AppendRule(StringBuilder sb, string Label, string Value)
		{
			if (sb.Length > 0)
				sb.Append(' ');

			sb.Append(Label);
			sb.Append(": ");
			sb.Append(Value);
			sb.Append('.');
		}

		private ChunkedList<KeyValuePair<string, string>> GetRules()
		{
			ChunkedList<KeyValuePair<string, string>> Rules = new ChunkedList<KeyValuePair<string, string>>();
			this.GetRules(Rules);
			return Rules;
		}

		/// <summary>
		/// Gets available documentation for the parameter. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		public KeyValuePair<bool, string>[] GetDocumentation()
		{
			// The description is available via the custom attribute.
			return Array.Empty<KeyValuePair<bool, string>>();
		}

		/// <summary>
		/// Gets a custom attribute defined for the parameter.
		/// </summary>
		/// <typeparam name="T">Type of attribute to retrieve.</typeparam>
		/// <returns>Attribute if found, null if not found.</returns>
		public T? GetCustomAttribute<T>()
			where T : Attribute
		{
			return ModelParameterAttribute.Get<T>(this);
		}

		/// <summary>
		/// Gets custom attributes defined for the parameter.
		/// </summary>
		/// <typeparam name="T">Type of attributes to retrieve.</typeparam>
		/// <returns>Attributes if found, empty collection if not found.</returns>
		public IEnumerable<T> GetCustomAttributes<T>()
			where T : Attribute
		{
			return ModelParameterAttribute.GetAll<T>(this);
		}
	}
}
