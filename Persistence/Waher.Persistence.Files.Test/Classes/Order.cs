using System;
using Waher.Persistence.Attributes;

#if !LW
namespace Waher.Persistence.Files.Test.Classes
#else
using Waher.Persistence.Files;
namespace Waher.Persistence.FilesLW.Test.Classes
#endif
{
	[TypeName(TypeNameSerialization.FullName)]
	[CollectionName("Orders")]
	public class Order
	{
		[ObjectId]
		public Guid ObjectId;
		public OrderLine Line;

		public Order()
		{
		}

		public override string ToString()
		{
			return this.Line?.ToString();
		}
	}
}
