using System;
using Waher.Persistence.Attributes;

#if !LW
namespace Waher.Persistence.Files.Test.Classes
#else
namespace Waher.Persistence.FilesLW.Test.Classes
#endif
{
	/// <summary>
	/// Object that can be made to pause while it is being saved.
	/// </summary>
	[TypeName(TypeNameSerialization.FullName)]
	[CollectionName("Slow")]
	[Index("Value")]
	public class SlowObject
	{
		private int value = 0;

		[ObjectId]
		public Guid ObjectId;

		/// <summary>
		/// Called each time <see cref="Value"/> is read.
		/// </summary>
		[IgnoreMember]
		public Action ReadingValue = null;

		public int Value
		{
			get
			{
				this.ReadingValue?.Invoke();
				return this.value;
			}

			set => this.value = value;
		}

		public SlowObject()
		{
		}
	}
}
