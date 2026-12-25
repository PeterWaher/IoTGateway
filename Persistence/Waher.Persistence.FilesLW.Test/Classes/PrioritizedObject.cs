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
	/// The names have another alphabetical order than the values.
	/// </summary>
	public enum Priority
	{
		Low,
		Normal,
		High,
		Critical
	}

	[TypeName(TypeNameSerialization.FullName)]
	[CollectionName("PrioritizedObjects")]
	public class PrioritizedObject
	{
		[ObjectId]
		public Guid ObjectId;
		public Priority Priority;

		public PrioritizedObject()
		{
		}

		public override string ToString()
		{
			return this.Priority.ToString();
		}
	}
}
