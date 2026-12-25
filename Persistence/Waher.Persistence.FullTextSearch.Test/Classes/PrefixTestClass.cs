using Waher.Persistence.Attributes;

namespace Waher.Persistence.FullTextSearch.Test.Classes
{
	[CollectionName("Prefixes")]
	[FullTextSearch("Prefixes", nameof(Text))]
	public class PrefixTestClass
	{
		public PrefixTestClass()
		{
		}

		[ObjectId]
		public string? ObjectID { get; set; }

		public string Text { get; set; } = string.Empty;
	}
}
