using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using Waher.Content.Xml;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a URI-valued input argument.
	/// </summary>
	public class UriArgument : StringArgument 
	{
		/// <summary>
		/// Represents a URI-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public UriArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.ContentType = Xml.HasAttribute("contentType") 
				? XML.Attribute(Xml, "contentType")
				: (string?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(Uri);

		/// <summary>
		/// Content-Type of resource.
		/// </summary>
		public string? ContentType { get; }

		/// <summary>
		/// Default value of argument, as it is shown in JSON schemas.
		/// </summary>
		protected override object? JsonDefaultValue => (this.DefaultValue as Uri)?.OriginalString;

		/// <summary>
		/// If an empty string is a value. If not, an empty string means the argument has not 
		/// been given a value.
		/// </summary>
		protected override bool EmptyStringIsValue => false;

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
			Uri? Uri = Value as Uri;

			Parsed = null;

			if (Uri is null && !(Value is string s && TryParseUri(s, out Uri)))
			{
				Reason = "Expected an absolute URI.";
				return false;
			}

			if (!this.CheckRules(Uri.OriginalString, out Reason))
				return false;

			Parsed = Uri;
			return true;
		}

		/// <summary>
		/// Tries to parse an absolute URI.
		/// </summary>
		/// <param name="s">String representation.</param>
		/// <param name="Uri">Parsed URI.</param>
		/// <returns>If the string is an absolute URI.</returns>
		internal static bool TryParseUri(string s, [NotNullWhen(true)] out Uri? Uri)
		{
			// Paths can be parsed as absolute URIs, but do not begin with a scheme.

			return Uri.TryCreate(s, UriKind.Absolute, out Uri) &&
				s.StartsWith(Uri.Scheme + ":", StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			base.AnnotateSchema(Schema);

			Schema["format"] = "uri";

			if (!string.IsNullOrEmpty(this.ContentType))
				Schema["mimeType"] = this.ContentType;
		}

		/// <summary>
		/// Gets the rules values have to follow, as pairs of labels and values.
		/// </summary>
		/// <param name="Rules">Rules will be added here.</param>
		protected override void GetRules(ChunkedList<KeyValuePair<string, string>> Rules)
		{
			base.GetRules(Rules);

			if (!string.IsNullOrEmpty(this.ContentType))
				Rules.Add(new KeyValuePair<string, string>("Content-Type", this.ContentType));
		}
	}
}
