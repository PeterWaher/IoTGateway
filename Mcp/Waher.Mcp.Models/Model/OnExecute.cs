using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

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
		public OnExecute(XmlElement Xml)
		{
			this.sessionVariable = XML.Attribute(Xml, "sessionVariable");
			this.userVariable = XML.Attribute(Xml, "userVariable");
			this.callVariable = XML.Attribute(Xml, "callVariable");
			this.requestVariable = XML.Attribute(Xml, "requestVariable");
			this.responseVariable = XML.Attribute(Xml, "responseVariable");
			this.metaDataVariable = XML.Attribute(Xml, "metaDataVariable");
			this.idVariable = XML.Attribute(Xml, "idVariable");

			this.script = Xml.InnerText.Trim();
			this.parsed = new Expression(this.script);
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

			if (!(this.parsed is null))
				await this.parsed.EvaluateAsync(Variables);
		}
	}
}
