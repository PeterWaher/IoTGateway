using System;
using Waher.Content;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public class Structs
	{
		[ObjectId]
		public Guid ObjectId;
		public Duration Duration;

		public Structs()
		{
		}

		public override string ToString()
		{
			return this.ObjectId.ToString();
		}
	}
}
