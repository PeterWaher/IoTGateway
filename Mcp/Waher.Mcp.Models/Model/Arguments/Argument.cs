using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Waher.Content.Markdown;
using Waher.Content.Xml;
using Waher.Networking.HTTP.JsonRpc.Methods;
using Waher.Runtime.Collections;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
{
	/// <summary>
	/// Abstract base class for input arguments.
	/// </summary>
	public abstract class Argument : IProtectedParameterInfo
	{
		private readonly int position;

		/// <summary>
		/// Abstract base class for input arguments.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <param name="Position">Argument position.</param>
		public Argument(XmlElement Xml, int Position)
		{
			this.position = Position;
			this.Name = XML.Attribute(Xml, "name");
			this.IsOptional = XML.Attribute(Xml, "optional", false);
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
		}

		/// <summary>
		/// Name of argument
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// If argument is optional
		/// </summary>
		public bool IsOptional { get; }

		/// <summary>
		/// Title of argument
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// Description of argument
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Type of argument
		/// </summary>
		public abstract Type ParameterType { get; }

		/// <summary>
		/// Position of parameter in argument list.
		/// </summary>
		public int Position => this.position;

		/// <summary>
		/// If argument has a default value.
		/// </summary>
		public abstract bool HasDefaultValue { get; }

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public abstract object? DefaultValue { get; }

		/// <summary>
		/// If the parameter represents a (JSON-RPC) meta-data argument in the method call.
		/// </summary>
		public bool IsMetaDataArgument => false;

		/// <summary>
		/// If the parameter represents a (JSON-RPC) ID argument in the method call.
		/// </summary>
		public bool IsIdArgument => false;

		/// <summary>
		/// Sets the value of the argument in a set of variables.
		/// </summary>
		public abstract void SetArgument(McpVariables Variables, object? Value);

		/// <summary>
		/// Gets available documentation for the parameter. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		public KeyValuePair<bool, string>[] GetDocumentation()
		{
			return Array.Empty<KeyValuePair<bool, string>>();
		}

		/// <summary>
		/// Gets a custom attribute defined for the parameter.
		/// </summary>
		/// <typeparam name="T">Type of attribute to retrieve.</typeparam>
		/// <returns>Attribute if found, null if not found.</returns>
		public T? GetCustomAttribute<T>()
			where T : Attribute
		{
			// TODO: Custom attribute
			return null;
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
