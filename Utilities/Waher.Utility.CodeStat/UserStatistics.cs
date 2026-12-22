using System.Xml;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Statistics for a user. The size and row statistics cover the files whose last change was made by the user.
	/// The remaining statistics are computed per commit made by the user.
	/// </summary>
	public class UserStatistics : FileStatistics
	{
		/// <summary>
		/// Statistics for a user. The size and row statistics cover the files whose last change was made by the user.
		/// The remaining statistics are computed per commit made by the user.
		/// </summary>
		public UserStatistics()
			: base()
		{
		}

		/// <summary>
		/// Statistics on the number of files changed, per commit.
		/// </summary>
		public Statistic FilesChanged { get; } = new Statistic();

		/// <summary>
		/// Statistics on the number of rows added to text files, per commit.
		/// </summary>
		public Statistic RowsAdded { get; } = new Statistic();

		/// <summary>
		/// Statistics on the number of rows removed from text files, per commit.
		/// </summary>
		public Statistic RowsRemoved { get; } = new Statistic();

		/// <summary>
		/// If the statistics are empty.
		/// </summary>
		public override bool IsEmpty => base.IsEmpty && this.FilesChanged.Count == 0;

		/// <summary>
		/// Adds a commit to the statistics.
		/// </summary>
		/// <param name="FilesChanged">Number of files changed.</param>
		/// <param name="RowsAdded">Number of rows added.</param>
		/// <param name="RowsRemoved">Number of rows removed.</param>
		public void AddCommit(long FilesChanged, long RowsAdded, long RowsRemoved)
		{
			this.FilesChanged.Add(FilesChanged);
			this.RowsAdded.Add(RowsAdded);
			this.RowsRemoved.Add(RowsRemoved);
		}

		/// <summary>
		/// Compares the statistics with the statistics from a previous run.
		/// </summary>
		/// <param name="Previous">Statistics from previous run.</param>
		public override void Compare(FileStatistics Previous)
		{
			base.Compare(Previous);

			if (Previous is UserStatistics PreviousUser)
			{
				this.FilesChanged.Compare(PreviousUser.FilesChanged);
				this.RowsAdded.Compare(PreviousUser.RowsAdded);
				this.RowsRemoved.Compare(PreviousUser.RowsRemoved);
			}
		}

		/// <summary>
		/// Imports one of the statistics from XML.
		/// </summary>
		/// <param name="Xml">XML element containing the statistic.</param>
		protected override void ImportStatistic(XmlElement Xml)
		{
			switch (Xml.LocalName)
			{
				case nameof(this.FilesChanged):
					this.FilesChanged.Import(Xml);
					break;

				case nameof(this.RowsAdded):
					this.RowsAdded.Import(Xml);
					break;

				case nameof(this.RowsRemoved):
					this.RowsRemoved.Import(Xml);
					break;

				default:
					base.ImportStatistic(Xml);
					break;
			}
		}

		/// <summary>
		/// Exports the statistics to XML.
		/// </summary>
		/// <param name="Output">XML output.</param>
		public override void Export(XmlWriter Output)
		{
			base.Export(Output);

			this.FilesChanged.Export(Output, nameof(this.FilesChanged));
			this.RowsAdded.Export(Output, nameof(this.RowsAdded));
			this.RowsRemoved.Export(Output, nameof(this.RowsRemoved));
		}
	}
}
