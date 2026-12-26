using System;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Script;
using Waher.Script.Exceptions;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Contains executable script.
	/// </summary>
	public class OnExecute
	{
		private readonly string script;
		private readonly Expression? parsed;
		private readonly string sessionVariable;
		private readonly string userVariable;
		private readonly string callVariable;
		private readonly string requestVariable;
		private readonly string responseVariable;
		private readonly string metaDataVariable;
		private readonly string idVariable;

		/// <summary>
		/// Contains executable script.
		/// </summary>
		public OnExecute()
		{
			this.sessionVariable = string.Empty;
			this.userVariable = string.Empty;
			this.callVariable = string.Empty;
			this.requestVariable = string.Empty;
			this.responseVariable = string.Empty;
			this.metaDataVariable = string.Empty;
			this.idVariable = string.Empty;

			this.script = string.Empty;
			this.parsed = null;
		}

		/// <summary>
		/// Contains executable script.
		/// </summary>
		/// <param name="Xml">XML definition.</param>
		/// <param name="Source">Source of script, used in error messages.</param>
		public OnExecute(XmlElement Xml, string Source)
		{
			this.sessionVariable = XML.Attribute(Xml, "sessionVariable");
			this.userVariable = XML.Attribute(Xml, "userVariable");
			this.callVariable = XML.Attribute(Xml, "callVariable");
			this.requestVariable = XML.Attribute(Xml, "requestVariable");
			this.responseVariable = XML.Attribute(Xml, "responseVariable");
			this.metaDataVariable = XML.Attribute(Xml, "metaDataVariable");
			this.idVariable = XML.Attribute(Xml, "idVariable");

			this.script = Xml.InnerText.Trim();
			this.parsed = string.IsNullOrEmpty(this.script) ? null : new Expression(this.script, Source);
		}

		/// <summary>
		/// Variable to put the MCP session in.
		/// </summary>
		public string SessionVariable => this.sessionVariable;

		/// <summary>
		/// Variable to put the authenticated user in.
		/// </summary>
		public string UserVariable => this.userVariable;

		/// <summary>
		/// Variable to put the MCP call object in.
		/// </summary>
		public string CallVariable => this.callVariable;

		/// <summary>
		/// Variable to put the HTTP request object in.
		/// </summary>
		public string RequestVariable => this.requestVariable;

		/// <summary>
		/// Variable to put the HTTP response object in.
		/// </summary>
		public string ResponseVariable => this.responseVariable;

		/// <summary>
		/// Variable to put the meta data object in.
		/// </summary>
		public string MetaDataVariable => this.metaDataVariable;

		/// <summary>
		/// Variable to put the JSON-RPC Id in.
		/// </summary>
		public string IdVariable => this.idVariable;

		/// <summary>
		/// Evaluates the expression.
		/// </summary>
		/// <param name="Variables">Current set of variables.</param>
		public async Task EvaluateAsync(McpVariables Variables)
		{
			if (!string.IsNullOrEmpty(this.sessionVariable))
				Variables[this.sessionVariable] = Variables.Session;

			if (!string.IsNullOrEmpty(this.userVariable))
				Variables[this.userVariable] = Variables.User;

			if (!string.IsNullOrEmpty(this.callVariable))
				Variables[this.callVariable] = Variables.Call;

			if (!string.IsNullOrEmpty(this.requestVariable))
				Variables[this.requestVariable] = Variables.Request;

			if (!string.IsNullOrEmpty(this.responseVariable))
				Variables[this.responseVariable] = Variables.Response;

			if (!string.IsNullOrEmpty(this.metaDataVariable))
				Variables[this.metaDataVariable] = Variables.MetaData;

			if (!string.IsNullOrEmpty(this.idVariable))
				Variables[this.idVariable] = Variables.Id;

			if (this.parsed is null)
				return;

			try
			{
				await this.parsed.EvaluateAsync(Variables);
			}
			catch (ScriptRuntimeErrorException)
			{
				throw;  // Message written by the author of the script, using error(Message).
			}
			catch (ScriptRuntimeException ex)
			{
				// The message contains the script that failed. It is meant for the author of the 
				// script, not for clients.

				Log.Exception(ex, this.parsed.Source, Variables.User?.UserName ?? string.Empty);

				throw new Exception(GetMessage(ex), ex);
			}
		}

		/// <summary>
		/// Gets the message of a script exception, without the script and its source.
		/// </summary>
		/// <param name="ex">Script exception</param>
		/// <returns>Message</returns>
		private static string GetMessage(ScriptRuntimeException ex)
		{
			string Message = ex.Message;
			int i = Message.IndexOf(" (Source: ");
			int j = Message.IndexOf("\r\n\r\n");

			if (i < 0 || (j >= 0 && j < i))
				i = j;

			return i < 0 ? Message : Message.Substring(0, i);
		}
	}
}
