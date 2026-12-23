using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;

namespace Waher.Runtime.IO
{
	/// <summary>
	/// Contains static methods
	/// </summary>
	public static class Files
	{
		private static readonly char[] invalidFileNameChars = Path.GetInvalidFileNameChars();

		/// <summary>
		/// Reads a binary file asynchronously.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <returns>Binary content.</returns>
		public static async Task<byte[]> ReadAllBytesAsync(string FileName)
		{
			using (FileStream fs = File.OpenRead(FileName))
			{
				return await fs.ReadAllAsync();
			}
		}

		/// <summary>
		/// Creates a binary file asynchronously.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="Data">Binary data</param>
		public static Task WriteAllBytesAsync(string FileName, byte[] Data)
		{
			return WriteAllBytesAsync(FileName, Data, 0, Data.Length);
		}

		/// <summary>
		/// Creates a binary file asynchronously.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="Data">Binary data</param>
		/// <param name="Offset">Offset into <paramref name="Data"/> to start.</param>
		/// <param name="Length">Number of bytes to write.</param>
		public static async Task WriteAllBytesAsync(string FileName, byte[] Data, int Offset, int Length)
		{
			using (FileStream fs = File.Create(FileName))
			{
				await fs.WriteAsync(Data, Offset, Length);
			}
		}

		/// <summary>
		/// Appends a binary file asynchronously.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="Data">Binary data</param>
		public static Task AppendAllBytesAsync(string FileName, byte[] Data)
		{
			return AppendAllBytesAsync(FileName, Data, 0, Data.Length);
		}

		/// <summary>
		/// Appends a binary file asynchronously.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="Data">Binary data</param>
		/// <param name="Offset">Offset into <paramref name="Data"/> to start.</param>
		/// <param name="Length">Number of bytes to write.</param>
		public static async Task AppendAllBytesAsync(string FileName, byte[] Data, int Offset, int Length)
		{
			using (FileStream fs = File.OpenWrite(FileName))
			{
				fs.Position = fs.Length;
				await fs.WriteAsync(Data, Offset, Length);
			}
		}

		/// <summary>
		/// Reads a text file asynchronously.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <returns>Decoded text.</returns>
		public static async Task<string> ReadAllTextAsync(string FileName)
		{
			byte[] Bin = await ReadAllBytesAsync(FileName);
			return Strings.GetString(Bin, Encoding.UTF8);
		}

		/// <summary>
		/// Creates a text file asynchronously.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="Text">Text</param>
		public static Task WriteAllTextAsync(string FileName, string Text)
		{
			return WriteAllTextAsync(FileName, Text, Encoding.UTF8);
		}

		/// <summary>
		/// Creates a text file asynchronously.
		/// </summary>
		/// <param name="FileName">Filename.</param>
		/// <param name="Text">Text</param>
		/// <param name="Encoding">Encoding to use</param>
		public static async Task WriteAllTextAsync(string FileName, string Text, Encoding Encoding)
		{
			using (FileStream fs = File.Create(FileName))
			{
				byte[] Preamble = Encoding.GetPreamble();
				byte[] Data = Encoding.GetBytes(Text);
				int i, c = Preamble.Length;

				if (c > 0)
				{
					if (c > Data.Length)
						i = 0;
					else
					{
						for (i = 0; i < c; i++)
						{
							if (Preamble[i] != Data[i])
								break;
						}
					}

					if (i < c)
						await fs.WriteAsync(Preamble, 0, c);
				}

				await fs.WriteAsync(Data, 0, Data.Length);
			}
		}

		/// <summary>
		/// Tries to get the path of a file or folder, located directly in another folder.
		/// Can be used with names from external sources, as names that refer to anything
		/// else than a file or folder with that name, in that folder, are not accepted.
		/// </summary>
		/// <param name="Folder">Folder containing the file or folder.</param>
		/// <param name="Name">Name of the file or folder. It does not have to exist.</param>
		/// <param name="FullPath">Full path, if the name was accepted.</param>
		/// <returns>If the name was accepted.</returns>
		public static bool TryGetPath(string Folder, string Name, out string FullPath)
		{
			return TryGetPath(Folder, new string[] { Name }, out FullPath);
		}

		/// <summary>
		/// Tries to get the path of a file or folder, located in a subfolder of another
		/// folder. Can be used with names from external sources, as names that refer to
		/// anything else than a file or folder with that name, in that subfolder, are not
		/// accepted.
		/// </summary>
		/// <param name="Folder">Folder containing the subfolders.</param>
		/// <param name="Names">Names of the subfolders, followed by the name of the file or
		/// folder. They do not have to exist.</param>
		/// <param name="FullPath">Full path, if the names were accepted.</param>
		/// <returns>If the names were accepted.</returns>
		public static bool TryGetPath(string Folder, string[] Names, out string FullPath)
		{
			string Result = Path.GetFullPath(Folder);

			FullPath = null;

			foreach (string Name in Names)
			{
				if (string.IsNullOrEmpty(Name) || Name.IndexOfAny(invalidFileNameChars) >= 0)
					return false;

				Result = Path.Combine(Result, Name);

				// The full path is different, if the file system gives the name another meaning:
				// This is the case for . and .., and in Windows also for names ending with periods
				// or spaces, short (8.3) names of existing files and folders, and names of devices.

				if (!string.Equals(Path.GetFullPath(Result), Result, StringComparison.OrdinalIgnoreCase))
					return false;
			}

			FullPath = Result;
			return true;
		}

		/// <summary>
		/// Checks if a name from an external source is safe to use in the names of files and
		/// folders. Safe names do not contain sequences of characters that can give a name
		/// another meaning, such as references to parent folders, short (8.3) names, encoded
		/// characters, or names of devices. The result is the same in all operating systems.
		/// Use it to check new names, for instance when accounts are created.
		/// Use <see cref="TryGetPath(string, string, out string)"/> to get paths of files.
		/// </summary>
		/// <param name="Name">Name to check.</param>
		/// <returns>If the name is safe to use.</returns>
		public static bool IsSafeName(string Name)
		{
			int i, c;
			char ch;

			if (string.IsNullOrEmpty(Name))
				return false;

			c = Name.Length;

			for (i = 0; i < c; i++)
			{
				ch = Name[i];

				switch (ch)
				{
					case '"':
					case '*':
					case '/':
					case ':':
					case '<':
					case '>':
					case '?':
					case '\\':
					case '|':
					case '%':   // Used to encode characters.
						return false;

					case '.':   // Two periods refer to a parent folder.
						if (i + 1 < c && Name[i + 1] == '.')
							return false;
						break;

					case '~':   // Short (8.3) names contain a tilde followed by a number.
						if (i + 1 < c && char.IsDigit(Name[i + 1]))
							return false;
						break;

					default:
						if (char.IsControl(ch))
							return false;
						break;
				}
			}

			// Windows ignores periods and spaces at the end of names.

			ch = Name[c - 1];
			if (ch == '.' || char.IsWhiteSpace(ch))
				return false;

			return !IsDeviceName(Name);
		}

		/// <summary>
		/// Checks if a name is the name of a device in Windows, with or without a file extension.
		/// </summary>
		/// <param name="Name">Name to check.</param>
		/// <returns>If the name is the name of a device.</returns>
		private static bool IsDeviceName(string Name)
		{
			int i = Name.IndexOf('.');
			if (i >= 0)
				Name = Name.Substring(0, i);

			Name = Name.TrimEnd().ToUpperInvariant();

			switch (Name)
			{
				case "AUX":
				case "CON":
				case "CONIN$":
				case "CONOUT$":
				case "NUL":
				case "PRN":
					return true;

				default:
					return Name.Length == 4 &&
						(Name.StartsWith("COM", StringComparison.Ordinal) ||
						Name.StartsWith("LPT", StringComparison.Ordinal)) &&
						"0123456789\u00B9\u00B2\u00B3".IndexOf(Name[3]) >= 0;
			}
		}

		/// <summary>
		/// Deletes old files.
		/// </summary>
		/// <param name="FolderName">Folder to search for old files. Search is not recursive.</param>
		/// <param name="MaxAge">Maximum age.</param>
		public static void DeleteOldFiles(string FolderName, TimeSpan MaxAge)
		{
			DeleteOldFiles(FolderName, MaxAge, SearchOption.TopDirectoryOnly, false);
		}

		/// <summary>
		/// Deletes old files.
		/// </summary>
		/// <param name="FolderName">Folder to search for old files.</param>
		/// <param name="MaxAge">Maximum age.</param>
		/// <param name="SearchOption">Search options.</param>
		/// <param name="DeleteEmptySubFolders">If empty sub-folders should be deleted.</param>
		public static void DeleteOldFiles(string FolderName, TimeSpan MaxAge, SearchOption SearchOption, bool DeleteEmptySubFolders)
		{
			if (string.IsNullOrEmpty(FolderName))
				FolderName = ".";

			FolderName = Path.GetFullPath(FolderName);
			if (FolderName[FolderName.Length - 1] != Path.DirectorySeparatorChar)
				FolderName += Path.DirectorySeparatorChar;

			string[] Files = Directory.GetFiles(FolderName, "*.*", SearchOption);
			Dictionary<string, bool> Folders = new Dictionary<string, bool>();
			double MaxDays = MaxAge.TotalDays;

			foreach (string FileName in Files)
			{
				if ((DateTime.UtcNow - File.GetLastWriteTimeUtc(FileName)).TotalDays >= MaxDays)
				{
					try
					{
						File.Delete(FileName);
						Folders[Path.GetDirectoryName(FileName)] = true;
					}
					catch (IOException ex)
					{
						Log.Error("Unable to delete file: " + ex.Message, FileName);
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}
			}

			if (DeleteEmptySubFolders && SearchOption != SearchOption.TopDirectoryOnly)
			{
				foreach (string Folder in Folders.Keys)
				{
					if (Folder.Length <= FolderName.Length)
						continue;

					try
					{
						IEnumerable<string> Entries = Directory.EnumerateFileSystemEntries(Folder);
						
						using (IEnumerator<string> Enumerator = Entries.GetEnumerator())
						{
							if (Enumerator.MoveNext())
								continue;

							try
							{
								Directory.Delete(Folder);
							}
							catch (IOException ex)
							{
								Log.Error("Unable to delete folder: " + ex.Message, Folder);
							}
						}
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}
			}
		}
	}
}
