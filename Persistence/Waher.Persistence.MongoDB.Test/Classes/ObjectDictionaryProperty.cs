using System;
using System.Collections.Generic;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public class ObjectDictionaryProperty
	{
		[ObjectId]
		public Guid ObjectId;

		public Dictionary<string, object> EmbeddedObj;

		public ObjectDictionaryProperty()
		{
		}
	}
}
