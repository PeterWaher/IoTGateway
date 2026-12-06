using System;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.LocalName)]
	public abstract class LocalNameBase
	{
		[ObjectId]
		public Guid ObjectId;
		public string Name;
	}
}
