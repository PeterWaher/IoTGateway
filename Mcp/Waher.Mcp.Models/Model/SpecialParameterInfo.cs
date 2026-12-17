using System;
using System.Collections.Generic;
using Waher.Networking.HTTP.JsonRpc.Methods;

namespace Waher.Mcp.Models.Model
{
	internal class SpecialParameterInfo : IProtectedParameterInfo
	{
		private readonly Type type;
		private readonly string name;
		private readonly int position;

		public SpecialParameterInfo(Type Type, string Name, int Position)
		{
			this.type = Type;
			this.name = Name;
			this.position = Position;
		}

		public string Name => this.name;
		public Type ParameterType => this.type;
		public int Position => this.position;
		public bool IsOptional => false;
		public bool HasDefaultValue => false;
		public object? DefaultValue => null;
		public bool IsMetaDataArgument => false;
		public bool IsIdArgument => false;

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
