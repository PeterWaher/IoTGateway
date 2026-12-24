using System;
using Waher.Persistence.Attributes;

#if !LW
namespace Waher.Persistence.Files.Test.Classes
#else
namespace Waher.Persistence.FilesLW.Test.Classes
#endif
{
	/// <summary>
	/// Object that can be made to pause while it is being saved, before the object it references is saved in another collection.
	/// </summary>
	[TypeName(TypeNameSerialization.FullName)]
	[CollectionName("SlowReferences")]
	public class SlowReference
	{
		private SlowObject reference = null;

		[ObjectId]
		public Guid ObjectId;

		/// <summary>
		/// Called each time <see cref="Reference"/> is read.
		/// </summary>
		[IgnoreMember]
		public Action ReadingReference = null;

		[ByReference]
		public SlowObject Reference
		{
			get
			{
				this.ReadingReference?.Invoke();
				return this.reference;
			}

			set => this.reference = value;
		}

		public SlowReference()
		{
		}
	}
}
