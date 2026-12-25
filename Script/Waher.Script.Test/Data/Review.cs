using Waher.Persistence.Attributes;

namespace Waher.Script.Test.Data
{
	[CollectionName("JoinReviews")]
	[TypeName(TypeNameSerialization.None)]
	public class Review
	{
		[ObjectId]
		public string ObjectId { get; set; }
		public int Nr { get; set; }
		public int BookNr { get; set; }
		public int? Q { get; set; }		// Quality. Q is also a constant in script.
	}
}
