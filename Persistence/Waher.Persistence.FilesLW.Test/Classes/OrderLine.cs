using System;
using Waher.Persistence.Attributes;

#if !LW
namespace Waher.Persistence.Files.Test.Classes
#else
using Waher.Persistence.Files;
namespace Waher.Persistence.FilesLW.Test.Classes
#endif
{
	/// <summary>
	/// Can be stored in its own collection, or be embedded in an <see cref="Order"/>.
	/// </summary>
	[TypeName(TypeNameSerialization.FullName)]
	[CollectionName("OrderLines")]
	public class OrderLine
	{
		[ObjectId]
		public Guid ObjectId;
		public string Product;
		public string Color;
		public string Size;

		public OrderLine()
		{
		}

		public override string ToString()
		{
			return string.Format("Product={0}, Color={1}, Size={2}", this.Product, this.Color, this.Size);
		}
	}
}
