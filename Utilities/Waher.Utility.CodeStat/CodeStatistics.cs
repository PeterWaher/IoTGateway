using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Waher.Content.Xml;
using Waher.Content.Xsl;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Contains source code statistics.
	/// </summary>
	public class CodeStatistics
	{
		/// <summary>
		/// http://waher.se/Schema/CodeStat.xsd
		/// </summary>
		public const string Namespace = "http://waher.se/Schema/CodeStat.xsd";

		/// <summary>
		/// CodeStat
		/// </summary>
		public const string LocalName = "CodeStat";

		private static readonly string schemaResource = typeof(CodeStatistics).Namespace + ".Schema.CodeStat.xsd";

		private readonly List<KeyValuePair<FolderType, string>> folders = [];

		/// <summary>
		/// Contains source code statistics.
		/// </summary>
		public CodeStatistics()
		{
		}

		/// <summary>
		/// When the statistics were computed.
		/// </summary>
		public DateTime Timestamp { get; private set; } = DateTime.UtcNow;

		/// <summary>
		/// When the statistics of the previous run were computed, if the statistics have been compared with a previous run.
		/// </summary>
		public DateTime? PreviousTimestamp { get; private set; } = null;

		/// <summary>
		/// Folders that were included in, or excluded from, the statistics.
		/// </summary>
		public KeyValuePair<FolderType, string>[] Folders => [.. this.folders];

		/// <summary>
		/// Statistics for all files.
		/// </summary>
		public FileStatistics Total { get; } = new FileStatistics();

		/// <summary>
		/// Statistics per file type (extension).
		/// </summary>
		public StatisticsPerKey<FileStatistics> FileTypes { get; } = new("FileTypes", "FileType", "extension");

		/// <summary>
		/// Statistics per project (local name of project folder).
		/// </summary>
		public StatisticsPerKey<FileStatistics> Projects { get; } = new("Projects", "Project", "name");

		/// <summary>
		/// Statistics per solution (local name of solution folder).
		/// </summary>
		public StatisticsPerKey<FileStatistics> Solutions { get; } = new("Solutions", "Solution", "name");

		/// <summary>
		/// Statistics per user name. Is empty, if information about changes is not available.
		/// </summary>
		public StatisticsPerKey<UserStatistics> Users { get; } = new("Users", "User", "name");

		/// <summary>
		/// Adds a reference to a folder that is included in, or excluded from, the statistics.
		/// </summary>
		/// <param name="Type">Type of folder.</param>
		/// <param name="Folder">Full path of folder.</param>
		public void AddFolder(FolderType Type, string Folder)
		{
			this.folders.Add(new KeyValuePair<FolderType, string>(Type, Folder));
		}

		/// <summary>
		/// Adds a file to the statistics.
		/// </summary>
		/// <param name="File">File</param>
		public void Add(SourceFile File)
		{
			this.Total.Add(File);
			this.FileTypes[ToKey(File.Extension)].Add(File);

			if (!string.IsNullOrEmpty(File.Project))
				this.Projects[ToKey(File.Project)].Add(File);

			if (!string.IsNullOrEmpty(File.Solution))
				this.Solutions[ToKey(File.Solution)].Add(File);

			if (!string.IsNullOrEmpty(File.User))
				this.Users[ToKey(File.User)].Add(File);
		}

		/// <summary>
		/// Adds a commit to the statistics.
		/// </summary>
		/// <param name="UserName">Name of user having made the commit.</param>
		/// <param name="FilesChanged">Number of files changed.</param>
		/// <param name="RowsAdded">Number of rows added.</param>
		/// <param name="RowsRemoved">Number of rows removed.</param>
		public void AddCommit(string UserName, long FilesChanged, long RowsAdded, long RowsRemoved)
		{
			this.Users[ToKey(UserName)].AddCommit(FilesChanged, RowsAdded, RowsRemoved);
		}

		/// <summary>
		/// Makes sure a name can be used as a key in the statistics. File systems and git accept names containing control
		/// characters, and characters that cannot be represented in XML. Such characters are replaced.
		/// </summary>
		/// <param name="Name">Name</param>
		/// <returns>Key</returns>
		private static string ToKey(string Name)
		{
			StringBuilder sb = null;
			int i, c = Name.Length;

			for (i = 0; i < c; i++)
			{
				if (XmlConvert.IsXmlChar(Name[i]) && !char.IsControl(Name[i]))
					sb?.Append(Name[i]);
				else if (i + 1 < c && XmlConvert.IsXmlSurrogatePair(Name[i + 1], Name[i]))
				{
					sb?.Append(Name, i, 2);
					i++;
				}
				else
				{
					sb ??= new StringBuilder(Name, 0, i, c);
					sb.Append('?');
				}
			}

			return sb?.ToString() ?? Name;
		}

		/// <summary>
		/// Compares the statistics with the statistics from a previous run.
		/// </summary>
		/// <param name="Previous">Statistics from previous run.</param>
		public void Compare(CodeStatistics Previous)
		{
			this.PreviousTimestamp = Previous.Timestamp;

			this.Total.Compare(Previous.Total);
			this.FileTypes.Compare(Previous.FileTypes);
			this.Projects.Compare(Previous.Projects);
			this.Solutions.Compare(Previous.Solutions);

			if (this.Users.Count > 0 && Previous.Users.Count > 0)   // Otherwise git was not available in one of the runs.
				this.Users.Compare(Previous.Users);
		}

		/// <summary>
		/// Loads statistics from an XML file.
		/// </summary>
		/// <param name="FileName">File name</param>
		/// <returns>Statistics</returns>
		/// <exception cref="XmlException">If the file does not contain valid XML.</exception>
		/// <exception cref="XmlSchemaException">If the XML file does not contain source code statistics.</exception>
		public static CodeStatistics Load(string FileName)
		{
			XmlDocument Doc = XML.LoadFromFile(FileName);
			XmlSchema Schema = XSL.LoadSchema(schemaResource, typeof(CodeStatistics).Assembly);

			XSL.Validate(FileName, Doc, LocalName, Namespace, Schema);

			CodeStatistics Result = new()
			{
				Timestamp = XML.Attribute(Doc.DocumentElement, "timestamp", DateTime.MinValue)
			};

			foreach (XmlNode N in Doc.DocumentElement.ChildNodes)
			{
				if (N is not XmlElement E)
					continue;

				switch (E.LocalName)
				{
					case nameof(Total):
						Result.Total.Import(E);
						break;

					case nameof(FileTypes):
						Result.FileTypes.Import(E);
						break;

					case nameof(Projects):
						Result.Projects.Import(E);
						break;

					case nameof(Solutions):
						Result.Solutions.Import(E);
						break;

					case nameof(Users):
						Result.Users.Import(E);
						break;
				}
			}

			return Result;
		}

		/// <summary>
		/// Saves the statistics to an XML file.
		/// </summary>
		/// <param name="FileName">File name</param>
		public void Save(string FileName)
		{
			using FileStream File = System.IO.File.Create(FileName);
			using XmlWriter Output = XmlWriter.Create(File, XML.WriterSettings(true, false));

			Output.WriteStartDocument();
			Output.WriteStartElement(LocalName, Namespace);
			Output.WriteAttributeString("timestamp", XML.Encode(this.Timestamp));

			if (this.PreviousTimestamp.HasValue)
				Output.WriteAttributeString("previousTimestamp", XML.Encode(this.PreviousTimestamp.Value));

			Output.WriteStartElement(nameof(this.Folders), Namespace);

			foreach (KeyValuePair<FolderType, string> P in this.folders)
			{
				Output.WriteStartElement(P.Key.ToString() + "Folder", Namespace);
				Output.WriteAttributeString("path", ToKey(P.Value));
				Output.WriteEndElement();
			}

			Output.WriteEndElement();
			Output.WriteStartElement(nameof(this.Total), Namespace);

			this.Total.Export(Output);

			Output.WriteEndElement();

			this.FileTypes.Export(Output);
			this.Projects.Export(Output);
			this.Solutions.Export(Output);
			this.Users.Export(Output);

			Output.WriteEndElement();
			Output.WriteEndDocument();
		}
	}
}
