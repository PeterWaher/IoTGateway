using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Images;
using Waher.Content.Markdown.Contracts;
using Waher.Content.Markdown.Latex;
using Waher.Content.Markdown.Model;
using Waher.Content.Markdown.Model.CodeContent;
using Waher.Content.Markdown.Rendering;
using Waher.Content.Markdown.Wpf;
using Waher.Content.Markdown.Xamarin;
using Waher.Content.SystemFiles;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;
using Waher.Runtime.Queue;
using Waher.Runtime.Timing;
using Waher.Script;
using Waher.Script.Graphs;
using Waher.Security;
using static System.Environment;

namespace Waher.Content.Markdown.PlantUml
{
	internal enum ResultType
	{
		Svg,
		Png
	}

	internal class GraphInfo
	{
		public string BaseFileName;
		public string TxtFileName;
		public string ImageFileName;
		public bool ImageExists;
		public string PlantUmlFolder;
		public string Title;
		public string AsyncId;
		public bool Sent;
	}

	/// <summary>
	/// Class managing PlantUML integration into Markdown documents.
	/// </summary>
	public class PlantUml : IImageCodeContent, ICodeContentHtmlRenderer, ICodeContentTextRenderer, ICodeContentMarkdownRenderer,
		ICodeContentContractsRenderer, ICodeContentLatexRenderer, ICodeContentWpfXamlRenderer, ICodeContentXamarinFormsXamlRenderer
	{
		private const int chartGenerationTimeout = 30000;
		private const int outputReadTimeout = 5000;

		private static readonly AsyncProcessor<ChartRecord> queue = new AsyncProcessor<ChartRecord>(1, "PlantUML processor");
		private static readonly Random rnd = new Random();
		private static Scheduler scheduler = null;
		private static string jarPath = null;
		private static string javaPath = null;
		private static string plantUmlFolder = null;
		private static string contentRootFolder = null;
		private static IMarkdownAsynchronousOutput asyncHtmlOutput = null;

		/// <summary>
		/// Class managing PlantUML integration into Markdown documents.
		/// </summary>
		public PlantUml()
		{
		}

		/// <summary>
		/// Initializes the PlantUML-Markdown integration.
		/// </summary>
		/// <param name="ContentRootFolder">Content root folder. If hosting markdown under a web server, this would correspond
		/// to the roof folder for the web content.</param>
		public static void Init(string ContentRootFolder)
		{
			try
			{
				contentRootFolder = ContentRootFolder;

				if (scheduler is null)
				{
					if (Types.TryGetModuleParameter("Scheduler", out Scheduler Scheduler))
						scheduler = Scheduler;
					else
					{
						scheduler = new Scheduler();

						Log.Terminating += (Sender, e) =>
						{
							scheduler?.Dispose();
							scheduler = null;
							return Task.CompletedTask;
						};
					}
				}

				SearchForInstallationFolder(out string JarPath, out string JavaPath);

				if (string.IsNullOrEmpty(JarPath))
					Log.Warning("PlantUML not found. PlantUML support will not be available in Markdown.");
				else if (string.IsNullOrEmpty(JavaPath))
					Log.Warning("Java not found. PlantUML support will not be available in Markdown.");
				else
				{
					SetPath(JarPath, JavaPath);

					Log.Informational("PlantUML found. Integration with Markdown added.",
						new KeyValuePair<string, object>("Path", jarPath),
						new KeyValuePair<string, object>("Java", javaPath));


					asyncHtmlOutput = Types.FindBest<IMarkdownAsynchronousOutput, MarkdownOutputType>(MarkdownOutputType.Html);
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Terminates PlantUML processing.
		/// </summary>
		/// <returns></returns>
		public static async Task Terminate()
		{
			try
			{
				await queue.CloseForTermination(true, chartGenerationTimeout);
				await queue.DisposeAsync();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Sets the full path of PlantUML.
		/// </summary>
		/// <param name="JarPath">Full path of plantuml.jar</param>
		/// <param name="JavaPath">Full path of java.exe</param>
		/// <exception cref="Exception">If trying to set the path to a different path than the one set previously.
		/// The path can only be set once, for security reasons.</exception>
		public static void SetPath(string JarPath, string JavaPath)
		{
			if (!string.IsNullOrEmpty(jarPath) && JarPath != jarPath)
				throw new Exception("PlantUML an Java paths have already been set.");

			jarPath = JarPath;
			javaPath = JavaPath;
			plantUmlFolder = Path.Combine(contentRootFolder, "PlantUML");

			if (!Directory.Exists(plantUmlFolder))
				Directory.CreateDirectory(plantUmlFolder);

			DeleteOldFiles(TimeSpan.FromDays(7));
		}

		private static void DeleteOldFiles(object P)
		{
			if (P is TimeSpan MaxAge)
				DeleteOldFiles(MaxAge, true);
		}

		/// <summary>
		/// Deletes generated files older than <paramref name="MaxAge"/>.
		/// </summary>
		/// <param name="MaxAge">Age limit.</param>
		/// <param name="Reschedule">If rescheduling should be done.</param>
		public static void DeleteOldFiles(TimeSpan MaxAge, bool Reschedule)
		{
			if (string.IsNullOrEmpty(plantUmlFolder))
				return;

			DateTime Limit = DateTime.Now - MaxAge;
			int Count = 0;

			DirectoryInfo PlantUmlFolder = new DirectoryInfo(plantUmlFolder);
			FileInfo[] Files = PlantUmlFolder.GetFiles("*.*");

			foreach (FileInfo FileInfo in Files)
			{
				if (FileInfo.LastAccessTime < Limit)
				{
					try
					{
						File.Delete(FileInfo.FullName);
						Count++;
					}
					catch (Exception ex)
					{
						Log.Error("Unable to delete old file: " + ex.Message, FileInfo.FullName);
					}
				}
			}

			if (Count > 0)
				Log.Informational(Count.ToString() + " old file(s) deleted.", plantUmlFolder);

			if (Reschedule)
			{
				lock (rnd)
				{
					scheduler.Add(DateTime.Now.AddDays(rnd.NextDouble() * 2), DeleteOldFiles, MaxAge);
				}
			}
		}

		/// <summary>
		/// Searches for the installation folder on the local machine.
		/// </summary>
		/// <param name="JarPath">Path to PlantUML Jar file.</param>
		/// <param name="JavaPath">Path to Java VM.</param>
		public static void SearchForInstallationFolder(out string JarPath, out string JavaPath)
		{
			ChunkedList<string> Folders = new ChunkedList<string>();

			Folders.AddRange(FileSystem.GetFolders(new Environment.SpecialFolder[]
			{
				SpecialFolder.ProgramFiles,
				SpecialFolder.ProgramFilesX86
			}));

			if (Types.TryGetModuleParameter("Runtime", out string RuntimeFolder))
			{
				Folders.Add(Path.Combine(RuntimeFolder, SpecialFolder.ProgramFiles.ToString()));
				Folders.Add(Path.Combine(RuntimeFolder, SpecialFolder.ProgramFilesX86.ToString()));
			}

			string PathVar = Environment.GetEnvironmentVariable("PATH");
			if (!string.IsNullOrEmpty(PathVar))
			{
				string[] Paths = PathVar.Split(Path.PathSeparator);
				Folders.AddRange(Paths);
			}

			string[] Folders2 = Folders.ToArray();

			JarPath = FileSystem.FindLatestFile(Folders2, "plantuml.jar", 1);
			JavaPath = FileSystem.FindLatestFile(Folders2, "java" + FileSystem.ExecutableExtension, 3);
		}

		/// <summary>
		/// Checks how well the handler supports multimedia content of a given type.
		/// </summary>
		/// <param name="Language">Language.</param>
		/// <returns>How well the handler supports the content.</returns>
		public Grade Supports(string Language)
		{
			if (!string.IsNullOrEmpty(jarPath) && !string.IsNullOrEmpty(javaPath))
			{
				int i = Language.IndexOf(':');
				if (i > 0)
					Language = Language.Substring(0, i).TrimEnd();

				switch (Language.ToLower())
				{
					case "uml": return Grade.Excellent;
					case "plantuml": return Grade.Perfect;
				}
			}

			return Grade.NotAtAll;
		}

		/// <summary>
		/// If script is evaluated for this type of code block.
		/// </summary>
		public bool EvaluatesScript => false;

		/// <summary>
		/// Is called on the object when an instance of the element has been created in a document.
		/// </summary>
		/// <param name="Document">Document containing the instance.</param>
		public void Register(MarkdownDocument Document)
		{
			// Do nothing.
		}

		/// <summary>
		/// Generates HTML for the code content.
		/// </summary>
		/// <param name="Renderer">Renderer.</param>
		/// <param name="Rows">Code rows.</param>
		/// <param name="Language">Language.</param>
		/// <param name="Indent">Code block indentation.</param>
		/// <param name="Document">Markdown document containing element.</param>
		/// <returns>If renderer was able to generate output.</returns>
		public async Task<bool> RenderHtml(HtmlRenderer Renderer, string[] Rows, string Language, int Indent, MarkdownDocument Document)
		{
			StringBuilder Output = Renderer.Output;
			bool GenerateIfNotExists = asyncHtmlOutput is null;
			GraphInfo Info = await GetGraphInfo(Language, Rows, ResultType.Svg, GenerateIfNotExists);
			
			if (GenerateIfNotExists || Info.ImageExists)
			{
				this.GenerateHTML(Output, Info);
				return true;
			}

			Info.AsyncId = await asyncHtmlOutput.GenerateStub(MarkdownOutputType.Html, Output, Info.Title, Document);

			foreach (KeyValuePair<AsyncMarkdownProcessing, object> P in Document.AsyncTasks)
			{
				if (P.Value is AsyncState AsyncState && AsyncState.Type == ResultType.Svg && AsyncState.GraphInfos.Count < 10)
				{
					AsyncState.GraphInfos.Add(Info);
					return true;
				}
			}

			Document.QueueAsyncTask(this.ExecutePlantUml, new AsyncState(ResultType.Svg, Info));

			return true;
		}

		private class AsyncState
		{
			public readonly ChunkedList<GraphInfo> GraphInfos;
			public readonly ResultType Type;

			public AsyncState(ResultType Type, GraphInfo Info)
			{
				this.Type = Type;
				this.GraphInfos = new ChunkedList<GraphInfo>()
				{
					Info
				};
			}
		}

		private async Task ExecutePlantUml(object State)
		{
			using (HtmlRenderer Renderer = new HtmlRenderer(new HtmlSettings()
			{
				XmlEntitiesOnly = true
			}))
			{
				AsyncState AsyncState = (AsyncState)State;

				try
				{
					await ExecutePlantUml(AsyncState.Type, AsyncState.GraphInfos.ToArray());

					foreach (GraphInfo Info in AsyncState.GraphInfos)
					{
						Renderer.Clear();

						this.GenerateHTML(Renderer.Output, Info);
						await asyncHtmlOutput.ReportResult(MarkdownOutputType.Html, Info.AsyncId, Renderer.ToString());
						Info.Sent = true;
					}
				}
				catch (Exception ex)
				{
					Renderer.Clear();
					await Renderer.RenderObject(ex, true, new Variables());

					string s = Renderer.ToString();

					foreach (GraphInfo Info in AsyncState.GraphInfos)
					{
						if (!Info.Sent)
							await asyncHtmlOutput.ReportResult(MarkdownOutputType.Html, Info.AsyncId, s);
					}
				}
			}
		}

		private static async Task ExecutePlantUml(ResultType Type, params GraphInfo[] Files)
		{
			ChartRecord Rec = new ChartRecord(Type, Files);
			queue.Queue(Rec);

			if (!await Rec.Wait())
				throw new Exception("Unable to process PlantUML chart.");
		}

		/// <summary>
		/// PlantUML uses GraphViz for some diagrams. Diagrams can refer to image files. As they can be written by users, without permission
		/// to read files on the server (or files on other computers the server can access), GraphViz can only use image files in a given
		/// folder.
		/// </summary>
		/// <param name="ProcessInformation">Information about the PlantUML process to start.</param>
		/// <param name="Folder">Folder with image files that can be used.</param>
		private static void LimitFileAccess(ProcessStartInfo ProcessInformation, string Folder)
		{
			// GraphViz limits access to files, if SERVER_NAME is defined.

			if (!ProcessInformation.EnvironmentVariables.ContainsKey("SERVER_NAME"))
				ProcessInformation.EnvironmentVariables["SERVER_NAME"] = "localhost";

			if (!ProcessInformation.EnvironmentVariables.ContainsKey("GV_FILE_PATH"))
				ProcessInformation.EnvironmentVariables["GV_FILE_PATH"] = Folder;
		}

		/// <summary>
		/// Matches rows that start a diagram, as PlantUML does: They can be preceded by characters other than letters, digits, underscores
		/// and tildes, and by tags. What follows the keyword is the name of the file to generate.
		/// </summary>
		private static readonly Regex diagramStart = new Regex(
			@"(?<![^\r\n])((?>(?![@\\]start)(?:<(?:(?![@\\]start)[^>\r\n])*>?|[^A-Za-z0-9_~\r\n]))*[@\\][Ss][Tt][Aa][Rr][Tt][A-Za-z]*)[^\r\n]*",
			RegexOptions.Compiled);

		/// <summary>
		/// Removes names of files from the definition of a diagram. The first row of a diagram can contain the name of the file to generate,
		/// including a path. The names of files are chosen by the library. If defined in the diagram, the generated file would not be found,
		/// and other files on the server could be overwritten. The security profile of PlantUML does not prevent this.
		/// </summary>
		/// <param name="Graph">Diagram definition.</param>
		/// <returns>Diagram definition, without names of files.</returns>
		internal static string RemoveFileNames(string Graph)
		{
			return diagramStart.Replace(Graph, "$1");
		}

		private class ChartRecord : IWorkItem
		{
			private readonly TaskCompletionSource<bool> result = new TaskCompletionSource<bool>();
			private readonly ResultType type;
			private readonly GraphInfo[] files;

			public ChartRecord(ResultType Type, params GraphInfo[] Files)
			{
				this.type = Type;
				this.files = Files;
			}

			/// <summary>
			/// Executes the operation.
			/// </summary>
			public Task Execute()
			{
				return this.Execute(CancellationToken.None);
			}

			/// <summary>
			/// Executes the operation.
			/// </summary>
			/// <param name="Cancel">Cancellation token.</param>
			public async Task Execute(CancellationToken Cancel)
			{
				StringBuilder Arguments = new StringBuilder();
				// Diagrams can be written by others. They must not be able to include files on the computer or contents from the
				// network. The libraries included in PlantUML can still be used.

				Arguments.Append("-DPLANTUML_SECURITY_PROFILE=SANDBOX -jar \"");
				Arguments.Append(jarPath);
				Arguments.Append("\" -quiet -charset UTF-8 -t");
				Arguments.Append(this.type.ToString().ToLower());

				foreach (GraphInfo Info in this.files)
				{
					Arguments.Append(" \"");
					Arguments.Append(Info.TxtFileName);
					Arguments.Append('"');
				}

				ProcessStartInfo ProcessInformation = new ProcessStartInfo()
				{
					FileName = javaPath,
					Arguments = Arguments.ToString(),
					UseShellExecute = false,
					RedirectStandardError = true,
					RedirectStandardOutput = true,
					RedirectStandardInput = false,
					WorkingDirectory = this.files[0].PlantUmlFolder,
					CreateNoWindow = true,
					WindowStyle = ProcessWindowStyle.Hidden
				};

				LimitFileAccess(ProcessInformation, this.files[0].PlantUmlFolder);

				using (Process P = new Process())
				{
					TaskCompletionSource<bool> ExitSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

					P.StartInfo = ProcessInformation;
					P.EnableRaisingEvents = true;
					P.Exited += (Sender, e) => ExitSource.TrySetResult(true);
					P.Start();

					// Output is read while the process runs, so that a full pipe
					// buffer cannot block the process.

					Task<string> StdOut = P.StandardOutput.ReadToEndAsync();
					Task<string> StdErr = P.StandardError.ReadToEndAsync();
					ObserveExceptions(StdOut);
					ObserveExceptions(StdErr);

					using (CancellationTokenSource TimeoutSource = CancellationTokenSource.CreateLinkedTokenSource(Cancel))
					{
						Task Timeout = Task.Delay(chartGenerationTimeout, TimeoutSource.Token);

						if (await Task.WhenAny(ExitSource.Task, Timeout) != ExitSource.Task)
						{
							try
							{
								P.Kill();
							}
							catch (Exception ex)
							{
								Log.Exception(ex);
							}

							foreach (GraphInfo Info in this.files)
							{
								try
								{
									if (File.Exists(Info.ImageFileName))
										File.Delete(Info.ImageFileName);
								}
								catch (Exception ex)
								{
									Log.Exception(ex);
								}
							}

							Cancel.ThrowIfCancellationRequested();
							throw new TimeoutException("PlantUML process did not terminate properly.");
						}

						TimeoutSource.Cancel();
					}

					if (P.ExitCode != 0)
					{
						string Error = await GetOutput(StdErr);
						if (string.IsNullOrEmpty(Error))
							Error = "PlantUML exited with code " + P.ExitCode.ToString() + ".";

						this.result.TrySetException(new Exception(Error));
					}
				}
			}

			private static async Task<string> GetOutput(Task<string> Output)
			{
				Task Timeout = Task.Delay(outputReadTimeout);

				if (await Task.WhenAny(Output, Timeout) == Output && Output.Status == TaskStatus.RanToCompletion)
					return Output.Result;
				else
					return string.Empty;
			}

			private static void ObserveExceptions(Task T)
			{
				T.ContinueWith(Prev => Prev.Exception, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
			}

			/// <summary>
			/// Flags the item as processed.
			/// </summary>
			/// <returns>If item was processed successfully.</returns>
			public void Processed(bool Result)
			{
				this.result.TrySetResult(Result);
			}

			/// <summary>
			/// Waits for the item to be processed.
			/// </summary>
			/// <returns>If item was processed successfully.</returns>
			public Task<bool> Wait()
			{
				return this.result.Task;
			}

			/// <summary>
			/// Waits for the item to be processed.
			/// </summary>
			/// <param name="Cancel">Cancellation token.</param>
			/// <returns>If item was processed successfully.</returns>
			public Task<bool> Wait(CancellationToken Cancel)
			{
				if (Cancel.CanBeCanceled)
					Cancel.Register(() => this.result.TrySetException(new OperationCanceledException(Cancel)));
					
				return this.result.Task;
			}
		}

		private void GenerateHTML(StringBuilder Output, GraphInfo Info)
		{
			Info.ImageFileName = Info.ImageFileName.Substring(contentRootFolder.Length).Replace(Path.DirectorySeparatorChar, '/');
			if (!Info.ImageFileName.StartsWith("/"))
				Info.ImageFileName = "/" + Info.ImageFileName;

			Output.Append("<figure>");
			Output.Append("<img src=\"");
			Output.Append(XML.HtmlAttributeEncode(Info.ImageFileName));

			if (!string.IsNullOrEmpty(Info.Title))
			{
				Output.Append("\" alt=\"");
				Output.Append(XML.HtmlAttributeEncode(Info.Title));

				Output.Append("\" title=\"");
				Output.Append(XML.HtmlAttributeEncode(Info.Title));
			}
			else
				Output.Append("\" alt=\"PlantUML graph");

			Output.Append("\" class=\"aloneUnsized\"/>");

			if (!string.IsNullOrEmpty(Info.Title))
			{
				Output.Append("<figcaption>");
				Output.Append(XML.HtmlValueEncode(Info.Title));
				Output.Append("</figcaption>");
			}

			Output.AppendLine("</figure>");
		}

		internal static Task<GraphInfo> GetGraphInfo(string Language, string[] Rows, ResultType Type)
		{
			return GetGraphInfo(Language, MarkdownDocument.AppendRows(Rows), Type);
		}

		internal static async Task<GraphInfo> GetGraphInfo(string Language, string Graph, ResultType Type)
		{
			Graph = RemoveFileNames(Graph);

			string FileName = Hashes.ComputeSHA256HashString(Encoding.UTF8.GetBytes(Graph + Language));
			string PlantUmlFolder = Path.Combine(contentRootFolder, "PlantUML");

			GraphInfo Result = new GraphInfo()
			{
				BaseFileName = Path.Combine(PlantUmlFolder, FileName),
				PlantUmlFolder = PlantUmlFolder,
				Title = GetTitle(Language)
			};

			Result.TxtFileName = Result.BaseFileName + ".txt";
			if (!File.Exists(Result.TxtFileName))
				await Files.WriteAllTextAsync(Result.TxtFileName, Graph, Encoding.UTF8);

			switch (Type)
			{
				case ResultType.Svg:
				default:
					Result.ImageFileName = Result.BaseFileName + "." + ImageCodec.FileExtensionSvg;
					break;

				case ResultType.Png:
					Result.ImageFileName = Result.BaseFileName + "." + ImageCodec.FileExtensionPng;
					break;
			}

			Result.ImageExists = File.Exists(Result.ImageFileName);
			if (Result.ImageExists)
			{
				FileInfo Info = new FileInfo(Result.ImageFileName);
				if (Info.Length == 0)
					Result.ImageExists = false;
			}

			return Result;
		}

		/// <summary>
		/// Gets the title of a diagram.
		/// </summary>
		/// <param name="Language">Language of the code block, optionally followed by a colon and a title.</param>
		/// <returns>Title, or an empty string if the diagram does not have one.</returns>
		private static string GetTitle(string Language)
		{
			int i = Language.IndexOf(':');
			return i > 0 ? Language.Substring(i + 1).Trim() : string.Empty;
		}

		internal static Task<GraphInfo> GetGraphInfo(string Language, string[] Rows, ResultType Type, bool GenerateIfNotExists)
		{
			return GetGraphInfo(Language, MarkdownDocument.AppendRows(Rows), Type, GenerateIfNotExists);
		}

		internal static async Task<GraphInfo> GetGraphInfo(string Language, string GraphDefinition, ResultType Type, bool GenerateIfNotExists)
		{
			GraphInfo Result = await GetGraphInfo(Language, GraphDefinition, Type);

			if (GenerateIfNotExists && !Result.ImageExists)
				await ExecutePlantUml(Type, Result);

			return Result;
		}

		/// <summary>
		/// Generates Markdown for the code content.
		/// </summary>
		/// <param name="Renderer">Renderer.</param>
		/// <param name="Rows">Code rows.</param>
		/// <param name="Language">Language.</param>
		/// <param name="Indent">Code block indentation.</param>
		/// <param name="Document">Markdown document containing element.</param>
		/// <returns>If renderer was able to generate output.</returns>
		public async Task<bool> RenderMarkdown(MarkdownRenderer Renderer, string[] Rows, string Language, int Indent, MarkdownDocument Document)
		{
			GraphInfo Info = await GetGraphInfo(Language, Rows, ResultType.Png, true);
			if (Info is null)
				return false;

			return await ImageContent.GenerateMarkdownFromFile(Renderer.Output, Info.ImageFileName, Info.Title);
		}


		/// <summary>
		/// Generates plain text for the code content.
		/// </summary>
		/// <param name="Renderer">Renderer.</param>
		/// <param name="Rows">Code rows.</param>
		/// <param name="Language">Language.</param>
		/// <param name="Indent">Code block indentation.</param>
		/// <param name="Document">Markdown document containing element.</param>
		/// <returns>If renderer was able to generate output.</returns>
		public Task<bool> RenderText(TextRenderer Renderer, string[] Rows, string Language, int Indent, MarkdownDocument Document)
		{
			// Only the title is included in plain text. The diagram does not need to be generated.

			Renderer.Output.AppendLine(GetTitle(Language));

			return Task.FromResult(true);
		}

		/// <summary>
		/// Generates WPF XAML for the code content.
		/// </summary>
		/// <param name="Renderer">Renderer.</param>
		/// <param name="Rows">Code rows.</param>
		/// <param name="Language">Language.</param>
		/// <param name="Indent">Code block indentation.</param>
		/// <param name="Document">Markdown document containing element.</param>
		/// <returns>If renderer was able to generate output.</returns>
		public async Task<bool> RenderWpfXaml(WpfXamlRenderer Renderer, string[] Rows, string Language, int Indent, MarkdownDocument Document)
		{
			GraphInfo Info = await GetGraphInfo(Language, Rows, ResultType.Png, true);
			if (Info is null)
				return false;

			XmlWriter Output = Renderer.XmlOutput;

			Output.WriteStartElement("Image");
			Output.WriteAttributeString("Source", Info.ImageFileName);
			Output.WriteAttributeString("Stretch", "None");

			if (!string.IsNullOrEmpty(Info.Title))
				Output.WriteAttributeString("ToolTip", Info.Title);

			Output.WriteEndElement();

			return true;
		}
		/// <summary>
		/// Generates Xamarin.Forms XAML for the code content.
		/// </summary>
		/// <param name="Renderer">Renderer.</param>
		/// <param name="Rows">Code rows.</param>
		/// <param name="Language">Language.</param>
		/// <param name="Indent">Code block indentation.</param>
		/// <param name="Document">Markdown document containing element.</param>
		/// <returns>If renderer was able to generate output.</returns>
		public async Task<bool> RenderXamarinFormsXaml(XamarinFormsXamlRenderer Renderer, string[] Rows, string Language, int Indent, MarkdownDocument Document)
		{
			GraphInfo Info = await GetGraphInfo(Language, Rows, ResultType.Png, true);
			if (Info is null)
				return false;

			XmlWriter Output = Renderer.XmlOutput;

			Output.WriteStartElement("Image");
			Output.WriteAttributeString("Source", Info.ImageFileName);
			Output.WriteEndElement();

			return true;
		}

		/// <summary>
		/// Generates LaTeX for the code content.
		/// </summary>
		/// <param name="Renderer">Renderer.</param>
		/// <param name="Rows">Code rows.</param>
		/// <param name="Language">Language.</param>
		/// <param name="Indent">Code block indentation.</param>
		/// <param name="Document">Markdown document containing element.</param>
		/// <returns>If renderer was able to generate output.</returns>
		public async Task<bool> RenderLatex(LatexRenderer Renderer, string[] Rows, string Language, int Indent, MarkdownDocument Document)
		{
			GraphInfo Info = await GetGraphInfo(Language, Rows, ResultType.Png, true);
			StringBuilder Output = Renderer.Output;

			Output.AppendLine("\\begin{figure}[h]");
			Output.AppendLine("\\centering");

			Output.Append("\\fbox{\\includegraphics{");
			Output.Append(Info.ImageFileName.Replace('\\', '/'));
			Output.AppendLine("}}");

			if (!string.IsNullOrEmpty(Info.Title))
			{
				Output.Append("\\caption{");
				Output.Append(LatexRenderer.EscapeLaTeX(Info.Title));
				Output.AppendLine("}");
			}

			Output.AppendLine("\\end{figure}");
			Output.AppendLine();

			return true;
		}

		/// <summary>
		/// Generates an image of the contents.
		/// </summary>
		/// <param name="Rows">Code rows.</param>
		/// <param name="Language">Language used.</param>
		/// <param name="Document">Markdown document containing element.</param>
		/// <returns>Image, if successful, null otherwise.</returns>
		public async Task<PixelInformation> GenerateImage(string[] Rows, string Language, MarkdownDocument Document)
		{
			GraphInfo Info = await GetGraphInfo(Language, Rows, ResultType.Png, true);
			if (Info is null)
				return null;

			byte[] Data = await Runtime.IO.Files.ReadAllBytesAsync(Info.ImageFileName);

			using (SKBitmap Bitmap = SKBitmap.Decode(Data))
			{
				return new PixelInformationPng(Data, Bitmap.Width, Bitmap.Height);
			}
		}

		/// <summary>
		/// Generates smart contract XML for the code content.
		/// </summary>
		/// <param name="Renderer">Renderer.</param>
		/// <param name="Rows">Code rows.</param>
		/// <param name="Language">Language.</param>
		/// <param name="Indent">Code block indentation.</param>
		/// <param name="Document">Markdown document containing element.</param>
		/// <returns>If renderer was able to generate output.</returns>
		public async Task<bool> RenderContractXml(ContractsRenderer Renderer, string[] Rows, string Language, int Indent, MarkdownDocument Document)
		{
			try
			{
				GraphInfo Info = await GetGraphInfo(Language, Rows, ResultType.Png, true);
				if (Info is null)
					return false;

				byte[] Data = await Runtime.IO.Files.ReadAllBytesAsync(Info.ImageFileName);
				string ContentType = ImageCodec.ContentTypePng;
				ContentResponse Content = await InternetContent.DecodeAsync(ContentType, Data, null);

				if (Content.HasError || !(Content.Decoded is SKImage Image))
					return false;

				XmlWriter Output = Renderer.XmlOutput;
				int Width = Image.Width;
				int Height = Image.Height;

				Output.WriteStartElement("imageStandalone");

				Output.WriteAttributeString("contentType", ContentType);
				Output.WriteAttributeString("width", Width.ToString());
				Output.WriteAttributeString("height", Height.ToString());

				Output.WriteStartElement("binary");
				Output.WriteValue(Convert.ToBase64String(Data));
				Output.WriteEndElement();

				Output.WriteStartElement("caption");
				if (string.IsNullOrEmpty(Info.Title))
					Output.WriteElementString("text", "Graph");
				else
					Output.WriteElementString("text", Info.Title);

				Output.WriteEndElement();
				Output.WriteEndElement();

				return true;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				return false;
			}
		}
	}
}
