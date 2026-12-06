using System;
using Waher.Content;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public class StructsEncrypted
	{
		[ObjectId]
		public Guid ObjectId;

		[Encrypted]
		public Duration Duration;

		public StructsEncrypted()
		{
		}

		public override string ToString()
		{
			return this.ObjectId.ToString();
		}
	}
}
