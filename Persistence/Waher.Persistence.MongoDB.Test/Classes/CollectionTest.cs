using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[CollectionName("Test")]
	public class CollectionTest
	{
		public string S1;
		public string S2;
		public string S3;

		public CollectionTest()
		{
		}
	}
}
