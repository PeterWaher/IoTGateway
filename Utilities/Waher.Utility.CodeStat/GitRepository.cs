using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Reviews a git repository, to find out who has made changes to its files.
	/// </summary>
	public class GitRepository
	{
		private const int commitsPerProcess = 250;

		private readonly Dictionary<string, List<SourceFile>> files = new(FolderScanner.PathComparer);
		private readonly List<string> included = [];
		private readonly List<string> excluded = [];

		/// <summary>
		/// Reviews a git repository, to find out who has made changes to its files.
		/// </summary>
		/// <param name="RootFolder">Root folder of git repository.</param>
		public GitRepository(string RootFolder)
		{
			this.RootFolder = RootFolder;
		}

		/// <summary>
		/// Root folder of git repository.
		/// </summary>
		public string RootFolder { get; }

		/// <summary>
		/// Includes changes made to files in a folder.
		/// </summary>
		/// <param name="Folder">Full path of folder. Must reside in the repository.</param>
		public void Include(string Folder)
		{
			this.included.Add(this.GetRelativePath(Folder));
		}

		/// <summary>
		/// Excludes changes made to a file, or to files in a folder.
		/// </summary>
		/// <param name="FullName">Full path of file or folder. Must reside in the repository.</param>
		public void Exclude(string FullName)
		{
			this.excluded.Add(this.GetRelativePath(FullName));
		}

		/// <summary>
		/// Adds a file whose last change is to be found.
		/// </summary>
		/// <param name="File">File</param>
		public void Add(SourceFile File)
		{
			this.Add(this.GetRelativePath(File.FullName), File);
		}

		/// <summary>
		/// Adds a file whose last change is to be found.
		/// </summary>
		/// <param name="Path">Path to look for in the history, relative to the root folder of the repository.</param>
		/// <param name="File">File</param>
		private void Add(string Path, SourceFile File)
		{
			if (!this.files.TryGetValue(Path, out List<SourceFile> Files))
			{
				Files = [];
				this.files[Path] = Files;
			}

			Files.Add(File);
		}

		/// <summary>
		/// Gets a path in the form used by git: Relative to the root folder of the repository, using slashes as delimiters.
		/// </summary>
		/// <param name="FullName">Full path of file or folder.</param>
		/// <returns>Relative path. Is empty, for the root folder of the repository.</returns>
		private string GetRelativePath(string FullName)
		{
			return FullName[this.RootFolder.Length..].Replace(Path.DirectorySeparatorChar, '/').TrimStart('/');
		}

		/// <summary>
		/// Checks if changes made to a file are to be included in the statistics.
		/// </summary>
		/// <param name="Path">Path of file, relative to the root folder of the repository.</param>
		/// <returns>If changes are to be included.</returns>
		private bool IsIncluded(string Path)
		{
			foreach (string Folder in this.excluded)
			{
				if (IsInFolder(Path, Folder))
					return false;
			}

			foreach (string Folder in this.included)
			{
				if (IsInFolder(Path, Folder) && !IsExcludedAutomatically(Path, Folder.Length))
					return true;
			}

			return false;
		}

		/// <summary>
		/// Checks if a file resides in a folder, or any of its sub-folders.
		/// </summary>
		/// <param name="Path">Path of file, relative to the root folder of the repository.</param>
		/// <param name="Folder">Path of folder (or file), relative to the root folder of the repository.</param>
		/// <returns>If the file resides in the folder, or if both paths refer to the same file.</returns>
		private static bool IsInFolder(string Path, string Folder)
		{
			if (string.IsNullOrEmpty(Folder))
				return true;

			return Path.StartsWith(Folder, FolderScanner.PathComparison) &&
				(Path.Length == Folder.Length || Path[Folder.Length] == '/');
		}

		/// <summary>
		/// Checks if a file resides in a sub-folder that is excluded automatically.
		/// </summary>
		/// <param name="Path">Path of file, relative to the root folder of the repository.</param>
		/// <param name="Start">Where in the path the sub-folders start. They follow the folder included in the statistics.</param>
		/// <returns>If the file is excluded.</returns>
		private static bool IsExcludedAutomatically(string Path, int Start)
		{
			int i;

			while ((i = Path.IndexOf('/', Start)) >= 0)
			{
				if (FolderScanner.IsExcludedAutomatically(Path[Start..i]))
					return true;

				Start = i + 1;
			}

			return false;
		}

		/// <summary>
		/// Reviews the history of the repository. Commits are added to the statistics, and the user having made the last change is
		/// registered on each file.
		/// </summary>
		/// <param name="Git">Executes git commands.</param>
		/// <param name="Statistics">Statistics to add commits to.</param>
		/// <exception cref="Exception">If the history could not be read.</exception>
		public async Task Review(GitClient Git, CodeStatistics Statistics)
		{
			string[] Commits = await this.GetCommits(Git);
			List<Task<List<GitCommit>>> Tasks = [];
			int i, c = Commits.Length;

			// Comparing versions of files takes time. Since commits are independent of each other, this is done in parallel.

			using SemaphoreSlim Processes = new(Math.Max(1, Environment.ProcessorCount / 2));

			for (i = 0; i < c; i += commitsPerProcess)
				Tasks.Add(this.GetChanges(Git, Commits[i..Math.Min(i + commitsPerProcess, c)], Processes));

			await Task.WhenAll(Tasks);

			foreach (Task<List<GitCommit>> Task in Tasks)
			{
				foreach (GitCommit Commit in Task.Result)
					this.Process(Commit, Statistics);
			}
		}

		/// <summary>
		/// Gets the commits to review.
		/// </summary>
		/// <param name="Git">Executes git commands.</param>
		/// <returns>Commit identifiers. The latest commit is returned first.</returns>
		private async Task<string[]> GetCommits(GitClient Git)
		{
			string Head = await Git.Execute(this.RootFolder, null, "rev-parse", "--verify", "--quiet", "HEAD");
			if (string.IsNullOrEmpty(Head))
				return [];  // Repository does not contain any commits yet.

			string Shallow = await Git.Execute(this.RootFolder, null, "rev-parse", "--is-shallow-repository");
			if (Shallow.Trim() == "true")
				Program.Warning("Only part of the history is available in git repository " + this.RootFolder);

			// Merges are ignored, as they repeat changes already available in other commits.

			string Commits = await Git.Execute(this.RootFolder, null,
				this.AppendFolders("rev-list", "--no-merges", "--full-history", "HEAD"));

			return Commits.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		}

		/// <summary>
		/// Gets the changes made in a set of commits.
		/// </summary>
		/// <param name="Git">Executes git commands.</param>
		/// <param name="Commits">Commit identifiers.</param>
		/// <param name="Processes">Limits the number of simultaneous processes.</param>
		/// <returns>Information about the commits.</returns>
		private async Task<List<GitCommit>> GetChanges(GitClient Git, string[] Commits, SemaphoreSlim Processes)
		{
			await Processes.WaitAsync();
			try
			{
				string Output = await Git.Execute(this.RootFolder, string.Join('\n', Commits) + '\n',
					this.AppendFolders(["diff-tree", .. GitCommit.DiffTreeArguments]));

				return GitCommit.Parse(Output);
			}
			finally
			{
				Processes.Release();
			}
		}

		/// <summary>
		/// Appends the folders to include to the arguments of a git command, unless the entire repository is included.
		/// </summary>
		/// <param name="Arguments">Arguments</param>
		/// <returns>Arguments, including folders.</returns>
		private string[] AppendFolders(params string[] Arguments)
		{
			if (this.included.Contains(string.Empty))
				return Arguments;
			else
				return [.. Arguments, "--", .. this.included];
		}

		/// <summary>
		/// Processes a commit. Commits must be processed in order, the latest first.
		/// </summary>
		/// <param name="Commit">Commit</param>
		/// <param name="Statistics">Statistics to add the commit to.</param>
		private void Process(GitCommit Commit, CodeStatistics Statistics)
		{
			long FilesChanged = 0;
			long RowsAdded = 0;
			long RowsRemoved = 0;

			foreach (GitChange Change in Commit.Changes)
			{
				if (!this.IsIncluded(Change.Path))
					continue;

				FilesChanged++;
				RowsAdded += Change.RowsAdded;
				RowsRemoved += Change.RowsRemoved;

				if (this.files.Remove(Change.Path, out List<SourceFile> Files))
				{
					foreach (SourceFile File in Files)
					{
						if (string.IsNullOrEmpty(Change.PreviousPath))
							File.User = Commit.UserName;
						else
							this.Add(Change.PreviousPath, File);    // Moved, but not changed. Find who changed it before it was moved.
					}
				}
			}

			if (FilesChanged > 0)
				Statistics.AddCommit(Commit.UserName, FilesChanged, RowsAdded, RowsRemoved);
		}
	}
}
