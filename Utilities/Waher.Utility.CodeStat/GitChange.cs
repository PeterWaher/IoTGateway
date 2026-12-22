namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Contains information about a file that was changed in a git commit.
	/// </summary>
	public class GitChange
	{
		/// <summary>
		/// Contains information about a file that was changed in a git commit.
		/// </summary>
		/// <param name="Path">Path of file, relative to the root folder of the repository.</param>
		/// <param name="PreviousPath">Previous path of file, if the file was moved without its contents being changed, or null
		/// otherwise.</param>
		/// <param name="RowsAdded">Number of rows added. Is zero for binary files.</param>
		/// <param name="RowsRemoved">Number of rows removed. Is zero for binary files.</param>
		public GitChange(string Path, string PreviousPath, long RowsAdded, long RowsRemoved)
		{
			this.Path = Path;
			this.PreviousPath = PreviousPath;
			this.RowsAdded = RowsAdded;
			this.RowsRemoved = RowsRemoved;
		}

		/// <summary>
		/// Path of file, relative to the root folder of the repository.
		/// </summary>
		public string Path { get; }

		/// <summary>
		/// Previous path of file, if the file was moved without its contents being changed, or null otherwise.
		/// </summary>
		public string PreviousPath { get; }

		/// <summary>
		/// Number of rows added. Is zero for binary files.
		/// </summary>
		public long RowsAdded { get; }

		/// <summary>
		/// Number of rows removed. Is zero for binary files.
		/// </summary>
		public long RowsRemoved { get; }
	}
}
