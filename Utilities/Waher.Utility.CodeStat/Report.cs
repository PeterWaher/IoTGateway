using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Waher.Content.Markdown;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Report presenting source code statistics. The report is generated as Markdown, adapted to the Markdown parser used by the
	/// IoT Gateway: Script is used to access the colors of the current theme, and to draw graphs. GraphViz is used to draw diagrams.
	/// </summary>
	public class Report
	{
		private const string utilityUrl = "https://github.com/PeterWaher/IoTGateway/tree/master/Utilities/Waher.Utility.CodeStat";
		private const int maxBars = 25;
		private const double minBarLength = 0.002;  // Relative to the longest bar. Shorter bars are not visible.
		private const int maxLabelLength = 60;
		private const int maxSolutionsInDiagram = 10;
		private const int maxProjectsInDiagram = 30;

		private readonly StringBuilder markdown = new();
		private readonly CodeStatistics statistics;
		private readonly SourceFile[] files;
		private readonly string[] arguments;
		private readonly string[] masterFiles;
		private readonly string[] cssFiles;

		/// <summary>
		/// Report presenting source code statistics.
		/// </summary>
		/// <param name="Statistics">Statistics to present.</param>
		/// <param name="Files">Files included in the statistics.</param>
		/// <param name="Arguments">Command-line arguments used.</param>
		/// <param name="MasterFiles">References to master files.</param>
		/// <param name="CssFiles">References to CSS files.</param>
		public Report(CodeStatistics Statistics, SourceFile[] Files, string[] Arguments, string[] MasterFiles, string[] CssFiles)
		{
			this.statistics = Statistics;
			this.files = Files;
			this.arguments = Arguments;
			this.masterFiles = MasterFiles;
			this.cssFiles = CssFiles;
		}

		/// <summary>
		/// Generates the report.
		/// </summary>
		/// <param name="WebServer">If the report is published using the web server of the IoT Gateway. If not, references to resources on
		/// the web server are left out.</param>
		/// <param name="Diagrams">If diagrams are included.</param>
		/// <returns>Markdown</returns>
		public string ToMarkdown(bool WebServer, bool Diagrams)
		{
			this.markdown.Clear();

			this.ExportMetaData(WebServer);
			this.ExportTableOfContents();
			this.ExportIntroduction();
			this.ExportColors();
			this.ExportOverview(Diagrams);
			this.ExportFileStatistics("File types", "file type", "File type", this.statistics.FileTypes);
			this.ExportFileStatistics("Projects", "project", "Project", this.statistics.Projects);
			this.ExportFileStatistics("Solutions", "solution", "Solution", this.statistics.Solutions);
			this.ExportUsers();

			return this.markdown.ToString();
		}

		/// <summary>
		/// Exports meta-data about the report.
		/// </summary>
		/// <param name="WebServer">If references to resources on the web server are included.</param>
		private void ExportMetaData(bool WebServer)
		{
			this.WriteLine("Title: Source Code Statistics");
			this.WriteLine("Description: Source code statistics, computed by Waher.Utility.CodeStat.");
			this.WriteLine("Date: " + this.statistics.Timestamp.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

			foreach (string FileName in this.masterFiles)
				this.WriteLine("Master: " + FileName);

			foreach (string FileName in this.cssFiles)
				this.WriteLine("CSS: " + FileName);

			if (WebServer)
			{
				if (this.masterFiles.Length == 0 && this.cssFiles.Length == 0)
					this.WriteLine("CSS: {{Theme.CSSX ??? \"\"}}");

				this.WriteLine("JavaScript: /Events.js");   // The web server delivers diagrams asynchronously.
			}

			this.WriteLine();
		}

		/// <summary>
		/// Exports a section separator, followed by the table of contents. The separator must be the first item after the meta-data, to
		/// make the entire report one section. Themes give sections a background color, making them readable on top of background images.
		/// </summary>
		private void ExportTableOfContents()
		{
			this.WriteLine("===============================");
			this.WriteLine();
			this.WriteLine("![Table of Contents](ToC)");
			this.WriteLine();
		}

		/// <summary>
		/// Exports script that makes colors in the current theme available to the rest of the report. Default colors are used, if the
		/// report is rendered without access to themes.
		/// </summary>
		private void ExportColors()
		{
			this.WriteLine("{{");
			this.WriteLine("PosColor:=Theme.PosColor ??? \"#2A7A43\";");
			this.WriteLine("NegColor:=Theme.NegColor ??? \"#C62828\";");
			this.WriteLine("BarColor:=Theme.HeaderColor ??? \"#3187B9\";");
			this.WriteLine("FgColor:=Waher.Script.Graphs.Graph.ToRGBAStyle(GraphFgColor) ??? \"#808080\";");
			this.WriteLine("\"\"");
			this.WriteLine("}}");
			this.WriteLine();
		}

		/// <summary>
		/// Exports the title and an introduction.
		/// </summary>
		private void ExportIntroduction()
		{
			this.WriteLine("Source Code Statistics");
			this.WriteLine("=========================");
			this.WriteLine();
			this.WriteLine("This report has been generated automatically by [Waher.Utility.CodeStat](" + utilityUrl + ").");
			this.WriteLine("The following command-line arguments were used:");
			this.WriteLine();
			this.markdown.Append('\t');

			foreach (string Argument in this.arguments)
			{
				bool Quotes = string.IsNullOrEmpty(Argument) || Argument.Contains(' ');

				if (Quotes)
					this.markdown.Append('"');

				// Script delimiters are recognized by the parser in code blocks also.

				this.markdown.Append(Argument.Replace("{", "{ ").Replace("}", " }"));

				if (Quotes)
					this.markdown.Append('"');

				this.markdown.Append(' ');
			}

			this.WriteLine();
			this.WriteLine();
		}

		/// <summary>
		/// Exports an overview.
		/// </summary>
		/// <param name="Diagrams">If diagrams are included.</param>
		private void ExportOverview(bool Diagrams)
		{
			this.ExportHeader("Overview");

			this.markdown.Append("The statistics were computed ");
			this.markdown.Append(FormatTimestamp(this.statistics.Timestamp));

			if (this.statistics.PreviousTimestamp.HasValue)
			{
				this.markdown.Append(". Differences (*Diff*) are computed in relation to a previous run, performed ");
				this.markdown.Append(FormatTimestamp(this.statistics.PreviousTimestamp.Value));
			}

			this.WriteLine(". All");
			this.WriteLine("files are included in statistics about sizes, while only text files are included in statistics about rows.");
			this.WriteLine();
			this.WriteLine("| Contents | Number |");
			this.WriteLine("|:---------|-------:|");
			this.WriteLine("| File types | " + Format(CountItems(this.statistics.FileTypes)) + " |");
			this.WriteLine("| Projects | " + Format(CountItems(this.statistics.Projects)) + " |");
			this.WriteLine("| Solutions | " + Format(CountItems(this.statistics.Solutions)) + " |");
			this.WriteLine("| Users | " + Format(CountItems(this.statistics.Users)) + " |");
			this.WriteLine();

			this.ExportTable("Statistic", "Files", "Total", "Average",
			[
				new KeyValuePair<string, Statistic>("Size (bytes)", this.statistics.Total.Size),
				new KeyValuePair<string, Statistic>("Rows", this.statistics.Total.Rows)
			], false);

			if (Diagrams)
				this.ExportDiagram();
		}

		/// <summary>
		/// Counts the items found in the current run. Items only found in the previous run are not counted.
		/// </summary>
		/// <typeparam name="T">Type of statistics maintained for each item.</typeparam>
		/// <param name="Statistics">Statistics for all items.</param>
		/// <returns>Number of items.</returns>
		private static int CountItems<T>(StatisticsPerKey<T> Statistics)
			where T : FileStatistics, new()
		{
			int Result = 0;

			foreach (KeyValuePair<string, T> P in Statistics)
			{
				if (!P.Value.IsEmpty)
					Result++;
			}

			return Result;
		}

		/// <summary>
		/// Exports a diagram showing the largest solutions, and the largest projects in each one.
		/// </summary>
		private void ExportDiagram()
		{
			Dictionary<string, Statistic> Solutions = new(StringComparer.InvariantCultureIgnoreCase);
			Dictionary<string, Dictionary<string, Statistic>> Projects = new(StringComparer.InvariantCultureIgnoreCase);

			foreach (SourceFile File in this.files)
			{
				if (string.IsNullOrEmpty(File.Solution) || !File.Rows.HasValue)
					continue;

				if (!Projects.TryGetValue(File.Solution, out Dictionary<string, Statistic> ProjectsInSolution))
				{
					ProjectsInSolution = new(StringComparer.InvariantCultureIgnoreCase);
					Projects[File.Solution] = ProjectsInSolution;
				}

				Add(Solutions, File.Solution, File.Rows.Value);

				if (!string.IsNullOrEmpty(File.Project))
					Add(ProjectsInSolution, File.Project, File.Rows.Value);
			}

			if (Solutions.Count == 0)
				return;

			List<KeyValuePair<string, Statistic>> LargestSolutions = GetLargest(Solutions, maxSolutionsInDiagram);
			int MaxProjects = Math.Clamp(maxProjectsInDiagram / LargestSolutions.Count, 3, 15);
			int NrNodes = 0;

			this.ExportSubHeader("Largest solutions and projects");
			this.WriteLine("The following diagram shows the largest solutions, and the largest projects in each one of them, by number of rows.");
			this.WriteLine();
			this.WriteLine("```dot: Largest solutions and projects");
			this.WriteLine("digraph G {");
			this.WriteLine("\tgraph [rankdir=LR, ranksep=1.5, nodesep=0.1];");
			this.WriteLine("\tnode [shape=box, style=rounded, height=0.3, color=\"{{FgColor}}\"];");
			this.WriteLine("\tedge [arrowhead=none, color=\"{{FgColor}}\"];");

			foreach (KeyValuePair<string, Statistic> Solution in LargestSolutions)
			{
				Dictionary<string, Statistic> ProjectsInSolution = Projects[Solution.Key];
				Statistic OtherProjects = new();
				int SolutionNode = ++NrNodes;

				this.ExportNode(SolutionNode, Solution.Key, Solution.Value, "penwidth=2");

				foreach (KeyValuePair<string, Statistic> Project in GetLargest(ProjectsInSolution, MaxProjects))
				{
					this.ExportNode(++NrNodes, Project.Key, Project.Value, null);
					this.WriteLine("\tn" + SolutionNode.ToString() + " -> n" + NrNodes.ToString() + ";");

					ProjectsInSolution.Remove(Project.Key);
				}

				foreach (Statistic Statistic in ProjectsInSolution.Values)
					OtherProjects.Add(Statistic);

				if (ProjectsInSolution.Count > 0)
				{
					this.ExportNode(++NrNodes, Format(ProjectsInSolution.Count) + " smaller projects", OtherProjects, "style=\"rounded,dashed\"");
					this.WriteLine("\tn" + SolutionNode.ToString() + " -> n" + NrNodes.ToString() + " [style=dashed];");
				}
			}

			this.WriteLine("}");
			this.WriteLine("```");
			this.WriteLine();
		}

		/// <summary>
		/// Exports a node in the diagram.
		/// </summary>
		/// <param name="Node">Node number.</param>
		/// <param name="Name">Name to show in the node.</param>
		/// <param name="Rows">Statistics about the number of rows.</param>
		/// <param name="Attributes">Additional GraphViz attributes, or null if none.</param>
		private void ExportNode(int Node, string Name, Statistic Rows, string Attributes)
		{
			this.markdown.Append("\tn");
			this.markdown.Append(Node);
			this.markdown.Append(" [label=\"");
			this.markdown.Append(EncodeGraphViz(Name));
			this.markdown.Append("\\n");
			this.markdown.Append(Format(Rows.Sum));
			this.markdown.Append(Rows.Sum == 1 ? " row\"" : " rows\"");

			if (!string.IsNullOrEmpty(Attributes))
			{
				this.markdown.Append(", ");
				this.markdown.Append(Attributes);
			}

			this.WriteLine("];");
		}

		/// <summary>
		/// Adds a value to the statistics of an item.
		/// </summary>
		/// <param name="Statistics">Statistics, by name of item. The item is added, if not available.</param>
		/// <param name="Key">Name of item.</param>
		/// <param name="Value">Value to add.</param>
		private static void Add(Dictionary<string, Statistic> Statistics, string Key, long Value)
		{
			if (!Statistics.TryGetValue(Key, out Statistic Statistic))
			{
				Statistic = new Statistic();
				Statistics[Key] = Statistic;
			}

			Statistic.Add(Value);
		}

		/// <summary>
		/// Gets the items with the largest sums.
		/// </summary>
		/// <param name="Statistics">Statistics, by name of item.</param>
		/// <param name="MaxCount">Maximum number of items to return. If only one item would be left out, it is returned also.</param>
		/// <returns>Largest items, in descending order.</returns>
		private static List<KeyValuePair<string, Statistic>> GetLargest(Dictionary<string, Statistic> Statistics, int MaxCount)
		{
			List<KeyValuePair<string, Statistic>> Result = [.. Statistics];

			Result.Sort(CompareSums);

			if (Result.Count > MaxCount + 1)
				Result.RemoveRange(MaxCount, Result.Count - MaxCount);

			return Result;
		}

		/// <summary>
		/// Exports a section containing statistics about files.
		/// </summary>
		/// <param name="Title">Title of section.</param>
		/// <param name="Item">Name of the type of items the statistics are computed for, as used in a sentence.</param>
		/// <param name="ItemHeader">Name of the type of items the statistics are computed for, as used in a table header.</param>
		/// <param name="Statistics">Statistics</param>
		private void ExportFileStatistics(string Title, string Item, string ItemHeader, StatisticsPerKey<FileStatistics> Statistics)
		{
			if (Statistics.Count == 0)
				return;

			this.ExportHeader(Title);

			this.ExportStatistics("Size per " + Item, "Size", "bytes", ItemHeader, "Files", "Size", "Average size",
				GetStatistics(Statistics, (S) => S.Size));

			this.ExportStatistics("Rows per " + Item, "Rows", null, ItemHeader, "Text files", "Rows", "Average rows",
				GetStatistics(Statistics, (S) => S.Rows));
		}

		/// <summary>
		/// Exports a section containing statistics about users.
		/// </summary>
		private void ExportUsers()
		{
			StatisticsPerKey<UserStatistics> Users = this.statistics.Users;

			this.ExportHeader("Users");

			if (Users.Count == 0)
			{
				this.WriteLine("No information about who has made changes is available. This information is only available for files in *git*");
				this.WriteLine("repositories, if *git* is installed on the machine where the statistics are computed.");
				this.WriteLine();
				return;
			}

			this.WriteLine("Information about who has made changes has been extracted from *git*. Changes are reported per commit. Files are");
			this.WriteLine("reported for the user who made the last change to the file.");
			this.WriteLine();

			List<KeyValuePair<string, Statistic>> RowsAdded = GetStatistics(Users, (S) => S.RowsAdded);
			List<KeyValuePair<string, Statistic>> RowsRemoved = GetStatistics(Users, (S) => S.RowsRemoved);

			this.ExportStatistics("Files changed per user", "Files changed", null, "User", "Commits", "Files changed", "Average per commit",
				GetStatistics(Users, (S) => S.FilesChanged));

			this.ExportStatistics("Rows added per user", "Rows added", null, "User", "Commits", "Rows added", "Average per commit", RowsAdded);
			this.ExportStatistics("Rows removed per user", "Rows removed", null, "User", "Commits", "Rows removed", "Average per commit", RowsRemoved);

			this.ExportStatistics("Size of files last changed per user", "Size", "bytes", "User", "Files", "Size", "Average size",
				GetStatistics(Users, (S) => S.Size));

			this.ExportStatistics("Rows in files last changed per user", "Rows", null, "User", "Text files", "Rows", "Average rows",
				GetStatistics(Users, (S) => S.Rows));
		}

		/// <summary>
		/// Gets the statistics to present, for a set of items. The item with the largest sum is returned first.
		/// </summary>
		/// <typeparam name="T">Type of statistics maintained for each item.</typeparam>
		/// <param name="Statistics">Statistics for all items.</param>
		/// <param name="GetStatistic">Method that selects which statistic to present.</param>
		/// <returns>Statistics, for items having such statistics, now or in the previous run.</returns>
		private static List<KeyValuePair<string, Statistic>> GetStatistics<T>(StatisticsPerKey<T> Statistics, Func<T, Statistic> GetStatistic)
			where T : FileStatistics, new()
		{
			List<KeyValuePair<string, Statistic>> Result = [];

			foreach (KeyValuePair<string, T> P in Statistics)
			{
				Statistic Statistic = GetStatistic(P.Value);

				if (Statistic.Count != 0 || (Statistic.HasPrevious && Statistic.CountDifference != 0))
					Result.Add(new KeyValuePair<string, Statistic>(string.IsNullOrEmpty(P.Key) ? "(none)" : P.Key, Statistic));
			}

			Result.Sort(CompareSums);

			return Result;
		}

		/// <summary>
		/// Compares two items, to sort them by sum, in descending order. Items with the same sum are sorted by name.
		/// </summary>
		/// <param name="Item1">First item.</param>
		/// <param name="Item2">Second item.</param>
		/// <returns>Negative if the first item is sorted before the second, positive if it is sorted after it.</returns>
		private static int CompareSums(KeyValuePair<string, Statistic> Item1, KeyValuePair<string, Statistic> Item2)
		{
			int Result = Item2.Value.Sum.CompareTo(Item1.Value.Sum);
			if (Result == 0)
				Result = string.Compare(Item1.Key, Item2.Key, StringComparison.InvariantCultureIgnoreCase);

			return Result;
		}

		/// <summary>
		/// Exports statistics for a set of items, as graphs and as a table.
		/// </summary>
		/// <param name="Title">Title of sub-section.</param>
		/// <param name="Quantity">Name of quantity.</param>
		/// <param name="Unit">Unit of quantity, or null if none.</param>
		/// <param name="ItemHeader">Header for column containing item names.</param>
		/// <param name="CountHeader">Header for column containing the number of values.</param>
		/// <param name="SumHeader">Header for column containing the sum of values.</param>
		/// <param name="AverageHeader">Header for column containing the average of values.</param>
		/// <param name="Items">Items to export.</param>
		private void ExportStatistics(string Title, string Quantity, string Unit, string ItemHeader, string CountHeader, string SumHeader,
			string AverageHeader, List<KeyValuePair<string, Statistic>> Items)
		{
			if (Items.Count == 0)
				return;

			this.ExportSubHeader(Title);
			this.ExportSums(Title, Quantity, Unit, Items);
			this.ExportDifferences(Title, Quantity, Unit, Items);
			this.ExportTable(ItemHeader, CountHeader, SumHeader, AverageHeader, Items, true);
		}

		/// <summary>
		/// Exports a graph showing the sums of the largest items.
		/// </summary>
		/// <param name="Title">Title of sub-section.</param>
		/// <param name="Quantity">Name of quantity.</param>
		/// <param name="Unit">Unit of quantity, or null if none.</param>
		/// <param name="Items">Items, sorted in descending order.</param>
		private void ExportSums(string Title, string Quantity, string Unit, List<KeyValuePair<string, Statistic>> Items)
		{
			List<KeyValuePair<string, double>> Values = [];

			foreach (KeyValuePair<string, Statistic> P in Items)
				Values.Add(new KeyValuePair<string, double>(P.Key, P.Value.Sum));

			if (RemoveSmallValues(Values))
				Title += " (" + Values.Count.ToString() + " largest)";

			if (Values.Count >= 2)
				this.ExportGraph(Title, Quantity, Unit, Values, false);
		}

		/// <summary>
		/// Exports a graph showing the largest differences.
		/// </summary>
		/// <param name="Title">Title of sub-section.</param>
		/// <param name="Quantity">Name of quantity.</param>
		/// <param name="Unit">Unit of quantity, or null if none.</param>
		/// <param name="Items">Items</param>
		private void ExportDifferences(string Title, string Quantity, string Unit, List<KeyValuePair<string, Statistic>> Items)
		{
			List<KeyValuePair<string, double>> Values = [];

			foreach (KeyValuePair<string, Statistic> P in Items)
			{
				if (P.Value.HasPrevious && P.Value.SumDifference != 0)
					Values.Add(new KeyValuePair<string, double>(P.Key, P.Value.SumDifference));
			}

			if (Values.Count == 0)
				return;

			Title += ", changes since previous run";

			if (RemoveSmallValues(Values))
				Title += " (" + Values.Count.ToString() + " largest)";

			Values.Sort((P1, P2) => P2.Value.CompareTo(P1.Value));

			this.ExportGraph(Title, Quantity, Unit, Values, true);
		}

		/// <summary>
		/// Removes values that do not fit in a graph, or that are too small to be visible in it.
		/// </summary>
		/// <param name="Values">Values. Will be sorted, with the largest absolute value first.</param>
		/// <returns>If values were removed.</returns>
		private static bool RemoveSmallValues(List<KeyValuePair<string, double>> Values)
		{
			if (Values.Count == 0)
				return false;

			Values.Sort((P1, P2) =>
			{
				int Result = Math.Abs(P2.Value).CompareTo(Math.Abs(P1.Value));
				if (Result == 0)
					Result = string.Compare(P1.Key, P2.Key, StringComparison.InvariantCultureIgnoreCase);

				return Result;
			});

			double MinValue = Math.Abs(Values[0].Value) * minBarLength;
			int c = Values.Count;
			int i = Math.Min(c, maxBars);

			while (i > 0 && (Values[i - 1].Value == 0 || Math.Abs(Values[i - 1].Value) < MinValue))
				i--;

			Values.RemoveRange(i, c - i);

			return i < c;
		}

		/// <summary>
		/// Exports a graph showing a value for each item.
		/// </summary>
		/// <param name="Title">Title of graph.</param>
		/// <param name="Quantity">Name of quantity.</param>
		/// <param name="Unit">Unit of quantity, or null if none.</param>
		/// <param name="Values">Values to show.</param>
		/// <param name="Differences">If the values are differences. If so, positive and negative values are shown using different colors.</param>
		private void ExportGraph(string Title, string Quantity, string Unit, List<KeyValuePair<string, double>> Values, bool Differences)
		{
			double Scale = GetScale(Values, ref Unit);
			StringBuilder Labels = new();
			StringBuilder Numbers = new();
			StringBuilder PositiveNumbers = new();
			Dictionary<string, bool> LabelsUsed = [];

			foreach (KeyValuePair<string, double> P in Values)
			{
				string Label = P.Key.Length <= maxLabelLength ? P.Key : P.Key[..maxLabelLength] + "…";

				while (!LabelsUsed.TryAdd(Label, true))
					Label += "…";   // Items sharing the same label would be shown on top of each other.

				Append(Labels, "\"" + EncodeScript(Label) + "\"");
				Append(Numbers, EncodeScript(P.Value / Scale));
				Append(PositiveNumbers, EncodeScript(Math.Max(P.Value / Scale, 0)));
			}

			this.WriteLine("{");
			this.WriteLine("GraphWidth:=1000;");
			this.WriteLine("GraphHeight:=" + (100 + 24 * Values.Count).ToString() + ";");
			this.WriteLine("GraphLabelFontSize:=14;");
			this.WriteLine("Labels:=[" + Labels.ToString() + "];");
			this.WriteLine("Values:=[" + Numbers.ToString() + "];");

			if (Differences)
			{
				// Bars in the second graph start where the bars in the first graph end. Positive values are therefore only visible in the
				// first graph, and negative values only in the second.

				this.WriteLine("G:=HorizontalBars(Labels,[" + PositiveNumbers.ToString() + "],PosColor)+HorizontalBars(Labels,Values,NegColor);");
			}
			else
				this.WriteLine("G:=HorizontalBars(Labels,Values,BarColor);");

			this.WriteLine("G.Title:=\"" + EncodeScript(Title) + "\";");
			this.WriteLine("G.LabelX:=\"" + EncodeScript(string.IsNullOrEmpty(Unit) ? Quantity : Quantity + " (" + Unit + ")") + "\";");
			this.WriteLine("Remove(GraphLabelFontSize);");
			this.WriteLine("G");
			this.WriteLine("}");
			this.WriteLine();
		}

		/// <summary>
		/// Appends an item to a comma-separated list.
		/// </summary>
		/// <param name="List">List</param>
		/// <param name="Item">Item to append.</param>
		private static void Append(StringBuilder List, string Item)
		{
			if (List.Length > 0)
				List.Append(',');

			List.Append(Item);
		}

		/// <summary>
		/// Gets a scale to use, when presenting values in a graph.
		/// </summary>
		/// <param name="Values">Values to present.</param>
		/// <param name="Unit">Unit of values. Will be updated to match the scale.</param>
		/// <returns>Values should be divided by this number.</returns>
		private static double GetScale(List<KeyValuePair<string, double>> Values, ref string Unit)
		{
			double Max = 0;

			foreach (KeyValuePair<string, double> P in Values)
				Max = Math.Max(Max, Math.Abs(P.Value));

			if (Unit != "bytes")
				return 1;
			else if (Max >= 1e9)
			{
				Unit = "GB";
				return 1e9;
			}
			else if (Max >= 1e6)
			{
				Unit = "MB";
				return 1e6;
			}
			else if (Max >= 1e3)
			{
				Unit = "kB";
				return 1e3;
			}
			else
				return 1;
		}

		/// <summary>
		/// Exports a table containing statistics.
		/// </summary>
		/// <param name="ItemHeader">Header for column containing item names.</param>
		/// <param name="CountHeader">Header for column containing the number of values.</param>
		/// <param name="SumHeader">Header for column containing the sum of values.</param>
		/// <param name="AverageHeader">Header for column containing the average of values.</param>
		/// <param name="Items">Items</param>
		/// <param name="IncludeTotal">If a row with totals should be included, if there are multiple items.</param>
		private void ExportTable(string ItemHeader, string CountHeader, string SumHeader, string AverageHeader,
			List<KeyValuePair<string, Statistic>> Items, bool IncludeTotal)
		{
			Statistic Total = new();

			foreach (KeyValuePair<string, Statistic> P in Items)
				Total.Add(P.Value);

			if (Total.HasPrevious)
			{
				this.WriteLine("| " + ItemHeader + " | " + CountHeader + " | Diff | " + SumHeader + " | Diff | " + AverageHeader + " | Diff |");
				this.WriteLine("|:-----|-----:|-----:|-----:|-----:|-----:|-----:|");
			}
			else
			{
				this.WriteLine("| " + ItemHeader + " | " + CountHeader + " | " + SumHeader + " | " + AverageHeader + " |");
				this.WriteLine("|:-----|-----:|-----:|-----:|");
			}

			foreach (KeyValuePair<string, Statistic> P in Items)
				this.ExportTableRow(MarkdownDocument.Encode(P.Key), P.Value, Total.HasPrevious, string.Empty);

			if (IncludeTotal && Items.Count > 1)
				this.ExportTableRow("Total", Total, Total.HasPrevious, "**");

			this.WriteLine();
		}

		/// <summary>
		/// Exports a row in a table containing statistics.
		/// </summary>
		/// <param name="Name">Name of item, as Markdown.</param>
		/// <param name="Statistic">Statistic to show.</param>
		/// <param name="IncludeDifferences">If the table has columns for differences from the previous run.</param>
		/// <param name="Emphasis">Markdown delimiter used to emphasize the text. Can be empty.</param>
		private void ExportTableRow(string Name, Statistic Statistic, bool IncludeDifferences, string Emphasis)
		{
			this.ExportTableCell(Name, Emphasis);
			this.ExportTableCell(Format(Statistic.Count), Emphasis);

			if (IncludeDifferences)
				this.ExportTableCell(FormatDifference(Statistic.CountDifference, "N0"), Emphasis);

			this.ExportTableCell(Format(Statistic.Sum), Emphasis);

			if (IncludeDifferences)
				this.ExportTableCell(FormatDifference(Statistic.SumDifference, "N0"), Emphasis);

			this.ExportTableCell(Statistic.Average.ToString("N1", CultureInfo.InvariantCulture), Emphasis);

			if (IncludeDifferences)
				this.ExportTableCell(FormatDifference(Statistic.AverageDifference, "N1"), Emphasis);

			this.WriteLine("|");
		}

		/// <summary>
		/// Exports a cell in a table.
		/// </summary>
		/// <param name="Markdown">Contents of the cell, as Markdown.</param>
		/// <param name="Emphasis">Markdown delimiter used to emphasize the text. Can be empty.</param>
		private void ExportTableCell(string Markdown, string Emphasis)
		{
			this.markdown.Append("| ");
			this.markdown.Append(Emphasis);
			this.markdown.Append(Markdown);
			this.markdown.Append(Emphasis);
			this.markdown.Append(' ');
		}

		/// <summary>
		/// Exports the header of a section.
		/// </summary>
		/// <param name="Header">Header</param>
		private void ExportHeader(string Header)
		{
			this.WriteLine(Header);
			this.WriteLine(new string('-', Header.Length + 3));
			this.WriteLine();
		}

		/// <summary>
		/// Exports the header of a sub-section.
		/// </summary>
		/// <param name="Header">Header</param>
		private void ExportSubHeader(string Header)
		{
			this.WriteLine("### " + Header);
			this.WriteLine();
		}

		/// <summary>
		/// Ends the current row of the report. The row is empty, if nothing has been appended to it.
		/// </summary>
		private void WriteLine()
		{
			this.markdown.AppendLine();
		}

		/// <summary>
		/// Appends text to the current row of the report, and ends the row.
		/// </summary>
		/// <param name="Row">Text to append.</param>
		private void WriteLine(string Row)
		{
			this.markdown.AppendLine(Row);
		}

		/// <summary>
		/// Formats an integer number. The format does not depend on the language settings of the machine.
		/// </summary>
		/// <param name="Value">Number</param>
		/// <returns>Formatted number.</returns>
		private static string Format(long Value)
		{
			return Value.ToString("N0", CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Formats a point in time.
		/// </summary>
		/// <param name="Timestamp">Point in time.</param>
		/// <returns>Date and time, in UTC.</returns>
		private static string FormatTimestamp(DateTime Timestamp)
		{
			return Timestamp.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " UTC";
		}

		/// <summary>
		/// Formats a difference. Positive and negative differences are shown using the corresponding colors in the current theme.
		/// </summary>
		/// <param name="Difference">Difference</param>
		/// <param name="Format">Numeric format to use.</param>
		/// <returns>Markdown</returns>
		private static string FormatDifference(double Difference, string Format)
		{
			string s = Math.Abs(Difference).ToString(Format, CultureInfo.InvariantCulture);

			if (s == 0.0.ToString(Format, CultureInfo.InvariantCulture))
				return s;
			else if (Difference > 0)
				return "<span style='color:{{PosColor}}'>+" + s + "</span>";
			else
				return "<span style='color:{{NegColor}}'>-" + s + "</span>";
		}

		/// <summary>
		/// Encodes text for use in a script string. Curly braces are encoded, as they would terminate the script.
		/// </summary>
		/// <param name="s">Text</param>
		/// <returns>Encoded text.</returns>
		private static string EncodeScript(string s)
		{
			return s.
				Replace("\\", "\\\\").
				Replace("\"", "\\\"").
				Replace("{", "\\x7B").
				Replace("}", "\\x7D");
		}

		/// <summary>
		/// Encodes a number for use in script.
		/// </summary>
		/// <param name="Value">Number</param>
		/// <returns>Encoded number.</returns>
		private static string EncodeScript(double Value)
		{
			return Value.ToString("0.######", CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Encodes text for use in a quoted GraphViz label. Curly braces are encoded, as they could be interpreted as script.
		/// </summary>
		/// <param name="s">Text</param>
		/// <returns>Encoded text.</returns>
		private static string EncodeGraphViz(string s)
		{
			return s.
				Replace("&", "&amp;").
				Replace("\\", "\\\\").
				Replace("\"", "\\\"").
				Replace("<", "&lt;").
				Replace(">", "&gt;").
				Replace("{", "&#123;").
				Replace("}", "&#125;");
		}
	}
}
