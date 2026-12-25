using System;
using System.Collections.Generic;
using Waher.Networking.HTTP.JsonRpc.Methods;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Information about a special parameter, whose value is provided by the server, and not by the client.
	/// </summary>
	internal class SpecialParameterInfo : IProtectedParameterInfo
	{
		private readonly Type type;
		private readonly string name;
		private readonly int position;
		private readonly bool isMetaData;
		private readonly bool isId;

		/// <summary>
		/// Information about a special parameter, whose value is provided by the server, and not by the client.
		/// </summary>
		/// <param name="Type">Type of parameter.</param>
		/// <param name="Name">Name of parameter.</param>
		/// <param name="Position">Position of parameter.</param>
		/// <param name="IsMetaData">If the parameter contains the meta-data of the request.</param>
		/// <param name="IsId">If the parameter contains the ID of the request.</param>
		public SpecialParameterInfo(Type Type, string Name, int Position, bool IsMetaData = false, bool IsId = false)
		{
			this.type = Type;
			this.name = Name;
			this.position = Position;
			this.isMetaData = IsMetaData;
			this.isId = IsId;
		}

		public string Name => this.name;
		public Type ParameterType => this.type;
		public int Position => this.position;
		public bool IsOptional => false;
		public bool HasDefaultValue => false;
		public object? DefaultValue => null;
		public bool IsMetaDataArgument => this.isMetaData;
		public bool IsIdArgument => this.isId;

		public KeyValuePair<bool, string>[] GetDocumentation()
		{
			// TODO: Documentation for special parameters.
			return Array.Empty<KeyValuePair<bool, string>>();
		}

		public T? GetCustomAttribute<T>()
			where T : Attribute
		{
			// TODO: Custom attribute
			return default;
		}

		/// <summary>
		/// Gets custom attributes defined for the parameter.
		/// </summary>
		/// <typeparam name="T">Type of attributes to retrieve.</typeparam>
		/// <returns>Attributes if found, empty collection if not found.</returns>
		public IEnumerable<T> GetCustomAttributes<T>()
			where T : Attribute
		{
			// TODO: Custom attribute
			return Array.Empty<T>();
		}
	}
}
