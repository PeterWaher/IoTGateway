using System.Collections.Generic;
using System.Reflection;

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
	}
}
