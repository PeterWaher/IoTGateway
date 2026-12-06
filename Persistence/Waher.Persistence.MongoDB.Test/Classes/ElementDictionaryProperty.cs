using System;
using System.Collections.Generic;
using Waher.Persistence.Attributes;
using Waher.Script.Abstraction.Elements;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public class ElementDictionaryProperty
	{
		[ObjectId]
		public Guid ObjectId;

		public Dictionary<string, IElement> EmbeddedObj;

		public ElementDictionaryProperty()
		{
		}
	}
}
