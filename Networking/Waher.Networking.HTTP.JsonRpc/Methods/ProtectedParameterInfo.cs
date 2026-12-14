using System;
using System.Collections.Generic;
using System.Reflection;
using Waher.Content.Html.Elements;
using Waher.Networking.HTTP.JsonRpc.MetaData;

namespace Waher.Networking.HTTP.JsonRpc.Methods
{
	/// <summary>
	/// Protected parameter infomration based on a <see cref="ParameterInfo"/>.
	/// </summary>
	public class ProtectedParameterInfo : IProtectedParameterInfo
	{
		private readonly ParameterInfo parameter;
		private readonly JsonRpcWebService webService;

		/// <summary>
		/// Protected parameter infomration based on a <see cref="ParameterInfo"/>.
		/// </summary>
		/// <param name="Parameter">Parameter.</param>
		/// <param name="WebService">Web service hosting the parameter.</param>
		public ProtectedParameterInfo(ParameterInfo Parameter, JsonRpcWebService WebService)
		{
			this.parameter = Parameter;
			this.webService = WebService;
		}

		/// <summary>
		/// Name of parameter
		/// </summary>
		public string Name => this.parameter.Name;

		/// <summary>
		/// Type of paramter
		/// </summary>
		public Type ParameterType => this.parameter.ParameterType;

		/// <summary>
		/// Position of parameter in argument list.
		/// </summary>
		public int Position => this.parameter.Position;

		/// <summary>
		/// If parameter is optional
		/// </summary>
		public bool IsOptional => this.parameter.IsOptional;

		/// <summary>
		/// If parameter has a default value.
		/// </summary>
		public bool HasDefaultValue => this.parameter.HasDefaultValue;

		/// <summary>
		/// Default value of parameter.
		/// </summary>
		public object? DefaultValue => this.parameter.DefaultValue;

		/// <summary>
		/// If the parameter represents a meta-data argument in the method call.
		/// </summary>
		public bool IsMetaDataArgument
		{
			get
			{
				return this.parameter.ParameterType == typeof(Dictionary<string, object?>) &&
					this.parameter.IsDefined(typeof(JsonRpcMetaDataArgumentAttribute), true);
			}
		}

		/// <summary>
		/// If the parameter represents a (JSON-RPC) ID argument in the method call.
		/// </summary>
		public bool IsIdArgument
		{
			get
			{
				return this.parameter.IsDefined(typeof(JsonRpcIdAttribute), true);
			}
		}

		/// <summary>
		/// Gets available documentation for the parameter. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		public KeyValuePair<bool, string>[] GetDocumentation()
		{
			return this.webService.GetMemberDocumentation(this.parameter);
		}

		/// <summary>
		/// Gets a custom attribute defined for the parameter.
		/// </summary>
		/// <typeparam name="T">Type of attribute to retrieve.</typeparam>
		/// <returns>Attribute if found, null if not found.</returns>
		public T GetCustomAttribute<T>()
			where T : Attribute
		{
			return this.parameter.GetCustomAttribute<T>(true);
		}

		/// <summary>
		/// Gets custom attributes defined for the parameter.
		/// </summary>
		/// <typeparam name="T">Type of attributes to retrieve.</typeparam>
		/// <returns>Attributes if found, empty collection if not found.</returns>
		public IEnumerable<T> GetCustomAttributes<T>()
			where T : Attribute
		{
			return this.parameter.GetCustomAttributes<T>(true);
		}
	}
}
