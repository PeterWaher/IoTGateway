using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Content.Markdown;
using Waher.Content.Markdown.Model;
using Waher.Content.Markdown.Model.BlockElements;
using Waher.Content.Markdown.Model.SpanElements;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;
using Waher.Script;

namespace Waher.Mcp.Publish.Validation
{
	/// <summary>
	/// Markdown authenticator
	/// </summary>
	public class MarkdownAuthenticator : WebScriptAuthenticator
	{
		// Script and Init headers are found in the same way as when Markdown is preprocessed.

		private static readonly Regex endOfHeader = new Regex(@"\n\s*\n", RegexOptions.Multiline | RegexOptions.Compiled);
		private static readonly Regex scriptHeader = new Regex(@"^(([Ss][Cc][Rr][Ii][Pp][Tt])|([Ii][Nn][Ii][Tt])):\s*(?'ScriptFile'[^\r\n]*)", RegexOptions.Multiline | RegexOptions.Compiled);

		private static readonly string[] scriptExtensions = new string[] { ".script", ".ws" };
		private static readonly string[] markdownExtensions = new string[] { ".md", ".markdown" };

		private string? unknownScript = null;

		/// <summary>
		/// Markdown authenticator
		/// </summary>
		public MarkdownAuthenticator()
			: base()
		{
		}

		/// <summary>
		/// Any error message
		/// </summary>
		public override string? Message
		{
			get
			{
				string? s = base.Message;
				if (s is null)
					return null;

				return s + " Markdown files must use the UserVariable and Privilege headers. If they " +
					"contain script in double curly braces, which is evaluated before these headers are " +
					"checked, the first script must also authenticate the user and authorize access.";
			}
		}

		/// <summary>
		/// Describes what in the contents can run script that is not known when the contents
		/// are published, or null, if there is no such thing.
		/// </summary>
		public override string? UnknownScript => this.unknownScript;

		/// <summary>
		/// Analyzes the full contents.
		/// </summary>
		/// <param name="Contents">Contents, without script that has already been processed.</param>
		/// <param name="HasScript">If script has already been processed.</param>
		/// <returns>Script found in the contents, that remains to be processed.</returns>
		public override async Task<Expression[]> AnalyzeContents(string Contents, bool HasScript)
		{
			// Inline script is only recognized if there are variables. No script is evaluated.

			MarkdownSettings Settings = new MarkdownSettings(null, true, new Variables())
			{
				AuthorizeExpression = (Expression) => Task.FromResult(Expression.Root)
			};
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Contents, Settings, typeof(Exception));
			ChunkedList<Expression> Result = new ChunkedList<Expression>();

			if (Doc.UserVariable.Length > 0)
				this.Authentication = true;

			if (Doc.Privileges.Length > 0)
				this.Authorization = true;

			if (HasScript)
				this.unknownScript = "script in double curly braces, which can generate other script";

			Match M = endOfHeader.Match(Contents);
			if (M.Success)
			{
				foreach (Match Header in scriptHeader.Matches(Contents[..M.Index]))
					this.CheckReference(Header.Groups["ScriptFile"].Value, scriptExtensions);
			}

			foreach (string FileName in Doc.GetMetaData("Master"))
				this.CheckReference(FileName, markdownExtensions);

			foreach (string FileName in Doc.GetMetaData("Login"))
				this.CheckReference(FileName, markdownExtensions);

			Doc.ForEach((Element, _) =>
			{
				if (Element is InlineScript InlineScript)
					Result.Add(InlineScript.Expression);
				else if (Element is CodeBlock CodeBlock)
				{
					if (EvaluatesScript(CodeBlock.Language))
						this.unknownScript ??= "a code block of type " + CodeBlock.Language;
				}
				else if (Element is Multimedia Multimedia)
				{
					foreach (MultimediaItem Item in Multimedia.Items)
					{
						if (Item.ContentType == MarkdownCodec.ContentType)
							this.CheckReference(Item.Url.Split('?')[0], markdownExtensions);
					}
				}

				return true;
			}, null);

			return Result.ToArray();
		}

		/// <summary>
		/// Checks a reference to a file, whose script is evaluated together with the contents. Script
		/// has been checked in published script files and Markdown files, but not in other files.
		/// </summary>
		/// <param name="FileName">Referenced file.</param>
		/// <param name="Extensions">Extensions of files that have been checked.</param>
		private void CheckReference(string FileName, string[] Extensions)
		{
			if (!IsPublished(FileName, Extensions))
			{
				this.unknownScript ??= "a reference to " + FileName + " (only references to published files of type " +
					string.Join(" or ", Extensions) + " can be checked)";
			}
		}

		private static bool IsPublished(string FileName, string[] Extensions)
		{
			string[] Names = FileName.Split('/', '\\');
			int i = Names.Length > 1 && string.IsNullOrEmpty(Names[0]) ? 1 : 0;     // A slash refers to the root folder.

			while (i < Names.Length)
			{
				if (!Files.IsSafeName(Names[i++]))
					return false;
			}

			return !FileName.Contains('#') &&
				Array.IndexOf(Extensions, Path.GetExtension(FileName).ToLowerInvariant()) >= 0;
		}

		private static bool EvaluatesScript(string Language)
		{
			if (string.IsNullOrEmpty(Language))
				return false;

			foreach (Type T in Types.GetTypesImplementingInterface(typeof(ICodeContent)))
			{
				if (Types.GetDefaultConstructor(T)?.Invoke(Types.NoParameters) is ICodeContent Content &&
					Content.EvaluatesScript &&
					Content.Supports(Language) > Grade.NotAtAll)
				{
					return true;
				}
			}

			return false;
		}
	}
}
