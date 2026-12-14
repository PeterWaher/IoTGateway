using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.JsonRpc.Methods
{
	/// <summary>
	/// Interface for protected method informaton.
	/// </summary>
	public interface IProtectedMethodInfo
	{
		/// <summary>
		/// Name of method
		/// </summary>
		string Name { get; }

		/// <summary>
		/// Name of method to use in documentation
		/// </summary>
		string DocumentationName { get; }

		/// <summary>
		/// Full name of method.
		/// </summary>
		string FullName { get; }

		/// <summary>
		/// Type of return value.
		/// </summary>
		Type ReturnType { get; }

		/// <summary>
		/// Return parameter
		/// </summary>
		IProtectedParameterInfo ReturnParameter { get; }

		/// <summary>
		/// Web service hosting the method.
		/// </summary>
		JsonRpcWebService WebService { get; }

		/// <summary>
		/// Gets available documentation for the method. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		KeyValuePair<bool, string>[] GetMethodDocumentation();

		/// <summary>
		/// Gets available documentation for the return value. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		KeyValuePair<bool, string>[] GetReturnValueDocumentation();

		/// <summary>
		/// Gets required privileges for the user calling the method, if any.
		/// If no privilege requirements are found, null is returned.
		/// </summary>
		/// <returns>Array of required privileges, or null if none.</returns>
		string[]? GetRequiredPrivileges();

		/// <summary>
		/// Executes the method.
		/// </summary>
		/// <param name="WebService">Web service</param>
		/// <param name="Parameters">Parameters</param>
		/// <returns>Return value from method.</returns>
		Task<object?> Execute(JsonRpcWebService WebService, object?[]? Parameters);

		/// <summary>
		/// Gets available parameters.
		/// </summary>
		/// <returns>Array of parameters.</returns>
		IProtectedParameterInfo[] GetParameters();
	}
}
