using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	public class ObjectIdByteArray
	{
		[ObjectId]
		public byte[] ObjectId;
		public int Value;

		public ObjectIdByteArray()
		{
		}
	}
}
