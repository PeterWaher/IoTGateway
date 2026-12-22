using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Finds the files to include in the statistics, and determines which solution, project and git repository each file
	/// belongs to.
	///
	/// Sub-folders of a working folder are solution folders, and sub-folders of a solution folder are project folders. Solution
	/// files, git repositories and project files are used to recognize folders that are only used to group solutions or projects.
	/// Such folders are neither solution folders nor project folders, but contain such folders.
	/// </summary>
	public class FolderScanner
	{
		private const string gitName = ".git";

		private static readonly bool ignoreCase = OperatingSystem.IsWindows() || OperatingSystem.IsMacOS();
		private static readonly string[] automaticallyExcluded = ["bin", "obj", ".vs", gitName];

		private readonly Dictionary<string, FolderType> folders = new(PathComparer);
		private readonly Dictionary<string, bool> ignoredFiles = new(PathComparer);
		private readonly Dictionary<string, bool> loaded = new(PathComparer);
		private readonly SortedDictionary<string, GitRepository> repositories = new(PathComparer);
		private readonly List<SourceFile> files = [];

		/// <summary>
		/// Finds the files to include in the statistics, and determines which solution, project and git repository each file
		/// belongs to.
		/// </summary>
		public FolderScanner()
		{
		}

		/// <summary>
		/// Compares paths, the way file systems on the current platform normally do.
		/// </summary>
		public static StringComparer PathComparer => ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

		/// <summary>
		/// Compares paths, the way file systems on the current platform normally do.
		/// </summary>
		public static StringComparison PathComparison => ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

		/// <summary>
		/// Files found.
		/// </summary>
		public SourceFile[] Files => [.. this.files];

		/// <summary>
		/// Git repositories containing any of the files found.
		/// </summary>
		public GitRepository[] Repositories => [.. this.repositories.Values];

		/// <summary>
		/// If sub-folders with a given name are excluded automatically. This is the case for compiler output (bin and obj folders),
		/// and for folders used internally by git (.git) and Visual Studio (.vs).
		/// </summary>
		/// <param name="FolderName">Local name of folder.</param>
		/// <returns>If the folder is excluded.</returns>
		public static bool IsExcludedAutomatically(string FolderName)
		{
			foreach (string Name in automaticallyExcluded)
			{
				if (string.Equals(Name, FolderName, StringComparison.OrdinalIgnoreCase))
					return true;
			}

			return false;
		}

		/// <summary>
		/// Adds a folder explicitly mentioned by the user.
		/// </summary>
		/// <param name="Type">Type of folder.</param>
		/// <param name="Folder">Folder</param>
		/// <returns>Full path of folder.</returns>
		/// <exception cref="Exception">If the folder does not exist, or has already been added.</exception>
		public string AddFolder(FolderType Type, string Folder)
		{
			if (string.IsNullOrWhiteSpace(Folder))
				throw new Exception(Type.ToString() + " folder must not be empty.");

			string FullName = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Folder));

			if (!Directory.Exists(FullName))
				throw new Exception(Type.ToString() + " folder not found: " + FullName);

			FullName = GetActualName(FullName);

			if (!this.folders.TryAdd(FullName, Type))
				throw new Exception("Folder specified more than once: " + FullName);

			return FullName;
		}

		/// <summary>
		/// Ignores a file, if found in any of the folders.
		/// </summary>
		/// <param name="FileName">File name.</param>
		public void IgnoreFile(string FileName)
		{
			this.ignoredFiles[Path.GetFullPath(FileName)] = true;
		}

		/// <summary>
		/// Gets the name of a folder, as it is stored in the file system. It may differ from the name given by the user, if the file
		/// system ignores the case of file names.
		/// </summary>
		/// <param name="Folder">Full path of folder, as given by the user.</param>
		/// <returns>Full path of folder, as it is stored in the file system.</returns>
		private static string GetActualName(string Folder)
		{
			string Parent = ignoreCase ? Path.GetDirectoryName(Folder) : null;
			if (string.IsNullOrEmpty(Parent))
				return Folder;

			string Name = Path.GetFileName(Folder);

			try
			{
				foreach (string SubFolder in Directory.EnumerateDirectories(Parent, Name))
				{
					if (PathComparer.Equals(Path.GetFileName(SubFolder), Name))
					{
						Name = Path.GetFileName(SubFolder);
						break;
					}
				}
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				// Access to the parent folder is not required. Use the name given by the user.
			}

			return Path.Combine(GetActualName(Parent), Name);
		}

		/// <summary>
		/// Scans the folders, and their sub-folders, for files.
		/// </summary>
		/// <exception cref="Exception">If a folder is both included and excluded.</exception>
		public void Scan()
		{
			List<KeyValuePair<string, FolderType>> ToScan = [];

			foreach (KeyValuePair<string, FolderType> P in this.folders)
			{
				if (P.Value == FolderType.Excluded)
					continue;

				foreach (KeyValuePair<string, FolderType> P2 in this.folders)
				{
					if (P2.Value == FolderType.Excluded && IsInFolder(P.Key, P2.Key))
						throw new Exception(P.Value.ToString() + " folder is in an excluded folder: " + P.Key);
				}

				ToScan.Add(P);
			}

			// Folders are scanned before their sub-folders. This makes sure files are only included once, if both a folder and one of
			// its sub-folders have been mentioned.

			ToScan.Sort((P1, P2) => P1.Key.Length - P2.Key.Length);

			foreach (KeyValuePair<string, FolderType> P in ToScan)
			{
				if (this.loaded.ContainsKey(P.Key))
					continue;

				Folder Folder = this.Load(new DirectoryInfo(P.Key));
				this.Process(Folder, P.Value, null, Folder.IsRepository ? null : this.FindRepository(Folder));
			}
		}

		/// <summary>
		/// Checks if a file or folder is the same as a folder, or resides in the folder, or any of its sub-folders.
		/// </summary>
		/// <param name="FullName">Full path of file or folder.</param>
		/// <param name="Folder">Full path of folder.</param>
		/// <returns>If the file or folder is in the folder.</returns>
		private static bool IsInFolder(string FullName, string Folder)
		{
			if (!FullName.StartsWith(Folder, PathComparison))
				return false;

			return FullName.Length == Folder.Length ||
				Path.EndsInDirectorySeparator(Folder) ||
				FullName[Folder.Length] == Path.DirectorySeparatorChar;
		}

		/// <summary>
		/// Loads information about a folder, its files and its sub-folders.
		/// </summary>
		/// <param name="Directory">Folder</param>
		/// <returns>Folder information.</returns>
		private Folder Load(DirectoryInfo Directory)
		{
			FolderType? ExplicitType = this.folders.TryGetValue(Directory.FullName, out FolderType Type) ? Type : null;
			Folder Result = new(Directory, ExplicitType);
			List<DirectoryInfo> ToLoad = [];

			if (ExplicitType.HasValue)
			{
				lock (this.loaded)
				{
					this.loaded[Directory.FullName] = true;
				}
			}

			try
			{
				foreach (FileSystemInfo Item in Directory.EnumerateFileSystemInfos())
				{
					if (Item.Name == gitName)   // Is a file in submodules, and in additional working trees.
						Result.SetRepository();
					else if (Item.Attributes.HasFlag(FileAttributes.ReparsePoint) && Item.LinkTarget is not null)
						continue;   // Link to a file or folder that resides elsewhere.
					else if (Item is FileInfo File)
					{
						if (!this.ignoredFiles.ContainsKey(File.FullName))
							Result.Add(File);
					}
					else if (Item is DirectoryInfo SubFolder)
					{
						if (!IsExcludedAutomatically(SubFolder.Name) &&
							!(this.folders.TryGetValue(SubFolder.FullName, out Type) && Type == FolderType.Excluded))
						{
							ToLoad.Add(SubFolder);
						}
					}
				}
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				Program.Warning("Unable to access all of folder " + Directory.FullName + ": " + ex.Message);
			}

			// Sub-folders are loaded in parallel, as most of the time is spent waiting for the file system.

			Folder[] SubFolders = new Folder[ToLoad.Count];

			Parallel.For(0, SubFolders.Length, (i) => SubFolders[i] = this.Load(ToLoad[i]));

			foreach (Folder SubFolder in SubFolders)
				Result.Add(SubFolder);

			return Result;
		}

		/// <summary>
		/// Finds the git repository a folder belongs to, if the folder is not itself the root folder of a git repository.
		/// </summary>
		/// <param name="Folder">Folder</param>
		/// <returns>Git repository, or null if the folder does not belong to a git repository.</returns>
		private GitRepository FindRepository(Folder Folder)
		{
			string RootFolder = Path.GetDirectoryName(Folder.FullName);

			while (!string.IsNullOrEmpty(RootFolder))
			{
				if (Path.Exists(Path.Combine(RootFolder, gitName)))
					return this.GetRepository(RootFolder, Folder.FullName);

				RootFolder = Path.GetDirectoryName(RootFolder);
			}

			return null;
		}

		/// <summary>
		/// Gets the object representing a git repository.
		/// </summary>
		/// <param name="RootFolder">Root folder of git repository.</param>
		/// <param name="Folder">Folder in git repository, whose files are included in the statistics.</param>
		/// <returns>Git repository</returns>
		private GitRepository GetRepository(string RootFolder, string Folder)
		{
			if (!this.repositories.TryGetValue(RootFolder, out GitRepository Repository))
			{
				Repository = new GitRepository(RootFolder);
				this.repositories[RootFolder] = Repository;

				foreach (KeyValuePair<string, FolderType> P in this.folders)
				{
					if (P.Value == FolderType.Excluded && IsInFolder(P.Key, RootFolder))
						Repository.Exclude(P.Key);
				}

				foreach (string FileName in this.ignoredFiles.Keys)
				{
					if (IsInFolder(FileName, RootFolder))
						Repository.Exclude(FileName);
				}
			}

			Repository.Include(Folder);

			return Repository;
		}

		/// <summary>
		/// Processes a folder of a given type.
		/// </summary>
		/// <param name="Folder">Folder</param>
		/// <param name="Type">Type of folder.</param>
		/// <param name="Solution">Name of solution the folder resides in, or null if none.</param>
		/// <param name="Repository">Git repository the folder resides in, or null if none.</param>
		private void Process(Folder Folder, FolderType Type, string Solution, GitRepository Repository)
		{
			switch (Type)
			{
				case FolderType.Working:
					this.ProcessWorkingFolder(Folder, Repository);
					break;

				case FolderType.Solution:
					this.ProcessSolutionFolder(Folder, Folder.Name, Repository);
					break;

				case FolderType.Project:
					this.ProcessProjectFolder(Folder, Solution, Folder.Name, true, Repository);
					break;
			}
		}

		/// <summary>
		/// Processes a working folder, or a folder in a working folder that groups solution folders.
		/// </summary>
		/// <param name="Folder">Folder</param>
		/// <param name="Repository">Git repository the folder resides in, or null if none.</param>
		private void ProcessWorkingFolder(Folder Folder, GitRepository Repository)
		{
			Repository = this.AddFiles(Folder, null, null, Repository);

			foreach (Folder SubFolder in Folder.SubFolders)
			{
				if (SubFolder.ExplicitType.HasValue)
					this.Process(SubFolder, SubFolder.ExplicitType.Value, null, Repository);
				else if (SubFolder.ContainsSolutions && !SubFolder.IsSolution)
					this.ProcessWorkingFolder(SubFolder, Repository);
				else
					this.ProcessSolutionFolder(SubFolder, SubFolder.Name, Repository);
			}
		}

		/// <summary>
		/// Processes a solution folder, or a folder in a solution folder that groups project folders.
		/// </summary>
		/// <param name="Folder">Folder</param>
		/// <param name="Solution">Name of solution.</param>
		/// <param name="Repository">Git repository the folder resides in, or null if none.</param>
		private void ProcessSolutionFolder(Folder Folder, string Solution, GitRepository Repository)
		{
			if (Folder.IsProject)   // Solution file and project file reside in the same folder.
			{
				this.ProcessProjectFolder(Folder, Solution, Folder.Name, false, Repository);
				return;
			}

			Repository = this.AddFiles(Folder, Solution, null, Repository);

			foreach (Folder SubFolder in Folder.SubFolders)
			{
				if (SubFolder.ExplicitType.HasValue)
					this.Process(SubFolder, SubFolder.ExplicitType.Value, Solution, Repository);
				else if (SubFolder.ContainsProjects && !SubFolder.IsProject)
					this.ProcessSolutionFolder(SubFolder, Solution, Repository);
				else
					this.ProcessProjectFolder(SubFolder, Solution, SubFolder.Name, false, Repository);
			}
		}

		/// <summary>
		/// Processes a project folder, or a folder in a project folder.
		/// </summary>
		/// <param name="Folder">Folder</param>
		/// <param name="Solution">Name of solution, or null if none.</param>
		/// <param name="Project">Name of project.</param>
		/// <param name="Explicit">If the project folder has been explicitly mentioned by the user. All sub-folders of such a folder
		/// belong to the project. Otherwise, sub-folders containing project files are considered to be separate projects.</param>
		/// <param name="Repository">Git repository the folder resides in, or null if none.</param>
		private void ProcessProjectFolder(Folder Folder, string Solution, string Project, bool Explicit, GitRepository Repository)
		{
			Repository = this.AddFiles(Folder, Solution, Project, Repository);

			foreach (Folder SubFolder in Folder.SubFolders)
			{
				if (SubFolder.ExplicitType.HasValue)
					this.Process(SubFolder, SubFolder.ExplicitType.Value, Solution, Repository);
				else if (SubFolder.IsProject && !Explicit)
					this.ProcessProjectFolder(SubFolder, Solution, SubFolder.Name, false, Repository);
				else
					this.ProcessProjectFolder(SubFolder, Solution, Project, Explicit, Repository);
			}
		}

		/// <summary>
		/// Adds the files in a folder.
		/// </summary>
		/// <param name="Folder">Folder</param>
		/// <param name="Solution">Name of solution, or null if none.</param>
		/// <param name="Project">Name of project, or null if none.</param>
		/// <param name="Repository">Git repository the folder resides in, or null if none.</param>
		/// <returns>Git repository the contents of the folder resides in, or null if none.</returns>
		private GitRepository AddFiles(Folder Folder, string Solution, string Project, GitRepository Repository)
		{
			if (Folder.IsRepository)
				Repository = this.GetRepository(Folder.FullName, Folder.FullName);

			foreach (FileInfo File in Folder.Files)
			{
				SourceFile SourceFile = new(File, Solution, Project);

				this.files.Add(SourceFile);
				Repository?.Add(SourceFile);
			}

			return Repository;
		}
	}
}
