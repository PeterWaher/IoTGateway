using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Waher.Content.Xml;

namespace Waher.Utility.CodeStat
{
	/// <summary>
	/// Maintains statistics per key, for example per file extension, or per project, solution or user name.
	/// Keys are case insensitive.
	/// </summary>
	/// <typeparam name="T">Type of statistics to maintain for each key.</typeparam>
	public class StatisticsPerKey<T> : IEnumerable<KeyValuePair<string, T>>
		where T : FileStatistics, new()
	{
		private readonly SortedDictionary<string, T> statistics = new(StringComparer.InvariantCultureIgnoreCase);
		private readonly string collectionElement;
		private readonly string itemElement;
		private readonly string keyAttribute;

		/// <summary>
		/// Maintains statistics per key, for example per file extension, or per project, solution or user name.
		/// Keys are case insensitive.
		/// </summary>
		/// <param name="CollectionElement">Local name of XML element containing all statistics.</param>
		/// <param name="ItemElement">Local name of XML element containing the statistics of one key.</param>
		/// <param name="KeyAttribute">Name of XML attribute containing the key.</param>
		public StatisticsPerKey(string CollectionElement, string ItemElement, string KeyAttribute)
		{
			this.collectionElement = CollectionElement;
			this.itemElement = ItemElement;
			this.keyAttribute = KeyAttribute;
		}

		/// <summary>
		/// Number of keys.
		/// </summary>
		public int Count => this.statistics.Count;

		/// <summary>
		/// Gets the statistics for a given key. If no statistics exist for the key, empty statistics are created.
		/// </summary>
		/// <param name="Key">Key</param>
		/// <returns>Statistics for the key.</returns>
		public T this[string Key]
		{
			get
			{
				if (!this.statistics.TryGetValue(Key, out T Result))
				{
					Result = new T();
					this.statistics[Key] = Result;
				}

				return Result;
			}
		}

		/// <summary>
		/// Compares the statistics with the statistics from a previous run. Keys that only have statistics in the
		/// previous run are added, with empty statistics, to be able to report what has been removed.
		/// </summary>
		/// <param name="Previous">Statistics from previous run.</param>
		public void Compare(StatisticsPerKey<T> Previous)
		{
			foreach (KeyValuePair<string, T> P in Previous.statistics)
			{
				if (!P.Value.IsEmpty)
					this[P.Key].Compare(P.Value);
			}

			foreach (T Statistics in this.statistics.Values)
			{
				if (!Statistics.Size.HasPrevious)
					Statistics.Compare(new T());
			}
		}

		/// <summary>
		/// Imports the statistics from XML.
		/// </summary>
		/// <param name="Xml">XML element containing all statistics.</param>
		public void Import(XmlElement Xml)
		{
			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (N is XmlElement E && E.LocalName == this.itemElement)
					this[XML.Attribute(E, this.keyAttribute)].Import(E);
			}
		}

		/// <summary>
		/// Exports the statistics to XML.
		/// </summary>
		/// <param name="Output">XML output.</param>
		public void Export(XmlWriter Output)
		{
			Output.WriteStartElement(this.collectionElement, CodeStatistics.Namespace);

			foreach (KeyValuePair<string, T> P in this.statistics)
			{
				Output.WriteStartElement(this.itemElement, CodeStatistics.Namespace);
				Output.WriteAttributeString(this.keyAttribute, P.Key);

				P.Value.Export(Output);

				Output.WriteEndElement();
			}

			Output.WriteEndElement();
		}

		/// <summary>
		/// Gets an enumerator of keys, and their corresponding statistics.
		/// </summary>
		/// <returns>Enumerator</returns>
		public IEnumerator<KeyValuePair<string, T>> GetEnumerator() => this.statistics.GetEnumerator();

		/// <summary>
		/// Gets an enumerator of keys, and their corresponding statistics.
		/// </summary>
		/// <returns>Enumerator</returns>
		IEnumerator IEnumerable.GetEnumerator() => this.statistics.GetEnumerator();
	}
}
