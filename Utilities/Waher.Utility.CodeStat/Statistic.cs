using System.Globalization;
using System.Xml;
using Waher.Content;
using Waher.Content.Xml;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Statistics (COUNT, SUM, AVG) for a set of values, and the differences (DIFF) from a previous run.
	/// </summary>
	public class Statistic
	{
		private long count = 0;
		private long sum = 0;
		private Statistic previous = null;

		/// <summary>
		/// Statistics (COUNT, SUM, AVG) for a set of values, and the differences (DIFF) from a previous run.
		/// </summary>
		public Statistic()
		{
		}

		/// <summary>
		/// Number of values (COUNT).
		/// </summary>
		public long Count => this.count;

		/// <summary>
		/// Sum of values (SUM).
		/// </summary>
		public long Sum => this.sum;

		/// <summary>
		/// Average of values (AVG). Is zero, if there are no values.
		/// </summary>
		public double Average => this.count == 0 ? 0 : ((double)this.sum) / this.count;

		/// <summary>
		/// If the statistics have been compared with a previous run.
		/// </summary>
		public bool HasPrevious => this.previous is not null;

		/// <summary>
		/// Difference (DIFF) in number of values, compared to the previous run.
		/// </summary>
		public long CountDifference => this.count - (this.previous?.count ?? 0);

		/// <summary>
		/// Difference (DIFF) in sum of values, compared to the previous run.
		/// </summary>
		public long SumDifference => this.sum - (this.previous?.sum ?? 0);

		/// <summary>
		/// Difference (DIFF) in average of values, compared to the previous run.
		/// </summary>
		public double AverageDifference => this.Average - (this.previous?.Average ?? 0);

		/// <summary>
		/// Adds a value to the statistics.
		/// </summary>
		/// <param name="Value">Value</param>
		public void Add(long Value)
		{
			this.count++;
			this.sum += Value;
		}

		/// <summary>
		/// Adds all values in another set of statistics to the statistics, including the values from the previous run, if available.
		/// </summary>
		/// <param name="Statistic">Statistics to add.</param>
		public void Add(Statistic Statistic)
		{
			this.count += Statistic.count;
			this.sum += Statistic.sum;

			if (Statistic.previous is not null)
			{
				this.previous ??= new Statistic();
				this.previous.Add(Statistic.previous);
			}
		}

		/// <summary>
		/// Compares the statistics with the statistics from a previous run.
		/// </summary>
		/// <param name="Previous">Statistics from previous run.</param>
		public void Compare(Statistic Previous)
		{
			this.previous = Previous;
		}

		/// <summary>
		/// Imports the statistics from XML.
		/// </summary>
		/// <param name="Xml">XML element containing the statistics.</param>
		public void Import(XmlElement Xml)
		{
			this.count = XML.Attribute(Xml, "count", 0L);
			this.sum = XML.Attribute(Xml, "sum", 0L);
		}

		/// <summary>
		/// Exports the statistics to XML.
		/// </summary>
		/// <param name="Output">XML output.</param>
		/// <param name="ElementName">Local name of XML element containing the statistics.</param>
		public void Export(XmlWriter Output, string ElementName)
		{
			Output.WriteStartElement(ElementName, CodeStatistics.Namespace);
			Output.WriteAttributeString("count", Encode(this.count));
			Output.WriteAttributeString("sum", Encode(this.sum));
			Output.WriteAttributeString("avg", CommonTypes.Encode(this.Average, 3));

			if (this.HasPrevious)
			{
				Output.WriteAttributeString("countDiff", Encode(this.CountDifference));
				Output.WriteAttributeString("sumDiff", Encode(this.SumDifference));
				Output.WriteAttributeString("avgDiff", CommonTypes.Encode(this.AverageDifference, 3));
			}

			Output.WriteEndElement();
		}

		/// <summary>
		/// Encodes an integer for use in XML. (The sign used for negative numbers varies between cultures.)
		/// </summary>
		/// <param name="Value">Value to encode.</param>
		/// <returns>XML-encoded value.</returns>
		private static string Encode(long Value)
		{
			return Value.ToString(CultureInfo.InvariantCulture);
		}
	}
}
