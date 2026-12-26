using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Xml;
using Waher.Content.Xml;
using Waher.Runtime.Collections;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Represents a String-valued input argument.
	/// </summary>
	public class StringArgument : Argument
	{
		private static readonly TimeSpan matchTimeout = TimeSpan.FromSeconds(1);

		private readonly Regex? regex;

		/// <summary>
		/// Represents a String-valued input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public StringArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.MinLength = Xml.HasAttribute("minLength")
				? XML.Attribute(Xml, "minLength", 0)
				: (int?)null;

			this.MaxLength = Xml.HasAttribute("maxLength")
				? XML.Attribute(Xml, "maxLength", int.MaxValue)
				: (int?)null;

			if (Xml.HasAttribute("pattern"))
			{
				this.Pattern = XML.Attribute(Xml, "pattern");

				try
				{
					this.regex = new Regex("^(?:" + this.Pattern + @")\z",
						RegexOptions.Singleline | RegexOptions.CultureInvariant, matchTimeout);
				}
				catch (ArgumentException ex)
				{
					throw new Exception("Invalid pattern for argument " + this.Name + ". " + ex.Message);
				}
			}

			this.DefaultValue = this.ParseAttribute(Xml, "default");
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(string);

		/// <summary>
		/// Default value.
		/// </summary>
		public string? Default => this.DefaultValue?.ToString();

		/// <summary>
		/// Regular expression pattern. The entire value has to match the pattern.
		/// </summary>
		public string? Pattern { get; }

		/// <summary>
		/// Minimum length of string value.
		/// </summary>
		public int? MinLength { get; }

		/// <summary>
		/// Maximum length of string value.
		/// </summary>
		public int? MaxLength { get; }

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue { get; }

		/// <summary>
		/// If an empty string is a value. If not, an empty string means the argument has not 
		/// been given a value.
		/// </summary>
		protected override bool EmptyStringIsValue => true;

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

			if (!(Value is string s))
			{
				if (!Expression.TryConvert(Value, out s) || s is null)
				{
					Reason = "Expected a string.";
					return false;
				}
			}

			if (!this.CheckRules(s, out Reason))
				return false;

			Parsed = s;
			return true;
		}

		/// <summary>
		/// Checks if a string follows the rules defined for the argument.
		/// </summary>
		/// <param name="Value">String</param>
		/// <param name="Reason">Reason why the string cannot be used.</param>
		/// <returns>If the string can be used.</returns>
		protected bool CheckRules(string Value, [NotNullWhen(false)] out string? Reason)
		{
			int Length = GetLength(Value);

			if (this.MinLength.HasValue && Length < this.MinLength.Value)
				Reason = "Minimum length: " + this.MinLength.Value.ToString() + ".";
			else if (this.MaxLength.HasValue && Length > this.MaxLength.Value)
				Reason = "Maximum length: " + this.MaxLength.Value.ToString() + ".";
			else if (!this.MatchesPattern(Value))
				Reason = "Expected format: " + this.Pattern;
			else
			{
				Reason = null;
				return true;
			}

			return false;
		}

		private bool MatchesPattern(string Value)
		{
			try
			{
				return this.regex?.IsMatch(Value) ?? true;
			}
			catch (RegexMatchTimeoutException)
			{
				return false;
			}
		}

		/// <summary>
		/// Gets the length of a string, in the same way as JSON schemas define it.
		/// </summary>
		/// <param name="Value">String</param>
		/// <returns>Number of Unicode characters.</returns>
		private static int GetLength(string Value)
		{
			int Result = Value.Length;

			foreach (char ch in Value)
			{
				if (char.IsLowSurrogate(ch))
					Result--;
			}

			return Result;
		}

		/// <summary>
		/// Annotates the JSON schema of the argument with information specific for the type 
		/// of argument.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		protected override void AnnotateSchema(Dictionary<string, object?> Schema)
		{
			Schema["type"] = "string";

			if (this.MinLength.HasValue)
				Schema["minLength"] = this.MinLength.Value;

			if (this.MaxLength.HasValue)
				Schema["maxLength"] = this.MaxLength.Value;

			if (!(this.Pattern is null))
			{
				// JSON schemas only require a part of the string to match a pattern.

				if (this.Pattern.StartsWith('^') && this.Pattern.EndsWith('$'))
					Schema["pattern"] = this.Pattern;
				else
					Schema["pattern"] = "^(?:" + this.Pattern + ")$";
			}
		}

		/// <summary>
		/// Gets the rules values have to follow, as pairs of labels and values.
		/// </summary>
		/// <param name="Rules">Rules will be added here.</param>
		protected override void GetRules(ChunkedList<KeyValuePair<string, string>> Rules)
		{
			if (this.MinLength.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Minimum length", this.MinLength.Value.ToString()));

			if (this.MaxLength.HasValue)
				Rules.Add(new KeyValuePair<string, string>("Maximum length", this.MaxLength.Value.ToString()));

			if (!(this.Pattern is null))
				Rules.Add(new KeyValuePair<string, string>("Format", this.Pattern));
		}
	}
}
