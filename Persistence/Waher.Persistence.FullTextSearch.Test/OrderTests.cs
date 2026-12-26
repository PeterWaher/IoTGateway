using Waher.Persistence.FullTextSearch.Orders;

namespace Waher.Persistence.FullTextSearch.Test
{
	/// <summary>
	/// Tests the order of objects found.
	/// </summary>
	[TestClass]
	public class OrderTests
	{
		/// <summary>
		/// Objects indexed at the same time are ordered in the same way as they were indexed.
		/// </summary>
		/// <param name="Order">Type of order.</param>
		/// <param name="NewestFirst">If the newest object should be returned first.</param>
		[TestMethod]
		[DataRow(typeof(RelevanceOrder), true)]
		[DataRow(typeof(OccurrencesOrder), true)]
		[DataRow(typeof(NewestOrder), true)]
		[DataRow(typeof(OldestOrder), false)]
		public void Test_01_IndexedAtTheSameTime(Type Order, bool NewestFirst)
		{
			IComparer<MatchInformation> Comparer = (IComparer<MatchInformation>)Activator.CreateInstance(Order)!;
			DateTime Timestamp = DateTime.UtcNow;
			MatchInformation First = Create(1, Timestamp);
			MatchInformation Second = Create(2, Timestamp);

			Assert.AreEqual(NewestFirst ? 1 : -1, Math.Sign(Comparer.Compare(First, Second)));
			Assert.AreEqual(NewestFirst ? -1 : 1, Math.Sign(Comparer.Compare(Second, First)));
			Assert.AreEqual(0, Comparer.Compare(First, First));
		}

		private static MatchInformation Create(ulong ObjectReference, DateTime Timestamp)
		{
			MatchInformation Result = new();

			Result.AddTokenReference(new TokenReference()
			{
				ObjectReference = ObjectReference,
				Count = 1,
				Timestamp = Timestamp
			});

			return Result;
		}
	}
}
