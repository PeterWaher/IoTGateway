using System;
using System.Collections.Generic;
using Waher.Networking.HTTP.JsonRpc.Methods;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Describes the return value of a tool or prompt.
	/// </summary>
	internal class DynamicReturnParameterInfo : IProtectedParameterInfo
	{
		private readonly string name;
		private readonly Type type;
		private readonly IModelParameter description;

		/// <summary>
		/// Describes the return value of a tool or prompt.
		/// </summary>
		/// <param name="Name">Name</param>
		/// <param name="Type">Type of return value.</param>
		/// <param name="Description">Description of return value.</param>
		public DynamicReturnParameterInfo(string Name, Type Type, IModelParameter Description)
		{
			this.name = Name;
			this.type = Type;
			this.description = Description;
		}

		public string Name => this.name;
		public Type ParameterType => this.type;
		public int Position => -1;
		public bool IsOptional => false;
		public bool HasDefaultValue => false;
		public object? DefaultValue => null;
		public bool IsMetaDataArgument => false;
		public bool IsIdArgument => false;

		public KeyValuePair<bool, string>[] GetDocumentation()
		{
			return new KeyValuePair<bool, string>[]
			{
				new KeyValuePair<bool, string>(true, this.description.MarkdownDescription)
			};
		}

		public T? GetCustomAttribute<T>()
			where T : Attribute
		{
			return ModelParameterAttribute.Get<T>(this.description);
		}

		public IEnumerable<T> GetCustomAttributes<T>()
			where T : Attribute
		{
			return ModelParameterAttribute.GetAll<T>(this.description);
		}
	}
}
