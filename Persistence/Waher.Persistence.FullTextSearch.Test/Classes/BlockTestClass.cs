using Waher.Persistence.Attributes;

namespace Waher.Persistence.FullTextSearch.Test.Classes
{
	[CollectionName("Blocks")]
	[FullTextSearch("Blocks", nameof(Text))]
	public class BlockTestClass
	{
		public BlockTestClass()
		{
		}

		[ObjectId]
		public string? ObjectID { get; set; }

		public string Text { get; set; } = string.Empty;
	}
}