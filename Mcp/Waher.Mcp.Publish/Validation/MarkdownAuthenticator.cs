using System.Threading.Tasks;
using Waher.Content.Markdown;
using Waher.Script;

namespace Waher.Mcp.Publish.Validation
{
	/// <summary>
	/// Markdown authenticator
	/// </summary>
	public class MarkdownAuthenticator : WebScriptAuthenticator
	{
		/// <summary>
		/// Markdown authenticator
		/// </summary>
		public MarkdownAuthenticator()
			: base()
		{
		}

		/// <summary>
		/// Analyzes the full contents.
		/// </summary>
		/// <param name="Contents">Contents.</param>
		public override async Task AnalyzeContents(string Contents)
		{
			if (this.Authentication && this.Authorization)
				return;	// Managed by script.

			MarkdownSettings Settings = new MarkdownSettings(null, true, new Variables());
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Contents, Settings);

			if ((Doc.UserVariable?.Length ?? 0) > 0)
				this.Authentication = true;

			if ((Doc.Privileges?.Length ?? 0) > 0)
				this.Authorization = true;
		}
	}
}
