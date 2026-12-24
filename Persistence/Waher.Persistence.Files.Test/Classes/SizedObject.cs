using System;
using Waher.Persistence.Attributes;

#if !LW
namespace Waher.Persistence.Files.Test.Classes
#else
namespace Waher.Persistence.FilesLW.Test.Classes
#endif
{
	/// <summary>
	/// Object with a text whose length determines the size of the object.
	/// </summary>
	[TypeName(TypeNameSerialization.None)]
	[CollectionName("SizedObjects")]
	public class SizedObject
	{
		[ObjectId]
		public Guid ObjectId;

		public string Text;

		public SizedObject()
		{
		}
	}
}
