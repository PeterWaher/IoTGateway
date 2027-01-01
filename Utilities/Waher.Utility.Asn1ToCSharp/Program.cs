using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1;
using Waher.Runtime.Console;

namespace Waher.Utility.Asn1ToCSharp
{
	/// <summary>
	/// Creates C# files from definitions made in ASN.1 files.
	///
	/// Command line switches:
	///
	/// -n NAMESPACE          Defines a base namespace. Can be
	///                       used multiple times, to place code
	///                       in different namespaces.
	/// -o FOLDER             Path to folder where C# files will be
	///                       stored. Can be used multiple times
	///                       in one call, to place different files
	///                       in different output folders.
	/// -f IMPORT_FOLDER      Path to a folder where import files
	///                       may be stored. Can be used multiple
	///                       times to define different folders.
	/// -r REFERENCE_FOLDER REFERENCE_NAMESPACE
	///                       Path to a folder where import files
	///                       may be stored, that are only used as
	///                       references: No C# files are created
	///                       for modules defined in them, or in
	///                       the modules they import. Instead,
	///                       generated code refers to code
	///                       generated for them previously (for
	///                       instance in another library), in the
	///                       base namespace REFERENCE_NAMESPACE.
	///                       Reference folders are searched before
	///                       other folders. Can be used multiple
	///                       times to define different folders.
	/// -t                    Only load files from top input
	///                       folder(s).
	/// -s                    Load files recursively from input
	///                       folder(s) and their subfolders.
	/// -i PATTERN            Search pattern for ASN.1 files, or
	///                       single ASN.1 file to convert to C#.
	/// -?                    Help.
	///
	/// Import files are named after the modules they define, with
	/// the extension of the file importing them.
	///
	/// C# files are only written if their contents have changed.
	/// </summary>
	class Program
	{
		static async Task<int> Main(string[] args)
		{
			try
			{
				CSharpExportSettings Settings = new(string.Empty);
				List<string> ImportFolders = [];
				List<Asn1ReferenceFolder> ReferenceFolders = [];
				Dictionary<string, bool> ExportedModules = [];
				Dictionary<string, string> OutputFiles = [];
				SearchOption SearchOption = SearchOption.TopDirectoryOnly;
				string OutputFolder = null;
				string s;
				int i = 0;
				int c = args.Length;

				while (i < c)
				{
					s = args[i++].ToLower();

					switch (s)
					{
						case "-n":
							if (i >= c)
								throw new Exception("Missing namespace.");

							Settings = new CSharpExportSettings(args[i++]);
							break;

						case "-o":
							if (i >= c)
								throw new Exception("Missing output folder.");

							OutputFolder = Path.GetFullPath(args[i++]);

							if (!Directory.Exists(OutputFolder))
								Directory.CreateDirectory(OutputFolder);
							break;

						case "-f":
							if (i >= c)
								throw new Exception("Missing import folder.");

							s = Path.GetFullPath(args[i++]);

							if (!Directory.Exists(s))
								throw new Exception("Import folder does not exist: " + s);

							if (!ImportFolders.Contains(s))
								ImportFolders.Add(s);
							break;

						case "-r":
							if (i >= c)
								throw new Exception("Missing reference folder.");

							s = Path.GetFullPath(args[i++]);

							if (!Directory.Exists(s))
								throw new Exception("Reference folder does not exist: " + s);

							if (i >= c || string.IsNullOrWhiteSpace(args[i]))
								throw new Exception("Missing reference namespace, for reference folder: " + s);

							string ReferenceNamespace = args[i++];
							bool Found = false;

							foreach (Asn1ReferenceFolder ReferenceFolder in ReferenceFolders)
							{
								if (ReferenceFolder.Folder == s)
								{
									if (ReferenceFolder.Namespace != ReferenceNamespace)
									{
										throw new Exception("Reference folder already defined, with namespace " +
											ReferenceFolder.Namespace + ": " + s);
									}

									Found = true;
									break;
								}
							}

							if (!Found)
								ReferenceFolders.Add(new Asn1ReferenceFolder(s, ReferenceNamespace));
							break;

						case "-t":
							SearchOption = SearchOption.TopDirectoryOnly;
							break;

						case "-s":
							SearchOption = SearchOption.AllDirectories;
							break;

						case "-i":

							if (string.IsNullOrWhiteSpace(Settings.BaseNamespace))
								throw new Exception("No base namespace provided.");

							if (string.IsNullOrWhiteSpace(OutputFolder))
								throw new Exception("No output folder provided.");

							if (i >= c)
								throw new Exception("Missing input file or search pattern.");

							s = args[i++];

							List<string> InputFiles = [];

							if (File.Exists(s))
								InputFiles.Add(s);
							else
							{
								string Pattern = Path.GetFileName(s);

								s = Path.GetDirectoryName(s);
								if (string.IsNullOrEmpty(s))
									throw new Exception("Pattern must have a search path.");

								string Folder = Path.GetFullPath(s);

								foreach (string FileName in Directory.GetFiles(Folder, Pattern, SearchOption))
									InputFiles.Add(FileName);
							}

							foreach (string FileName in InputFiles)
							{
								ConsoleOut.WriteLine("Loading " + FileName + "...");

								Asn1Document Doc = await Asn1Document.FromFile(FileName, [.. ImportFolders],
									[.. ReferenceFolders]);

								ConsoleOut.WriteLine("Generating C#...");

								string CSharp = await Doc.ExportCSharp(Settings);
								string OutputFileName = Path.Combine(OutputFolder, Path.ChangeExtension(Path.GetFileName(FileName), "cs"));

								OutputFiles[OutputFileName] = CSharp;

								foreach (string ImportedModule in Settings.Modules)
								{
									if (ExportedModules.ContainsKey(ImportedModule))
										continue;

									CSharp = Settings.GetCode(ImportedModule);
									OutputFileName = Path.Combine(OutputFolder, Path.ChangeExtension(ImportedModule, "cs"));

									OutputFiles[OutputFileName] = CSharp;

									ExportedModules[ImportedModule] = true;
								}
							}

							break;

						case "-?":
							ConsoleOut.WriteLine("Creates C# files from definitions made in ASN.1 files.");
							ConsoleOut.WriteLine();
							ConsoleOut.WriteLine("Command line switches:");
							ConsoleOut.WriteLine();
							ConsoleOut.WriteLine("-n NAMESPACE          Defines a base namespace. Can be");
							ConsoleOut.WriteLine("                      used multiple times, to place code");
							ConsoleOut.WriteLine("                      in different namespaces.");
							ConsoleOut.WriteLine("-o FOLDER             Path to folder where C# files will be");
							ConsoleOut.WriteLine("                      stored. Can be used multiple times");
							ConsoleOut.WriteLine("                      in one call, to place different files");
							ConsoleOut.WriteLine("                      in different output folders.");
							ConsoleOut.WriteLine("-f IMPORT_FOLDER      Path to a folder where import files");
							ConsoleOut.WriteLine("                      may be stored. Can be used multiple");
							ConsoleOut.WriteLine("                      times to define different folders.");
							ConsoleOut.WriteLine("-r REFERENCE_FOLDER REFERENCE_NAMESPACE");
							ConsoleOut.WriteLine("                      Path to a folder where import files");
							ConsoleOut.WriteLine("                      may be stored, that are only used as");
							ConsoleOut.WriteLine("                      references: No C# files are created");
							ConsoleOut.WriteLine("                      for modules defined in them, or in");
							ConsoleOut.WriteLine("                      the modules they import. Instead,");
							ConsoleOut.WriteLine("                      generated code refers to code");
							ConsoleOut.WriteLine("                      generated for them previously (for");
							ConsoleOut.WriteLine("                      instance in another library), in the");
							ConsoleOut.WriteLine("                      base namespace REFERENCE_NAMESPACE.");
							ConsoleOut.WriteLine("                      Reference folders are searched before");
							ConsoleOut.WriteLine("                      other folders. Can be used multiple");
							ConsoleOut.WriteLine("                      times to define different folders.");
							ConsoleOut.WriteLine("-t                    Only load files from top input");
							ConsoleOut.WriteLine("                      folder(s).");
							ConsoleOut.WriteLine("-s                    Load files recursively from input");
							ConsoleOut.WriteLine("                      folder(s) and their subfolders.");
							ConsoleOut.WriteLine("-i PATTERN            Search pattern for ASN.1 files, or");
							ConsoleOut.WriteLine("                      single ASN.1 file to convert to C#.");
							ConsoleOut.WriteLine("-?                    Help.");
							ConsoleOut.WriteLine();
							ConsoleOut.WriteLine("Import files are named after the modules they define, with");
							ConsoleOut.WriteLine("the extension of the file importing them.");
							ConsoleOut.WriteLine();
							ConsoleOut.WriteLine("C# files are only written if their contents have changed.");
							break;

						default:
							throw new Exception("Unrecognized switch: " + s);
					}
				}

				// A module that is both imported and an input file is generated twice. Files are written
				// when all modules have been generated, so that only the last version is written.

				foreach (KeyValuePair<string, string> OutputFile in OutputFiles)
					Export(OutputFile.Key, OutputFile.Value);

				return 0;
			}
			catch (Exception ex)
			{
				ConsoleOut.WriteLine(ex.Message);
				return -1;
			}
			finally
			{
				ConsoleOut.Flush(true);
			}
		}

		/// <summary>
		/// Exports a C# file, if its contents have changed. Files that are unchanged are not
		/// written again: It would make the projects using them compile again, and it fails if
		/// another program (such as git) is reading the file at the same time.
		/// </summary>
		/// <param name="FileName">Name of C# file.</param>
		/// <param name="CSharp">C# code.</param>
		private static void Export(string FileName, string CSharp)
		{
			byte[] Bin = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(CSharp)];

			if (File.Exists(FileName) && File.ReadAllBytes(FileName).AsSpan().SequenceEqual(Bin))
				ConsoleOut.WriteLine("Unchanged: " + FileName);
			else
			{
				ConsoleOut.WriteLine("Exporting " + FileName + "...");
				File.WriteAllBytes(FileName, Bin);
			}
		}
	}
}
