using System.Collections.Generic;
using System.IO;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Contains information about a folder, and its contents.
	/// </summary>
	public class Folder
	{
		private static readonly string[] solutionFileExtensions =
		[
			".sln",
			".slnx"
		];

		private static readonly string[] projectFileExtensions =
		[
			".androidproj",
			".ccproj",
			".csproj",
			".esproj",
			".fsproj",
			".ilproj",
			".jsproj",
			".njsproj",
			".nuproj",
			".pyproj",
			".sfproj",
			".shproj",
			".sqlproj",
			".vbproj",
			".vcproj",
			".vcxproj",
			".vdproj",
			".wapproj",
			".wixproj"
		];

		private readonly List<FileInfo> files = [];
		private readonly List<Folder> subFolders = [];

		/// <summary>
		/// Contains information about a folder, and its contents.
		/// </summary>
		/// <param name="Folder">Folder</param>
		/// <param name="ExplicitType">Type of folder, if explicitly mentioned by the user, or null if not.</param>
		public Folder(DirectoryInfo Folder, FolderType? ExplicitType)
		{
			this.FullName = Folder.FullName;
			this.Name = Folder.Name;
			this.ExplicitType = ExplicitType;
			this.IsSolution = ExplicitType == FolderType.Solution;
			this.IsProject = ExplicitType == FolderType.Project;
		}

		/// <summary>
		/// Full path of folder.
		/// </summary>
		public string FullName { get; }

		/// <summary>
		/// Local name of folder.
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// Type of folder, if explicitly mentioned by the user, or null if not.
		/// </summary>
		public FolderType? ExplicitType { get; }

		/// <summary>
		/// If the folder is the root folder of a git repository.
		/// </summary>
		public bool IsRepository { get; private set; }

		/// <summary>
		/// If the folder is known to be a solution folder: It contains a solution file, is the root folder of a git repository,
		/// or has been explicitly mentioned as a solution folder.
		/// </summary>
		public bool IsSolution { get; private set; }

		/// <summary>
		/// If the folder is known to be a project folder: It contains a project file, or has been explicitly mentioned as a
		/// project folder.
		/// </summary>
		public bool IsProject { get; private set; }

		/// <summary>
		/// If any sub-folder, at any level, is known to be a solution folder.
		/// </summary>
		public bool ContainsSolutions { get; private set; }

		/// <summary>
		/// If any sub-folder, at any level, is known to be a project folder.
		/// </summary>
		public bool ContainsProjects { get; private set; }

		/// <summary>
		/// Files in folder.
		/// </summary>
		public IEnumerable<FileInfo> Files => this.files;

		/// <summary>
		/// Sub-folders
		/// </summary>
		public IEnumerable<Folder> SubFolders => this.subFolders;

		/// <summary>
		/// Adds a file to the folder.
		/// </summary>
		/// <param name="File">File</param>
		public void Add(FileInfo File)
		{
			string Extension = File.Extension.ToLowerInvariant();

			this.files.Add(File);

			if (System.Array.IndexOf(solutionFileExtensions, Extension) >= 0)
				this.IsSolution = true;
			else if (System.Array.IndexOf(projectFileExtensions, Extension) >= 0)
				this.IsProject = true;
		}

		/// <summary>
		/// Adds a sub-folder, whose contents has been loaded, to the folder.
		/// </summary>
		/// <param name="SubFolder">Sub-folder</param>
		public void Add(Folder SubFolder)
		{
			this.subFolders.Add(SubFolder);

			this.ContainsSolutions |= SubFolder.IsSolution || SubFolder.ContainsSolutions;
			this.ContainsProjects |= SubFolder.IsProject || SubFolder.ContainsProjects;
		}

		/// <summary>
		/// Registers the folder as the root folder of a git repository.
		/// </summary>
		public void SetRepository()
		{
			this.IsRepository = true;
			this.IsSolution = true;
		}
	}
}
