using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Markdown;
using Waher.Content.Xml;
using Waher.Networking.HTTP.JsonRpc;
using Waher.Networking.HTTP.JsonRpc.Methods;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents an MCP server prompt, defined in XML.
	/// </summary>
	public class DynamicPrompt : IProtectedMethodInfo, IModelParameter
	{
		private readonly string fileName;
		private readonly Input input;
		private readonly PromptMessage[] messages;
		private McpServerModel? mcpServer;

		/// <summary>
		/// Represents an MCP server prompt, defined in XML.
		/// </summary>
		/// <param name="Xml">XML definition.</param>
		/// <param name="FileName">Name of the file containing the XML definition.</param>
		public DynamicPrompt(XmlElement Xml, string FileName)
		{
			ChunkedList<string> RequiredPrivileges = new ChunkedList<string>();
			ChunkedList<PromptMessage> PromptMessages = new ChunkedList<PromptMessage>();
			ChunkedList<KeyValuePair<string, object>> MetaData = new ChunkedList<KeyValuePair<string, object>>();

			this.fileName = FileName;
			this.input = new Input();

			this.Name = ModelXml.GetMethodName(Xml);
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
			this.IconsMethod = ModelXml.GetIconsMethod(Xml);

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				switch (E.LocalName)
				{
					case "RequiredPrivilege":
						RequiredPrivileges.Add(ModelXml.GetPrivilege(E));
						break;

					case nameof(Input):
						this.input = new Input(E);
						break;

					case nameof(PromptMessage):
						PromptMessages.Add(new PromptMessage(E, this.FullName));
						break;

					case nameof(MetaData):
						MetaData.Add(ModelXml.GetMetaData(E));
						break;

					default:
						throw new Exception("Unrecognized element: " + E.LocalName);
				}
			}

			this.RequiredPrivileges = RequiredPrivileges.ToArray();
			this.messages = PromptMessages.ToArray();
			this.MetaData = MetaData.ToArray();
		}

		/// <summary>
		/// Name of prompt
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// A human-readable title for the prompt.
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// A human-readable description for the prompt.
		/// </summary>
		public string Description { get; }

		/// <summary>
		/// Name of method that returns an Icon?, an an Icon[]? or an Icons? resource 
		/// representing the prompt. If null or empty, the icon of the MCP server will 
		/// be used.
		/// </summary>
		public string IconsMethod { get; }

		/// <summary>
		/// Meta-data associated with prompt.
		/// </summary>
		public KeyValuePair<string, object>[] MetaData { get; }

		/// <summary>
		/// Required privileges.
		/// </summary>
		public string[] RequiredPrivileges { get; }

		/// <summary>
		/// Registers the prompt on the MCP Server.
		/// </summary>
		/// <param name="McpServer">MCP Server.</param>
		public void Register(McpServerModel McpServer)
		{
			this.mcpServer = McpServer;

			McpServerPromptAttribute Attribute = new McpServerPromptAttribute(this.Title,
				this.Description, this.IconsMethod, this.MetaData);

			McpServer.RegisterPrompt(this, Attribute);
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
		public Type ReturnType => typeof(Networking.HTTP.Mcp.Model.PromptMessage[]);

		/// <summary>
		/// Return parameter
		/// </summary>
		public IProtectedParameterInfo ReturnParameter => 
			new DynamicReturnParameterInfo(this.Name + "PromptMessages", this.ReturnType, this);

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
			McpVariables Variables = await this.mcpServer!.CreateVariables(this.input, Parameters);
			int i, c = this.messages.Length;
			Networking.HTTP.Mcp.Model.PromptMessage[] Result = 
				new Networking.HTTP.Mcp.Model.PromptMessage[c];

			for (i = 0; i < c; i++)
				Result[i] = await this.messages[i].GetMessage(Variables);

			return Result;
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
		/// Gets available parameters.
		/// </summary>
		/// <returns>Array of parameters.</returns>
		public IProtectedParameterInfo[] GetParameters()
		{
			return this.input.GetParameters();
		}

		/// <summary>
		/// Gets required privileges for the user calling the method, if any.
		/// If no privilege requirements are found, null is returned.
		/// </summary>
		/// <returns>Array of required privileges, or null if none.</returns>
		public string[]? GetRequiredPrivileges()
		{
			return this.RequiredPrivileges.Length > 0 ? this.RequiredPrivileges : null;
		}

		/// <summary>
		/// Gets available documentation for the return value. Value represents documentation text,
		/// and Key represents if the documentation is in Markdown format (true) or 
		/// plain text (false).
		/// </summary>
		/// <returns>Array of documentation entries.</returns>
		public KeyValuePair<bool, string>[] GetReturnValueDocumentation()
		{
			return this.ReturnParameter.GetDocumentation();
		}

		#endregion

		#region IModelParameter

		string IModelParameter.MarkdownDescription => MarkdownDocument.Encode(this.Description);

		void IModelParameter.Annotate(Dictionary<string, object?> Schema)
		{
			// The title and description of the prompt describe the messages it returns.
		}

		#endregion
	}
}
