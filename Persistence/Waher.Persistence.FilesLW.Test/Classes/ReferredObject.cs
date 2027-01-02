using System;
using Waher.Persistence.Attributes;

#if !LW
namespace Waher.Persistence.Files.Test.Classes
#else
namespace Waher.Persistence.FilesLW.Test.Classes
#endif
{
	/// <summary>
	/// Object that <see cref="ReferringObject"/> can refer to. It can refer back to an object in the first collection. Tests can perform
	/// something while it is being loaded, and while it is being saved, before the object it refers to is saved.
	/// </summary>
	[TypeName(TypeNameSerialization.FullName)]
	[CollectionName("Referred")]
	[Index("Value")]
	public class ReferredObject
	{
		private ReferringObject back = null;

		/// <summary>
		/// Called each time an object is created, which is the case when it is loaded.
		/// </summary>
		public static Action Creating = null;

		[ObjectId]
		public Guid ObjectId;

		public int Value;

		/// <summary>
		/// Called each time <see cref="Back"/> is read.
		/// </summary>
		[IgnoreMember]
		public Action ReadingBack = null;

		[ByReference]
		[DefaultValueNull]
		public ReferringObject Back
		{
			get
			{
				this.ReadingBack?.Invoke();
				return this.back;
			}

			set => this.back = value;
		}

		public ReferredObject()
		{
			Creating?.Invoke();
		}
	}
}
