using System;
using Waher.Persistence.Attributes;
using Waher.Persistence.Serialization;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public class GenericObjectProperty
	{
		[ObjectId]
		public Guid ObjectId;

		public GenericObject EmbeddedObj;

		public GenericObjectProperty()
		{
		}
	}
}
