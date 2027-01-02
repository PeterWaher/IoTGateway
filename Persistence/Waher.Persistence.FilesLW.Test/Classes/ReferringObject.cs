using System;
using Waher.Persistence.Attributes;

#if !LW
namespace Waher.Persistence.Files.Test.Classes
#else
namespace Waher.Persistence.FilesLW.Test.Classes
#endif
{
	/// <summary>
	/// Object that can refer to an object in the same collection, and to an object in another collection.
	/// </summary>
	[TypeName(TypeNameSerialization.FullName)]
	[CollectionName("Referring")]
	[Index("Value")]
	public class ReferringObject
	{
		[ObjectId]
		public Guid ObjectId;

		public int Value;

		/// <summary>
		/// Value without index.
		/// </summary>
		public int Order;

		[ByReference]
		[DefaultValueNull]
		public ReferringObject Same;

		[ByReference]
		[DefaultValueNull]
		public ReferredObject Other;

		public ReferringObject()
		{
		}
	}
}
