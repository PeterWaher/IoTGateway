using System;
using System.Collections.Generic;
using Waher.Networking.HTTP.JsonRpc.Methods;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Argument that is set by the MCP server, and that is not shown to clients.
	/// </summary>
	internal class SpecialParameterInfo : IProtectedParameterInfo
	{
		private readonly Type type;
		private readonly string name;
		private readonly int position;
		private readonly bool isIdArgument;
		private readonly bool isMetaDataArgument;

		/// <summary>
		/// Argument that is set by the MCP server, and that is not shown to clients.
		/// </summary>
		/// <param name="Type">Type of argument.</param>
		/// <param name="Name">Name of argument.</param>
		/// <param name="Position">Position of argument.</param>
		/// <param name="IsIdArgument">If the argument contains the ID of the call.</param>
		/// <param name="IsMetaDataArgument">If the argument contains the meta-data of the call.</param>
		public SpecialParameterInfo(Type Type, string Name, int Position, bool IsIdArgument,
			bool IsMetaDataArgument)
		{
			this.type = Type;
			this.name = Name;
			this.position = Position;
			this.isIdArgument = IsIdArgument;
			this.isMetaDataArgument = IsMetaDataArgument;
		}

		public string Name => this.name;
		public Type ParameterType => this.type;
		public int Position => this.position;
		public bool IsOptional => false;
		public bool HasDefaultValue => false;
		public object? DefaultValue => null;
		public bool IsMetaDataArgument => this.isMetaDataArgument;
		public bool IsIdArgument => this.isIdArgument;

		public KeyValuePair<bool, string>[] GetDocumentation()
		{
			return Array.Empty<KeyValuePair<bool, string>>();
		}

		public T? GetCustomAttribute<T>()
			where T : Attribute
		{
			return null;
		}

		public IEnumerable<T> GetCustomAttributes<T>()
			where T : Attribute
		{
			return Array.Empty<T>();
		}
	}
}
