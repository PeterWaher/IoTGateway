using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using Waher.Content;
using Waher.Content.Images;
using Waher.Content.Markdown;
using Waher.Content.Markdown.GraphViz;
using Waher.Runtime.Console;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;
using Waher.Script;
using Waher.Script.Graphs;

namespace Waher.Utility.CodeStat
{
	class Program
	{
		/// <summary>
		/// Computes source code statistics.
		///
		/// Statistics (number of values, sum and average) are computed on the size of
		/// all files, and on the number of rows in text files. They are computed per
		/// file type (extension), per project (local name of project folder) and per
		/// solution (local name of solution folder). If files reside in git
		/// repositories, and git is installed, statistics are also computed per user
		/// name.
		///
		/// Folders are processed recursively. Folders named bin and obj, containing
		/// compiler output, as well as folders used internally by git and Visual
		/// Studio (.git and .vs), are excluded automatically. Folders in a solution
		/// folder that are only used to group project folders, and folders in a
		/// working folder that are only used to group solution folders, are
		/// recognized, and not reported as projects or solutions.
		///
		/// Command line switches:
		///
		/// -p PROJECTFOLDER      Includes a project folder. The switch can be used
		///                       multiple times.
		/// -s SOLUTIONFOLDER     Includes a solution folder, containing project
		///                       folders. The switch can be used multiple times.
		/// -w WORKINGFOLDER      Includes a working folder, containing solution
		///                       folders. The switch can be used multiple times.
		/// -x FOLDER             Excludes a folder, and its sub-folders. The switch
		///                       can be used multiple times.
		/// -i FILENAME           XML file containing statistics from a previous run.
		///                       If provided, differences from the previous run are
		///                       computed.
		/// -o FILENAME           File name of XML file to generate, containing the
		///                       statistics. The namespace of the XML is
		///                       http://waher.se/Schema/CodeStat.xsd
		/// -r FILENAME           File name of report to generate, presenting the
		///                       statistics. The format of the report is Markdown.
		///                       It is adapted to the IoT Gateway, and can be
		///                       published using its web server.
		/// -h FILENAME           File name of HTML file to generate, containing the
		///                       report. The HTML file can be viewed without a web
		///                       server, as graphs, diagrams and a style sheet are
		///                       embedded in it. GraphViz must be installed for the
		///                       diagrams to be included.
		/// -master RELNAME       Adds a Master file declaration to the top of the
		///                       report. The reference must be relative to the
		///                       generated report file. The switch can be used
		///                       multiple times.
		/// -css RELNAME          Adds a CSS file declaration to the top of the
		///                       report. The reference must be relative to the
		///                       generated report file. The switch can be used
		///                       multiple times. If neither -master nor -css is
		///                       used, the report uses the current theme of the
		///                       IoT Gateway, and the HTML file uses the embedded
		///                       style sheet.
		/// -?                    Help.
		/// </summary>
		static async Task<int> Main(string[] args)
		{
			CodeStatistics Statistics = new();
			CodeStatistics Previous = null;
			FolderScanner Scanner = new();
			List<string> MasterFiles = [];
			List<string> CssFiles = [];
			string InputFileName = null;
			string OutputFileName = null;
			string ReportFileName = null;
			string HtmlFileName = null;
			string s;
			int i = 0;
			int c = args.Length;
			bool HasFolders = false;
			bool Help = false;

			try
			{
				Types.Initialize(
					typeof(InternetContent).Assembly,
					typeof(ImageCodec).Assembly,
					typeof(MarkdownDocument).Assembly,
					typeof(GraphViz).Assembly,
					typeof(Expression).Assembly,
					typeof(Graph).Assembly,
					typeof(Program).Assembly);

				while (i < c)
				{
					s = args[i++].ToLower();

					switch (s)
					{
						case "-p":
							if (i >= c)
								throw new Exception("Missing project folder.");

							Statistics.AddFolder(FolderType.Project, Scanner.AddFolder(FolderType.Project, args[i++]));
							HasFolders = true;
							break;

						case "-s":
							if (i >= c)
								throw new Exception("Missing solution folder.");

							Statistics.AddFolder(FolderType.Solution, Scanner.AddFolder(FolderType.Solution, args[i++]));
							HasFolders = true;
							break;

						case "-w":
							if (i >= c)
								throw new Exception("Missing working folder.");

							Statistics.AddFolder(FolderType.Working, Scanner.AddFolder(FolderType.Working, args[i++]));
							HasFolders = true;
							break;

						case "-x":
							if (i >= c)
								throw new Exception("Missing folder to exclude.");

							Statistics.AddFolder(FolderType.Excluded, Scanner.AddFolder(FolderType.Excluded, args[i++]));
							break;

						case "-i":
							if (i >= c)
								throw new Exception("Missing input file name.");

							if (string.IsNullOrEmpty(InputFileName))
								InputFileName = args[i++];
							else
								throw new Exception("Only one input file name allowed.");
							break;

						case "-o":
							if (i >= c)
								throw new Exception("Missing output file name.");

							if (string.IsNullOrEmpty(OutputFileName))
								OutputFileName = args[i++];
							else
								throw new Exception("Only one output file name allowed.");
							break;

						case "-r":
							if (i >= c)
								throw new Exception("Missing report file name.");

							if (string.IsNullOrEmpty(ReportFileName))
								ReportFileName = args[i++];
							else
								throw new Exception("Only one report file name allowed.");
							break;

						case "-h":
							if (i >= c)
								throw new Exception("Missing HTML file name.");

							if (string.IsNullOrEmpty(HtmlFileName))
								HtmlFileName = args[i++];
							else
								throw new Exception("Only one HTML file name allowed.");
							break;

						case "-master":
							if (i >= c)
								throw new Exception("Missing master file name.");

							MasterFiles.Add(args[i++]);
							break;

						case "-css":
							if (i >= c)
								throw new Exception("Missing CSS file name.");

							CssFiles.Add(args[i++]);
							break;

						case "-?":
							Help = true;
							break;

						default:
							throw new Exception("Unrecognized switch: " + s);
					}
				}

				if (Help || c == 0)
				{
					ConsoleOut.WriteLine("Computes source code statistics.");
					ConsoleOut.WriteLine();
					ConsoleOut.WriteLine("Statistics (number of values, sum and average) are computed on the size of");
					ConsoleOut.WriteLine("all files, and on the number of rows in text files. They are computed per");
					ConsoleOut.WriteLine("file type (extension), per project (local name of project folder) and per");
					ConsoleOut.WriteLine("solution (local name of solution folder). If files reside in git");
					ConsoleOut.WriteLine("repositories, and git is installed, statistics are also computed per user");
					ConsoleOut.WriteLine("name.");
					ConsoleOut.WriteLine();
					ConsoleOut.WriteLine("Folders are processed recursively. Folders named bin and obj, containing");
					ConsoleOut.WriteLine("compiler output, as well as folders used internally by git and Visual");
					ConsoleOut.WriteLine("Studio (.git and .vs), are excluded automatically. Folders in a solution");
					ConsoleOut.WriteLine("folder that are only used to group project folders, and folders in a");
					ConsoleOut.WriteLine("working folder that are only used to group solution folders, are");
					ConsoleOut.WriteLine("recognized, and not reported as projects or solutions.");
					ConsoleOut.WriteLine();
					ConsoleOut.WriteLine("Command line switches:");
					ConsoleOut.WriteLine();
					ConsoleOut.WriteLine("-p PROJECTFOLDER      Includes a project folder. The switch can be used");
					ConsoleOut.WriteLine("                      multiple times.");
					ConsoleOut.WriteLine("-s SOLUTIONFOLDER     Includes a solution folder, containing project");
					ConsoleOut.WriteLine("                      folders. The switch can be used multiple times.");
					ConsoleOut.WriteLine("-w WORKINGFOLDER      Includes a working folder, containing solution");
					ConsoleOut.WriteLine("                      folders. The switch can be used multiple times.");
					ConsoleOut.WriteLine("-x FOLDER             Excludes a folder, and its sub-folders. The switch");
					ConsoleOut.WriteLine("                      can be used multiple times.");
					ConsoleOut.WriteLine("-i FILENAME           XML file containing statistics from a previous run.");
					ConsoleOut.WriteLine("                      If provided, differences from the previous run are");
					ConsoleOut.WriteLine("                      computed.");
					ConsoleOut.WriteLine("-o FILENAME           File name of XML file to generate, containing the");
					ConsoleOut.WriteLine("                      statistics. The namespace of the XML is");
					ConsoleOut.WriteLine("                      http://waher.se/Schema/CodeStat.xsd");
					ConsoleOut.WriteLine("-r FILENAME           File name of report to generate, presenting the");
					ConsoleOut.WriteLine("                      statistics. The format of the report is Markdown.");
					ConsoleOut.WriteLine("                      It is adapted to the IoT Gateway, and can be");
					ConsoleOut.WriteLine("                      published using its web server.");
					ConsoleOut.WriteLine("-h FILENAME           File name of HTML file to generate, containing the");
					ConsoleOut.WriteLine("                      report. The HTML file can be viewed without a web");
					ConsoleOut.WriteLine("                      server, as graphs, diagrams and a style sheet are");
					ConsoleOut.WriteLine("                      embedded in it. GraphViz must be installed for the");
					ConsoleOut.WriteLine("                      diagrams to be included.");
					ConsoleOut.WriteLine("-master RELNAME       Adds a Master file declaration to the top of the");
					ConsoleOut.WriteLine("                      report. The reference must be relative to the");
					ConsoleOut.WriteLine("                      generated report file. The switch can be used");
					ConsoleOut.WriteLine("                      multiple times.");
					ConsoleOut.WriteLine("-css RELNAME          Adds a CSS file declaration to the top of the");
					ConsoleOut.WriteLine("                      report. The reference must be relative to the");
					ConsoleOut.WriteLine("                      generated report file. The switch can be used");
					ConsoleOut.WriteLine("                      multiple times. If neither -master nor -css is");
					ConsoleOut.WriteLine("                      used, the report uses the current theme of the");
					ConsoleOut.WriteLine("                      IoT Gateway, and the HTML file uses the embedded");
					ConsoleOut.WriteLine("                      style sheet.");
					ConsoleOut.WriteLine("-?                    Help.");
					return 0;
				}

				if (!HasFolders)
					throw new Exception("No project, solution or working folder specified.");

				bool HasReport = !string.IsNullOrEmpty(ReportFileName);
				bool HasHtml = !string.IsNullOrEmpty(HtmlFileName);

				if (string.IsNullOrEmpty(OutputFileName) && !HasReport && !HasHtml)
					throw new Exception("No output, report or HTML file name specified.");

				if (!HasReport && !HasHtml && (MasterFiles.Count > 0 || CssFiles.Count > 0))
					throw new Exception("Master and CSS files can only be used together with a report or HTML file name.");

				if (IsSameFile(ReportFileName, OutputFileName) || IsSameFile(ReportFileName, InputFileName))
					throw new Exception("The report must not have the same file name as the XML files.");

				if (IsSameFile(HtmlFileName, ReportFileName) || IsSameFile(HtmlFileName, OutputFileName) || IsSameFile(HtmlFileName, InputFileName))
					throw new Exception("The HTML file must not have the same file name as the report or the XML files.");

				if (!string.IsNullOrEmpty(InputFileName))
				{
					if (!File.Exists(InputFileName))
						throw new Exception("Input file not found: " + InputFileName);

					Previous = LoadPrevious(InputFileName);
				}

				foreach (string FileName in new string[] { InputFileName, OutputFileName, ReportFileName, HtmlFileName })
				{
					if (!string.IsNullOrEmpty(FileName))
						Scanner.IgnoreFile(FileName);
				}

				ConsoleOut.WriteLine("Scanning folders.");
				Scanner.Scan();

				SourceFile[] Files = Scanner.Files;

				ConsoleOut.WriteLine("Counting rows in " + Format(Files.Length) + " files.");
				Parallel.ForEach(Files, CountRows);

				await ReviewRepositories(Scanner.Repositories, Statistics);

				foreach (SourceFile File in Files)
					Statistics.Add(File);

				if (Previous is not null)
					Statistics.Compare(Previous);

				if (!string.IsNullOrEmpty(OutputFileName))
				{
					CreateFolder(OutputFileName);
					Statistics.Save(OutputFileName);

					ConsoleOut.WriteLine("Statistics saved to " + OutputFileName);
				}

				if (HasReport || HasHtml)
				{
					Report Report = new(Statistics, Files, args, [.. MasterFiles], [.. CssFiles]);

					if (HasReport)
					{
						CreateFolder(ReportFileName);
						await Runtime.IO.Files.WriteAllTextAsync(ReportFileName, Report.ToMarkdown(true, true));

						ConsoleOut.WriteLine("Report saved to " + ReportFileName);
					}

					if (HasHtml)
					{
						string Html = await HtmlReport.ToHtml(Report, Path.GetFullPath(HasReport ? ReportFileName : HtmlFileName));

						CreateFolder(HtmlFileName);
						await Runtime.IO.Files.WriteAllTextAsync(HtmlFileName, Html);

						ConsoleOut.WriteLine("HTML saved to " + HtmlFileName);
					}
				}

				ConsoleOut.WriteLine();
				ConsoleOut.WriteLine("Files: " + Format(Statistics.Total.Size.Count) + " (" +
					Format(Statistics.Total.Rows.Count) + " text files)");
				ConsoleOut.WriteLine("Size:  " + Format(Statistics.Total.Size.Sum) + " bytes");
				ConsoleOut.WriteLine("Rows:  " + Format(Statistics.Total.Rows.Sum));

				return 0;
			}
			catch (Exception ex)
			{
				ConsoleOut.WriteLine();
				WriteLine(ex.Message, ConsoleColor.Red);
				return -1;
			}
			finally
			{
				ConsoleOut.Flush(true);
			}
		}

		/// <summary>
		/// Loads statistics from a previous run.
		/// </summary>
		/// <param name="FileName">File name.</param>
		/// <returns>Statistics from the previous run.</returns>
		/// <exception cref="Exception">If the file does not contain valid statistics.</exception>
		private static CodeStatistics LoadPrevious(string FileName)
		{
			try
			{
				return CodeStatistics.Load(FileName);
			}
			catch (XmlException ex)
			{
				throw new Exception("Input file " + FileName + " does not contain valid XML: " + ex.Message);
			}
			catch (XmlSchemaException ex)
			{
				throw new Exception("Input file " + FileName + " does not contain valid source code statistics: " + ex.Message);
			}
		}

		/// <summary>
		/// Counts the rows in a file. A warning is shown, if not able to read the file.
		/// </summary>
		/// <param name="File">File</param>
		private static void CountRows(SourceFile File)
		{
			try
			{
				File.CountRows();
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				Warning("Unable to read " + File.FullName + ": " + ex.Message);
			}
		}

		/// <summary>
		/// Reviews git repositories, to find out who has made changes. A warning is shown, if not able to review a repository.
		/// </summary>
		/// <param name="Repositories">Git repositories.</param>
		/// <param name="Statistics">Statistics to add commits to.</param>
		private static async Task ReviewRepositories(GitRepository[] Repositories, CodeStatistics Statistics)
		{
			if (Repositories.Length == 0)
				return;

			string GitExecutable = GitClient.FindExecutable();

			if (string.IsNullOrEmpty(GitExecutable))
			{
				Warning("Git was not found. Statistics per user are not available.");
				return;
			}

			using GitClient Git = new(GitExecutable);

			foreach (GitRepository Repository in Repositories)
			{
				ConsoleOut.WriteLine("Reviewing git repository " + Repository.RootFolder);

				try
				{
					await Repository.Review(Git, Statistics);
				}
				catch (Exception ex)
				{
					Warning("Unable to review git repository " + Repository.RootFolder + ": " + ex.Message);
				}
			}
		}

		/// <summary>
		/// Checks if two file names refer to the same file.
		/// </summary>
		/// <param name="FileName1">First file name. Can be null.</param>
		/// <param name="FileName2">Second file name. Can be null.</param>
		/// <returns>If both file names refer to the same file.</returns>
		private static bool IsSameFile(string FileName1, string FileName2)
		{
			return !string.IsNullOrEmpty(FileName1) && !string.IsNullOrEmpty(FileName2) &&
				FolderScanner.PathComparer.Equals(Path.GetFullPath(FileName1), Path.GetFullPath(FileName2));
		}

		/// <summary>
		/// Creates the folder of a file, if it does not exist.
		/// </summary>
		/// <param name="FileName">File name.</param>
		private static void CreateFolder(string FileName)
		{
			string Folder = Path.GetDirectoryName(Path.GetFullPath(FileName));

			if (!string.IsNullOrEmpty(Folder) && !Directory.Exists(Folder))
				Directory.CreateDirectory(Folder);
		}

		/// <summary>
		/// Formats an integer number. The format does not depend on the language settings of the machine.
		/// </summary>
		/// <param name="Value">Number</param>
		/// <returns>Formatted number.</returns>
		private static string Format(long Value)
		{
			return Value.ToString("N0", CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Shows a warning message.
		/// </summary>
		/// <param name="Message">Message</param>
		internal static void Warning(string Message)
		{
			WriteLine(Message, ConsoleColor.Yellow);
		}

		/// <summary>
		/// Shows a message, using a given color.
		/// </summary>
		/// <param name="Message">Message</param>
		/// <param name="Color">Color</param>
		private static void WriteLine(string Message, ConsoleColor Color)
		{
			ConsoleOut.Write((Output) => Output.WriteLine(Message), Color, null);
		}
	}
}
