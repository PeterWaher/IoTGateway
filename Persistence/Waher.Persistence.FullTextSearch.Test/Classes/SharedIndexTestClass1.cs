using Waher.Persistence.Attributes;

namespace Waher.Persistence.FullTextSearch.Test.Classes
{
	/// <summary>
	/// Objects in the first of two collections that share the same index.
	/// </summary>
	[CollectionName("SharedIndex1")]
	[FullTextSearch("SharedIndex")]
	public class SharedIndexTestClass1 : ReindexTestClass
	{
		/// <summary>
		/// Objects in the first of two collections that share the same index.
		/// </summary>
		public SharedIndexTestClass1()
		{
		}
	}
}
