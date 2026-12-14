using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Waher.Networking.HTTP.JsonRpc.MetaData;
using Waher.Runtime.Collections;
using Waher.Script.Model;

namespace Waher.Networking.HTTP.JsonRpc.Methods
{
	/// <summary>
	/// Protected method infomration based on a <see cref="MethodInfo"/>.
	/// </summary>
	public class ProtectedMethodInfo : IProtectedMethodInfo
	{
		private readonly MethodInfo method;
		private readonly ProtectedParameterInfo[] parameters;
		private readonly ProtectedParameterInfo returnParameter;
		private readonly JsonRpcWebService webService;

		/// <summary>
		/// Protected method infomration based on a <see cref="MethodInfo"/>.
		/// </summary>
		/// <param name="Method">Method.</param>
		/// <param name="WebService">Web service hosting the method.</param>
		public ProtectedMethodInfo(MethodInfo Method, JsonRpcWebService WebService)
		{
			this.method = Method;
			this.webService = WebService;
			this.returnParameter = new ProtectedParameterInfo(Method.ReturnParameter, WebService);

			ParameterInfo[] Parameters = this.method.GetParameters();
			int i, c = Parameters.Length;

			this.parameters = new ProtectedParameterInfo[c];

			for (i = 0; i < c; i++)
				this.parameters[i] = new ProtectedParameterInfo(Parameters[i], WebService);
		}

		/// <summary>
		/// Name of method
		/// </summary>
		public string Name => this.method.Name;

		/// <summary>
		/// Web service hosting the method.
		/// </summary>
		public JsonRpcWebService WebService => this.webService;

		/// <summary>
		/// Name of method to use in documentation
		/// </summary>
		public string DocumentationName
		{
			get
			{
				JsonRpcDocNameAttribute? DocName = this.method.GetCustomAttribute<JsonRpcDocNameAttribute>(true);
				return DocName?.Name ?? this.method.Name;
			}
		}

		/// <summary>
		/// Full name of method.
		/// </summary>
		public string FullName
		{
			get => this.method.DeclaringType.FullName + "." + this.method.Name;
		}

		/// <summary>
		/// Type of return value.
		/// </summary>
		public Type ReturnType => this.method.ReturnType;

		/// <summary>
		/// Return parameter
		/// </summary>
		public IProtectedParameterInfo ReturnParameter => this.returnParameter;

		/// <summary>
		/// Gets available documentation for the method. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		public KeyValuePair<bool, string>[] GetMethodDocumentation()
		{
			return this.webService.GetMemberDocumentation(this.method);
		}

		/// <summary>
		/// Gets available documentation for the return value. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		public KeyValuePair<bool, string>[] GetReturnValueDocumentation()
		{
			return this.webService.GetMemberDocumentation(this.method.ReturnParameter);
		}

		/// <summary>
		/// Executes the method.
		/// </summary>
		/// <param name="WebService">Web service</param>
		/// <param name="Parameters">Parameters</param>
		/// <returns>Return value from method.</returns>
		public Task<object?> Execute(JsonRpcWebService WebService, object?[]? Parameters)
		{
			return ScriptNode.WaitPossibleTask(this.method.Invoke(WebService, Parameters));
		}

		/// <summary>
		/// Gets required privileges for the user calling the method, if any.
		/// If no privilege requirements are found, null is returned.
		/// </summary>
		/// <returns>Array of required privileges, or null if none.</returns>
		public string[]? GetRequiredPrivileges()
		{
			return GetRequiredPrivileges(this.method);
		}

		/// <summary>
		/// Gets required privileges for the user calling the method, if any.
		/// If no privilege requirements are found, null is returned.
		/// </summary>
		/// <param name="Method">Method information.</param>
		/// <returns>Array of required privileges, or null if none.</returns>
		public static string[]? GetRequiredPrivileges(MethodInfo Method)
		{
			ChunkedList<string>? RequiredPrivileges = null;

			foreach (RequiredPrivilegeAttribute Attribute in
				Method.GetCustomAttributes<RequiredPrivilegeAttribute>(true))
			{
				RequiredPrivileges ??= new ChunkedList<string>();
				RequiredPrivileges.Add(Attribute.Privilege);
			}

			return RequiredPrivileges?.ToArray();
		}

		/// <summary>
		/// Gets available parameters.
		/// </summary>
		/// <returns>Array of parameters.</returns>
		public IProtectedParameterInfo[] GetParameters() => this.parameters;
	}
}
