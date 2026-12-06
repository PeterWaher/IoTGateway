using System;
using System.Collections.Generic;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public class ObjectEntriesProperty
	{
		[ObjectId]
		public Guid ObjectId;

		public KeyValuePair<string, object>[] EmbeddedObj;

		public ObjectEntriesProperty()
		{
		}
	}
}
