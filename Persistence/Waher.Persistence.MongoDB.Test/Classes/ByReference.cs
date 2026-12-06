using System;
using Waher.Persistence.Attributes;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	[TypeName(TypeNameSerialization.FullName)]
	public class ByReference
	{
		[ObjectId]
		public Guid ObjectId;

		[ByReference]
		public Default Default;

		[ByReference]
		public Simple Simple;

		public ByReference()
		{
		}

		public override string ToString()
		{
			return this.ObjectId.ToString();
		}
	}
}
