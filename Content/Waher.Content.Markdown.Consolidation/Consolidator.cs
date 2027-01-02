using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Content.Markdown.Functions;
using Waher.Content.Markdown.Model;
using Waher.Events;
using Waher.Layout.Layout2D.Functions;
using Waher.Runtime.Collections;
using Waher.Runtime.Threading;
using Waher.Script;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Graphs;
using Waher.Script.Objects.VectorSpaces;
using Waher.Script.Operators.Vectors;

namespace Waher.Content.Markdown.Consolidation
{
	/// <summary>
	/// Consolidates Markdown from multiple sources, sharing the same thread.
	/// </summary>
	public class Consolidator : IConsolidator
	{
		private readonly string threadId;
		private readonly SortedDictionary<string, SourceState> sources = new SortedDictionary<string, SourceState>();
		private readonly Dictionary<string, int> colorIndices = new Dictionary<string, int>();
		private readonly SortedDictionary<int, string> legend = new SortedDictionary<int, string>();
		private readonly MultiReadSingleWriteObject synchObject;
		private readonly int maxPaletteSize;
		private DocumentType type = DocumentType.Empty;
		private SKColor[] palette = null;
		private object tag = null;
		private int nrTop = 0;
		private int nrBottom = 0;
		private bool filterSources = false;

		/// <summary>
		/// Consolidates Markdown from multiple sources, sharing the same thread. In graphs, sources are given colors in the order
		/// in which they report their graphs.
		/// </summary>
		/// <param name="ThreadId">Thread ID</param>
		/// <param name="MaxPaletteSize">Maximum PaletteSize</param>
		public Consolidator(string ThreadId, int MaxPaletteSize)
		{
			this.synchObject = new MultiReadSingleWriteObject(this);
			this.threadId = ThreadId;
			this.maxPaletteSize = MaxPaletteSize;
		}

		/// <summary>
		/// Consolidates Markdown from multiple sources, sharing the same thread. In graphs, the color of each source is determined
		/// from the start, by the names of the possible sources. Consolidators created with the same names use the same colors,
		/// regardless of which sources report graphs, and in which order.
		/// </summary>
		/// <param name="ThreadId">Thread ID</param>
		/// <param name="Sources">Names of possible sources, in any order.</param>
		public Consolidator(string ThreadId, IEnumerable<string> Sources)
		{
			this.synchObject = new MultiReadSingleWriteObject(this);
			this.threadId = ThreadId;

			foreach (string Source in new SortedSet<string>(Sources, Comparer<string>.Create(CompareNames)))
				this.colorIndices[Source] = this.colorIndices.Count;

			this.maxPaletteSize = Math.Max(this.colorIndices.Count, 12);
		}

		/// <summary>
		/// Compares the names of two sources. The order is alphabetical, and does not depend on language settings.
		/// </summary>
		/// <param name="Name1">First name.</param>
		/// <param name="Name2">Second name.</param>
		/// <returns>Negative, zero or positive value, depending on the order of the names.</returns>
		private static int CompareNames(string Name1, string Name2)
		{
			int Result = string.Compare(Name1, Name2, StringComparison.OrdinalIgnoreCase);

			return Result == 0 ? string.CompareOrdinal(Name1, Name2) : Result;
		}

		/// <summary>
		/// Thread ID
		/// </summary>
		public string ThreadId => this.threadId;

		/// <summary>
		/// Consolidated sources.
		/// </summary>
		public async Task<string[]> GetSources()
		{
			await this.synchObject.BeginRead();
			try
			{
				string[] Result = new string[this.sources.Count];
				this.sources.Keys.CopyTo(Result, 0);
				return Result;
			}
			finally
			{
				await this.synchObject.EndRead();
			}
		}

		/// <summary>
		/// Number of sources that have reported content.
		/// </summary>
		public async Task<int> GetNrReportedSources()
		{
			await this.synchObject.BeginRead();
			try
			{
				int Result = 0;

				foreach (SourceState State in this.sources.Values)
				{
					if (!State.IsDefault)
						Result++;
				}

				return Result;
			}
			finally
			{
				await this.synchObject.EndRead();
			}
		}

		/// <summary>
		/// Sources that have reported content.
		/// </summary>
		public async Task<string[]> GetReportedSources()
		{
			await this.synchObject.BeginRead();
			try
			{
				ChunkedList<string> Result = new ChunkedList<string>();

				foreach (KeyValuePair<string, SourceState> P in this.sources)
				{
					if (!P.Value.IsDefault)
						Result.Add(P.Key);
				}

				return Result.ToArray();
			}
			finally
			{
				await this.synchObject.EndRead();
			}
		}

		/// <summary>
		/// If input should be restricted to a defined set of sources.
		/// </summary>
		public bool FilterSources
		{
			get => this.filterSources;
			set => this.filterSources = value;
		}

		/// <summary>
		/// External tag object that can be tagged to the object by its owner.
		/// </summary>
		public object Tag
		{
			get => this.tag;
			set => this.tag = value;
		}

		/// <summary>
		/// Adds incoming markdown information.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Markdown">Markdown document.</param>
		/// <returns>If the source is new.</returns>
		public Task<bool> Add(string Source, MarkdownDocument Markdown)
		{
			return this.Add(Source, Markdown, string.Empty);
		}

		/// <summary>
		/// Adds incoming markdown information.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Markdown">Markdown document.</param>
		/// <param name="Id">Optional ID of document.</param>
		/// <returns>If the source is new.</returns>
		public Task<bool> Add(string Source, MarkdownDocument Markdown, string Id)
		{
			return this.Add(Source, Markdown, Id, false, false);
		}

		/// <summary>
		/// Adds incoming markdown information.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Text">Text input.</param>
		/// <returns>If the source is new.</returns>
		public Task<bool> Add(string Source, string Text)
		{
			return this.Add(Source, Text, string.Empty);
		}

		/// <summary>
		/// Adds incoming markdown information.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Text">Text input.</param>
		/// <param name="Id">Optional ID of document.</param>
		/// <returns>If the source is new.</returns>
		public Task<bool> Add(string Source, string Text, string Id)
		{
			return this.Add(Source, Text, Id, false, false);
		}

		/// <summary>
		/// Updates incoming markdown information.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Markdown">Markdown document.</param>
		/// <param name="Id">Optional ID of document.</param>
		/// <returns>If the source is new.</returns>
		public Task<bool> Update(string Source, MarkdownDocument Markdown, string Id)
		{
			return this.Add(Source, Markdown, Id, true, false);
		}

		/// <summary>
		/// Updates incoming markdown information.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Text">Text input.</param>
		/// <param name="Id">Optional ID of document.</param>
		/// <returns>If the source is new.</returns>
		public Task<bool> Update(string Source, string Text, string Id)
		{
			return this.Add(Source, Text, Id, true, false);
		}

		/// <summary>
		/// Adds incoming markdown information.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Text">Text input.</param>
		/// <param name="Id">Optional ID of document.</param>
		/// <param name="Update">If a document should be updated.</param>
		/// <param name="IsDefault">If the content is default content (true), or reported content (false).</param>
		/// <returns>If the source is new.</returns>
		private async Task<bool> Add(string Source, string Text, string Id, bool Update, bool IsDefault)
		{
			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Text, new MarkdownSettings(null, false));	// No meta-data headers in chat messages.
			return await this.Add(Source, Doc, Id, Update, IsDefault);
		}

		/// <summary>
		/// Adds default markdown to present, until a proper response is returned.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Text">Text input.</param>
		/// <returns>If the source is new.</returns>
		public Task<bool> AddDefault(string Source, string Text)
		{
			return this.Add(Source, Text, string.Empty, false, true);
		}

		/// <summary>
		/// Adds default markdown to present, until a proper response is returned.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Markdown">Markdown document.</param>
		/// <returns>If the source is new.</returns>
		public Task<bool> AddDefault(string Source, MarkdownDocument Markdown)
		{
			return this.Add(Source, Markdown, string.Empty, false, true);
		}

		/// <summary>
		/// Adds incoming markdown information.
		/// </summary>
		/// <param name="Source">Source of information.</param>
		/// <param name="Markdown">Markdown document.</param>
		/// <param name="Id">Optional ID of document.</param>
		/// <param name="Update">If a document should be updated.</param>
		/// <param name="IsDefault">If the content is default content (true), or reported content (false).</param>
		/// <returns>If the source is new.</returns>
		private async Task<bool> Add(string Source, MarkdownDocument Markdown, string Id, bool Update, bool IsDefault)
		{
			DocumentType Type;
			bool Result;

			await this.synchObject.BeginWrite();
			try
			{
				if ((Result = !this.sources.TryGetValue(Source, out SourceState State)) || State.IsDefault)
				{
					if (Result && this.filterSources)
						return false;

					// Default content remains as long as the source only reports error messages.

					State = new SourceState(Source, IsDefault, Result || IsDefault ? null : State.Documents);
					this.sources[Source] = State;
				}

				if (Markdown is null)
					return false;

				if (Update)
					Type = await State.Update(Markdown, Id);
				else
					Type = await State.Add(Markdown, Id);

				if ((int)(this.type & Type) != 0)
					this.type = (DocumentType)Math.Max((int)this.type, (int)Type);
				else
					this.type = DocumentType.Complex;

				this.nrTop = 0;
				this.nrBottom = 0;

				switch (this.type)
				{
					case DocumentType.SingleCode:
						int i, c, d, d0 = 0;
						bool First = true;
						string[] Rows0 = null;
						string[] Rows;

						foreach (SourceState Info in this.sources.Values)
						{
							DocumentInformation Doc = Info.FirstContentDocument;
							if (Doc is null)
								continue;

							Rows = Doc.Rows;
							d = Rows.Length;

							if (First)
							{
								First = false;
								this.nrTop = this.nrBottom = d;
								Rows0 = Rows;
								d0 = d;
							}
							else
							{
								c = Math.Min(this.nrTop, d);

								for (i = 0; i < c; i++)
								{
									if (Rows[i] != Rows0[i])
										break;
								}

								this.nrTop = i;

								c = Math.Min(this.nrBottom, d);

								for (i = 0; i < c; i++)
								{
									if (Rows[d - i - 1] != Rows0[d0 - i - 1])
										break;
								}

								this.nrBottom = i;
							}
						}

						if (this.nrTop < 1 || this.nrBottom <= 1)
							this.type = DocumentType.Complex;
						break;

					case DocumentType.SingleXml:
						if (this.GetNrContentSourcesLocked() >= 2)
							this.type = DocumentType.Complex;
						break;
				}
			}
			finally
			{
				await this.synchObject.EndWrite();
			}

			if (Update)
				await this.Raise(this.Updated, Source);
			else
				await this.Raise(this.Added, Source);

			return Result;
		}

		private int GetNrContentSourcesLocked()
		{
			int Result = 0;

			foreach (SourceState State in this.sources.Values)
			{
				if (!(State.FirstContentDocument is null))
					Result++;
			}

			return Result;
		}

		private Task Raise(EventHandlerAsync<SourceEventArgs> Handler, string Source)
		{
			return Handler.Raise(this, new SourceEventArgs(Source));
		}

		/// <summary>
		/// Event raised when content from a source has been added.
		/// </summary>
		public event EventHandlerAsync<SourceEventArgs> Added = null;

		/// <summary>
		/// Event raised when content from a source has been updated.
		/// </summary>
		public event EventHandlerAsync<SourceEventArgs> Updated = null;

		/// <summary>
		/// Generates consolidated markdown from all sources.
		/// </summary>
		/// <returns>Consolidated markdown.</returns>
		[Obsolete("Use GenerateMarkdownAsync() instead.")]
		public string GenerateMarkdown()
		{
			return this.GenerateMarkdownAsync().Result;
		}

		/// <summary>
		/// Generates consolidated markdown from all sources. Error messages reported by sources do not affect the
		/// consolidated content. They are presented in a separate table, after the consolidated content.
		/// </summary>
		/// <returns>Consolidated markdown.</returns>
		public async Task<string> GenerateMarkdownAsync()
		{
			StringBuilder Markdown = new StringBuilder();

			await this.GenerateAsync(Markdown, false);

			return Markdown.ToString();
		}

		/// <summary>
		/// Generates a consolidated script result from all sources. The result is the same as when converting the Markdown
		/// generated by <see cref="GenerateMarkdownAsync"/> to a script element. But when possible, a consolidated graph is
		/// returned as it is, as it takes time to convert a lot of data to text and back. The series of the graph can be changed,
		/// for example by script, without affecting the content of the consolidator. Its settings are shared with the graph of
		/// the first source.
		/// </summary>
		/// <returns>Consolidated result.</returns>
		public async Task<IElement> GenerateResultAsync()
		{
			StringBuilder Markdown = new StringBuilder();
			Graph2D G = await this.GenerateAsync(Markdown, true);

			if (G is null)
				return await FromMarkdown.Evaluate(Markdown.ToString(), null);

			// The Markdown only contains what follows the graph: The legend, and any table of error messages.

			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown.ToString());
			ChunkedList<IElement> Results = new ChunkedList<IElement>() { G };

			foreach (MarkdownElement E in Doc.Elements)
				Results.Add(await FromMarkdown.Evaluate(E));

			if (Results.Count == 1)
				return G;
			else
				return VectorDefinition.Encapsulate(Results, false, null);
		}

		/// <summary>
		/// Generates consolidated markdown from all sources.
		/// </summary>
		/// <param name="Markdown">Markdown output.</param>
		/// <param name="ReturnGraph">If a consolidated graph should be returned, if possible, instead of being included in the
		/// Markdown.</param>
		/// <returns>Consolidated graph, or null if all content is included in the Markdown.</returns>
		private async Task<Graph2D> GenerateAsync(StringBuilder Markdown, bool ReturnGraph)
		{
			Graph2D Result = null;

			await this.synchObject.BeginWrite();	// Assigns colors to sources and their graphs.
			try
			{
				switch (this.type)
				{
					case DocumentType.Empty:
						break;

					case DocumentType.SingleNumber:
					case DocumentType.SingleLine:

						Markdown.AppendLine("| Nr | Source | Response |");

						if (this.type == DocumentType.SingleNumber)
							Markdown.AppendLine("|---:|:-------|-------:|");
						else
							Markdown.AppendLine("|---:|:-------|:-------|");

						int Nr = 0;

						foreach (KeyValuePair<string, SourceState> P in this.sources)
						{
							if (P.Value.OnlyErrors)
								continue;

							Markdown.Append("| ");
							Markdown.Append((++Nr).ToString());
							Markdown.Append(" | `");
							Markdown.Append(P.Key);
							Markdown.Append("` | ");
							Markdown.Append((await P.Value.GetFirstText()).Trim());
							Markdown.AppendLine(" |");
						}
						break;

					case DocumentType.SingleParagraph:

						Markdown.AppendLine("| Nr | Source | Response |");
						Markdown.AppendLine("|---:|:-------|:-------|");

						Nr = 0;

						foreach (KeyValuePair<string, SourceState> P in this.sources)
						{
							if (P.Value.OnlyErrors)
								continue;

							Markdown.Append("| ");
							Markdown.Append((++Nr).ToString());
							Markdown.Append(" | `");
							Markdown.Append(P.Key);
							Markdown.Append("` | ");

							DocumentInformation First = P.Value.FirstContentDocument;

							if (!(First is null))
							{
								foreach (string Row in First.Rows)
								{
									Markdown.Append(Row);
									Markdown.Append("<br/>");
								}
							}

							Markdown.AppendLine("|");
						}
						break;

					case DocumentType.SingleCode:
					case DocumentType.SingleXml:

						ChunkedList<string> ConsolidatedRows = new ChunkedList<string>();
						ChunkedList<string[]> SourceRows = new ChunkedList<string[]>();

						foreach (SourceState State in this.sources.Values)
						{
							DocumentInformation First = State.FirstContentDocument;

							if (!(First is null))
								SourceRows.Add(First.Rows);
						}

						int j = 0;
						int d = SourceRows.Count;

						foreach (string[] Rows in SourceRows)
						{
							int i = 0;
							int c = Rows.Length;

							j++;
							if (j > 1)
								i += this.nrTop;

							if (j < d)
								c -= this.nrBottom;

							for (; i < c; i++)
								ConsolidatedRows.Add(Rows[i]);
						}

						if (ConsolidatedRows.Count > 0 &&
							ConsolidatedRows[0].StartsWith("```dot", StringComparison.OrdinalIgnoreCase))
						{
							OptimizeDotEdges(ConsolidatedRows);
						}

						foreach (string Row in ConsolidatedRows)
							Markdown.AppendLine(Row);
						break;

					case DocumentType.SingleTable:

						ConsolidatedTable Table = null;

						try
						{
							foreach (KeyValuePair<string, SourceState> P in this.sources)
							{
								foreach (DocumentInformation Doc in P.Value.ContentDocuments)
								{
									if (!(Doc?.Table is null))
									{
										if (Table is null)
											Table = await ConsolidatedTable.CreateAsync(P.Key, Doc.Table);
										else
											await Table.Add(P.Key, Doc.Table);
									}
								}
							}

							if (!(Table is null))
								await Table.Export(Markdown);
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
							this.GenerateComplexLocked(Markdown);
						}
						break;

					case DocumentType.SingleGraph:
						Graph G = null;

						try
						{
							int i;

							this.palette ??= CreatePalette(this.maxPaletteSize);

							foreach (KeyValuePair<string, SourceState> P in this.sources)
							{
								foreach (DocumentInformation Doc in P.Value.ContentDocuments)
								{
									if (!(Doc?.Graph is null))
									{
										// Once a source has a color, it keeps it.

										if (!this.colorIndices.TryGetValue(P.Key, out i))
											i = this.colorIndices.Count;

										if (Doc.Graph.TrySetDefaultColor(this.palette[i % this.maxPaletteSize]))
										{
											this.colorIndices[P.Key] = i;
											this.legend[i] = P.Key;
										}

										if (G is null)
											G = Doc.Graph;
										else
											G = (Graph)G.AddRightElementWise(Doc.Graph);
									}
								}
							}

							if (ReturnGraph)
								Result = this.GetIndependentGraphLocked(G);

							if (Result is null)
							{
								Markdown.AppendLine("```Graph");
								G.ToXml(Markdown);
								Markdown.AppendLine();
								Markdown.AppendLine("```");
							}

							if (this.legend.Count > 0)
							{
								string[] Labels = new string[this.legend.Count];
								SKColor[] Colors = new SKColor[this.legend.Count];
								
								i = 0;
								Markdown.AppendLine();

								foreach (KeyValuePair<int, string> P in this.legend)
								{
									Labels[i] = P.Value;
									Colors[i] = this.palette[P.Key % this.maxPaletteSize];
									i++;
								}

								string LegandXml = Legend.CreateLayout(Labels, Colors, SKColors.Black, 4, new Variables());

								Markdown.AppendLine("```layout");
								Markdown.AppendLine(LegandXml);
								Markdown.AppendLine("```");
								Markdown.AppendLine();
							}

							Markdown.AppendLine();
						}
						catch (Exception ex)
						{
							Log.Exception(ex);
							this.GenerateComplexLocked(Markdown);
						}
						break;

					case DocumentType.Complex:
					default:
						this.GenerateComplexLocked(Markdown);
						break;
				}

				this.GenerateErrorTableLocked(Markdown);
			}
			finally
			{
				await this.synchObject.EndWrite();
			}

			return Result;
		}

		/// <summary>
		/// Makes sure a consolidated graph can be changed without affecting the graphs of the sources. When graphs are added to
		/// each other, the result contains the same vectors and parameters as the original graphs.
		/// </summary>
		/// <param name="Graph">Consolidated graph.</param>
		/// <returns>Independent graph, or null if the graph needs to be converted to text and back.</returns>
		private Graph2D GetIndependentGraphLocked(Graph Graph)
		{
			// Stacked bars contain calculated sums. Their round-off errors would affect the labels of the axis, if the values were
			// not rounded, which they are when converted to text.

			if (!(Graph is Graph2D Result) || Result.Elementwise)
				return null;

			// If nothing has been added, the graph is the graph of the source.

			foreach (SourceState State in this.sources.Values)
			{
				foreach (DocumentInformation Doc in State.ContentDocuments)
				{
					if (ReferenceEquals(Doc?.Graph, Graph))
						return null;
				}
			}

			CopyVectors(Result.X);
			CopyVectors(Result.Y);

			int i, c = Result.Parameters.Count;

			for (i = 0; i < c; i++)
				Result.Parameters[i] = (object[])Result.Parameters[i].Clone();

			return Result;
		}

		/// <summary>
		/// Replaces vectors with copies.
		/// </summary>
		/// <param name="Vectors">Vectors to replace.</param>
		private static void CopyVectors(ChunkedList<IVector> Vectors)
		{
			int i, c = Vectors.Count;

			for (i = 0; i < c; i++)
			{
				IVector Vector = Vectors[i];

				// Series with measurements can be long. Their values are copied directly, without creating an object for each one.

				if (Vector is DoubleVector Numbers)
					Vectors[i] = new DoubleVector((double[])Numbers.Values.Clone());
				else if (Vector is DateTimeVector Timestamps)
					Vectors[i] = new DateTimeVector((DateTime[])Timestamps.Values.Clone());
				else
				{
					IElement[] Elements = new IElement[Vector.Dimension];
					Vector.VectorElements.CopyTo(Elements, 0);
					Vectors[i] = VectorDefinition.Encapsulate(Elements, true, null);
				}
			}
		}

		/// <summary>
		/// Presents error messages from sources in a separate table, after the consolidated content.
		/// </summary>
		/// <param name="Markdown">Markdown output.</param>
		private void GenerateErrorTableLocked(StringBuilder Markdown)
		{
			bool First = true;

			foreach (KeyValuePair<string, SourceState> P in this.sources)
			{
				foreach (DocumentInformation Doc in P.Value.ErrorDocuments)
				{
					if (First)
					{
						First = false;

						if (Markdown.Length > 0)
							Markdown.AppendLine();

						Markdown.AppendLine("| Source | Error |");
						Markdown.AppendLine("|:-------|:------|");
					}

					Markdown.Append("| `");
					Markdown.Append(P.Key);
					Markdown.Append("` | ");
					AppendTableCell(Markdown, Doc.Rows);
					Markdown.AppendLine(" |");
				}
			}
		}

		private static readonly Regex startTagRow = new Regex(@"^<[A-Za-z][A-Za-z0-9]*(\s[^<>]*)?(?<!/)>$", RegexOptions.Singleline | RegexOptions.Compiled);
		private static readonly Regex endTagRow = new Regex(@"^</[A-Za-z][A-Za-z0-9]*\s*>$", RegexOptions.Singleline | RegexOptions.Compiled);

		/// <summary>
		/// Formats Markdown rows so they fit in one table cell. Rows are separated by line breaks, except after rows that
		/// only open an HTML element or before rows that only close one. Rows in code blocks are presented as code.
		/// </summary>
		/// <param name="Markdown">Markdown output.</param>
		/// <param name="Rows">Markdown rows.</param>
		private static void AppendTableCell(StringBuilder Markdown, string[] Rows)
		{
			string Fence = null;
			bool LineBreak = false;
			bool StartTag;
			bool EndTag;
			string s;

			foreach (string Row in Rows)
			{
				if (Fence is null)
				{
					if (Row.StartsWith("```"))
					{
						Fence = DocumentInformation.GetCodeFence(Row);
						continue;
					}

					s = Row.Trim();
					if (string.IsNullOrEmpty(s))
						continue;

					s = EscapeVerticalBars(s);
					StartTag = startTagRow.IsMatch(s);
					EndTag = endTagRow.IsMatch(s);
				}
				else if (Row.TrimEnd() == Fence)
				{
					Fence = null;
					continue;
				}
				else
				{
					if (string.IsNullOrWhiteSpace(Row))
						continue;

					s = "<code>" + MarkdownDocument.Encode(Row) + "</code>";
					StartTag = false;
					EndTag = false;
				}

				if (LineBreak && !EndTag)
					Markdown.Append("<br/>");

				Markdown.Append(s);
				LineBreak = !StartTag;
			}
		}

		/// <summary>
		/// Escapes vertical bars in a Markdown row, so that the row can be placed in a table cell. Inline code containing
		/// vertical bars is converted to HTML, since characters cannot be escaped in inline code.
		/// </summary>
		/// <param name="Row">Markdown row.</param>
		/// <returns>Escaped row.</returns>
		private static string EscapeVerticalBars(string Row)
		{
			if (Row.IndexOf('|') < 0)
				return Row;

			StringBuilder sb = new StringBuilder();
			int i = 0;
			int c = Row.Length;
			int j, k, n;
			char ch;

			while (i < c)
			{
				ch = Row[i];

				if (ch == '\\' && i + 1 < c)
				{
					if (Row[i + 1] == '|')
						sb.Append("&#124;");
					else
					{
						sb.Append(ch);
						sb.Append(Row[i + 1]);
					}

					i += 2;
				}
				else if (ch == '`')
				{
					j = i;
					while (j < c && Row[j] == '`')
						j++;

					n = j - i;
					k = FindBacktickRun(Row, j, n);

					if (k < 0)
						sb.Append(Row, i, n);
					else
					{
						string Code = Row.Substring(j, k - j);

						if (Code.IndexOf('|') < 0)
							sb.Append(Row, i, k + n - i);
						else
						{
							sb.Append("<code>");
							sb.Append(MarkdownDocument.Encode(Code));
							sb.Append("</code>");
						}

						j = k + n;
					}

					i = j;
				}
				else
				{
					if (ch == '|')
						sb.Append("&#124;");
					else
						sb.Append(ch);

					i++;
				}
			}

			return sb.ToString();
		}

		/// <summary>
		/// Finds a sequence of back-ticks of a given length.
		/// </summary>
		/// <param name="Row">Markdown row.</param>
		/// <param name="Start">Index where to start the search.</param>
		/// <param name="Length">Length of back-tick sequence.</param>
		/// <returns>Index of the sequence, or -1 if not found.</returns>
		private static int FindBacktickRun(string Row, int Start, int Length)
		{
			int c = Row.Length;
			int i = Start;
			int j;

			while (i < c)
			{
				if (Row[i] != '`')
				{
					i++;
					continue;
				}

				j = i;
				while (j < c && Row[j] == '`')
					j++;

				if (j - i == Length)
					return i;

				i = j;
			}

			return -1;
		}

		private static readonly Regex dotEdge = new Regex("^(?'A'(\"[^\"]*\"|'[^']*'|[^\\s]*))\\s*->\\s*(?'B'(\"[^\"]*\"|'[^']*'|[^\\s]*))\\s*([\\[](?'Note'[^\\]]*)[\\]]\\s*)?;\\s*$", RegexOptions.Singleline | RegexOptions.Compiled);

		private static void OptimizeDotEdges(ChunkedList<string> Rows)
		{
			Match[] Matches;
			Match M;
			string Row, Row2, A, B, Note;
			int i, j, c = Rows.Count;
			bool Changed = false;

			Matches = new Match[c];

			for (i = 0; i < c; i++)
			{
				Row = Rows[i];
				M = Matches[i];
				if (M is null)
				{
					M = dotEdge.Match(Row);
					Matches[i] = M;
				}

				if (!M.Success || M.Index > 0 || M.Length < Row.Length)
					continue;

				A = M.Groups["A"].Value;
				B = M.Groups["B"].Value;
				Note = M.Groups["Note"].Value;

				for (j = i + 1; j < c; j++)
				{
					Row2 = Rows[j];
					M = Matches[j];
					if (M is null)
					{
						M = dotEdge.Match(Row2);
						Matches[j] = M;
					}

					if (M.Success &&
						M.Index == 0 &&
						M.Length == Row.Length &&
						M.Groups["A"].Value == B &&
						M.Groups["B"].Value == A &&
						M.Groups["Note"].Value == Note)
					{
						StringBuilder sb = new StringBuilder();

						sb.Append(A);
						sb.Append(" -> ");
						sb.Append(B);
						sb.Append(" [");
						sb.Append(Note);

						if (!string.IsNullOrEmpty(Note))
							sb.Append(", ");

						sb.Append("dir=both];");

						Rows[i] = sb.ToString();
						Matches[i] = null;
						Rows[j] = string.Empty;
						Matches[j] = null;
						Changed = true;
						break;
					}
				}
			}

			if (Changed)
			{
				for (i = 0; i < c;)
				{
					if (string.IsNullOrEmpty(Rows[i]))
					{
						Rows.RemoveAt(i);
						c--;
					}
					else
						i++;
				}
			}
		}

		/// <summary>
		/// Creates a palette for graphs.
		/// </summary>
		/// <param name="N">Number of colors in palette.</param>
		/// <returns>Palette</returns>
		public static SKColor[] CreatePalette(int N)
		{
			SKColor[] Result = new SKColor[N];
			double d = 360.0 / Math.Max(N, 12);
			int i;

			for (i = 0; i < N; i++)
				Result[i] = SKColor.FromHsl((float)(d * i), 100, 75);

			return Result;
		}

		private void GenerateComplexLocked(StringBuilder Markdown)
		{
			foreach (KeyValuePair<string, SourceState> P in this.sources)
			{
				if (P.Value.OnlyErrors)
					continue;

				Markdown.Append('`');
				Markdown.Append(P.Key);
				Markdown.AppendLine("`");
				Markdown.AppendLine();

				DocumentInformation[] Info = P.Value.ContentDocuments;

				if (Info.Length == 0)
					Markdown.AppendLine(":\t");
				else
				{
					bool First = true;

					foreach (DocumentInformation Doc in Info)
					{
						if (First)
							First = false;
						else
							Markdown.AppendLine(":\t");

						if (!(Doc?.Rows is null))
						{
							foreach (string Row in Doc.Rows)
							{
								Markdown.Append(":\t");
								Markdown.AppendLine(Row);
							}
						}
					}
				}

				Markdown.AppendLine();
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		[Obsolete("Use DisposeAsync() instead.")]
		public void Dispose()
		{
			try
			{
				this.DisposeAsync().Wait();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public Task DisposeAsync()
		{
			return this.Disposed.Raise(this, EventArgs.Empty, false);
		}

		/// <summary>
		/// Event raised when consolidator has been disposed.
		/// </summary>
		public event EventHandlerAsync Disposed = null;
	}
}
