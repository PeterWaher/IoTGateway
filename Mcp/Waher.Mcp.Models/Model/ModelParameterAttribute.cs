using System;
using System.Collections.Generic;
using Waher.Networking.HTTP.Mcp.Model.Attributes;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Describes an argument or a result defined in a model, in the same way as attributes 
	/// do for MCP servers defined in code.
	/// </summary>
	internal sealed class ModelParameterAttribute : McpParameterAttribute
	{
		private readonly IModelParameter parameter;

		/// <summary>
		/// Describes an argument or a result defined in a model, in the same way as attributes 
		/// do for MCP servers defined in code.
		/// </summary>
		/// <param name="Parameter">Argument or result.</param>
		public ModelParameterAttribute(IModelParameter Parameter)
			: base(Parameter.Title, Parameter.Description)
		{
			this.parameter = Parameter;
		}

		/// <summary>
		/// Annotates the JSON schema shown to MCP clients.
		/// </summary>
		/// <param name="Schema">Schema being built.</param>
		public override void Annotate(Dictionary<string, object?> Schema)
		{
			base.Annotate(Schema);
			this.parameter.Annotate(Schema);
		}

		/// <summary>
		/// Annotated description, as Markdown.
		/// </summary>
		public override string AnnotatedDescription => this.parameter.MarkdownDescription;

		/// <summary>
		/// Gets the attribute describing an argument or a result, if it is of the type 
		/// requested.
		/// </summary>
		/// <typeparam name="T">Type of attribute to retrieve.</typeparam>
		/// <param name="Parameter">Argument or result.</param>
		/// <returns>Attribute if of the requested type, null otherwise.</returns>
		public static T? Get<T>(IModelParameter Parameter)
			where T : Attribute
		{
			return new ModelParameterAttribute(Parameter) as T;
		}

		/// <summary>
		/// Gets the attributes describing an argument or a result, that are of the type
		/// requested.
		/// </summary>
		/// <typeparam name="T">Type of attributes to retrieve.</typeparam>
		/// <param name="Parameter">Argument or result.</param>
		/// <returns>Attributes of the requested type.</returns>
		public static IEnumerable<T> GetAll<T>(IModelParameter Parameter)
			where T : Attribute
		{
			T? Attribute = Get<T>(Parameter);

			if (Attribute is null)
				return Array.Empty<T>();
			else
				return new T[] { Attribute };
		}
	}
}
