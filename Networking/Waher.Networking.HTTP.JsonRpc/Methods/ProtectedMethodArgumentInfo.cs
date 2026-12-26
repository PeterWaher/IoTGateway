using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Waher.Script;

namespace Waher.Networking.HTTP.JsonRpc.Methods
{
	/// <summary>
	/// Information about an argument in a protected method.
	/// </summary>
	public class ProtectedMethodArgumentInfo
	{
		/// <summary>
		/// Information about an argument in a protected method.
		/// </summary>
		/// <param name="Parameter">Parameter information.</param>
		/// <param name="IsSpecialArgument">If the argument represents a special argument.</param>
		/// <param name="HasDefaultValue">If the argument has a default value.</param>
		/// <param name="DefaultValue">Default value of argument, if defined.</param>
		/// <param name="IsMetaDataArgument">If the argument represents a meta-data argument.</param>
		/// <param name="IsIdArgument">If the argument represents an ID argument.</param>
		public ProtectedMethodArgumentInfo(IProtectedParameterInfo Parameter, bool IsSpecialArgument, 
			bool HasDefaultValue, object? DefaultValue, bool IsMetaDataArgument,
			bool IsIdArgument)
		{
			this.Parameter = Parameter;
			this.IsSpecialArgument = IsSpecialArgument;
			this.HasDefaultValue = HasDefaultValue;
			this.DefaultValue = DefaultValue;
			this.IsMetaDataArgument = IsMetaDataArgument;
			this.IsIdArgument = IsIdArgument;
			this.Documentation = Parameter.GetDocumentation();
		}

		/// <summary>
		/// Parameter information.
		/// </summary>
		public IProtectedParameterInfo Parameter { get; }

		/// <summary>
		/// If the argument has a default value.
		/// </summary>
		public bool HasDefaultValue { get; }

		/// <summary>
		/// Default value of argument, if defined.
		/// </summary>
		public object? DefaultValue { get; }

		/// <summary>
		/// If the argument represents a special argument.
		/// </summary>
		public bool IsSpecialArgument { get; }

		/// <summary>
		/// If the argument represents a meta-data argument.
		/// </summary>
		public bool IsMetaDataArgument { get; }

		/// <summary>
		/// If the argument represents an ID argument.
		/// </summary>
		public bool IsIdArgument { get; }

		/// <summary>
		/// Available documentation for the method argument. Value represents documentation 
		/// text, and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		public KeyValuePair<bool, string>[] Documentation { get; }

		/// <summary>
		/// Additional documentation for the method argument. Value represents documentation 
		/// text, and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		public KeyValuePair<bool, string>[]? AdditionalDocumentation { get; set; }

		/// <summary>
		/// Tries to convert a value received in a call, to a value the method accepts.
		/// </summary>
		/// <param name="Value">Value received.</param>
		/// <param name="Name">Name of the parameter, for error messages.</param>
		/// <param name="Converted">Converted value, if the received value is accepted.</param>
		/// <param name="Reason">Reason why the received value is not accepted.</param>
		/// <returns>If the received value is accepted.</returns>
		public bool TryConvert(object? Value, string Name, out object? Converted,
			[NotNullWhen(false)] out string? Reason)
		{
			if (this.Parameter is IProtectedParameterConverter Converter)
				return Converter.TryConvert(Value, out Converted, out Reason);

			Type ExpectedType = this.Parameter.ParameterType;
			Type ParameterType = Value?.GetType() ?? typeof(object);

			Reason = null;

			if (ParameterType == ExpectedType)
			{
				Converted = Value;
				return true;
			}

			if (Expression.TryConvert(Value, ExpectedType, true, out object ConvertedValue))
			{
				Converted = ConvertedValue;
				return true;
			}

			if (this.HasDefaultValue &&
				Value is Dictionary<string, object?> Dictionary &&
				Dictionary.Count == 0)
			{
				Converted = this.DefaultValue;
				return true;
			}

			Converted = null;
			Reason = "Parameter " + Name + " has incorrect type: " +
				ParameterType.FullName + ", Expected: " + ExpectedType.FullName;

			return false;
		}
	}
}
