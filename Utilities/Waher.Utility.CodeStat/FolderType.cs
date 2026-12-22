namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Type of folder
	/// </summary>
	public enum FolderType
	{
		/// <summary>
		/// Working folder, containing solution folders.
		/// </summary>
		Working,

		/// <summary>
		/// Solution folder, containing project folders.
		/// </summary>
		Solution,

		/// <summary>
		/// Project folder.
		/// </summary>
		Project,

		/// <summary>
		/// Folder that is excluded, together with its sub-folders.
		/// </summary>
		Excluded
	}
}
