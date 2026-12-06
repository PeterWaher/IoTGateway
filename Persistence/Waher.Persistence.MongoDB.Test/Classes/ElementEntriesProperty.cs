using System;
using System.Collections.Generic;
using Waher.Persistence.Attributes;
using Waher.Script.Abstraction.Elements;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public class ElementEntriesProperty
	{
		[ObjectId]
		public Guid ObjectId;

		public KeyValuePair<string, IElement>[] EmbeddedObj;

		public ElementEntriesProperty()
		{
		}
	}
}
