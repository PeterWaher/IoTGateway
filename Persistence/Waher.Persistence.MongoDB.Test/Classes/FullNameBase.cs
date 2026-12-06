using System;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public abstract class FullNameBase
	{
		[ObjectId]
		public Guid ObjectId;
		public string Name;
	}
}
