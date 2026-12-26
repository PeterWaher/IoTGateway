using Waher.Persistence.Attributes;

namespace Waher.Persistence.FullTextSearch.Test.Classes
{
	/// <summary>
	/// Objects in the second of two collections that share the same index.
	/// </summary>
	[CollectionName("SharedIndex2")]
	[FullTextSearch("SharedIndex")]
	public class SharedIndexTestClass2 : ReindexTestClass
	{
		/// <summary>
		/// Objects in the second of two collections that share the same index.
		/// </summary>
		public SharedIndexTestClass2()
		{
		}
	}
}
