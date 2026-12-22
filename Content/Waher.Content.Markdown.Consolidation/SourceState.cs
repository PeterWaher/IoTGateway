using System;
using System.Threading.Tasks;
using Waher.Runtime.Collections;

namespace Waher.Content.Markdown.Consolidation
{
	/// <summary>
	/// Maintains the state of one source.
	/// </summary>
	public class SourceState
	{
		private readonly ChunkedList<DocumentInformation> documents = new ChunkedList<DocumentInformation>();
		private readonly DocumentInformation[] defaults;
		private readonly string source;
		private Tuple<DocumentInformation, string> firstText = null;
		private readonly bool isDefault;

		/// <summary>
		/// Maintains the state of one source.
		/// </summary>
		/// <param name="Source">Source</param>
		/// <param name="IsDefault">If the content is default content (true), or reported content (false).</param>
		public SourceState(string Source, bool IsDefault)
			: this(Source, IsDefault, null)
		{
		}

		/// <summary>
		/// Maintains the state of one source.
		/// </summary>
		/// <param name="Source">Source</param>
		/// <param name="IsDefault">If the content is default content (true), or reported content (false).</param>
		/// <param name="Defaults">Default content to present, as long as the source has only reported error messages,
		/// or null if no default content has been added for the source.</param>
		public SourceState(string Source, bool IsDefault, DocumentInformation[] Defaults)
		{
			this.source = Source;
			this.isDefault = IsDefault;
			this.defaults = Defaults;
		}

		/// <summary>
		/// Source
		/// </summary>
		public string Source => this.source;

		/// <summary>
		/// If the content is default content (true), or reported content (false).
		/// </summary>
		public bool IsDefault => this.isDefault;

		/// <summary>
		/// Markdown text of the first document that is not an error message (see <see cref="FirstContentDocument"/>).
		/// </summary>
		public async Task<string> GetFirstText()
		{
			DocumentInformation First = this.FirstContentDocument;
			MarkdownDocument Doc = First?.Markdown;
			if (Doc is null)
				return string.Empty;

			Tuple<DocumentInformation, string> Cached = this.firstText;
			if (!(Cached is null) && Cached.Item1 == First)
				return Cached.Item2;

			string Text = await Doc.GenerateMarkdown(false);
			this.firstText = new Tuple<DocumentInformation, string>(First, Text);

			return Text;
		}

		/// <summary>
		/// First document.
		/// </summary>
		public DocumentInformation FirstDocument
		{
			get
			{
				lock (this.documents)
				{
					if (this.documents.Count == 0)
						return null;
					else
						return this.documents[0];
				}
			}
		}

		/// <summary>
		/// Available documents from source.
		/// </summary>
		public DocumentInformation[] Documents
		{
			get
			{
				lock (this.documents)
				{
					return this.documents.ToArray();
				}
			}
		}

		/// <summary>
		/// First document that is not an error message. If the source has only reported error messages, the first
		/// default document is returned, if any.
		/// </summary>
		public DocumentInformation FirstContentDocument
		{
			get
			{
				lock (this.documents)
				{
					foreach (DocumentInformation Doc in this.documents)
					{
						if (!this.IsError(Doc))
							return Doc;
					}

					if (this.defaults is null || this.defaults.Length == 0)
						return null;
					else
						return this.defaults[0];
				}
			}
		}

		/// <summary>
		/// If the source has only reported error messages, and no default content has been added for the source.
		/// Such sources are only presented in the table of error messages.
		/// </summary>
		public bool OnlyErrors
		{
			get
			{
				if (this.isDefault || !(this.defaults is null))
					return false;

				lock (this.documents)
				{
					if (this.documents.Count == 0)
						return false;

					foreach (DocumentInformation Doc in this.documents)
					{
						if (!Doc.IsError)
							return false;
					}

					return true;
				}
			}
		}

		/// <summary>
		/// Documents that are not error messages. If the source has only reported error messages, any default
		/// documents are returned.
		/// </summary>
		public DocumentInformation[] ContentDocuments
		{
			get
			{
				lock (this.documents)
				{
					return this.GetContentDocumentsLocked();
				}
			}
		}

		/// <summary>
		/// Error messages reported by the source.
		/// </summary>
		public DocumentInformation[] ErrorDocuments
		{
			get
			{
				lock (this.documents)
				{
					ChunkedList<DocumentInformation> Result = new ChunkedList<DocumentInformation>();

					foreach (DocumentInformation Doc in this.documents)
					{
						if (this.IsError(Doc))
							Result.Add(Doc);
					}

					return Result.ToArray();
				}
			}
		}

		private bool IsError(DocumentInformation Doc)
		{
			return !this.isDefault && Doc.IsError;
		}

		private DocumentInformation[] GetContentDocumentsLocked()
		{
			ChunkedList<DocumentInformation> Result = null;

			foreach (DocumentInformation Doc in this.documents)
			{
				if (this.IsError(Doc))
					continue;

				Result ??= new ChunkedList<DocumentInformation>();
				Result.Add(Doc);
			}

			if (!(Result is null))
				return Result.ToArray();
			else if (this.defaults is null)
				return Array.Empty<DocumentInformation>();
			else
				return (DocumentInformation[])this.defaults.Clone();
		}

		/// <summary>
		/// Gets the type of the content of the source. Error messages do not affect the type.
		/// </summary>
		/// <returns>Content type.</returns>
		private DocumentType GetTypeLocked()
		{
			DocumentInformation[] Content = this.GetContentDocumentsLocked();

			switch (Content.Length)
			{
				case 0:
					return DocumentType.Empty;

				case 1:
					return Content[0].Type;

				default:
					return DocumentType.Complex;
			}
		}

		/// <summary>
		/// Adds a markdown document from the source.
		/// </summary>
		/// <param name="Markdown">Markdown document.</param>
		/// <param name="Id">Optional ID of document.</param>
		/// <returns>Consolidated document type.</returns>
		public async Task<DocumentType> Add(MarkdownDocument Markdown, string Id)
		{
			DocumentInformation Info = await DocumentInformation.CreateAsync(Markdown, Id);

			lock (this.documents)
			{
				this.documents.Add(Info);

				return this.GetTypeLocked();
			}
		}

		/// <summary>
		/// Updates a markdown document from the source. If not found, it is added.
		/// </summary>
		/// <param name="Markdown">Markdown document.</param>
		/// <param name="Id">Optional ID of document.</param>
		/// <returns>Consolidated document type.</returns>
		public async Task<DocumentType> Update(MarkdownDocument Markdown, string Id)
		{
			if (string.IsNullOrEmpty(Id))
				return await this.Add(Markdown, Id);

			DocumentInformation Info = await DocumentInformation.CreateAsync(Markdown, Id);
			DocumentInformation Info2;
			int i, c;

			lock (this.documents)
			{
				c = this.documents.Count;
				for (i = 0; i < c; i++)
				{
					Info2 = this.documents[i];
					if (Info2.Id == Id)
					{
						this.documents[i] = Info;

						return this.GetTypeLocked();
					}
				}

				this.documents.Add(Info);

				return this.GetTypeLocked();
			}
		}
	}
}
