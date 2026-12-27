using Waher.Persistence.Attributes;

namespace Waher.Persistence.FullTextSearch.Test.Classes
{
	/// <summary>
	/// Objects without Object IDs, stored together with objects of class <see cref="SharedIndexTestClass1"/>. They cannot be indexed.
	/// </summary>
	[CollectionName("SharedIndex1")]
	[FullTextSearch("SharedIndex", nameof(Text))]
	public class NoObjectIdTestClass
	{
		/// <summary>
		/// Objects without Object IDs, stored together with objects of class <see cref="SharedIndexTestClass1"/>. They cannot be indexed.
		/// </summary>
		public NoObjectIdTestClass()
		{
		}

		/// <summary>
		/// Text
		/// </summary>
		public string Text { get; set; } = string.Empty;
	}
}
