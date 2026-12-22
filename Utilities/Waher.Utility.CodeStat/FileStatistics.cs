using System.Xml;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Statistics for a set of files.
	/// </summary>
	public class FileStatistics
	{
		/// <summary>
		/// Statistics for a set of files.
		/// </summary>
		public FileStatistics()
		{
		}

		/// <summary>
		/// Statistics on the size, in bytes, of all files (text files and binary files).
		/// </summary>
		public Statistic Size { get; } = new Statistic();

		/// <summary>
		/// Statistics on the number of rows in text files.
		/// </summary>
		public Statistic Rows { get; } = new Statistic();

		/// <summary>
		/// If the statistics are empty.
		/// </summary>
		public virtual bool IsEmpty => this.Size.Count == 0 && this.Rows.Count == 0;

		/// <summary>
		/// Adds a file to the statistics.
		/// </summary>
		/// <param name="File">File</param>
		public void Add(SourceFile File)
		{
			this.Size.Add(File.Size);

			if (File.Rows.HasValue)
				this.Rows.Add(File.Rows.Value);
		}

		/// <summary>
		/// Compares the statistics with the statistics from a previous run.
		/// </summary>
		/// <param name="Previous">Statistics from previous run.</param>
		public virtual void Compare(FileStatistics Previous)
		{
			this.Size.Compare(Previous.Size);
			this.Rows.Compare(Previous.Rows);
		}

		/// <summary>
		/// Imports the statistics from XML.
		/// </summary>
		/// <param name="Xml">XML element containing the statistics.</param>
		public void Import(XmlElement Xml)
		{
			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (N is XmlElement E)
					this.ImportStatistic(E);
			}
		}

		/// <summary>
		/// Imports one of the statistics from XML.
		/// </summary>
		/// <param name="Xml">XML element containing the statistic.</param>
		protected virtual void ImportStatistic(XmlElement Xml)
		{
			switch (Xml.LocalName)
			{
				case nameof(this.Size):
					this.Size.Import(Xml);
					break;

				case nameof(this.Rows):
					this.Rows.Import(Xml);
					break;
			}
		}

		/// <summary>
		/// Exports the statistics to XML.
		/// </summary>
		/// <param name="Output">XML output.</param>
		public virtual void Export(XmlWriter Output)
		{
			this.Size.Export(Output, nameof(this.Size));
			this.Rows.Export(Output, nameof(this.Rows));
		}
	}
}
