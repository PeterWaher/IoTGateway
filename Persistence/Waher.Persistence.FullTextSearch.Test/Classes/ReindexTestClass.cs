using Waher.Persistence.Attributes;

namespace Waher.Persistence.FullTextSearch.Test.Classes
{
	[CollectionName("Versions")]
	[FullTextSearch("Versions")]
	public class ReindexTestClass
	{
		public ReindexTestClass()
		{
		}

		[ObjectId]
		public string? ObjectID { get; set; }

		public string Text { get; set; } = string.Empty;

		/// <summary>
		/// Number of times the text is repeated, when the object is indexed.
		/// </summary>
		public int Repetitions { get; set; } = 1;
	}
}
