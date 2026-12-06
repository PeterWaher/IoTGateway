using System;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	public class ContainerEncrypted
	{
		[ObjectId]
		public Guid ObjectId;
		public EmbeddedEncrypted Embedded;
		public EmbeddedEncrypted EmbeddedNull;
		public EmbeddedEncrypted[] MultipleEmbedded;
		public EmbeddedEncrypted[] MultipleEmbeddedNullable;
		public EmbeddedEncrypted[] MultipleEmbeddedNull;
	}
}
