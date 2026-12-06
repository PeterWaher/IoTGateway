using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	public class EmbeddedEncrypted
	{
		[ObjectId]
		public string ObjectId;

		[Encrypted]
		public byte Byte;

		[Encrypted(100)]
		public short Short;

		[Encrypted]
		public int Int;

		public EmbeddedEncrypted()
		{
		}
	}
}
