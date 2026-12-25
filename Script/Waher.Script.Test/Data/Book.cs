using Waher.Persistence.Attributes;

namespace Waher.Script.Test.Data
{
	[CollectionName("JoinBooks")]
	[TypeName(TypeNameSerialization.None)]
	[Index("AuthorNr")]
	[Index("Price")]
	[Index("Title", "Nr")]
	public class Book
	{
		[ObjectId]
		public string ObjectId { get; set; }
		public int Nr { get; set; }
		public int? AuthorNr { get; set; }
		public string Title { get; set; }
		public string Country { get; set; }
		public int Year { get; set; }
		public int? Price { get; set; }
		public Genre Genre { get; set; }
	}
}
