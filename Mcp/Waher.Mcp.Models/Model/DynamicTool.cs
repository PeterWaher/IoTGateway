using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events.XMPP;
using Waher.Networking.HTTP.JsonRpc;
using Waher.Networking.HTTP.JsonRpc.Methods;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents an MCP server tool, defined in XML.
	/// </summary>
	public class DynamicTool : IProtectedMethodInfo
	{
		private readonly string fileName;
		private readonly OnExecute? onExecute;
		private readonly Input? input;
		private readonly Output? output;
		private McpServerModel? mcpServer;

		/// <summary>
		/// Represents an MCP server tool, defined in XML.
		/// </summary>
		/// <param name="Xml">XML definition.</param>
		/// <param name="FileName">Name of the file containing the XML definition.</param>
		public DynamicTool(XmlElement Xml, string FileName)
		{
			ChunkedList<string> RequiredPrivileges = new ChunkedList<string>();
			ChunkedList<KeyValuePair<string, object>> MetaData = new ChunkedList<KeyValuePair<string, object>>();

			this.fileName = FileName;
			this.onExecute = null;
			this.input = null;
			this.output = null;

			this.Name = XML.Attribute(Xml, "name");
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
			this.IconsMethod = XML.Attribute(Xml, "iconsMethod");
			this.CanModifyEnvironment = XML.Attribute(Xml, "canModifyEnvironment", false);
			this.CanDestroyEnvironment = XML.Attribute(Xml, "canDestroyEnvironment", false);
			this.Idempotent = XML.Attribute(Xml, "idempotent", false);
			this.OpenWorldAccess = XML.Attribute(Xml, "openWorldAccess", false);

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				switch (E.LocalName)
				{
					case "RequiredPrivilege":
						RequiredPrivileges.Add(E.InnerText.Trim());
						break;

					case nameof(Input):
						this.input = new Input(E);
						break;

					case nameof(OnExecute):
						this.onExecute = new OnExecute(E);
						break;

					case nameof(Output):
						this.output = new Output(E);
						break;

					case nameof(MetaData):
						string Name = XML.Attribute(E, "name");
						string Value = XML.Attribute(E, "value");
						string Type = XML.Attribute(E, "type");

						if (!string.IsNullOrEmpty(Type) &&
							XmppEventReceptor.TryParse(Value, Type, out object ParsedValue))
						{
							MetaData.Add(new KeyValuePair<string, object>(Name, ParsedValue));
						}
						else
							MetaData.Add(new KeyValuePair<string, object>(Name, Value));

						break;

					default:
						throw new Exception("Unrecognized element: " + E.LocalName);
				}
			}

			this.onExecute ??= new OnExecute();
			this.input ??= new Input();
			this.output ??= new Output();

			this.RequiredPrivileges = RequiredPrivileges.ToArray();
			this.MetaData = MetaData.ToArray();
		}

		/// <summary>
		/// Name of tool
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// A human-readable title for the tool.
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// A human-readable description for the tool.
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Name of method that returns an Icon?, an an Icon[]? or an Icons? resource 
		/// representing the prompt. If null or empty, the icon of the MCP server will 
		/// be used.
		/// </summary>
		public string IconsMethod { get; }

		/// <summary>
		/// If the tool can modify the environment. If false, the tool is expected to be 
		/// read-only and not cause any side effects.
		/// </summary>
		public bool CanModifyEnvironment { get; }

		/// <summary>
		/// If true, the tool may perform destructive updates to its environment.
		/// If false, the tool performs only additive updates.
		/// </summary>
		/// <remarks>
		/// This property is meaningful only when <see cref="CanModifyEnvironment"/> is true.
		/// </remarks>
		public bool CanDestroyEnvironment { get; }

		/// <summary>
		/// If true, calling the tool repeatedly with the same arguments
		/// will have no additional effect on its environment.
		/// </summary>
		/// <remarks>
		/// This property is meaningful only when <see cref="CanModifyEnvironment"/> is true.
		/// </remarks>
		public bool Idempotent { get; }

		/// <summary>
		/// If true, this tool may interact with an "open world" of external
		/// entities.If false, the tool's domain of interaction is closed.
		/// </summary>
		public bool OpenWorldAccess { get; }

		/// <summary>
		/// Meta-data associated with tool.
		/// </summary>
		public KeyValuePair<string, object>[] MetaData { get; }

		/// <summary>
		/// Required privileges.
		/// </summary>
		public string[] RequiredPrivileges { get; }

		/// <summary>
		/// Registers the tool on the MCP Server.
		/// </summary>
		/// <param name="McpServer">MCP Server.</param>
		public void Register(McpServerModel McpServer)
		{
			this.mcpServer = McpServer;

			McpServerToolAttribute Attribute = new McpServerToolAttribute(this.Title,
				this.Description, this.IconsMethod, this.CanModifyEnvironment,
				this.CanDestroyEnvironment, this.Idempotent, this.OpenWorldAccess,
				this.MetaData);

			McpServer.RegisterTool(this, Attribute);
		}

		#region IProtectedMethodInfo

		/// <summary>
		/// Name of method to use in documentation
		/// </summary>
		public string DocumentationName => this.Name;

		/// <summary>
		/// Full name of method.
		/// </summary>
		public string FullName => this.fileName + "#" + this.Name;

		/// <summary>
		/// Type of return value.
		/// </summary>
		public Type ReturnType => typeof(Dictionary<string, object?>);

		/// <summary>
		/// Return parameter
		/// </summary>
		public IProtectedParameterInfo ReturnParameter => new DynamicReturnParameterInfo(this);

		/// <summary>
		/// Web service hosting the method.
		/// </summary>
		public JsonRpcWebService WebService => this.mcpServer!;

		/// <summary>
		/// Executes the method.
		/// </summary>
		/// <param name="WebService">Web service</param>
		/// <param name="Parameters">Parameters</param>
		/// <returns>Return value from method.</returns>
		public async Task<object?> Execute(JsonRpcWebService WebService, object?[]? Parameters)
		{
			McpVariables Variables = new McpVariables(this.mcpServer!.CommonVariables,
				Parameters);

			await Variables.CheckAuthenticatedUser(this.mcpServer!);

			if (!(Parameters is null))
				this.input!.SetArguments(Variables, Parameters);

			await this.onExecute!.EvaluateAsync(Variables);

			Dictionary<string, object?> Result = new Dictionary<string, object?>();
			this.output!.GetProperties(Variables, Result);

			return Result;
		}

		/// <summary>
		/// Gets available parameters.
		/// </summary>
		/// <returns>Array of parameters.</returns>
		public IProtectedParameterInfo[] GetParameters()
		{
			int i, c = this.input!.Count;
			IProtectedParameterInfo[] Parameters = new IProtectedParameterInfo[c +
				McpVariables.NrSpecialArguments];

			McpVariables.SetSpecialArguments(Parameters);

			for (i = 0; i < c; i++)
				Parameters[i + McpVariables.NrSpecialArguments] = this.input.Arguments[i];

			return Parameters;
		}

		/// <summary>
		/// Gets available documentation for the method. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		public KeyValuePair<bool, string>[] GetMethodDocumentation()
		{
			return Array.Empty<KeyValuePair<bool, string>>();
		}

		/// <summary>
		/// Gets required privileges for the user calling the method, if any.
		/// If no privilege requirements are found, null is returned.
		/// </summary>
		/// <returns>Array of required privileges, or null if none.</returns>
		public string[]? GetRequiredPrivileges()
		{
			return this.RequiredPrivileges.Length == 0 ? null : this.RequiredPrivileges;
		}

		/// <summary>
		/// Gets available documentation for the return value. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		public KeyValuePair<bool, string>[] GetReturnValueDocumentation()
		{
			// TODO: Return value documentation.
			return Array.Empty<KeyValuePair<bool, string>>();
		}

		#endregion
	}
}
