using System;
using System.Collections.Generic;

namespace Waher.Networking.HTTP.JsonRpc.Methods
{
	/// <summary>
	/// Interface for protected parameter informaton.
	/// </summary>
	public interface IProtectedParameterInfo
	{
		/// <summary>
		/// Name of parameter
		/// </summary>
		string Name { get; }

		/// <summary>
		/// Type of paramter
		/// </summary>
		Type ParameterType { get; }

		/// <summary>
		/// Position of parameter in argument list.
		/// </summary>
		int Position { get; }

		/// <summary>
		/// If parameter is optional
		/// </summary>
		bool IsOptional { get; }

		/// <summary>
		/// If parameter has a default value.
		/// </summary>
		bool HasDefaultValue { get; }

		/// <summary>
		/// Default value of parameter.
		/// </summary>
		object? DefaultValue { get; }

		/// <summary>
		/// If the parameter represents a (JSON-RPC) meta-data argument in the method call.
		/// </summary>
		bool IsMetaDataArgument { get; }

		/// <summary>
		/// If the parameter represents a (JSON-RPC) ID argument in the method call.
		/// </summary>
		bool IsIdArgument { get; }

		/// <summary>
		/// Gets available documentation for the parameter. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		KeyValuePair<bool, string>[] GetDocumentation();

		/// <summary>
		/// Gets a custom attribute defined for the parameter.
		/// </summary>
		/// <typeparam name="T">Type of attribute to retrieve.</typeparam>
		/// <returns>Attribute if found, null if not found.</returns>
		T? GetCustomAttribute<T>() 
			where T : Attribute;

		/// <summary>
		/// Gets custom attributes defined for the parameter.
		/// </summary>
		/// <typeparam name="T">Type of attributes to retrieve.</typeparam>
		/// <returns>Attributes if found, empty collection if not found.</returns>
		IEnumerable<T> GetCustomAttributes<T>()
			where T : Attribute;
	}
}
