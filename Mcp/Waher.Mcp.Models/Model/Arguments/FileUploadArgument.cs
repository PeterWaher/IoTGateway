using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using Waher.Content.Xml;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Camera capture enumeration
	/// </summary>
	public enum CaptureDirection
	{
		/// <summary>
		/// Capture user
		/// </summary>
		User,

		/// <summary>
		/// Capture environment
		/// </summary>
		Environment
	}

	/// <summary>
	/// Represents a file upload input argument.
	/// </summary>
	public class FileUploadArgument : Argument
	{
		/// <summary>
		/// Represents a file upload input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public FileUploadArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Accept = Xml.HasAttribute("accept") 
				? XML.Attribute(Xml, "accept")
				: (string?)null;

			this.Capture = Xml.HasAttribute("capture")
				? XML.Attribute(Xml, "capture", CaptureDirection.Environment)
				: (CaptureDirection?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(byte[]);

		/// <summary>
		/// Internet-Content Type(s) to accept.
		/// </summary>
		public string? Accept { get; }

		/// <summary>
		/// Camera capture direction.
		/// </summary>
		public CaptureDirection? Capture { get; }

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
			Parsed = Value as byte[];

			if (Parsed is null && Value is string s)
			{
				try
				{
					Parsed = Convert.FromBase64String(s);
				}
				catch (FormatException)
				{
					Parsed = null;
				}
			}

			Reason = Parsed is null ? "Expected a BASE64-encoded string." : null;
			return !(Parsed is null);
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			Schema.Remove("items");
			Schema["type"] = "string";
			Schema["contentEncoding"] = "base64";
			Schema["pattern"] = McpFileUploadParameterAttribute.Base64Pattern;
			Schema["description"] = this.GetTextDescription();
		}

		/// <summary>
		/// Gets the rules values have to follow, as pairs of labels and values.
		/// </summary>
		/// <param name="Rules">Rules will be added here.</param>
		protected override void GetRules(ChunkedList<KeyValuePair<string, string>> Rules)
		{
			Rules.Add(new KeyValuePair<string, string>("Format", "BASE64-encoded string"));

			if (!string.IsNullOrEmpty(this.Accept))
				Rules.Add(new KeyValuePair<string, string>("Content-Type", this.Accept));
		}
	}
}
