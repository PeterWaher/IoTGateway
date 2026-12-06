using System;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public class IntegerFields
	{
		[ObjectId]
		public Guid ObjectId;
		public short Short;
		public int Int;
		public long Long;
		public ushort UShort;
		public uint UInt;
		public ulong ULong;

		public IntegerFields()
		{
		}

		public override string ToString()
		{
			return this.ObjectId.ToString();
		}
	}
}
