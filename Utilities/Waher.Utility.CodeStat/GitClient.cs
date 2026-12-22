using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.SystemFiles;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Executes git commands.
	/// </summary>
	public class GitClient : IDisposable
	{
		private static readonly Environment.SpecialFolder[] programFolders =
		[
			Environment.SpecialFolder.ProgramFiles,
			Environment.SpecialFolder.ProgramFilesX86,
			Environment.SpecialFolder.LocalApplicationData
		];

		private static readonly string[] gitFolders =
		[
			"Git/cmd",
			"Programs/Git/cmd",
			"Microsoft Visual Studio/*/*/Common7/IDE/CommonExtensions/Microsoft/TeamFoundation/Team Explorer/Git/cmd",
			"GitHubDesktop/app-*/resources/app/git/cmd"
		];

		private static readonly string[] binaryFileExtensions =
		[
			"7z", "appx", "appxbundle", "avi", "bmp", "cab", "dll", "docx", "dylib", "eot", "exe", "gif", "gz", "ico", "iso", "jar",
			"jpeg", "jpg", "lib", "mov", "mp3", "mp4", "msi", "msix", "msixbundle", "nupkg", "otf", "pdb", "pdf", "png", "pptx", "rar",
			"snupkg", "so", "tif", "tiff", "ttf", "wav", "webm", "webp", "woff", "woff2", "xlsx", "zip"
		];

		private readonly string executable;
		private readonly string attributesFile;

		/// <summary>
		/// Executes git commands.
		/// </summary>
		/// <param name="Executable">Full path of the git executable file.</param>
		public GitClient(string Executable)
		{
			StringBuilder Attributes = new();

			// Git has to extract entire files from the repository, to find out that they are binary. Letting it know beforehand saves a
			// lot of time, if there are large binary files (installers, for example) in the history of the repository.

			foreach (string Extension in binaryFileExtensions)
				Attributes.Append("*." + Extension + " binary\n");

			this.executable = Executable;
			this.attributesFile = Path.GetTempFileName();

			File.WriteAllText(this.attributesFile, Attributes.ToString());
		}

		/// <summary>
		/// Finds git on the machine.
		/// </summary>
		/// <returns>Full path of the git executable file, or null if git is not available.</returns>
		public static string FindExecutable()
		{
			string ExecutableName = "git" + FileSystem.ExecutableExtension;
			string FileName;

			// Starting git without its full path would make the operating system look for it in the current folder also. The current
			// folder might contain the files being reviewed, which should not be executed.

			foreach (string s in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(Path.PathSeparator))
			{
				string Folder = s.Trim().Trim('"');

				if (Path.IsPathFullyQualified(Folder) && File.Exists(FileName = Path.Combine(Folder, ExecutableName)))
					return FileName;
			}

			// Git is not necessarily available in the path, if installed by itself, or together with a development environment.

			foreach (string GitFolder in gitFolders)
			{
				foreach (string ProgramFolder in FileSystem.GetFolders(programFolders))
				{
					foreach (string Folder in FindFolders(ProgramFolder, GitFolder.Split('/')))
					{
						if (File.Exists(FileName = Path.Combine(Folder, ExecutableName)))
							return FileName;
					}
				}
			}

			return null;
		}

		/// <summary>
		/// Finds folders matching a path.
		/// </summary>
		/// <param name="Folder">Folder to start in.</param>
		/// <param name="Path">Names of sub-folders. Names can contain wildcards.</param>
		/// <returns>Existing folders matching the path. If they contain version numbers, the latest versions are returned first.</returns>
		private static List<string> FindFolders(string Folder, string[] Path)
		{
			List<string> Folders = [Folder];

			foreach (string Name in Path)
			{
				List<string> SubFolders = [];

				foreach (string Parent in Folders)
				{
					try
					{
						if (Directory.Exists(Parent))
							SubFolders.AddRange(Directory.GetDirectories(Parent, Name));
					}
					catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
					{
						// Ignore folders that are not accessible.
					}
				}

				SubFolders.Sort((s1, s2) => string.CompareOrdinal(s2, s1));
				Folders = SubFolders;
			}

			return Folders;
		}

		/// <summary>
		/// Executes a git command.
		/// </summary>
		/// <param name="Folder">Folder to execute the command in.</param>
		/// <param name="Input">Standard input, or null if none.</param>
		/// <param name="Arguments">Command, and its arguments.</param>
		/// <returns>Standard output.</returns>
		/// <exception cref="Exception">If git reports an error.</exception>
		public async Task<string> Execute(string Folder, string Input, params string[] Arguments)
		{
			ProcessStartInfo StartInfo = new()
			{
				FileName = this.executable,
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardInput = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				StandardInputEncoding = Encoding.ASCII,
				StandardOutputEncoding = Encoding.UTF8,
				StandardErrorEncoding = Encoding.UTF8
			};

			StartInfo.ArgumentList.Add("-C");
			StartInfo.ArgumentList.Add(Folder);
			StartInfo.ArgumentList.Add("-c");
			StartInfo.ArgumentList.Add("core.attributesFile=" + this.attributesFile);
			StartInfo.ArgumentList.Add("--literal-pathspecs");

			foreach (string Argument in Arguments)
				StartInfo.ArgumentList.Add(Argument);

			// Git defines these variables, if it executes the utility (from a hook, for example). They would refer to another repository.

			StartInfo.Environment.Remove("GIT_DIR");
			StartInfo.Environment.Remove("GIT_WORK_TREE");

			using Process Process = System.Diagnostics.Process.Start(StartInfo);

			Task<string> Output = Process.StandardOutput.ReadToEndAsync();
			Task<string> Error = Process.StandardError.ReadToEndAsync();

			try
			{
				await Process.StandardInput.WriteAsync(Input);
				Process.StandardInput.Close();
			}
			catch (IOException)
			{
				// Git terminated without reading its input. The reason is available in the error output.
			}

			await Task.WhenAll(Output, Error, Process.WaitForExitAsync());

			if (Process.ExitCode != 0)
			{
				string Message = Error.Result.Trim();
				int i = Message.IndexOf('\n');

				if (i > 0)
					Message = Message[..i].TrimEnd();   // The remaining rows contain suggestions.

				if (!string.IsNullOrEmpty(Message))
					throw new Exception(Message);
				else if (Process.ExitCode != 1)         // 1 is a negative answer to a query, if no error message is provided.
					throw new Exception("Git returned exit code " + Process.ExitCode.ToString() + ".");
			}

			return Output.Result;
		}

		/// <summary>
		/// Deletes temporary files.
		/// </summary>
		public void Dispose()
		{
			try
			{
				File.Delete(this.attributesFile);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				// Ignore. File resides in the folder for temporary files.
			}
		}
	}
}
