using System;
using System.IO;
using System.Text;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Contains information about a file.
	/// </summary>
	public class SourceFile
	{
		private const int textDetectionBlockSize = 8000;
		private const int maxPercentControlCharacters = 5;

		/// <summary>
		/// Contains information about a file.
		/// </summary>
		/// <param name="File">File</param>
		/// <param name="Solution">Name of solution the file belongs to, or null if none.</param>
		/// <param name="Project">Name of project the file belongs to, or null if none.</param>
		public SourceFile(FileInfo File, string Solution, string Project)
		{
			this.FullName = File.FullName;
			this.Extension = File.Extension.ToLowerInvariant();
			this.Size = File.Length;
			this.Solution = Solution;
			this.Project = Project;
		}

		/// <summary>
		/// Full path of file.
		/// </summary>
		public string FullName { get; }

		/// <summary>
		/// File extension, including the initial period, in lower case. Is empty, if the file does not have an extension.
		/// </summary>
		public string Extension { get; }

		/// <summary>
		/// Size of file, in bytes.
		/// </summary>
		public long Size { get; }

		/// <summary>
		/// Number of rows, if the file is a text file, or null if it is a binary file (or if the file could not be read).
		/// </summary>
		public long? Rows { get; private set; } = null;

		/// <summary>
		/// Name of solution the file belongs to, or null if none.
		/// </summary>
		public string Solution { get; }

		/// <summary>
		/// Name of project the file belongs to, or null if none.
		/// </summary>
		public string Project { get; }

		/// <summary>
		/// Name of user having made the last change to the file, or null if not known.
		/// </summary>
		public string User { get; set; } = null;

		/// <summary>
		/// Reads the file, to determine if it is a text file, and if so, how many rows it contains.
		/// </summary>
		/// <exception cref="IOException">If the file could not be read.</exception>
		/// <exception cref="UnauthorizedAccessException">If access to the file was not granted.</exception>
		public void CountRows()
		{
			if (this.Size == 0)
			{
				this.Rows = 0;  // Named pipes also have no size. Opening them would block the utility.
				return;
			}

			using FileStream File = new(this.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			byte[] Block = new byte[textDetectionBlockSize];
			int NrBytes = File.ReadAtLeast(Block, textDetectionBlockSize, false);

			if (IsText(Block, NrBytes))
			{
				File.Position = 0;

				// All text encodings commonly used without byte order marks encode line breaks the same way.
				// ISO-8859-1 is used, as it accepts any sequence of bytes.

				using StreamReader Reader = new(File, Encoding.Latin1, true);
				this.Rows = CountRows(Reader);
			}
		}

		/// <summary>
		/// Checks if a file is a text file, by looking at the beginning of the file. Files starting with a Unicode byte order mark
		/// are considered text files. Other files are considered binary files if they contain null bytes (as is done in git), or
		/// more than just a few control characters.
		/// </summary>
		/// <param name="Block">Beginning of file.</param>
		/// <param name="NrBytes">Number of bytes in block.</param>
		/// <returns>If the file is a text file.</returns>
		private static bool IsText(byte[] Block, int NrBytes)
		{
			if (NrBytes >= 2 && ((Block[0] == 0xff && Block[1] == 0xfe) || (Block[0] == 0xfe && Block[1] == 0xff)))
				return true;    // UTF-16, or UTF-32 (little-endian)

			if (NrBytes >= 3 && Block[0] == 0xef && Block[1] == 0xbb && Block[2] == 0xbf)
				return true;    // UTF-8

			if (NrBytes >= 4 && Block[0] == 0 && Block[1] == 0 && Block[2] == 0xfe && Block[3] == 0xff)
				return true;    // UTF-32 (big-endian)

			int NrControlCharacters = 0;
			int i;
			byte b;

			for (i = 0; i < NrBytes; i++)
			{
				b = Block[i];
				if (b >= 32)
					continue;

				switch (b)
				{
					case 0:
						return false;

					case (byte)'\b':
					case (byte)'\t':
					case (byte)'\n':
					case (byte)'\v':
					case (byte)'\f':
					case (byte)'\r':
					case 26:    // End of file, in old text files
					case 27:    // Escape
						break;

					default:
						NrControlCharacters++;
						break;
				}
			}

			return NrControlCharacters * 100L <= (long)NrBytes * maxPercentControlCharacters;
		}

		/// <summary>
		/// Counts the number of rows in a text. Rows can end with CRLF, LF or CR. The last row does not need to end with a line break.
		/// </summary>
		/// <param name="Text">Text</param>
		/// <returns>Number of rows.</returns>
		private static long CountRows(TextReader Text)
		{
			char[] Buffer = new char[4096];
			char LastCharacter = '\n';
			long NrRows = 0;
			int i, c;

			while ((c = Text.Read(Buffer, 0, Buffer.Length)) > 0)
			{
				for (i = 0; i < c; i++)
				{
					switch (Buffer[i])
					{
						case '\r':
							NrRows++;
							break;

						case '\n':
							if (LastCharacter != '\r')
								NrRows++;
							break;
					}

					LastCharacter = Buffer[i];
				}
			}

			if (LastCharacter != '\r' && LastCharacter != '\n')
				NrRows++;

			return NrRows;
		}
	}
}
