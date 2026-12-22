using System.Collections.Generic;
using System.Globalization;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Contains information about a git commit.
	/// </summary>
	public class GitCommit
	{
		/// <summary>
		/// Arguments to use with git diff-tree, to get output that can be parsed using <see cref="Parse(string)"/>.
		/// </summary>
		public static readonly string[] DiffTreeArguments =
		[
			"--stdin",                       // Commits are provided on standard input.
			"--root",                        // Include files in the first commit.
			"-r",                            // Include sub-folders.
			"-z",                            // Use null characters as delimiters, and do not encode file names.
			"--numstat",                     // Number of rows added and removed, per file.
			"--find-renames=100%",           // Recognize files that have been moved without being changed.
			"--no-ext-diff",                 // Do not execute programs configured by the user or the repository.
			"--no-textconv",
			"--ignore-submodules",
			"--encoding=UTF-8",
			"--format=format:%x01%aN"        // Start of commit, followed by the name of the author.
		];

		private const char startOfCommit = '\x01';

		private readonly List<GitChange> changes = [];

		/// <summary>
		/// Contains information about a git commit.
		/// </summary>
		/// <param name="UserName">Name of user having made the changes. Can be empty, if not registered in the commit.</param>
		public GitCommit(string UserName)
		{
			this.UserName = string.IsNullOrEmpty(UserName) ? "(unknown)" : UserName;
		}

		/// <summary>
		/// Name of user having made the changes.
		/// </summary>
		public string UserName { get; }

		/// <summary>
		/// Files changed.
		/// </summary>
		public IEnumerable<GitChange> Changes => this.changes;

		/// <summary>
		/// Parses the output of git diff-tree, when executed using <see cref="DiffTreeArguments"/>. For each commit, the output
		/// contains the name of the author, followed by the changed files:
		///
		/// * Files are normally reported as ROWS_ADDED TAB ROWS_REMOVED TAB PATH NUL
		/// * Files that have been moved are reported as ROWS_ADDED TAB ROWS_REMOVED TAB NUL PREVIOUS_PATH NUL PATH NUL
		///
		/// Hyphens are used instead of the number of rows, for binary files.
		/// </summary>
		/// <param name="Output">Output from git.</param>
		/// <returns>Commits, in the order they are reported by git.</returns>
		public static List<GitCommit> Parse(string Output)
		{
			List<GitCommit> Result = [];
			int Position = 0;

			while ((Position = Output.IndexOf(startOfCommit, Position)) >= 0)
			{
				Position++;

				GitCommit Commit = new(ReadUntil(Output, ref Position, '\n').Trim());

				while (Position < Output.Length && Output[Position] != '\0')
				{
					long RowsAdded = ParseRows(ReadUntil(Output, ref Position, '\t'));
					long RowsRemoved = ParseRows(ReadUntil(Output, ref Position, '\t'));
					string PreviousPath = null;
					string Path = ReadUntil(Output, ref Position, '\0');

					if (string.IsNullOrEmpty(Path))
					{
						PreviousPath = ReadUntil(Output, ref Position, '\0');
						Path = ReadUntil(Output, ref Position, '\0');
					}

					Commit.changes.Add(new GitChange(Path, PreviousPath, RowsAdded, RowsRemoved));
				}

				Result.Add(Commit);
			}

			return Result;
		}

		/// <summary>
		/// Reads text until a delimiter is found, or the end of the text is reached.
		/// </summary>
		/// <param name="s">Text to read.</param>
		/// <param name="Position">Position to start reading from. Will be updated to the position after the delimiter.</param>
		/// <param name="Delimiter">Delimiter</param>
		/// <returns>Text before the delimiter.</returns>
		private static string ReadUntil(string s, ref int Position, char Delimiter)
		{
			int Start = Position;
			int End = s.IndexOf(Delimiter, Start);

			if (End < 0)
				End = s.Length;

			Position = System.Math.Min(End + 1, s.Length);

			return s[Start..End];
		}

		/// <summary>
		/// Parses a number of rows, as reported by git.
		/// </summary>
		/// <param name="s">Number of rows, or a hyphen for binary files.</param>
		/// <returns>Number of rows, or 0 for binary files.</returns>
		private static long ParseRows(string s)
		{
			return long.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out long NrRows) ? NrRows : 0;
		}
	}
}
