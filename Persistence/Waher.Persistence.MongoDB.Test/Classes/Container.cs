using System;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	public class Container
	{
		[ObjectId]
		public Guid ObjectId;
		public Embedded Embedded;
		public Embedded EmbeddedNull;
		public Embedded[] MultipleEmbedded;
		public Embedded[] MultipleEmbeddedNullable;
		public Embedded[] MultipleEmbeddedNull;
	}
}
