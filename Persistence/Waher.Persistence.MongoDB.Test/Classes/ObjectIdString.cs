using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	public class ObjectIdString
	{
		[ObjectId]
		public string ObjectId;
		public int Value;

		public ObjectIdString()
		{
		}
	}
}
