using Waher.Persistence;
using Waher.Persistence.Attributes;

namespace Waher.Script.Test.Data
{
	[CollectionName("JoinAuthors")]
	[TypeName(TypeNameSerialization.None)]
	[Index("Nr")]
	[Index("Country", "Nr")]
	public class Author
	{
		[ObjectId]
		public string ObjectId { get; set; }
		public int Nr { get; set; }
		public CaseInsensitiveString Name { get; set; }
		public string Country { get; set; }
		public int? Born { get; set; }

		public object this[string Name] => Name == "Agent" ? "Agent " + this.Nr.ToString() : null;
	}
}
