using System;
using System.Collections.Generic;
using Waher.Networking.HTTP.JsonRpc.Methods;

namespace Waher.Mcp.Models.Model
{
	internal class DynamicPromptReturnInfo : IProtectedParameterInfo
	{
		private readonly DynamicPrompt prompt;

		public DynamicPromptReturnInfo(DynamicPrompt Prompt)
		{
			this.prompt = Prompt;
		}

		public string Name => this.prompt.Name + "PromptMessages";
		public Type ParameterType => this.prompt.ReturnType;
		public int Position => -1;
		public bool IsOptional => false;
		public bool HasDefaultValue => false;
		public object? DefaultValue => null;
		public bool IsMetaDataArgument => false;
		public bool IsIdArgument => false;

		public KeyValuePair<bool, string>[] GetDocumentation()
		{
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
			// TODO: Custom attributes
			return Array.Empty<T>();
		}
	}
}
